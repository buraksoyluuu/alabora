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
            public bool gravity;
        }

        readonly Stack<Item> free = new Stack<Item>();
        readonly List<Item> active = new List<Item>();
        const int Prewarm = 96;

        public void Init()
        {
            for (int i = 0; i < Prewarm; i++) free.Push(NewItem());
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
        public void Splash(Vector3 p, Vector3 up)
        {
            for (int i = 0; i < 14; i++)
            {
                Item it = Get(Pal.Foam, true);
                it.t.SetPositionAndRotation(p, Random.rotation);
                it.t.localScale = Vector3.one * Random.Range(0.12f, 0.3f);
                Vector3 d = Random.insideUnitSphere * 0.6f + up;
                it.vel = d * Random.Range(4f, 8f); it.gravity = true; it.life = Random.Range(0.6f, 1.1f);
            }
        }

        public void Clear()
        {
            for (int i = active.Count - 1; i >= 0; i--) Release(i);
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
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Item it = active[i];
                it.life -= dt;
                if (it.life <= 0f) { Release(i); continue; }
                if (it.gravity) it.vel += gdt;
                it.t.position += it.vel * dt;
            }
        }
    }
}
