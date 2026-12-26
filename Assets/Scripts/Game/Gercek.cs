using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Alabora
{
    /// <summary>Kemik hareketleri: her karede her kemigin govde uzayindaki konumu ve donusu.</summary>
    public class HareketSeti
    {
        public class Klip { public string ad; public int kare; public float fps; public bool dongu; public float[] v; public float Sure { get { return kare / fps; } } }
        public int kemik;
        public Matrix4x4[] bind;
        public readonly Dictionary<string, Klip> klipler = new Dictionary<string, Klip>();

        public static HareketSeti Oku(byte[] b)
        {
            HareketSeti s = new HareketSeti(); int o = 4;
            s.kemik = BitConverter.ToInt32(b, o); int n = BitConverter.ToInt32(b, o + 4); o += 8;
            s.bind = new Matrix4x4[s.kemik];
            for (int i = 0; i < s.kemik; i++)
            {
                Matrix4x4 m = Matrix4x4.identity;
                for (int r = 0; r < 3; r++) for (int c = 0; c < 4; c++) { m[r, c] = BitConverter.ToSingle(b, o); o += 4; }
                s.bind[i] = m;
            }
            for (int i = 0; i < n; i++)
            {
                Klip k = new Klip(); int len = BitConverter.ToInt32(b, o); o += 4;
                k.ad = Encoding.ASCII.GetString(b, o, len); o += len;
                k.kare = BitConverter.ToInt32(b, o); k.fps = BitConverter.ToSingle(b, o + 4); k.dongu = BitConverter.ToInt32(b, o + 8) != 0; o += 12;
                k.v = new float[k.kare * s.kemik * 7];
                Buffer.BlockCopy(b, o, k.v, 0, k.v.Length * 4); o += k.v.Length * 4;
                s.klipler[k.ad] = k;
            }
            return s;
        }

        /// <summary>Klibin t. saniyesindeki pozu yazar.</summary>
        public void Poz(Klip k, float t, Vector3[] p, Quaternion[] q)
        {
            float f = t * k.fps; int a, b;
            if (k.dongu) { f = Mathf.Repeat(f, k.kare); a = Mathf.Min((int)f, k.kare - 1); b = (a + 1) % k.kare; }
            else { f = Mathf.Clamp(f, 0f, k.kare - 1); a = (int)f; b = Mathf.Min(a + 1, k.kare - 1); }
            float w = f - a; int ia = a * kemik * 7, ib = b * kemik * 7;
            for (int i = 0; i < kemik; i++, ia += 7, ib += 7)
            {
                p[i] = new Vector3(k.v[ia] + (k.v[ib] - k.v[ia]) * w, k.v[ia + 1] + (k.v[ib + 1] - k.v[ia + 1]) * w, k.v[ia + 2] + (k.v[ib + 2] - k.v[ia + 2]) * w);
                q[i] = Karis(new Quaternion(k.v[ia + 3], k.v[ia + 4], k.v[ia + 5], k.v[ia + 6]), new Quaternion(k.v[ib + 3], k.v[ib + 4], k.v[ib + 5], k.v[ib + 6]), w);
            }
        }

        public static Quaternion Karis(Quaternion a, Quaternion b, float w)
        {
            float s = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w < 0f ? -w : w, u = 1f - w;
            float x = a.x * u + b.x * s, y = a.y * u + b.y * s, z = a.z * u + b.z * s, d = a.w * u + b.w * s;
            float l = 1f / Mathf.Max(1e-6f, Mathf.Sqrt(x * x + y * y + z * z + d * d));
            return new Quaternion(x * l, y * l, z * l, d * l);
        }
    }

    /// <summary>Bir govdenin kemiklerini surer; klipler arasi gecisi yumusatir.</summary>
    public class Oynatici
    {
        public readonly HareketSeti set;
        public readonly Transform kok;
        public readonly Transform[] kemik;
        readonly Vector3[] p, p2; readonly Quaternion[] q, q2;
        HareketSeti.Klip simdi; public float zaman; float birik; bool atla; float gecis = 1f, gecisSure = 0.15f;

        public Oynatici(HareketSeti s, Transform root)
        {
            set = s; kok = root; int n = s.kemik;
            kemik = new Transform[n]; p = new Vector3[n]; p2 = new Vector3[n]; q = new Quaternion[n]; q2 = new Quaternion[n];
            for (int i = 0; i < n; i++) { Transform t = new GameObject("K" + i).transform; t.SetParent(root, false); kemik[i] = t; }
        }

        public string Ad { get { return simdi == null ? "" : simdi.ad; } }

        public void Gec(string ad, float sure, bool bastan)
        {
            if (simdi != null && simdi.ad == ad && !bastan) return;
            for (int i = 0; i < p.Length; i++) { p2[i] = p[i]; q2[i] = q[i]; }   // eldeki pozdan karis
            gecis = simdi == null || sure <= 0f ? 1f : 0f; gecisSure = Mathf.Max(0.01f, sure);
            simdi = set.klipler[ad]; zaman = birik = 0f;
        }

        public void Ilerle(float dt, float hiz)
        {
            if (simdi == null) return;
            if (Kalite.Hafif && gecis >= 1f && GameRoot.I != null && (kok.position - GameRoot.I.cam.transform.position).sqrMagnitude > 256f) { if (atla = !atla) { birik += dt * hiz; return; } }
            zaman += dt * hiz + birik; birik = 0f; if (gecis < 1f) gecis = Mathf.Min(1f, gecis + dt / gecisSure);
            set.Poz(simdi, zaman, p, q);
            if (gecis < 1f)
            {
                float w = gecis * gecis * (3f - 2f * gecis);
                for (int i = 0; i < p.Length; i++) { p[i] = Vector3.Lerp(p2[i], p[i], w); q[i] = HareketSeti.Karis(q2[i], q[i], w); }
            }
            for (int i = 0; i < p.Length; i++) { kemik[i].localPosition = p[i]; kemik[i].localRotation = q[i]; }
        }
    }

    /// <summary>Gercekci gorunumun hazir varliklari (Resources/Gercek). Eksikse oyun eski sade gorunumle calisir.</summary>
    public static class Gercek
    {
        const string Kok = "Gercek/";
        static int var = -1;
        static readonly Dictionary<string, Mesh> ag = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, HareketSeti> hareket = new Dictionary<string, HareketSeti>();
        static readonly Dictionary<string, Material> malzeme = new Dictionary<string, Material>();
        static readonly Dictionary<int, Material> duz = new Dictionary<int, Material>();
        static Mesh dortgen;

        public static bool Var
        {
            get
            {
                if (var < 0) var = Resources.Load<TextAsset>(Kok + "sabit") != null && Resources.Load<Shader>(Kok + "Golge/Sabit") != null ? 1 : 0;
                return var == 1;
            }
        }

        public static Texture2D Doku(string ad) { return Resources.Load<Texture2D>(Kok + ad); }

        public static Mesh Ag(string ad)
        {
            Mesh m;
            if (ag.TryGetValue(ad, out m) && m != null) return m;
            TextAsset ta = Resources.Load<TextAsset>(Kok + ad); byte[] b = ta.bytes; Resources.UnloadAsset(ta);   // ham veri bellekte kalmasin
            int nv = BitConverter.ToInt32(b, 4), ni = BitConverter.ToInt32(b, 8), deri = BitConverter.ToInt32(b, 12), o = 16;
            float[] f = new float[nv * 8]; Buffer.BlockCopy(b, o, f, 0, nv * 32); o += nv * 32;
            Vector3[] v = new Vector3[nv], n = new Vector3[nv]; Vector2[] u = new Vector2[nv];
            for (int i = 0; i < nv; i++)
            {
                v[i] = new Vector3(f[i * 3], f[i * 3 + 1], f[i * 3 + 2]); int k = nv * 3 + i * 3;
                n[i] = new Vector3(f[k], f[k + 1], f[k + 2]); k = nv * 6 + i * 2; u[i] = new Vector2(f[k], f[k + 1]);
            }
            m = new Mesh(); m.name = ad;
            m.indexFormat = nv > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            m.vertices = v; m.normals = n; m.uv = u;
            if (deri == 1)
            {
                BoneWeight[] w = new BoneWeight[nv]; float[] a = new float[nv * 4]; Buffer.BlockCopy(b, o + nv * 4, a, 0, nv * 16);
                for (int i = 0; i < nv; i++)
                {
                    BoneWeight q = new BoneWeight(); int k = o + i * 4, j = i * 4;
                    q.boneIndex0 = b[k]; q.boneIndex1 = b[k + 1]; q.boneIndex2 = b[k + 2]; q.boneIndex3 = b[k + 3];
                    q.weight0 = a[j]; q.weight1 = a[j + 1]; q.weight2 = a[j + 2]; q.weight3 = a[j + 3]; w[i] = q;
                }
                m.boneWeights = w; o += nv * 20;
            }
            int[] t = new int[ni]; Buffer.BlockCopy(b, o, t, 0, ni * 4);
            m.triangles = t; m.RecalculateBounds();
            ag[ad] = m; return m;
        }

        /// <summary>Artik cizilmeyen mekanin malzeme, ag ve dokularini bellekten atar.</summary>
        public static void Birak(string[] malzemeler, string[] aglar, string[] dokular)
        {
            foreach (string s in malzemeler) { Material m; if (malzeme.TryGetValue(s, out m)) { malzeme.Remove(s); if (m != null) UnityEngine.Object.Destroy(m); } }
            foreach (string s in aglar) { Mesh m; if (ag.TryGetValue(s, out m)) { ag.Remove(s); if (m != null) UnityEngine.Object.Destroy(m); } }
            foreach (string s in dokular) { Texture2D t = Doku(s); if (t != null) Resources.UnloadAsset(t); }
        }

        public static HareketSeti Hareket(string ad)
        {
            HareketSeti h;
            if (!hareket.TryGetValue(ad, out h)) { TextAsset ta = Resources.Load<TextAsset>(Kok + ad); h = HareketSeti.Oku(ta.bytes); Resources.UnloadAsset(ta); hareket[ad] = h; }
            return h;
        }

        public static Material Malzeme(string anahtar, string golge, params string[] dokular)
        {
            Material m;
            if (malzeme.TryGetValue(anahtar, out m) && m != null) return m;
            m = new Material(Resources.Load<Shader>(Kok + "Golge/" + golge)); m.name = anahtar;
            for (int i = 0; i + 1 < dokular.Length; i += 2) m.SetTexture(dokular[i], Doku(dokular[i + 1]));
            malzeme[anahtar] = m; return m;
        }

        public static Material Asker(int tur)
        {
            Material m = Malzeme("asker" + tur, "Canli", "_Renk", "asker_renk", "_Normal", "asker_normal");
            m.SetFloat("_Isi", 1f); m.SetTexture("_Puruz", Texture2D.whiteTexture);
            m.SetVector("_Ayar", new Vector4(0.68f, 0.03f, 0.8f, 1f));
            Color[] boya = { new Color(3.4f, 2.3f, 1.4f), new Color(2.1f, 2.2f, 2.5f), new Color(1.6f, 1.6f, 1.7f), new Color(3.0f, 2.3f, 1.85f), new Color(1.5f, 2.3f, 1.2f), new Color(1.25f, 1.3f, 1.55f), new Color(3.9f, 2.9f, 0.7f) };
            m.SetColor("_Boya", boya[tur]);
            return m;
        }

        /// <summary>Kodla kurulan sekiller de ayni isikta gorunsun.</summary>
        public static Material Duz(Color c, bool parlak)
        {
            Color32 k = c; int key = (k.r << 24) | (k.g << 16) | (k.b << 8) | (parlak ? 1 : 0);
            Material m;
            if (duz.TryGetValue(key, out m) && m != null) return m;
            m = new Material(Resources.Load<Shader>(Kok + "Golge/Canli"));
            m.SetTexture("_Renk", Texture2D.whiteTexture); m.SetTexture("_Puruz", Texture2D.whiteTexture);
            m.SetTexture("_Normal", Doku("duz_normal"));
            m.SetVector("_Ayar", new Vector4(parlak ? 0.3f : 0.6f, 0.05f, 1f, 1f));
            Color d = c * 0.45f; d.a = 1f; m.SetColor("_Boya", d.linear);
            duz[key] = m; return m;
        }

        public static Material Isilti(string doku, bool ek)
        {
            Material m = Malzeme("isilti_" + doku + ek, "Isilti", "_Doku", doku); m.SetFloat("_Ek", ek ? 1f : 0f); return m;
        }

        /// <summary>Renkli dortgen: parilti, golge, sicrama.</summary>
        public static GameObject Dortgen(string ad, Transform ust, string doku, bool ek, Color c, float uv0 = 0f, float uv1 = 1f)
        {
            GameObject go = new GameObject(ad); go.transform.SetParent(ust, false);
            Mesh m = new Mesh();
            m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f) };
            m.uv = new[] { new Vector2(uv0, 0f), new Vector2(uv1, 0f), new Vector2(uv1, 1f), new Vector2(uv0, 1f) };
            m.colors = new[] { c, c, c, c }; m.triangles = new[] { 0, 2, 1, 0, 3, 2 }; m.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = m; Ciz(go, Isilti(doku, ek));
            return go;
        }

        public static MeshRenderer Ciz(GameObject go, Material m)
        {
            MeshRenderer r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return r;
        }

        public static GameObject Koy(string agAd, Transform ust, Material m)
        {
            GameObject go = new GameObject(agAd); go.transform.SetParent(ust, false);
            go.AddComponent<MeshFilter>().sharedMesh = Ag(agAd); Ciz(go, m); return go;
        }

        public static Oynatici Govde(string agAd, string hareketAd, Transform ust, Material m)
        {
            Transform kok = new GameObject(agAd).transform; kok.SetParent(ust, false);
            HareketSeti h = Hareket(hareketAd); Oynatici o = new Oynatici(h, kok);
            Mesh mesh = Ag(agAd); mesh.bindposes = h.bind;
            SkinnedMeshRenderer r = kok.gameObject.AddComponent<SkinnedMeshRenderer>();
            r.sharedMesh = mesh; r.bones = o.kemik; r.rootBone = kok; r.sharedMaterial = m;
            r.localBounds = new Bounds(new Vector3(0f, 0.9f, 0f), new Vector3(4f, 4f, 4f));
            r.quality = Kalite.Deri; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return o;
        }

        /// <summary>sahne.txt: "kutu x y z gx gy gz" ve "lamba px py pz dx dy dz kos r g b" satirlari.</summary>
        public static List<float[]> Satirlar(string tur, string dosya = "sahne")
        {
            List<float[]> l = new List<float[]>();
            foreach (string s in Resources.Load<TextAsset>(Kok + dosya).text.Split('\n'))
            {
                string[] p = s.Trim().Split(' ');
                if (p[0] != tur) continue;
                float[] f = new float[p.Length - 1];
                for (int i = 1; i < p.Length; i++) f[i - 1] = float.Parse(p[i], CultureInfo.InvariantCulture);
                l.Add(f);
            }
            return l;
        }
    }

    /// <summary>Hep kameraya donuk isik parlamasi.</summary>
    public class Parilti : MonoBehaviour
    {
        public float yanip; Vector3 olcek; bool hazir;
        void LateUpdate()
        {
            GameRoot g = GameRoot.I; if (g == null || g.cam == null) return;
            if (!hazir) { olcek = transform.localScale; hazir = true; }
            transform.rotation = g.cam.transform.rotation;
            if (yanip > 0f) transform.localScale = olcek * (Mathf.Repeat(Time.time, yanip) < yanip * 0.35f ? 1f : 0.05f);
        }
    }
}
