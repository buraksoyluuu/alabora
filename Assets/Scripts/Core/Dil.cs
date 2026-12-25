using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Alabora
{
    /// <summary>
    /// Oyun metinleri kodda Turkce durur; Ingilizce secilince ekrana yazilirken Resources/Dil/en.txt ile cevrilir.
    /// Once birebir metin, sonra {0} kaliplari, olmazsa parca parca aranir. Karsiligi olmayan metin Eksik'e yazilir.
    /// </summary>
    public static class Dil
    {
        class Kalip { public Regex r; public string hedef, capa; public int harf; }
        static readonly Dictionary<string, string> birebir = new Dictionary<string, string>(StringComparer.Ordinal);
        static readonly List<Kalip> kaliplar = new List<Kalip>();
        static readonly Dictionary<string, string> onbellek = new Dictionary<string, string>(StringComparer.Ordinal);
        /// <summary>Bulunamayan metin once satirlara, sonra araliklara, en son cumlelere bolunur.</summary>
        static readonly Regex[] ayrac = { new Regex(@"(\n)"), new Regex(@"(\s{2,}(?:·\s+)?)"), new Regex(@"(, |: |\. )") };
        static readonly Regex yer = new Regex(@"\\?\{(\d)\}"), sayi = new Regex(@"^[\d\s.,+\-%:/x°]*$"),
            binlik = new Regex(@"(?<![\d.,])(\d{1,3})((?:\.\d{3})+)(?![\d.])"), ondalik = new Regex(@"(?<![\d.,])(\d+),(\d{1,2})(?![\d,])");
        /// <summary>Karsiligi bulunamayan metinler (testler okur).</summary>
        public static readonly HashSet<string> Eksik = new HashSet<string>();
        /// <summary>Magazanin verdigi fiyat yazilari: rakam ayraclari oldugu gibi kalir.</summary>
        public static readonly HashSet<string> Aynen = new HashSet<string>();
        public static bool En { get; private set; }
        public static bool Yuklu { get { return birebir.Count > 0; } }

        /// <summary>secim: 0 telefonun dili, 1 Turkce, 2 Ingilizce.</summary>
        public static void Sec(int secim, bool telefonTurkce) { En = Yuklu && (secim == 2 || secim == 0 && !telefonTurkce); onbellek.Clear(); }

        public static void Yukle(string dosya)
        {
            birebir.Clear(); kaliplar.Clear(); onbellek.Clear(); Eksik.Clear(); if (string.IsNullOrEmpty(dosya)) return;
            List<string[]> l = new List<string[]>();
            foreach (string s0 in dosya.Split('\n'))
            {
                string s = s0.TrimEnd('\r'); int i = s.IndexOf(" ~ ", StringComparison.Ordinal); if (i <= 0) continue;
                l.Add(new[] { s.Substring(0, i).Replace("\\n", "\n"), s.Substring(i + 3).Replace("\\n", "\n") });
            }
            foreach (string[] p in l) Ekle(p[0], p[1]);
            foreach (string[] p in l) { string b = Metin.Buyuk(p[0]); if (!birebir.ContainsKey(b)) Ekle(b, p[1].ToUpperInvariant()); }
            kaliplar.Sort((a, b) => b.harf.CompareTo(a.harf));
        }

        static void Ekle(string tr, string en)
        {
            birebir[tr] = en; if (tr.IndexOf('{') < 0) return;
            Kalip k = new Kalip { hedef = en }; string[] par = yer.Split(tr); k.capa = ""; StringBuilder b = new StringBuilder("^"); 
            for (int i = 0; i < par.Length; i++)
            {
                if (i % 2 == 1) { b.Append("(?<k").Append(par[i]).Append(">.*?)"); continue; }
                b.Append(Regex.Escape(par[i])); if (par[i].Length > k.capa.Length) k.capa = par[i]; for (int j = 0; j < par[i].Length; j++) if (char.IsLetter(par[i][j])) k.harf++;
            }
            if (k.capa == "") return; k.r = new Regex(b.Append('$').ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant); kaliplar.Add(k);
        }

        static bool HarfVar(string s) { for (int i = 0; i < s.Length; i++) if (char.IsLetter(s[i])) return true; return false; }

        public static string Cevir(string s)
        {
            if (!En || string.IsNullOrEmpty(s)) return s; string r; if (onbellek.TryGetValue(s, out r)) return r;
            r = Sayilar(HarfVar(s) ? Bul(s, 0) : s); if (onbellek.Count > 1500) onbellek.Clear(); onbellek[s] = r; return r;
        }

        /// <summary>1.000 yerine 1,000 ve 0,5 yerine 0.5.</summary>
        static string Sayilar(string s)
        {
            if (s.IndexOf('.') < 0 && s.IndexOf(',') < 0) return s;
            foreach (string f in Aynen) if (s.IndexOf(f, StringComparison.Ordinal) >= 0) return s;
            const string im = "\u0001"; s = binlik.Replace(s, m => m.Groups[1].Value + m.Groups[2].Value.Replace(".", im)); s = ondalik.Replace(s, "$1.$2"); return s.Replace(im, ",");
        }

        static string Bul(string s, int derin)
        {
            string r; if (birebir.TryGetValue(s, out r)) return r;
            string t = s.Trim(); if (t.Length != s.Length && t.Length > 0) { int b = s.IndexOf(t, StringComparison.Ordinal); return s.Substring(0, b) + Bul(t, derin) + s.Substring(b + t.Length); }
            if (s.Length > 2 && s[1] == ' ' && (s[0] == '+' || s[0] == '-')) return s.Substring(0, 2) + Bul(s.Substring(2), derin);
            if (derin < 5) for (int i = 0; i < kaliplar.Count; i++)
                {
                    Kalip k = kaliplar[i]; if (s.IndexOf(k.capa, StringComparison.Ordinal) < 0) continue; Match m = k.r.Match(s); if (!m.Success) continue;
                    if (k.harf <= 3) { bool say = true; for (int g = 0; g < 6; g++) { Group q = m.Groups["k" + g]; if (q.Success && !sayi.IsMatch(q.Value)) say = false; } if (!say) continue; }
                    return yer.Replace(k.hedef, y => { string v = m.Groups["k" + y.Groups[1].Value].Value; return HarfVar(v) ? Bul(v, derin + 1) : v; });
                }
            foreach (Regex ay in ayrac) { string[] p = ay.Split(s); if (p.Length < 2) continue; StringBuilder b = new StringBuilder(); for (int i = 0; i < p.Length; i++) b.Append(i % 2 == 1 || !HarfVar(p[i]) ? p[i] : Bul(p[i], derin + 1)); return b.ToString(); }
            int harf = 0; for (int i = 0; i < s.Length; i++) if (char.IsLetter(s[i])) harf++; if (harf > 2 && Eksik.Count < 500 && !s.StartsWith("ALABORA", StringComparison.Ordinal)) Eksik.Add(s);
            return s;
        }
    }
}
