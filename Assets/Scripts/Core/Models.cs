using System;
using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>Egim durumu. x = yana yatis (sag asagi +), y = one yatis (ileri asagi +), derece.</summary>
    public class TiltModel
    {
        readonly TiltCfg c;
        public Vector2 Current;
        public Vector2 Target;
        public bool Active;
        public Vector3 RefGravity = new Vector3(0f, -1f, 0f);

        public TiltModel(TiltCfg cfg) { c = cfg; }
        public float Angle { get { return Current.magnitude; } }

        public void Reset() { Current = Vector2.zero; Target = Vector2.zero; Active = false; }

        /// <summary>Basma anindaki durus sifir kabul edilir.</summary>
        public void Begin(Vector3 gravityNow)
        {
            Active = true;
            RefGravity = gravityNow.sqrMagnitude > 1e-4f ? gravityNow.normalized : new Vector3(0f, -1f, 0f);
        }

        public void End() { Active = false; Target = Vector2.zero; }

        /// <summary>Referans durusa gore telefonun ne kadar yattigi (derece).</summary>
        public static Vector2 FromGravity(Vector3 g0, Vector3 g)
        {
            if (g.sqrMagnitude < 1e-4f || g0.sqrMagnitude < 1e-4f) return Vector2.zero;
            g0 = g0.normalized; g = g.normalized;
            Vector3 ax = Vector3.Cross(g0, g);
            float roll = Mathf.Asin(Mathf.Clamp(ax.z - ax.y, -1f, 1f)) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(ax.x, -1f, 1f)) * Mathf.Rad2Deg;
            return new Vector2(roll, pitch);
        }

        /// <summary>Olu bolge alti yok sayilir, ust sinir kirpilir.</summary>
        public static Vector2 Shape(Vector2 raw, float dead, float max)
        {
            float m = raw.magnitude;
            if (m < dead) return Vector2.zero;
            return m > max ? raw * (max / m) : raw;
        }

        /// <summary>dis: denizin kendi yatirisi (derece); oyuncunun egimine eklenir.</summary>
        public void Update(Vector2 raw, float dt, Vector2 dis = default(Vector2))
        {
            if (c.invertRoll) raw.x = -raw.x;
            if (c.invertPitch) raw.y = -raw.y;
            Target = Active ? Shape(raw, c.deadZone, c.maxAngle) : Vector2.zero;
            Target = Vector2.ClampMagnitude(Target + dis, c.maxAngle);
            // Yumusak varis: hizli kalkar, hedefe yaklasinca yavaslar; ekran sarsilmaz
            Vector2 v = Target - Current;
            if (v.magnitude < 0.05f) { Current = Target; return; }
            Current += Vector2.ClampMagnitude(v * (1f - Mathf.Exp(-13f * dt)), c.smoothSpeed * dt);
        }

        /// <summary>Geometri sabit kalir, yercekimi yonu doner.</summary>
        public Vector3 GravityDir(Vector3 right, Vector3 forward)
        {
            float a = Angle;
            if (a < 0.01f) return Vector3.down;
            Vector3 s = (right * Current.x + forward * Current.y).normalized;
            float r = a * Mathf.Deg2Rad;
            return (Vector3.down * Mathf.Cos(r) + s * Mathf.Sin(r)).normalized;
        }
    }

    /// <summary>
    /// Bir basis boyunca tek kararli egim. Yon bir kez secilir; el titremesi platformu geri dondurmez,
    /// yalniz telefon belirgin bicimde ters yana yatirilinca yon degisir. Hic yatmazsa platform kendisi secer.
    /// </summary>
    public class EgimKarari
    {
        public bool Secildi; bool kendi; Vector2 yon; float guc, bekle;
        public void Basla() { Secildi = kendi = false; yon = Vector2.zero; guc = bekle = 0f; }

        public Vector2 Tick(Vector2 ham, Func<Vector2> kendiYonu, TiltCfg c, float dt)
        {
            ham.y *= 0.5f; float m = ham.magnitude;   // one arkaya sallanma yana yatisi bozmasin
            if (!Secildi)
            {
                bekle += dt;
                if (m > 4f) { Secildi = true; yon = ham * (1f / m); guc = c.enAzKayma; }
                else if (bekle > c.otoBekleme) { Secildi = kendi = true; yon = kendiYonu(); guc = c.otoEgim; }
                else return Vector2.zero;
            }
            bool ters = ham.x * yon.x + ham.y * yon.y < 0f;
            if (m > (ters ? 8f : (kendi ? 6f : 3f)))
            {
                kendi = false; float k = 1f - Mathf.Exp(-9f * dt); Vector2 h = ham * (1f / m);
                yon = ters ? h : yon + (h - yon) * k; if (yon.magnitude > 1e-3f) yon = yon * (1f / yon.magnitude);
                float hedef = Mathf.Lerp(c.enAzKayma, c.maxAngle, Mathf.Clamp01((m - 4f) / (c.maxAngle - 4f))); guc += (hedef - guc) * k;
            }
            return yon * guc;
        }
    }

    /// <summary>Oyuncunun telefonu dogal tutusu. Egmezken yavasca izlenir; EG'ye basarken yapilan yatis boylece kaybolmaz.</summary>
    public class DogalDurus
    {
        const float Sure = 0.9f;
        public Vector3 Yon = Vector3.zero;
        public void Tick(Vector3 g, float dt)
        {
            if (g.sqrMagnitude < 1e-4f) return; g = g.normalized;
            Yon = Yon.sqrMagnitude < 1e-4f ? g : Vector3.Lerp(Yon, g, 1f - Mathf.Exp(-dt / Sure));
        }
    }

    /// <summary>EG enerjisi: 4 sn kullanim, 6 sn dolum (gercek zaman).</summary>
    public class EnergyModel
    {
        readonly TiltCfg c;
        public float Value = 1f;
        public bool Active;
        bool locked;

        public EnergyModel(TiltCfg cfg) { c = cfg; }
        public void Reset() { Value = 1f; Active = false; locked = false; }

        public bool Tick(float dt, bool want)
        {
            if (!want) locked = false;
            if (want && !locked && Value > 0f)
            {
                Active = true;
                Value -= dt / c.useSeconds;
                if (Value <= 0f) { Value = 0f; Active = false; locked = true; }
            }
            else
            {
                Active = false;
                Value = Mathf.Min(1f, Value + dt / c.refillSeconds);
            }
            return Active;
        }
        public void Ekle(float pay) { if (pay > 0f) { Value = Mathf.Min(1f, Value + pay); locked = false; } }
    }

    /// <summary>EG ile silahin dengesi: EG kendi basina agir dolar, silah ve bomba ile indirilen dusman onu doldurur.</summary>
    public static class EgKurali
    {
        /// <summary>Bos gosterge kac saniyede kendiliginden dolar. Ilk uc bolum ogretir, sonra agirlasir.</summary>
        public static float Dolum(int bolum) { return bolum <= 2 ? 6f : bolum <= 5 ? 9f : 13f; }
        /// <summary>Denize dokunce donen pay: ilk uc bolumde tam, sonra yari.</summary>
        public static float DenizK(int bolum) { return bolum <= 2 ? 1f : 0.5f; }
        public static float Silah(EnemyKind k, bool kafa, bool patlama) { return (k == EnemyKind.Kaptan || k == EnemyKind.Komutan ? 0.5f : 0.20f) + (kafa ? 0.12f : 0f) + (patlama ? 0.05f : 0f); }
        public const float KilitSn = 15f;
        /// <summary>Dumen kilidi: akin basinda EG kisa sure calismaz, silahla dayanilir.</summary>
        public static bool Kilit(int her, int akin) { return her > 0 && akin > 0 && akin % her == her - 1; }
    }

    public class WeaponModel
    {
        public readonly WeaponCfg cfg;
        public int Ammo;
        public float ReloadLeft;
        public float Cooldown;

        public WeaponModel(WeaponCfg c) { cfg = c; Ammo = c.magazine; }
        public bool Reloading { get { return ReloadLeft > 0f; } }
        public bool CanFire { get { return Ammo > 0 && Cooldown <= 0f && ReloadLeft <= 0f; } }
        public float ShotDamage { get { return cfg.damage * cfg.pellets; } }

        /// <summary>Uzaklikla azalan hasar: tam menzile kadar 1, menzil sonunda 0,35.</summary>
        public static float MesafeCarpani(WeaponCfg c, float d)
        {
            if (c.fullDamageRange <= 0f || d <= c.fullDamageRange) return 1f;
            return Mathf.Lerp(1f, 0.35f, Mathf.Clamp01((d - c.fullDamageRange) / Mathf.Max(0.01f, c.range - c.fullDamageRange)));
        }

        /// <summary>Doldurma adimlari: sarjor cikar, takilir (mermi o an dolar), kurulur.</summary>
        public const float Cik = 0.20f, Tak = 0.57f, Kur = 0.83f;
        /// <summary>Bu karede gecilen adim: 0 yok, 1 cikti, 2 takildi, 3 kuruldu.</summary>
        public int Adim;
        public float DolumOrani { get { return ReloadLeft > 0f ? 1f - ReloadLeft / cfg.reloadSeconds : 0f; } }

        public void Reset() { Ammo = cfg.magazine; ReloadLeft = 0f; Cooldown = 0f; Adim = 0; }

        public bool Fire()
        {
            if (!CanFire) return false;
            Ammo--;
            Cooldown = 1f / cfg.shotsPerSecond;
            if (Ammo == 0) StartReload();
            return true;
        }

        /// <summary>Doldurma oyuncunundur. Yalniz son birkac mermi kaldiysa ve bir suredir hedef yoksa kendiliginden dolar.</summary>
        public bool TazeleGerek(float hedefsizSure) { return ReloadLeft <= 0f && Ammo <= Math.Max(1, cfg.magazine * 3 / 20) && hedefsizSure > 2.5f; }
        public void Doldur() { Ammo = cfg.magazine; ReloadLeft = 0f; }

        public void StartReload() { if (ReloadLeft <= 0f && Ammo < cfg.magazine) ReloadLeft = cfg.reloadSeconds; }

        /// <summary>true donerse dolum bu karede bitti.</summary>
        public bool Tick(float dt)
        {
            Adim = 0; if (Cooldown > 0f) Cooldown -= dt;
            if (ReloadLeft > 0f)
            {
                float u0 = DolumOrani; ReloadLeft -= dt; float u1 = ReloadLeft > 0f ? DolumOrani : 1f;
                if (u0 < Cik && u1 >= Cik) Adim = 1; if (u0 < Tak && u1 >= Tak) { Adim = 2; Ammo = cfg.magazine; } if (u0 < Kur && u1 >= Kur) Adim = 3;
                if (ReloadLeft <= 0f) { ReloadLeft = 0f; Ammo = cfg.magazine; return true; }
            }
            else if (Ammo == 0) StartReload();
            return false;
        }
    }

    public class HealthModel
    {
        readonly PlayerCfg c;
        public float Hp;
        public float SinceDamage;
        public float Toplam;   // bolumde alinan toplam hasar

        public HealthModel(PlayerCfg cfg) { c = cfg; Hp = cfg.hp; SinceDamage = 999f; }
        public bool Dead { get { return Hp <= 0f; } }
        public float Ratio { get { return Mathf.Clamp01(Hp / c.hp); } } public float EnCok { get { return c.hp; } }
        public void Reset() { Hp = c.hp; SinceDamage = 999f; Toplam = 0f; }

        public void Damage(float d)
        {
            if (Dead) return;
            Hp = Mathf.Max(0f, Hp - d); Toplam += d;
            SinceDamage = 0f;
        }

        /// <summary>Komutan odulu: en cok can artar ve can dolar.</summary>
        public void EkCan(float v) { c.hp += v; Hp = c.hp; }
        public void Canlan(float oran) { Hp = c.hp * oran; SinceDamage = 0f; }
        public void Heal(float v) { if (!Dead) Hp = Mathf.Min(c.hp, Hp + v); }

        public void Tick(float dt)
        {
            if (Dead) return;
            SinceDamage += dt;
            float tavan = c.hp * c.regenTavan;
            if (SinceDamage >= c.regenDelay && Hp < tavan) Hp = Mathf.Min(tavan, Hp + c.regenPerSecond * dt);
        }
    }

    public static class EnemyRules
    {
        public static float SlideThreshold(EnemyCfg c, int footHits)
        {
            if (c.slideAngle > 0f) return c.slideAngle;
            if (c.footHitsNeeded > 0 && footHits >= c.footHitsNeeded) return c.slideAngleAfterFoot;
            return float.PositiveInfinity;
        }

        public static bool ShouldSlide(EnemyCfg c, int footHits, float tiltAngle)
        {
            return tiltAngle >= SlideThreshold(c, footHits) - 0.001f;
        }

        public static bool ShieldBlocks(EnemyCfg c, Vector3 enemyForward, Vector3 shotDir, bool sliding)
        {
            if (!c.frontShield || sliding) return false;
            enemyForward.y = 0f; shotDir.y = 0f;
            if (enemyForward.sqrMagnitude < 1e-6f || shotDir.sqrMagnitude < 1e-6f) return false;
            return Vector3.Angle(enemyForward, -shotDir) < c.shieldHalfAngle;
        }

        /// <summary>Govdesi guverte kenarini gecen dusman artik duser; egim bitse de geri cekilmez.</summary>
        public static bool KenariGecti(float x, float z, float halfW, float halfL) { return Mathf.Abs(x) > halfW - 0.12f || Mathf.Abs(z) > halfL - 0.12f; }

        /// <summary>Kancali asker: kemerinde halat tasir, gemi yatinca bir kez tutunur. Sayisi bellidir; sans yoktur.</summary>
        public static bool Kancali(EnemyKind k, int bolum, int kademe, bool usta, int sira)
        {
            if (k != EnemyKind.Asker && k != EnemyKind.Kosucu || bolum < 4) return false; int her = usta || kademe >= 3 ? 3 : bolum >= 12 && kademe == 0 ? 6 : 4; return sira % her == her - 1;
        }
        /// <summary>Kancaya asili kalabildigi sure (oyun saniyesi; egerken zaman 0,75 aktigi icin yaklasik 2 gercek saniye).</summary>
        public const float KancaSure = 1.5f;

        public static bool IsHeadHit(EnemyCfg c, float heightFromGround)
        {
            return heightFromGround >= c.height * 0.84f;
        }

        public static bool IsFootHit(EnemyCfg c, float heightFromGround)
        {
            return heightFromGround <= c.height * c.footZone;
        }
    }

    public static class TimeRule
    {
        public static float Scale(bool paused, bool hitStop, bool tilting, float tiltScale)
        {
            if (paused || hitStop) return 0f;
            return tilting ? tiltScale : 1f;
        }
    }

    /// <summary>Ayni bolumde ust uste kaybeden oyuncuya gorunmeyen destek; kazaninca sifirlanir.</summary>
    public class Yardim
    {
        int bolum = -1, seri;
        public int Seri { get { return seri; } }
        public void Basla(int index) { if (index != bolum) { bolum = index; seri = 0; } }
        public void Kaybetti() { seri = Math.Min(seri + 1, 4); }
        public void Kazandi() { seri = 0; }
        /// <summary>Kayip geri alindi (yeniden canlanma).</summary>
        public void Geri() { seri = Math.Max(0, seri - 1); }
        /// <summary>Dusman hasari carpani: 1, 0.72, 0.52, 0.40, 0.32.</summary>
        public float Hasar { get { return seri == 0 ? 1f : (seri == 1 ? 0.72f : (seri == 2 ? 0.52f : (seri == 3 ? 0.40f : 0.32f))); } }
        /// <summary>Iki kez ust uste kaybedince kalkan cok sayida onden isabetle kirilir: egmeyi cozemeyen oyuncu da tikanmaz.</summary>
        public int KalkanDayanim { get { return seri >= 2 ? Math.Max(8, 22 - seri * 4) : int.MaxValue; } }
        /// <summary>Saldiri uyarisi uzar: kacmaya zaman kalir.</summary>
        public float Uyari { get { return 1f + 0.15f * seri; } }
    }

    /// <summary>Usta zorlugu: gizli yardim yok, dusman sert, hizli ve isabetli; can gec dolar.</summary>
    public static class UstaKurali { public const float Hasar = 2.3f, Uyari = 0.66f, Aralik = 0.5f, CanGecikme = 9f, IsabetEk = 0.18f, Can = 1.2f; }

    /// <summary>Efsane: USTA'yi bitirene. Can kendiliginden dolmaz, dusman daha kalabalik, dayanikli ve isabetli.</summary>
    public static class EfsaneKurali { public const float Hasar = 3.2f, Uyari = 0.55f, Aralik = 0.4f, CanGecikme = 9999f, IsabetEk = 0.30f, Can = 1.45f; public const int CanliEk = 2, Gerek = 6; }

    /// <summary>Can cubugu: %45'e kadar yesil, %25'e kadar turuncu, altinda kirmizi ve ekran kenari kanlanir.</summary>
    public static class CanGosterge
    {
        public static int Kademe(float oran) { return oran > 0.6f ? 0 : (oran > Tehlike ? 1 : 2); }
        public static float Kan(float oran) { return oran > Tehlike || oran <= 0f ? 0f : 0.45f + 0.45f * (1f - oran / Tehlike); }
        /// <summary>Bu oranin altinda kenarlar kanar, can cubugu atar ve kalp sesi duyulur.</summary>
        public const float Tehlike = 0.35f;
        /// <summary>Iki kalp atisi arasi (sn): can azaldikca hizlanir.</summary>
        public static float KalpAraligi(float oran) { return Mathf.Lerp(0.48f, 1.05f, Mathf.Clamp01(oran / Tehlike)); }
    }

    /// <summary>Art arda denize dokme zinciri: her yeni dusus sureyi tazeler.</summary>
    public class Zincir
    {
        public const float Sure = 6f;
        public int Sayi, EnIyi; float kalan;
        /// <summary>Uzayan zincirde enerji iadesi azalir: ayni yerden surekli EG basmak tek basina yetmesin.</summary>
        public static float IadeK(int z) { return z <= 5 ? 1f : z <= 10 ? 0.5f : 0.2f; }
        public void Reset() { Sayi = EnIyi = 0; kalan = 0f; }
        public int Dustu() { Sayi = kalan > 0f ? Sayi + 1 : 1; kalan = Sure; EnIyi = Math.Max(EnIyi, Sayi); return Sayi; }
        public void Tick(float dt) { if (kalan > 0f) { kalan -= dt; if (kalan <= 0f) Sayi = 0; } }
    }

    /// <summary>
    /// Denizin kendi yatirisi: belli araliklarla buyuk dalga vurur. Once ters yana hafif cekilir (uyari), sonra tepe yapar.
    /// Oyuncu ayni anda ayni yone egerse dusmanlar toplu halde denize gider.
    /// </summary>
    public class DalgaModel
    {
        public const float Uyari = 1.7f, Vurus = 1.7f, Tepe = 12f, Cekilme = 3.5f;
        float aralik; readonly System.Random r; float t;
        /// <summary>Kariyerde kademe degisince dalgalar siklasir; suren dalga bozulmaz.</summary>
        public void Sikligi(float a) { aralik = a; if (t < -a) t = -a; }
        public float Yon = 1f; public int Sayi;
        public bool Uyariyor { get { return aralik > 0f && t >= 0f && t < Uyari; } }
        public bool Vuruyor { get { return aralik > 0f && t >= Uyari && t < Uyari + Vurus; } }
        public DalgaModel(float aralik, int tohum) { this.aralik = aralik; r = new System.Random(tohum); t = -aralik * 0.7f; Yon = r.NextDouble() < 0.5 ? -1f : 1f; }

        /// <summary>Saga (+x) derece. uyariBasladi: bu adimda uyari yeni basladi.</summary>
        public float Tick(float dt, out bool uyariBasladi)
        {
            uyariBasladi = false; if (aralik <= 0f) return 0f;
            float once = t; t += dt;
            if (once < 0f && t >= 0f) { uyariBasladi = true; Sayi++; }
            if (t < 0f) return 0f;
            if (t < Uyari) return -Yon * Cekilme * Mathf.Sin(Mathf.PI * t / Uyari);
            if (t < Uyari + Vurus) return Yon * Tepe * Mathf.Min(1f, 1.35f * Mathf.Sin(Mathf.PI * (t - Uyari) / Vurus));
            t = -aralik * (0.85f + 0.3f * (float)r.NextDouble()); Yon = r.NextDouble() < 0.6 ? -Yon : Yon; return 0f;
        }
    }

    /// <summary>DRON: birkac saniye tepeden bakis, sonra sarj.</summary>
    public class DronModel
    {
        public const float Sure = 10f, Sarj = 24f; readonly float sure, sarj; float kalan, bekle;
        public DronModel(float gelistirme) { sure = Sure + 1.5f * gelistirme; sarj = Sarj - 4f * gelistirme; }
        public bool Acik { get { return kalan > 0f; } }
        public bool Hazir { get { return kalan <= 0f && bekle <= 0f; } }
        public float Kalan { get { return kalan; } }
        /// <summary>1: hazir, 0: yeni bitti.</summary>
        public float Doluluk { get { return Acik ? kalan / sure : 1f - Mathf.Clamp01(bekle / sarj); } }
        public float SarjSn { get { return Mathf.Max(0f, bekle); } }
        public bool Ac() { if (!Hazir) return false; kalan = sure; return true; }
        public void Kapat() { if (Acik) { kalan = 0f; bekle = sarj; } }
        public void Tick(float dt) { if (kalan > 0f) { kalan -= dt; if (kalan <= 0f) { kalan = 0f; bekle = sarj; } } else if (bekle > 0f) bekle -= dt; }
    }

    /// <summary>Zipkin: cekme hizi, sure ve kopma kurali.</summary>
    public static class ZipkinKurali
    {
        public const float Sure = 4.5f, Yakin = 2.4f, Uyari = 1.15f, Bekleme = 9f, SavurSure = 0.55f; public const int AmiralDayanim = 4;
        public static bool Zipkinci(EnemyKind k, int her, int sira) { return her > 0 && k == EnemyKind.Asker && sira % her == her - 1; }
        /// <summary>Oyuncu yuruyerek karsi koyabilsin: cekis her zaman kosudan yavastir; atan kayiyorsa hizlanir.</summary>
        public static float Hiz(float uzak, bool comelik, bool kayiyor) { return (kayiyor ? 3.4f : 2.4f) * (comelik ? 0.45f : 1f) * Mathf.Clamp01(uzak / 3f); }
    }

    /// <summary>Amiral gemiyi buz kutlesine vurur: once siren, sonra gemi bir yana yatar. Can azaldikca siklasir.</summary>
    public class BuzVurusu
    {
        public const float Uyari = 2f, Yatis = 2.4f, Aci = 15f; float bekle = 7f, t = -1f; int yon = 1; public int Sayi { get; private set; }
        public bool Uyariyor { get { return t >= 0f && t < Uyari; } } public bool Yatiyor { get { return t >= Uyari; } } public int Yon { get { return yon; } }
        public float Tick(float dt, float can, out bool uyari, out bool vurdu)
        {
            uyari = vurdu = false;
            if (t < 0f) { bekle -= dt; if (bekle > 0f) return 0f; t = 0f; yon = -yon; Sayi++; uyari = true; return 0f; }
            float once = t; t += dt; if (once < Uyari && t >= Uyari) vurdu = true; if (t < Uyari) return 0f;
            float u = (t - Uyari) / Yatis; if (u >= 1f) { t = -1f; bekle = Mathf.Lerp(8f, 15f, Mathf.Clamp01(can)); return 0f; } return yon * Aci * Mathf.Sin(Mathf.Sqrt(u) * Mathf.PI);
        }
    }

    /// <summary>Kupesteden tirmanma: kanca atilir, tirmanir, iceri atlar. u: 0..1</summary>
    public static class Tirmanis
    {
        public const float Kanca = 1.0f, Cikis = 1.7f, Asagi = 2.3f;
        public static float Toplam { get { return Kanca + Cikis; } }
        /// <summary>Guverteye gore yukseklik ve kenardan disari uzaklik (eksi: iceri).</summary>
        public static void Yer(float t, out float y, out float dis)
        {
            float u = Mathf.Clamp01((t - Kanca) / Cikis), a = Mathf.Clamp01(u / 0.78f), b = Mathf.Clamp01((u - 0.78f) / 0.22f);
            y = Mathf.Lerp(-Asagi, 0.25f, a) - 0.25f * b; dis = Mathf.Lerp(0.42f, -0.9f, b * b * (3f - 2f * b));
        }
        /// <summary>Bolum ilerledikce daha cok asker yandan tirmanir: kac dusmanda bir (0: hic).</summary>
        public static int Siklik(int bolum) { return bolum < 2 ? 0 : (bolum < 6 ? 5 : 4); }
    }

    /// <summary>Bolum sonu yildizi: bitirmek, az hasar almak, dusmani denize dokmek.</summary>
    public static class Yildiz
    {
        /// <summary>Ucuncu yildiz DENGE: hem denize dokmek hem silahla indirmek gerekir.</summary>
        public const float DengePayi = 0.25f;
        /// <summary>Kalabalik bolumde sinir da genisler.</summary>
        public static float HasarSiniri(int toplam) { return 40f + 3f * toplam; }
        public static bool AzHasar(float hasar, int toplam) { return hasar <= HasarSiniri(toplam); }
        public static bool Denge(int denize, int toplam) { return DenizYeter(denize, toplam) && SilahYeter(denize, toplam); }
        public static bool DenizYeter(int denize, int toplam) { return toplam > 0 && denize >= Mathf.CeilToInt(toplam * DengePayi); }
        public static bool SilahYeter(int denize, int toplam) { return toplam > 0 && toplam - denize >= Mathf.CeilToInt(toplam * DengePayi); }
        public static int Hesap(float hasar, int denize, int toplam) { return 1 + (AzHasar(hasar, toplam) ? 1 : 0) + (Denge(denize, toplam) ? 1 : 0); }
    }

    /// <summary>Dalga ve dogma sirasi. Ayni anda en fazla maxAlive dusman.</summary>
    public class WaveDirector
    {
        readonly LevelCfg lv;
        int maxAlive;
        public int EnCokCanli { set { maxAlive = value; } }
        readonly List<EnemyKind> queue = new List<EnemyKind>();
        int wave = -1;
        float timer;
        /// <summary>Kart secilirken yeni akin baslamaz.</summary>
        public Func<int, bool> Beklet; public bool SonAsker { get { return wave >= lv.waves.Length - 1 && queue.Count == 0 && Alive == 1; } } public int Kuyruk { get { return queue.Count; } }
        public int Alive, Killed, Spawned;
        public int Total;
        /// <summary>Kaptan'in cagirdigi destek: siranin basina girer.</summary>
        public void Takviye(EnemyKind k, int n) { for (int i = 0; i < n; i++) queue.Insert(0, k); Total += n; timer = Mathf.Min(timer, 0.4f); }

        readonly float aralikK;
        public WaveDirector(LevelCfg level, int maxAliveEnemies, float aralikCarpani = 1f, int ilkAkin = 0)
        {
            aralikK = aralikCarpani;
            lv = level; maxAlive = maxAliveEnemies; Total = level.Total;
            wave = ilkAkin - 1; NextWave();
        }

        public int WaveIndex { get { return wave; } }
        public int WaveCount { get { return lv.waves.Length; } }
        public int Remaining { get { return Total - Killed; } }
        public bool Cleared { get { return wave >= lv.waves.Length - 1 && queue.Count == 0 && Alive == 0; } }

        void NextWave()
        {
            wave++;
            if (wave >= lv.waves.Length) return;
            WaveCfg w = lv.waves[wave];
            int r = w.runners, s = w.shields, m = w.magnets, a = w.soldiers;
            for (int i = 0; i < w.nisanci; i++) queue.Add(EnemyKind.Nisanci);
            for (int i = 0; i < w.kaptan; i++) queue.Add(EnemyKind.Kaptan);
            for (int i = 0; i < w.komutan; i++) queue.Add(EnemyKind.Komutan);
            while (r + s + m + a > 0)
            {
                if (r > 0) { queue.Add(EnemyKind.Kosucu); r--; }
                if (a > 0) { queue.Add(EnemyKind.Asker); a--; }
                if (s > 0) { queue.Add(EnemyKind.Kalkanli); s--; }
                if (r > 0) { queue.Add(EnemyKind.Kosucu); r--; }
                if (m > 0) { queue.Add(EnemyKind.Miknatisli); m--; }
            }
            timer = w.firstDelay;
        }

        public void Tick(float dt, Func<EnemyKind, bool> spawn)
        {
            if (queue.Count == 0)
            {
                if (Alive == 0 && wave < lv.waves.Length - 1 && (Beklet == null || !Beklet(wave + 1))) NextWave();
                return;
            }
            timer -= dt;
            if (timer <= 0f && Alive < maxAlive)
            {
                if (spawn(queue[0]))
                {
                    queue.RemoveAt(0); Alive++; Spawned++;
                    timer = lv.waves[wave].interval * aralikK;
                }
                else timer = 0.5f;
            }
        }

        public void OnDead() { Alive--; Killed++; }
        /// <summary>Sira disindan gelen dusman (bottan tirmanan).</summary>
        public void Ekle() { Alive++; Spawned++; Total++; }
    }
}
