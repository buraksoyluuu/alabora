using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>Mermi izi ve parca efektleri. Hepsi havuzdan gelir, calisirken nesne yaratilmaz.</summary>
    public class Fx : MonoBehaviour
    {
        class Item
        {
            public Transform t;
            public MeshRenderer r;
            public Vector3 vel;
            public float life;
            public bool gravity, bounce;
        }

        readonly Stack<Item> free = new Stack<Item>();
        readonly List<Item> active = new List<Item>();
        const int Prewarm = 140, RingCount = 10;

        class Ring { public Transform t; public float age, life, size; public Vector3 up, pos; public bool column; }
        readonly Ring[] rings = new Ring[RingCount * 2];
        int nextRing, nextColumn;

        public void Init()
        {
            for (int i = 0; i < Prewarm; i++) free.Push(NewItem());
            Mesh m = RingMesh();
            for (int i = 0; i < rings.Length; i++)
            {
                Ring r = new Ring(); r.column = i >= RingCount; r.life = 0f;
                if (r.column) r.t = Prims.Make(PrimitiveType.Cylinder, "SuSutunu", transform, Vector3.zero, Vector3.one, Pal.Foam, false, true).transform;
                else
                {
                    GameObject go = new GameObject("Halka"); go.transform.SetParent(transform, false);
                    go.AddComponent<MeshFilter>().sharedMesh = m;
                    go.AddComponent<MeshRenderer>().sharedMaterial = Prims.Mat(Pal.Foam, true);
                    r.t = go.transform;
                }
                r.t.gameObject.SetActive(false);
                rings[i] = r;
            }
        }

        static Mesh RingMesh()
        {
            const int n = 20;
            Vector3[] v = new Vector3[n * 2]; int[] tri = new int[n * 6];
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n;
                v[i * 2] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); v[i * 2 + 1] = v[i * 2] * 0.88f;
                int o = i * 2, q = (i * 2 + 2) % (n * 2), k = i * 6;
                tri[k] = o; tri[k + 1] = o + 1; tri[k + 2] = q; tri[k + 3] = q; tri[k + 4] = o + 1; tri[k + 5] = q + 1;
            }
            Mesh m = new Mesh(); m.name = "Halka"; m.vertices = v; m.triangles = tri; m.RecalculateBounds();
            return m;
        }

        void AddRing(Vector3 p, Vector3 up, float size, float life, bool column)
        {
            Ring r = column ? rings[RingCount + nextColumn++ % RingCount] : rings[nextRing++ % RingCount];
            r.pos = p; r.up = up; r.size = size; r.life = life; r.age = 0f;
            r.t.gameObject.SetActive(true); Place(r);
        }

        public void Ripple(Vector3 p, Vector3 up, float size) { AddRing(p + up * 0.5f, up, size, 1.4f, false); }

        static void Place(Ring r)
        {
            float k = Mathf.Clamp01(r.age / r.life);
            r.t.rotation = Quaternion.FromToRotation(Vector3.up, r.up);
            if (r.column)
            {
                float h = Mathf.Sin(k * Mathf.PI) * r.size, w = (0.5f - 0.35f * k) * Mathf.Min(1f, r.size * 0.4f);
                r.t.position = r.pos + r.up * (h * 0.5f); r.t.localScale = new Vector3(w, Mathf.Max(0.01f, h * 0.5f), w);
            }
            else
            {
                float s = r.size * (0.2f + 0.8f * Mathf.Sqrt(k));
                r.t.position = r.pos - r.up * (k * k * 1.3f);   // sonunda dalganin altinda kaybolur
                r.t.localScale = new Vector3(s, 1f, s);
            }
        }

        /// <summary>Firlayan bos kovan; guvertede seker.</summary>
        public void Shell(Vector3 p, Vector3 vel, bool big)
        {
            Item it = Get(big ? Pal.Enemy : Pal.Lamp, false);
            it.t.SetPositionAndRotation(p, Random.rotation);
            it.t.localScale = big ? new Vector3(0.03f, 0.03f, 0.075f) : new Vector3(0.016f, 0.016f, 0.036f);
            it.vel = vel; it.gravity = true; it.bounce = true; it.life = 1.4f;
        }

        Item NewItem()
        {
            GameObject go = Prims.Make(PrimitiveType.Cube, "Fx", transform, Vector3.zero, Vector3.one, Pal.Warn, false, true);
            go.SetActive(false);
            Item it = new Item();
            it.t = go.transform;
            it.r = go.GetComponent<MeshRenderer>();
            return it;
        }

        Item Get(Color c, bool unlit)
        {
            Item it = free.Count > 0 ? free.Pop() : NewItem();
            it.r.sharedMaterial = Prims.Mat(c, unlit);
            it.t.gameObject.SetActive(true);
            it.bounce = false;
            active.Add(it);
            return it;
        }

        public void Tracer(Vector3 a, Vector3 b, Color c)
        {
            Vector3 v = b - a;
            float len = v.magnitude;
            if (len < 0.05f) return;
            Item it = Get(c, true);
            it.t.SetPositionAndRotation((a + b) * 0.5f, Quaternion.LookRotation(v / len));
            it.t.localScale = new Vector3(0.025f, 0.025f, len);
            it.vel = Vector3.zero; it.gravity = false; it.life = 0.06f;
        }

        public void Burst(Vector3 p, Color c, int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                Item it = Get(c, false);
                it.t.SetPositionAndRotation(p, Random.rotation);
                it.t.localScale = Vector3.one * Random.Range(0.06f, 0.14f);
                Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) + 0.4f;
                it.vel = d * speed; it.gravity = true; it.life = Random.Range(0.35f, 0.7f);
            }
        }

        /// <summary>Su sicramasi: yukari firlayan acik renkli parcalar.</summary>
        public void Splash(Vector3 p, Vector3 up, float power = 1f)
        {
            AddRing(p + up * 0.5f, up, 4.5f * power, 1.5f, false);
            if (power > 0.5f) { AddRing(p + up * 0.7f, up, 2.4f, 0.9f, false); AddRing(p - up * 0.4f, up, 5f, 0.8f, true); }
            int n = Mathf.CeilToInt(22 * power);
            for (int i = 0; i < n; i++)
            {
                Item it = Get(Pal.Foam, true);
                it.t.SetPositionAndRotation(p, Random.rotation);
                it.t.localScale = Vector3.one * Random.Range(0.12f, 0.3f);
                Vector3 d = Random.insideUnitSphere * 0.6f + up;
                it.vel = d * Random.Range(4f, 9f) * Mathf.Lerp(0.6f, 1f, power); it.gravity = true; it.life = Random.Range(0.6f, 1.1f);
            }
        }

        public void Clear()
        {
            for (int i = active.Count - 1; i >= 0; i--) Release(i);
            for (int i = 0; i < rings.Length; i++) { rings[i].life = 0f; rings[i].t.gameObject.SetActive(false); }
        }

        void Release(int i)
        {
            Item it = active[i];
            it.t.gameObject.SetActive(false);
            active.RemoveAt(i);
            free.Push(it);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            Vector3 gdt = Physics.gravity * dt;
            for (int i = 0; i < rings.Length; i++)
            {
                Ring r = rings[i];
                if (r.life <= 0f) continue;
                r.age += dt;
                if (r.age >= r.life) { r.life = 0f; r.t.gameObject.SetActive(false); } else Place(r);
            }
            LevelRuntime lv = GameRoot.I != null ? GameRoot.I.level : null;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Item it = active[i];
                it.life -= dt;
                if (it.life <= 0f) { Release(i); continue; }
                if (it.gravity) it.vel += gdt;
                Vector3 np = it.t.position + it.vel * dt;
                if (it.bounce && np.y < 0.03f && it.t.position.y >= 0.03f && lv != null && Mathf.Abs(np.x) < lv.halfW && Mathf.Abs(np.z) < lv.halfL)
                {
                    np.y = 0.03f; it.vel = new Vector3(it.vel.x * 0.5f, -it.vel.y * 0.35f, it.vel.z * 0.5f);
                }
                it.t.position = np;
            }
        }
    }
}
