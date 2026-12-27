using UnityEngine;

namespace Alabora
{
    /// <summary>Egimle kayan varil. Hizla carptigi dusmani yerinden eder.</summary>
    public class Barrel : MonoBehaviour
    {
        Rigidbody rb; public bool patlar; int isabet; float fitil = -1f; Transform kor;
        /// <summary>Fitil modu: geri sayan gorev varili. Sure biterse gemi hasar alir.</summary>
        public bool gorev; public float sayac, tutus; bool indi; Transform gorevKor;
        /// <summary>Kirilan sandik: varil gibi kayar, vurulunca dagilir ve icinden bomba ya da can cikar.</summary>
        public bool sandik; float saglam; bool bombali; const float SandikCan = 60f;
        public static Barrel Sandik(Transform parent, Vector3 pos, bool bombali)
        {
            GameObject go;
            if (Gercek.Var)
            {
                go = new GameObject("Sandik"); go.transform.SetParent(parent, false); go.transform.localPosition = pos; BoxCollider bc = go.AddComponent<BoxCollider>(); bc.size = new Vector3(1f, 0.84f, 1f);
                Gercek.Koy("sandik", go.transform, Gercek.Malzeme("sandik", "Canli", "_Renk", "sandik_renk", "_Normal", "duz_normal", "_Puruz", "sandik_puruz"));
                GameObject s = Gercek.Dortgen("Golge", go.transform, "leke", false, new Color(0f, 0f, 0f, 0.62f)); s.transform.localPosition = new Vector3(0f, -0.405f, 0f); s.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); s.transform.localScale = new Vector3(1.75f, 1.75f, 1f);
            }
            else { go = Prims.Make(PrimitiveType.Cube, "Sandik", parent, pos, new Vector3(1f, 0.84f, 1f), Pal.Barrel, true); Prims.Shadows(go, true, true); }
            Barrel b = Bagla(go); b.sandik = true; b.saglam = SandikCan; b.bombali = bombali; return b;
        }
        /// <summary>Su jeti iter; yanan fitili de sondurmez, yalniz yerinden oynatir.</summary>
        public void SuVur(Vector3 hiz) { if (rb == null || rb.isKinematic) return; Vector3 v = rb.linearVelocity; float y = v.y; v.y = 0f; v = Vector3.MoveTowards(v, hiz, 1.6f); v.y = y; rb.linearVelocity = v; }
        public void Kir(bool odul)
        {
            GameRoot g = GameRoot.I; if (!sandik || !gameObject.activeSelf) return; sandik = false; gameObject.SetActive(false); g.fx.TahtaDagit(transform.position, transform.rotation); g.audioHub.Play(Sfx.Tahta, 0.9f); if (!odul || g.player.health.Dead) return;
            if (bombali) { g.player.bomba++; g.ui.hud.Basari("+1 BOMBA"); } else { g.player.health.Heal(20f); g.ui.hud.Basari("+20 CAN"); } g.audioHub.Play(bombali ? Sfx.SarjorTak : Sfx.Kart, 0.8f);
        }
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
        public void Vur(float hasar = 20f)
        {
            if (sandik) { saglam -= hasar; if (saglam <= 0f) Kir(true); else GameRoot.I.fx.Kiymik(transform.position, 4); return; }
            if (!patlar || !gameObject.activeSelf) return;
            if (++isabet >= 2) { Patla(); return; }
            if (fitil < 0f) { fitil = 1.4f; if (Gercek.Var) { kor = Gercek.Dortgen("Kor", transform, "isilti", true, new Color(1f, 0.5f, 0.15f, 1f)).transform; kor.localPosition = Vector3.up * 0.75f; kor.localScale = Vector3.one * 1.6f; kor.gameObject.AddComponent<Parilti>(); } }
        }

        /// <summary>Kupesteden iceri firlatilan fitilli varil.</summary>
        public static Barrel Firlat(Transform kok, Vector3 yer, Vector3 hiz, float sure)
        {
            Barrel b = Create(kok, yer); b.patlar = true; b.gorev = true; b.sayac = sure; b.rb.linearVelocity = hiz;
            if (Gercek.Var)
            {
                Material m = Gercek.Malzeme("varil_fitil", "Canli", "_Renk", "varil_renk", "_Normal", "duz_normal", "_Puruz", "varil_puruz"); m.SetColor("_Boya", new Color(19f, 3.5f, 0.2f)); b.GetComponentInChildren<MeshRenderer>().sharedMaterial = m;
                b.gorevKor = Gercek.Dortgen("Fitil", b.transform, "isilti", true, new Color(1f, 0.62f, 0.22f, 1f)).transform; b.gorevKor.localPosition = Vector3.up * 0.78f; b.gorevKor.localScale = Vector3.one * 0.9f; b.gorevKor.gameObject.AddComponent<Parilti>();
            }
            return b;
        }
        /// <summary>Fitil soner: varil siradan bos varil olur.</summary>
        public void Sondur()
        {
            gorev = patlar = false; fitil = -1f; if (gorevKor != null) Destroy(gorevKor.gameObject); if (kor != null) Destroy(kor.gameObject);
            if (Gercek.Var) GetComponentInChildren<MeshRenderer>().sharedMaterial = Gercek.Malzeme("varil", "Canli", "_Renk", "varil_renk", "_Normal", "duz_normal", "_Puruz", "varil_puruz");
        }
        void GorevTick(GameRoot g)
        {
            sayac -= Time.deltaTime; rb.linearDamping = indi && g.world.tilt.Angle < 5f ? 2.8f : 0f; if (gorevKor != null) { float k = sayac < 6f ? 1.5f + 0.4f * Mathf.Sin(sayac * 22f) : 0.9f; gorevKor.localScale = Vector3.one * k; }
            if (sayac > 0f) return; gorev = false; Patla(); if (g.ozel != null) g.ozel.FitilPatladi();
        }

        /// <summary>Yakindaki patlama fitili kisaltir.</summary>
        public void Tutustur() { isabet = 1; if (fitil < 0f || fitil > 0.18f) fitil = 0.18f; }

        void Patla()
        {
            GameRoot g = GameRoot.I; patlar = false; fitil = -1f; Vector3 p = transform.position; gameObject.SetActive(false); Patlama.Yap(g, p, 4.2f + g.player.donanim.patlamaAlan, 150f * g.player.donanim.patlamaHasar, 11f, Kaynak.Varil, this);
        }

        void Update()
        {
            GameRoot g = GameRoot.I;
            if (g == null || g.world == null) return;
            if (gorev) { GorevTick(g); if (!gameObject.activeSelf) return; }
            if (fitil >= 0f) { fitil -= Time.deltaTime; if (fitil < 0f) { Patla(); return; } }
            if (g.world.HeightAboveSea(transform.position) < 0f || transform.position.y < -60f)
            {
                if (g.ozel != null) g.ozel.VarilDustu(this);
                // Varil dususu sessizdir ve telefonu titretmez: bosuna gelen ses ve titresim buradandi
                g.fx.Splash(transform.position, -g.world.GravityDir, 0.6f); g.audioHub.Play(Sfx.Splash, 0.16f);
                gameObject.SetActive(false);
            }
        }

        void OnCollisionEnter(Collision c)
        {
            GameRoot g = GameRoot.I;
            if (g == null) return; indi = true;
            Enemy e = c.collider.GetComponent<Enemy>();
            if (e != null && c.relativeVelocity.magnitude >= g.cfg.feel.barrelKnockSpeed)
                e.Knock(g.cfg.feel.barrelKnockSeconds, c.relativeVelocity * 0.5f);
        }
    }
}
