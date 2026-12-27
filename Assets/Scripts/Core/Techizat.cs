using System;
using UnityEngine;

namespace Alabora
{
    public enum Odul { Gelistirme, Pompali, Tabanca, Hafif, Yelek, DeliciMermi, KaptanTufegi, Krampon, TermalYelek, KutupKaplama }
    public enum Guc { Denge, Sarjor, Zirh, Barut, Eldiven, Akinti, Dron }

    /// <summary>
    /// Ilerledikce verilen soz: her bolumun sonunda belli bir odul var. Silah ve techizat kalici acilir,
    /// "gelistirme" ise uc karttan birini sectirir. Hepsi yalniz oynayarak kazanilir.
    /// </summary>
    public static class Techizat
    {
        public static readonly Odul[] Tablo =
        {
            Odul.Gelistirme, Odul.Gelistirme, Odul.Pompali, Odul.Gelistirme, Odul.Tabanca, Odul.Hafif,
            Odul.Gelistirme, Odul.Yelek, Odul.DeliciMermi, Odul.Gelistirme, Odul.KaptanTufegi, Odul.Gelistirme,
            Odul.Gelistirme, Odul.Krampon, Odul.Gelistirme, Odul.TermalYelek, Odul.Gelistirme, Odul.KutupKaplama
        };
        public const int GucSayisi = 7, EnCok = 2;

        public static string Ad(Odul o)
        {
            switch (o)
            {
                case Odul.Pompali: return "POMPALI";
                case Odul.Tabanca: return "KESKİN TABANCA";
                case Odul.Hafif: return "HAFİF MAKİNELİ";
                case Odul.Yelek: return "ÇELİK YELEK";
                case Odul.DeliciMermi: return "DELİCİ MERMİ";
                case Odul.KaptanTufegi: return "SEÇKİN TÜFEK";
                case Odul.Krampon: return "KRAMPON";
                case Odul.TermalYelek: return "TERMAL YELEK";
                case Odul.KutupKaplama: return "KUTUP KAPLAMASI";
                default: return "GELİŞTİRME";
            }
        }

        public static string Aciklama(Odul o)
        {
            switch (o)
            {
                case Odul.Pompali: return "Yakında tek atış";
                case Odul.Tabanca: return "Kafadan tek kurşun, çok hızlı dolar";
                case Odul.Hafif: return "Saniyede 12 mermi, elinde daha hızlı koşarsın";
                case Odul.Yelek: return "+25 can";
                case Odul.DeliciMermi: return "Kalkan 5 isabette kırılır";
                case Odul.KaptanTufegi: return "Tüfek hasarı 20 yerine 27";
                case Odul.Krampon: return "Buzda ayakta da kaymazsın";
                case Odul.TermalYelek: return "+20 can, canın erken dolar";
                case Odul.KutupKaplama: return "Silahına Amiral'in beyazı";
                default: return "Üç karttan birini seç";
            }
        }

        public static string Ad(Guc g) { return new[] { "DENGE", "GENİŞ ŞARJÖR", "ZIRH", "BARUT", "HIZLI EL", "AKINTI", "DRON PİLİ" }[(int)g]; }
        public static string Aciklama(Guc g)
        {
            return new[] { "EĞ 1 saniye daha uzun sürer", "Bütün silahlarda %30 fazla mermi", "+20 can", "Varil daha geniş ve daha güçlü patlar", "Şarjör %25 hızlı dolar, silah çabuk değişir", "Denize dökünce enerjinin dörtte biri geri gelir", "DRON 1,5 saniye daha uzun kalır, daha çabuk dolar" }[(int)g];
        }

        /// <summary>Bitirilmis bolum sayisi.</summary>
        public static int Biten(SaveData s) { int e = Tablo.Length - 1; return (e < s.yildiz.Length && s.yildiz[e] > 0) || (e < s.yildizUsta.Length && s.yildizUsta[e] > 0) ? Tablo.Length : Mathf.Clamp(s.unlocked - 1, 0, Tablo.Length - 1); }
        public static bool Var(Odul o, int biten) { for (int i = 0; i < biten && i < Tablo.Length; i++) if (Tablo[i] == o) return true; return false; }
        public static int KartHakki(int biten) { int n = 0; for (int i = 0; i < biten && i < Tablo.Length; i++) if (Tablo[i] == Odul.Gelistirme) n++; return n; }
        public static int Bekleyen(SaveData s) { int n = KartHakki(Biten(s)); for (int i = 0; i < s.guc.Length; i++) n -= s.guc[i]; return Mathf.Max(0, n); }
        /// <summary>Siradaki buyuk odulun bolumu (0 tabanli); kalmadiysa -1.</summary>
        public static int Siradaki(int biten) { for (int i = biten; i < Tablo.Length; i++) if (Tablo[i] != Odul.Gelistirme) return i; return -1; }

        /// <summary>Bu secimde gosterilecek uc kart: hep ayni secimde ayni kartlar, dolmus olan gelmez.</summary>
        public static Guc[] Kartlar(SaveData s)
        {
            int top = 0; for (int i = 0; i < s.guc.Length; i++) top += s.guc[i];
            Guc[] r = new Guc[3]; int n = 0;
            for (int k = 0; k < GucSayisi && n < 3; k++) { int g = (top * 2 + k) % GucSayisi; if (s.guc[g] < EnCok) r[n++] = (Guc)g; }
            return r;
        }
        public static bool Sec(SaveData s, Guc g) { if (Bekleyen(s) <= 0 || s.guc[(int)g] >= EnCok) return false; s.guc[(int)g]++; return true; }
    }

    /// <summary>Bir bolumde gecerli donanim: acik silahlar ve secilen gelistirmelerin sayisal etkisi.</summary>
    public class Donanim
    {
        public bool ultra; public readonly bool[] silah = new bool[4];   // 0 tabanca, 1 pompali, 2 tufek, 3 hafif makineli
        public float can, egimSure, sarjor = 1f, dolum = 1f, patlamaAlan, patlamaHasar = 1f, enerjiIade, tufekHasar, dron;
        public bool delici, krampon, termal;

        public static Donanim Hesapla(int biten, int[] guc, bool anaTufek)
        {
            Donanim d = new Donanim(); d.silah[anaTufek ? 2 : 0] = true;
            d.silah[1] = Techizat.Var(Odul.Pompali, biten); if (anaTufek) { d.silah[0] = Techizat.Var(Odul.Tabanca, biten); d.silah[3] = Techizat.Var(Odul.Hafif, biten); }
            d.can = (Techizat.Var(Odul.Yelek, biten) ? 25f : 0f) + (Techizat.Var(Odul.TermalYelek, biten) ? 20f : 0f) + 20f * guc[(int)Guc.Zirh];
            d.egimSure = guc[(int)Guc.Denge]; d.sarjor = 1f + 0.3f * guc[(int)Guc.Sarjor]; d.dolum = Mathf.Pow(0.75f, guc[(int)Guc.Eldiven]);
            d.patlamaAlan = guc[(int)Guc.Barut]; d.patlamaHasar = 1f + 0.3f * guc[(int)Guc.Barut]; d.enerjiIade = 0.25f * guc[(int)Guc.Akinti]; d.dron = guc[(int)Guc.Dron];
            d.krampon = Techizat.Var(Odul.Krampon, biten); d.termal = Techizat.Var(Odul.TermalYelek, biten); d.delici = Techizat.Var(Odul.DeliciMermi, biten); d.ultra = anaTufek && biten >= UltraKurali.AcilanBolum; d.tufekHasar = Techizat.Var(Odul.KaptanTufegi, biten) ? 7f : 0f; return d;
        }

        /// <summary>Botlar icin: hak edilen kartlari sirayla secilmis sayar.</summary>
        public static int[] SirayaGore(int hak) { int[] g = new int[Techizat.GucSayisi]; for (int i = 0; i < hak; i++) g[i % g.Length]++; return g; }

        public WeaponCfg Silah(WeaponCfg c, int i)
        {
            WeaponCfg w = c.Kopya(); w.magazine = Mathf.RoundToInt(c.magazine * sarjor); w.reloadSeconds = c.reloadSeconds * dolum; if (i == 2) w.damage *= 1f + tufekHasar / 20f; return w;   // seckin tufek: ana yuvadaki her silaha ayni oranda
        }
        /// <summary>Degistir dugmesi: acik silahlar arasinda sirayla gecer.</summary>
        public int Sonraki(int i)
        {
            int[] sira = { 2, 1, 3, 0 }; int k = Array.IndexOf(sira, i);
            for (int a = 1; a <= 4; a++) { int n = sira[(k + a) % 4]; if (silah[n]) return n; }
            return i;
        }
        public int Adet { get { int n = 0; for (int i = 0; i < 4; i++) if (silah[i]) n++; return n; } }
    }

    /// <summary>Puan: kafa, deniz ve varil daha cok kazandirir; 4 saniye icinde art arda indirince carpan 5'e cikar.</summary>
    public class Puan
    {
        public const float Sure = 4f; public int Toplam, Carpan = 1; float kalan;
        public void Reset() { Toplam = 0; Carpan = 1; kalan = 0f; }
        public int Ekle(int taban) { Carpan = kalan > 0f ? Math.Min(5, Carpan + 1) : 1; kalan = Sure; int p = taban * Carpan; Toplam += p; return p; }
        public void Tick(float dt) { if (kalan > 0f) { kalan -= dt; if (kalan <= 0f) Carpan = 1; } }
        public static int Taban(EnemyKind k, bool deniz, bool kafa, bool varil) { return (k == EnemyKind.Kaptan ? 1000 : k == EnemyKind.Komutan ? 1500 : (k == EnemyKind.Nisanci ? 200 : 100)) + (varil ? 100 : 0) + (deniz ? 50 : 30) + (kafa ? 100 : 0); }
    }

    /// <summary>Uzaktan atesin isabet sansi: yana kosan, comelen, ziplayan oyuncu daha zor vurulur.</summary>
    public static class AtisKurali
    {
        public static float Sans(float mesafe, float yanHiz01, bool comelik, bool havada)
        {
            float s = Mathf.Clamp(0.92f - 0.018f * Mathf.Max(0f, mesafe - 4f), 0.45f, 0.92f);
            s *= Mathf.Lerp(1f, 0.38f, Mathf.Clamp01(yanHiz01)); if (comelik) s *= 0.68f; if (havada) s *= 0.5f; return s;
        }
        /// <summary>Bolum ilerledikce asker daha uzaktan ates eder: besinci dususten sonra acilir.</summary>
        public static float EkMenzil(int oldurulen, int bolum) { return Mathf.Clamp((oldurulen - 4) * 0.8f, 0f, 7f) + Mathf.Min(2f, bolum * 0.25f); }
    }
}
