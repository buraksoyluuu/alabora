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
        public float hp;
        public int footHits;
        public bool Alive;

        enum St { Walk, Windup, Slide, Dead }
        St st = St.Dead;
        GameRoot g;
        NavMeshAgent agent;
        Rigidbody rb;
        GameObject warn;
        MeshRenderer[] feetRenderers;
        float cooldown, windup, repath, knock, flatTime;
        int lastFootShot = -1;
        static PhysicsMaterial slick;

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
            MeshRenderer[] feet = new MeshRenderer[0];

            if (kind == EnemyKind.Kosucu)
            {
                Prims.Make(PrimitiveType.Capsule, "Govde", t, new Vector3(0f, h * 0.45f, 0f), new Vector3(r * 2f, h * 0.45f, r * 2f), Pal.Enemy);
                Prims.Make(PrimitiveType.Sphere, "Kafa", t, new Vector3(0f, h * 0.9f, 0f), Vector3.one * 0.42f, Pal.EnemyDark);
            }
            else if (kind == EnemyKind.Kalkanli)
            {
                Prims.Make(PrimitiveType.Capsule, "Govde", t, new Vector3(0f, h * 0.45f, 0f), new Vector3(r * 2f, h * 0.45f, r * 2f), Pal.Enemy);
                Prims.Make(PrimitiveType.Sphere, "Kafa", t, new Vector3(0f, h * 0.9f, 0f), Vector3.one * 0.45f, Pal.EnemyDark);
                Prims.Make(PrimitiveType.Cube, "Kalkan", t, new Vector3(0f, h * 0.5f, r + 0.12f), new Vector3(1.0f, h * 0.75f, 0.1f), Pal.Metal);
            }
            else
            {
                Prims.Make(PrimitiveType.Cube, "Govde", t, new Vector3(0f, h * 0.65f, 0f), new Vector3(r * 1.8f, h * 0.55f, r * 1.4f), Pal.Enemy);
                Prims.Make(PrimitiveType.Cube, "Kafa", t, new Vector3(0f, h * 0.97f, 0f), new Vector3(0.4f, 0.3f, 0.4f), Pal.EnemyDark);
                Prims.Make(PrimitiveType.Cube, "MiknatisSol", t, new Vector3(-r * 0.9f, h * 0.8f, 0.3f), new Vector3(0.15f, 0.15f, 0.7f), Pal.Foam);
                Prims.Make(PrimitiveType.Cube, "MiknatisSag", t, new Vector3(r * 0.9f, h * 0.8f, 0.3f), new Vector3(0.15f, 0.15f, 0.7f), Pal.Foam);
                feet = new MeshRenderer[2];
                for (int s = 0; s < 2; s++)
                {
                    float x = (s == 0 ? -1f : 1f) * r * 0.5f;
                    Prims.Make(PrimitiveType.Cylinder, "Bacak", t, new Vector3(x, h * 0.25f, 0f), new Vector3(0.25f, h * 0.14f, 0.25f), Pal.EnemyDark);
                    feet[s] = Prims.Make(PrimitiveType.Cube, "Ayak", t, new Vector3(x, h * 0.06f, 0.08f), new Vector3(0.36f, h * 0.12f, 0.62f), Pal.Metal).GetComponent<MeshRenderer>();
                }
            }
            GameObject warn = Prims.Make(PrimitiveType.Sphere, "Uyari", t, new Vector3(0f, h + 0.35f, 0f), Vector3.one * 0.38f, Pal.Warn, false, true);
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
            e.g = root; e.kind = kind; e.cfg = c; e.agent = agent; e.rb = rb; e.warn = warn; e.feetRenderers = feet;
            return e;
        }

        public void Spawn(Vector3 pos, Vector3 lookAt)
        {
            Vector3 f = lookAt - pos; f.y = 0f;
            transform.SetPositionAndRotation(pos, f.sqrMagnitude > 0.01f ? Quaternion.LookRotation(f) : Quaternion.identity);
            hp = cfg.hp; footHits = 0; lastFootShot = -1;
            cooldown = 0.5f; windup = 0f; repath = 0f; knock = 0f; flatTime = 0f;
            warn.SetActive(false);
            SetFeet(Pal.Metal);
            gameObject.SetActive(true);
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.None;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            agent.enabled = true;
            agent.Warp(pos);
            if (agent.isOnNavMesh) agent.isStopped = false;
            st = St.Walk; Alive = true;
        }

        void SetFeet(Color c)
        {
            for (int i = 0; i < feetRenderers.Length; i++) feetRenderers[i].sharedMaterial = Prims.Mat(c);
        }

        public void Tick(float dt)
        {
            if (!Alive) return;
            PlayerController p = g.player;
            if (knock > 0f) knock -= dt;
            cooldown -= dt;
            float angle = g.world.tilt.Angle;
            bool slide = knock > 0f || EnemyRules.ShouldSlide(cfg, footHits, angle);

            if (st == St.Slide)
            {
                if (g.world.HeightAboveSea(transform.position + Vector3.up * 0.4f) < 0f || transform.position.y < -60f) { Die(true); return; }
                // Egim esigin altina inince NavMesh'e donmeyi dener
                bool calm = knock <= 0f && !EnemyRules.ShouldSlide(cfg, footHits, angle + g.cfg.tilt.recoverHysteresis);
                if (!calm) { flatTime = 0f; return; }
                flatTime += dt;
                if (TryRecover(flatTime > 2.5f ? 4f : 0.7f)) return;
                if (flatTime > 5f) Die(true);   // donemedi: duser
                return;
            }

            if (slide) { EnterSlide(Vector3.zero); return; }

            Vector3 to = p.transform.position - transform.position; to.y = 0f;
            float d = to.magnitude;
            if (st == St.Walk)
            {
                repath -= dt;
                if (repath <= 0f && agent.isOnNavMesh) { agent.SetDestination(p.transform.position); repath = 0.25f; }
                if (d <= cfg.attackRange && cooldown <= 0f && (!cfg.ranged || HasLos(p)))
                {
                    // Her saldiridan once isik ve ses uyarisi
                    st = St.Windup; windup = cfg.warnTime;
                    if (agent.isOnNavMesh) agent.isStopped = true;
                    warn.SetActive(true);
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
                    bool ok = cfg.ranged ? (d <= cfg.attackRange * 1.1f && HasLos(p)) : d <= cfg.attackRange * 1.3f;
                    if (ok)
                    {
                        if (cfg.ranged) g.fx.Tracer(Center + transform.forward * 0.6f, p.AimPoint, Pal.Foam);
                        p.Damage(cfg.damage);
                    }
                    cooldown = cfg.attackCooldown;
                    st = St.Walk;
                    if (agent.isOnNavMesh) agent.isStopped = false;
                }
            }
        }

        bool HasLos(PlayerController p)
        {
            return !Physics.Linecast(Center, p.AimPoint, Layers.LevelMask);
        }

        void EnterSlide(Vector3 push)
        {
            warn.SetActive(false);
            st = St.Slide; flatTime = 0f;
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
            g.audioHub.Play(Sfx.Fall, 0.5f);
        }

        void FixedUpdate()
        {
            if (st != St.Slide || g == null) return;
            Vector3 s = g.world.SlideVector();
            rb.AddForce(s * 9.81f * (g.cfg.tilt.slideBoost - 1f), ForceMode.Acceleration);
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
            if (st == St.Walk || st == St.Windup) EnterSlide(push);
        }

        public HitKind TakeHit(Vector3 point, Vector3 dir, float damage, int shotId)
        {
            if (!Alive) return HitKind.None;
            if (EnemyRules.ShieldBlocks(cfg, transform.forward, dir, st == St.Slide)) return HitKind.Blocked;
            if (cfg.footHitsNeeded > 0 && st != St.Slide && shotId != lastFootShot &&
                EnemyRules.IsFootHit(cfg, point.y - transform.position.y))
            {
                lastFootShot = shotId;
                footHits++;
                if (footHits == cfg.footHitsNeeded) { SetFeet(Pal.EnemyDark); g.audioHub.Play(Sfx.Block, 0.9f); }
            }
            hp -= damage;
            if (hp <= 0f) { Die(false); return HitKind.Kill; }
            return HitKind.Hit;
        }

        void Die(bool fell)
        {
            if (!Alive) return;
            Alive = false; st = St.Dead;
            warn.SetActive(false);
            if (agent.enabled) agent.enabled = false;
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
            Vector3 pos = transform.position;
            gameObject.SetActive(false);
            g.OnEnemyDead(this, fell, pos);
        }

        /// <summary>Bolum bosaltilirken havuza sessizce geri doner.</summary>
        public void Despawn()
        {
            Alive = false; st = St.Dead;
            if (agent.enabled) agent.enabled = false;
            if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; rb.isKinematic = true; }
            gameObject.SetActive(false);
        }
    }
}
