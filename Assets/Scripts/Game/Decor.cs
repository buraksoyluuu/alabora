using UnityEngine;

namespace Alabora
{
    /// <summary>Gercek "asagi" yonunu izleyen asili lamba: egimi goz ucuyla okutur.</summary>
    public class Dangle : MonoBehaviour
    {
        Vector3 dir = Vector3.down, vel;

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.03f);
            if (dt <= 0f) return;
            Vector3 wind = new Vector3(Mathf.Sin(Time.time * 1.3f + transform.position.z), 0f, Mathf.Cos(Time.time * 0.9f)) * 0.06f;
            vel += ((Physics.gravity.normalized + wind - dir) * 34f - vel * 2.2f) * dt;
            dir = (dir + vel * dt).normalized;
            transform.rotation = Quaternion.FromToRotation(Vector3.down, dir);
        }
    }

    /// <summary>Egimde kayan kucuk esya. Oyuncu, dusman ve mermiyle etkilesmez; yalnizca gorsel.</summary>
    public class LooseProp : MonoBehaviour
    {
        public Rigidbody rb;

        void Update()
        {
            GameRoot g = GameRoot.I;
            if (g == null || g.world == null) return;
            if (g.world.HeightAboveSea(transform.position) < 0f || transform.position.y < -60f)
            {
                g.fx.Splash(transform.position, -g.world.GravityDir, 0.35f);
                gameObject.SetActive(false);
            }
        }
    }

    /// <summary>Guverte susu. Hepsi carpismasizdir; kenarlar denize acik kalir.</summary>
    public static class Decor
    {
        public static void Build(GameConfig cfg, LevelRuntime rt, System.Random r)
        {
            Transform d = new GameObject("Dekor").transform;
            d.SetParent(rt.root.transform, false);
            float w = rt.halfW, l = rt.halfL;

            for (float z = -l + 4f; z < l - 1f; z += 4f)   // panel derzleri
                Prims.Make(PrimitiveType.Cube, "Derz", d, new Vector3(0f, 0.002f, z), new Vector3(w * 2f - 0.7f, 0.006f, 0.05f), Pal.PlatformDark);
            for (int i = 0; i < 9; i++)                    // pas lekeleri ve su birikintileri
            {
                bool wet = i % 2 == 0;
                Vector3 s = new Vector3(F(r, 0.6f, 1.9f), 0.006f + i * 0.001f, F(r, 0.5f, 1.6f));
                GameObject go = Prims.Make(PrimitiveType.Cube, wet ? "Su" : "Pas", d, new Vector3(F(r, -w + 1.3f, w - 1.3f), 0.004f, F(r, -l + 1.5f, l - 1.5f)), s, wet ? Pal.Wet : Pal.Rust);
                go.transform.localRotation = Quaternion.Euler(0f, F(r, 0f, 90f), 0f);
                if (wet) go.GetComponent<MeshRenderer>().sharedMaterial = Prims.Mat(Pal.Wet, false, true);
            }
            for (int sx = -1; sx <= 1; sx += 2)
                for (float z = -l + 1.5f; z < l; z += 3.2f)   // kirik korkuluk dipleri
                {
                    if (r.NextDouble() < 0.35) continue;
                    float h = F(r, 0.12f, 0.42f);
                    GameObject p = Prims.Make(PrimitiveType.Cube, "Dikme", d, new Vector3(sx * (w - 0.08f), h * 0.5f, z), new Vector3(0.09f, h, 0.09f), Pal.Metal);
                    p.transform.localRotation = Quaternion.Euler(F(r, -14f, 14f), 0f, sx * -F(r, 4f, 24f));
                }
            for (int i = 0; i < 2; i++)                    // halat kangallari
            {
                Vector3 c = new Vector3((i == 0 ? -1f : 1f) * (w - 0.8f), 0f, (i == 0 ? 1f : -1f) * (l - 3.5f));
                for (int k = 0; k < 3; k++)
                    Prims.Make(PrimitiveType.Cylinder, "Halat", d, c + new Vector3(0.03f * k, 0.04f + k * 0.07f, 0f), new Vector3(0.75f - k * 0.08f, 0.035f, 0.75f - k * 0.08f), k % 2 == 0 ? Pal.Rope : Pal.Crate);
            }
            for (int i = 0; i < 4; i++)                    // koselerde asili lamba
            {
                float sx = i % 2 == 0 ? -1f : 1f, sz = i < 2 ? -1f : 1f;
                Vector3 b = new Vector3(sx * (w - 0.2f), 0f, sz * (l - 0.2f));
                Prims.Make(PrimitiveType.Cube, "Direk", d, b + new Vector3(0f, 1.6f, 0f), new Vector3(0.12f, 3.2f, 0.12f), Pal.Metal);
                Prims.Make(PrimitiveType.Cube, "Kol", d, b + new Vector3(-sx * 0.35f, 3.15f, 0f), new Vector3(0.8f, 0.08f, 0.08f), Pal.Metal);
                Transform hang = new GameObject("Lamba").transform;
                hang.SetParent(d, false); hang.localPosition = b + new Vector3(-sx * 0.65f, 3.1f, 0f);
                Prims.Make(PrimitiveType.Cube, "Zincir", hang, new Vector3(0f, -0.25f, 0f), new Vector3(0.03f, 0.5f, 0.03f), Pal.Gun);
                Prims.Make(PrimitiveType.Cube, "Kapak", hang, new Vector3(0f, -0.52f, 0f), new Vector3(0.3f, 0.06f, 0.3f), Pal.Gun);
                Prims.Make(PrimitiveType.Cube, "Isik", hang, new Vector3(0f, -0.65f, 0f), new Vector3(0.2f, 0.2f, 0.2f), Pal.Lamp, false, true);
                hang.gameObject.AddComponent<Dangle>();
            }
            Prims.Shadows(d.gameObject, true, true);

            Physics.IgnoreLayerCollision(Layers.Loose, Layers.Player, true);
            Physics.IgnoreLayerCollision(Layers.Loose, Layers.Enemy, true);
            for (int i = 0; i < cfg.feel.looseProps; i++)
            {
                bool can = i % 3 == 0;
                Vector3 s = can ? new Vector3(0.16f, 0.12f, 0.16f) : new Vector3(F(r, 0.18f, 0.32f), F(r, 0.1f, 0.22f), F(r, 0.18f, 0.32f));
                GameObject go = Prims.Make(can ? PrimitiveType.Cylinder : PrimitiveType.Cube, "Esya", rt.root.transform,
                                           new Vector3(F(r, -w + 1f, w - 1f), 0.25f, F(r, -l + 4f, l - 2f)), s, can ? Pal.Metal : (i % 3 == 1 ? Pal.Crate : Pal.Barrel), true);
                go.layer = Layers.Loose;
                go.GetComponent<Collider>().sharedMaterial = Barrel.Slick;
                Prims.Shadows(go, true, true);
                LooseProp lp = go.AddComponent<LooseProp>();
                lp.rb = go.AddComponent<Rigidbody>();
                lp.rb.mass = 1f; lp.rb.angularDamping = 1.5f; lp.rb.interpolation = RigidbodyInterpolation.Interpolate;
                rt.props.Add(lp);
            }
        }

        static float F(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }
    }
}
