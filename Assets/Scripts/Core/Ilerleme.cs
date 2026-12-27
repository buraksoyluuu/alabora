using System;
using System.Globalization;
using UnityEngine;

namespace Alabora
{
    /// <summary>Profilde tutulan sayaclar. Sira kayit bicimidir: yenisi sona eklenir.</summary>
    public enum Sayac { Indir, Deniz, Kafa, Varil, Akin, Komutan, Kaptan, Bomba, Dron, Bolum, Yildiz, Ip, KaptanSeviye, Saniye, Kanca }

    public class GorevTanim { public Sayac tur; public string ad; public int hedef, cp, xp; }

    /// <summary>Gunluk ve haftalik gorevler, kademeli basarilar. Hepsi cihazda hesaplanir.</summary>
    public static class Gorevler
    {
        static GorevTanim G(Sayac t, string ad, int h, int cp, int xp) { return new GorevTanim { tur = t, ad = ad, hedef = h, cp = cp, xp = xp }; }

        public static readonly GorevTanim[] Gunluk =
        {
            G(Sayac.Indir, "40 düşman indir", 40, 60, 1200), G(Sayac.Deniz, "15 düşmanı denize dök", 15, 60, 1200), G(Sayac.Kafa, "12 kafa vuruşu yap", 12, 60, 1200),
            G(Sayac.Varil, "Patlamayla 6 düşman indir", 6, 60, 1200), G(Sayac.Bomba, "El bombasıyla 4 düşman indir", 4, 60, 1200), G(Sayac.Bolum, "3 bölüm bitir", 3, 60, 1200),
            G(Sayac.Dron, "Dronla 10 düşman işaretle", 10, 60, 1200), G(Sayac.Ip, "3 askerin ipini kopar", 3, 60, 1200),
        };
        public static readonly GorevTanim[] Haftalik =
        {
            G(Sayac.Deniz, "120 düşmanı denize dök", 120, 250, 5000), G(Sayac.Indir, "350 düşman indir", 350, 250, 5000), G(Sayac.Kaptan, "2 Kaptan yen", 2, 250, 5000),
            G(Sayac.Kafa, "80 kafa vuruşu yap", 80, 250, 5000), G(Sayac.Akin, "Kariyerde 20 akın geç", 20, 250, 5000), G(Sayac.Yildiz, "Bölümlerden 15 yıldız topla", 15, 250, 5000),
        };
        public const int SandikCp = 500, SandikXp = 10000;

        public class Basari { public Sayac tur; public string ad; public int[] kademe, cp; public int odulGiysi = -1; public Basari(Sayac t, string a, int[] k, int[] c, int g = -1) { tur = t; ad = a; kademe = k; cp = c; odulGiysi = g; } }
        /// <summary>odulGiysi: son kademede verilen giyim.</summary>
        public static readonly Basari[] Genel =
        {
            new Basari(Sayac.Deniz, "DENİZE DÖK", new[] { 100, 500, 2000 }, new[] { 200, 500, 1200 }, 23),
            new Basari(Sayac.Indir, "DÜŞMAN İNDİR", new[] { 250, 1500, 6000 }, new[] { 200, 500, 1200 }),
            new Basari(Sayac.Kafa, "KAFA VURUŞU", new[] { 50, 300, 1500 }, new[] { 200, 500, 1200 }),
            new Basari(Sayac.Varil, "PATLAMAYLA İNDİR", new[] { 25, 150, 600 }, new[] { 150, 400, 1000 }),
            new Basari(Sayac.Bomba, "EL BOMBASIYLA İNDİR", new[] { 20, 120, 500 }, new[] { 150, 400, 1000 }),
            new Basari(Sayac.Komutan, "KOMUTAN İNDİR", new[] { 3, 20, 75 }, new[] { 200, 500, 1200 }),
            new Basari(Sayac.Kaptan, "KAPTAN YEN", new[] { 1, 8, 30 }, new[] { 300, 700, 1500 }),
            new Basari(Sayac.KaptanSeviye, "KAPTAN SEVİYESİ", new[] { 1, 2, 3 }, new[] { 200, 500, 1000 }, 4),
            new Basari(Sayac.Akin, "KARİYER AKINI", new[] { 10, 60, 250 }, new[] { 200, 500, 1200 }),
            new Basari(Sayac.Yildiz, "YILDIZ TOPLA", new[] { 10, 24, 36 }, new[] { 200, 500, 1000 }),
            new Basari(Sayac.Dron, "DRONLA İŞARETLE", new[] { 30, 200, 800 }, new[] { 150, 400, 1000 }),
            new Basari(Sayac.Ip, "İP KOPAR", new[] { 10, 60, 250 }, new[] { 150, 400, 1000 }),
        };

        /// <summary>Kaptan 3. seviye odulu ve rutbe odulu gibi giyimleri hak edince verir.</summary>
        public static void GiysiKontrol(SaveData s) { if (s.Rutbe >= 10) s.env.giysi[10] = true; if (Techizat.Var(Odul.KutupKaplama, Techizat.Biten(s))) s.env.giysi[24] = true; }

        public static int[] GunSec(int gun) { int n = Gunluk.Length, a = ((gun * 3) % n + n) % n; return new[] { a, (a + 1 + gun % 2) % n, (a + 4) % n }; }
        public static int[] HaftaSec(int hafta) { int n = Haftalik.Length, a = ((hafta * 5) % n + n) % n; return new[] { a, (a + 1) % n, (a + 3) % n }; }
    }

    /// <summary>Kayitli gorev durumu ve sayaclar.</summary>
    public class Ilerleme
    {
        public readonly int[] sayac = new int[Enum.GetValues(typeof(Sayac)).Length]; public readonly int[] silahOlum = new int[Cephane.Silahlar.Length];
        public int gun = -1, hafta = -1, seri; public readonly int[] gunNo = new int[3], gunSay = new int[3], haftaNo = new int[3], haftaSay = new int[3]; public readonly bool[] gunAl = new bool[3], haftaAl = new bool[3]; public bool sandik, degisti;
        public readonly int[] basari = new int[Gorevler.Genel.Length];   // alinan kademe sayisi

        /// <summary>Yeni gun ya da haftada listeyi yeniler. Saat geri alinirsa degismez.</summary>
        public void Hazirla(int bugun)
        {
            if (bugun > gun) { bool gun0 = gun < 0;   /* ilk gun: denize dok, indir, bolum bitir */ bool hepsi = gunAl[0] && gunAl[1] && gunAl[2]; if (gun >= 0 && (bugun != gun + 1 || !hepsi)) seri = 0; gun = bugun; int[] n = gun0 ? new[] { 1, 0, 5 } : Gorevler.GunSec(bugun); for (int i = 0; i < 3; i++) { gunNo[i] = n[i]; gunSay[i] = 0; gunAl[i] = false; } degisti = false; }
            int h = (int)Mathf.Floor((bugun + 3) / 7f); if (h > hafta) { hafta = h; int[] n = Gorevler.HaftaSec(h); for (int i = 0; i < 3; i++) { haftaNo[i] = n[i]; haftaSay[i] = 0; haftaAl[i] = false; } sandik = false; }
        }
        /// <summary>Sayaci artirir; bu adimda biten gorevin adini doner (yoksa null).</summary>
        public string Ekle(Sayac t, int n = 1)
        {
            if (n <= 0) return null; int k = (int)t; string b = null; sayac[k] = t == Sayac.KaptanSeviye ? Mathf.Max(sayac[k], n) : (int)Math.Min(int.MaxValue / 2, (long)sayac[k] + n);
            for (int i = 0; i < 3; i++)
            {
                if (gun >= 0) { GorevTanim g = Gorevler.Gunluk[gunNo[i]]; if (g.tur == t && gunSay[i] < g.hedef) { gunSay[i] = Mathf.Min(g.hedef, gunSay[i] + n); if (gunSay[i] >= g.hedef) b = g.ad; } }
                if (hafta >= 0) { GorevTanim g = Gorevler.Haftalik[haftaNo[i]]; if (g.tur == t && haftaSay[i] < g.hedef) { haftaSay[i] = Mathf.Min(g.hedef, haftaSay[i] + n); if (haftaSay[i] >= g.hedef) b = g.ad; } }
            }
            return b;
        }
        public bool GunBitti(int i) { return gun >= 0 && gunSay[i] >= Gorevler.Gunluk[gunNo[i]].hedef; }
        public bool HaftaBitti(int i) { return hafta >= 0 && haftaSay[i] >= Gorevler.Haftalik[haftaNo[i]].hedef; }
        public bool SandikHazir { get { return !sandik && haftaAl[0] && haftaAl[1] && haftaAl[2]; } }
        public bool BasariHazir(int i) { Gorevler.Basari b = Gorevler.Genel[i]; return basari[i] < b.kademe.Length && sayac[(int)b.tur] >= b.kademe[basari[i]]; }
        /// <summary>Alinmayi bekleyen odul sayisi: menudeki isaret.</summary>
        public int BekleyenGorev { get { int n = SandikHazir ? 1 : 0; for (int i = 0; i < 3; i++) { if (GunBitti(i) && !gunAl[i]) n++; if (HaftaBitti(i) && !haftaAl[i]) n++; } return n; } }
        public int BekleyenBasari { get { int n = 0; for (int i = 0; i < basari.Length; i++) if (BasariHazir(i)) n++; return n; } }
        public int Bekleyen { get { return BekleyenGorev + BekleyenBasari; } }

        public bool GunAl(SaveData s, int i) { if (!GunBitti(i) || gunAl[i]) return false; gunAl[i] = true; GorevTanim g = Gorevler.Gunluk[gunNo[i]]; Ver(s, g.cp, g.xp); if (gunAl[0] && gunAl[1] && gunAl[2]) { seri++; Ver(s, 20 * Mathf.Min(seri, 5), 0); } return true; }
        public bool HaftaAl(SaveData s, int i) { if (!HaftaBitti(i) || haftaAl[i]) return false; haftaAl[i] = true; GorevTanim g = Gorevler.Haftalik[haftaNo[i]]; Ver(s, g.cp, g.xp); return true; }
        public bool SandikAl(SaveData s) { if (!SandikHazir) return false; sandik = true; Ver(s, Gorevler.SandikCp, Gorevler.SandikXp); return true; }
        public bool BasariAl(SaveData s, int i) { if (!BasariHazir(i)) return false; Gorevler.Basari b = Gorevler.Genel[i]; Ver(s, b.cp[basari[i]], 1000 * (basari[i] + 1)); basari[i]++; if (basari[i] == b.kademe.Length && b.odulGiysi >= 0) s.env.giysi[b.odulGiysi] = true; return true; }
        /// <summary>Odullu reklamla bir gunluk gorev gunde bir kez degisir.</summary>
        public bool Degistir(int i)
        {
            if (degisti || gun < 0 || gunAl[i] || GunBitti(i)) return false;
            for (int k = 1; k < Gorevler.Gunluk.Length; k++) { int y = (gunNo[i] + k) % Gorevler.Gunluk.Length; if (Array.IndexOf(gunNo, y) >= 0) continue; gunNo[i] = y; gunSay[i] = 0; degisti = true; return true; }
            return false;
        }
        static void Ver(SaveData s, int cp, int xp) { s.env.cp += cp; s.XpEkle(xp); }

        static string I(int[] a) { return string.Join(",", a); }
        static int[] B(bool[] a) { int[] r = new int[a.Length]; for (int i = 0; i < r.Length; i++) r[i] = a[i] ? 1 : 0; return r; }
        public string Yaz() { return string.Join("|", new[] { I(sayac), I(silahOlum), gun + "," + hafta + "," + seri + "," + (sandik ? 1 : 0) + "," + (degisti ? 1 : 0), I(gunNo), I(gunSay), I(B(gunAl)), I(haftaNo), I(haftaSay), I(B(haftaAl)), I(basari) }); }
        static void Oku(string s, int[] d, int enCok = int.MaxValue / 2) { string[] p = s.Split(','); int v; for (int i = 0; i < p.Length && i < d.Length; i++) if (int.TryParse(p[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) d[i] = Mathf.Clamp(v, -1, enCok); }
        public static Ilerleme Oku(string s)
        {
            Ilerleme r = new Ilerleme(); string[] p = (s ?? "").Split('|'); if (p.Length < 10) return r; Oku(p[0], r.sayac); Oku(p[1], r.silahOlum); int[] b = { -1, -1, 0, 0, 0 }; Oku(p[2], b); r.gun = b[0]; r.hafta = b[1]; r.seri = Mathf.Max(0, b[2]); r.sandik = b[3] == 1; r.degisti = b[4] == 1;
            Oku(p[3], r.gunNo, Gorevler.Gunluk.Length - 1); Oku(p[4], r.gunSay); Oku(p[6], r.haftaNo, Gorevler.Haftalik.Length - 1); Oku(p[7], r.haftaSay); Oku(p[9], r.basari, 3); int[] g = new int[3], h = new int[3]; Oku(p[5], g); Oku(p[8], h);
            for (int i = 0; i < 3; i++) { r.gunAl[i] = g[i] == 1; r.haftaAl[i] = h[i] == 1; r.gunNo[i] = Mathf.Max(0, r.gunNo[i]); r.haftaNo[i] = Mathf.Max(0, r.haftaNo[i]); } for (int i = 0; i < r.basari.Length; i++) r.basari[i] = Mathf.Max(0, r.basari[i]); return r;
        }
        /// <summary>En cok dusman indiren silah.</summary>
        public int Favori { get { int k = 2; for (int i = 0; i < silahOlum.Length; i++) if (silahOlum[i] > silahOlum[k]) k = i; return k; } }
    }

    /// <summary>Level: her rutbe 5 levele bolunur; ayni puan hem rutbeyi hem leveli buyutur.</summary>
    public static class Level
    {
        public const int Parca = 5;
        public static int Hesap(int xp) { int r = KariyerKurali.Rutbe(xp); return r >= KariyerKurali.Esik.Length - 1 ? r * Parca + 1 : r * Parca + 1 + Mathf.Min(Parca - 1, (int)(KariyerKurali.Yol(xp) * Parca + 1e-4f)); }
        public static float Yol(int xp) { int r = KariyerKurali.Rutbe(xp); return r >= KariyerKurali.Esik.Length - 1 ? 1f : Mathf.Repeat(KariyerKurali.Yol(xp) * Parca + 1e-4f, 1f); }
        public static int Kalan(int xp) { int r = KariyerKurali.Rutbe(xp); if (r >= KariyerKurali.Esik.Length - 1) return 0; int a = KariyerKurali.Esik[r], b = KariyerKurali.Esik[r + 1], l = Hesap(xp) - r * Parca; return Mathf.Max(1, a + Mathf.RoundToInt((b - a) * (l / (float)Parca)) - xp); }
        /// <summary>Level atlayinca verilen CP.</summary>
        public static int Cp(int level) { return 60 + 10 * Mathf.Min(level, 40); }
    }

    /// <summary>Oyun parasi kaynaklari.</summary>
    public static class CpKurali
    {
        public const int YeniYildiz = 40, Kaptan = 150, Komutan = 25, Akin = 8, BolumTekrar = 15;
        /// <summary>Bolum sonu: yeni yildiz basina ve bitirmeye.</summary>
        public static int Bolum(int eskiYildiz, int yildiz) { return BolumTekrar + YeniYildiz * Mathf.Max(0, yildiz - eskiYildiz); }
    }

    /// <summary>Gecis reklami kurali: sakin bir an, seyrek ve kaybedince asla.</summary>
    public class ReklamKurali
    {
        public int enAzBolum = 3, herKazanma = 2; public float enAzSure = 180f; int kazanma; float son = -9999f;
        public void Kazandi() { kazanma++; }
        public void OdulluIzlendi(float t) { son = t; kazanma = 0; }
        public bool Goster(int biten, bool reklamsiz, float t) { if (reklamsiz || biten <= enAzBolum || kazanma < herKazanma || t - son < enAzSure) return false; son = t; kazanma = 0; return true; }
    }

    /// <summary>Yas: reklam ve izin ayarini belirler. Dogum yili cihazdan cikmaz.</summary>
    public enum YasGrubu { Bilinmiyor, Onuc, Genc, Yetiskin }
    public static class Yas { public static YasGrubu Grup(int dogum, int yil) { if (dogum <= 1900 || dogum > yil) return YasGrubu.Bilinmiyor; int y = yil - dogum - 1; return y < 13 ? YasGrubu.Onuc : y < 18 ? YasGrubu.Genc : YasGrubu.Yetiskin; } }

    /// <summary>Uzaktan ayar. Ulasilamazsa bu degerler gecerlidir.</summary>
    public class UzakAyar
    {
        public string enAzSurum = "", onerilenSurum = ""; public int reklamKazanma = 2, reklamBolum = 3; public float reklamSure = 180f, zorluk = 1f; public bool reklam = true, teklif = true, canliReklam;
        public void Uygula(System.Collections.Generic.IDictionary<string, string> v)
        {
            string s; if (v.TryGetValue("min_supported_version", out s)) enAzSurum = s; if (v.TryGetValue("recommended_version", out s)) onerilenSurum = s;
            float f; if (Al(v, "inter_wins", out f)) reklamKazanma = Mathf.Clamp((int)f, 1, 20); if (Al(v, "inter_min_level", out f)) reklamBolum = Mathf.Clamp((int)f, 3, 99); if (Al(v, "inter_seconds", out f)) reklamSure = Mathf.Clamp(f, 60f, 3600f); if (Al(v, "difficulty", out f)) zorluk = Mathf.Clamp(f, 0.6f, 1.5f);
            if (v.TryGetValue("features_off", out s)) Yenilik.Kapat(s); if (v.TryGetValue("ads_enabled", out s)) reklam = s != "false" && s != "0"; if (v.TryGetValue("offers_enabled", out s)) teklif = s != "false" && s != "0"; if (v.TryGetValue("ads_live", out s)) canliReklam = s == "true" || s == "1";
        }
        static bool Al(System.Collections.Generic.IDictionary<string, string> v, string k, out float f) { string s; f = 0f; return v.TryGetValue(k, out s) && float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out f); }
        /// <summary>a surumu b'den kucuk mu. Bos ya da bozuk b hicbir surumu engellemez.</summary>
        public static bool Eski(string a, string b)
        {
            int[] x = Boz(a), y = Boz(b); if (x == null || y == null) return false; for (int i = 0; i < 3; i++) if (x[i] != y[i]) return x[i] < y[i]; return false;
        }
        static int[] Boz(string s) { if (string.IsNullOrEmpty(s)) return null; string[] p = s.Trim().Split('.'); int[] r = new int[3]; for (int i = 0; i < 3 && i < p.Length; i++) if (!int.TryParse(p[i], NumberStyles.None, CultureInfo.InvariantCulture, out r[i])) return null; return r; }
        public bool Zorunlu(string surum) { return Eski(surum, enAzSurum); }
        public bool Onerilen(string surum) { return Eski(surum, onerilenSurum); }
    }

    /// <summary>Yerel bildirim plani: gunde en cok bir, 1,2,4,6,9 ve 14. gunler, sonra susar.</summary>
    public static class BildirimPlani
    {
        public static readonly int[] Gunler = { 1, 2, 4, 6, 9, 14 }; public const int Saat = 19;
        public struct Mesaj { public DateTime zaman; public string baslik, metin, kod; }
        /// <summary>Metin oyuncunun gercek durumuna gore; hicbiri gercek acil durum uyarisina benzemez.</summary>
        public static Mesaj[] Kur(SaveData s, DateTime simdi, string[] bolumAd)
        {
            Mesaj[] r = new Mesaj[Gunler.Length]; int b = Mathf.Clamp(s.unlocked, 1, bolumAd.Length); string bolum = b + ". bölüm";
            bool bitti = Techizat.Biten(s) >= Techizat.Tablo.Length; int bek = s.iler.Bekleyen;
            string[] t =
            {
                bitti ? "Kaptan güverteye döndü. Kariyerde " + Mathf.Max(1, s.enIyiAkin) + ". akında kaldın. Onu geçebilir misin?" : b == bolumAd.Length ? "Kaptan güvertede. Son seferinde kazandı. Bu gece de mi?" : bolum + " bıraktığın yerde. Adamları seni bekliyor.",
                bek > 0 ? bek + " ödül sandıkta bekliyor. Almadan savaşa girme." : "Yeni üç görev geldi. İlki kısa sürer.",
                "Deniz sakin değil. Gemiyi yatır, güverteyi temizle.",
                s.env.cp >= 400 ? s.env.cp + " CP duruyor. Atölyede silahına bir parça tak." : "Bir haftalık sandık için üç görev kaldı.",
                "Telsiz sessiz. Güvertede kimse kalmadı sanıyorlar.",
                "Son mesaj bu, asker. Dönmek istersen gemi yerinde."
            };
            string[] bas = { "ALABORA", "Görev listesi", "Dalga yükseliyor", "Atölye", "Güverte boş", "Son telsiz" };
            for (int i = 0; i < r.Length; i++) r[i] = new Mesaj { zaman = simdi.Date.AddDays(Gunler[i]).AddHours(Saat).AddMinutes(12), baslik = bas[i], metin = t[i], kod = "gun" + Gunler[i] };
            return r;
        }
    }
}
