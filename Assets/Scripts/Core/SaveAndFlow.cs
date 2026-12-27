using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Alabora
{
    public interface ISaveStore
    {
        string Load();
        void Save(string data);
    }

    public class MemoryStore : ISaveStore
    {
        public string data = "";
        public string Load() { return data; }
        public void Save(string d) { data = d; }
    }

    /// <summary>Cihazda saklanan ilerleme ve ayarlar. Bozuk veri varsayilana doner.</summary>
    public class SaveData
    {
        public int unlocked = 1;
        public float sensitivity = 1f;   // 0.3 .. 2
        public float volume = 0.8f;      // 0 .. 1
        public bool haptics = true;
        public bool sensor = true;
        public bool shake = true;
        public int[] yildiz = new int[0];   // bolum basina en iyi yildiz
        public int[] yildizUsta = new int[0]; public bool usta;   // zorluk: Usta ve o zorluktaki yildizlar
        public int[] Yildizlar { get { return usta ? (efsane ? yildizEfsane : yildizUsta) : yildiz; } }
        /// <summary>Ucuncu zorluk; usta acikken anlamlidir. USTA'da alti bolum gecince acilir.</summary>
        public int[] yildizEfsane = new int[0]; public bool efsane; public int UstaBiten { get { int n = 0; foreach (int y in yildizUsta) if (y > 0) n++; return n; } }
        public bool EfsaneAcik { get { return Yenilik.Acik(Yeni.Efsane) && UstaBiten >= EfsaneKurali.Gerek; } }
        public void ZorlukDegis() { if (!usta) { usta = true; efsane = false; } else if (!efsane && EfsaneAcik) efsane = true; else usta = efsane = false; }
        /// <summary>Hic egmeden art arda bitirilen bolum; nisani hedefte tutma payi (0..1).</summary>
        public int egmesiz; public float nisanPay = 0.5f;
        public int[] rekor = new int[GameConfig.SonsuzNo + 1];
        public bool RekorMu(int i, int p) { if (i < 0 || i >= rekor.Length || p <= rekor[i]) return false; rekor[i] = p; return true; }
        public int kariyer, enIyiAkin;   // kariyerde biriken puan (rutbe) ve ulasilan en ileri akin
        public int basKademe;   // kariyerin baslangic kademesi
        public int Rutbe { get { return KariyerKurali.Rutbe(kariyer); } }
        /// <summary>Ozel oyun: modda gecilen en ileri bolum; son bakilan mod.</summary>
        public int[] ozel = new int[OzelKurali.Ad.Length]; public int ozelMod;
        /// <summary>Siradaki acik bolum (1 tabanli).</summary>
        public int OzelSira(int mod) { return Mathf.Min(OzelKurali.EnCok, ozel[mod] + 1); }
        /// <summary>true: bu bolum ilk kez gecildi.</summary>
        public bool OzelGec(int mod, int n) { if (n <= ozel[mod]) return false; ozel[mod] = n; return true; }
        public int[] guc = new int[Techizat.GucSayisi];   // secilen gelistirmeler
        public bool autoFire = false;    // hedefe gelince silah kendi ateslesin mi
        public Envanter env = new Envanter(); public Ilerleme iler = new Ilerleme(); public TelsizKayit telsiz = new TelsizKayit(); public string isim = "ASKER"; public int dogum, dil; public bool omuz, bildirim, bildirimSoruldu, denendi, ultraTanit; public string dugmeler = "";
        /// <summary>Son level atlamasindan beri gosterilmemis leveller; ekran okuyup sifirlar.</summary>
        public int yeniLevel;
        /// <summary>Nisan yardimi (0 kapali, 1 hafif, 2 guclu); akilli zorluk acik mi ve o anki sertlik.</summary>
        public int nisanY = 1, sertlik; public bool akilli = true;
        /// <summary>Puan rutbeyi ve leveli birlikte buyutur; her level CP verir.</summary>
        public void XpEkle(int xp) { int a = Level.Hesap(kariyer); kariyer = (int)Math.Min(int.MaxValue / 2, (long)kariyer + Mathf.Max(0, xp)); int b = Level.Hesap(kariyer); for (int l = a + 1; l <= b; l++) env.cp += Level.Cp(l); if (b > a) yeniLevel = b; Gorevler.GiysiKontrol(this); }
        static string Ad(string s) { System.Text.StringBuilder b = new System.Text.StringBuilder(); foreach (char c in s ?? "") if (b.Length < 14 && (char.IsLetterOrDigit(c) || c == ' ' || c == '_' || c == '-')) b.Append(c); string r = b.ToString().Trim(); return r.Length == 0 ? "ASKER" : r; }
        public void IsimVer(string s) { isim = Metin.Buyuk(Ad(s)); }

        public string Serialize()
        {
            CultureInfo ci = CultureInfo.InvariantCulture;
            return "v=1;unlocked=" + unlocked.ToString(ci) +
                   ";bakis=" + sensitivity.ToString("0.###", ci) +
                   ";vol=" + volume.ToString("0.###", ci) +
                   ";haptics=" + (haptics ? "1" : "0") +
                   ";sensor=" + (sensor ? "1" : "0") +
                   ";shake=" + (shake ? "1" : "0") +
                   ";oto=" + (autoFire ? "1" : "0") + ";yildiz=" + string.Concat(yildiz) + ";rekor=" + string.Join(",", rekor) + ";kariyer=" + kariyer.ToString(ci) + ";akin=" + enIyiAkin.ToString(ci) + ";bas=" + basKademe.ToString(ci) + ";ozel=" + string.Join(",", ozel) + ";ozelm=" + ozelMod.ToString(ci) + ";guc=" + string.Concat(guc) + ";yusta=" + string.Concat(yildizUsta) + ";usta=" + (usta ? "1" : "0") + ";env=" + env.Yaz() + ";iler=" + iler.Yaz() + ";tel=" + telsiz.Yaz() + ";isim=" + Ad(isim) + ";dil=" + dil.ToString(ci) + ";dogum=" + dogum.ToString(ci) + ";ek=" + (omuz ? "1" : "0") + (bildirim ? "1" : "0") + (bildirimSoruldu ? "1" : "0") + (denendi ? "1" : "0") + (ultraTanit ? "1" : "0") + ";dug=" + dugmeler + ";yeni=" + nisanY.ToString(ci) + (akilli ? "1" : "0") + sertlik.ToString(ci) + ";yefs=" + string.Concat(yildizEfsane) + ";ogr=" + (efsane ? "1" : "0") + Mathf.Clamp(egmesiz, 0, 9).ToString(ci) + Mathf.Clamp(Mathf.RoundToInt(nisanPay * 100f), 0, 100).ToString(ci);
        }

        public static SaveData Parse(string s, int levelCount)
        {
            SaveData d = new SaveData(); d.yildiz = new int[Mathf.Max(1, levelCount)]; d.yildizUsta = new int[Mathf.Max(1, levelCount)]; d.yildizEfsane = new int[Mathf.Max(1, levelCount)]; bool eski = true, kar = false, yeniKayit = false;
            if (string.IsNullOrEmpty(s)) return d;
            CultureInfo ci = CultureInfo.InvariantCulture;
            string[] parts = s.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                int eq = parts[i].IndexOf('=');
                if (eq <= 0) continue;
                string k = parts[i].Substring(0, eq), v = parts[i].Substring(eq + 1);
                int iv; float fv;
                switch (k)
                {
                    case "unlocked": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.unlocked = iv; break;
                    case "bakis": if (float.TryParse(v, NumberStyles.Float, ci, out fv)) d.sensitivity = fv; break;
                    case "vol": if (float.TryParse(v, NumberStyles.Float, ci, out fv)) d.volume = fv; break;
                    case "haptics": d.haptics = v == "1"; break;
                    case "sensor": d.sensor = v == "1"; break;
                    case "oto": d.autoFire = v == "1"; break;
                    case "yildiz": eski = false; for (int k2 = 0; k2 < v.Length && k2 < d.yildiz.Length; k2++) d.yildiz[k2] = Mathf.Clamp(v[k2] - '0', 0, 3); break;
                    case "usta": d.usta = v == "1"; break;
                    case "yefs": for (int k5 = 0; k5 < v.Length && k5 < d.yildizEfsane.Length; k5++) d.yildizEfsane[k5] = Mathf.Clamp(v[k5] - '0', 0, 3); break;
                    case "ogr": { int pay; if (v.Length > 2 && int.TryParse(v.Substring(2), NumberStyles.Integer, ci, out pay)) { d.efsane = v[0] == '1'; d.egmesiz = Mathf.Clamp(v[1] - '0', 0, 9); d.nisanPay = Mathf.Clamp01(pay * 0.01f); } break; }
                    case "yusta": for (int k4 = 0; k4 < v.Length && k4 < d.yildizUsta.Length; k4++) d.yildizUsta[k4] = Mathf.Clamp(v[k4] - '0', 0, 3); break;
                    case "rekor": string[] rp = v.Split(','); for (int k5 = 0; k5 < rp.Length && k5 < d.rekor.Length; k5++) if (int.TryParse(rp[k5], NumberStyles.Integer, ci, out iv)) d.rekor[k5] = Mathf.Max(0, iv); if (rp.Length == 13) { d.rekor[GameConfig.SonsuzNo] = d.rekor[12]; d.rekor[12] = 0; } break;   // 0.9.2 ve oncesi: kariyer rekoru 12. siradaydi
                    case "kariyer": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) { d.kariyer = Mathf.Max(0, iv); kar = true; } break;
                    case "akin": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.enIyiAkin = Mathf.Max(0, iv); break;
                    case "bas": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.basKademe = Mathf.Clamp(iv, 0, KariyerKurali.SonKademe); break;
                    case "ozel": string[] op = v.Split(','); for (int k6 = 0; k6 < op.Length && k6 < d.ozel.Length; k6++) if (int.TryParse(op[k6], NumberStyles.Integer, ci, out iv)) d.ozel[k6] = Mathf.Clamp(iv, 0, OzelKurali.EnCok); break;
                    case "ozelm": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.ozelMod = Mathf.Clamp(iv, 0, OzelKurali.Adet - 1); break;
                    case "guc": for (int k3 = 0; k3 < v.Length && k3 < d.guc.Length; k3++) d.guc[k3] = Mathf.Clamp(v[k3] - '0', 0, Techizat.EnCok); break;
                    case "env": d.env = Envanter.Oku(v); yeniKayit = true; break;
                    case "iler": d.iler = Ilerleme.Oku(v); break;
                    case "tel": d.telsiz = TelsizKayit.Oku(v); break;
                    case "isim": d.isim = Ad(v); break;
                    case "dil": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.dil = Mathf.Clamp(iv, 0, 2); break;
                    case "dogum": if (int.TryParse(v, NumberStyles.Integer, ci, out iv)) d.dogum = iv; break;
                    case "ek": d.omuz = v.Length > 0 && v[0] == '1'; d.bildirim = v.Length > 1 && v[1] == '1'; d.bildirimSoruldu = v.Length > 2 && v[2] == '1'; d.denendi = v.Length > 3 && v[3] == '1'; d.ultraTanit = v.Length > 4 && v[4] == '1'; break;
                    case "dug": d.dugmeler = v; break;
                    case "yeni": if (v.Length > 2) { d.nisanY = Mathf.Clamp(v[0] - '0', 0, 2); d.akilli = v[1] == '1'; d.sertlik = Mathf.Clamp(v[2] - '0', 0, AkilliZorluk.EnCok); } break;
                    case "shake": d.shake = v == "1"; break;
                }
            }
            if (!kar) d.kariyer = d.rekor[GameConfig.SonsuzNo];   // eski sonsuz rekoru rutbeye sayilir
            if (eski && d.unlocked == 6) d.unlocked = 7;   // ada gelmeden once son bolume ulasmis oyuncu adaya gecebilsin
            if (d.unlocked == 12 && levelCount > 12 && (d.yildiz[11] > 0 || d.yildizUsta[11] > 0)) d.unlocked = 13;   // Kaptan'i yenmis oyuncu KUZEY'e gecebilsin
            d.unlocked = Mathf.Clamp(d.unlocked, 1, Mathf.Max(1, levelCount));
            if (!yeniKayit) d.Eskiden(); d.UstalikKontrol();
            d.sensitivity = Mathf.Clamp(d.sensitivity, 0.3f, 2f);
            d.volume = Mathf.Clamp01(d.volume);
            return d;
        }

        /// <summary>Ustalik kaplamalari silah basina acilir: hak edilmeyen silahta takili kalmaz.</summary>
        public void UstalikKontrol()
        {
            for (int i = 0; i < iler.silahOlum.Length; i++) { int k = UstalikKurali.Kademe(iler.silahOlum[i]); if (k >= 2) env.giysi[UstalikKurali.Altin] = true; if (k >= 3) env.giysi[UstalikKurali.Elmas] = true; }
            for (int i = 0; i < env.kaplama.Length; i++) if (!UstalikKurali.Acik(env.kaplama[i], iler.silahOlum[i])) env.kaplama[i] = Cephane.Ilk(GiysiTur.Kaplama);
        }

        /// <summary>0.7 ve oncesinden gelen oyuncu: kazandigi yildiz ve leveller CP olarak bir kez odenir.</summary>
        void Eskiden()
        {
            int y = 0; for (int i = 0; i < yildiz.Length; i++) y += yildiz[i]; iler.sayac[(int)Sayac.Yildiz] = y; iler.sayac[(int)Sayac.Bolum] = Techizat.Biten(this); iler.sayac[(int)Sayac.Akin] = enIyiAkin;
            if (yildiz.Length > 11 && yildiz[11] > 0) iler.sayac[(int)Sayac.Kaptan] = 1; iler.sayac[(int)Sayac.KaptanSeviye] = Mathf.Max(0, (enIyiAkin - 1) / KariyerKurali.Boy);
            env.cp += y * CpKurali.YeniYildiz; for (int l = 2; l <= Level.Hesap(kariyer); l++) env.cp += Level.Cp(l); Gorevler.GiysiKontrol(this);
        }

        public static SaveData Load(ISaveStore store, int levelCount)
        {
            string s = null;
            try { s = store.Load(); } catch (Exception) { s = null; }
            return Parse(s, levelCount);
        }

        public void Store(ISaveStore store) { store.Save(Serialize()); }

        /// <summary>levelIndex 0 tabanli. Kazaninca sonraki bolum acilir.</summary>
        public void CompleteLevel(int levelIndex, int levelCount)
        {
            unlocked = Mathf.Clamp(Mathf.Max(unlocked, levelIndex + 2), 1, levelCount);
        }

        public void YildizVer(int levelIndex, int n) { int[] y = Yildizlar; if (levelIndex >= 0 && levelIndex < y.Length) y[levelIndex] = Mathf.Max(y[levelIndex], n); }
        public int YildizAl(int i) { int[] y = Yildizlar; return i >= 0 && i < y.Length ? y[i] : 0; }
        public int ToplamYildiz { get { int t = 0; int[] y = Yildizlar; for (int i = 0; i < y.Length; i++) t += y[i]; return t; } }

        public bool IsUnlocked(int levelIndex) { return levelIndex < unlocked; }
    }

    public enum ScreenId { MainMenu, LevelSelect, Settings, Game, Pause, Win, Lose, Gelistir, Oyna, Gorev, Cephanelik, Profil, Yas, Dugmeler, Ozel }

    /// <summary>Ekran gecisleri. Izin verilmeyen gecis reddedilir.</summary>
    public class ScreenFlow
    {
        static readonly Dictionary<ScreenId, ScreenId[]> allowed = new Dictionary<ScreenId, ScreenId[]>
        {
            { ScreenId.MainMenu, new[] { ScreenId.Oyna, ScreenId.LevelSelect, ScreenId.Settings, ScreenId.Game, ScreenId.Gelistir, ScreenId.Gorev, ScreenId.Cephanelik, ScreenId.Profil, ScreenId.Yas } },
            { ScreenId.Oyna, new[] { ScreenId.MainMenu, ScreenId.LevelSelect, ScreenId.Game, ScreenId.Ozel } },
            { ScreenId.Ozel, new[] { ScreenId.Oyna, ScreenId.MainMenu, ScreenId.Game } },
            { ScreenId.LevelSelect, new[] { ScreenId.Oyna, ScreenId.MainMenu, ScreenId.Game } },
            { ScreenId.Settings, new[] { ScreenId.Dugmeler } },
            { ScreenId.Dugmeler, new[] { ScreenId.Settings } },
            { ScreenId.Yas, new[] { ScreenId.MainMenu } },
            { ScreenId.Gorev, new[] { ScreenId.MainMenu, ScreenId.Profil, ScreenId.Cephanelik } },
            { ScreenId.Cephanelik, new[] { ScreenId.MainMenu, ScreenId.Win, ScreenId.Lose } },
            { ScreenId.Profil, new[] { ScreenId.MainMenu, ScreenId.Gorev, ScreenId.Cephanelik } },
            { ScreenId.Gelistir, new ScreenId[0] },
            { ScreenId.Game, new[] { ScreenId.Pause, ScreenId.Win, ScreenId.Lose } },
            { ScreenId.Pause, new[] { ScreenId.Game, ScreenId.Settings, ScreenId.MainMenu, ScreenId.Lose, ScreenId.Ozel } },
            { ScreenId.Win, new[] { ScreenId.Ozel, ScreenId.Game, ScreenId.MainMenu, ScreenId.LevelSelect, ScreenId.Gelistir, ScreenId.Cephanelik } },
            { ScreenId.Lose, new[] { ScreenId.Ozel, ScreenId.Game, ScreenId.MainMenu, ScreenId.Cephanelik } },
        };

        public ScreenId Current = ScreenId.MainMenu;
        ScreenId settingsReturn = ScreenId.MainMenu;
        public event Action<ScreenId> Changed;

        public bool CanGo(ScreenId to) { return Array.IndexOf(allowed[Current], to) >= 0; }

        public bool Go(ScreenId to)
        {
            if (!CanGo(to)) return false;
            if ((to == ScreenId.Settings && Current != ScreenId.Dugmeler) || to == ScreenId.Gelistir) settingsReturn = Current;
            Current = to;
            if (Changed != null) Changed(to);
            return true;
        }

        /// <summary>Ayarlar ekranindan geldigi yere doner.</summary>
        public bool Back()
        {
            if (Current != ScreenId.Settings && Current != ScreenId.Gelistir) return false;
            Current = settingsReturn;
            if (Changed != null) Changed(Current);
            return true;
        }
    }
}
