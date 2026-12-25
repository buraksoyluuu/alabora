using System;
using UnityEngine;

namespace Alabora
{
    /// <summary>Ozel oyun modlari. Sira kayitta kullanilir, degistirilmez; yenisi sona eklenir.</summary>
    public enum OzelMod { Isyan, TekMermi, Merdiven, Karartma, Batan, Fitil, Borda }

    /// <summary>
    /// Ozel oyun: her modda sonu gelmeyen bolumler. Ilk on bolumun gorevi elle yazildi, sonrasi kuralla uretilir.
    /// Her 5. bolumde Kaptan, her 10 bolumde bir yeni kural (firtina, gece, pusu) gelir. Zorluk bir tavanda durur.
    /// </summary>
    public static class OzelKurali
    {
        public const int Taban = 1000, Adet = 7, Aralik = 100000, EnCok = 9999;
        public static readonly string[] Ad = { "İSYAN", "TEK MERMİ", "SİLAH MERDİVENİ", "KARARTMA", "BATAN GEMİ", "FİTİL", "BORDA" };
        public static readonly string[] Not =
        {
            "Dümen Kaptan'da, gemiyi o yatırıyor. Siren çalınca TUTUN. Dümene ulaş, gemiyi geri al.",
            "Şarjörde tek mermi var. Vurduğun ölür ve mermin geri gelir. Iskalarsan doldurursun.",
            "Her üç düşmanda silahın değişir. Çok hasar alırsan bir basamak düşersin.",
            "Işık yok. Dürbünün ısıyı görür ama pili çabuk biter.",
            "Kıç batıyor, su güverteyi yutuyor. Yukarı kaç, pompaları çalıştır.",
            "Güverteye fitilli variller düşüyor. Yanında durup söndür ya da EĞ ile denize yuvarla.",
            "Düşman botu yanaşıp asker çıkarıyor. Damındaki yakıtı vur, botu batır."
        };
        /// <summary>Kac bolum gecilince acilir.</summary>
        public static readonly int[] Acilis = { 3, 3, 5, 6, 8, 8, 9 };
        public static bool Acik(SaveData s, int mod) { return s.unlocked > Acilis[mod]; }

        // ---------- Numara: mod ve bolum tek sayida ----------

        public static int No(int mod, int n) { return Taban + mod * Aralik + Mathf.Clamp(n, 1, EnCok); }
        public static bool Mu(int index) { return index >= Taban; }
        public static int ModNo(int index) { return (index - Taban) / Aralik; }
        public static int BolumNo(int index) { return (index - Taban) % Aralik; }

        // ---------- Gorevler ----------

        struct G { public Hedef h; public int s, hasar; public G(Hedef a, int b, int c = 0) { h = a; s = b; hasar = c; } }
        static readonly Hedef I = Hedef.Indir, D = Hedef.DenizeDok, S = Hedef.HayattaKal, K = Hedef.KaptanAvi, M = Hedef.Merdiven, F = Hedef.Fitil, B = Hedef.Borda;
        static readonly G[][] ilkOn =
        {
            new[] { new G(I, 10), new G(D, 5), new G(S, 45), new G(I, 16), new G(K, 1), new G(D, 8), new G(I, 14, 60), new G(S, 60), new G(I, 25), new G(K, 1) },
            new[] { new G(I, 10), new G(I, 14), new G(S, 45), new G(I, 14, 60), new G(K, 1), new G(D, 7), new G(I, 22), new G(S, 60), new G(I, 18, 45), new G(K, 1) },
            new[] { new G(M, 4), new G(M, 4), new G(M, 5), new G(M, 5), new G(K, 1), new G(M, 6), new G(M, 6), new G(M, 7), new G(M, 7), new G(K, 1) },
            new[] { new G(I, 10), new G(S, 45), new G(I, 15), new G(D, 6), new G(K, 1), new G(I, 14, 60), new G(S, 60), new G(I, 25), new G(D, 10), new G(K, 1) },
            new[] { new G(S, 45), new G(I, 12), new G(D, 7), new G(S, 60), new G(K, 1), new G(I, 20), new G(S, 75), new G(D, 10), new G(I, 25), new G(K, 1) },
            new[] { new G(F, 3), new G(F, 4), new G(S, 60), new G(F, 5), new G(K, 1), new G(F, 6), new G(I, 20), new G(F, 7), new G(S, 75), new G(K, 1) },
            new[] { new G(B, 1), new G(I, 14), new G(B, 2), new G(S, 60), new G(K, 1), new G(B, 2), new G(I, 22), new G(B, 3), new G(D, 10), new G(K, 1) },
        };

        /// <summary>0..1: 40. bolum dolaylarinda tavana yaklasir, sonra artmaz.</summary>
        public static float Zor(int n) { return 1f - Mathf.Exp(-(n - 1) / 13f); }

        static G Gorev(int mod, int n)
        {
            G[] t = ilkOn[Mathf.Clamp(mod, 0, ilkOn.Length - 1)]; if (n <= 10) return t[n - 1];
            G g = t[(n - 1) % 10]; float z = Zor(n);
            switch (g.h)
            {
                case Hedef.Indir: g.s = g.hasar > 0 ? Mathf.RoundToInt(16f + 10f * z) : Mathf.RoundToInt(22f + 18f * z) + n % 3; if (g.hasar > 0) g.hasar = Mathf.RoundToInt(60f - 25f * z); break;
                case Hedef.DenizeDok: g.s = Mathf.RoundToInt(8f + 8f * z); break;
                case Hedef.HayattaKal: g.s = 60 + 15 * Mathf.RoundToInt(4f * z); break;
                case Hedef.Fitil: g.s = 6 + Mathf.RoundToInt(6f * z); break;
                case Hedef.Borda: g.s = 2 + Mathf.RoundToInt(2f * z); break;
                case Hedef.Merdiven: g.s = Mathf.Min(EnUzunMerdiven, 7 + (n - 1) / 10); break;
            }
            return g;
        }

        // ---------- Her on bolumde bir eklenen kural ----------

        public static int Kural(int n) { int b = (n - 1) / 10; return b == 0 ? 0 : b <= 3 ? 1 << (b - 1) : new[] { 5, 3, 6, 7 }[(b - 4) % 4]; }
        public const int Firtina = 1, Gece = 2, Pusu = 4;
        public static string KuralAd(int n)
        {
            int k = Kural(n); if (k == 0) return ""; string s = ""; if ((k & Firtina) != 0) s = "FIRTINA"; if ((k & Gece) != 0) s += (s.Length > 0 ? ", " : "") + "GECE"; if ((k & Pusu) != 0) s += (s.Length > 0 ? ", " : "") + "PUSU"; return s;
        }
        public static bool YeniKural(int n) { return n > 1 && (n - 1) % 10 == 0; }

        // ---------- Bolum ----------

        static LevelCfg son; static int sonNo = -1;
        /// <summary>Ayni numara her zaman ayni bolumu verir.</summary>
        public static LevelCfg Bolum(int index)
        {
            if (sonNo == index && son != null) return son;
            int mod = ModNo(index), n = BolumNo(index); G g = Gorev(mod, n); float z = Zor(n); int kural = Kural(n); OzelMod m = (OzelMod)mod;
            int yer = m == OzelMod.Borda ? 0 : m == OzelMod.Batan ? ((n - 1) / 2) % 2 * 2 : ((n - 1) / 2) % 3;   // borda ve batan gemi acik deniz ister
            bool ada = yer == 1, gece = m == OzelMod.Karartma, kaptan = g.h == Hedef.KaptanAvi;
            LevelCfg l = new LevelCfg
            {
                title = Ad[mod], width = 11f, length = 34f, seed = 7000 + mod * 577 + n * 31, mekan = yer, yagmur = yer == 0 || yer == 1 && (kural & Firtina) != 0, barrels = 2 + n % 4, shotgun = true,
                hareket = Mathf.Lerp(0.7f, 1f, z), hedef = g.h, hedefSayi = g.s, hasarSinir = g.hasar, gece = gece || (kural & Gece) != 0, pusu = (kural & Pusu) != 0,
                dalgaAralik = m == OzelMod.Isyan ? 0f : (kural & Firtina) != 0 ? 13f : n >= 4 && n % 3 == 0 ? 19f : 0f,
                hava = yer == 2 ? 13 + n % 3 : ada ? 6 + n % 6 : n % 5, canK = Mathf.Lerp(0.95f, 1.5f, z), iadeK = Mathf.Lerp(1f, 0.35f, z), hasarK = Mathf.Lerp(0.85f, kaptan || m == OzelMod.TekMermi ? 2.0f : 2.6f, z) * (m == OzelMod.TekMermi ? 1.3f : m == OzelMod.Isyan ? 0.8f : 1f), kaptanK = Mathf.Lerp(0.55f, 1.8f, z), uyariK = Mathf.Lerp(1.05f, 0.68f, z), canliEk = Mathf.RoundToInt((kaptan ? 6f : 9f) * z), kancaHer = n < 6 ? 0 : z < 0.55f ? 4 : z < 0.85f ? 3 : 2, zipkinHer = yer == 2 && n >= 8 && m != OzelMod.Isyan ? (z < 0.6f ? 6 : 4) : 0
            };
            // Tek mermi: can carpani silahin tek atista oldurmesini bozmasin
            if (m == OzelMod.TekMermi) l.canK = 1f;
            int adam = g.h == Hedef.Indir ? g.s + 3 : g.h == Hedef.DenizeDok ? g.s * 3 : g.h == Hedef.HayattaKal ? g.s + 10 : g.h == Hedef.Merdiven ? g.s * 7 : g.h == Hedef.Fitil ? g.s * 6 : g.h == Hedef.Borda ? g.s * 14 : 0; float ara = Mathf.Lerp(2.8f, 0.7f, z);
            if (kaptan)
            {
                int e = 4 + Mathf.RoundToInt(6f * z); l.waves = new[] { Dalga(e, n, ara, yer > 0, 0), Dalga(e, n + 1, ara, yer > 0, 1), Dalga(e + 2, n + 2, ara, yer > 0, 0) }; l.waves[1].kaptan = 1;
            }
            else
            {
                int boy = 7 + Mathf.RoundToInt(7f * z), d = Mathf.Max(1, Mathf.CeilToInt(adam / (float)boy)); l.waves = new WaveCfg[d];
                for (int i = 0; i < d; i++) l.waves[i] = Dalga(boy, n + i, ara, yer > 0, i);
                if (n >= 7 && n % 4 == 3) l.waves[Mathf.Min(1, d - 1)].komutan = 1;
            }
            // Batan gemide arkadan su gelir: pusu yok. Bordada askerlerin cogu bottan cikar.
            if (m == OzelMod.Batan) { l.pusu = false; l.dalgaAralik = 0f; }
            if (m == OzelMod.Borda && !kaptan) foreach (WaveCfg w in l.waves) w.interval += 0.8f;
            son = l; sonNo = index; return l;
        }

        /// <summary>Bir akinin karisimi: once kosucu ve asker; kalkanli 3., miknatisli 6., nisanci (adada) 6. bolumden sonra.</summary>
        static WaveCfg Dalga(int adam, int n, float ara, bool ada, int sira)
        {
            int kalkan = n >= 3 ? Mathf.Min(4, 1 + n / 10) : 0, mik = n >= 6 && n % 2 == 0 ? 1 + (n > 25 ? 1 : 0) : 0, kalan = Mathf.Max(2, adam - kalkan - mik), asker = Mathf.RoundToInt(kalan * (n % 2 == 0 ? 0.65f : 0.5f));
            return new WaveCfg(kalan - asker, kalkan, mik, asker, ara, sira == 0 ? 2.2f : 1.4f) { nisanci = ada && n >= 6 && sira % 3 == 1 ? (n > 20 ? 2 : 1) : 0 };
        }

        public static string HedefAd(LevelCfg c)
        {
            switch (c.hedef)
            {
                case Hedef.Indir: return c.hedefSayi + " düşman indir" + (c.hasarSinir > 0 ? ", en çok " + c.hasarSinir + " hasar al" : "");
                case Hedef.DenizeDok: return c.hedefSayi + " düşmanı denize dök";
                case Hedef.HayattaKal: return c.hedefSayi + " saniye dayan";
                case Hedef.KaptanAvi: return "Kaptan'ı yen";
                case Hedef.Merdiven: return c.hedefSayi + " basamağı çık";
                case Hedef.Fitil: return c.hedefSayi + " fitili söndür";
                case Hedef.Borda: return c.hedefSayi + " botu batır";
                default: return "Hepsini temizle";
            }
        }

        /// <summary>Ileri bolumlerde EG tek basina yetmesin: askerlerin bir bolumu kancalidir.</summary>
        public static bool Kancali(EnemyKind k, int her, int sira) { return her > 0 && (k == EnemyKind.Asker || k == EnemyKind.Kosucu) && sira % her == her - 1; }

        // ---------- Odul ----------

        /// <summary>Ilk gecis: 32 CP'den baslar, 20. bolumde 70'te durur; Kaptan +60. Tekrar oynamak 10 CP.</summary>
        public static int Cp(int n, bool ilk, bool kaptan) { return ilk ? 30 + 2 * Mathf.Min(n, 20) + (kaptan ? 60 : 0) : 10; }

        // ---------- Silah merdiveni ----------

        public const int BasamakAdam = 3, EnUzunMerdiven = 10; public const float DusmeHasari = 45f;
        static readonly int[] merdiven = { 2, 1, 3, Cephane.Golge, Cephane.Cekic, Cephane.Ari, Cephane.Mizrak, Cephane.Lodos, Cephane.Firtina, Cephane.Kraken, Cephane.Akrep };
        /// <summary>Basamaklardaki silahlar; son basamak hep keskin tabanca. Her bolum baska silahtan baslar.</summary>
        public static int[] Merdiven(int n, int boy)
        {
            int[] r = new int[Mathf.Clamp(boy, 2, EnUzunMerdiven)]; int b = n * 3 % merdiven.Length; for (int i = 0; i < r.Length - 1; i++) r[i] = merdiven[(b + i) % merdiven.Length]; r[r.Length - 1] = 0; return r;
        }
    }

    /// <summary>Silah merdiveninde bulunulan yer.</summary>
    public class MerdivenModel
    {
        public readonly int[] silah; public int Basamak, Adam; float hasar; public MerdivenModel(int[] s) { silah = s; }
        public bool Bitti { get { return Basamak >= silah.Length; } } public int Silah { get { return silah[Mathf.Min(Basamak, silah.Length - 1)]; } }
        /// <summary>true: bir basamak cikildi.</summary>
        public bool Indirdi() { if (Bitti || ++Adam < OzelKurali.BasamakAdam) return false; Adam = 0; hasar = 0f; Basamak++; return true; }
        /// <summary>true: bir basamak dusuldu. Ilk basamakta yalniz sayac sifirlanir.</summary>
        public bool Hasar(float v) { if (Bitti) return false; hasar += v; if (hasar < OzelKurali.DusmeHasari) return false; hasar = 0f; Adam = 0; if (Basamak == 0) return false; Basamak--; return true; }
    }

    /// <summary>
    /// ISYAN: Kaptan gemiyi sirayla sagdan soldan yatirir. Once siren, sonra yatis. Oyuncu dumeni 3 saniye tutarsa
    /// gemi bir sure onundur; sure bitince Kaptan yeniden alir.
    /// </summary>
    public class IsyanModel
    {
        public const float Siren = 1.3f, Yatis = 2.6f, DumenSure = 2.5f, DumenBekle = 9f; public readonly float ara, aci, sende; readonly System.Random r; float t, bekle; public float Yon = 1f, Tutus, Sende; public int Sayi;
        public IsyanModel(int n, int tohum) { float z = OzelKurali.Zor(n); ara = Mathf.Lerp(8.5f, 5.5f, z) * ((OzelKurali.Kural(n) & OzelKurali.Firtina) != 0 ? 0.8f : 1f); aci = Mathf.Lerp(14f, 18f, z); sende = Mathf.Lerp(14f, 10f, z); r = new System.Random(tohum); t = -5f; Yon = r.NextDouble() < 0.5 ? -1f : 1f; }
        public bool Uyariyor { get { return Sende <= 0f && t >= 0f && t < Siren; } } public bool Yatiyor { get { return Sende <= 0f && t >= Siren; } }
        /// <summary>Dumen tutulabilir mi (sende degil ve bekleme bitti).</summary>
        public bool DumenAcik { get { return Sende <= 0f && bekle <= 0f; } } public float Bekle { get { return bekle; } }
        /// <summary>Saga (+x) derece. yeni: siren bu adimda basladi; aldi: dumen bu adimda oyuncuya gecti; bitti: Kaptan geri aldi.</summary>
        public float Tick(float dt, bool dumende, out bool yeni, out bool aldi, out bool bitti)
        {
            yeni = aldi = bitti = false;
            if (Sende > 0f) { Sende -= dt; if (Sende <= 0f) { Sende = 0f; bekle = DumenBekle; t = -2f; bitti = true; } return 0f; }
            if (bekle > 0f) bekle -= dt;
            Tutus = dumende && DumenAcik ? Tutus + dt : Mathf.Max(0f, Tutus - dt * 0.7f); if (Tutus >= DumenSure) { Tutus = 0f; Sende = sende; aldi = true; return 0f; }
            float once = t; t += dt; if (once < 0f && t >= 0f) { yeni = true; Sayi++; } if (t < Siren) return 0f;
            if (t < Siren + Yatis) return Yon * aci * Mathf.Min(1f, 1.6f * Mathf.Sin(Mathf.PI * (t - Siren) / Yatis));
            t = -ara * (0.85f + 0.3f * (float)r.NextDouble()); Yon = r.NextDouble() < 0.65 ? -Yon : Yon; return 0f;
        }
    }

    /// <summary>BATAN GEMI: su kictan (-z) one dogru ilerler. Pompa calistirilinca geri cekilir.</summary>
    public class BatanModel
    {
        public const float PompaSure = 2.2f, PompaBekle = 15f, Cekilme = 8f; public readonly float hiz, yatma, bas, son; public float Su; float cek; public readonly float[] bekle = new float[2], tutus = new float[2];
        /// <summary>bas: suyun basladigi yer, son: varabilecegi en ileri yer (guvertenin ucunda hep kuru yer kalir).</summary>
        public BatanModel(int n, float yariBoy) { float z = OzelKurali.Zor(n); hiz = Mathf.Lerp(0.24f, 0.48f, z); yatma = Mathf.Lerp(4.5f, 6.5f, z); bas = -yariBoy - 1.5f; son = yariBoy - 7f; Su = bas; }
        public bool PompaAcik(int i) { return bekle[i] <= 0f; }
        /// <summary>pompada: oyuncunun yanindaki pompa (-1 yok). Donen: bu adimda calisan pompa (-1 yok).</summary>
        public int Tick(float dt, int pompada)
        {
            int r = -1; for (int i = 0; i < 2; i++) { if (bekle[i] > 0f) bekle[i] -= dt; tutus[i] = i == pompada && PompaAcik(i) ? tutus[i] + dt : Mathf.Max(0f, tutus[i] - dt); if (tutus[i] >= PompaSure) { tutus[i] = 0f; bekle[i] = PompaBekle; cek += Cekilme; r = i; } }
            if (cek > 0f) { float d = Mathf.Min(cek, dt * 3.5f); cek -= d; Su = Mathf.Max(bas, Su - d); } else Su = Mathf.Min(son, Su + hiz * dt); return r;
        }
    }

    /// <summary>FITIL: varillerin gelis sikligi ve geminin dayanimi.</summary>
    public class FitilModel
    {
        public const float Sondur = 1.4f; public readonly float ara, sure; public readonly int enCok; public int Govde = 3, Sayi; float t = 3f; public FitilModel(int n) { float z = OzelKurali.Zor(n); ara = Mathf.Lerp(9f, 5f, z); sure = Mathf.Lerp(24f, 14f, z); enCok = 2 + Mathf.RoundToInt(2f * z); }
        /// <summary>true: yeni varil atilir.</summary>
        public bool Tick(float dt, int acik) { t -= dt; if (t > 0f || acik >= enCok) return false; t = ara; Sayi++; return true; }
        public bool Patladi() { Govde--; return Govde <= 0; }
    }

    /// <summary>BORDA: bot yanasir, asker cikarir, sure dolunca ayrilir ya da batar.</summary>
    public class BordaModel
    {
        public enum Hal { Yok, Yanasiyor, Bordada, Ayriliyor, Batiyor } public const float Yanas = 5f, Ayril = 4f, Bat = 5f; public readonly float canMax, kal, ara, adamAra; public Hal hal; public float t, Can, Yan = 1f; public int Batan, Sayi, Adam; public readonly int adam; readonly System.Random r; float adamT;
        public BordaModel(int n, int tohum) { float z = OzelKurali.Zor(n); canMax = Mathf.Lerp(1300f, 3600f, z); kal = Mathf.Lerp(26f, 22f, z); ara = Mathf.Lerp(7f, 3.5f, z); adamAra = Mathf.Lerp(4.2f, 2.0f, z); adam = 4 + Mathf.RoundToInt(4f * z); r = new System.Random(tohum); t = 3.5f; }
        /// <summary>0: uzakta, 1: kupestenin dibinde.</summary>
        public float Yakin { get { return hal == Hal.Yanasiyor ? 1f - t / Yanas : hal == Hal.Bordada || hal == Hal.Batiyor ? 1f : hal == Hal.Ayriliyor ? t / Ayril : 0f; } }
        /// <summary>true: bottan bir asker tirmanmaya baslar.</summary>
        public bool Tick(float dt, out bool geldi)
        {
            geldi = false; t -= dt; bool cik = false;
            switch (hal)
            {
                case Hal.Yok: if (t <= 0f) { hal = Hal.Yanasiyor; t = Yanas; Can = canMax; Adam = 0; Sayi++; Yan = Sayi == 1 ? 1f : r.NextDouble() < 0.7 ? -Yan : Yan; geldi = true; } break;
                case Hal.Yanasiyor: if (t <= 0f) { hal = Hal.Bordada; t = kal; adamT = 0.3f; } break;
                case Hal.Bordada: adamT -= dt; if (adamT <= 0f && Adam < adam) { adamT = adamAra; cik = true; } if (t <= 0f) { hal = Hal.Ayriliyor; t = Ayril; } break;
                default: if (t <= 0f) { hal = Hal.Yok; t = ara; } break;
            }
            return cik;
        }
        public bool Vurulur { get { return hal == Hal.Yanasiyor || hal == Hal.Bordada || hal == Hal.Ayriliyor; } }
        /// <summary>true: bu vurusla batti.</summary>
        public bool Hasar(float v) { if (!Vurulur) return false; Can -= v; if (Can > 0f) return false; Can = 0f; hal = Hal.Batiyor; t = Bat; Batan++; return true; }
    }

    /// <summary>KARARTMA: durbundeki isi goruntusunun pili. Biterse yeniden dolana kadar acilmaz.</summary>
    public class PilModel
    {
        public const float Omur = 7f, Dolum = 9f; float v = 1f; bool bos; public float Deger { get { return v; } } public bool Bos { get { return bos; } }
        /// <summary>true: isi goruntusu acik.</summary>
        public bool Tick(float dt, bool istek) { bool a = istek && !bos; v = Mathf.Clamp01(v + (a ? -dt / Omur : dt / Dolum)); if (v <= 0f) bos = true; else if (v >= 0.4f) bos = false; return a && v > 0f; }
        public void Doldur(float p) { v = Mathf.Clamp01(v + p); if (v >= 0.4f) bos = false; }
    }
}
