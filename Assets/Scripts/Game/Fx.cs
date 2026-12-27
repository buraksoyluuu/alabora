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
            public bool gravity, bounce, quad;
            public MeshFilter mf; public float buyume; public bool iz; public Vector3 don; public float omur, roll, rollHiz, surt;
        }

        readonly Stack<Item> free = new Stack<Item>();
        readonly List<Item> active = new List<Item>();
        const int Prewarm = 140, RingCount = 10;

        class Ring { public Transform t; public float age, life, size; public Vector3 up, pos; public bool column; }
        readonly Ring[] rings = new Ring[RingCount * 2];
        int nextRing, nextColumn;

        readonly Stack<Item> freeQuad = new Stack<Item>();
        readonly Dictionary<Color, Mesh> quads = new Dictionary<Color, Mesh>();
        bool real;

        public void Init()
        {
            real = Gercek.Var;
            for (int i = 0; i < Prewarm; i++) if (!real) free.Push(NewItem()); else if (i % 2 == 0) freeQuad.Push(NewQuad());
            Mesh m = RingMesh();
            for (int i = 0; i < rings.Length; i++)
            {
                Ring r = new Ring(); r.column = i >= RingCount; r.life = 0f;
                if (r.column) r.t = Prims.Make(PrimitiveType.Cylinder, "SuSutunu", transform, Vector3.zero, Vector3.one, Pal.Foam, false, true).transform;
                else
                {
                    GameObject go = new GameObject("Halka"); go.transform.SetParent(transform, false);
                    go.AddComponent<MeshFilter>().sharedMesh = m;
                    if (real)
                    {
                        Color[] c = new Color[m.vertexCount]; for (int k = 0; k < c.Length; k++) c[k] = new Color(0.55f, 0.62f, 0.68f, k % 2 == 0 ? 0f : 0.5f);
                        m.colors = c; m.uv = Yari(m.vertexCount); Gercek.Ciz(go, Gercek.Isilti("leke", false));
                    }
                    else go.AddComponent<MeshRenderer>().sharedMaterial = Prims.Mat(Pal.Foam, true);
                    r.t = go.transform;
                }
                r.t.gameObject.SetActive(false);
                rings[i] = r;
            }
        }

        static Vector2[] Yari(int n) { Vector2[] u = new Vector2[n]; for (int i = 0; i < n; i++) u[i] = new Vector2(0.5f, 0.5f); return u; }

        // ---- Gercekci parcaciklar: kameraya donuk yumusak lekeler ----

        Item NewQuad()
        {
            GameObject go = new GameObject("FxQ"); go.transform.SetParent(transform, false);
            Item it = new Item(); it.quad = true; it.t = go.transform; it.mf = go.AddComponent<MeshFilter>(); it.r = Gercek.Ciz(go, Gercek.Isilti("leke", false));
            go.SetActive(false); return it;
        }

        Item Quad(Vector3 p, Color c, string tex, bool add, float w, float h, float life)
        {
            Item it = freeQuad.Count > 0 ? freeQuad.Pop() : NewQuad(); Mesh m;
            if (!quads.TryGetValue(c, out m))
            {
                m = new Mesh(); m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f) };
                m.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) };
                m.colors = new[] { c, c, c, c }; m.triangles = new[] { 0, 2, 1, 0, 3, 2 }; m.RecalculateBounds(); quads[c] = m;
            }
            it.mf.sharedMesh = m; it.r.sharedMaterial = Gercek.Isilti(tex, add); it.t.position = p; it.t.localScale = new Vector3(w, h, 1f); it.t.rotation = GameRoot.I.cam.transform.rotation;
            it.vel = Vector3.zero; it.gravity = it.bounce = it.iz = false; it.buyume = 0f; if (it.omur > 0f) { it.omur = 0f; it.r.SetPropertyBlock(null); } it.roll = it.rollHiz = it.surt = 0f; it.life = life; it.t.gameObject.SetActive(true); active.Add(it); return it;
        }

        static readonly Color Iz = new Color(1f, 0.78f, 0.42f, 0.9f), Kivilcim = new Color(1f, 0.7f, 0.3f, 1f), DusmanIz = new Color(1f, 0.42f, 0.2f, 1f), Pirinc = new Color(0.50f, 0.36f, 0.15f), Kan = new Color(0.30f, 0.29f, 0.27f, 0.5f), KanKoyu = new Color(0.42f, 0.03f, 0.02f, 0.9f), KanSis = new Color(0.50f, 0.05f, 0.04f, 0.55f), Duman = new Color(0.42f, 0.44f, 0.46f, 0.16f), Su = new Color(0.60f, 0.67f, 0.72f, 0.38f);

        /// <summary>Dusman namlusunda kisa parlama.</summary>
        public void Flash(Vector3 p) { if (real) Quad(p, Kivilcim, "isilti", true, 1.5f, 1.5f, 0.05f); }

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
            Item it = real ? Get(Pirinc, true) : Get(big ? Pal.Enemy : Pal.Lamp, false);
            it.t.SetPositionAndRotation(p, Random.rotation);
            it.t.localScale = big ? new Vector3(0.03f, 0.03f, 0.075f) : new Vector3(0.016f, 0.016f, 0.036f);
            if (real) it.t.localScale = big ? new Vector3(0.012f, 0.012f, 0.032f) : new Vector3(0.006f, 0.006f, 0.02f);
            it.vel = vel; it.gravity = true; it.bounce = true; it.life = 1.4f;
        }

        Item NewItem()
        {
            GameObject go = Prims.Make(PrimitiveType.Cube, "Fx", transform, Vector3.zero, Vector3.one, Pal.Warn, false, true);
            go.SetActive(false);
            Item it = new Item();
            it.t = go.transform;
            it.r = go.GetComponent<MeshRenderer>(); it.mf = go.GetComponent<MeshFilter>(); if (kup == null) kup = it.mf.sharedMesh;
            return it;
        }

        Item Get(Color c, bool unlit)
        {
            Item it = free.Count > 0 ? free.Pop() : NewItem();
            it.r.sharedMaterial = Prims.Mat(c, unlit); if (it.mf.sharedMesh != kup) it.mf.sharedMesh = kup;
            it.t.gameObject.SetActive(true);
            it.bounce = false; it.don = Vector3.zero;
            active.Add(it);
            return it;
        }

        public void Tracer(Vector3 a, Vector3 b, Color c)
        {
            Vector3 v = b - a;
            float len = v.magnitude;
            if (len < 0.05f) return;
            if (real)
            {
                Item q = Quad((a + b) * 0.5f, Iz, "cizgi", true, 0.05f, len, 0.045f); Vector3 view = q.t.position - GameRoot.I.cam.transform.position;
                q.t.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(view, v / len).sqrMagnitude > 1e-4f ? Vector3.ProjectOnPlane(view, v / len) : Vector3.up, v / len); return;
            }
            Item it = Get(c, true);
            it.t.SetPositionAndRotation((a + b) * 0.5f, Quaternion.LookRotation(v / len));
            it.t.localScale = new Vector3(0.025f, 0.025f, len);
            it.vel = Vector3.zero; it.gravity = false; it.life = 0.06f;
        }

        /// <summary>Pervane ruzgarinin savurdugu su tozu.</summary>
        public void SuTozu(Vector3 p, Vector3 hiz)
        {
            if (!real) return;
            float b = Random.Range(0.35f, 0.7f); Item q = Quad(p, Duman, "leke", false, b, b * 0.6f, Random.Range(0.35f, 0.6f)); q.vel = hiz; q.buyume = 2.4f;
        }

        /// <summary>Isabet: kucuk, kisa omurlu kan piyi. Uzakta da secilsin diye mesafeyle buyur; yerde iz ya da birikinti yok.</summary>
        public void Kan_(Vector3 p, Vector3 yon, float mesafe, bool guclu)
        {
            if (!real) { Burst(p, Pal.Enemy, 3, 3f); return; }
            float k = Mathf.Clamp(mesafe / 5f, 1f, 3.2f) * (guclu ? 1.35f : 1f); p -= yon * 0.08f;
            Item s = Quad(p, KanSis, "leke", false, 0.15f * k, 0.15f * k, 0.22f); s.buyume = 1.1f * k; s.vel = -yon * 0.6f;
            for (int i = 0; i < (guclu ? 6 : 4); i++)
            {
                float b = Random.Range(0.035f, 0.06f) * k; Item q = Quad(p, KanKoyu, "leke", false, b, b, Random.Range(0.18f, 0.36f));
                Vector3 r = Random.insideUnitSphere; q.vel = (r * 1.4f - yon * 1.2f + Vector3.up * 0.9f) * Mathf.Sqrt(k); q.gravity = true;
            }
        }

        /// <summary>Dusman atisi: namluda belirgin alev ve oyuncunun yanindan gecen kizil iz; kimin ates ettigi gorunsun.</summary>
        public void DusmanAtisi(Vector3 a, Vector3 hedef)
        {
            Transform c = GameRoot.I.cam.transform; Vector3 b = hedef + c.right * (Vector3.Dot(a - hedef, c.right) >= 0f ? 0.55f : -0.55f) + c.up * 0.1f;
            if (!real) { Tracer(a, b, Pal.Foam); return; }
            b = Vector3.Lerp(a, b, 0.8f);   // kameraya yapisip kalin huzme olmasin
            Vector3 v = b - a; float len = v.magnitude; if (len < 0.05f) return;
            Item q = Quad((a + b) * 0.5f, DusmanIz, "cizgi", true, 0.05f, len, 0.10f); Vector3 y = Vector3.ProjectOnPlane(q.t.position - c.position, v / len);
            q.t.rotation = Quaternion.LookRotation(y.sqrMagnitude > 1e-4f ? y : Vector3.up, v / len);
            Quad(a, Kivilcim, "isilti", true, 2.1f, 2.1f, 0.09f);
        }

        /// <summary>Varil patlamasi: ates topu, kivilcim, duman, basinc halkasi.</summary>
        public void Patla(Vector3 p)
        {
            if (!real) { Burst(p, Pal.Warn, 14, 7f); return; }
            Item f = Quad(p + Vector3.up * 0.4f, AtesTopu, "isilti", true, 6.5f, 6.5f, 0.22f); f.buyume = 14f; f = Quad(p + Vector3.up * 0.5f, Kivilcim, "isilti", true, 3.6f, 3.6f, 0.5f); f.buyume = 4f;
            // Ates topu: icte beyaz, disa turuncu, yukari kabaran alev kumeleri; yerde sok halkasi, savrulan sac parcalari
            f = Quad(p + Vector3.up * 0.7f, new Color(1f, 0.93f, 0.78f, 1f), "isilti", true, 4.4f, 4.4f, 0.12f); f.buyume = 20f; AddRing(p + Vector3.up * 0.1f, Vector3.up, 3.2f, 0.45f, false);
            AtesVeDuman(p);
            for (int i = 0; i < 9; i++) { Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) + 0.4f; Parca(p + Vector3.up * 0.3f, d * Random.Range(5f, 10f), Random.Range(0.05f, 0.12f)); }
            for (int i = 0; i < 18; i++) { Item q = Quad(p, Kivilcim, "isilti", true, 0.12f, 0.12f, Random.Range(0.35f, 0.8f)); Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) + 0.25f; q.vel = d * Random.Range(5f, 12f); q.gravity = true; }
            if (GercekDunya.Acik) { GercekDunya.I.alev = 46f; GercekDunya.I.alevYer = p + Vector3.up * 0.8f; }
        }
        static readonly Color AtesTopu = new Color(1f, 0.62f, 0.25f, 1f), KaraDuman = new Color(0.05f, 0.045f, 0.04f, 0.6f);

        /// <summary>Kopan metal parca: savrulur, guvertede seker.</summary>
        public void Parca(Vector3 p, Vector3 vel, float boy) { Item it = Get(Pal.Metal, false); it.t.SetPositionAndRotation(p, Random.rotation); it.t.localScale = new Vector3(boy * 0.7f, boy * 0.55f, boy * 1.3f); it.vel = vel; it.gravity = true; it.bounce = true; it.life = 1.8f; }
        /// <summary>Yanan askerden yukselen alev dili.</summary>
        public void Alev(Vector3 p) { if (!real) return; float b = Random.Range(0.22f, 0.42f); Item q = Quad(p, AtesTopu, "isilti", true, b, b * 1.5f, Random.Range(0.18f, 0.34f)); q.vel = Vector3.up * Random.Range(0.8f, 1.7f); if (Random.value < 0.35f) { q = Quad(p + Vector3.up * 0.4f, KaraDuman, "leke", false, b, b, 0.6f); q.vel = Vector3.up * 1.3f; q.buyume = 0.8f; } }

        // ---- Fotograf dokulu alev, duman, su: dogar, buyur, sonerek kaybolur ----

        MaterialPropertyBlock solBlok; static readonly int SolNo = Shader.PropertyToID("_Sol");
        Item Kume(Vector3 p, Color c, string doku, float w, float h, float sure, float buyume, float surt)
        {
            if (solBlok == null) solBlok = new MaterialPropertyBlock(); Item q = Quad(p, c, doku, false, w, h, sure); q.omur = sure; q.buyume = buyume; q.surt = surt; solBlok.SetFloat(SolNo, 0f); q.r.SetPropertyBlock(solBlok); return q;
        }
        static readonly Color AlevTam = new Color(1f, 1f, 1f, 1f), AlevKoyu = new Color(0.95f, 0.62f, 0.42f, 0.95f), DumanKara = new Color(0.17f, 0.155f, 0.145f, 0.9f), DumanGri = new Color(0.36f, 0.34f, 0.33f, 0.75f), DumanAlt = new Color(0.45f, 0.24f, 0.13f, 0.85f), SuTam = new Color(0.93f, 0.97f, 1f, 0.95f), SuPus = new Color(0.86f, 0.92f, 0.95f, 0.5f);
        static float Yon() { return Random.value < 0.5f ? -1f : 1f; }
        void AtesVeDuman(Vector3 p)
        {
            bool az = Kalite.Hafif;
            for (int i = 0; i < (az ? 5 : 9); i++) { Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y); float b = Random.Range(1.5f, 2.3f); Item q = Kume(p + d * 0.9f + Vector3.up * 0.3f, i % 3 == 0 ? DumanAlt : i % 3 == 1 ? DumanKara : DumanGri, "fx_duman", b, b, Random.Range(1.5f, 2.7f), 1.5f, 1.6f); q.vel = d * 3.8f + Vector3.up * 1.7f; q.roll = Random.Range(0f, 360f); q.rollHiz = Yon() * Random.Range(8f, 26f); }
            Item a = Kume(p + Vector3.up * 1.1f, AlevTam, "fx_alev", 2.6f, 2.6f, 0.68f, 4.2f, 0f); a.vel = Vector3.up * 1.2f; a.roll = Random.Range(-18f, 18f);
            for (int i = 0; i < (az ? 3 : 6); i++) { Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) * 0.9f; float b = Random.Range(1.2f, 2f); Item q = Kume(p + d * 0.9f + Vector3.up * 0.5f, i % 2 == 0 ? AlevTam : AlevKoyu, "fx_alev", b, b, Random.Range(0.38f, 0.75f), 2.8f, 2f); q.vel = d * 5f + Vector3.up * 1.6f; q.roll = Random.Range(0f, 360f); q.rollHiz = Yon() * Random.Range(20f, 60f); }
        }
        void SuSutunu(Vector3 p, Vector3 up, float power)
        {
            int n = Kalite.Hafif ? 1 : 3; float k = Mathf.Lerp(0.8f, 1.25f, Mathf.InverseLerp(0.9f, 1.6f, power));
            for (int i = 0; i < n; i++) { float h = (i == 0 ? 2.4f : 1.5f) * k; Item q = Kume(p + up * h * 0.45f + (i == 0 ? Vector3.zero : Random.insideUnitSphere * 0.7f), SuTam, "fx_su", h * 0.75f, h, i == 0 ? 1.35f : 1.05f, (i == 0 ? 4.4f : 3f) * k, 1.6f); q.vel = up * (i == 0 ? 5.2f : 3.4f) * k; q.roll = i == 0 ? 0f : Random.Range(-16f, 16f); }
            for (int i = 0; i < (Kalite.Hafif ? 2 : 5); i++) { Vector3 d = Random.insideUnitSphere; d.y = 0.25f; Item q = Kume(p + d * 0.8f + up * 0.3f, SuPus, "fx_duman", 1.2f, 0.9f, Random.Range(1f, 1.7f), 1.6f, 1.4f); q.vel = d * 3.2f; q.roll = Random.Range(0f, 360f); q.rollHiz = Yon() * 12f; }
        }

        // ---- ULTRA silahlar ----

        /// <summary>Suyun carptigi yer: kabaran su ve pus.</summary>
        public void SuCarpti(Vector3 p, Vector3 n, float k)
        {
            if (!real) return; float b = Random.Range(0.55f, 0.95f) * k; Item q = Kume(p, SuTam, "fx_su", b, b, Random.Range(0.28f, 0.45f), 2.6f, 2f); q.vel = n * 1.6f + Random.insideUnitSphere * 1.3f + Vector3.up * 1.2f; q.roll = Random.Range(0f, 360f); q.rollHiz = Yon() * 70f;
            if (Kalite.Hafif && Random.value < 0.5f) return; q = Kume(p + n * 0.2f, SuPus, "fx_duman", b * 0.9f, b * 0.9f, Random.Range(0.4f, 0.7f), 2.2f, 1.6f); q.vel = n * 1.2f + Random.insideUnitSphere; q.roll = Random.Range(0f, 360f);
        }
        /// <summary>Huzmenin ucu: dagilan su ve genis pus. Birinci sahista huzme uzaga gittigi icin asil govdeyi bu verir.</summary>
        public void SuPuskur(Vector3 p, Vector3 yon, float k)
        {
            if (!real) return; for (int i = 0; i < (Kalite.Hafif ? 1 : 2); i++) { float b = Random.Range(0.8f, 1.4f) * k; Item q = Kume(p + Random.insideUnitSphere * 0.35f * k, i == 0 ? SuTam : SuPus, i == 0 ? "fx_su" : "fx_duman", b, b, Random.Range(0.35f, 0.65f), 2.8f, 1.8f); q.vel = yon * 4f + Random.insideUnitSphere * 2.2f + Vector3.up * 0.8f; q.roll = Random.Range(0f, 360f); q.rollHiz = Yon() * 60f; }
        }
        public void SuDamla(Vector3 p, Vector3 yon, float k = 1f) { if (!real) return; float b = Random.Range(0.10f, 0.26f) * k; Item q = Kume(p, SuTam, "fx_su", b, b, 0.4f, 0.5f, 0.4f); q.vel = yon * 5f + Random.insideUnitSphere * 1.6f; q.gravity = true; q.roll = Random.Range(0f, 360f); }
        public void NamluDumani(Vector3 p, Vector3 yon) { if (!real) return; float b = Random.Range(0.10f, 0.2f); Item q = Kume(p + yon * 0.1f, DumanGri, "fx_duman", b, b, Random.Range(0.35f, 0.7f), 1.5f, 1.6f); q.vel = yon * Random.Range(1f, 3f) + Vector3.up * 0.7f + Random.insideUnitSphere * 0.3f; q.roll = Random.Range(0f, 360f); q.rollHiz = Yon() * 40f; }
        /// <summary>Isinin gectigi yolda kalan iyonlasmis duman.</summary>
        public void RayIzi(Vector3 a, Vector3 b) { if (!real) return; float l = (b - a).magnitude; int n = Mathf.Min(Kalite.Hafif ? 8 : 16, (int)(l * 0.9f)); for (int i = 1; i <= n; i++) { Item q = Kume(Vector3.Lerp(a, b, i / (float)n) + Random.insideUnitSphere * 0.08f, new Color(0.62f, 0.74f, 0.84f, 0.5f), "fx_duman", 0.22f, 0.22f, Random.Range(0.5f, 0.95f), 0.9f, 1f); q.vel = Random.insideUnitSphere * 0.35f + Vector3.up * 0.2f; q.roll = Random.Range(0f, 360f); q.rollHiz = Yon() * 50f; } }
        /// <summary>Ray topunun agzi: plazma alevi, kivilcim, basinc halkasi.</summary>
        public void RayNamlu(Vector3 p, Vector3 yon)
        {
            if (!real) return; Item f = Quad(p, new Color(0.70f, 0.90f, 1f, 1f), "isilti", true, 1.7f, 1.7f, 0.07f); f.buyume = 7f; for (int i = 0; i < 4; i++) { Item q = Kume(p + yon * (0.25f + 0.4f * i), i < 2 ? AlevTam : AlevKoyu, "fx_alev", 0.22f + 0.10f * i, 0.22f + 0.10f * i, Random.Range(0.10f, 0.18f), 1.8f, 1f); q.vel = yon * (3f + 2f * i); q.roll = Random.Range(0f, 360f); }
            for (int i = 0; i < 4; i++) NamluDumani(p, yon); for (int i = 0; i < 10; i++) { Item q = Quad(p, new Color(0.75f, 0.92f, 1f, 1f), "isilti", true, 0.06f, 0.06f, Random.Range(0.2f, 0.45f)); q.vel = (yon + Random.insideUnitSphere * 0.55f) * Random.Range(5f, 13f); q.gravity = true; }
            if (GercekDunya.Acik) { GercekDunya.I.alev = 26f; GercekDunya.I.alevYer = p; }
        }

        // ---- Iz, kiymik, tahta ----

        readonly Queue<Item> izler = new Queue<Item>(); static readonly Color IzKoyu = new Color(0.035f, 0.033f, 0.03f, 0.92f), Ahsap = new Color(0.33f, 0.25f, 0.16f), AhsapKoyu = new Color(0.21f, 0.155f, 0.10f); const int EnCokIz = 40;
        /// <summary>Mermi deligi: yuzeye yapisir, en eskisi silinir. Kucuk kalibre kucuk iz birakir.</summary>
        public void MermiIzi(Vector3 p, Vector3 n, int silah)
        {
            if (!real || !Yenilik.Acik(Yeni.MermiIzi) || n.sqrMagnitude < 0.5f) return; float b = (silah == 6 || silah == 3 ? 0.15f : silah == 5 || silah == 7 || silah == 10 ? 0.26f : 0.19f) * Random.Range(0.9f, 1.15f);
            while (izler.Count >= (Kalite.Hafif ? EnCokIz / 2 : EnCokIz)) { Item e = izler.Dequeue(); if (e.iz) e.life = 0f; }
            Item q = Quad(p + n * 0.012f, IzKoyu, "delik", false, b, b, 25f); q.t.rotation = Quaternion.LookRotation(-n) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)); q.iz = true; izler.Enqueue(q);
            Item d = Quad(p + n * 0.05f, Duman, "leke", false, 0.10f, 0.10f, 0.4f); d.vel = n * 0.7f + Vector3.up * 0.25f; d.buyume = 0.9f;
        }
        Mesh kup, tahta;
        /// <summary>Kup, sandik dokusunun cita seridine sarilir: kopan parca da ayni ahsaptir.</summary>
        Mesh TahtaAgi() { if (tahta != null) return tahta; tahta = Instantiate(kup); tahta.name = "Tahta"; Vector2[] u = tahta.uv; Vector3[] v = tahta.vertices; for (int i = 0; i < u.Length; i++) u[i] = new Vector2(v[i].z + 0.5f, Mathf.Lerp(0.226f, 0.312f, Mathf.Abs(v[i].x + v[i].y * 0.5f + 0.75f) / 1.5f)); tahta.uv = u; return tahta; }
        Item Tahta(Vector3 p, Vector3 vel, Vector3 boy, float sure) { Item it = Get(Random.value < 0.5f ? Ahsap : AhsapKoyu, false); it.t.SetPositionAndRotation(p, Random.rotation); it.t.localScale = boy; it.vel = vel; it.don = Random.insideUnitSphere * 540f; it.gravity = true; it.bounce = true; it.life = sure; if (real) { it.mf.sharedMesh = TahtaAgi(); it.r.sharedMaterial = Gercek.Malzeme("sandik", "Canli", "_Renk", "sandik_renk", "_Normal", "duz_normal", "_Puruz", "sandik_puruz"); } return it; }
        /// <summary>Sandiktan kopan kiymiklar.</summary>
        public void Kiymik(Vector3 p, int n) { for (int i = 0; i < n; i++) { Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) + 0.3f; Tahta(p + d * 0.4f, d * 3.2f, new Vector3(0.02f, 0.015f, Random.Range(0.08f, 0.18f)), 0.8f); } }
        /// <summary>Sandik dagilir: tahtalar savrulur, guvertede seker, toz kalkar.</summary>
        public void TahtaDagit(Vector3 p, Quaternion r)
        {
            int n = Kalite.Hafif ? 9 : 16; for (int i = 0; i < n; i++) { Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) + 0.35f; Tahta(p + d * 0.35f, d * Random.Range(2.2f, 5f), new Vector3(Random.Range(0.08f, 0.15f), 0.022f, Random.Range(0.25f, 0.7f)), Random.Range(1.6f, 2.6f)); }
            Kiymik(p, 6); if (!real) return; for (int i = 0; i < 6; i++) { Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) * 0.6f; Item q = Quad(p + d * 0.5f, Duman, "leke", false, 0.7f, 0.7f, Random.Range(0.5f, 0.9f)); q.vel = d * 1.4f; q.buyume = 1.8f; }
        }

        public void Burst(Vector3 p, Color c, int count, float speed)
        {
            if (real)
            {
                bool kan = c == Pal.Enemy;
                for (int i = 0; i < count + 1; i++)
                {
                    Item q = kan ? Quad(p, Kan, "leke", false, 0.07f, 0.07f, Random.Range(0.25f, 0.5f)) : Quad(p, Kivilcim, "isilti", true, 0.07f, 0.07f, Random.Range(0.12f, 0.3f));
                    Vector3 d = Random.insideUnitSphere; d.y = Mathf.Abs(d.y) * 0.8f + 0.2f; q.vel = d * speed * (kan ? 0.6f : 1.2f); q.gravity = true;
                }
                Item s = Quad(p, kan ? Kan : Duman, "leke", false, 0.16f, 0.16f, 0.35f); s.buyume = kan ? 0.7f : 1.6f;
                return;
            }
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
            if (power > 0.5f) { AddRing(p + up * 0.7f, up, 2.4f, 0.9f, false); if (!real) AddRing(p - up * 0.4f, up, 5f, 0.8f, true); }
            if (real)
            {
                int m = Mathf.CeilToInt(26 * power);
                for (int i = 0; i < m; i++)
                {
                    float w = Random.Range(0.25f, 0.8f) * power; Item q = Quad(p + Random.insideUnitSphere * 0.4f, Su, "leke", false, w, w * 1.5f, Random.Range(0.6f, 1.2f));
                    q.vel = (Random.insideUnitSphere * 0.5f + up) * Random.Range(3f, 9f) * Mathf.Lerp(0.6f, 1f, power); q.gravity = true; q.buyume = 1.1f;
                }
                if (power >= 0.9f && Yenilik.Acik(Yeni.BuyukSicrama)) Sutun(p, up, power);
                return;
            }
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

        static readonly Color SuAk = new Color(0.78f, 0.84f, 0.88f, 0.55f);
        /// <summary>Agir govde suya carpinca: ortada yukselen su sutunu, cevrede tac, sonra asili kalan serpinti.</summary>
        void Sutun(Vector3 p, Vector3 up, float power)
        {
            SuSutunu(p, up, power); int n = Kalite.Hafif ? 4 : 9; Vector3 a = Vector3.Cross(up, Vector3.forward).normalized, b = Vector3.Cross(up, a);
            for (int i = 0; i < n; i++) { float w = Random.Range(0.35f, 0.6f); Item q = Quad(p + up * (i * 0.12f) + Random.insideUnitSphere * 0.15f, SuAk, "leke", false, w, w * 2.6f, Random.Range(0.8f, 1.35f)); q.vel = up * Random.Range(7f, 13.5f) * Mathf.Sqrt(power) + Random.insideUnitSphere * 0.7f; q.gravity = true; q.buyume = 0.9f; }
            for (int i = 0; i < n; i++) { float t = i * 6.2832f / n; Item q = Quad(p, SuAk, "leke", false, 0.30f, 0.55f, Random.Range(0.6f, 0.95f)); q.vel = (a * Mathf.Cos(t) + b * Mathf.Sin(t)) * Random.Range(2.6f, 3.8f) + up * Random.Range(4.2f, 6f); q.gravity = true; q.buyume = 0.7f; }
            for (int i = 0; i < (Kalite.Hafif ? 2 : 5); i++) { Item q = Quad(p + up * Random.Range(0.8f, 2.6f) + Random.insideUnitSphere * 0.7f, Duman, "leke", false, 1.4f, 1.8f, Random.Range(1.1f, 1.7f)); q.vel = up * 0.8f; q.buyume = 1.3f; }
        }

        public void Clear()
        {
            for (int i = active.Count - 1; i >= 0; i--) Release(i); izler.Clear();
            for (int i = 0; i < rings.Length; i++) { rings[i].life = 0f; rings[i].t.gameObject.SetActive(false); }
        }

        void Release(int i)
        {
            Item it = active[i];
            it.t.gameObject.SetActive(false);
            active.RemoveAt(i);
            (it.quad ? freeQuad : free).Push(it);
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
                    np.y = 0.03f; it.don *= 0.3f; it.vel = new Vector3(it.vel.x * 0.5f, -it.vel.y * 0.35f, it.vel.z * 0.5f);
                }
                it.t.position = np; if (!it.quad && it.don.sqrMagnitude > 1f) it.t.Rotate(it.don.x * dt, it.don.y * dt, it.don.z * dt, Space.World);
                if (it.omur > 0f)
                {
                    it.roll += it.rollHiz * dt; it.t.rotation = GameRoot.I.cam.transform.rotation * Quaternion.Euler(0f, 0f, it.roll); if (it.surt > 0f) it.vel *= Mathf.Exp(-it.surt * dt);
                    float u = 1f - it.life / it.omur; solBlok.SetFloat(SolNo, Mathf.Clamp01(u / 0.06f) * Mathf.Clamp01((1f - u) / 0.6f)); it.r.SetPropertyBlock(solBlok);
                }
                else if (it.quad && it.gravity) it.t.rotation = GameRoot.I.cam.transform.rotation;
                if (it.buyume > 0f) it.t.localScale += new Vector3(it.buyume, it.buyume, 0f) * dt;
            }
        }
    }
}
