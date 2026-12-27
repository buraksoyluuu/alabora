using UnityEngine;

namespace Alabora
{
    /// <summary>Oyuncu: hareket, nisan, otomatik ates, can. Oyuncu egimde kaymaz.</summary>
    public class PlayerController : MonoBehaviour
    {
        public HealthModel health;
        public WeaponModel[] weapons;
        public int current;
        public bool hasShotgun;      // birden cok silah var: DEGISTIR gorunur
        public Donanim donanim = Donanim.Hesapla(0, new int[Techizat.GucSayisi], true);
        public bool Comelik, Havada; float boy = 1f;   // 1: ayakta, 0: comelik
        /// <summary>Yatay hiz, tam kosunun payi.</summary>
        public float Hiz01 { get { return Mathf.Clamp01(hizi.magnitude / pc.speed); } }
        public Vector3 Hizi { get { return hizi; } }
        public float yaw, pitch;
        public bool OnTarget;

        GameRoot g;
        PlayerCfg pc;
        CharacterController cc;
        Transform cam;
        public SilahView gun;
        GameObject flash;
        float flashT, vy, shake, kick, stepPhase, stepAmp;
        float halfW = 3f, halfL = 10f;
        /// <summary>Ogretici icin: bolumde yapilan toplam donus (derece) ve yol (m).</summary>
        public float toplamBakis, toplamYol, sonBakis; Vector3 hizi;
        int shotId; float hedefsiz, sonAci = 90f;

        // ---------- Donanim ----------

        public readonly SilahDurum[] durumlar = new SilahDurum[5]; public UltraSilah ultra; public SilahDurum Durum { get { return durumlar[current]; } } readonly Tepki tepki = new Tepki();
        /// <summary>Sahne disi: reklamla denenen silah (-1 yok). Yalniz siradaki bolumde gecerlidir.</summary>
        public int denemeSilah = -1; public int SilahNo { get { return durumlar[current] != null ? durumlar[current].tanim.no : 2; } } public int bomba; float hizK = 1f, bombaT; int zorSilah = -1; public bool NisanAcik { get { return nisanli; } }
        /// <summary>Ozel oyun: yalniz bu silah kullanilir (-1: takili ana silah).</summary>
        public void TekSilahAl(int no) { ultra.Kapat(); zorSilah = no; DurumKur(); hasShotgun = false; current = no >= 0 ? Cephane.Silahlar[no].yuva : Main; gun.Reset(current); Gorunum(); }
        public void DurumKur()
        {
            for (int i = 0; i < 5; i++) { int z = GameRoot.BotSilah >= 0 && Cephane.Silahlar[GameRoot.BotSilah].yuva == i ? GameRoot.BotSilah : denemeSilah >= 0 && Cephane.Silahlar[denemeSilah].yuva == i ? denemeSilah : -1; if (zorSilah >= 0 && Cephane.Silahlar[zorSilah].yuva == i) z = zorSilah; durumlar[i] = g.save.env.Kur(g.cfg, i, donanim, z); weapons[i] = new WeaponModel(durumlar[i].cfg); if (i < 4 && durumlar[i].tanim.no > 3) donanim.silah[i] = true; }
            hasShotgun = donanim.Adet > 1; gun.Kur(durumlar, g.save.env); if (govde != null) govde.Giydir(g.save.env);
        }

        // ---------- Omuz kamerasi ----------

        OyuncuGovde govde; float omuzK; bool gorunur; Vector3 omuzYer; public bool Omuzda { get { return omuzK > 0.35f; } } public OyuncuGovde Govde { get { return govde; } }
        /// <summary>Silah ve govde gorunsun mu (acilista ve dronda gizlenir).</summary>
        public void Goster(bool v) { gorunur = v; Gorunum(); }
        void Gorunum() { gun.SetVisible(gorunur && !Omuzda); if (govde != null) govde.Goster(gorunur && Omuzda || g.dronGorus.Acik && !health.Dead); }
        bool Nisanlanir { get { return current == UltraKurali.Yuva ? false : current != 1 || durumlar[1].tanim.no == Cephane.Cekic || durumlar[1].eklenti[0] >= 0; } }
        public bool DurbunVar { get { return Nisanlanir; } } public float TamDurbun { get { return Omuzda ? 0f : gun.TamDurbun; } }

        /// <summary>Ana silah: gercekci gorunumde tufek, sade gorunumde tabanca.</summary>
        int Main { get { return Gercek.Var ? 2 : 0; } }
        public WeaponModel Weapon { get { return weapons[current]; } }
        public Vector3 EyePos { get { return transform.position + Vector3.up * Mathf.Lerp(pc.comelikGoz, pc.eyeHeight, boy); } }
        public Vector3 AimPoint { get { return transform.position + Vector3.up * (pc.height * 0.6f * Mathf.Lerp(0.62f, 1f, boy)); } }

        public void Init(GameRoot root, Transform camera)
        {
            g = root; pc = root.cfg.player; cam = camera;
            gameObject.layer = Layers.Player;
            cc = gameObject.AddComponent<CharacterController>();
            cc.height = pc.height; cc.radius = pc.radius;
            cc.center = new Vector3(0f, pc.height * 0.5f, 0f);
            cc.stepOffset = 0.3f; cc.slopeLimit = 45f;
            health = new HealthModel(pc);
            weapons = new WeaponModel[root.cfg.weapons.Length + 1];
            for (int i = 0; i < weapons.Length; i++) { durumlar[i] = g.save.env.Kur(root.cfg, i, donanim); weapons[i] = new WeaponModel(i < root.cfg.weapons.Length ? root.cfg.weapons[i] : durumlar[i].cfg); }

            gun = Gercek.Var ? (SilahView)new TufekView(cam) : new GunView(cam);
            if (Gercek.Var) { govde = new OyuncuGovde(root.transform, "oyun_"); govde.Goster(false); }
            flash = Prims.Make(PrimitiveType.Cube, "NamluAtesi", cam, new Vector3(0.19f, -0.15f, 0.85f), Vector3.one * 0.12f, Pal.Warn, false, true);
            flash.SetActive(false); ultra = new UltraSilah(g, this);
        }

        /// <summary>Kayan bir cisim oyuncuyu guvertenin icine bastirirsa altina duser ve bolum bitmezdi (18. bolum takilmasi): bulundugu yere geri konur.</summary>
        void GuverteyeDon()
        {
            Vector3 p = transform.position; float lx = halfW - pc.edgeMargin, lz = halfL - pc.edgeMargin; p = new Vector3(Mathf.Clamp(p.x, -lx, lx), 0f, Mathf.Clamp(p.z, -lz, lz)); UnityEngine.AI.NavMeshHit h; if (UnityEngine.AI.NavMesh.SamplePosition(p, out h, 3f, UnityEngine.AI.NavMesh.AllAreas)) p = h.position;
            p.y = 0.08f; cc.enabled = false; transform.position = p; cc.enabled = true; vy = -1f; hizi = Vector3.zero; Havada = false; Debug.LogWarning("[Alabora] Oyuncu guverteye geri alindi");
        }
        /// <summary>Kosu surerken yeni mekana gecis: yalniz yer ve bakis degisir.</summary>
        public void Tasi(Vector3 pos) { cc.enabled = false; transform.SetPositionAndRotation(pos, Quaternion.identity); cc.enabled = true; yaw = pitch = vy = 0f; hizi = Vector3.zero; Havada = false; UpdateCamera(0f); }
        public void Place(Vector3 pos, float startYaw, float levelHalfW, float levelHalfL, bool shotgun)
        {
            halfW = levelHalfW; halfL = levelHalfL; donanim = g.Donanimim(shotgun); Comelik = Havada = false; boy = 1f; Boyla();
            PlayerCfg kc = pc.Kopya(); kc.hp += donanim.can + g.save.env.CanEk + 20f * g.ekBomba + (g.Sonsuz ? KariyerKurali.RutbeCan * g.save.Rutbe : 0f); kosuHasar = 1f; dengeSayisi = 0; if (g.Usta) kc.regenDelay = g.Efsane ? EfsaneKurali.CanGecikme : UstaKurali.CanGecikme; else if (donanim.termal) kc.regenDelay = Mathf.Max(1f, kc.regenDelay - 1.2f); health = new HealthModel(kc);
            zorSilah = -1; DurumKur(); hizK = g.save.env.HizK; bomba = BombaHak; bombaT = 0f; tepki.Reset(); omuzK = g.save.omuz && govde != null && !GameRoot.BotMode ? 1f : 0f; omuzYer = Vector3.zero;
            cc.enabled = false;
            transform.SetPositionAndRotation(pos, Quaternion.identity);
            cc.enabled = true;
            yaw = startYaw; pitch = 0f; vy = 0f; shake = 0f; kick = yanKick = 0f; current = GameRoot.BotSilah >= 0 && !Cephane.Silahlar[GameRoot.BotSilah].Ultra ? Cephane.Silahlar[GameRoot.BotSilah].yuva : denemeSilah >= 0 && !Cephane.Silahlar[denemeSilah].Ultra ? Cephane.Silahlar[denemeSilah].yuva : Main; UltraKur(); OnTarget = false;
            toplamBakis = toplamYol = sonBakis = 0f; hizi = Vector3.zero;
            health.Reset();
            for (int i = 0; i < weapons.Length; i++) weapons[i].Reset();
            flash.SetActive(false);
            gun.Reset(current); gorunur = true; Gorunum();
            UpdateCamera(0f);
        }

        public void Tick(IGameInput inp, float dt)
        {
            if (health.Dead) return;
            health.Tick(dt);

            // Bakis
            WeaponModel w0 = Weapon;
            Vector2 look = inp.ConsumeLook();
            // Nisan surtunmesi: hedefin yanindan gecerken parmak yavaslar. Bosta yururken bakis ufka doner.
            if (!GameRoot.BotMode)
            {
                if (nisanli) look *= Mathf.Lerp(0.45f, 0.9f, Mathf.InverseLerp(20f, 40f, w0.cfg.gorus));
                if (sonAci < 4f) look *= Yenilik.Acik(Yeni.NisanYardimi) ? (Yenilik.Acik(Yeni.OtoNisan) && !g.Usta ? OtoNisan.Surtunme(NisanKurali.Surtunme(g.save.nisanY), g.save.nisanY, g.save.nisanPay) : NisanKurali.Surtunme(g.save.nisanY)) : 0.85f;
                else if (look.sqrMagnitude < 1e-4f && inp.Move.sqrMagnitude > 0.1f && !g.world.tilt.Active && Mathf.Abs(pitch) > 6f) pitch = Mathf.MoveTowards(pitch, 0f, 28f * dt);
            }
            yaw = Mathf.Repeat(yaw + look.x, 360f);
            pitch = Mathf.Clamp(pitch + look.y, -pc.pitchLimit, pc.pitchLimit);

            float bk = look.magnitude; toplamBakis += bk; sonBakis = bk > 0.02f ? 0f : sonBakis + dt;
            if (dt > 1e-5f) gun.Bak(look / dt, dt);

            // Hareket: kenardan dusmez (KARARLAR.md), egimde kaymaz
            OzelMotor oz = g.ozel; Vector2 m = oz != null && oz.Tutunuyor ? Vector2.zero : Vector2.ClampMagnitude(inp.Move, 1f);
            bool istek = inp.Crouch; if (Comelik && !istek && Physics.Raycast(transform.position + Vector3.up * 0.9f, Vector3.up, 0.95f, Layers.LevelMask)) istek = true;
            Comelik = istek; float b0 = boy; boy = Mathf.MoveTowards(boy, Comelik ? 0f : 1f, dt * 6.5f); if (b0 != boy) Boyla();
            Vector3 wish = Quaternion.Euler(0f, yaw, 0f) * new Vector3(m.x, 0f, m.y) * (pc.speed * hizK * Weapon.cfg.kosu * (Comelik ? pc.comelikHiz : 1f) * (oz != null ? oz.SuHiz : 1f));
            bool yerde = cc.isGrounded; if (yerde && Havada && vy < -2f) { g.audioHub.Play(Sfx.Step, 0.7f); shake = Mathf.Max(shake, 0.15f); }
            Havada = !yerde && vy > -8f && Havada; vy = yerde ? -1f : vy - 12.5f * dt;
            if (inp.ConsumeJump() && yerde) { vy = pc.ziplama; Havada = true; g.audioHub.Play(Sfx.Step, 0.5f); }
            hizi = Vector3.MoveTowards(hizi, wish, pc.speed * dt / (wish.sqrMagnitude > hizi.sqrMagnitude ? 0.05f : 0.04f));   // kisa hizlanma: ani atlama yok
            toplamYol += hizi.magnitude * dt;
            Vector3 delta = (hizi + (oz != null ? oz.Kayis : Vector3.zero) + g.BuzKayis + g.zipkin.Cekis + Vector3.up * vy) * dt;
            Vector3 p = transform.position;
            float lx = halfW - pc.edgeMargin, lz = halfL - pc.edgeMargin;
            float tx = Mathf.Clamp(p.x + delta.x, -lx, lx), tz = Mathf.Clamp(p.z + delta.z, -lz, lz);
            delta.x = tx - p.x; delta.z = tz - p.z;
            cc.Move(delta); if (transform.position.y < -0.3f) GuverteyeDon();

            // Silah
            WeaponModel w = Weapon;
            w.Tick(dt); if (w.Adim > 0) g.audioHub.Play(w.Adim == 1 ? Sfx.SarjorCik : (w.Adim == 2 ? Sfx.SarjorTak : Sfx.Kurma), 0.9f);
            if (inp.ConsumeSwap() && hasShotgun && !ultra.Acik)
            {
                current = donanim.Sonraki(current);
                gun.Swap(current);
                g.audioHub.Play(Sfx.Swap, 0.8f);
                w = Weapon;
            }

            float sp = new Vector2(delta.x, delta.z).magnitude / Mathf.Max(1e-4f, pc.speed * dt);
            float once = stepPhase % Mathf.PI;
            stepPhase = Mathf.Repeat(stepPhase + dt * 9f * sp, Mathf.PI * 2f);
            if (sp > 0.25f && stepPhase % Mathf.PI < once) g.audioHub.Play(Sfx.Step, 0.35f);
            stepAmp = Mathf.MoveTowards(stepAmp, g.save.shake ? Mathf.Clamp01(sp) : 0f, dt * 5f); tepki.Tick(dt); Bomba(inp, dt);
            UpdateCamera(dt);
            Vector3 o = Goz, dir;
            OnTarget = FindTarget(o, cam.forward, w.cfg.range, out dir);
            if (sonAci < 20f && !g.dron.Acik && !g.world.tilt.Active) g.save.nisanPay = OtoNisan.Guncelle(g.save.nisanPay, sonAci < 3f, dt);
            hedefsiz = OnTarget ? 0f : hedefsiz + dt;
            if (!ultra.Acik && w.TazeleGerek(hedefsiz)) Yenile();
            // Durbun her zaman aninda acilir: yatarken de, dusman dibindeyken de. Yatarken nisan salinir; tutamak azaltir.
            nisanli = (inp.Aim || (Oto && OnTarget && !g.world.tilt.Active)) && Nisanlanir;
            gun.Tick(w, Mathf.Clamp01(sp), g.save.shake, nisanli, dt);
            if (gun.Fov > 0f) g.cam.fieldOfView = Mathf.Lerp(gun.Fov, Mathf.Lerp(56f, gun.Fov, Mathf.InverseLerp(46f, 30f, gun.Fov)), omuzK); GovdeTick(m, Mathf.Clamp01(sp), inp, dt);
            bool bas = (inp.Fire || (Oto && OnTarget)) && bombaT <= 0f; if (!ultra.Tick(inp, dt, bas, o, dir, weapons[UltraKurali.Yuva]) && current != UltraKurali.Yuva && bas && w.CanFire && !g.dron.Acik) Shoot(Weapon, o, dir);

            if (flashT > 0f) { flashT -= Time.unscaledDeltaTime; if (flashT <= 0f) flash.SetActive(false); }
        }

        bool nisanli;

        // ---------- ULTRA ----------

        void UltraKur()
        {
            if (ultra == null) return; int no = durumlar[UltraKurali.Yuva].tanim.no; bool dene = denemeSilah >= 0 && Cephane.Silahlar[denemeSilah].Ultra, bot = GameRoot.BotMode, zor = GameRoot.BotSilah >= 0 && Cephane.Silahlar[GameRoot.BotSilah].Ultra;
            bool var = Gercek.Var && (bot ? zor || donanim.ultra && !UltraSilah.BotKapali : dene || donanim.ultra || no != Cephane.Poseidon && g.save.env.silah[no]); bool ilk = var && !bot && !dene && !g.save.ultraTanit;
            ultra.Kur(no, var, dene || ilk ? 1f : UltraKurali.Baslangic); if (!ultra.Var || !ilk) return; g.save.ultraTanit = true; g.Kaydet(); g.UltraTanit(no);
        }
        public void UltraTak(int i) { current = i; gun.Swap(i); Gorunum(); }
        public void UltraAtes(WeaponModel w, Vector3 o, Vector3 d) { Shoot(w, o, d); }
        public Vector3 UltraNamlu { get { return Omuzda && govde != null ? govde.Namlu : gun.Muzzle; } }
        public SilahModel UltraModel_ { get { return current != UltraKurali.Yuva ? null : Omuzda && govde != null ? govde.Elde : gun.Model(UltraKurali.Yuva); } }
        public void UltraTep(float tepme, float sars) { if (Omuzda && govde != null) govde.Geritep(); gun.Fire(); kick = tepme; shake = Mathf.Max(shake, sars); }
        void Boyla() { cc.height = Mathf.Lerp(1.05f, pc.height, boy); cc.center = new Vector3(0f, cc.height * 0.5f, 0f); }

        // ---------- El bombasi ----------

        public int BombaHak { get { return 2 + g.save.env.BombaEk + g.ekBomba; } }
        public bool BombaHazir { get { return bomba > 0 && !health.Dead; } }
        /// <summary>Basili tutunca yay gorunur, birakinca atilir.</summary>
        public bool BombaNisan { get; private set; }
        public Vector3 BombaCikis { get { return EyePos + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.25f, -0.12f, 0.45f); } } /// <summary>Bombanin havada kalacagi sure; BombaHiz okununca guncellenir.</summary>
        public float BombaSure { get; private set; } public Vector3 BombaHiz { get { float s; Vector3 v = ElBombasi.HedefHiz(BombaCikis, ElBombasi.Hedef(g, EyePos, Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward), out s); BombaSure = s; return v; } }
        Vector3 bombaYer, bombaSon; float bombaSonSure;   // birakinca son gorulen yay atilir
        void Bomba(IGameInput inp, float dt)
        {
            if (bombaT > 0f) bombaT -= dt; bool tut = inp.BombaTut && bomba > 0 && !g.dron.Acik && bombaT <= 0f; if (tut && !BombaNisan) g.audioHub.Play(Sfx.Pim, 0.9f);
            if (!tut && BombaNisan && !inp.BombaIptal && !g.dron.Acik) { bomba--; bombaT = 0.35f; g.audioHub.Play(Sfx.Swap, 0.6f); ElBombasi.At(g, bombaYer, bombaSon, false, bombaSonSure + ElBombasi.DususSonra); g.OlayBomba(); } BombaNisan = tut; if (tut) { bombaYer = BombaCikis; bombaSon = BombaHiz; bombaSonSure = BombaSure; } g.yay.Ciz(this, BombaNisan);
        }

        void GovdeTick(Vector2 m, float hiz01, IGameInput inp, float dt)
        {
            bool ist = g.save.omuz && govde != null && !GameRoot.BotMode && !nisanli; float o0 = omuzK; omuzK = Mathf.MoveTowards(omuzK, ist ? 1f : 0f, Mathf.Min(0.05f, Time.unscaledDeltaTime) * (nisanli ? 9f : 5f)); if (o0 != omuzK) Gorunum();
            if (govde == null || !(Omuzda || g.dronGorus.Acik)) return; Gorunum(); govde.kok.SetPositionAndRotation(transform.position, Quaternion.Euler(0f, yaw, 0f)); govde.SilahTak(Durum.tanim.no, Durum.eklenti, Durum.kaplama); govde.Tick(m, hiz01, pitch, Comelik, Havada, dt);
        }
        /// <summary>Atisin cikis noktasi. Omuz kamerasinda oyuncunun onunden baslar: arkandaki sandik mermiyi yemez.</summary>
        Vector3 Goz { get { return omuzK <= 0.01f ? cam.position : cam.position + cam.forward * Mathf.Max(0f, Vector3.Dot(EyePos - cam.position, cam.forward)); } }
        bool Oto { get { return g.save.autoFire && !GameRoot.BotMode; } }

        /// <summary>Komutan odulleri: yalniz bu kosuda gecerli.</summary>
        public float kosuHasar = 1f; int dengeSayisi;
        public void KomutanOduluAl(KomutanOdulu o)
        {
            if (o == KomutanOdulu.Hasar) kosuHasar += 0.15f;
            else if (o == KomutanOdulu.Can) health.EkCan(20f);
            else if (o == KomutanOdulu.Sarjor) { for (int i = 0; i < weapons.Length; i++) { weapons[i].cfg.magazine = Mathf.CeilToInt(weapons[i].cfg.magazine * 1.25f); weapons[i].Doldur(); } }
            else { dengeSayisi++; g.world.EgimSuresi(donanim.egimSure + 0.5f * dengeSayisi); }
        }

        /// <summary>Yeni kazanilan silahla basla.</summary>
        public void SilahAl(int i) { if (!donanim.silah[i]) return; current = i; gun.Reset(i); }

        /// <summary>Sarjoru elle ya da kendiliginden tazele.</summary>
        public void Yenile()
        {
            WeaponModel w = Weapon; if (ultra.Acik || w.Reloading || w.Ammo >= w.cfg.magazine) return;
            w.StartReload(); g.audioHub.Play(Sfx.Click, 0.4f);
        }

        void UpdateCamera(float dt)
        {
            shake = Mathf.Max(0f, shake - dt * 2.5f);
            kick = Mathf.MoveTowards(kick, 0f, dt * 30f); yanKick = Mathf.MoveTowards(yanKick, 0f, dt * 9f); salT += dt;
            Vector3 off = Vector3.zero;
            if (g.save.shake && shake > 0f) off = Random.insideUnitSphere * shake * g.cfg.feel.shakeAmount * 3f;
            cam.position = EyePos + off + Vector3.up * (Mathf.Abs(Mathf.Sin(stepPhase)) * 0.045f * stepAmp);
            float sal = nisanli && !GameRoot.BotMode ? Mathf.Clamp01(g.world.tilt.Angle / 14f) * 1.25f * Durum.egimSalinim : 0f; salK = Mathf.MoveTowards(salK, sal, dt * 5f);
            cam.rotation = g.world.Rotation * Quaternion.Euler(pitch - (g.save.shake ? kick : 0f) + Mathf.Sin(salT * 2.1f) * salK * 0.7f, yaw + Mathf.Sin(salT * 1.37f) * salK + (g.save.shake ? yanKick : 0f), 0f);
            if (omuzK > 0.001f)
            {
                // Omuz ustu: sagdan ve arkadan; duvara girmesin diye kure ile yol aranir
                float k = omuzK * omuzK * (3f - 2f * omuzK); Quaternion y = Quaternion.Euler(Mathf.Clamp(pitch, -50f, 60f), yaw, 0f); Vector3 b = EyePos + Vector3.up * 0.12f, h = y * new Vector3(0.62f, 0.10f, -2.35f); RaycastHit t; float l = h.magnitude;
                if (Physics.SphereCast(b, 0.18f, h / l, out t, l, Layers.LevelMask)) h *= Mathf.Max(0.12f, t.distance / l); omuzYer = dt <= 0f || omuzYer == Vector3.zero || h.sqrMagnitude < omuzYer.sqrMagnitude ? h : Vector3.Lerp(omuzYer, h, 1f - Mathf.Exp(-8f * dt)); cam.position = Vector3.Lerp(cam.position, b + omuzYer + off, k);
            }
        }

        float salT, salK, yanKick;
        /// <summary>Kosuda secilen guc hemen islenir.</summary>
        public void GucAl(KosuGucu k)
        {
            if (k == KosuGucu.ZirhDelen) kosuHasar += 0.20f; else if (k == KosuGucu.HafifBot) hizK *= 1.12f; else if (k == KosuGucu.BombaKemeri) bomba += 2;
            else if (k == KosuGucu.HizliTetik) for (int i = 0; i < weapons.Length; i++) weapons[i].cfg.shotsPerSecond *= 1.2f;
            else if (k == KosuGucu.GenisSarjor) for (int i = 0; i < weapons.Length; i++) { weapons[i].cfg.magazine = Mathf.CeilToInt(weapons[i].cfg.magazine * 1.35f); weapons[i].Doldur(); }
        }
        /// <summary>Seken mermi: vurulan dusmandan en yakin ikinciye.</summary>
        void Sek(Enemy e, Vector3 p, float hasar)
        {
            Enemy s = null; float en = 49f; for (int i = 0; i < g.enemies.Count; i++) { Enemy q = g.enemies[i]; if (q == e || !q.Alive) continue; float d = (q.Center - p).sqrMagnitude; if (d < en && !Physics.Linecast(p, q.Center, Layers.LevelMask)) { en = d; s = q; } }
            if (s == null) return; Vector3 y = (s.Center - p).normalized; g.fx.Tracer(p, s.Center, Pal.Warn); HitKind r = s.TakeHit(s.Center, y, hasar, shotId, 1f); if (r != HitKind.None && r != HitKind.Blocked) g.fx.Kan_(s.Center, y, 6f, r == HitKind.Kill); else if (r == HitKind.Blocked) g.fx.Burst(s.Center, Pal.Metal, 2, 3f);
        }
        /// <summary>Nisan dusmandaysa ya da 3 derece icindeyse hedef vardir.</summary>
        bool FindTarget(Vector3 o, Vector3 f, float range, out Vector3 dir)
        {
            dir = f; sonAci = 90f;
            RaycastHit h;
            if (Physics.Raycast(o, f, out h, range, Layers.ShotMask) && (h.collider.GetComponent<Enemy>() != null || IpSahibi(h.collider) != null || g.ozel != null && h.collider.GetComponent<BotParca>() != null)) { sonAci = 0f; return true; }
            float best = g.cfg.feel.aimAssistDegrees; if (Yenilik.Acik(Yeni.NisanYardimi) && !GameRoot.BotMode) best = NisanKurali.Aci(g.save.nisanY, best, nisanli ? Weapon.cfg.gorus : 99f, Weapon.cfg.shotsPerSecond); if (Yenilik.Acik(Yeni.OtoNisan) && !g.Usta) best = OtoNisan.Aci(best, g.save.nisanY, g.save.nisanPay);
            bool found = false;
            for (int i = 0; i < g.enemies.Count; i++)
            {
                Enemy e = g.enemies[i];
                if (!e.Alive) continue;
                int points = e.cfg.footHitsNeeded > 0 ? 2 : 1;
                for (int k = 0; k < points; k++)
                {
                    Vector3 v = (k == 0 ? e.Center : e.Feet) - o;
                    float dist = v.magnitude;
                    if (dist > range || dist < 0.01f) continue;
                    float ang = Vector3.Angle(f, v); if (ang < sonAci) sonAci = ang;
                    if (ang >= best * (dist < 9f && !nisanli && !GameRoot.BotMode ? 1.8f : 1f)) continue;   // dibe giren dusmana kalcadan ateste daha comert
                    Vector3 d = v / dist;
                    if (Physics.Raycast(o, d, out h, dist + 0.5f, Layers.ShotMask) && (h.collider.gameObject == e.gameObject || IpSahibi(h.collider) == e))
                    {
                        best = ang; dir = d; found = true;
                    }
                }
            }
            return found;
        }

        static Enemy IpSahibi(Collider c) { IpBag b = c.GetComponent<IpBag>(); return b != null ? b.e : null; }
        static readonly RaycastHit[] delik = new RaycastHit[24];

        void Shoot(WeaponModel w, Vector3 o, Vector3 dir)
        {
            if (!w.Fire()) return; SilahDurum sd = Durum; g.OlayAtis(); if (g.ozel != null) g.ozel.Atti();
            shotId++;
            Barrel vurulan = null; Enemy sekilen = null; Vector3 sekYer = Vector3.zero;
            bool any = false, blocked = false, oldu = false, kafa = false;
            Vector3 muzzle = Omuzda && govde != null ? govde.Namlu : gun.Muzzle; if (Omuzda && govde != null) govde.Geritep();
            Vector3 side = Vector3.Cross(dir, Vector3.up);
            if (side.sqrMagnitude < 1e-4f) side = Vector3.right;
            side.Normalize();
            for (int i = 0; i < w.cfg.pellets; i++)
            {
                Vector3 d = dir;
                if (w.cfg.hipSpread > 0f && !nisanli) d = Quaternion.AngleAxis(Random.Range(0f, 360f), dir) * (Quaternion.AngleAxis(Random.Range(0f, w.cfg.hipSpread), side) * dir);
                if (w.cfg.pellets > 1)
                    d = Quaternion.AngleAxis(Random.Range(0f, 360f), dir) * (Quaternion.AngleAxis(Random.Range(0f, w.cfg.spread), side) * dir);
                if (tepki.Aci > 0.01f && w.cfg.pellets == 1) d = Quaternion.AngleAxis(Random.Range(0f, 360f), dir) * (Quaternion.AngleAxis(Random.Range(0f, tepki.Aci), side) * d);
                Vector3 end = o + d * w.cfg.range;
                RaycastHit h;
                if (sd.tanim.patlar) { if (Physics.Raycast(o, d, out h, w.cfg.range, Layers.ShotMask)) end = h.point - d * 0.15f; g.fx.Tracer(muzzle, end, Pal.Warn); if (Patlama.Yap(g, end, 3.2f, w.cfg.damage * kosuHasar, sd.savur, Kaynak.Silah) > 0) any = true; continue; }
                if (sd.tanim.deler) { end = Del(w, sd, o, d, ref any, ref oldu, ref kafa, ref blocked); g.fx.Tracer(muzzle, end, Pal.Warn); continue; }
                if (Physics.Raycast(o, d, out h, w.cfg.range, Layers.ShotMask))
                {
                    end = h.point;
                    Enemy e = h.collider.GetComponent<Enemy>(), ipte = e == null ? IpSahibi(h.collider) : null;
                    if (ipte != null) { any = true; ipte.IpKopar(true); g.fx.Burst(h.point, Pal.Rope, 4, 3f); }
                    else if (e != null)
                    {
                        HitKind r = e.TakeHit(h.point, d, w.cfg.damage * kosuHasar * WeaponModel.MesafeCarpani(w.cfg, h.distance), shotId, w.cfg.kafa);
                        if (r == HitKind.Blocked) { blocked = true; g.fx.Burst(h.point, Pal.Metal, 2, 3f); }
                        else if (r != HitKind.None) { any = true; oldu |= r == HitKind.Kill; g.ui.hud.HedefCan(e.hp / e.hpMax); kafa |= e.SonKafa && r == HitKind.Kill; g.fx.Kan_(h.point, d, h.distance, e.SonKafa || r == HitKind.Kill); if (r == HitKind.Hit) Etki(sd, e, d, h.distance); if (sekilen == null) { sekilen = e; sekYer = h.point; } }
                        if (r == HitKind.Blocked && sd.savur > 0f) Etki(sd, e, d, h.distance);
                    }
                    else { g.fx.Burst(h.point, Pal.PlatformDark, 1, 2f); BotParca bp = h.collider.GetComponent<BotParca>(); if (bp != null) { any = true; oldu |= bp.Vur(w.cfg.damage * kosuHasar * WeaponModel.MesafeCarpani(w.cfg, h.distance), h.point); } Barrel vr = h.collider.GetComponentInParent<Barrel>(); if (vr != null && vr != vurulan) { vurulan = vr; vr.Vur(w.cfg.damage * w.cfg.pellets * (sd.tanim.Ultra ? 2f : 1f)); } else if (vr == null && bp == null) g.fx.MermiIzi(h.point, h.normal, sd.tanim.no); }
                }
                g.fx.Tracer(muzzle, end, Pal.Warn);
            }
            if (sekilen != null && g.guc.Sekme > 0f) Sek(sekilen, sekYer, w.cfg.damage * w.cfg.pellets * kosuHasar * g.guc.Sekme);
            bool his = Yenilik.Acik(Yeni.VurusHissi); SilahHissi sh = SilahHissi.Al(sd.tanim.no); float ses = current == 3 ? 0.75f : 0.9f;
            if (current == UltraKurali.Yuva) { } else if (his) g.audioHub.PlayPerde(AtisSesi(sd), ses, sh.perde * Random.Range(0.97f, 1.03f)); else g.audioHub.Play(AtisSesi(sd), ses); if (w.cfg.pellets == 1) tepki.At(w.cfg);
            if (any) g.ui.hud.Isabet(oldu, his && kafa);
            if (kafa) g.ui.hud.Basari("TAM İSABET");
            if (any)
            {
                g.audioHub.Play(Sfx.Hit, 0.8f);   // seri ateste her isabette durmak takilma gibi geliyordu: yalniz indirince durur
                if (oldu) { g.HitStop(his && kafa ? 1.7f : 1f); if (his) { if (kafa) { g.audioHub.Play(Sfx.KafaVurus, 0.85f); g.Haptic(1); } else g.audioHub.PlayPerde(Sfx.Indirme, 0.7f, Random.Range(0.94f, 1.06f)); } }
            }
            else if (blocked) g.audioHub.Play(Sfx.Block, 0.7f);
            
            gun.Fire();
            g.fx.Shell(gun.Eject, cam.right * Random.Range(1.4f, 2.2f) + Vector3.up * Random.Range(1.2f, 2f), current == 1);
            flash.transform.position = muzzle;
            flash.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 90f));
            if (!Gercek.Var) { flash.SetActive(true); flashT = 0.04f; }
            if (his) { float ny = nisanli ? 0.7f : 1f; kick = sh.tepme * ny; yanKick = Mathf.Clamp(yanKick + Random.Range(-1f, 1f) * sh.yan * ny, -1.6f, 1.6f); shake = Mathf.Max(shake, sh.sars); if (sh.titre >= 0) g.Haptic(sh.titre); }
            else { kick = current == 1 ? 3.5f : (current == 2 ? 0.55f : (current == 3 ? 0.35f : 1.2f)); shake = Mathf.Max(shake, current == 1 ? 0.5f : 0.12f); }
        }

        static Sfx AtisSesi(SilahDurum d)
        {
            if (d.alevsiz) return Sfx.Susturuculu; switch (d.tanim.no) { case Cephane.Kasirga: return Sfx.Hafif; case Cephane.Mizrak: case Cephane.Akrep: case Cephane.Cekic: return Sfx.Agir; case Cephane.Kraken: return Sfx.Bombaatar; case Cephane.Ari: return Sfx.Hafif; }
            int y = d.tanim.yuva; return y == 1 ? Sfx.Shotgun : (y == 2 ? Sfx.Rifle : (y == 3 ? Sfx.Hafif : Sfx.Pistol));
        }
        /// <summary>Silahin kendine has etkisi: savurma, yakma, sendeletme.</summary>
        void Etki(SilahDurum d, Enemy e, Vector3 yon, float mesafe)
        {
            if (!e.Alive) return; if (d.tanim.yakar) e.Yak(3f); if (d.sendelet > 1f) e.Sendelet(d.sendelet);
            if (d.savur > 0f) { yon.y = 0f; float k = d.savur * Mathf.Lerp(1f, 0.35f, Mathf.InverseLerp(6f, 18f, mesafe)); if (k > 1f) e.It(yon.normalized * k + Vector3.up * 0.6f); }
        }
        /// <summary>Mizrak: mermi en cok uc dusmani gecer; her birinde %20 zayiflar. Duvar durdurur.</summary>
        Vector3 Del(WeaponModel w, SilahDurum sd, Vector3 o, Vector3 d, ref bool any, ref bool oldu, ref bool kafa, ref bool blocked)
        {
            int n = Physics.RaycastNonAlloc(o, d, delik, w.cfg.range, Layers.ShotMask), gecen = 0; System.Array.Sort(delik, 0, n, UzaklikSira.I); Vector3 son = o + d * w.cfg.range; float k = 1f;
            for (int i = 0; i < n; i++)
            {
                RaycastHit h = delik[i]; Enemy e = h.collider.GetComponent<Enemy>(), ip = e == null ? IpSahibi(h.collider) : null; if (ip != null) { ip.IpKopar(true); any = true; continue; }
                if (e == null) { g.fx.Burst(h.point, Pal.PlatformDark, 1, 2f); BotParca bp = h.collider.GetComponent<BotParca>(); if (bp != null) { any = true; bp.Vur(w.cfg.damage * kosuHasar * k, h.point); return h.point; } Barrel v = h.collider.GetComponentInParent<Barrel>(); if (v != null) v.Vur(w.cfg.damage); else g.fx.MermiIzi(h.point, h.normal, sd.tanim.no); return h.point; }
                HitKind r = e.TakeHit(h.point, d, w.cfg.damage * kosuHasar * k, shotId, w.cfg.kafa); if (r == HitKind.Blocked) { blocked = true; g.fx.Burst(h.point, Pal.Metal, 2, 3f); } else if (r != HitKind.None) { any = true; oldu |= r == HitKind.Kill; kafa |= e.SonKafa && r == HitKind.Kill; g.ui.hud.HedefCan(e.hp / e.hpMax); g.fx.Kan_(h.point, d, h.distance, r == HitKind.Kill); }
                k *= 0.8f; if (++gecen >= 3) return h.point;
            }
            return son;
        }
        class UzaklikSira : System.Collections.Generic.IComparer<RaycastHit> { public static readonly UzaklikSira I = new UzaklikSira(); public int Compare(RaycastHit a, RaycastHit b) { return a.distance.CompareTo(b.distance); } }

        public void Sars(float v) { shake = Mathf.Max(shake, v); }

        public void Damage(float amount, Vector3 from) { if (!health.Dead) g.ui.hud.DamageFrom(from); Damage(amount); }

        public void Damage(float amount)
        {
            if (ultra != null && ultra.Acik) amount *= UltraKurali.Zirh;
            if (health.Dead || g.SonCekimde) return;
            health.Damage(amount); if (health.Dead && g.guc[KosuGucu.SonNefes] > 0 && !g.sonNefesBitti) { g.sonNefesBitti = true; health.Canlan(0.4f); g.ui.hud.Buyuk("SON NEFES", 1.4f); g.audioHub.Play(Sfx.Kalp, 1f); } if (g.ozel != null) g.ozel.Hasar(amount);
            shake = 1f;
            g.audioHub.Play(Sfx.Hurt, 0.9f);
            g.Haptic(1);
            g.ui.hud.DamageFlash();
        }
    }
}
