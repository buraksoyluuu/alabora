using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>
    /// Oyuncunun askeri: omuz kamerasinda, helikopterde ve menude ayni govde, ayni kamuflaj, ayni silah.
    /// Bacaklar kosarken ust govde nisan alir; iki hareket kalcadan birlestirilir.
    /// </summary>
    public class OyuncuGovde
    {
        public readonly Transform kok; readonly HareketSeti set; readonly Transform[] kemik; readonly Vector3[] p, p2; readonly Quaternion[] q, q2; readonly Transform golge; readonly SkinnedMeshRenderer deri; Material mal; readonly string onek;
        SilahModel silah; int silahAnahtar = -1; float kos, nisan, comel, sal, geri; readonly List<GameObject> giysi = new List<GameObject>(); static Mesh silahsiz;
        const int Silah = 52, BacakIlk = 44; public SilahModel Elde { get { return silah; } }

        public OyuncuGovde(Transform ust, string onek, bool golgeli = true)
        {
            this.onek = onek; kok = new GameObject("Asker_" + onek).transform; kok.SetParent(ust, false); Oynatici o = Gercek.Govde("asker", "asker_anim", kok, Malzeme(0)); set = o.set; kemik = o.kemik; deri = kok.GetComponentInChildren<SkinnedMeshRenderer>(); deri.sharedMesh = Silahsiz(deri.sharedMesh);
            int n = set.kemik; p = new Vector3[n]; p2 = new Vector3[n]; q = new Quaternion[n]; q2 = new Quaternion[n];
            if (golgeli) { golge = Gercek.Dortgen("Golge", kok, "leke", false, new Color(0f, 0f, 0f, 0.62f)).transform; golge.localRotation = Quaternion.Euler(90f, 0f, 0f); golge.localScale = new Vector3(1.25f, 1.25f, 1f); golge.localPosition = new Vector3(0f, 0.02f, 0f); }
        }
        /// <summary>Askerin modeline islenmis tufek atilir; yerine secili silah takilir.</summary>
        static Mesh Silahsiz(Mesh m)
        {
            if (silahsiz != null) return silahsiz; BoneWeight[] w = m.boneWeights; int[] t = m.triangles; List<int> k = new List<int>(t.Length);
            for (int i = 0; i < t.Length; i += 3) if (w[t[i]].boneIndex0 != Silah) { k.Add(t[i]); k.Add(t[i + 1]); k.Add(t[i + 2]); }
            // Eller ayri parcadir: secilen eldiven yalniz onlara boyanir
            List<int> gv = new List<int>(k.Count), el = new List<int>(); for (int i = 0; i < k.Count; i += 3) { List<int> h = ElMi(w[k[i]].boneIndex0) && ElMi(w[k[i + 1]].boneIndex0) && ElMi(w[k[i + 2]].boneIndex0) ? el : gv; h.Add(k[i]); h.Add(k[i + 1]); h.Add(k[i + 2]); }
            silahsiz = Object.Instantiate(m); silahsiz.subMeshCount = 2; silahsiz.SetTriangles(gv, 0); silahsiz.SetTriangles(el, 1); silahsiz.name = "askerSilahsiz"; return silahsiz;
        }
        static bool ElMi(int b) { return b >= SolEl && b < SolEl + 16 || b >= SagEl && b < SagEl + 16; }
        const int SolEl = 9, SagEl = 28, SolKol = 7, SagKol = 26;
        Material Eldiven(int no)
        {
            GiysiTanim g = Cephane.Giysiler[no]; Material m = Gercek.Malzeme(onek + "el" + no, "Canli", "_Renk", "asker_renk", "_Normal", "asker_normal"); m.SetTexture("_Puruz", Texture2D.whiteTexture); m.SetVector("_Ayar", new Vector4(0.62f, 0.04f, 0.9f, 1f)); m.SetFloat("_Isi", 1f);
            m.SetColor("_Boya", g.desen < 0 ? new Color(0.8f, 0.8f, 0.8f) : new Color(3f, 3f, 3f)); SilahModel.Desen(m, g, 7f, 0.05f, 0.95f); if (g.desen >= 0) m.SetColor("_DesenRenk", g.renk * (g.no == 16 ? 3.2f : 1.5f)); return m;
        }
        /// <summary>Menude: silah gogsun onunde capraz, iki dirsek kirik. Her yandan duzgun gorunur.</summary>
        public bool rahat;
        void RahatPoz()
        {
            Vector3 y0 = p[Silah], y1 = new Vector3(0.115f, 1.175f, 0.185f) + new Vector3(0f, 0.004f * Mathf.Sin(sal * 1.6f), 0f); Quaternion d = Quaternion.Euler(24f, -44f, -6f) * Quaternion.Inverse(q[Silah]);
            KolKur(SolKol, d * (p[SolEl] - y0) + y1, new Vector3(-1f, -0.75f, -0.15f)); KolKur(SagKol, d * (p[SagEl] - y0) + y1, new Vector3(1f, -0.8f, -0.5f));
            for (int i = 0; i < p.Length; i++) { if (!ElMi(i) && i != Silah) continue; p[i] = d * (p[i] - y0) + y1; q[i] = d * q[i]; }
        }
        void KolKur(int b, Vector3 bilek, Vector3 dirsekYon)
        {
            Vector3 o = p[b], d0 = p[b + 1], a0 = p[b + 2]; float l1 = (d0 - o).magnitude, l2 = (a0 - d0).magnitude; Vector3 v = bilek - o; float m = Mathf.Clamp(v.magnitude, 0.1f, (l1 + l2) * 0.995f); v = v.normalized; bilek = o + v * m;
            float c = Mathf.Clamp((l1 * l1 + m * m - l2 * l2) / (2f * l1 * m), -1f, 1f); Vector3 dr = o + v * (l1 * c) + Vector3.ProjectOnPlane(dirsekYon, v).normalized * (l1 * Mathf.Sqrt(1f - c * c)); q[b] = Quaternion.FromToRotation(d0 - o, dr - o) * q[b]; q[b + 1] = Quaternion.FromToRotation(a0 - d0, bilek - dr) * q[b + 1]; p[b + 1] = dr;
        }
        Material Malzeme(int kam)
        {
            Material m = Gercek.Malzeme(onek + "biz" + kam, "Canli", "_Renk", "asker_renk", "_Normal", "asker_normal"); m.SetTexture("_Puruz", Texture2D.whiteTexture); m.SetVector("_Ayar", new Vector4(0.68f, 0.03f, 0.8f, 1f)); GiysiTanim g = Cephane.Giysiler[kam];
            m.SetColor("_Boya", g.desen < 0 ? g.renk : new Color(3.1f, 3f, 2.6f)); SilahModel.Desen(m, g, 5f, 0.012f, 0.92f); return m;
        }
        static Material parca; 

        /// <summary>Kamuflaj, kask ve yelegi giydirir. dene: sahip olunmayan parcayi onizler (-1 yok).</summary>
        public void Giydir(Envanter e, int dene = -1)
        {
            int[] g = { e.giyili[0], e.giyili[1], e.giyili[2] }; if (dene >= 0 && (int)Cephane.Giysiler[dene].tur < 3) g[(int)Cephane.Giysiler[dene].tur] = dene; mal = Malzeme(g[0]); int eld = dene >= 0 && Cephane.Giysiler[dene].tur == GiysiTur.Eldiven ? dene : e.giyili[3]; deri.sharedMaterials = new[] { mal, Eldiven(eld) };
            foreach (GameObject o in giysi) if (o != null) Object.Destroy(o); giysi.Clear(); parca = SilahModel.Kapla(onek + "giysi_parca", "parca", 0.5f, Cephane.Ilk(GiysiTur.Kaplama)); Material sac = SilahModel.Kapla(onek + "giysi_sac", "parca", 0.42f, Cephane.Ilk(GiysiTur.Kaplama)); GiysiTanim km = Cephane.Giysiler[g[0]]; if (km.desen >= 0) SilahModel.Desen(parca, km, 4f, 0.03f, 0.75f); else { parca.SetColor("_Boya", new Color(0.40f, 0.43f, 0.36f)); SilahModel.Desen(parca, km, 4f, 0.03f, 0f); }
            for (int i = 1; i < 3; i++)
            {
                string kod = Cephane.Giysiler[g[i]].kod; if (kod.EndsWith("_standart")) continue; int b = i == 1 ? 5 : 3; Matrix4x4 m = set.bind[b]; Transform t = Gercek.Koy(kod, kemik[b], i == 1 ? sac : parca).transform; t.localPosition = m.GetColumn(3); t.localRotation = m.rotation; giysi.Add(t.gameObject);
            }
        }
        public void SilahTak(int no, int[] eklenti, int kaplama)
        {
            int a = no * 397 + kaplama; for (int i = 0; i < 5; i++) a = a * 31 + eklenti[i] + 1; if (a == silahAnahtar) return; silahAnahtar = a; if (silah != null) silah.Sil(); silah = new SilahModel(kemik[Silah], no, eklenti, kaplama, onek, false);
        }
        public Vector3 Namlu { get { return silah != null ? silah.kok.TransformPoint(silah.namlu) : kok.position + Vector3.up * 1.4f; } }
        public void Geritep() { geri = 1f; }

        /// <summary>yon: govdeye gore yurume yonu (x sag, y ileri), hiz01: tam kosunun payi, egim: bakis asagi (+) derece.</summary>
        public void Tick(Vector2 yon, float hiz01, float egim, bool comelik, bool havada, float dt)
        {
            float k = 1f - Mathf.Exp(-10f * dt); nisan = Mathf.Lerp(nisan, hiz01 > 0.12f ? 1f : 0f, k); comel = Mathf.Lerp(comel, comelik ? 1f : 0f, k); geri = Mathf.MoveTowards(geri, 0f, dt * 9f); sal += dt;
            float ters = yon.y < -0.25f ? -1f : 1f; kos += dt * hiz01 * 5f / 3.77f * ters; float donus = Mathf.Atan2(yon.x * ters, Mathf.Abs(yon.y) + 0.001f) * Mathf.Rad2Deg * nisan * 0.75f;
            HareketSeti.Klip kl = set.klipler["kosu"], n = set.klipler["nisan"]; set.Poz(n, sal, p, q); set.Poz(kl, kos * 1f, p2, q2);
            // Bacaklar: duran pozdan kosuya; ust govde kalcanin yeni yerine tasinir
            Quaternion d = Quaternion.Euler(0f, donus, 0f); Vector3 h0 = p[0], h1 = Vector3.Lerp(p[0], p2[0], nisan) + Vector3.down * (0.36f * comel) + (havada ? Vector3.up * 0.04f : Vector3.zero);
            for (int i = BacakIlk; i < Silah; i++) { Vector3 b = Vector3.Lerp(p[i], p2[i], nisan); p[i] = d * (b - Vector3.Lerp(h0, p2[0], nisan)) + h1; q[i] = d * HareketSeti.Karis(q[i], q2[i], nisan); }
            if (comel > 0.01f || havada) Diz(havada ? 0.16f : 0f);
            Quaternion bel = Quaternion.Euler(Mathf.Clamp(egim, -45f, 45f) * 0.85f - 2.2f * geri + 5f * comel, 0f, 0f); Vector3 mer = h0 + Vector3.up * 0.16f, y1 = h1 + Vector3.up * 0.16f; float sek = Mathf.Sin(kos * kl.fps / kl.kare * Mathf.PI * 4f) * 0.012f * nisan;
            if (rahat) RahatPoz();
            for (int i = 0; i < p.Length; i++) { if (i >= BacakIlk && i < Silah) continue; bool kalca = i == 0; p[i] = kalca ? h1 : bel * (p[i] - mer) + y1 + new Vector3(0f, sek, -0.02f * geri); q[i] = (kalca ? d : bel) * q[i]; }
            for (int i = 0; i < p.Length; i++) { kemik[i].localPosition = p[i]; kemik[i].localRotation = q[i]; }
        }
        /// <summary>Comelirken ayak yerde kalir, diz one kirilir.</summary>
        void Diz(float ayak)
        {
            for (int s = 0; s < 2; s++) { int b = s == 0 ? 44 : 48; Vector3 a = p[b + 2]; a.y = Mathf.Max(0.1f + ayak, a.y); a.y = Mathf.Lerp(a.y, 0.1f + ayak, comel); if (comel > 0.01f) a += new Vector3(0f, 0f, (s == 0 ? 0.20f : -0.16f) * comel * (1f - nisan)); BacakKur(p, q, b, a, Vector3.forward); }
        }
        /// <summary>Iki kemikli ters kinematik: kalca sabit, ayak bilegi hedefe gider. Helikopterde oturus da bunu kullanir.</summary>
        public static void BacakKur(Vector3[] p, Quaternion[] q, int b, Vector3 ayak, Vector3 dizYon)
        {
            Vector3 k = p[b], d0 = p[b + 1], a0 = p[b + 2], u0 = p[b + 3]; float l1 = (d0 - k).magnitude, l2 = (a0 - d0).magnitude; Vector3 v = ayak - k; float m = Mathf.Clamp(v.magnitude, 0.08f, (l1 + l2) * 0.998f); v = v.normalized; ayak = k + v * m;
            float c = Mathf.Clamp((l1 * l1 + m * m - l2 * l2) / (2f * l1 * m), -1f, 1f), s = Mathf.Sqrt(1f - c * c); Vector3 yan = Vector3.ProjectOnPlane(dizYon, v); if (yan.sqrMagnitude < 1e-5f) yan = Vector3.ProjectOnPlane(Vector3.up, v); yan = yan.normalized; Vector3 diz = k + v * (l1 * c) + yan * (l1 * s);
            q[b] = Quaternion.FromToRotation(d0 - k, diz - k) * q[b]; q[b + 1] = Quaternion.FromToRotation(a0 - d0, ayak - diz) * q[b + 1]; p[b + 1] = diz; p[b + 2] = ayak; p[b + 3] = ayak + (u0 - a0);
        }
        public void Goster(bool v) { if (kok.gameObject.activeSelf != v) kok.gameObject.SetActive(v); }
        /// <summary>Helikopter sahnesi klipleri dogrudan oynatir; duz: oturunca ayaklar kabin tabanina basar.</summary>
        public void Klip(string ad, float zaman, float karis, string ad2, float zaman2, float ayakY)
        {
            set.Poz(set.klipler[ad], zaman, p, q); if (karis < 1f && ad2 != null) { set.Poz(set.klipler[ad2], zaman2, p2, q2); for (int i = 0; i < p.Length; i++) { p[i] = Vector3.Lerp(p2[i], p[i], karis); q[i] = HareketSeti.Karis(q2[i], q[i], karis); } }
            if (ayakY > -9f) for (int s = 0; s < 2; s++) { int b = s == 0 ? 44 : 48; Vector3 a = new Vector3(p[b].x * 1.35f, ayakY, p[b].z + 0.56f + 0.05f * s); BacakKur(p, q, b, Vector3.Lerp(p[b + 2], a, karis), new Vector3(0f, 1f, 0.6f)); }
            for (int i = 0; i < p.Length; i++) { kemik[i].localPosition = p[i]; kemik[i].localRotation = q[i]; }
        }
        public float AyakAlti { get { return Mathf.Min(kemik[46].position.y, kemik[50].position.y); } }
        public Vector3 Kemik(int i) { return kemik[i].position; }
        public void Sil() { if (silah != null) silah.Sil(); if (kok != null) Object.Destroy(kok.gameObject); }
    }
}
