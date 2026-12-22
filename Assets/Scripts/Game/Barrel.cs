using UnityEngine;

namespace Alabora
{
    /// <summary>Egimle kayan varil. Hizla carptigi dusmani yerinden eder.</summary>
    public class Barrel : MonoBehaviour
    {
        Rigidbody rb;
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

        public static Barrel Create(Transform parent, Vector3 pos)
        {
            GameObject go = Prims.Make(PrimitiveType.Cylinder, "Varil", parent, pos, new Vector3(0.9f, 0.6f, 0.9f), Pal.Barrel, true);
            Prims.Make(PrimitiveType.Cylinder, "Cember", go.transform, new Vector3(0f, 0.3f, 0f), new Vector3(1.06f, 0.06f, 1.06f), Pal.Metal);
            Prims.Make(PrimitiveType.Cylinder, "Cember", go.transform, new Vector3(0f, -0.3f, 0f), new Vector3(1.06f, 0.06f, 1.06f), Pal.Metal);
            Prims.Shadows(go, true, true);
            go.GetComponent<Collider>().sharedMaterial = Slick;
            Barrel b = go.AddComponent<Barrel>();
            b.rb = go.AddComponent<Rigidbody>();
            b.rb.mass = 40f;
            b.rb.constraints = RigidbodyConstraints.FreezeRotation;
            b.rb.interpolation = RigidbodyInterpolation.Interpolate;
            return b;
        }

        void Update()
        {
            GameRoot g = GameRoot.I;
            if (g == null || g.world == null) return;
            if (g.world.HeightAboveSea(transform.position) < 0f || transform.position.y < -60f)
            {
                g.OnSplash(transform.position);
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
