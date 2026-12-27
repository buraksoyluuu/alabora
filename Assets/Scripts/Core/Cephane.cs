using System;
using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>Bir silahin nasil alindigi. Oyun: bolum odulu, Cp: oyun parasi, Para: gercek para.</summary>
    public enum Edinme { Oyun, Cp, Para, Basari }

    /// <summary>Silah kimligi. Ilk dordu bolum odulleridir; otekiler ayni yuvada (govdede) onlarin yerine takilir.</summary>
    public class SilahTanim
    {
        public int no, yuva; public string ad, not, kod; public Edinme yol; public int fiyat;   // Cp ise CP; Para ise urun kodu kullanilir
        public bool ustun;                       // CP silahlarindan daha guclu: satista acikca yazilir
        public WeaponCfg ayar;                   // null ise yuvanin asil silahi
        public float savur;                      // isabette geriye itme (m/sn); 0 itmez
        public bool deler, patlar, yakar, sessiz;
        public bool Ultra { get { return yuva == UltraKurali.Yuva; } }
    }

    public enum EklentiTur { Nisangah, Dipcik, Tutamak, Namlu, Sarjor }

    /// <summary>Silah eklentisi: bir artisi, bir eksisi vardir. Hicbiri hasari artirmaz.</summary>
    public class EklentiTanim { public int no; public EklentiTur tur; public string ad, arti, eksi, kod; public int fiyat; }

    public enum GiysiTur { Kamuflaj, Kask, Yelek, Eldiven, Kaplama }

    /// <summary>Giyim ve silah kaplamasi. Yelekler disinda yalniz gorunustur.</summary>
    public class GiysiTanim { public int no; public GiysiTur tur; public string ad, not, kod; public Edinme yol; public int fiyat; public Color renk = Color.white; public int desen = -1; }

    /// <summary>Oyundaki butun silah, eklenti ve giyim listesi.</summary>
    public static class Cephane
    {
        public const int Golge = 4, Cekic = 5, Ari = 6, Mizrak = 7, Lodos = 8, Firtina = 9, Kraken = 10, Akrep = 11, Poseidon = 12, Kasirga = 13, Capa = 14, Simsek = 15;

        public static readonly SilahTanim[] Silahlar =
        {
            new SilahTanim { no = 0, yuva = 0, ad = "KESKİN TABANCA", not = "Kafadan tek kurşun", kod = "tabanca", yol = Edinme.Oyun },
            new SilahTanim { no = 1, yuva = 1, ad = "POMPALI", not = "Yakında tek atış", kod = "pompali", yol = Edinme.Oyun },
            new SilahTanim { no = 2, yuva = 2, ad = "TÜFEK", not = "Her mesafede dengeli", kod = "tufek", yol = Edinme.Oyun },
            new SilahTanim { no = 3, yuva = 3, ad = "HAFİF MAKİNELİ", not = "Hızlı ateş, hızlı koşu", kod = "hafif", yol = Edinme.Oyun },
            new SilahTanim { no = Golge, yuva = 2, ad = "GÖLGE", not = "Susturuculu: düşman seni daha zor vurur", kod = "golge", yol = Edinme.Cp, fiyat = 2500, sessiz = true,
                ayar = new WeaponCfg { name = "Gölge", damage = 18f, shotsPerSecond = 6.6f, magazine = 24, reloadSeconds = 1.9f, range = 32f, hipSpread = 0.8f, gorus = 26f, tepki = 0.55f } },
            new SilahTanim { no = Cekic, yuva = 1, ad = "ÇEKİÇ", not = "Tek ağır mermi: vurduğunu geriye savurur", kod = "cekic", yol = Edinme.Cp, fiyat = 4500, savur = 3.1f,
                ayar = new WeaponCfg { name = "Çekiç", damage = 105f, shotsPerSecond = 1.05f, magazine = 6, reloadSeconds = 2f, range = 32f, fullDamageRange = 18f, kafa = 1.6f, hipSpread = 0.7f, tepki = 0.6f, gorus = 30f } },
            new SilahTanim { no = Ari, yuva = 3, ad = "ARI", not = "Saniyede 18 mermi, yakında biçer", kod = "ari", yol = Edinme.Cp, fiyat = 3500,
                ayar = new WeaponCfg { name = "Arı", damage = 11.5f, shotsPerSecond = 18f, magazine = 54, reloadSeconds = 1.5f, range = 25f, fullDamageRange = 12f, hipSpread = 1.5f, kosu = 1.24f, gorus = 34f, tepki = 1.7f } },
            new SilahTanim { no = Mizrak, yuva = 2, ad = "MIZRAK", not = "Mermisi arka arkaya üç düşmanı deler", kod = "mizrak", yol = Edinme.Para, deler = true,
                ayar = new WeaponCfg { name = "Mızrak", damage = 56f, shotsPerSecond = 2.3f, magazine = 10, reloadSeconds = 2.1f, range = 46f, hipSpread = 1.6f, gorus = 12f, kafa = 2.2f, tepki = 0.5f, kosu = 0.96f } },
            new SilahTanim { no = Lodos, yuva = 1, ad = "LODOS", not = "Geniş saçma: kalabalığı küpeşteye iter", kod = "lodos", yol = Edinme.Para, savur = 4.3f,
                ayar = new WeaponCfg { name = "Lodos", damage = 11f, pellets = 11, shotsPerSecond = 1.15f, magazine = 5, reloadSeconds = 2f, spread = 4.2f, range = 27f, fullDamageRange = 12f, tepki = 0f } },
            new SilahTanim { no = Firtina, yuva = 2, ad = "FIRTINA", not = "75 mermi, hiç susmaz; taşıması ağır", kod = "firtina", yol = Edinme.Para, ustun = true,
                ayar = new WeaponCfg { name = "Fırtına", damage = 30f, shotsPerSecond = 9f, magazine = 75, reloadSeconds = 3.2f, range = 38f, hipSpread = 1.3f, kosu = 0.9f, gorus = 28f, tepki = 1.5f } },
            new SilahTanim { no = Kraken, yuva = 1, ad = "KRAKEN", not = "Bombaatar: patlar, çevresindekileri uçurur", kod = "kraken", yol = Edinme.Para, ustun = true, patlar = true, savur = 9f,
                ayar = new WeaponCfg { name = "Kraken", damage = 140f, shotsPerSecond = 1f, magazine = 5, reloadSeconds = 2.5f, range = 40f, kosu = 0.92f, tepki = 0f, kafa = 1f } },
            new SilahTanim { no = Akrep, yuva = 0, ad = "AKREP", not = "Ağır toplu tabanca: vurduğunu tutuşturur", kod = "akrep", yol = Edinme.Para, ustun = true, yakar = true,
                ayar = new WeaponCfg { name = "Akrep", damage = 86f, shotsPerSecond = 2.5f, magazine = 6, reloadSeconds = 1.5f, range = 30f, kafa = 3f, gorus = 32f, hipSpread = 0.5f, tepki = 0.8f } },
            // ULTRA yuvasi: surekli elde durmaz, dolunca 8 saniye kullanilir
            new SilahTanim { no = Poseidon, yuva = 4, ad = "POSEIDON", not = "Gemi su topu: önündeki herkesi denize süpürür", kod = "poseidon", yol = Edinme.Oyun,
                ayar = new WeaponCfg { name = "Poseidon", damage = 5f, shotsPerSecond = 12f, magazine = 999, reloadSeconds = 1f, range = 19f, gorus = 46f, tepki = 0f, kafa = 1f, kosu = 0.92f } },
            new SilahTanim { no = Kasirga, yuva = 4, ad = "KASIRGA", not = "Altı namlu, saniyede 22 mermi, siper tanımaz", kod = "kasirga", yol = Edinme.Cp, fiyat = 9000,
                ayar = new WeaponCfg { name = "Kasırga", damage = 42f, shotsPerSecond = 22f, magazine = 999, reloadSeconds = 1f, range = 44f, hipSpread = 1.25f, gorus = 46f, tepki = 0f, kafa = 1.5f, kosu = 0.86f } },
            new SilahTanim { no = Capa, yuva = 4, ad = "ÇAPA", not = "Zıpkın topu: saplar, halatla denize çeker", kod = "capa", yol = Edinme.Para,
                ayar = new WeaponCfg { name = "Çapa", damage = 110f, shotsPerSecond = 1.7f, magazine = 999, reloadSeconds = 1f, range = 36f, gorus = 46f, tepki = 0f, kafa = 1f, kosu = 0.9f } },
            new SilahTanim { no = Simsek, yuva = 4, ad = "ŞİMŞEK", not = "Elektromanyetik top: hattaki herkesi deler", kod = "simsek", yol = Edinme.Para,
                ayar = new WeaponCfg { name = "Şimşek", damage = 420f, shotsPerSecond = 0.8f, magazine = 999, reloadSeconds = 1f, range = 60f, gorus = 46f, tepki = 0f, kafa = 1f, kosu = 0.9f } },
        };

        public static readonly EklentiTanim[] Eklentiler =
        {
            new EklentiTanim { no = 0, tur = EklentiTur.Nisangah, ad = "KIRMIZI NOKTA", arti = "Nişan %40 hızlı açılır", eksi = "Daha az yakınlaştırır", kod = "nokta", fiyat = 400 },
            new EklentiTanim { no = 1, tur = EklentiTur.Nisangah, ad = "4x DÜRBÜN", arti = "Uzağı iki kat yakın gösterir", eksi = "Nişan %25 yavaş açılır", kod = "durbun4", fiyat = 700 },
            new EklentiTanim { no = 2, tur = EklentiTur.Dipcik, ad = "HAFİF DİPÇİK", arti = "%7 hızlı koşarsın", eksi = "Seri ateşte %30 fazla teper", kod = "dipcik_hafif", fiyat = 500 },
            new EklentiTanim { no = 3, tur = EklentiTur.Dipcik, ad = "AĞIR DİPÇİK", arti = "Seri ateşte %45 az teper", eksi = "%5 yavaş koşarsın", kod = "dipcik_agir", fiyat = 600 },
            new EklentiTanim { no = 4, tur = EklentiTur.Tutamak, ad = "DİKEY TUTAMAK", arti = "Gemi yatarken nişan %60 az oynar", eksi = "Şarjör %10 yavaş değişir", kod = "tutamak_dik", fiyat = 500 },
            new EklentiTanim { no = 5, tur = EklentiTur.Tutamak, ad = "AÇILI TUTAMAK", arti = "Silah %40 hızlı değişir", eksi = "Gemi yatarken nişan %25 fazla oynar", kod = "tutamak_aci", fiyat = 450 },
            new EklentiTanim { no = 6, tur = EklentiTur.Namlu, ad = "SUSTURUCU", arti = "Düşman seni %12 az vurur, alev görünmez", eksi = "Menzil %15 kısalır", kod = "susturucu", fiyat = 800 },
            new EklentiTanim { no = 7, tur = EklentiTur.Namlu, ad = "NAMLU FRENİ", arti = "Vurduğun düşman daha çok sendeler", eksi = "Gürültülü: düşman seni %6 fazla vurur", kod = "fren", fiyat = 650 },
            new EklentiTanim { no = 8, tur = EklentiTur.Sarjor, ad = "UZUN ŞARJÖR", arti = "%40 fazla mermi", eksi = "Şarjör %25 yavaş değişir", kod = "sarjor_uzun", fiyat = 750 },
            new EklentiTanim { no = 9, tur = EklentiTur.Sarjor, ad = "ÇABUK ŞARJÖR", arti = "Şarjör %30 hızlı değişir", eksi = "%20 az mermi", kod = "sarjor_cabuk", fiyat = 600 },
        };
        public static readonly string[] TurAd = { "NİŞANGÂH", "DİPÇİK", "TUTAMAK", "NAMLU UCU", "ŞARJÖR" };

        /// <summary>Bu eklenti bu yuvadaki silaha takilabilir mi.</summary>
        public static bool Uyar(int silah, EklentiTur t)
        {
            int y = Silahlar[silah].yuva; if (y == UltraKurali.Yuva) return false; if (silah == Akrep) return t == EklentiTur.Nisangah; if (silah == Kraken) return t == EklentiTur.Nisangah || t == EklentiTur.Dipcik || t == EklentiTur.Tutamak;
            if (silah == Mizrak && t == EklentiTur.Nisangah || silah == Golge && t == EklentiTur.Namlu || silah == Firtina && t == EklentiTur.Sarjor) return false;   // kendi parcasi sabit
            if (y == 0) return t == EklentiTur.Nisangah || t == EklentiTur.Namlu || t == EklentiTur.Sarjor;
            return y != 1 || t != EklentiTur.Sarjor;
        }

        static readonly Color C1 = Color.white;
        public static readonly GiysiTanim[] Giysiler =
        {
            new GiysiTanim { no = 0, tur = GiysiTur.Kamuflaj, ad = "STANDART", not = "Göreve başladığın üniforma", kod = "kam_standart", yol = Edinme.Oyun, renk = new Color(3.1f, 3.0f, 2.6f) },
            new GiysiTanim { no = 1, tur = GiysiTur.Kamuflaj, ad = "DERİN SU", not = "Koyu lacivert deniz deseni", kod = "kam_deniz", yol = Edinme.Cp, fiyat = 1200, renk = new Color(1.5f, 2.1f, 2.9f), desen = 0 },
            new GiysiTanim { no = 2, tur = GiysiTur.Kamuflaj, ad = "KUMSAL", not = "Ada çatışmaları için açık desen", kod = "kam_kum", yol = Edinme.Cp, fiyat = 1500, renk = new Color(4.6f, 3.7f, 2.5f), desen = 1 },
            new GiysiTanim { no = 3, tur = GiysiTur.Kamuflaj, ad = "GECE NÖBETİ", not = "Siyah ve kurşuni", kod = "kam_gece", yol = Edinme.Cp, fiyat = 2200, renk = new Color(0.9f, 0.95f, 1.05f), desen = 2 },
            new GiysiTanim { no = 4, tur = GiysiTur.Kamuflaj, ad = "KAPTAN AVCISI", not = "Kariyerde 3. seviye Kaptan'ı yenene", kod = "kam_kaptan", yol = Edinme.Basari, renk = new Color(3.0f, 0.95f, 0.7f), desen = 2 },
            new GiysiTanim { no = 5, tur = GiysiTur.Kamuflaj, ad = "FIRTINA KOMANDOSU", not = "Set: kamuflaj, maske, ağır zırh, eldiven", kod = "kam_komando", yol = Edinme.Para, renk = new Color(2.0f, 2.5f, 2.2f), desen = 0 },

            new GiysiTanim { no = 6, tur = GiysiTur.Kask, ad = "KASK", not = "Standart balistik kask", kod = "kask_standart", yol = Edinme.Oyun },
            new GiysiTanim { no = 7, tur = GiysiTur.Kask, ad = "GECE GÖRÜŞÜ", not = "Kaskın önünde ikili dürbün", kod = "kask_gece", yol = Edinme.Cp, fiyat = 1400 },
            new GiysiTanim { no = 8, tur = GiysiTur.Kask, ad = "TELSİZ KULAKLIĞI", not = "Ağır kulaklık ve mikrofon", kod = "kask_telsiz", yol = Edinme.Cp, fiyat = 900 },
            new GiysiTanim { no = 9, tur = GiysiTur.Kask, ad = "ÇELİK MASKE", not = "Fırtına Komandosu setinde", kod = "kask_maske", yol = Edinme.Para },
            new GiysiTanim { no = 10, tur = GiysiTur.Kask, ad = "GENERAL YILDIZI", not = "Kariyerde Albay olana", kod = "kask_general", yol = Edinme.Basari },

            new GiysiTanim { no = 11, tur = GiysiTur.Yelek, ad = "YELEK", not = "Etkisi yok", kod = "yelek_standart", yol = Edinme.Oyun },
            new GiysiTanim { no = 12, tur = GiysiTur.Yelek, ad = "HÜCUM YELEĞİ", not = "+1 el bombası, -5 can", kod = "yelek_hucum", yol = Edinme.Cp, fiyat = 1800 },
            new GiysiTanim { no = 13, tur = GiysiTur.Yelek, ad = "AĞIR ZIRH", not = "+25 can, %4 yavaş koşu", kod = "yelek_agir", yol = Edinme.Para },
            new GiysiTanim { no = 14, tur = GiysiTur.Yelek, ad = "PLAKA ZIRH", not = "+15 can, %3 yavaş koşu", kod = "yelek_plaka", yol = Edinme.Cp, fiyat = 2600 },

            new GiysiTanim { no = 15, tur = GiysiTur.Eldiven, ad = "KEVLAR", not = "Standart eldiven", kod = "eldiven_standart", yol = Edinme.Oyun, renk = new Color(1.1f, 1.1f, 1.1f) },
            new GiysiTanim { no = 16, tur = GiysiTur.Eldiven, ad = "DALGIÇ", not = "Koyu mavi neopren", kod = "eldiven_dalgic", yol = Edinme.Cp, fiyat = 600, renk = new Color(0.45f, 0.75f, 1.15f), desen = 0 },
            new GiysiTanim { no = 17, tur = GiysiTur.Eldiven, ad = "ÇÖL", not = "Kum rengi süet", kod = "eldiven_col", yol = Edinme.Cp, fiyat = 600, renk = new Color(2.3f, 1.65f, 0.95f), desen = 1 },
            new GiysiTanim { no = 18, tur = GiysiTur.Eldiven, ad = "KOMANDO", not = "Fırtına Komandosu setinde", kod = "eldiven_komando", yol = Edinme.Para, renk = new Color(0.55f, 0.62f, 0.55f), desen = 2 },

            new GiysiTanim { no = 19, tur = GiysiTur.Kaplama, ad = "FABRİKA ÇELİĞİ", not = "Silahın kendi rengi", kod = "kap_yok", yol = Edinme.Oyun },
            new GiysiTanim { no = 20, tur = GiysiTur.Kaplama, ad = "PASLI GÜVERTE", not = "Gemi sacından", kod = "kap_pas", yol = Edinme.Cp, fiyat = 700, renk = new Color(2.6f, 1.15f, 0.55f), desen = 3 },
            new GiysiTanim { no = 21, tur = GiysiTur.Kaplama, ad = "DENİZ KAPLANI", not = "Lacivert çizgiler", kod = "kap_kaplan", yol = Edinme.Cp, fiyat = 1100, renk = new Color(0.8f, 1.5f, 2.3f), desen = 0 },
            new GiysiTanim { no = 22, tur = GiysiTur.Kaplama, ad = "ÇÖL TOZU", not = "Mat kum boya", kod = "kap_col", yol = Edinme.Cp, fiyat = 900, renk = new Color(3.4f, 2.6f, 1.5f), desen = 1 },
            new GiysiTanim { no = 23, tur = GiysiTur.Kaplama, ad = "KAN GÖLÜ", not = "2.000 düşmanı denize dökene", kod = "kap_kan", yol = Edinme.Basari, renk = new Color(3.2f, 0.45f, 0.35f), desen = 2 },
            new GiysiTanim { no = 24, tur = GiysiTur.Kaplama, ad = "KUTUP BEYAZI", not = "18. bölümde Amiral'i yenene", kod = "kap_kutup", yol = Edinme.Basari, renk = new Color(4.6f, 4.9f, 5.3f), desen = 1 },
            new GiysiTanim { no = 25, tur = GiysiTur.Kaplama, ad = "ALTIN", not = "Bu silahla 250 düşman indirene", kod = "kap_altin", yol = Edinme.Basari, renk = new Color(1.0f, 0.38f, 0.055f) },
            new GiysiTanim { no = 26, tur = GiysiTur.Kaplama, ad = "KARA ELMAS", not = "Bu silahla 800 düşman indirene", kod = "kap_elmas", yol = Edinme.Basari, renk = new Color(0.045f, 0.050f, 0.068f) },
        };
        public static readonly string[] GiysiAd = { "KAMUFLAJ", "KASK", "YELEK", "ELDİVEN", "SİLAH KAPLAMASI" };
        public static int Ilk(GiysiTur t) { for (int i = 0; i < Giysiler.Length; i++) if (Giysiler[i].tur == t) return i; return 0; }

        // ---------- Gercek para urunleri ----------

        /// <summary>Magaza urunleri. Rastgele kutu yok: her urunun icinde ne oldugu yazar.</summary>
        public class Urun { public string kod, ad, not; public float dolar; public bool tukenir; public int cp; public int silah = -1; public int[] silahlar = new int[0]; public int[] giysi = new int[0]; public bool reklamsiz; public int acilanBolum; }
        public static readonly Urun[] Urunler =
        {
            new Urun { kod = "baslangic", ad = "BAŞLANGIÇ PAKETİ", not = "2.000 CP, 4x dürbün, Pas kaplama", dolar = 1.99f, cp = 2000, giysi = new[] { 20 }, acilanBolum = 3 },
            new Urun { kod = "reklamsiz", ad = "REKLAMSIZ", not = "Bölüm arası reklam biter. Ödüllü reklamlar isteğe bağlı kalır", dolar = 4.99f, reklamsiz = true, acilanBolum = 3 },
            new Urun { kod = "cp_1000", ad = "1.000 CP", not = "", dolar = 0.99f, tukenir = true, cp = 1000 },
            new Urun { kod = "cp_6000", ad = "6.000 CP", not = "%20 fazlası içinde", dolar = 4.99f, tukenir = true, cp = 6000 },
            new Urun { kod = "cp_14000", ad = "14.000 CP", not = "%40 fazlası içinde", dolar = 9.99f, tukenir = true, cp = 14000 },
            new Urun { kod = "silah_mizrak", ad = "MIZRAK", not = "CP silahlarıyla aynı güçte, farklı oynanır", dolar = 2.99f, silah = Mizrak, acilanBolum = 3 },
            new Urun { kod = "silah_lodos", ad = "LODOS", not = "CP silahlarıyla aynı güçte, farklı oynanır", dolar = 2.99f, silah = Lodos, acilanBolum = 3 },
            new Urun { kod = "silah_akrep", ad = "AKREP", not = "CP silahlarından daha güçlü", dolar = 3.99f, silah = Akrep, acilanBolum = 3 },
            new Urun { kod = "silah_firtina", ad = "FIRTINA", not = "CP silahlarından daha güçlü", dolar = 4.99f, silah = Firtina, acilanBolum = 3 },
            new Urun { kod = "silah_kraken", ad = "KRAKEN", not = "CP silahlarından daha güçlü", dolar = 4.99f, silah = Kraken, acilanBolum = 3 },
            new Urun { kod = "silah_kasirga", ad = "KASIRGA", not = "ULTRA: 9.000 CP ile de alınır", dolar = 5.99f, silah = Kasirga, acilanBolum = 3 },
            new Urun { kod = "silah_capa", ad = "ÇAPA", not = "ULTRA: dolunca 8 saniye senin", dolar = 5.99f, silah = Capa, acilanBolum = 3 },
            new Urun { kod = "silah_simsek", ad = "ŞİMŞEK", not = "ULTRA: dolunca 8 saniye senin", dolar = 5.99f, silah = Simsek, acilanBolum = 3 },
            new Urun { kod = "ultra_paket", ad = "ULTRA PAKETİ", not = "KASIRGA, ÇAPA ve ŞİMŞEK birlikte", dolar = 12.99f, silahlar = new[] { Kasirga, Capa, Simsek }, acilanBolum = 3 },
            new Urun { kod = "set_komando", ad = "FIRTINA KOMANDOSU", not = "Kamuflaj, çelik maske, ağır zırh, eldiven", dolar = 2.99f, giysi = new[] { 5, 9, 13, 18 }, acilanBolum = 12 },
        };
        public static Urun UrunBul(string kod) { for (int i = 0; i < Urunler.Length; i++) if (Urunler[i].kod == kod) return Urunler[i]; return null; }
        public static Urun SilahUrunu(int silah) { for (int i = 0; i < Urunler.Length; i++) if (Urunler[i].silah == silah) return Urunler[i]; return null; }
        public static Urun GiysiUrunu(int giysi) { for (int i = 0; i < Urunler.Length; i++) if (Array.IndexOf(Urunler[i].giysi, giysi) >= 0 && Urunler[i].kod != "baslangic") return Urunler[i]; return null; }
    }

    /// <summary>Oyuncunun sahip olduklari ve taktiklari. Kayitta tek satirdir.</summary>
    public class Envanter
    {
        public int cp;
        public bool[] silah = new bool[Cephane.Silahlar.Length], eklenti = new bool[Cephane.Eklentiler.Length], giysi = new bool[Cephane.Giysiler.Length];
        /// <summary>Her yuvada secili silah (0 tabanca, 1 pompali, 2 tufek, 3 hafif).</summary>
        public int[] secili = { 0, 1, 2, 3, Cephane.Poseidon };
        /// <summary>Silah basina 5 yuvaya takili eklenti; -1 bos.</summary>
        public int[] takili = new int[Cephane.Silahlar.Length * 5];
        public int[] kaplama = new int[Cephane.Silahlar.Length];   // Giysiler numarasi
        public int[] giyili = new int[4];                          // kamuflaj, kask, yelek, eldiven
        public bool reklamsiz; public readonly List<string> islem = new List<string>();   // islenmis satin almalar

        public Envanter()
        {
            for (int i = 0; i < 4; i++) silah[i] = true; silah[Cephane.Poseidon] = true; for (int i = 0; i < takili.Length; i++) takili[i] = -1; for (int i = 0; i < kaplama.Length; i++) kaplama[i] = Cephane.Ilk(GiysiTur.Kaplama);
            for (int i = 0; i < 4; i++) giyili[i] = Cephane.Ilk((GiysiTur)i); for (int i = 0; i < giysi.Length; i++) giysi[i] = Cephane.Giysiler[i].yol == Edinme.Oyun;
        }

        public int Takili(int s, EklentiTur t) { int e = takili[s * 5 + (int)t]; return e >= 0 && eklenti[e] && Cephane.Uyar(s, t) ? e : -1; }
        /// <summary>Takar; zaten takiliysa cikarir.</summary>
        public bool Tak(int s, int e)
        {
            EklentiTanim t = Cephane.Eklentiler[e]; if (!eklenti[e] || !Cephane.Uyar(s, t.tur)) return false;
            int k = s * 5 + (int)t.tur; takili[k] = takili[k] == e ? -1 : e; return true;
        }
        public bool Kullan(int s) { if (!silah[s]) return false; secili[Cephane.Silahlar[s].yuva] = s; return true; }
        public bool Giy(int g) { GiysiTanim t = Cephane.Giysiler[g]; if (!giysi[g] || t.tur == GiysiTur.Kaplama) return false; giyili[(int)t.tur] = g; return true; }
        public bool Kapla(int s, int g) { if (!giysi[g] || Cephane.Giysiler[g].tur != GiysiTur.Kaplama) return false; kaplama[s] = g; return true; }
        bool Ode(int fiyat) { if (cp < fiyat) return false; cp -= fiyat; return true; }
        public bool SilahAl(int s) { SilahTanim t = Cephane.Silahlar[s]; if (silah[s] || t.yol != Edinme.Cp || !Ode(t.fiyat)) return false; silah[s] = true; Kullan(s); return true; }
        public bool EklentiAl(int e) { if (eklenti[e] || !Ode(Cephane.Eklentiler[e].fiyat)) return false; eklenti[e] = true; return true; }
        public bool GiysiAl(int g) { GiysiTanim t = Cephane.Giysiler[g]; if (giysi[g] || t.yol != Edinme.Cp || !Ode(t.fiyat)) return false; giysi[g] = true; return true; }

        /// <summary>Gercek para urununu verir. Kalici urun ikinci kez verilmez; tukenen urunun ayni islemi iki kez sayilmaz.</summary>
        public bool UrunVer(string kod, string islemNo)
        {
            Cephane.Urun u = Cephane.UrunBul(kod); if (u == null) return false; string k = u.tukenir ? kod + ":" + (islemNo ?? "") : kod;
            k = k.Replace(';', '_').Replace(',', '_').Replace('=', '_').Replace('|', '_'); if (islem.Contains(k)) return false; islem.Add(k); while (islem.Count > 60) { int i = islem.FindIndex(x => x.IndexOf(':') > 0); if (i < 0) break; islem.RemoveAt(i); }
            cp += u.cp; if (u.reklamsiz) reklamsiz = true; if (u.silah >= 0) { silah[u.silah] = true; Kullan(u.silah); } foreach (int x in u.silahlar) { silah[x] = true; Kullan(x); } foreach (int g in u.giysi) { giysi[g] = true; if (Cephane.Giysiler[g].tur != GiysiTur.Kaplama) Giy(g); }
            if (kod == "baslangic") eklenti[1] = true; return true;
        }
        public bool Var(string urun) { return islem.Contains(urun); }

        static string Bit(bool[] b) { char[] c = new char[b.Length]; for (int i = 0; i < c.Length; i++) c[i] = b[i] ? '1' : '0'; return new string(c); }
        static void Bit(string s, bool[] b) { for (int i = 0; i < s.Length && i < b.Length; i++) b[i] |= s[i] == '1'; }
        static void Sayi(string s, int[] d, int enAz, Func<int, int> enCok) { string[] p = s.Split(','); int v; for (int i = 0; i < p.Length && i < d.Length; i++) if (int.TryParse(p[i], out v) && v >= enAz && v < enCok(i)) d[i] = v; }

        public string Yaz() { return string.Join("|", new[] { cp.ToString(System.Globalization.CultureInfo.InvariantCulture), Bit(silah), Bit(eklenti), Bit(giysi), string.Join(",", secili), string.Join(",", takili), string.Join(",", kaplama), string.Join(",", giyili), reklamsiz ? "1" : "0", string.Join(",", islem) }); }
        public static Envanter Oku(string s)
        {
            Envanter e = new Envanter(); string[] p = (s ?? "").Split('|'); if (p.Length < 10) return e; int v; if (int.TryParse(p[0], out v)) e.cp = Mathf.Max(0, v);
            Bit(p[1], e.silah); Bit(p[2], e.eklenti); Bit(p[3], e.giysi); Sayi(p[4], e.secili, 0, i => Cephane.Silahlar.Length); Sayi(p[5], e.takili, -1, i => Cephane.Eklentiler.Length); Sayi(p[6], e.kaplama, 0, i => Cephane.Giysiler.Length); Sayi(p[7], e.giyili, 0, i => Cephane.Giysiler.Length);
            if (!e.silah[e.secili[4]] || Cephane.Silahlar[e.secili[4]].yuva != 4) e.secili[4] = Cephane.Poseidon;
            for (int i = 0; i < 4; i++) { if (!e.silah[e.secili[i]] || Cephane.Silahlar[e.secili[i]].yuva != i) e.secili[i] = i; if (!e.giysi[e.giyili[i]] || Cephane.Giysiler[e.giyili[i]].tur != (GiysiTur)i) e.giyili[i] = Cephane.Ilk((GiysiTur)i); }
            for (int i = 0; i < e.kaplama.Length; i++) if (!e.giysi[e.kaplama[i]] || Cephane.Giysiler[e.kaplama[i]].tur != GiysiTur.Kaplama) e.kaplama[i] = Cephane.Ilk(GiysiTur.Kaplama);
            e.reklamsiz = p[8] == "1"; foreach (string k in p[9].Split(',')) if (k.Length > 0) e.islem.Add(k); return e;
        }

        /// <summary>Yuvadaki silahin, eklentileriyle birlikte gecerli sayilari.</summary>
        public SilahDurum Kur(GameConfig cfg, int yuva, Donanim d, int zorla = -1)
        {
            int no = zorla >= 0 ? zorla : secili[yuva]; SilahTanim t = Cephane.Silahlar[no]; SilahDurum r = new SilahDurum { tanim = t }; WeaponCfg w = d.Silah(t.ayar ?? cfg.weapons[yuva], yuva);
            for (int i = 0; i < 5; i++) r.eklenti[i] = Takili(no, (EklentiTur)i);
            r.kaplama = kaplama[no]; r.sessiz = t.sessiz ? 0.75f : 1f; r.savur = t.savur;
            if (r.Var(0)) { w.gorus = Mathf.Max(w.gorus, 30f); r.nisanHiz *= 1.4f; } if (r.Var(1)) { w.gorus = Mathf.Min(w.gorus, 14f); r.nisanHiz *= 0.75f; }
            if (r.Var(2)) { w.kosu *= 1.07f; w.tepki *= 1.3f; } if (r.Var(3)) { w.kosu *= 0.95f; w.tepki *= 0.55f; }
            if (r.Var(4)) { r.egimSalinim *= 0.4f; w.reloadSeconds *= 1.1f; } if (r.Var(5)) { r.degisHiz *= 1.4f; r.egimSalinim *= 1.25f; }
            if (r.Var(6)) { r.sessiz *= 0.88f; w.range *= 0.85f; w.fullDamageRange *= 0.85f; r.alevsiz = true; } if (r.Var(7)) { r.sendelet = 2f; r.sessiz *= 1.06f; if (r.savur > 0f) r.savur *= 1.25f; }
            if (r.Var(8)) { w.magazine = Mathf.CeilToInt(w.magazine * 1.4f); w.reloadSeconds *= 1.25f; } if (r.Var(9)) { w.magazine = Mathf.Max(1, Mathf.FloorToInt(w.magazine * 0.8f)); w.reloadSeconds *= 0.7f; }
            if (t.sessiz) r.alevsiz = true; r.cfg = w; return r;
        }

        // Yelekler: gercek etki
        public float CanEk { get { int y = giyili[2]; return y == 13 ? 25f : y == 14 ? 15f : y == 12 ? -5f : 0f; } }
        public float HizK { get { int y = giyili[2]; return y == 13 ? 0.96f : y == 14 ? 0.97f : 1f; } }
        public int BombaEk { get { return giyili[2] == 12 ? 1 : 0; } }
    }

    /// <summary>Eldeki silahin eklentilerle hesaplanmis hali.</summary>
    public class SilahDurum
    {
        public SilahTanim tanim; public WeaponCfg cfg; public readonly int[] eklenti = { -1, -1, -1, -1, -1 }; public int kaplama;
        public float nisanHiz = 1f, degisHiz = 1f, egimSalinim = 1f, sessiz = 1f, savur, sendelet = 1f; public bool alevsiz;
        public bool Var(int e) { return eklenti[(int)Cephane.Eklentiler[e].tur] == e; }
    }

    /// <summary>Seri ateste sapma: her mermi biraz acar, ates kesilince hizla toplanir.</summary>
    public class Tepki
    {
        public float Aci; public void Reset() { Aci = 0f; }
        public void At(WeaponCfg c) { Aci = Mathf.Min(c.tepki, Aci + c.tepki * 0.16f); }
        public void Tick(float dt) { Aci = Mathf.MoveTowards(Aci * Mathf.Exp(-2.2f * dt), 0f, 0.5f * dt); }
    }
}
