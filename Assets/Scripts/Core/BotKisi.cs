namespace Alabora
{
    /// <summary>Deneme botunun oynayis tipi. Yas ve aliskanlik farklarini tepki, nisan, hareket ve egme kullanimiyla taklit eder.</summary>
    public class BotKisi
    {
        public string ad;
        public float tepki;        // yeni dusmani fark etme (sn)
        public float donus;        // en hizli donus (derece/sn)
        public float hata;         // nisan titremesi carpani
        public float egme;         // enerji dolunca egme olasiligi
        public float yanlis;       // yanlis yone egme olasiligi
        public float hareket;      // hareket etme payi

        public BotKisi(string ad, float tepki, float donus, float hata, float egme, float yanlis, float hareket)
        { this.ad = ad; this.tepki = tepki; this.donus = donus; this.hata = hata; this.egme = egme; this.yanlis = yanlis; this.hareket = hareket; }

        public static readonly BotKisi Olagan = new BotKisi("Olagan", 0f, 150f, 1f, 1f, 0f, 1f);

        public static readonly BotKisi[] Hepsi =
        {
            new BotKisi("8 yas acemi",            0.9f,  70f, 2.2f, 0.35f, 0.35f, 0.3f),
            new BotKisi("10 yas heyecanli",       0.5f, 130f, 2.0f, 0.95f, 0.30f, 0.9f),
            new BotKisi("12 yas hizli",           0.35f, 170f, 1.2f, 0.70f, 0.10f, 0.8f),
            new BotKisi("15 yas usta",            0.2f, 260f, 0.6f, 0.90f, 0.02f, 1f),
            new BotKisi("Yetiskin ara sira",      0.6f,  90f, 1.4f, 0.40f, 0.15f, 0.5f),
            new BotKisi("Egmeyi kesfetmeyen",     0.5f, 120f, 1.3f, 0f,    0f,    0.6f),
            new BotKisi("Yalniz egen",            0.8f,  60f, 3.0f, 1f,    0.10f, 0.4f),
        };
    }
}
