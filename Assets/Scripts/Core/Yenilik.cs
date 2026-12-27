using System;
using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>Ayri ayri kapatilabilen ozellikler. Sorun cikaran, surum beklemeden uzaktan ayarla gizlenir (features_off).</summary>
    public enum Yeni { VurusHissi, SonDusman, NisanYardimi, ZaferSirasi, Ustalik, AzKaldi, AkilliZorluk, AkinKarti, Huner, MermiIzi, KirikSandik, BuyukSicrama, BolumAcilisi, EgmeOrnegi, OtoNisan, Efsane, Telsiz, Ultra }
    public static class Yenilik
    {
        static readonly bool[] kapali = new bool[Enum.GetValues(typeof(Yeni)).Length];
        public static bool Acik(Yeni y) { return !kapali[(int)y]; }
        public static void Ayarla(Yeni y, bool acik) { kapali[(int)y] = !acik; }
        public static void HepsiAcik() { Array.Clear(kapali, 0, kapali.Length); }
        /// <summary>Virgulle ayrilmis adlar; tanimadigini atlar.</summary>
        public static void Kapat(string liste) { HepsiAcik(); foreach (string s in (liste ?? "").Split(',')) { string a = s.Trim(); for (int i = 0; i < kapali.Length; i++) if (string.Equals(((Yeni)i).ToString(), a, StringComparison.OrdinalIgnoreCase)) kapali[i] = true; } }
    }

    // ---------- Vurus hissi ----------

    /// <summary>Her silahin kendi tepmesi, sesi ve titresimi.</summary>
    public struct SilahHissi
    {
        public float tepme, yan, sars, perde; public int titre;   // derece yukari, derece yana, sarsinti, ses perdesi, titresim (-1 yok)
        static SilahHissi H(float t, float y, float s, float p, int v) { return new SilahHissi { tepme = t, yan = y, sars = s, perde = p, titre = v }; }
        static readonly SilahHissi[] tablo =
        {
            H(1.5f, 0.25f, 0.14f, 1.00f, 0), H(4.2f, 0.7f, 0.55f, 1.00f, 1), H(0.62f, 0.22f, 0.12f, 1.00f, -1), H(0.36f, 0.24f, 0.09f, 1.00f, -1),
            H(0.45f, 0.14f, 0.07f, 1.00f, -1), H(5.0f, 0.9f, 0.70f, 0.90f, 1), H(0.27f, 0.30f, 0.08f, 1.22f, -1), H(3.4f, 0.5f, 0.42f, 1.08f, 1),
            H(4.8f, 1.0f, 0.65f, 0.84f, 1), H(0.80f, 0.42f, 0.18f, 0.88f, -1), H(4.4f, 0.4f, 0.60f, 1.00f, 1), H(3.8f, 0.6f, 0.45f, 1.20f, 1),
            H(0.30f, 0.16f, 0.16f, 1.00f, 0), H(0.55f, 0.50f, 0.26f, 1.00f, 0), H(6.0f, 0.8f, 0.95f, 1.00f, 2), H(7.5f, 1.0f, 1.35f, 1.00f, 2),
        };
        public static SilahHissi Al(int no) { return tablo[Mathf.Clamp(no, 0, tablo.Length - 1)]; }
    }

    /// <summary>Nisan yardimi: 0 kapali, 1 hafif, 2 guclu. Hizli silahta genis, durbunluda dar.</summary>
    public static class NisanKurali
    {
        public static readonly string[] Ad = { "KAPALI", "HAFİF", "GÜÇLÜ" };
        /// <summary>Hedefin yanindan gecerken parmagin yavaslamasi.</summary>
        public static float Surtunme(int d) { return d <= 0 ? 1f : d == 1 ? 0.85f : 0.66f; }
        /// <summary>Atisin hedefe donecegi en buyuk aci.</summary>
        public static float Aci(int d, float taban, float gorus, float saniyedeAtis)
        {
            if (d <= 0) return 0f; float k = gorus < 18f ? 0.6f : saniyedeAtis >= 10f ? 1.2f : 1f; return taban * k * (d == 1 ? 1f : 1.6f);
        }
    }

    /// <summary>
    /// Nisani hedefte tutamayan oyuncuya yardim kendiliginden guclenir, tutmaya baslayinca geri cekilir.
    /// Olcu: dusman nisanin yakinindayken nisanin 3 derece icinde kaldigi sure payi.
    /// </summary>
    public static class OtoNisan
    {
        public const float Iyi = 0.45f, Kotu = 0.20f, Sure = 30f, EnCok = 0.9f;
        public static float Guncelle(float ort, bool ustunde, float dt) { return Mathf.Lerp(ort, ustunde ? 1f : 0f, 1f - Mathf.Exp(-dt / Sure)); }
        /// <summary>0 yardim yok, 1 tam ek yardim.</summary>
        public static float Ek(float ort) { return Mathf.Clamp01((Iyi - ort) / (Iyi - Kotu)); }
        /// <summary>Nisan tutturamayan oyuncu catismada uzun kalir: dusman hasari biraz azalir, uyarisi uzar (Akilli zorluk acikken).</summary>
        public static float Hasar(float ort) { return 1f - 0.30f * Ek(ort); }
        public static float Uyari(float ort) { return 1f + 0.25f * Ek(ort); }
        public static float Aci(float aci, int duzey, float ort) { return duzey <= 0 ? aci : Mathf.Max(aci, aci * (1f + EnCok * Ek(ort) * (duzey == 1 ? 1f : 0.25f))); }
        public static float Surtunme(float s, int duzey, float ort) { return duzey <= 0 ? s : Mathf.Min(s, Mathf.Lerp(s, 0.6f, Ek(ort))); }
    }

    /// <summary>
    /// Egmeyi hic kullanmayan oyuncuya gemi kendisi birkac kez yatip nasil oldugunu gosterir. Bir kez egince biter.
    /// </summary>
    public class EgmeOrnegi
    {
        public const float Ilk = 16f, Ara = 20f, Sure = 2.8f, Aci = 15f; public const int EnCok = 3;
        float bekle = Ilk, t = -1f, yon; public int Sayi { get; private set; } public bool Yatiyor { get { return t >= 0f; } }
        public void Reset() { bekle = Ilk; t = -1f; Sayi = 0; }
        /// <summary>Gereken: iki kez egmeden bolum bitirmis ya da bu bolumu egmeden kaybetmis olmak.</summary>
        public static bool Gerek(int egmesiz, bool egmedenKaybetti) { return egmesiz >= 2 || egmedenKaybetti; }
        /// <summary>taraf: dusmanin yigildigi kenar (-1, 1), 0 uygun degil. Donen deger geminin yatisi (derece).</summary>
        public float Tick(float dt, int taraf, out bool basladi)
        {
            basladi = false;
            if (t >= 0f) { t += dt; if (t >= Sure) { t = -1f; bekle = Ara; return 0f; } float u = t / Sure; return yon * Aci * Mathf.Clamp01(u / 0.25f) * Mathf.Clamp01((1f - u) / 0.25f); }
            if (Sayi >= EnCok) return 0f; bekle -= dt; if (bekle > 0f || taraf == 0) return 0f; t = 0f; yon = taraf; Sayi++; basladi = true; return 0f;
        }
    }

    // ---------- Akin arasi guc karti ----------

    public enum KosuGucu { SekenMermi, AgirOmurga, KafaAvcisi, BarutluUc, HizliTetik, GenisSarjor, HafifBot, ZirhDelen, SonNefes, DenizKurdu, BombaKemeri }
    /// <summary>Yalniz bu kosuda gecerli gucler. Uc karttan biri secilir; ayni guc en cok iki kez alinir.</summary>
    public class KosuGucleri
    {
        public const int EnCok = 2; public static readonly int Adet = Enum.GetValues(typeof(KosuGucu)).Length;
        public readonly int[] sahip = new int[Adet]; public int Secilen { get { int n = 0; foreach (int i in sahip) n += i; return n; } }
        public static readonly string[] Ad_ = { "SEKEN MERMİ", "AĞIR OMURGA", "KAFA AVCISI", "BARUTLU UÇ", "HIZLI TETİK", "BOL MERMİ", "HAFİF BOT", "ZIRH DELEN", "SON NEFES", "DENİZ KURDU", "BOMBA KEMERİ" };
        public static readonly string[] Not_ = { "Vurduğun mermi yakındaki düşmana seker", "Gemi yatınca düşman %35 hızlı kayar", "Kafadan indirince 8 can gelir", "Her dört düşmandan biri patlayarak düşer", "Silahlar %20 hızlı ateş eder", "Şarjörlere %35 fazla mermi", "%12 hızlı koşarsın", "Bütün silahlarda %20 fazla hasar", "Öldüğünde bir kez %40 canla kalkarsın", "Denize döktüğün her düşman 5 can verir", "Hemen 2 el bombası, sonra her akında 1" };
        /// <summary>Kart resmi: odul fotograflarindan.</summary>
        public static readonly string[] Foto = { "odul_mermi", "guc_0", "odul_tabanca", "guc_3", "guc_4", "guc_1", "odul_bot", "odul_tufek", "guc_2", "guc_5", "odul_bomba" };
        public int this[KosuGucu k] { get { return sahip[(int)k]; } }
        public void Reset() { Array.Clear(sahip, 0, sahip.Length); }

        /// <summary>Kariyerde ilk akindan sonra, sonra iki akinda bir; hikayede 4. bolumden sonra bir kez, ikinci akindan once.</summary>
        public static bool Zamani(bool kariyer, int bolum, int biten) { return kariyer ? biten == 1 || biten > 1 && biten % 2 == 1 : bolum >= 3 && biten == 1; }
        /// <summary>Uc farkli kart; dolmus olan ve o an ise yaramayan gelmez.</summary>
        public KosuGucu[] Kartlar(System.Random r)
        {
            List<int> l = new List<int>(); for (int i = 0; i < Adet; i++) if (sahip[i] < (i == (int)KosuGucu.SonNefes ? 1 : EnCok)) l.Add(i);
            int n = Math.Min(3, l.Count); KosuGucu[] k = new KosuGucu[n]; for (int i = 0; i < n; i++) { int j = r.Next(l.Count); k[i] = (KosuGucu)l[j]; l.RemoveAt(j); } return k;
        }
        public void Al(KosuGucu k) { sahip[(int)k]++; }
        public float Hasar { get { return 1f + 0.20f * this[KosuGucu.ZirhDelen]; } }
        public float Atis { get { return 1f + 0.20f * this[KosuGucu.HizliTetik]; } }
        public float Kosu { get { return 1f + 0.12f * this[KosuGucu.HafifBot]; } }
        public float Kayma { get { return 1f + 0.35f * this[KosuGucu.AgirOmurga]; } }
        public float KafaCan { get { return 8f * this[KosuGucu.KafaAvcisi]; } }
        public float DenizCan { get { return 5f * this[KosuGucu.DenizKurdu]; } }
        public float Sekme { get { return 0.45f * this[KosuGucu.SekenMermi]; } }   // seken merminin hasar payi
        public int PatlamaHer { get { int n = this[KosuGucu.BarutluUc]; return n == 0 ? 0 : n == 1 ? 4 : 2; } }
    }

    // ---------- Silah ustaligi ----------

    /// <summary>Silahi kullandikca acilir: 60 dusmanda CP, 250'de altin, 800'de kara elmas kaplama. Yalniz gorunus.</summary>
    public static class UstalikKurali
    {
        public const int Altin = 25, Elmas = 26, Cp = 200; public static readonly int[] Esik = { 60, 250, 800 };
        public static readonly string[] Ad = { "ACEMİ", "TECRÜBELİ", "ALTIN USTA", "KARA ELMAS" };
        public static int Kademe(int olum) { int k = 0; for (int i = 0; i < Esik.Length; i++) if (olum >= Esik[i]) k = i + 1; return k; }
        /// <summary>Siradaki kademeye giden yol (0..1).</summary>
        public static float Yol(int olum) { int k = Kademe(olum); if (k >= Esik.Length) return 1f; int a = k == 0 ? 0 : Esik[k - 1]; return Mathf.Clamp01((olum - a) / (float)(Esik[k] - a)); }
        public static bool Acik(int kaplama, int olum) { return kaplama == Altin ? Kademe(olum) >= 2 : kaplama != Elmas || Kademe(olum) >= 3; }
    }

    // ---------- Kendini ayarlayan zorluk ----------

    /// <summary>
    /// Oyuncu rahat kazandikca dusman biraz sertlesir, zorlanınca eski haline doner. Odul degismez, Ayarlar'dan kapatilir.
    /// Kaybedene yardim ayri kuraldadir (Yardim).
    /// </summary>
    public static class AkilliZorluk
    {
        public const int EnCok = 8;
        /// <summary>can: bitirirken kalan oran, hasar: alinan toplam / en cok can.</summary>
        public static int Kazandi(int k, float hasarOrani, bool ilkDeneme) { return Mathf.Clamp(k + (!ilkDeneme ? 0 : hasarOrani < 0.2f ? 2 : hasarOrani < 0.45f ? 1 : hasarOrani > 0.9f ? -1 : 0), 0, EnCok); }
        public static int Kaybetti(int k) { return Mathf.Clamp(k - 2, 0, EnCok); }
        public static float Hasar(int k) { return 1f + 0.10f * k; }
        public static float Can(int k) { return 1f + 0.05f * k; }
        public static float Uyari(int k) { return 1f - 0.04f * k; }
        public static float Aralik(int k) { return 1f - 0.05f * k; }
        public static int Canli(int k) { return k / 3; }
    }

    // ---------- Egme hunerleri ----------

    /// <summary>Gemiyi ustaca kullanana ek puan: tek yatista kalabalik, dalgayla ayni yon, bombayla ya da varille denize.</summary>
    public class Huner
    {
        public int Sayi, buEgim; int egimNo = -1; public void Reset() { Sayi = buEgim = 0; egimNo = -1; }
        public const int CpBasi = 5, CpEnCok = 50; public int Cp { get { return Math.Min(CpEnCok, Sayi * CpBasi); } }
        /// <summary>Denize dusen dusmanin huneri; yoksa null. puan: eklenecek ham puan.</summary>
        public string Dustu(int egim, bool yatik, bool dalgayla, bool patlamayla, bool havada, out int puan)
        {
            if (egim != egimNo) { egimNo = egim; buEgim = 0; } if (yatik) buEgim++; string s = null; puan = 0;
            if (buEgim == 3) { s = "ÜÇÜ BİRDEN"; puan = 300; } else if (buEgim == 5) { s = "GÜVERTEYİ SÜPÜRDÜN"; puan = 700; }
            else if (havada) { s = "HAVADA VURDUN"; puan = 200; } else if (patlamayla) { s = "DENİZE UÇURDUN"; puan = 150; } else if (dalgayla && yatik) { s = "DALGAYLA BİRLİKTE"; puan = 120; }
            if (s != null) Sayi++; return s;
        }
    }

    /// <summary>Kaybedene ne kadar yaklastigini soyler.</summary>
    public static class AzKaldi
    {
        public static string Yazi(float oran) { return oran >= 0.85f ? "ÇOK AZ KALMIŞTI" : oran >= 0.6f ? "YARIDAN FAZLASI BİTTİ" : oran >= 0.3f ? "ISINDIN, DEVAM" : "DAHA YENİ BAŞLADIN"; }
    }
}
