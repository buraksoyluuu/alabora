using UnityEngine;

namespace Alabora
{
    /// <summary>Komutani indirince o kosu boyunca gecerli odul.</summary>
    public enum KomutanOdulu { Hasar, Can, Sarjor, Enerji }

    /// <summary>
    /// Kariyer modu: her bes akin bir kademe. Kademe degisince hava, dalga ve dusman degisir.
    /// Her kademenin 3. akininda Komutan, 5. akininda seviyesi artan Kaptan gelir.
    /// </summary>
    public static class KariyerKurali
    {
        public const int Boy = 5, SonKademe = 3;
        public static readonly string[] KademeAd = { "KOLAY", "NORMAL", "ZOR", "USTA" };
        public static readonly string[] KademeNot = { "Isınma turu: 5. akında Kaptan var", "Fırtına çıktı, nişancılar kulede", "KUZEY'desin: buz, zıpkıncılar ve karanlık", "Dalgalar sıklaştı, iki uçtan geliyorlar" };
        public static int Kademe(int akin) { return Mathf.Clamp(akin / Boy, 0, SonKademe); }
        /// <summary>Bir kademenin ilk akinina varan oyuncu artik oradan baslayabilir.</summary>
        public static int AcikKademe(int enIyiAkin) { return Mathf.Clamp((enIyiAkin - 1) / Boy, 0, SonKademe); }
        public static bool BossMu(int akin) { return akin % Boy == Boy - 1; }
        public static bool KomutanMi(int akin) { return akin % Boy == 2 || (akin >= 15 && akin % Boy == 0); }
        public static int BossSeviye(int akin) { return akin / Boy + 1; }

        public static WaveCfg[] Akinlar(int n)
        {
            WaveCfg[] w = new WaveCfg[n];
            for (int i = 0; i < n; i++)
            {
                int k = Kademe(i);
                w[i] = new WaveCfg(3 + i / 2, i >= 2 ? 1 + i / 5 : 0, i >= 4 && i % 2 == 0 ? 1 + i / 8 : 0, 2 + i / 2, Mathf.Max(0.8f, 2.6f - i * 0.13f), 2.2f)
                { nisanci = k >= 1 && i % 3 != 2 ? Mathf.Min(2, k) : 0, kaptan = BossMu(i) ? 1 : 0, komutan = KomutanMi(i) ? 1 : 0 };
            }
            return w;
        }

        public static float Hasar(int akin) { return 0.9f + 0.085f * akin; }
        public static float Can(int akin) { return 1f + 0.06f * akin; }
        /// <summary>Kaptan her gelisinde belirgin guclenir.</summary>
        public static float BossCan(int akin) { return 0.8f + 0.45f * (BossSeviye(akin) - 1); }
        public static float Uyari(int akin) { return new[] { 1.1f, 1f, 0.88f, UstaKurali.Uyari }[Kademe(akin)]; }
        public static float DalgaAralik(int akin) { return new[] { 18f, 14f, 12f, 9f }[Kademe(akin)]; }
        public static bool Karanlik(int akin) { return Kademe(akin) >= 2 && akin % 2 == 1; }
        /// <summary>1 ada, 2 KUZEY. ZOR kademe kuzeyde baslar, sonra her bes akinda bir yer degisir.</summary>
        public static int Mekan(int akin) { return Kademe(akin) >= 2 && akin / Boy % 2 == 0 ? 2 : 1; }
        /// <summary>Kosu ortasinda mekan degisince yalniz mekana bagli kurallar degisir; akinlar ayni kalir.</summary>
        public static void MekanKur(LevelCfg c, int akin) { bool k = Mekan(akin) == 2; c.mekan = k ? 2 : 1; c.zipkinHer = k ? Mathf.Max(3, 7 - akin / 10) : 0; c.iadeK = k ? 0.5f : 1f; c.buzEk = 1.5f; }
        public static bool Yagmur(int akin) { return Mekan(akin) == 1 && Kademe(akin) == 1 || Kademe(akin) == 3 && Mekan(akin) == 1; }
        /// <summary>Gokyuzu tonu, bolum havalarindan: sabah, muson, gece, gun batimi firtinasi.</summary>
        public static int Hava(int akin) { return Mekan(akin) == 2 ? 13 + akin % 3 : new[] { 7, 9, 10, 4 }[Kademe(akin)]; }
        public static KomutanOdulu Odul(int sira) { return (KomutanOdulu)(sira % 4); }
        public static string OdulAd(KomutanOdulu o) { return new[] { "KESKİN ATIŞ", "SAĞLIK PAKETİ", "DOLU KEMER", "DENGE SERUMU" }[(int)o]; }
        public static string OdulNot(KomutanOdulu o) { return new[] { "Bu koşuda hasar +%15", "Can dolar, +20 can", "Bu koşuda şarjör +%25", "EĞ enerjisi dolar, +0,5 sn" }[(int)o]; }

        // ---------- Rutbe: kariyerde toplanan butun puan birikir ----------

        public static readonly string[] Rutbeler = { "ER", "ONBAŞI", "ÇAVUŞ", "ÜSTÇAVUŞ", "BAŞÇAVUŞ", "TEĞMEN", "ÜSTEĞMEN", "YÜZBAŞI", "BİNBAŞI", "YARBAY", "ALBAY", "GENERAL" };
        public static readonly int[] Esik = { 0, 10000, 30000, 70000, 140000, 260000, 450000, 750000, 1200000, 2000000, 3500000, 6000000 };
        public const float RutbeCan = 3f;
        public static int Rutbe(int toplam) { int r = 0; for (int i = 1; i < Esik.Length; i++) if (toplam >= Esik[i]) r = i; return r; }
        /// <summary>Siradaki rutbeye giden yolun orani (0..1); son rutbede 1.</summary>
        public static float Yol(int toplam) { int r = Rutbe(toplam); return r >= Esik.Length - 1 ? 1f : Mathf.Clamp01((toplam - Esik[r]) / (float)(Esik[r + 1] - Esik[r])); }
        /// <summary>Okunakli sayi: 15300 -> 15.300</summary>
        public static string Sayi(int n) { string s = n.ToString(System.Globalization.CultureInfo.InvariantCulture); for (int i = s.Length - 3; i > 0; i -= 3) s = s.Insert(i, "."); return s; }
    }

    /// <summary>Levha yazilari buyuk harf: Turkce i ve ı kurallariyla.</summary>
    public static class Metin
    {
        public static string Buyuk(string s) { return s == null ? "" : s.Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant(); }
    }
}
