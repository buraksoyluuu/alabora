using UnityEngine;

namespace Alabora
{
    /// <summary>Egimle kayan varil. Hizla carptigi dusmani yerinden eder.</summary>
    public class Barrel : MonoBehaviour
    {
        Rigidbody rb; public bool patlar; int isabet; float fitil = -1f; Transform kor;
        static PhysicsMaterial slick;

        public static PhysicsMaterial Slick
        {
            get
            {
                if (slick == null)
                {
                    slick = new PhysicsMaterial("Kaygan");
                    slick.dynamicFriction = 0.05f; slick.staticFriction = 0.08f; slick.bounciness = 0.1f;
                    slick.frictionCombine = PhysicsMaterialCombine.Minimum;
                }
                return slick;
            }
        }

        public static Barrel Create(Transform parent, Vector3 pos, bool patlar)
        {
            Barrel b = Create(parent, pos); b.patlar = patlar;
            if (patlar && Gercek.Var)
            {
                Material m = Gercek.Malzeme("varil_kirmizi", "Canli", "_Renk", "varil_renk", "_Normal", "duz_normal", "_Puruz", "varil_puruz"); m.SetColor("_Boya", new Color(11f, 0.9f, 0.45f));
                b.GetComponentInChildren<MeshRenderer>().sharedMaterial = m;
            }
            return b;
        }

        public static Barrel Create(Transform parent, Vector3 pos)
        {
            GameObject go;
            if (Gercek.Var)
            {
                go = new GameObject("Varil"); go.transform.SetParent(parent, false); go.transform.localPosition = pos;
                CapsuleCollider cc = go.AddComponent<CapsuleCollider>(); cc.radius = 0.42f; cc.height = 1.2f;
                GameObject v = Gercek.Koy("varil", go.transform, Gercek.Malzeme("varil", "Canli", "_Renk", "varil_renk", "_Normal", "duz_normal", "_Puruz", "varil_puruz"));
                v.transform.localScale = new Vector3(1.4f, 1.36f, 1.4f);
                GameObject s = Gercek.Dortgen("Golge", go.transform, "leke", false, new Color(0f, 0f, 0f, 0.6f));
                s.transform.localPosition = new Vector3(0f, -0.585f, 0f); s.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); s.transform.localScale = new Vector3(1.3f, 1.3f, 1f);
                return Bagla(go);
            }
            go = Prims.Make(PrimitiveType.Cylinder, "Varil", parent, pos, new Vector3(0.9f, 0.6f, 0.9f), Pal.Barrel, true);
            Prims.Make(PrimitiveType.Cylinder, "Cember", go.transform, new Vector3(0f, 0.3f, 0f), new Vector3(1.06f, 0.06f, 1.06f), Pal.Metal);
            Prims.Make(PrimitiveType.Cylinder, "Cember", go.transform, new Vector3(0f, -0.3f, 0f), new Vector3(1.06f, 0.06f, 1.06f), Pal.Metal);
            Prims.Shadows(go, true, true);
            return Bagla(go);
        }

        static Barrel Bagla(GameObject go)
        {
            go.GetComponent<Collider>().sharedMaterial = Slick;
            Barrel b = go.AddComponent<Barrel>();
            b.rb = go.AddComponent<Rigidbody>();
            b.rb.mass = 40f;
            b.rb.constraints = RigidbodyConstraints.FreezeRotation;
            b.rb.interpolation = RigidbodyInterpolation.Interpolate;
            return b;
        }

        /// <summary>Kirmizi varil: ilk isabette tutusur, ikincide ya da fitil bitince patlar. Patlama cevredekileri savurur.</summary>
        public void Vur()
        {
            if (!patlar || !gameObject.activeSelf) return;
            if (++isabet >= 2) { Patla(); return; }
            if (fitil < 0f) { fitil = 1.4f; if (Gercek.Var) { kor = Gercek.Dortgen("Kor", transform, "isilti", true, new Color(1f, 0.5f, 0.15f, 1f)).transform; kor.localPosition = Vector3.up * 0.75f; kor.localScale = Vector3.one * 1.6f; kor.gameObject.AddComponent<Parilti>(); } }
        }

        void Patla()
        {
            GameRoot g = GameRoot.I; patlar = false; fitil = -1f; Vector3 p = transform.position; gameObject.SetActive(false);
            float R = 4.2f + g.player.donanim.patlamaAlan, HK = g.player.donanim.patlamaHasar; g.fx.Patla(p); g.audioHub.Play(Sfx.Patlama, 1f); g.player.Sars(1.3f); g.Haptic(2); int n = 0;
            for (int i = g.enemies.Count - 1; i >= 0; i--)
            {
                if (i >= g.enemies.Count) continue; Enemy e = g.enemies[i]; if (!e.Alive) continue;
                Vector3 v = e.Center - p; float d = v.magnitude; if (d > R) continue;
                v.y = 0f; e.Savrul(v.normalized * Mathf.Lerp(11f, 5f, d / R) + Vector3.up * 3.5f, Mathf.Lerp(150f, 45f, d / R) * HK); n++;
            }
            if (n > 1) g.ui.hud.Buyuk("PATLAMA x" + n, 1.1f);
            float od = (g.player.AimPoint - p).magnitude; if (od < 3f) g.player.Damage(Mathf.Lerp(30f, 10f, od / 3f) * g.yardim.Hasar, p);
            for (int i = 0; i < g.level.barrels.Count; i++) { Barrel b = g.level.barrels[i]; if (b != this && b.patlar && b.gameObject.activeSelf && (b.transform.position - p).magnitude < R) { b.isabet = 1; if (b.fitil < 0f || b.fitil > 0.18f) b.fitil = 0.18f; } }
        }

        void Update()
        {
            GameRoot g = GameRoot.I;
            if (g == null || g.world == null) return;
            if (fitil >= 0f) { fitil -= Time.deltaTime; if (fitil < 0f) { Patla(); return; } }
            if (g.world.HeightAboveSea(transform.position) < 0f || transform.position.y < -60f)
            {
                // Varil dususu sessizdir ve telefonu titretmez: bosuna gelen ses ve titresim buradandi
                g.fx.Splash(transform.position, -g.world.GravityDir, 0.6f); g.audioHub.Play(Sfx.Splash, 0.16f);
                gameObject.SetActive(false);
            }
        }

        void OnCollisionEnter(Collision c)
        {
            GameRoot g = GameRoot.I;
            if (g == null) return;
            Enemy e = c.collider.GetComponent<Enemy>();
            if (e != null && c.relativeVelocity.magnitude >= g.cfg.feel.barrelKnockSpeed)
                e.Knock(g.cfg.feel.barrelKnockSeconds, c.relativeVelocity * 0.5f);
        }
    }
}
