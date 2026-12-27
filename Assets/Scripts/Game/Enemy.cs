using UnityEngine;
using UnityEngine.AI;

namespace Alabora
{
    public enum HitKind { None, Blocked, Hit, Kill }

    /// <summary>
    /// Dusman NavMeshAgent ile yurur. Kayma esiginde Rigidbody'ye gecer,
    /// egim bitince NavMesh'e doner, donemezse duser.
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        public EnemyKind kind;
        public EnemyCfg cfg;
        public float hp, hpMax = 1f;
        public int footHits;
        public bool Alive;

        enum St { Walk, Windup, Slide, Dying, Dead, Tirman }
        St st = St.Dead;
        GameRoot g;
        NavMeshAgent agent;
        Rigidbody rb;
        GameObject warn;
        RigBase rig;
        CapsuleCollider col;
        Vector3 lastPos;
        float strikeT, deathT;
        float cooldown, windup, repath, knock, flatTime, kaymaT, disT;   // kaymaT: kesintisiz kayma suresi, disT: kenarin disinda gecen sure
        int lastFootShot = -1, engel; bool kalkanKirik;
        float yavas, uyariEk, taktikT, sikisT, yerdeT, kacisT, faz; Vector3 taktikP; bool kaciyor;
        static PhysicsMaterial slick; int seriKalan; float seriT, lazerT; Transform lazer, lazerUc; Vector3 lazerYer; bool ofkeli, tutunuyor; float tutunT; public Kaynak kaynak;
        /// <summary>Dron isareti: siperin arkasinda da gorunur.</summary>
        public float isaretT; public bool Isaretli { get { return isaretT > 0f; } } public bool varildan { get { return kaynak != Kaynak.Silah; } }

        // ---------- Tirmanma ----------

        float tirT; Vector3 tirIc, tirDis; Transform halat;
        public bool Tirmaniyor { get { return st == St.Tirman; } }
        /// <summary>Kupesteden gelir: once kanca sesi ve halat, sonra tirmanis. Bu sirada vurulan ya da gemi yatinca tutunamayan denize duser.</summary>
        public void Tirman(Vector3 ic, Vector3 disari)
        {
            tirIc = ic; tirDis = disari; tirT = 0f; st = St.Tirman; if (agent.enabled) agent.enabled = false; rb.isKinematic = true; TirmanYer();
            if (halat == null)
            {
                halat = new GameObject("Halat").transform; halat.SetParent(transform.parent, false);
                Prims.Make(PrimitiveType.Cylinder, "Ip", halat, new Vector3(0f, -2.2f, 0f), new Vector3(0.05f, 2.6f, 0.05f), Pal.Rope); Prims.Make(PrimitiveType.Cube, "Kanca", halat, new Vector3(0f, 0.42f, 0f), new Vector3(0.10f, 0.12f, 0.34f), Pal.Metal);
            }
            halat.SetPositionAndRotation(ic + disari * 1.06f, Quaternion.LookRotation(disari)); halat.gameObject.SetActive(true); g.audioHub.Play(Sfx.Kanca, 0.9f);
        }
        void TirmanYer() { float y, d; Tirmanis.Yer(tirT, out y, out d); transform.SetPositionAndRotation(tirIc + tirDis * (0.9f + d) + Vector3.up * y, Quaternion.LookRotation(-tirDis)); }
        void HalatKaldir() { if (halat != null && halat.gameObject.activeSelf) halat.gameObject.SetActive(false); }
        void TirmanTick(float angle, float dt)
        {
            if (cfg.footHitsNeeded == 0 && (knock > 0f || angle > 9f)) { TirmanDus(); return; }
            tirT += dt; TirmanYer(); if (tirT < Tirmanis.Toplam) return;
            HalatKaldir(); transform.position = tirIc; agent.enabled = true; agent.Warp(tirIc); if (agent.isOnNavMesh) agent.isStopped = false; st = St.Walk; cooldown = Mathf.Max(cooldown, 0.6f); lastPos = transform.position;
        }
        void TirmanDus() { HalatKaldir(); transform.position = tirIc + tirDis * 1.7f + Vector3.up * Mathf.Min(0f, transform.position.y); EnterSlide(Vector3.zero); rb.linearVelocity = tirDis * 3f + Vector3.up * 0.8f; }

        // ---------- Zipkin ----------

        bool zipkinci, zipAt; float zipT; public bool Zipkinci { get { return zipkinci; } } public bool Kayiyor { get { return st == St.Slide; } } public Vector3 Namlu { get { return rig.Muzzle(transform, cfg.height); } }
        public void ZipkinVer(bool v) { zipkinci = v; zipAt = false; zipT = Random.Range(2.5f, 5f); rig.Zipkin(v && kind != EnemyKind.Kaptan); }
        public float CanOrani { get { return Mathf.Clamp01(hp / Mathf.Max(1f, hpMax)); } }
        /// <summary>Uzakta gorus varsa once zipkini dener. true: bu kare baska saldiri yapma.</summary>
        bool ZipkinDene(PlayerController p, float d)
        {
            if (!zipkinci || zipT > 0f || g.zipkin.Takili || d < 4.5f || d > 19f || !HasLos(p)) return false;
            zipAt = true; st = St.Windup; windup = ZipkinKurali.Uyari * Mathf.Max(0.8f, g.UyariK); uyariEk = 0.4f; taktikT = 0f; if (agent.isOnNavMesh) agent.isStopped = true; warn.SetActive(true); if (Gercek.Var) warn.transform.localScale = Vector3.one * (1.15f * Mathf.Clamp(d / 8f, 0.3f, 1f)); g.audioHub.Play(Sfx.Warn, 0.9f); g.audioHub.PlayUzak(Sfx.Kurma, d); return true;
        }
        void ZipkinAt(PlayerController p, float d)
        {
            zipAt = false; zipT = ZipkinKurali.Bekleme * (kind == EnemyKind.Kaptan ? 1.3f : 1f); cooldown = 1.6f; strikeT = g.cfg.feel.strikeSeconds; g.audioHub.PlayUzak(Sfx.Bombaatar, d); Vector3 m = Namlu;
            Vector3 yanY = Vector3.Cross(Vector3.up, (p.transform.position - transform.position).normalized); bool kacti = Mathf.Abs(Vector3.Dot(p.Hizi, yanY)) > g.cfg.player.speed * 0.72f || p.Havada;
            if (kacti || !HasLos(p) || g.zipkin.Takili) { g.fx.DusmanAtisi(m, p.EyePos + yanY * 0.9f - Vector3.up * 0.4f); g.audioHub.Play(Sfx.Vizilti, 0.5f); g.ui.hud.Basari("ZIPKIN ISKALADI"); return; }
            g.fx.DusmanAtisi(m, p.AimPoint); p.Damage(6f * g.HasarK, transform.position); g.zipkin.Tak(this);
        }

        // ---------- Kanca ----------

        bool kancali; float asiliT, sesT, yanT, yanSes; Transform ip; BoxCollider ipKutu; Vector3 ipUc;
        public bool Kancali { get { return kancali; } } public bool Asili { get { return ip != null && ip.gameObject.activeSelf; } }
        public void KancaVer(bool v) { kancali = v; rig.Kanca(v); }
        /// <summary>Gemi yatinca kemerindeki kancayi yukari yana atar ve ipe asilir. Ip vurulursa ya da egim surerse duser.</summary>
        void IpAt()
        {
            KancaVer(false); asiliT = 0f; Vector3 u = -g.world.SlideVector(); u.y = 0f; u = u.sqrMagnitude > 1e-5f ? u.normalized : -transform.forward; Vector3 b = Bel; RaycastHit h;
            if (Physics.Raycast(b, u, out h, 4.5f, Layers.LevelMask)) ipUc = h.point; else { ipUc = b + u * 3.4f; ipUc.x = Mathf.Clamp(ipUc.x, -g.level.halfW + 0.15f, g.level.halfW - 0.15f); ipUc.z = Mathf.Clamp(ipUc.z, -g.level.halfL + 0.15f, g.level.halfL - 0.15f); ipUc.y = 0.05f; }
            if (ip == null)
            {
                GameObject go = new GameObject("Ip"); go.layer = Layers.Enemy; ip = go.transform; ip.SetParent(transform.parent, false); ipKutu = go.AddComponent<BoxCollider>(); ipKutu.isTrigger = true; go.AddComponent<IpBag>().e = this;
                Prims.Make(PrimitiveType.Cylinder, "Halat", ip, Vector3.zero, Vector3.one, Pal.Rope).GetComponent<MeshFilter>().sharedMesh = OrguHalat(); Prims.Make(PrimitiveType.Cube, "Kanca", ip, new Vector3(0f, 0f, 0.5f), Vector3.one * 0.12f, Pal.Metal);
            }
            ip.gameObject.SetActive(true); IpYer(); warn.SetActive(false); if (st == St.Windup) st = St.Walk; seriKalan = 0; if (agent.isOnNavMesh) agent.isStopped = true; g.audioHub.PlayUzak(Sfx.Kanca, 3f); g.KancaSoyle();
        }
        Vector3 Bel { get { return transform.TransformPoint(new Vector3(0f, cfg.height * 0.52f, 0f)); } }
        void IpYer()
        {
            Vector3 a = Bel, v = ipUc - a; float l = Mathf.Max(0.05f, v.magnitude); ip.SetPositionAndRotation((a + ipUc) * 0.5f, Quaternion.LookRotation(v / l)); Transform s = ip.GetChild(0), k = ip.GetChild(1); s.localScale = new Vector3(1f, 1f, l); ip.position += Vector3.up * (Mathf.Sin(Time.time * 47f) * 0.006f); k.localPosition = new Vector3(0f, 0f, l * 0.5f); ipKutu.size = new Vector3(0.34f, 0.34f, l);
        }
        static Mesh orgu;
        /// <summary>Uc kollu burma halat: 1 m boy (z), 2,6 cm cap.</summary>
        public static Mesh OrguHalat()
        {
            if (orgu != null) return orgu; const int N = 90, K = 5; System.Collections.Generic.List<Vector3> v = new System.Collections.Generic.List<Vector3>(), n = new System.Collections.Generic.List<Vector3>(); System.Collections.Generic.List<int> t = new System.Collections.Generic.List<int>();
            for (int s = 0; s < 3; s++) for (int i = 0; i <= N; i++)
            {
                float a = (i / (float)N * 15f + s / 3f) * Mathf.PI * 2f; Vector3 m = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); int b = v.Count;
                for (int k = 0; k < K; k++) { float q = k / (float)K * Mathf.PI * 2f; Vector3 d = new Vector3(Mathf.Cos(q), Mathf.Sin(q), 0f); v.Add(m * 0.0066f + d * 0.0068f + Vector3.forward * (i / (float)N - 0.5f)); n.Add(d); if (i < N) { int c = (k + 1) % K; t.Add(b + k); t.Add(b + c); t.Add(b + K + k); t.Add(b + c); t.Add(b + K + c); t.Add(b + K + k); } }
            }
            orgu = new Mesh(); orgu.vertices = v.ToArray(); orgu.normals = n.ToArray(); orgu.uv = new Vector2[v.Count]; orgu.triangles = t.ToArray(); orgu.RecalculateBounds(); return orgu;
        }
        void IpKaldir() { if (ip != null) ip.gameObject.SetActive(false); }
        /// <summary>vuruldu: oyuncu ipi ya da askeri vurdu; degilse eli kaydi.</summary>
        public void IpKopar(bool vuruldu)
        {
            if (!Asili || !Alive) return; IpKaldir(); if (vuruldu) { g.puan.Toplam += 100; g.ui.hud.PuanGoster(100, 1); g.ui.hud.Basari("İPİ KOPTU"); g.audioHub.Play(Sfx.Kart, 0.8f); g.Say(Sayac.Ip); } if (g.world.tilt.Angle > 4f) EnterSlide(Vector3.zero); else if (agent.isOnNavMesh) agent.isStopped = false;
        }

        /// <summary>Kaptan duserken cevresindekilere tutunur ve onlari da suruklar.</summary>
        void Surukle()
        {
            int n = 0; for (int i = 0; i < g.enemies.Count; i++) { Enemy e = g.enemies[i]; if (e == this || !e.Alive || e.cfg.yuvada || e.st == St.Slide || e.st == St.Tirman || (e.transform.position - transform.position).sqrMagnitude > 12f) continue; e.IpKaldir(); if (!e.agent.enabled) continue; e.knock = Mathf.Max(e.knock, 0.8f); e.EnterSlide((transform.position - e.transform.position).normalized * 0.8f + g.world.SlideVector() * 2f); n++; }
            if (n > 0) g.ui.hud.Basari(n == 1 ? "BİRİNİ DE ÇEKTİ" : n + " KİŞİYİ DE ÇEKTİ");
        }

        /// <summary>Akrep: vurulan asker yanar, sendeler.</summary>
        public void Yak(float sn) { if (Alive && !cfg.yuvada) yanT = Mathf.Max(yanT, sn); }
        bool YanTick(float dt)
        {
            if (yanT <= 0f) return false; yanT -= dt; yavas = Mathf.Max(yavas, 0.15f); yanSes -= dt; if (yanSes <= 0f) { yanSes = 0.09f; g.fx.Alev(Center + Random.insideUnitSphere * 0.28f); } hp -= 16f * dt; if (hp > 0f) return false; Die(false); return true;
        }
        /// <summary>Agir mermi geriye iter; botu tutan yerinden oynamaz.</summary>
        public void It(Vector3 hiz) { if (Alive && !cfg.yuvada && st != St.Tirman) { IpKaldir(); Knock(0.45f, hiz); } }
        float islakT;
        /// <summary>Su jeti: ayagi yerden kesilir ve kayar. Miknatisli bot islaninca soner; patron yalniz yavaslar.</summary>
        public void SuVur(Vector3 hiz, float hasar)
        {
            if (!Alive) return; kaynak = Kaynak.Silah; SonKafa = false; IpKaldir(); if (cfg.yuvada) { hp -= hasar * 5f; g.ui.hud.HedefCan(hp / hpMax); if (hp <= 0f) Die(false); return; } if (st == St.Tirman) { if (cfg.footHitsNeeded == 0) TirmanDus(); return; }
            if (tutunuyor) Dusur(); hp -= hasar; if (kind == EnemyKind.Kaptan) { yavas = Mathf.Max(yavas, 0.5f); hp -= hasar * 0.4f; g.ui.hud.HedefCan(hp / hpMax); if (hp <= 0f) Die(false); return; }
            if (cfg.footHitsNeeded > footHits) { islakT += 0.09f; yavas = Mathf.Max(yavas, 0.6f); if (islakT < 0.7f) { if (hp <= 0f) hp = 1f; return; } footHits = cfg.footHitsNeeded; rig.BotDurum(0, cfg.footHitsNeeded); g.audioHub.Play(Sfx.Block, 0.6f); }
            if (hp <= 0f) hp = 1f; if (cfg.frontShield && !kalkanKirik) hiz *= 0.8f; knock = Mathf.Max(knock, 0.6f); if (st == St.Slide) { Vector3 v = rb.linearVelocity; float y = v.y; v.y = 0f; v = Vector3.MoveTowards(v, hiz, 3.2f); v.y = y; rb.linearVelocity = v; } else if (st == St.Walk || st == St.Windup) EnterSlide(hiz * 0.6f + Vector3.up * 1.2f);
        }
        /// <summary>Zipkin saplandi: halat denize ceker. Patron yerinde kalir, yaralanir.</summary>
        public void Cek(Vector3 hiz, float hasar)
        {
            if (!Alive) return; SonKafa = false; if (st == St.Tirman && cfg.footHitsNeeded == 0) { kaynak = Kaynak.Silah; TirmanDus(); return; } if (kind != EnemyKind.Kaptan && cfg.footHitsNeeded > footHits) { footHits = cfg.footHitsNeeded; rig.BotDurum(0, cfg.footHitsNeeded); } if (tutunuyor) Dusur();
            Savrul(hiz, hasar, Kaynak.Silah); if (Alive && st == St.Slide && kind != EnemyKind.Kaptan) { rb.linearVelocity = hiz; knock = Mathf.Max(knock, 1.4f); }
        }
        /// <summary>Elektromanyetik mermi: kalkani ve siperi tanimaz. Oldurduyse true.</summary>
        public bool RayVur(Vector3 yer, Vector3 yon, float hasar)
        {
            if (!Alive) return false; kaynak = Kaynak.Silah; SonKafa = false; IpKaldir(); if (cfg.frontShield && !kalkanKirik) { kalkanKirik = true; rig.ShieldBroken(true); } rig.Flinch(transform.InverseTransformDirection(yon), 1f); yavas = 1f; hp -= hasar; g.ui.hud.HedefCan(hp / hpMax); if (hp > 0f) return false; Die(false); return true;
        }
        public void Sendelet(float k) { yavas = Mathf.Max(yavas, 0.35f * k); if (st == St.Windup && k > 1f) windup += 0.12f; }
        public const float KaymaSiniri = 15f, DisSiniri = 4f;
        public bool Sliding { get { return st == St.Slide; } }
        public Vector3 Center { get { return transform.TransformPoint(new Vector3(0f, cfg.height * 0.55f, 0f)); } }
        public Vector3 Feet { get { return transform.TransformPoint(new Vector3(0f, cfg.height * 0.12f, 0f)); } }

        public static Enemy Create(GameRoot root, EnemyKind kind, Transform parent)
        {
            EnemyCfg c = root.cfg.Enemy(kind);
            GameObject go = new GameObject(c.name);
            go.SetActive(false);
            go.transform.SetParent(parent, false);
            Transform t = go.transform;
            float h = c.height, r = c.radius;
            RigBase rig = Gercek.Var ? (RigBase)new AskerRig(kind, c, t) : new EnemyRig(kind, c, t);
            GameObject warn;
            if (Gercek.Var)
            {
                // Ates etmeden once namluda kirmizi parlama
                warn = Gercek.Dortgen("Uyari", t, "isilti", true, new Color(1f, 0.16f, 0.08f, 1f));
                warn.transform.localPosition = c.ranged ? new Vector3(0.09f, h * 0.8f, 0.9f) : new Vector3(0f, h * 0.98f, 0.2f);
                warn.transform.localScale = Vector3.one * 0.75f; warn.AddComponent<Parilti>();
            }
            else warn = Prims.Make(PrimitiveType.Sphere, "Uyari", t, new Vector3(0f, h + 0.35f, 0f), Vector3.one * 0.38f, Pal.Warn, false, true);
            warn.SetActive(false);
            Prims.SetLayer(go, Layers.Enemy);

            CapsuleCollider col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, h * 0.5f, 0f);
            col.height = h; col.radius = r;
            if (slick == null)
            {
                slick = new PhysicsMaterial("DusmanKaygan");
                slick.dynamicFriction = 0f; slick.staticFriction = 0f; slick.bounciness = 0f;
                slick.frictionCombine = PhysicsMaterialCombine.Minimum;
            }
            col.sharedMaterial = slick;

            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.mass = 70f; rb.isKinematic = true;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation.None;   // NavMeshAgent surerken kapali
            rb.linearDamping = 0.05f; rb.angularDamping = 0.5f;

            NavMeshAgent agent = go.AddComponent<NavMeshAgent>();
            agent.enabled = false;
            agent.speed = c.speed; agent.acceleration = 30f; agent.angularSpeed = 540f;
            agent.radius = r; agent.height = h;
            agent.stoppingDistance = c.ranged ? c.attackRange * 0.8f : c.attackRange * 0.7f;
            agent.autoBraking = true;

            Enemy e = go.AddComponent<Enemy>();
            e.g = root; e.kind = kind; e.cfg = c; e.agent = agent; e.rb = rb; e.warn = warn; e.rig = rig; e.col = col;
            return e;
        }

        /// <summary>Denize duserken vuruldu: ek puan.</summary>
        public bool HavadaVuruldu;
        public void Spawn(Vector3 pos, Vector3 lookAt)
        {
            HavadaVuruldu = false;
            Vector3 f = lookAt - pos; f.y = 0f;
            transform.SetPositionAndRotation(pos, f.sqrMagnitude > 0.01f ? Quaternion.LookRotation(f) : Quaternion.identity);
            hpMax = cfg.hp * g.CanKat(kind); hp = hpMax; footHits = 0; lastFootShot = -1;
            cooldown = 0.5f; windup = 0f; repath = 0f; knock = 0f; flatTime = 0f;
            seriKalan = 0; lazerT = 0f; ofkeli = tutunuyor = false; kaynak = Kaynak.Silah; isaretT = yanT = 0f; tutunT = 0f; IpKaldir(); lazerYer = lookAt; strikeT = 0f; deathT = 0f; lastPos = pos; yavas = uyariEk = taktikT = sikisT = yerdeT = 0f; kacisT = Random.Range(0.6f, 1.8f); faz = Random.Range(0f, 6.28f); kaciyor = false; agent.speed = cfg.speed;
            transform.localScale = Vector3.one;
            col.enabled = true;
            rig.Reset(Random.Range(0f, 6.28f));
            warn.SetActive(false);
            rig.BotDurum(1, 1); KancaVer(g.Ozel || g.level.cfg.kancaHer > 0 ? OzelKurali.Kancali(kind, g.level.cfg.kancaHer, g.askerSira++) : EnemyRules.Kancali(kind, g.ZorNo, g.Kademe, g.Usta, g.askerSira++)); ZipkinVer(ZipkinKurali.Zipkinci(kind, g.level.cfg.zipkinHer, kind == EnemyKind.Asker ? g.zipkinSira++ : 0) || kind == EnemyKind.Kaptan && g.Amiral); if (zipkinci) KancaVer(false); if (kind == EnemyKind.Kaptan) rig.Amiral(g.Amiral); rig.ShieldBroken(false); engel = 0; kalkanKirik = false;
            gameObject.SetActive(true);
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.None;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            if (!cfg.yuvada)
            {
                agent.enabled = true;
                agent.Warp(pos);
                if (agent.isOnNavMesh) agent.isStopped = false;
            }
            st = St.Walk; Alive = true;
        }

        public void Tick(float dt)
        {
            if (!Alive) return;
            PlayerController p = g.player;
            if (knock > 0f) knock -= dt; if (isaretT > 0f) isaretT -= dt / Mathf.Max(0.05f, Time.timeScale) * GameRoot.SpeedMul;
            cooldown -= dt; if (zipT > 0f) zipT -= dt; if (YanTick(dt)) return;
            float angle = g.world.tilt.Angle;
            if (st == St.Tirman) { TirmanTick(angle, dt); return; }
            bool slide = knock > 0f || EnemyRules.ShouldSlide(cfg, footHits, angle + g.BuzEk);

            if (st == St.Slide)
            {
                if (g.world.HeightAboveSea(transform.position + Vector3.up * 0.4f) < 0f || transform.position.y < -60f) { Die(true); return; }
                // Guvence: kenarin disinda bir yere takilan ya da bitmeyen kaymada kalan asker vurulamaz; bolum kilitlenmesin diye denize sayilir
                kaymaT += dt; if (kaymaT > KaymaSiniri) { Die(true); return; }
                // Egim esigin altina inince NavMesh'e donmeyi dener
                if (EnemyRules.KenariGecti(transform.position.x, transform.position.z, g.level.halfW, g.level.halfL))
                {
                    // Kenari gecti: disari dogru itilir ve duser
                    Vector3 p0 = transform.position; bool yan = Mathf.Abs(p0.x) / g.level.halfW > Mathf.Abs(p0.z) / g.level.halfL;
                    Vector3 dis = yan ? new Vector3(Mathf.Sign(p0.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(p0.z));
                    if (Vector3.Dot(rb.linearVelocity, dis) < 2f) rb.AddForce(dis * 10f, ForceMode.Acceleration);
                    disT += dt; if (disT > DisSiniri) Die(true);
                    return;
                }
                bool calm = knock <= 0f && !EnemyRules.ShouldSlide(cfg, footHits, angle + g.BuzEk + g.cfg.tilt.recoverHysteresis);
                if (!calm) { flatTime = 0f; return; }
                flatTime += dt;
                // Hizla kenara giden dusman egim bitince birden durmaz: momentumla devam eder
                Vector3 hv = rb.linearVelocity; hv.y = 0f; if (flatTime < 0.9f && hv.sqrMagnitude > 5f) return;
                // Devrilen kalkanli hemen kalkmaz; kalktiginda kalkani yoktur, egmek bosa gitmez
                if (cfg.topples && flatTime < 1.3f) return;
                if (TryRecover(flatTime > 2.5f ? 4f : 0.7f))
                {
                    if (cfg.frontShield && !kalkanKirik) { kalkanKirik = true; rig.ShieldBroken(true); g.ui.hud.Basari("KALKANI DÜŞTÜ"); }
                    return;
                }
                if (flatTime > 5f) Die(true);   // donemedi: duser
                return;
            }

            if (cfg.yuvada) { NisanciTick(p, angle, dt); return; }
            // Kancali asker bir kez tutunur; kancasi olmayan herkes kayar
            if (Asili)
            {
                if (knock > 0f) { IpKaldir(); EnterSlide(Vector3.zero); return; }
                if (!EnemyRules.ShouldSlide(cfg, footHits, angle + g.BuzEk + 2f)) { IpKaldir(); if (agent.isOnNavMesh) agent.isStopped = false; } else { asiliT += dt; if (asiliT < EnemyRules.KancaSure) return; IpKopar(false); g.ui.hud.Basari("ELİ KAYDI"); return; }
            }
            else if (slide && knock <= 0f && kancali) { IpAt(); return; }
            if (slide) { EnterSlide(Vector3.zero); return; }

            Vector3 to = p.transform.position - transform.position; to.y = 0f;
            float d = to.magnitude; float menzil = Menzil;
            if (seriKalan > 0)
            {
                seriT -= dt; if (d > 0.05f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Mathf.Clamp01(10f * dt));
                if (seriT <= 0f) { seriT = 0.16f; seriKalan--; Ates(p, d); if (seriKalan == 0) { if (agent.isOnNavMesh) agent.isStopped = false; YerDegistir(p); } }
                return;
            }
            if (st == St.Walk)
            {
                repath -= dt; if (yavas > 0f) yavas -= dt;
                float hrk = g.level.cfg.hareket; kacisT -= dt; faz += dt;
                agent.speed = (yavas > 0f ? cfg.speed * 0.4f : cfg.speed * (kaciyor ? 1.45f : 1f + 0.1f * hrk)) * (ofkeli ? 1.35f : 1f) * (g.KomutaVar(this) ? 1.12f : 1f);   // isabet alan sendeler
                if (hrk > 0f && kacisT <= 0f && d > 4f && !cfg.frontShield && cfg.footHitsNeeded == 0 && NisanUstunde(p)) YanaKac(hrk);
                if (cfg.ranged && cfg.footHitsNeeded == 0 && d < 4.8f && taktikT <= 0f && agent.isOnNavMesh) { YerDegistir(p); repath = 0f; }   // tufekli asker burnuna girmez, mesafe acar
                if (taktikT > 0f)
                {
                    taktikT -= dt; Vector3 k = taktikP - transform.position; k.y = 0f;
                    if (k.sqrMagnitude < 0.6f) taktikT = Mathf.Min(taktikT, kaciyor ? 0.05f : 0.35f);
                    if (taktikT <= 0f)
                    {
                        repath = 0f; kaciyor = false;
                        if (kind == EnemyKind.Asker && hrk > 0f && cooldown > 0.4f) YerDegistir(p);   // beklerken durmaz
                    }
                }
                if (repath <= 0f && agent.isOnNavMesh)
                {
                    bool yer = taktikT > 0f;
                    agent.stoppingDistance = yer ? 0.3f : (cfg.ranged ? menzil * 0.85f : cfg.attackRange * 0.92f);
                    Vector3 hedef = p.transform.position;
                    // Kosucu dumduz gelmez: yaklasirken saga sola kirar
                    if (!yer && kind == EnemyKind.Kosucu && hrk > 0f && d > 3f)
                        hedef += Vector3.Cross(Vector3.up, to / d) * (Mathf.Sin(faz * 2.6f) * 3.2f * hrk * Mathf.Clamp01((d - 3f) / 5f)) - to * 0.45f;
                    agent.SetDestination(yer ? taktikP : hedef); repath = !yer && kind == EnemyKind.Kosucu && hrk > 0f ? 0.15f : 0.25f;
                }
                if (g.zipkin.Atan == this) { if (agent.isOnNavMesh) agent.isStopped = true; if (d > 0.05f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Mathf.Clamp01(10f * dt)); cooldown = Mathf.Max(cooldown, 0.8f); return; }   // halati iki eliyle tutar
                else if (agent.isOnNavMesh && agent.isStopped) agent.isStopped = false;
                if (ZipkinDene(p, d)) return;
                if (d <= menzil && cooldown <= 0f && (!cfg.ranged || HasLos(p)))
                {
                    // Her saldiridan once isik ve ses uyarisi
                    st = St.Windup; windup = cfg.warnTime * g.UyariK; uyariEk = 0.3f; taktikT = 0f;
                    if (agent.isOnNavMesh) agent.isStopped = true;
                    warn.SetActive(true); if (Gercek.Var) warn.transform.localScale = Vector3.one * (0.75f * Mathf.Clamp(d / 8f, 0.3f, 1f));
                    g.audioHub.Play(Sfx.Warn, 0.6f);
                }
            }
            else if (st == St.Windup)
            {
                if (d > 0.05f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Mathf.Clamp01(10f * dt));
                windup -= dt;
                if (windup <= 0f)
                {
                    warn.SetActive(false);
                    if (zipAt) { ZipkinAt(p, d); st = St.Walk; if (agent.isOnNavMesh) agent.isStopped = false; return; }
                    Ates(p, d);
                    cooldown = cfg.attackCooldown * (ofkeli ? 0.65f : 1f) * (g.KomutaVar(this) ? 0.72f : 1f);
                    st = St.Walk;
                    if (cfg.seri > 1) { seriKalan = cfg.seri - 1 + (ofkeli ? 1 : 0); seriT = 0.16f; return; }   // yerinde durup seri atar
                    if (agent.isOnNavMesh) agent.isStopped = false;
                    if (kind == EnemyKind.Asker) YerDegistir(p);
                }
            }
        }

        void Ates(PlayerController p, float d)
        {
            strikeT = g.cfg.feel.strikeSeconds;
            if (cfg.ranged)
            {
                if (d > Menzil * 1.15f) return;
                // Sipere giren, yana kosan, comelen ya da ziplayan oyuncuyu iskalar; mermi yanindan vizildar
                Vector3 m = rig.Muzzle(transform, cfg.height), yanY = d > 0.1f ? Vector3.Cross(Vector3.up, (p.transform.position - transform.position).normalized) : Vector3.right;
                float yan = Mathf.Abs(Vector3.Dot(p.Hizi, yanY)) / g.cfg.player.speed; bool isabet = HasLos(p) && Random.value < (AtisKurali.Sans(d, yan, p.Comelik, p.Havada) + (g.Usta ? (g.Efsane ? EfsaneKurali.IsabetEk : UstaKurali.IsabetEk) : 0f)) * p.Durum.sessiz;
                g.audioHub.PlayUzak(Sfx.Rifle, d);
                if (!isabet) { Vector3 h = p.EyePos + yanY * (Random.value < 0.5f ? 1f : -1f) * Random.Range(0.45f, 1.1f) + Vector3.up * Random.Range(-0.5f, 0.35f); g.fx.DusmanAtisi(m, h + (h - m).normalized * 6f); g.audioHub.Play(Sfx.Vizilti, 0.45f); return; }
                g.fx.DusmanAtisi(m, p.EyePos);
            }
            else if (d > cfg.attackRange * 1.3f || p.transform.position.y > 0.75f && p.Havada) return;
            p.Damage(cfg.damage * g.HasarK, transform.position);
        }

        /// <summary>Dalgalar ilerledikce asker ve Kaptan daha uzaktan ates eder.</summary>
        float Menzil { get { return kind == EnemyKind.Asker || kind == EnemyKind.Kaptan || kind == EnemyKind.Komutan ? cfg.attackRange + AtisKurali.EkMenzil(g.director.Killed, g.ZorNo) : cfg.attackRange; } }

        // ---------- Nisanci ----------

        public bool Tutunuyor { get { return tutunuyor; } }
        /// <summary>
        /// Lazer oyuncuyu gecikmeyle izler, son anda kilitlenir ve ates eder: siperden ya da yana kosarak kurtulunur.
        /// Gemi yatinca nisanci korkuluga tutunur; o anda tek isabet onu denize dusurur.
        /// </summary>
        void NisanciTick(PlayerController p, float angle, float dt)
        {
            Vector3 to = p.transform.position - transform.position; to.y = 0f;
            if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Mathf.Clamp01(6f * dt));
            tutunT = angle >= 7f ? 0.5f : tutunT - dt; bool once = tutunuyor; tutunuyor = tutunT > 0f;
            if (tutunuyor) { if (!once) { warn.SetActive(false); Lazer(false, 0f); st = St.Walk; } lazerT = 0f; cooldown = Mathf.Max(cooldown, 0.8f); return; }
            Vector3 goz = rig.Muzzle(transform, cfg.height), h = p.AimPoint; bool gorur = !Physics.Linecast(goz, h, Layers.LevelMask); float sure = cfg.warnTime * g.UyariK;
            if (cooldown > 0f || (!gorur && lazerT < sure - 0.3f))
            {
                lazerT = Mathf.Max(0f, lazerT - dt * 1.5f);
                if (lazerT <= 0f) { Lazer(false, 0f); st = St.Walk; warn.SetActive(false); lazerYer = h + Vector3.right * Random.Range(-2.5f, 2.5f); return; }
            }
            else
            {
                if (lazerT <= 0f) { lazerYer = h + new Vector3(Random.Range(-3f, 3f), -0.6f, Random.Range(-2f, 2f)); g.audioHub.Play(Sfx.Warn, 0.6f); }
                lazerT += dt;
            }
            st = St.Windup; windup = Mathf.Max(0f, sure - lazerT);
            bool kilit = lazerT > sure - 0.38f;   // son an: nokta donar, yana atilan kurtulur
            if (!kilit) lazerYer = Vector3.MoveTowards(lazerYer, h, (2.2f + (lazerYer - h).magnitude * 1.6f) * dt); else if (!warn.activeSelf) { warn.SetActive(true); g.audioHub.Play(Sfx.Warn, 0.9f); }
            Lazer(true, Mathf.Clamp01(lazerT / sure) + (kilit ? 1f : 0f));
            if (lazerT < sure) return;
            lazerT = 0f; cooldown = cfg.attackCooldown; warn.SetActive(false); Lazer(false, 0f); st = St.Walk; strikeT = g.cfg.feel.strikeSeconds;
            g.fx.DusmanAtisi(goz, lazerYer + Vector3.up * 0.4f); g.audioHub.PlayUzak(Sfx.Rifle, 4f);
            Vector3 sap = lazerYer - h; sap.y *= 0.5f;
            if (sap.magnitude < 0.75f && gorur) p.Damage(cfg.damage * g.HasarK, transform.position);
            else { g.fx.Burst(lazerYer, Pal.PlatformDark, 3, 3f); g.ui.hud.Basari("ISKALADI"); }
        }

        /// <summary>Kirmizi lazer cizgisi ve oyuncudaki nokta.</summary>
        void Lazer(bool v, float guc)
        {
            if (!Gercek.Var) return;
            if (lazer == null)
            {
                if (!v) return;
                lazer = Gercek.Dortgen("Lazer", transform.parent, "cizgi", true, new Color(1f, 0.10f, 0.06f, 0.95f)).transform;
                lazerUc = Gercek.Dortgen("LazerUc", transform.parent, "isilti", true, new Color(1f, 0.14f, 0.08f, 1f)).transform; lazerUc.gameObject.AddComponent<Parilti>();
            }
            if (lazer.gameObject.activeSelf != v) { lazer.gameObject.SetActive(v); lazerUc.gameObject.SetActive(v); }
            if (!v) return;
            Vector3 a = rig.Muzzle(transform, cfg.height), b = lazerYer; RaycastHit hit; if (Physics.Linecast(a, b, out hit, Layers.LevelMask)) b = hit.point;
            Vector3 y = b - a; float l = y.magnitude; if (l < 0.1f) return; Vector3 o = (a + b) * 0.5f, k = Vector3.ProjectOnPlane(o - g.cam.transform.position, y / l);
            lazer.position = o; lazer.rotation = Quaternion.LookRotation(k.sqrMagnitude > 1e-4f ? k : Vector3.up, y / l); lazer.localScale = new Vector3(guc > 1f ? 0.10f : 0.03f + 0.03f * guc, l * 1.25f, 1f);
            lazerUc.position = b; lazerUc.localScale = Vector3.one * (guc > 1f ? 1.1f : 0.35f + 0.3f * guc);
        }

        /// <summary>Tutunan nisanci vurulunca kuleden denize ucar.</summary>
        void Dusur()
        {
            float s = Mathf.Sign(transform.position.x); tutunuyor = false; Lazer(false, 0f);
            EnterSlide(Vector3.zero); rb.linearVelocity = new Vector3(s * 3.5f, 3f, Random.Range(-1f, 1f));
        }

        /// <summary>Oyuncunun nisani bu dusmanin uzerinde mi (yaklasik 4 derece).</summary>
        bool NisanUstunde(PlayerController p)
        {
            Vector3 v = Center - p.EyePos; float y = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
            return Mathf.Abs(Mathf.DeltaAngle(p.yaw, y)) < 4f && HasLos(p);
        }

        /// <summary>Nisan altina giren dusman bir iki adim yana atilir.</summary>
        void YanaKac(float hrk)
        {
            kacisT = Random.Range(1.7f, 3.2f) / hrk;
            Vector3 v = g.player.transform.position - transform.position; v.y = 0f; Vector3 yan = Vector3.Cross(Vector3.up, v.normalized); NavMeshHit hit;
            float s = Random.value < 0.5f ? 1f : -1f;
            for (int i = 0; i < 2; i++, s = -s)
            {
                Vector3 q = transform.position + yan * (s * Random.Range(1.6f, 2.8f)) + v.normalized * Random.Range(-0.4f, 0.8f);
                if (Mathf.Abs(q.x) > g.level.halfW - 0.8f || Mathf.Abs(q.z) > g.level.halfL - 0.8f || !NavMesh.SamplePosition(q, out hit, 0.6f, NavMesh.AllAreas)) continue;
                taktikP = hit.position; taktikT = 0.9f; kaciyor = true; repath = 0f; return;
            }
        }

        /// <summary>Asker ates ettikten sonra yerinde durmaz: siperin arkasina ya da oyuncunun yanina gecer.</summary>
        void YerDegistir(PlayerController p)
        {
            Vector3 o = p.transform.position, v = transform.position - o; v.y = 0f;
            float a0 = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, enIyi = float.MinValue; NavMeshHit hit; bool var = false;
            for (int i = 0; i < 6; i++)
            {
                float a = (a0 + (i % 2 == 0 ? 1f : -1f) * Random.Range(20f, 75f)) * Mathf.Deg2Rad, r = Random.Range(0.55f, 0.92f) * Menzil;
                Vector3 q = o + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                if (Mathf.Abs(q.x) > g.level.halfW - 0.8f || Mathf.Abs(q.z) > g.level.halfL - 0.8f) continue;
                if (!NavMesh.SamplePosition(q, out hit, 1f, NavMesh.AllAreas)) continue;
                bool siper = Physics.Linecast(hit.position + Vector3.up * 0.9f, p.AimPoint, Layers.LevelMask);
                float puan = (siper ? 6f : 0f) - (hit.position - transform.position).magnitude * 0.6f + Random.value * 2f;
                if (puan > enIyi) { enIyi = puan; taktikP = hit.position; var = true; }
            }
            if (var) { taktikT = 2.4f; repath = 0f; }
        }

        bool HasLos(PlayerController p)
        {
            return !Physics.Linecast(Center, p.AimPoint, Layers.LevelMask);
        }

        void EnterSlide(Vector3 push)
        {
            warn.SetActive(false);
            st = St.Slide; flatTime = kaymaT = disT = 0f;
            agent.enabled = false;
            rb.isKinematic = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = cfg.topples ? RigidbodyConstraints.None : RigidbodyConstraints.FreezeRotation;
            rb.WakeUp();
            Vector3 s = g.world.SlideVector();
            rb.linearVelocity = push + s * 1.5f;
            if (cfg.topples)
            {
                Vector3 axis = Vector3.Cross(Vector3.up, s.sqrMagnitude > 1e-4f ? s.normalized : transform.forward);
                rb.AddTorque(axis * 3f, ForceMode.VelocityChange);   // devrilir
            }
            g.audioHub.Play(Sfx.Fall, 0.5f); if (kind == EnemyKind.Kaptan && knock <= 0f) Surukle();
        }

        /// <summary>Animasyon: kural durumundan poz secer. Oyun durunca (dt = 0) o da durur.</summary>
        void Update()
        {
            float dt = Time.deltaTime;
            if (st == St.Dead || g == null || dt <= 0f) return;
            if (st == St.Dying)
            {
                deathT += dt;
                float total = g.cfg.feel.corpseSeconds;
                rig.Tick(PoseState.Dying, Mathf.Clamp01(deathT / 0.75f), 0f, 1f, Vector2.zero, dt);
                transform.position += g.world.SlideVector() * 5f * dt;   // egimde ceset de kayar
                if (deathT > total - 0.3f) transform.localScale = Vector3.one * Mathf.Clamp01((total - deathT) / 0.3f);
                if (deathT >= total) g.Recycle(this);
                return;
            }
            Vector3 v = transform.position - lastPos; lastPos = transform.position; v.y = 0f;
            float speed = Mathf.Min(v.magnitude / dt, cfg.speed * 1.2f);
            if (strikeT > 0f) strikeT -= dt;
            Vector2 slide = Vector2.zero; PoseState ps = PoseState.Move; float t = 0f;
            if (st == St.Slide)
            {
                speed = 0f;
                if (transform.position.y < -0.4f) ps = PoseState.Fall;
                else if (cfg.topples) ps = PoseState.Limp;
                else
                {
                    Vector3 l = transform.InverseTransformDirection(g.world.SlideVector()) / 0.31f;   // sin 18 derece
                    slide = Vector2.ClampMagnitude(new Vector2(l.x, l.z), 1f); ps = PoseState.Stumble;
                }
            }
            else if (st == St.Tirman) { ps = PoseState.Move; speed = tirT > Tirmanis.Kanca ? 1.8f : 0f; }
            else if (tutunuyor || Asili) { ps = PoseState.Stumble; Vector3 l = transform.InverseTransformDirection(g.world.SlideVector()) / 0.31f; slide = Vector2.ClampMagnitude(new Vector2(l.x, l.z), 1f); speed = 0f; }
            else if (st == St.Windup) { ps = PoseState.Windup; t = Mathf.Clamp01(1f - windup / cfg.warnTime); }
            else if (strikeT > 0f) { ps = PoseState.Strike; t = 1f - strikeT / g.cfg.feel.strikeSeconds; }
            rig.Tick(ps, t, speed, cfg.speed, slide, dt); if (Asili) IpYer();
        }

        void FixedUpdate()
        {
            if (st != St.Slide || g == null) return;
            Vector3 s = g.world.SlideVector();
            rb.AddForce(s * 9.81f * (g.cfg.tilt.slideBoost * g.guc.Kayma - 1f), ForceMode.Acceleration);
            // Sandiga dayanip kalan dusman yandan siyrilip kaymaya devam eder
            Vector3 v = rb.linearVelocity; v.y = 0f; RaycastHit h;
            sikisT = s.magnitude > 0.12f && v.magnitude < 1.2f ? sikisT + Time.fixedDeltaTime : Mathf.Max(0f, sikisT - Time.fixedDeltaTime * 0.5f);
            if (sikisT < 0.12f) return;
            Vector3 yon = s.normalized, yanal = new Vector3(-yon.z, 0f, yon.x);
            for (int i = -1; i <= 1; i++)
                if (Physics.Raycast(transform.position + Vector3.up * 0.45f + yanal * (i * 0.3f), yon, out h, 1.3f, Layers.LevelMask))
                {
                    float t = Vector3.Dot(transform.position - h.collider.transform.position, yanal);   // kutunun hangi yanina yakinsa oradan
                    rb.AddForce(yanal * (t >= 0f ? 16f : -16f), ForceMode.Acceleration); break;
                }
        }

        bool TryRecover(float radius)
        {
            if (transform.position.y < -0.4f) return false;   // guverteden cikmis, dusuyor
            NavMeshHit hit;
            if (!NavMesh.SamplePosition(transform.position, out hit, radius, NavMesh.AllAreas)) return false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.None;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            transform.SetPositionAndRotation(hit.position, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
            agent.enabled = true;
            agent.Warp(hit.position);
            if (agent.isOnNavMesh) agent.isStopped = false;
            st = St.Walk; flatTime = 0f; repath = 0f; cooldown = Mathf.Max(cooldown, 0.4f);
            return true;
        }

        /// <summary>Varil carpmasi: kisa sure Rigidbody'ye gecer.</summary>
        public void Knock(float seconds, Vector3 push)
        {
            if (!Alive) return;
            knock = Mathf.Max(knock, seconds);
            if (cfg.yuvada) return;
            if (cfg.footHitsNeeded > footHits) { knock = 0f; yavas = 0.6f; return; }   // tutunan yerinden oynamaz
            if (st == St.Walk || st == St.Windup) EnterSlide(push);
        }

        /// <summary>Patlama: hasar verir ve savurur. Tutunan (miknatisli, kaptan) yalniz hasar alir.</summary>
        public void Savrul(Vector3 hiz, float hasar, Kaynak k)
        {
            if (!Alive) return; kaynak = k; IpKaldir();
            if (cfg.yuvada) { hp -= hasar; if (hp <= 0f) Die(false); return; }
            if (kind == EnemyKind.Kaptan) hasar *= 0.8f;
            if (cfg.frontShield && !kalkanKirik) { kalkanKirik = true; rig.ShieldBroken(true); }
            bool tutun = cfg.footHitsNeeded > footHits; hp -= hasar; g.ui.hud.HedefCan(hp / hpMax);
            if (hp <= 0f && (tutun || st == St.Slide)) { Die(false); return; }
            if (tutun) { yavas = 1f; return; }
            if (hp <= 0f) hp = 1f;   // olumcul patlama govdeyi savurur; denize dusmezse yerde kalir
            knock = Mathf.Max(knock, 0.9f); if (st == St.Walk || st == St.Windup) EnterSlide(hiz);
        }

        /// <summary>Son isabet kafaya mi geldi (yalniz elle nisan alinca olur; yardimli atis govdeye gider).</summary>
        public bool SonKafa;

        public HitKind TakeHit(Vector3 point, Vector3 dir, float damage, int shotId, float kafa = 2f)
        {
            SonKafa = false; if (shotId > 0) kaynak = Kaynak.Silah;
            if (!Alive) return HitKind.None;
            if (!kalkanKirik && EnemyRules.ShieldBlocks(cfg, transform.forward, dir, st == St.Slide))
            {
                if (++engel < (g.player.donanim.delici ? Mathf.Min(5, g.yardim.KalkanDayanim) : g.yardim.KalkanDayanim)) return HitKind.Blocked;
                kalkanKirik = true; rig.ShieldBroken(true); g.fx.Burst(point, Pal.Metal, 8, 4f);
                return HitKind.Blocked;
            }
            if (st == St.Tirman && cfg.footHitsNeeded == 0) { TirmanDus(); return HitKind.Hit; }
            if (tutunuyor && shotId > 0) { Dusur(); return HitKind.Hit; }
            // Havada dusen asker orada olup asili kalmaz: denize kadar duser, puani denizden gelir
            if (st == St.Slide && (cfg.yuvada && transform.position.y > 0.5f || EnemyRules.KenariGecti(transform.position.x, transform.position.z, g.level.halfW, g.level.halfL))) { HavadaVuruldu = true; rig.Flinch(transform.InverseTransformDirection(dir), 0.8f); return HitKind.Hit; }
            if (cfg.footHitsNeeded > 0 && st != St.Slide && shotId != lastFootShot &&
                EnemyRules.IsFootHit(cfg, point.y - transform.position.y))
            {
                lastFootShot = shotId;
                footHits++; rig.BotDurum(Mathf.Max(0, cfg.footHitsNeeded - footHits), cfg.footHitsNeeded); g.fx.Burst(point, Pal.Metal, footHits < cfg.footHitsNeeded ? 7 : 14, 5f); g.audioHub.Play(Sfx.Block, 0.6f);
                if (footHits <= cfg.footHitsNeeded) if (footHits < cfg.footHitsNeeded) g.ui.hud.Basari("BOT " + footHits + "/" + cfg.footHitsNeeded); else g.ui.hud.Buyuk("BOTLARI SÖNDÜ, ŞİMDİ EĞ!", 1.4f);
                if (footHits >= cfg.footHitsNeeded && kind == EnemyKind.Kaptan && !ofkeli)
                {
                    // Kaptan yari candan once birakmaz: sendeler ve agir hasar alir, ayagini yeniden basar
                    footHits = 0; rig.BotDurum(1, 1); damage += 90f; yavas = 1.2f; cooldown = Mathf.Max(cooldown, 1f); if (st == St.Windup) { st = St.Walk; warn.SetActive(false); if (agent.isOnNavMesh) agent.isStopped = false; }
                    g.ui.hud.Basari(g.BossAd + " SENDELEDİ"); g.audioHub.Play(Sfx.Block, 0.9f);
                }
                if (footHits == cfg.footHitsNeeded) for (int b = 0; b < 2; b++) g.fx.Parca(transform.TransformPoint(new Vector3(b == 0 ? -0.16f : 0.16f, 0.15f, 0f)), new Vector3(Random.Range(-2f, 2f), 3.2f, Random.Range(-2f, 2f)), 0.17f);
            }
            if (st != St.Slide && EnemyRules.IsHeadHit(cfg, point.y - transform.position.y)) { SonKafa = true; damage *= kind == EnemyKind.Kaptan ? Mathf.Min(1.5f, kafa) : kafa; }
            if (Asili && hp > damage) { hp -= damage; IpKopar(true); return HitKind.Hit; }
            rig.Flinch(transform.InverseTransformDirection(dir), damage * 0.04f);
            yavas = 0.35f; g.zipkin.Vuruldu(this);
            if (st == St.Windup && uyariEk > 0f) { windup += 0.1f; uyariEk -= 0.1f; }   // ates altinda nisani bozulur
            hp -= damage;
            if (kind == EnemyKind.Kaptan && !ofkeli && hp > 0f && hp < hpMax * 0.5f) { ofkeli = true; cooldown = 0f; g.ui.hud.Tehlike(g.BossAd + " ÖFKELENDİ", 1.6f); g.Destek(); g.audioHub.Play(Sfx.Thunder, 0.5f); }
            if (hp <= 0f) { Die(false); return HitKind.Kill; }
            return HitKind.Hit;
        }

        /// <summary>Batan gemide su ustune cikan dusman.</summary>
        public void Bogul() { if (Alive) Die(true); }
        void Die(bool fell)
        {
            if (!Alive) return;
            // Guvertede vurulan dusman yigilir; denize dusen hemen kaybolur
            bool corpse = !fell && transform.position.y > -0.4f && Vector3.Dot(transform.up, Vector3.up) > 0.8f;
            g.zipkin.Dustu(this, fell); Alive = false; st = corpse ? St.Dying : St.Dead; deathT = 0f;
            col.enabled = false; Lazer(false, 0f); HalatKaldir(); IpKaldir();
            warn.SetActive(false);
            if (agent.enabled) agent.enabled = false;
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
            Vector3 pos = transform.position;
            if (!corpse) gameObject.SetActive(false);
            g.OnEnemyDead(this, fell, corpse, pos);
        }

        /// <summary>Bolum bosaltilirken havuza sessizce geri doner.</summary>
        public void Despawn()
        {
            Alive = false; st = St.Dead; Lazer(false, 0f); HalatKaldir(); IpKaldir();
            if (agent.enabled) agent.enabled = false;
            if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; rb.isKinematic = true; }
            gameObject.SetActive(false);
        }
    }

    /// <summary>Gerili ip: vurulunca asker duser.</summary>
    public class IpBag : MonoBehaviour { public Enemy e; }
}
