using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>Gercekci sahne: isigi islenmis platform, firtinali deniz, gok, yagmur, lambalar ve ortak isik degerleri.</summary>
    public class GercekDunya : MonoBehaviour
    {
        public static GercekDunya I;
        public static bool Acik { get { return I != null && I.gameObject.activeInHierarchy; } }
        public float alev;            // namlu alevi siddeti, kendiliginden soner
        public Vector3 alevYer;
        public float simsek;
        Transform gokDeniz, yagmur;
        float zaman, kay;
        const float Kutu = 14f;
        static readonly int Zaman = Shader.PropertyToID("_AlZaman"), Fener = Shader.PropertyToID("_AlFener"), FenerYon = Shader.PropertyToID("_AlFenerYon"),
                            Alev = Shader.PropertyToID("_AlAlev"), Sis = Shader.PropertyToID("_AlSis"), Ton = Shader.PropertyToID("_AlTon");
        public static readonly Color SisRengi = new Color(0.133f, 0.164f, 0.186f);

        public static GercekDunya Kur(Transform kok, WorldTilt w)
        {
            GameObject go = new GameObject("GercekDunya"); go.transform.SetParent(kok, false);
            GercekDunya d = go.AddComponent<GercekDunya>(); I = d; d.Olustur(w); return d;
        }

        void Olustur(WorldTilt w)
        {
            Shader.SetGlobalTexture("_AlOrtam", Gercek.Doku("ortam"));
            Gercek.Koy("sabit", transform, Gercek.Malzeme("sabit", "Sabit", "_Renk", "sabit_renk", "_Puruz", "sabit_puruz", "_Isik", "sabit_isik"));
            Gercek.Koy("guverte", transform, Gercek.Malzeme("guverte", "Guverte", "_Renk", "guverte_renk", "_Puruz", "guverte_puruz", "_Isik", "guverte_isik", "_Desen", "desen", "_Dalga", "dalga"));

            List<float[]> l = Gercek.Satirlar("lamba");
            Vector4[] p = new Vector4[4], y = new Vector4[4], r = new Vector4[4];
            for (int i = 0; i < 4 && i < l.Count; i++)
            {
                float[] f = l[i]; p[i] = new Vector4(f[0], f[1], f[2], 1f); y[i] = new Vector4(f[3], f[4], f[5], f[6]); r[i] = new Vector4(f[7], f[8], f[9], 0f);
                float m = Mathf.Max(f[7], Mathf.Max(f[8], f[9]));
                Color c = new Color(f[7] / m, Mathf.Sqrt(f[8] / m), Mathf.Sqrt(f[9] / m), 0.85f);
                GameObject g = Gercek.Dortgen("Lamba", transform, "isilti", true, c);
                g.transform.localPosition = p[i]; g.transform.localScale = Vector3.one * (i == 0 ? 6f : 3.2f); g.AddComponent<Parilti>();
            }
            Shader.SetGlobalVectorArray("_AlLamba", p); Shader.SetGlobalVectorArray("_AlLambaYon", y); Shader.SetGlobalVectorArray("_AlLambaRenk", r);
            GameObject k = Gercek.Dortgen("Ikaz", transform, "isilti", true, new Color(1f, 0.12f, 0.06f, 1f));
            k.transform.localPosition = new Vector3(0.9f, 25.4f, 30f); k.transform.localScale = Vector3.one * 5f; k.AddComponent<Parilti>().yanip = 2.2f;

            // Gok ve deniz egimle birlikte yatar
            gokDeniz = new GameObject("GokDeniz").transform; gokDeniz.SetParent(w.pivot, false);
            GameObject gok = new GameObject("Gok"); gok.transform.SetParent(gokDeniz, false); gok.transform.localScale = Vector3.one * 900f;
            gok.AddComponent<MeshFilter>().sharedMesh = Kubbe(); Gercek.Ciz(gok, Gercek.Malzeme("gok", "Gok", "_Gok", "gok"));
            GameObject dz = new GameObject("Deniz"); dz.transform.SetParent(gokDeniz, false); dz.transform.localPosition = new Vector3(0f, GameRoot.I.cfg.feel.seaLevel, 0f);
            dz.AddComponent<MeshFilter>().sharedMesh = DenizAgi(); Gercek.Ciz(dz, Gercek.Malzeme("deniz", "Deniz", "_Gok", "gok", "_Kopuk", "kopuk", "_Dalga", "dalga"));
            deniz = dz.transform;
            YagmurKur(w.pivot);
        }
        Transform deniz;

        static Mesh Kubbe()
        {
            const int a = 32, b = 16; Vector3[] v = new Vector3[(a + 1) * (b + 1)]; int[] t = new int[a * b * 6];
            for (int j = 0; j <= b; j++) for (int i = 0; i <= a; i++)
                { float u = i * Mathf.PI * 2f / a, w = (j / (float)b - 0.5f) * Mathf.PI; v[j * (a + 1) + i] = new Vector3(Mathf.Cos(w) * Mathf.Sin(u), Mathf.Sin(w), Mathf.Cos(w) * Mathf.Cos(u)); }
            for (int j = 0, k = 0; j < b; j++) for (int i = 0; i < a; i++, k += 6)
                { int o = j * (a + 1) + i; t[k] = o; t[k + 1] = o + 1; t[k + 2] = o + a + 1; t[k + 3] = o + 1; t[k + 4] = o + a + 2; t[k + 5] = o + a + 1; }
            Mesh m = new Mesh(); m.name = "Kubbe"; m.vertices = v; m.triangles = t; m.bounds = new Bounds(Vector3.zero, Vector3.one * 4f); return m;
        }

        /// <summary>Merkezde sik, uzakta seyrek halkalar.</summary>
        static Mesh DenizAgi()
        {
            const int a = 96, h = 64; Vector3[] v = new Vector3[a * h + 1]; List<int> t = new List<int>(a * h * 6);
            for (int j = 0; j < h; j++)
            {
                float k = (j + 1f) / h, r = 4f * k + 60f * k * k + 780f * Mathf.Pow(k, 7f);
                for (int i = 0; i < a; i++) { float u = (i + (j % 2) * 0.5f) * Mathf.PI * 2f / a; v[1 + j * a + i] = new Vector3(Mathf.Sin(u) * r, 0f, Mathf.Cos(u) * r); }
            }
            for (int i = 0; i < a; i++)
            {
                int n = (i + 1) % a; t.Add(0); t.Add(1 + i); t.Add(1 + n);
                for (int j = 0; j < h - 1; j++) { int p = 1 + j * a, q = p + a; t.Add(p + i); t.Add(q + i); t.Add(p + n); t.Add(p + n); t.Add(q + i); t.Add(q + n); }
            }
            Mesh m = new Mesh(); m.name = "DenizAgi"; m.vertices = v; m.triangles = t.ToArray(); m.bounds = new Bounds(Vector3.zero, new Vector3(1800f, 20f, 1800f)); return m;
        }

        void YagmurKur(Transform pivot)
        {
            int n = 420; System.Random r = new System.Random(7);
            Vector3[] v = new Vector3[n * 8]; Vector2[] u = new Vector2[n * 8]; Color[] c = new Color[n * 8]; int[] t = new int[n * 12];
            for (int i = 0; i < n; i++)
            {
                float a = (float)r.NextDouble() * 6.283f, d = 1.6f + 11f * (float)r.NextDouble(), y = (float)r.NextDouble() * Kutu;
                Vector3 p = new Vector3(Mathf.Sin(a) * d, y, Mathf.Cos(a) * d); float w = 0.004f + d * 0.0009f, h = 0.35f + 0.35f * (float)r.NextDouble();
                Color k = new Color(0.62f, 0.68f, 0.74f, 0.10f + 0.16f * (float)r.NextDouble());
                for (int q = 0; q < 2; q++)
                {
                    int o = i * 8 + q * 4; Vector3 s = q == 0 ? new Vector3(w, 0f, 0f) : new Vector3(0f, 0f, w), e = new Vector3(0.05f, h, 0.03f);
                    v[o] = p - s; v[o + 1] = p + s; v[o + 2] = p + s + e; v[o + 3] = p - s + e;
                    u[o] = new Vector2(0f, 0f); u[o + 1] = new Vector2(1f, 0f); u[o + 2] = new Vector2(1f, 1f); u[o + 3] = new Vector2(0f, 1f);
                    c[o] = c[o + 1] = c[o + 2] = c[o + 3] = k; int z = i * 12 + q * 6;
                    t[z] = o; t[z + 1] = o + 2; t[z + 2] = o + 1; t[z + 3] = o; t[z + 4] = o + 3; t[z + 5] = o + 2;
                }
            }
            Mesh m = new Mesh(); m.name = "Yagmur"; m.vertices = v; m.uv = u; m.colors = c; m.triangles = t; m.bounds = new Bounds(Vector3.zero, Vector3.one * 80f);
            yagmur = new GameObject("GercekYagmur").transform; yagmur.SetParent(pivot, false);
            for (int i = 0; i < 2; i++)
            {
                GameObject go = new GameObject("Katman"); go.transform.SetParent(yagmur, false); go.transform.localPosition = new Vector3(0f, i * Kutu, 0f);
                go.AddComponent<MeshFilter>().sharedMesh = m; Gercek.Ciz(go, Gercek.Isilti("cizgi", false));
            }
        }

        // Her bolumun havasi ayri: sabah grisi, kizil safak, gece, yesil firtina, zifiri, gun batimi
        static readonly Color[] Hava_ = { new Color(1f, 1f, 1f), new Color(1.16f, 1.0f, 0.86f), new Color(0.60f, 0.70f, 0.92f), new Color(0.84f, 1.0f, 0.90f), new Color(0.46f, 0.55f, 0.80f), new Color(1.30f, 0.90f, 0.70f) };
        public void Hava(int bolum) { Shader.SetGlobalVector(Ton, Hava_[Mathf.Clamp(bolum, 0, Hava_.Length - 1)]); }

        public void Goster(bool v)
        {
            gameObject.SetActive(v); gokDeniz.gameObject.SetActive(v); yagmur.gameObject.SetActive(v);
            if (v) { alev = 0f; LateUpdate(); }
        }

        void LateUpdate()
        {
            GameRoot g = GameRoot.I; if (g == null || g.cam == null) return;
            float dt = Time.deltaTime; zaman += dt; Transform c = g.cam.transform;
            alev = Mathf.MoveTowards(alev, 0f, dt * 26f);
            Shader.SetGlobalVector(Zaman, new Vector4(Mathf.Repeat(zaman, 3600f), 0f, 0f, 0f));
            Vector3 f = c.position + c.right * 0.12f - c.up * 0.1f + c.forward * 0.6f;
            Shader.SetGlobalVector(Fener, new Vector4(f.x, f.y, f.z, g.Cutscene ? 0f : 9f)); Shader.SetGlobalVector(FenerYon, c.forward);
            Shader.SetGlobalVector(Alev, new Vector4(alevYer.x, alevYer.y, alevYer.z, alev));
            Shader.SetGlobalVector(Sis, new Vector4(SisRengi.r, SisRengi.g, SisRengi.b, simsek * 0.35f));
            deniz.localPosition = new Vector3(0f, g.cfg.feel.seaLevel + g.world.SeaRise, 0f);
            kay = Mathf.Repeat(kay + 15f * dt, Kutu);
            Vector3 l = g.world.pivot.InverseTransformPoint(c.position); yagmur.localPosition = new Vector3(l.x, l.y - 5f - kay, l.z);
        }

        void OnDestroy() { if (I == this) I = null; }
    }
}
