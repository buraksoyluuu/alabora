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
            weapons = new WeaponModel[root.cfg.weapons.Length];
            for (int i = 0; i < weapons.Length; i++) weapons[i] = new WeaponModel(root.cfg.weapons[i]);

            gun = Gercek.Var ? (SilahView)new TufekView(cam) : new GunView(cam);
            flash = Prims.Make(PrimitiveType.Cube, "NamluAtesi", cam, new Vector3(0.19f, -0.15f, 0.85f), Vector3.one * 0.12f, Pal.Warn, false, true);
            flash.SetActive(false);
        }

        public void Place(Vector3 pos, float startYaw, float levelHalfW, float levelHalfL, bool shotgun)
        {
            halfW = levelHalfW; halfL = levelHalfL; donanim = g.Donanimim(shotgun); hasShotgun = donanim.Adet > 1; Comelik = Havada = false; boy = 1f; Boyla();
            PlayerCfg kc = pc.Kopya(); kc.hp += donanim.can + (g.Sonsuz ? KariyerKurali.RutbeCan * g.save.Rutbe : 0f); kosuHasar = 1f; dengeSayisi = 0; if (g.Usta) kc.regenDelay = UstaKurali.CanGecikme; health = new HealthModel(kc);
            for (int i = 0; i < weapons.Length; i++) weapons[i] = new WeaponModel(donanim.Silah(g.cfg.weapons[i], i));
            cc.enabled = false;
            transform.SetPositionAndRotation(pos, Quaternion.identity);
            cc.enabled = true;
            yaw = startYaw; pitch = 0f; vy = 0f; shake = 0f; kick = 0f; current = Main; OnTarget = false;
            toplamBakis = toplamYol = sonBakis = 0f; hizi = Vector3.zero;
            health.Reset();
            for (int i = 0; i < weapons.Length; i++) weapons[i].Reset();
            flash.SetActive(false);
            gun.Reset(current);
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
                if (sonAci < 4f) look *= 0.85f;
                else if (look.sqrMagnitude < 1e-4f && inp.Move.sqrMagnitude > 0.1f && !g.world.tilt.Active && Mathf.Abs(pitch) > 6f) pitch = Mathf.MoveTowards(pitch, 0f, 28f * dt);
            }
            yaw = Mathf.Repeat(yaw + look.x, 360f);
            pitch = Mathf.Clamp(pitch + look.y, -pc.pitchLimit, pc.pitchLimit);

            float bk = look.magnitude; toplamBakis += bk; sonBakis = bk > 0.02f ? 0f : sonBakis + dt;
            if (dt > 1e-5f) gun.Bak(look / dt, dt);

            // Hareket: kenardan dusmez (KARARLAR.md), egimde kaymaz
            Vector2 m = Vector2.ClampMagnitude(inp.Move, 1f);
            bool istek = inp.Crouch; if (Comelik && !istek && Physics.Raycast(transform.position + Vector3.up * 0.9f, Vector3.up, 0.95f, Layers.LevelMask)) istek = true;
            Comelik = istek; float b0 = boy; boy = Mathf.MoveTowards(boy, Comelik ? 0f : 1f, dt * 6.5f); if (b0 != boy) Boyla();
            Vector3 wish = Quaternion.Euler(0f, yaw, 0f) * new Vector3(m.x, 0f, m.y) * (pc.speed * Weapon.cfg.kosu * (Comelik ? pc.comelikHiz : 1f));
            bool yerde = cc.isGrounded; if (yerde && Havada && vy < -2f) { g.audioHub.Play(Sfx.Step, 0.7f); shake = Mathf.Max(shake, 0.15f); }
            Havada = !yerde && vy > -8f && Havada; vy = yerde ? -1f : vy - 12.5f * dt;
            if (inp.ConsumeJump() && yerde) { vy = pc.ziplama; Havada = true; g.audioHub.Play(Sfx.Step, 0.5f); }
            hizi = Vector3.MoveTowards(hizi, wish, pc.speed * dt / (wish.sqrMagnitude > hizi.sqrMagnitude ? 0.05f : 0.04f));   // kisa hizlanma: ani atlama yok
            toplamYol += hizi.magnitude * dt;
            Vector3 delta = (hizi + Vector3.up * vy) * dt;
            Vector3 p = transform.position;
            float lx = halfW - pc.edgeMargin, lz = halfL - pc.edgeMargin;
            float tx = Mathf.Clamp(p.x + delta.x, -lx, lx), tz = Mathf.Clamp(p.z + delta.z, -lz, lz);
            delta.x = tx - p.x; delta.z = tz - p.z;
            cc.Move(delta);

            // Silah
            WeaponModel w = Weapon;
            w.Tick(dt); if (w.Adim > 0) g.audioHub.Play(w.Adim == 1 ? Sfx.SarjorCik : (w.Adim == 2 ? Sfx.SarjorTak : Sfx.Kurma), 0.9f);
            if (inp.ConsumeSwap() && hasShotgun)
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
            stepAmp = Mathf.MoveTowards(stepAmp, g.save.shake ? Mathf.Clamp01(sp) : 0f, dt * 5f);
            UpdateCamera(dt);
            Vector3 o = cam.position, dir;
            OnTarget = FindTarget(o, cam.forward, w.cfg.range, out dir);
            hedefsiz = OnTarget ? 0f : hedefsiz + dt;
            if (w.TazeleGerek(hedefsiz)) Yenile();
            bool dip = YakinDusman(3.2f);   // burnunun dibindeki dusmana durbunle bakilmaz: kendiliginden iner, uzaklasinca doner
            bool yatik = g.world.tilt.Active || g.world.tilt.Angle > 4f;   // yatarken durbun iner: yakinlastirilmis ekran savrulmasin
            nisanli = ((inp.Aim && !dip && !yatik) || (Oto && OnTarget && !g.world.tilt.Active)) && current != 1;
            gun.Tick(w, Mathf.Clamp01(sp), g.save.shake, nisanli, dt);
            if (gun.Fov > 0f) g.cam.fieldOfView = gun.Fov;
            if ((inp.Fire || (Oto && OnTarget)) && w.CanFire && !g.dron.Acik) Shoot(w, o, dir);

            if (flashT > 0f) { flashT -= Time.unscaledDeltaTime; if (flashT <= 0f) flash.SetActive(false); }
        }

        bool nisanli;
        void Boyla() { cc.height = Mathf.Lerp(1.05f, pc.height, boy); cc.center = new Vector3(0f, cc.height * 0.5f, 0f); }
        bool YakinDusman(float m)
        {
            for (int i = 0; i < g.enemies.Count; i++) if (g.enemies[i].Alive && (g.enemies[i].transform.position - transform.position).sqrMagnitude < m * m) return true;
            return false;
        }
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
            WeaponModel w = Weapon; if (w.Reloading || w.Ammo >= w.cfg.magazine) return;
            w.StartReload(); g.audioHub.Play(Sfx.Click, 0.4f);
        }

        void UpdateCamera(float dt)
        {
            shake = Mathf.Max(0f, shake - dt * 2.5f);
            kick = Mathf.MoveTowards(kick, 0f, dt * 30f);
            Vector3 off = Vector3.zero;
            if (g.save.shake && shake > 0f) off = Random.insideUnitSphere * shake * g.cfg.feel.shakeAmount * 3f;
            cam.position = EyePos + off + Vector3.up * (Mathf.Abs(Mathf.Sin(stepPhase)) * 0.045f * stepAmp);
            cam.rotation = g.world.Rotation * Quaternion.Euler(pitch - (g.save.shake ? kick : 0f), yaw, 0f);
        }

        /// <summary>Nisan dusmandaysa ya da 3 derece icindeyse hedef vardir.</summary>
        bool FindTarget(Vector3 o, Vector3 f, float range, out Vector3 dir)
        {
            dir = f; sonAci = 90f;
            RaycastHit h;
            if (Physics.Raycast(o, f, out h, range, Layers.ShotMask) && h.collider.GetComponent<Enemy>() != null) { sonAci = 0f; return true; }
            float best = g.cfg.feel.aimAssistDegrees;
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
                    if (Physics.Raycast(o, d, out h, dist + 0.5f, Layers.ShotMask) && h.collider.gameObject == e.gameObject)
                    {
                        best = ang; dir = d; found = true;
                    }
                }
            }
            return found;
        }

        void Shoot(WeaponModel w, Vector3 o, Vector3 dir)
        {
            if (!w.Fire()) return;
            shotId++;
            Barrel vurulan = null;
            bool any = false, blocked = false, oldu = false, kafa = false;
            Vector3 muzzle = gun.Muzzle;
            Vector3 side = Vector3.Cross(dir, Vector3.up);
            if (side.sqrMagnitude < 1e-4f) side = Vector3.right;
            side.Normalize();
            for (int i = 0; i < w.cfg.pellets; i++)
            {
                Vector3 d = dir;
                if (w.cfg.hipSpread > 0f && !nisanli) d = Quaternion.AngleAxis(Random.Range(0f, 360f), dir) * (Quaternion.AngleAxis(Random.Range(0f, w.cfg.hipSpread), side) * dir);
                if (w.cfg.pellets > 1)
                    d = Quaternion.AngleAxis(Random.Range(0f, 360f), dir) * (Quaternion.AngleAxis(Random.Range(0f, w.cfg.spread), side) * dir);
                Vector3 end = o + d * w.cfg.range;
                RaycastHit h;
                if (Physics.Raycast(o, d, out h, w.cfg.range, Layers.ShotMask))
                {
                    end = h.point;
                    Enemy e = h.collider.GetComponent<Enemy>();
                    if (e != null)
                    {
                        HitKind r = e.TakeHit(h.point, d, w.cfg.damage * kosuHasar * WeaponModel.MesafeCarpani(w.cfg, h.distance), shotId, w.cfg.kafa);
                        if (r == HitKind.Blocked) { blocked = true; g.fx.Burst(h.point, Pal.Metal, 2, 3f); }
                        else if (r != HitKind.None) { any = true; oldu |= r == HitKind.Kill; g.ui.hud.HedefCan(e.hp / e.hpMax); kafa |= e.SonKafa && r == HitKind.Kill; g.fx.Kan_(h.point, d, h.distance, e.SonKafa || r == HitKind.Kill); }
                    }
                    else { g.fx.Burst(h.point, Pal.PlatformDark, 1, 2f); Barrel vr = h.collider.GetComponentInParent<Barrel>(); if (vr != null && vr != vurulan) { vurulan = vr; vr.Vur(); } }
                }
                g.fx.Tracer(muzzle, end, Pal.Warn);
            }
            g.audioHub.Play(current == 1 ? Sfx.Shotgun : (current == 2 ? Sfx.Rifle : (current == 3 ? Sfx.Hafif : Sfx.Pistol)), current == 3 ? 0.75f : 0.9f);
            if (any) g.ui.hud.Isabet(oldu);
            if (kafa && current != 1) g.ui.hud.Buyuk("TAM İSABET", 0.6f, true);
            if (any) { g.audioHub.Play(Sfx.Hit, 0.8f); if (oldu) g.HitStop(); }   // seri ateste her isabette durmak takilma gibi geliyordu
            else if (blocked) g.audioHub.Play(Sfx.Block, 0.7f);
            
            gun.Fire();
            g.fx.Shell(gun.Eject, cam.right * Random.Range(1.4f, 2.2f) + Vector3.up * Random.Range(1.2f, 2f), current == 1);
            flash.transform.position = muzzle;
            flash.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 90f));
            if (!Gercek.Var) { flash.SetActive(true); flashT = 0.04f; }
            kick = current == 1 ? 3.5f : (current == 2 ? 0.55f : (current == 3 ? 0.35f : 1.2f));
            shake = Mathf.Max(shake, current == 1 ? 0.5f : 0.12f);
        }

        public void Sars(float v) { shake = Mathf.Max(shake, v); }

        public void Damage(float amount, Vector3 from) { if (!health.Dead) g.ui.hud.DamageFrom(from); Damage(amount); }

        public void Damage(float amount)
        {
            if (health.Dead) return;
            health.Damage(amount);
            shake = 1f;
            g.audioHub.Play(Sfx.Hurt, 0.9f);
            g.Haptic(1);
            g.ui.hud.DamageFlash();
        }
    }
}
