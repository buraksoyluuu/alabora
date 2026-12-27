using System;
using UnityEngine;

namespace Alabora
{
    public enum EnemyKind { Kosucu = 0, Kalkanli = 1, Miknatisli = 2, Asker = 3, Nisanci = 4, Kaptan = 5, Komutan = 6 }
    public enum WeaponKind { Tabanca = 0, Pompali = 1, Tufek = 2 }

    [Serializable]
    public class PlayerCfg
    {
        public PlayerCfg Kopya() { return (PlayerCfg)MemberwiseClone(); }
        public float hp = 100f;
        public float speed = 5f;
        public float regenDelay = 5f;
        public float regenPerSecond = 10f;
        public float regenTavan = 0.6f;      // can kendiliginden en cok bu orana kadar dolar; gerisi denize dokmekten gelir
        public float height = 1.8f;
        public float radius = 0.4f;
        public float eyeHeight = 1.6f;
        public float comelikGoz = 0.92f;     // siper kum torbasinin altinda kalir
        public float comelikHiz = 0.55f;
        public float ziplama = 4.9f;         // m/sn; yaklasik 0,95 m
        public float pitchLimit = 70f;
        public float lookDegPerPt = 0.32f;
        public float joystickRadiusPt = 60f;
        public float edgeMargin = 0.45f;
    }

    [Serializable]
    public class TiltCfg
    {
        public TiltCfg Kopya() { return (TiltCfg)MemberwiseClone(); }
        public float maxAngle = 18f;
        public float deadZone = 3f;
        public float timeScale = 0.75f;
        public float useSeconds = 4f;
        public float refillSeconds = 6f;
        public float smoothSpeed = 120f;     // derece/sn
        public float dragFullPt = 80f;       // parmak bu kadar pt suruklenince tam egim
        public float enAzKayma = 10f;       // telefon belirgin yattiysa egim en az bu kadar: asker hemen kayar
        public float otoEgim = 13f;         // telefon hic yatmadan basili tutulursa en yakin dusmanin kenarina egim
        public float otoBekleme = 0.22f;    // sn
        public float sensorGain = 1.6f;      // telefon 11 derece yatinca tam egim: bilek zorlanmasin
        public float slideBoost = 4f;        // kayma ivmesi carpani (his icin)
        public float recoverHysteresis = 1f; // derece
        public bool invertRoll = false;
        public bool invertPitch = false;
    }

    [Serializable]
    public class WeaponCfg
    {
        public string name = "Tabanca";
        public float damage = 25f;
        public int pellets = 1;
        public float shotsPerSecond = 4f;
        public int magazine = 12;
        public float reloadSeconds = 1.2f;
        public float spread = 0f;   // derece
        public float range = 60f;
        public float fullDamageRange = 0f;   // >0 ise bu mesafeden sonra hasar azalir
        public float kafa = 2f;        // kafa isabeti carpani
        public float kosu = 1f;        // elde tasirken yurume hizi carpani
        public float gorus = 24f;      // nisan alinca gorus acisi (kucuk = yakin)
        public WeaponCfg Kopya() { return (WeaponCfg)MemberwiseClone(); }
        public float hipSpread = 0f;   // durbunsuz atista sapma, derece
        public float tepki = 0.7f;     // uzun seride en cok sapma, derece
    }

    [Serializable]
    public class EnemyCfg
    {
        public string name = "Kosucu";
        public float hp = 50f;
        public float speed = 4.5f;
        public float damage = 15f;
        public float attackRange = 1.7f;
        public float attackCooldown = 1.2f;
        public float warnTime = 0.5f;
        public bool ranged = false;
        public float slideAngle = 8f;        // 0 = egimle kaymaz
        public int footHitsNeeded = 0;       // >0 ise bu kadar ayak isabetinden sonra kayar
        public float slideAngleAfterFoot = 8f;
        public bool frontShield = false;
        public float shieldHalfAngle = 60f;
        public bool topples = false;
        public float height = 1.8f;
        public float radius = 0.35f;
        public float footZone = 0.3f;        // boyun bu orani "ayak" sayilir
        public bool yuvada = false;          // kulede durur, yurumez
        public int seri = 1;                 // bir saldirida atis sayisi
    }

    [Serializable]
    public class WaveCfg
    {
        public int runners;
        public int shields;
        public int magnets;
        public int soldiers;
        public int nisanci, kaptan, komutan;
        public float interval = 5f;
        public float firstDelay = 1.5f;
        public WaveCfg() { }
        public WaveCfg(int r, int s, int m, float interval) { runners = r; shields = s; magnets = m; this.interval = interval; }
        public WaveCfg(int r, int s, int m, int soldiers, float interval, float firstDelay) { runners = r; shields = s; magnets = m; this.soldiers = soldiers; this.interval = interval; this.firstDelay = firstDelay; }
        public int Total { get { return runners + shields + magnets + soldiers + nisanci + kaptan + komutan; } }
    }

    /// <summary>Bolumun gorevi. Hicbiri tek basina cikmaz sokak degildir: butun dusman bitince de kazanilir.</summary>
    public enum Hedef { Temizle, HayattaKal, DenizeDok, NisanciAvi, Indir, KaptanAvi, Merdiven, Fitil, Borda }

    [Serializable]
    public class LevelCfg
    {
        public Hedef hedef = Hedef.Temizle; public int hedefSayi;
        public string title = "Bolum";
        public float width = 8f;
        public float length = 30f;
        public WaveCfg[] waves = new WaveCfg[0];
        public int barrels = 0;
        public int crates = 0;
        public bool shotgun = false;
        public bool helicopter = false;
        public float hareket = 0f;   // 0: sakin, 1: tam hareketli dusman (yana kacis, zikzak, siperden sipere)
        public int seed = 1;
        public int mekan = 0;          // 0: platform, 1: karaya oturmus gemi (ada)
        public float dalgaAralik = 0f; // >0: bu kadar saniyede bir buyuk dalga gemiyi kendiliginden yatirir
        public bool yagmur = true;
        public bool pusu = false;      // dusman iki uctan gelir
        public bool karartma = false;  // ikinci dalgada isiklar kesilir
        // Ozel oyun
        public int hasarSinir = 0;      // >0: bu kadar hasar alinca bolum kaybedilir
        public bool gece = false;       // bastan sona karanlik
        public int hava = -1;           // gokyuzu tonu (-1: bolumun kendi tonu)
        public float canK = 1f, hasarK = 1f, kaptanK = 1f, uyariK = 1f; public int canliEk = 0, kancaHer = 0;   // dusman cani, dusman hasari, Kaptan cani, nisan alma suresi, ayni anda fazladan dusman, kac askerde bir kanca
        public float buzEk = 2.5f;      // buzda dusman bu kadar derece erken kayar; ileride krampon takarlar
        public int egKilit = 0;         // kac akinda bir EG ilk 15 sn kilitli baslar (0: yok)
        public float iadeK = 1f;        // denize dokunce donen EG enerjisinin carpani (KUZEY'de dumen agir)
        public int zipkinHer = 0;       // kac askerde bir zipkinci (0: yok)
        public float tipi = 0f;         // kar firtinasi: gorus kapanir (0..1)
        public bool amiral = false;     // Kaptan yerine Amiral: buz kirar, zipkin atar
        public bool KaptanVar { get { for (int i = 0; i < waves.Length; i++) if (waves[i].kaptan > 0) return true; return false; } }
        public bool iskele = false;    // bitince on parcaya iskele iner, oyuncu ormana gecer
        public int Total { get { int t = 0; for (int i = 0; i < waves.Length; i++) t += waves[i].Total; return t; } }
    }

    [Serializable]
    public class FeelCfg
    {
        public float hitStopSeconds = 0.04f;
        public float aimAssistDegrees = 3f;
        public int maxAliveEnemies = 8;
        public float seaLevel = -8f;
        public float fogDensity = 0.014f;
        public int rainStreaks = 400;
        public float rainSpeed = 22f;
        public float barrelKnockSpeed = 1.5f;
        public float barrelKnockSeconds = 1.2f;
        public float spawnMinDistance = 8f;
        public float heliDescendSeconds = 6f;
        public float heliBoardRadius = 3f;
        public float cameraFov = 70f;
        public float shakeAmount = 0.06f;
        public float corpseSeconds = 1.6f;
        public float strikeSeconds = 0.35f;
        public int looseProps = 8;
        public float lightningMin = 9f;
        public float lightningMax = 20f;
        public float lightningStrength = 0.55f;
        public float escapeSeconds = 8.5f;
    }

    /// <summary>Oyundaki butun sayilar burada. Assets/Resources/GameConfig.asset olarak uretilir.</summary>
    [CreateAssetMenu(menuName = "Alabora/GameConfig", fileName = "GameConfig")]
    public class GameConfig : ScriptableObject
    {
        public PlayerCfg player = new PlayerCfg();
        public TiltCfg tilt = new TiltCfg();
        public FeelCfg feel = new FeelCfg();

        public WeaponCfg[] weapons = new WeaponCfg[]
        {
            new WeaponCfg { name = "Tabanca", damage = 25f, pellets = 1, shotsPerSecond = 4f, magazine = 12, reloadSeconds = 1.2f, spread = 0f, range = 24f, kafa = 4f, gorus = 34f, hipSpread = 0.35f, tepki = 0.4f },
            new WeaponCfg { name = "Pompalı", damage = 14f, pellets = 8, shotsPerSecond = 1f, magazine = 5, reloadSeconds = 1.8f, spread = 3f, range = 30f, fullDamageRange = 11f, tepki = 0f },
            new WeaponCfg { name = "Tüfek", damage = 20f, pellets = 1, shotsPerSecond = 6f, magazine = 20, reloadSeconds = 2f, spread = 0f, range = 34f, hipSpread = 1f },
            new WeaponCfg { name = "Hafif", damage = 13f, pellets = 1, shotsPerSecond = 12f, magazine = 32, reloadSeconds = 1.6f, spread = 0f, range = 26f, fullDamageRange = 11f, hipSpread = 1.5f, kosu = 1.18f, gorus = 32f, tepki = 1.2f },
        };

        public EnemyCfg[] enemies = new EnemyCfg[]
        {
            new EnemyCfg { name = "Koşucu", hp = 50f, speed = 4.5f, damage = 15f, attackRange = 2.1f, attackCooldown = 1.2f,
                           slideAngle = 8f, height = 1.8f, radius = 0.35f },
            new EnemyCfg { name = "Kalkanlı", hp = 75f, speed = 2.5f, damage = 25f, attackRange = 2.5f, attackCooldown = 1.6f,
                           slideAngle = 14f, frontShield = true, topples = true, height = 1.9f, radius = 0.45f },
            new EnemyCfg { name = "Mıknatıslı", hp = 100f, speed = 1.5f, damage = 10f, attackRange = 15f, attackCooldown = 2f, ranged = true,
                           slideAngle = 0f, footHitsNeeded = 2, slideAngleAfterFoot = 8f, height = 2.0f, radius = 0.55f, footZone = 0.24f },
            new EnemyCfg { name = "Asker", hp = 100f, speed = 3.8f, damage = 7f, attackRange = 13f, attackCooldown = 1.7f, warnTime = 0.7f, ranged = true, seri = 2,
                           slideAngle = 8f, height = 1.8f, radius = 0.35f },
            // Nisanci: kulede, lazeriyle izler. Egince tutunur, nisani bozulur; tutunurken tek isabet onu denize dusurur.
            new EnemyCfg { name = "Nişancı", hp = 60f, speed = 0f, damage = 30f, attackRange = 60f, attackCooldown = 2.4f, warnTime = 2.6f, ranged = true,
                           slideAngle = 0f, height = 1.8f, radius = 0.45f, yuvada = true },
            // Kaptan: bes ayak isabetine kadar guverteye tutunur, yarisinda ofkelenir
            new EnemyCfg { name = "Kaptan", hp = 1000f, speed = 2.6f, damage = 7f, attackRange = 14f, attackCooldown = 2.2f, warnTime = 0.9f, ranged = true,
                           slideAngle = 0f, footHitsNeeded = 5, slideAngleAfterFoot = 9f, height = 2.3f, radius = 0.55f, seri = 3, footZone = 0.27f },
            // Komutan (kariyer): cevresindekileri hizlandirir; indiren aninda odul alir
            new EnemyCfg { name = "Komutan", hp = 320f, speed = 3.4f, damage = 8f, attackRange = 14f, attackCooldown = 1.9f, warnTime = 0.75f, ranged = true,
                           slideAngle = 0f, footHitsNeeded = 3, slideAngleAfterFoot = 9f, height = 2.05f, radius = 0.42f, seri = 3, footZone = 0.27f },
        };

        // Butun bolumler ayni 11 x 34 m platformda gecer. WaveCfg: kosucu, kalkanli, miknatisli, asker, aralik, ilk bekleme
        public LevelCfg[] levels = new LevelCfg[]
        {
            new LevelCfg { title = "Baskın", width = 11f, length = 34f, seed = 11,
                           waves = new[] { new WaveCfg(0, 0, 0, 3, 3.5f, 2f), new WaveCfg(1, 0, 0, 3, 3f, 2.5f), new WaveCfg(2, 0, 0, 3, 2.5f, 2.5f) } },
            new LevelCfg { title = "Kayan Variller", width = 11f, length = 34f, barrels = 5, dalgaAralik = 16f, hedef = Hedef.DenizeDok, hedefSayi = 8, hareket = 0.75f, seed = 22,
                           waves = new[] { new WaveCfg(3, 0, 0, 2, 3.5f, 2f), new WaveCfg(4, 0, 0, 3, 3f, 2.5f), new WaveCfg(2, 0, 0, 4, 2.5f, 2.5f) } },
            new LevelCfg { title = "Kalkanlar", width = 11f, length = 34f, barrels = 1, hareket = 0.85f, seed = 33,
                           waves = new[] { new WaveCfg(2, 2, 0, 1, 4f, 2f), new WaveCfg(2, 2, 0, 3, 3.5f, 2.5f), new WaveCfg(2, 1, 0, 3, 3f, 2.5f) } },
            new LevelCfg { title = "Karartma", width = 11f, length = 34f, barrels = 3, karartma = true, hedef = Hedef.HayattaKal, hedefSayi = 45, shotgun = true, hareket = 0.9f, seed = 44,
                           waves = new[] { new WaveCfg(4, 1, 0, 2, 2.4f, 2f), new WaveCfg(4, 3, 0, 2, 2f, 1.5f), new WaveCfg(4, 1, 0, 3, 1.6f, 1.5f) } },
            new LevelCfg { title = "Mıknatıs", egKilit = 2, width = 11f, length = 34f, barrels = 3, dalgaAralik = 20f, shotgun = true, hareket = 1f, seed = 55,
                           waves = new[] { new WaveCfg(2, 0, 1, 2, 3.5f, 2f), new WaveCfg(2, 1, 1, 3, 3f, 2.5f), new WaveCfg(0, 1, 0, 2, 3f, 2.5f) } },
            new LevelCfg { title = "Kaçış", width = 11f, length = 34f, barrels = 3, shotgun = true, helicopter = true, hareket = 1f, seed = 66,
                           waves = new[] { new WaveCfg(3, 1, 1, 2, 3.5f, 2f), new WaveCfg(3, 1, 1, 2, 3.5f, 2.5f), new WaveCfg(3, 2, 1, 2, 3f, 2.5f) } },
            // ---- 2. kisim: ADA. Her bolum tek yeni sey ogretir, sonra birlestirir.
            new LevelCfg { title = "Enkaz", width = 11f, length = 34f, mekan = 1, yagmur = false, barrels = 3, shotgun = true, hareket = 0.9f, dalgaAralik = 15f, seed = 77,
                           waves = new[] { new WaveCfg(4, 0, 0, 3, 2.8f, 3.5f), new WaveCfg(5, 0, 0, 3, 2.2f, 2.5f), new WaveCfg(5, 1, 0, 3, 1.9f, 2.5f) } },
            new LevelCfg { title = "Gözcü", egKilit = 2, width = 11f, length = 34f, mekan = 1, hedef = Hedef.NisanciAvi, hedefSayi = 4, yagmur = false, barrels = 3, shotgun = true, hareket = 0.9f, seed = 88,
                           waves = new[] { new WaveCfg(2, 0, 0, 2, 3f, 3f) { nisanci = 1 }, new WaveCfg(4, 0, 0, 3, 2.5f, 2.5f) { nisanci = 1 }, new WaveCfg(4, 1, 0, 3, 2.2f, 2.5f) { nisanci = 2 } } },
            new LevelCfg { title = "Pusu", egKilit = 2, hasarK = 0.8f, width = 11f, length = 34f, mekan = 1, hedef = Hedef.HayattaKal, hedefSayi = 60, yagmur = false, barrels = 4, shotgun = true, hareket = 1f, pusu = true, seed = 99,
                           waves = new[] { new WaveCfg(6, 0, 0, 4, 1.9f, 2.5f), new WaveCfg(6, 2, 0, 6, 1.6f, 1f) { nisanci = 1 }, new WaveCfg(12, 3, 0, 9, 1.4f, 1f) } },
            new LevelCfg { title = "Muson", width = 11f, length = 34f, mekan = 1, hedef = Hedef.DenizeDok, hedefSayi = 14, yagmur = true, barrels = 3, shotgun = true, hareket = 1f, dalgaAralik = 9f, seed = 110,
                           waves = new[] { new WaveCfg(3, 1, 1, 3, 2.5f, 2.5f), new WaveCfg(4, 2, 1, 3, 2.2f, 2.5f), new WaveCfg(5, 2, 0, 3, 2f, 2.5f) } },
            new LevelCfg { title = "Kuşatma", egKilit = 3, width = 11f, length = 34f, mekan = 1, yagmur = false, barrels = 5, shotgun = true, hareket = 1f, pusu = true, dalgaAralik = 16f, seed = 121,
                           waves = new[] { new WaveCfg(4, 1, 0, 3, 2.2f, 2.5f) { nisanci = 1 }, new WaveCfg(5, 2, 1, 3, 2f, 2.5f), new WaveCfg(5, 2, 1, 3, 1.8f, 2.5f) { nisanci = 2 } } },
            new LevelCfg { title = "Kaptan", width = 11f, length = 34f, mekan = 1, yagmur = false, barrels = 4, shotgun = true, hareket = 1f, dalgaAralik = 18f, iskele = true, seed = 132,
                           waves = new[] { new WaveCfg(4, 1, 0, 3, 2.2f, 2.5f), new WaveCfg(4, 1, 1, 3, 2.2f, 2.5f) { nisanci = 1 }, new WaveCfg(6, 1, 0, 3, 4f, 3f) { kaptan = 1 } } },
            // ---- 3. kisim: KUZEY. Buz: herkes erken kayar. Zipkinci, kar firtinasi ve Amiral.
            new LevelCfg { title = "Buz Kıran", egKilit = 2, width = 11f, length = 34f, mekan = 2, hava = 13, yagmur = false, iadeK = 0.4f, barrels = 3, shotgun = true, hareket = 0.9f, dalgaAralik = 16f, canK = 1.1f, hasarK = 1.6f, uyariK = 0.95f, canliEk = 3, kancaHer = 5, seed = 143,
                           waves = new[] { new WaveCfg(3, 0, 0, 4, 1.98f, 3.5f), new WaveCfg(5, 1, 0, 4, 1.6f, 2.5f), new WaveCfg(5, 1, 0, 5, 1.37f, 2.5f) } },
            new LevelCfg { title = "Zıpkın", width = 11f, length = 34f, mekan = 2, hava = 15, yagmur = false, iadeK = 0.4f, hedef = Hedef.DenizeDok, hedefSayi = 15, zipkinHer = 3, barrels = 3, shotgun = true, hareket = 0.9f, dalgaAralik = 18f, canK = 1.15f, hasarK = 1.75f, uyariK = 0.92f, canliEk = 4, kancaHer = 5, seed = 154,
                           waves = new[] { new WaveCfg(2, 0, 0, 5, 1.98f, 3f), new WaveCfg(4, 1, 0, 6, 1.67f, 2.5f), new WaveCfg(5, 1, 1, 7, 1.52f, 2.5f) } },
            new LevelCfg { title = "Tipi", width = 11f, length = 34f, mekan = 2, hava = 13, yagmur = false, iadeK = 0.4f, tipi = 1f, hedef = Hedef.HayattaKal, hedefSayi = 70, barrels = 4, shotgun = true, hareket = 1f, pusu = true, canK = 1.15f, hasarK = 1.5f, uyariK = 1.05f, canliEk = 5, kancaHer = 3, buzEk = 2f, seed = 165,
                           waves = new[] { new WaveCfg(6, 0, 0, 4, 1.52f, 2.5f), new WaveCfg(8, 2, 0, 5, 1.29f, 1f), new WaveCfg(14, 3, 0, 9, 1.14f, 1f) } },
            new LevelCfg { title = "Kutup Gecesi", egKilit = 2, width = 11f, length = 34f, mekan = 2, hava = 14, yagmur = false, iadeK = 0.4f, gece = true, hedef = Hedef.NisanciAvi, hedefSayi = 5, zipkinHer = 5, barrels = 3, shotgun = true, hareket = 1f, dalgaAralik = 20f, canK = 1.2f, hasarK = 1.8f, uyariK = 0.9f, canliEk = 5, kancaHer = 3, buzEk = 2f, seed = 176,
                           waves = new[] { new WaveCfg(3, 1, 0, 3, 1.98f, 3f) { nisanci = 2 }, new WaveCfg(4, 1, 0, 4, 1.75f, 2.5f) { nisanci = 2 }, new WaveCfg(5, 2, 1, 4, 1.52f, 2.5f) { nisanci = 2 } } },
            new LevelCfg { title = "Son Hat", egKilit = 3, width = 11f, length = 34f, mekan = 2, hava = 15, yagmur = false, iadeK = 0.4f, zipkinHer = 3, barrels = 5, shotgun = true, hareket = 1f, pusu = true, dalgaAralik = 13f, canK = 1.25f, hasarK = 1.85f, uyariK = 0.85f, canliEk = 5, kancaHer = 3, buzEk = 1f, seed = 187,
                           waves = new[] { new WaveCfg(4, 1, 1, 4, 1.67f, 2.5f), new WaveCfg(5, 2, 1, 4, 1.52f, 2.5f) { nisanci = 1 }, new WaveCfg(6, 2, 2, 5, 1.29f, 2.5f) { nisanci = 1 } } },
            new LevelCfg { title = "Amiral", width = 11f, length = 34f, mekan = 2, hava = 14, yagmur = false, iadeK = 0.4f, amiral = true, zipkinHer = 4, barrels = 5, shotgun = true, helicopter = true, hareket = 1f, canK = 1.25f, hasarK = 1.5f, uyariK = 0.88f, canliEk = 3, kancaHer = 3, buzEk = 1f, kaptanK = 1.6f, seed = 198,
                           waves = new[] { new WaveCfg(4, 1, 0, 4, 1.67f, 2.5f), new WaveCfg(5, 1, 1, 4, 1.52f, 2.5f) { nisanci = 1 }, new WaveCfg(7, 2, 0, 5, 2.58f, 3f) { kaptan = 1 } } },
        };

        /// <summary>Kariyerin sira numarasi: hikaye bolumleri buyudukce cakismaz.</summary>
        public const int SonsuzNo = 60;
        /// <summary>Kariyer: akinlar kolaydan ustaya kademe kademe zorlasir; olene ya da birakana kadar surer.</summary>
        public LevelCfg sonsuz = new LevelCfg { title = "Kariyer", egKilit = 4, width = 11f, length = 34f, mekan = 1, yagmur = false, barrels = 5, shotgun = true, hareket = 1f, dalgaAralik = 16f, seed = 500, waves = KariyerKurali.Akinlar(120) };
        public LevelCfg Bolum(int i) { return OzelKurali.Mu(i) ? OzelKurali.Bolum(i) : i == SonsuzNo ? sonsuz : levels[Mathf.Clamp(i, 0, levels.Length - 1)]; }

        public EnemyCfg Enemy(EnemyKind k) { return enemies[(int)k]; }
    }
}
