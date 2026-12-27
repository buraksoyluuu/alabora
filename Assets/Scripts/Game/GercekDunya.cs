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
            // Gok ve deniz egimle birlikte yatar
            gokDeniz = new GameObject("GokDeniz").transform; gokDeniz.SetParent(w.pivot, false);
            GameObject gok = new GameObject("Gok"); gok.transform.SetParent(gokDeniz, false); gok.transform.localScale = Vector3.one * 900f;
            gok.AddComponent<MeshFilter>().sharedMesh = Kubbe(); gokR = Gercek.Ciz(gok, null);
            GameObject dz = new GameObject("Deniz"); dz.transform.SetParent(gokDeniz, false); dz.transform.localPosition = new Vector3(0f, GameRoot.I.cfg.feel.seaLevel, 0f);
            dz.AddComponent<MeshFilter>().sharedMesh = DenizAgi(); denizR = Gercek.Ciz(dz, null);
            deniz = dz.transform;
            YagmurKur(w.pivot); KarKur(w.pivot); Mekan(GameRoot.I.cfg.Bolum(GameRoot.I.MenuBolum).mekan);
        }

        void PlatformKur()
        {
            platform = new GameObject("Platform").transform; platform.SetParent(transform, false);
            Gercek.Koy("sabit", platform, Gercek.Malzeme("sabit", "Sabit", "_Renk", "sabit_renk", "_Puruz", "sabit_puruz", "_Isik", "sabit_isik"));
            Gercek.Koy("guverte", platform, Gercek.Malzeme("guverte", "Guverte", "_Renk", "guverte_renk", "_Puruz", "guverte_puruz", "_Isik", "guverte_isik", "_Desen", "desen", "_Dalga", "dalga"));

            List<float[]> l = Gercek.Satirlar("lamba");
            Vector4[] p = lambaP, y = lambaY, r = lambaR;
            for (int i = 0; i < 4 && i < l.Count; i++)
            {
                float[] f = l[i]; p[i] = new Vector4(f[0], f[1], f[2], 1f); y[i] = new Vector4(f[3], f[4], f[5], f[6]); r[i] = new Vector4(f[7], f[8], f[9], 0f);
                float m = Mathf.Max(f[7], Mathf.Max(f[8], f[9]));
                Color c = new Color(f[7] / m, Mathf.Sqrt(f[8] / m), Mathf.Sqrt(f[9] / m), 0.85f);
                GameObject g = Gercek.Dortgen("Lamba", platform, "isilti", true, c);
                g.transform.localPosition = p[i]; g.transform.localScale = Vector3.one * (i == 0 ? 6f : 3.2f); g.AddComponent<Parilti>(); lambaI.Add(g);
            }
            GameObject k = Gercek.Dortgen("Ikaz", platform, "isilti", true, new Color(1f, 0.12f, 0.06f, 1f));
            k.transform.localPosition = new Vector3(0.9f, 25.4f, 30f); k.transform.localScale = Vector3.one * 5f; k.AddComponent<Parilti>().yanip = 2.2f;
        }

        // ---------- Mekanlar: 0 firtinali platform, 1 ormanli koyda karaya oturmus gemi, 2 kutup isigi altinda buz kiran ----------

        readonly List<GameObject> lambaI = new List<GameObject>();
        Transform platform, ada, adaKiyi; MeshRenderer gokR, denizR; int mekan = -1; bool yagar = true; Color sisRenk = SisRengi;
        readonly Vector4[] lambaP = new Vector4[4], lambaY = new Vector4[4], lambaR = new Vector4[4];
        Transform buz, buzKiyi, kar; GameObject tipiKat; float karKay, tipiKay; readonly Vector4[] buzP = new Vector4[4], buzY = new Vector4[4], buzR = new Vector4[4];
        static int adaVar = -1, buzVar = -1; static int VarMi(string ad) { TextAsset t = Resources.Load<TextAsset>("Gercek/" + ad); if (t == null) return 0; Resources.UnloadAsset(t); return 1; }
        public static bool BuzVar { get { if (buzVar < 0) buzVar = VarMi("buz_sabit"); return buzVar == 1; } }
        /// <summary>KUZEY: buz tutmus guverte kaygandir.</summary>
        public bool Buzda { get { return mekan == 2; } }
        void BuzKur()
        {
            buz = new GameObject("Kuzey").transform; buz.SetParent(transform, false);
            Gercek.Koy("buz_sabit", buz, Gercek.Malzeme("buz_sabit", "Sabit", "_Renk", "buz_sabit_renk", "_Puruz", "buz_sabit_puruz", "_Isik", "buz_sabit_isik"));
            Gercek.Koy("buz_guverte", buz, Gercek.Malzeme("buz_guverte", "Guverte", "_Renk", "buz_guverte_renk", "_Puruz", "buz_guverte_puruz", "_Isik", "buz_guverte_isik", "_Desen", "desen", "_Dalga", "dalga"));
            LambaKur(Gercek.Satirlar("lamba", "buz_sahne"), buz, buzP, buzY, buzR, 2);
            // Buz kutleleri denizle birlikte yatar ve yukselir
            buzKiyi = new GameObject("Buzlar").transform; buzKiyi.SetParent(gokDeniz, false); Gercek.Koy("buz_kiyi", buzKiyi, Gercek.Malzeme("buz_kiyi", "Kiyi", "_Renk", "buz_kiyi_renk"));
        }
        void LambaKur(List<float[]> l, Transform kok, Vector4[] p, Vector4[] y, Vector4[] r, int buyuk)
        {
            for (int i = 0; i < 4 && i < l.Count; i++)
            {
                float[] f = l[i]; p[i] = new Vector4(f[0], f[1], f[2], 1f); y[i] = new Vector4(f[3], f[4], f[5], f[6]); r[i] = new Vector4(f[7], f[8], f[9], 0f); float m = Mathf.Max(f[7], Mathf.Max(f[8], f[9]));
                GameObject g = Gercek.Dortgen("Lamba", kok, "isilti", true, new Color(f[7] / m, Mathf.Sqrt(f[8] / m), Mathf.Sqrt(f[9] / m), 0.85f)); g.transform.localPosition = p[i]; g.transform.localScale = Vector3.one * (i < buyuk ? 5f : 3f); g.AddComponent<Parilti>(); lambaI.Add(g);
            }
        }
        /// <summary>Agir agir savrulan kar.</summary>
        static Mesh KarAgi(int n, float boy, float a0, float a1)
        {
            System.Random r = new System.Random(11); Vector3[] v = new Vector3[n * 4]; Vector2[] u = new Vector2[n * 4]; Color[] c = new Color[n * 4]; int[] t = new int[n * 6];
            for (int i = 0; i < n; i++)
            {
                float a = (float)r.NextDouble() * 6.283f, d = 1.4f + 10f * Mathf.Sqrt((float)r.NextDouble()), w = (0.010f + d * 0.0022f) * boy; Vector3 p = new Vector3(Mathf.Sin(a) * d, (float)r.NextDouble() * Kutu, Mathf.Cos(a) * d), s = new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a)) * w, e = Vector3.up * w;
                Color k = new Color(0.75f, 0.85f, 1f, a0 + a1 * (float)r.NextDouble()); int o = i * 4, z = i * 6; v[o] = p - s - e; v[o + 1] = p + s - e; v[o + 2] = p + s + e; v[o + 3] = p - s + e; u[o] = Vector2.zero; u[o + 1] = new Vector2(1f, 0f); u[o + 2] = Vector2.one; u[o + 3] = new Vector2(0f, 1f); c[o] = c[o + 1] = c[o + 2] = c[o + 3] = k;
                t[z] = o; t[z + 1] = o + 2; t[z + 2] = o + 1; t[z + 3] = o; t[z + 4] = o + 3; t[z + 5] = o + 2;
            }
            Mesh m = new Mesh(); m.name = "Kar"; m.vertices = v; m.uv = u; m.colors = c; m.triangles = t; m.bounds = new Bounds(Vector3.zero, Vector3.one * 80f); return m;
        }
        void KarKur(Transform pivot)
        {
            Mesh m = KarAgi(620, 1f, 0.22f, 0.30f), y = KarAgi(900, 1.9f, 0.50f, 0.45f); kar = new GameObject("Kar").transform; kar.SetParent(pivot, false);
            for (int i = 0; i < 2; i++) { GameObject go = new GameObject("Katman"); go.transform.SetParent(kar, false); go.transform.localPosition = new Vector3(0f, i * Kutu, 0f); go.AddComponent<MeshFilter>().sharedMesh = m; Gercek.Ciz(go, Gercek.Isilti("isilti", true)); }
            tipiKat = new GameObject("Tipi"); tipiKat.transform.SetParent(kar, false); for (int i = 0; i < 6; i++) { GameObject go = new GameObject("Katman"); go.transform.SetParent(tipiKat.transform, false); go.transform.localPosition = new Vector3(0f, i % 2 * Kutu, 0f); go.transform.localRotation = Quaternion.Euler(0f, 47f + i / 2 * 61f, 0f); go.transform.localScale = new Vector3(0.8f - i / 2 * 0.18f, 1f, 0.8f - i / 2 * 0.18f); go.AddComponent<MeshFilter>().sharedMesh = y; Gercek.Ciz(go, Gercek.Isilti("isilti", false)); } tipiKat.SetActive(false);
            kar.gameObject.SetActive(false);
        }
        public static bool AdaVar { get { if (adaVar < 0) adaVar = VarMi("ada_sabit"); return adaVar == 1; } }
        /// <summary>Gunesin geldigi yon (Unity): oyuncunun arka solundan, 44 derece yukaridan.</summary>
        static readonly Vector3 Gunes = new Vector3(-0.52f, 0.69f, -0.50f);

        void AdaKur()
        {
            ada = new GameObject("Ada").transform; ada.SetParent(transform, false);
            Gercek.Koy("ada_sabit", ada, Gercek.Malzeme("ada_sabit", "Sabit", "_Renk", "ada_sabit_renk", "_Puruz", "ada_sabit_puruz", "_Isik", "ada_sabit_isik"));
            Gercek.Koy("ada_guverte", ada, Gercek.Malzeme("ada_guverte", "Guverte", "_Renk", "ada_guverte_renk", "_Puruz", "ada_guverte_puruz", "_Isik", "ada_guverte_isik", "_Desen", "desen", "_Dalga", "dalga"));
            // Kiyi ve orman ufukla birlikte yatar
            adaKiyi = new GameObject("Kiyi").transform; adaKiyi.SetParent(gokDeniz, false);
            Gercek.Koy("ada_kiyi", adaKiyi, Gercek.Malzeme("ada_kiyi", "Kiyi", "_Renk", "ada_kiyi_renk", "_Ayrinti", "kaya_ayrinti")); Gercek.Koy("ada_kartlar", adaKiyi, Gercek.Malzeme("ada_kart", "Kart", "_Renk", "ada_kart"));
        }

        /// <summary>true: gezilen mekanlar bellekte kalir (yalniz emulator denemesi; orada doku acmak dakikalar surer).</summary>
        public static bool Tut;
        /// <summary>Mekan yeni kuruldu: ilk cizim ortu altinda yapilmali.</summary>
        public bool YeniYuklendi; public int MekanNo { get { return mekan; } }
        public bool Hazir(int m) { return m == 0 ? platform != null : m == 1 ? ada != null : buz != null; }
        /// <summary>Uc mekan birden 115 MB doku tutar: yalniz icinde olunan kalir.</summary>
        void Bosalt(int m)
        {
            if (!Hazir(m)) return; Transform k = m == 0 ? platform : m == 1 ? ada : buz, y = m == 1 ? adaKiyi : m == 2 ? buzKiyi : null;
            for (int i = lambaI.Count - 1; i >= 0; i--) if (lambaI[i].transform.IsChildOf(k)) lambaI.RemoveAt(i);
            k.gameObject.SetActive(false); Destroy(k.gameObject); if (y != null) { y.gameObject.SetActive(false); Destroy(y.gameObject); }
            if (m == 0) platform = null; else if (m == 1) ada = adaKiyi = null; else buz = buzKiyi = null;
            VarlikAt(m);
        }
        /// <summary>Mekanin ortak doku, malzeme ve aglari; o mekani kullanan nesne kalmamis olmali.</summary>
        public static void VarlikAt(int m)
        {
            string e = m == 0 ? "" : m == 1 ? "ada_" : "buz_", s = m == 0 ? "" : m == 1 ? "_ada" : "_buz";
            List<string> ml = new List<string> { e + "sabit", e + "guverte", "gok" + s, "deniz" + s }, al = new List<string> { e + "sabit", e + "guverte" }, dl = new List<string> { e + "sabit_renk", e + "sabit_puruz", e + "sabit_isik", e + "guverte_renk", e + "guverte_puruz", e + "guverte_isik", e + "gok" };
            if (m == 1) { ml.Add("ada_kiyi"); ml.Add("ada_kart"); al.Add("ada_kiyi"); al.Add("ada_kartlar"); dl.Add("ada_kiyi_renk"); dl.Add("ada_kart"); } if (m == 2) { ml.Add("buz_kiyi"); al.Add("buz_kiyi"); dl.Add("buz_kiyi_renk"); }
            Gercek.Birak(ml.ToArray(), al.ToArray(), dl.ToArray());
        }

        public void Mekan(int m)
        {
            if (m == 1 && !AdaVar || m == 2 && !BuzVar) m = 0;
            if (m == mekan) return; mekan = m; bool a = m == 1; bool b = m == 2;
            if (!Tut) for (int i = 0; i < 3; i++) if (i != m) Bosalt(i);
            if (m == 0 && platform == null) { PlatformKur(); YeniYuklendi = true; } if (a && ada == null) { AdaKur(); YeniYuklendi = true; } if (b && buz == null) { BuzKur(); YeniYuklendi = true; }
            if (platform != null) platform.gameObject.SetActive(m == 0); if (buz != null) { buz.gameObject.SetActive(b); buzKiyi.gameObject.SetActive(b); } kar.gameObject.SetActive(b && gameObject.activeSelf); if (ada != null) { ada.gameObject.SetActive(a); adaKiyi.gameObject.SetActive(a); }
            Shader.SetGlobalTexture("_AlOrtam", Gercek.Doku(b ? "buz_ortam" : a ? "ada_ortam" : "ortam"));
            gokR.sharedMaterial = b ? Gercek.Malzeme("gok_buz", "Gok", "_Gok", "buz_gok") : a ? Gercek.Malzeme("gok_ada", "Gok", "_Gok", "ada_gok") : Gercek.Malzeme("gok", "Gok", "_Gok", "gok");
            denizR.sharedMaterial = b ? Gercek.Malzeme("deniz_buz", "Deniz", "_Gok", "buz_gok", "_Kopuk", "kopuk", "_Dalga", "dalga") : a ? Gercek.Malzeme("deniz_ada", "Deniz", "_Gok", "ada_gok", "_Kopuk", "kopuk", "_Dalga", "dalga") : Gercek.Malzeme("deniz", "Deniz", "_Gok", "gok", "_Kopuk", "kopuk", "_Dalga", "dalga");
            sisRenk = b ? Color.Lerp(new Color(0.055f, 0.075f, 0.105f), new Color(0.20f, 0.245f, 0.29f), tipi) : a ? new Color(0.42f, 0.56f, 0.68f) : SisRengi;
            IsikKur(m);
        }
        /// <summary>Vitrin cizimi genel isiklari degistirir; bu, sahneninkileri geri koyar.</summary>
        public void IsikYenile() { IsikKur(mekan); Shader.SetGlobalVector(Ton, hava * Mathf.Lerp(1f, 0.30f, karartN)); LateUpdate(); }
        /// <summary>Kar firtinasi: 0 acik hava, 1 on bes metre gorus.</summary>
        float tipi; public float Tipi { get { return mekan == 2 ? tipi : 0f; } }
        void IsikKur(int mk)
        {
            bool a = mk == 1, b = mk == 2; Vector4[] p = b ? buzP : lambaP, y = b ? buzY : lambaY, r = b ? buzR : lambaR;
            if (a)
            {
                p = new Vector4[4]; y = new Vector4[4]; r = new Vector4[4]; Vector3 g = Gunes.normalized;
                for (int i = 0; i < 4; i++) { p[i] = new Vector4(0f, 500f, 0f, 1f); y[i] = new Vector4(0f, -1f, 0f, 0.9f); r[i] = Vector4.zero; }
                p[0] = new Vector4(g.x * 1000f, g.y * 1000f, g.z * 1000f, 1f); y[0] = new Vector4(-g.x, -g.y, -g.z, 0.5f); r[0] = new Vector4(1.65e6f, 1.48e6f, 1.22e6f, 0f);
            }
            Shader.SetGlobalVectorArray("_AlLamba", p); Shader.SetGlobalVectorArray("_AlLambaYon", y); Shader.SetGlobalVectorArray("_AlLambaRenk", r);
            Shader.SetGlobalVector("_AlGok", a ? new Vector4(1.5f, 1.75f, 2.0f, 0.24f) : b ? new Vector4(0.9f, 1.05f, 1.15f, Mathf.Lerp(0.30f, 5.5f, tipi)) : new Vector4(1f, 1f, 1f, 0.66f)); Shader.SetGlobalVector("_AlYer", a ? new Vector4(3.4f, 3.0f, 2.8f, 0f) : b ? new Vector4(1.1f, 1.15f, 1.25f, 0f) : Vector4.one);
            Shader.SetGlobalVector("_AlDeniz", a ? new Vector4(0.012f, 0.115f, 0.125f, 0.42f) : b ? new Vector4(0.004f, 0.016f, 0.024f, 0.55f) : new Vector4(0.008f, 0.026f, 0.032f, 1f));
            Shader.SetGlobalVector("_AlDenizTepe", a ? new Vector4(0.02f, 0.16f, 0.14f, 0.45f) : b ? new Vector4(0.008f, 0.036f, 0.046f, 0.6f) : new Vector4(0.01f, 0.05f, 0.05f, 1f));
            Shader.SetGlobalVector("_AlKopukRenk", a ? new Vector4(0.72f, 0.78f, 0.78f, 0.10f) : b ? new Vector4(0.22f, 0.27f, 0.32f, Mathf.Lerp(0.12f, 0.93f, tipi)) : new Vector4(0.34f, 0.39f, 0.42f, 0.55f));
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
        static readonly Color[] Hava_ = { new Color(1f, 1f, 1f), new Color(1.16f, 1.0f, 0.86f), new Color(0.60f, 0.70f, 0.92f), new Color(0.84f, 1.0f, 0.90f), new Color(0.46f, 0.55f, 0.80f), new Color(1.30f, 0.90f, 0.70f),
            // Ada: sabah, ogle, ikindi, muson, aksamustu, gun batimi
            new Color(1f, 0.98f, 0.94f), new Color(1.06f, 1.02f, 0.96f), new Color(1.12f, 0.95f, 0.76f), new Color(0.44f, 0.54f, 0.60f), new Color(0.36f, 0.43f, 0.66f), new Color(1.22f, 0.76f, 0.48f), new Color(1.10f, 0.86f, 0.62f),
            // Kuzey: berrak gece, yesil isik, safak
            new Color(1.12f, 1.12f, 1.12f), new Color(0.88f, 1.12f, 1.02f), new Color(1.22f, 1.02f, 0.94f) };
        /// <summary>Isiklar kesilince 1'e gider: sahne kararir, el feneri guclenir.</summary>
        public float karart; float karartN; public float Karanlik { get { return karartN; } } Color hava = Color.white, havaHedef = Color.white;
        /// <summary>Kariyer kademesi: hava yavasca degisir.</summary>
        public void Gecis(int ton, bool yagmurlu, bool karanlik) { havaHedef = Hava_[Mathf.Clamp(ton, 0, Hava_.Length - 1)]; if (yagmurlu != yagar) Yagmur(yagmurlu); karart = karanlik ? 1f : 0f; }
        public void Hava(int bolum)
        {
            LevelCfg c = GameRoot.I.cfg.Bolum(bolum); if (tipi != c.tipi) { tipi = c.tipi; tipiKat.SetActive(tipi > 0f); mekan = mekan == 2 || c.mekan == 2 ? -1 : mekan; } Mekan(c.mekan); Yagmur(c.yagmur);
            karart = c.gece ? 1f : 0f; karartN = 0f; hava = havaHedef = Hava_[Mathf.Clamp(c.hava >= 0 ? c.hava : bolum, 0, Hava_.Length - 1)]; Shader.SetGlobalVector(Ton, hava);
        }

        public bool Yagiyor { get { return yagar; } }
        public bool AdaDa { get { return mekan == 1; } }
        void Yagmur(bool v) { yagar = v; yagmur.gameObject.SetActive(v && gameObject.activeSelf); }

        public void Goster(bool v)
        {
            gameObject.SetActive(v); gokDeniz.gameObject.SetActive(v); kar.gameObject.SetActive(v && mekan == 2); yagmur.gameObject.SetActive(v && yagar);
            if (v) { alev = 0f; LateUpdate(); }
        }

        void LateUpdate()
        {
            GameRoot g = GameRoot.I; if (g == null || g.cam == null) return;
            float dt = Time.deltaTime; zaman += dt;
            if (hava != havaHedef) { Vector4 hv = Vector4.MoveTowards(hava, havaHedef, dt * 0.25f); hava = new Color(hv.x, hv.y, hv.z, hv.w); Shader.SetGlobalVector(Ton, hava * Mathf.Lerp(1f, 0.30f, karartN)); }
            if (karartN != karart) { karartN = Mathf.MoveTowards(karartN, karart, dt * (karart > karartN ? 5f : 0.8f)); Shader.SetGlobalVector(Ton, hava * Mathf.Lerp(1f, 0.30f, karartN)); for (int i = 0; i < lambaI.Count; i++) lambaI[i].SetActive(karartN < 0.5f); }
            Transform c = g.cam.transform;
            alev = Mathf.MoveTowards(alev, 0f, dt * 26f);
            Shader.SetGlobalVector(Zaman, new Vector4(Mathf.Repeat(zaman, 3600f), 0f, 0f, 0f));
            Vector3 f = c.position + c.right * 0.12f - c.up * 0.1f + c.forward * 0.6f;
            Shader.SetGlobalVector(Fener, new Vector4(f.x, f.y, f.z, g.Cutscene || (mekan == 1 && !yagar && hava.g > 0.6f) ? 0f : 9f + 34f * karartN)); Shader.SetGlobalVector(FenerYon, c.forward);
            Shader.SetGlobalVector(Alev, new Vector4(alevYer.x, alevYer.y, alevYer.z, alev));
            Shader.SetGlobalVector(Sis, new Vector4(sisRenk.r, sisRenk.g, sisRenk.b, yagar ? simsek * 0.35f : 0f));
            deniz.localPosition = new Vector3(0f, g.cfg.feel.seaLevel + g.world.SeaRise, 0f);
            if (buzKiyi != null) buzKiyi.localPosition = new Vector3(0f, g.world.SeaRise, 0f); kay = Mathf.Repeat(kay + 15f * dt, Kutu); karKay = Mathf.Repeat(karKay + (1.5f + 5f * tipi) * dt, Kutu); tipiKay = Mathf.Repeat(tipiKay + 7f * tipi * dt, 6f);
            Vector3 l = g.world.pivot.InverseTransformPoint(c.position); yagmur.localPosition = new Vector3(l.x, l.y - 5f - kay, l.z); if (mekan == 2) kar.localPosition = new Vector3(l.x + tipiKay - 3f * tipi + 0.5f * Mathf.Sin(zaman * 0.7f), l.y - 5f - karKay, l.z + 0.4f * Mathf.Cos(zaman * 0.5f));
        }

        void OnDestroy() { if (I == this) I = null; }
    }
}
