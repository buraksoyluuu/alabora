using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>Birinci sahis silah goruntusunun ortak yuzu.</summary>
    public abstract class SilahView
    {
        public abstract Vector3 Muzzle { get; }
        public abstract Vector3 Eject { get; }
        public abstract void SetVisible(bool v);
        public abstract void Reset(int weapon);
        public abstract void Swap(int i);
        public abstract void Fire();
        /// <summary>Bakis donusu (derece/sn): silah donusu hafif gecikmeyle izler.</summary>
        public virtual void Bak(Vector2 hiz, float dt) { }
        public abstract void Tick(WeaponModel w, float speed01, bool sway, bool aim, float dt);
        /// <summary>Kameranin istenen dikey gorus acisi; 0 ise degistirme.</summary>
        public virtual float Fov { get { return 0f; } }
        /// <summary>Oyuncunun taktigi silah, eklenti ve kaplamalar.</summary>
        public virtual void Kur(SilahDurum[] d, Envanter e) { }
        /// <summary>Yuvadaki silahin gorunen modeli (yoksa null).</summary>
        public virtual SilahModel Model(int yuva) { return null; }
        /// <summary>Tam ekran durbun payi (0-1): Mizrak ve 4x durbunde silah gizlenir, durbun halkasi cizilir.</summary>
        public virtual float TamDurbun { get { return 0f; } }
    }

    /// <summary>Gercekci kollar ve tufek: hazir hareketler + nisan alma gecisi + geri tepme.</summary>
    public class TufekView : SilahView
    {
        readonly Transform cam, kok; readonly Oynatici o; readonly SilahModel[] silahlar = new SilahModel[5]; SilahDurum[] durum; public override SilahModel Model(int i) { return silahlar[i]; }    // 0 tabanca, 1 pompali, 2 tufek, 3 hafif
        readonly GameObject[] alev = new GameObject[4];
        readonly List<Material> mats = new List<Material>(); Material kolM; readonly int nSilah, nSarjor; Vector3 sarjorBag; Quaternion sarjorBagQ;
        float nisan, yakin, tep, salin, yuru, alevT, kalk = 1f, birak; bool pompa, dolar; int silah; Vector2 gec;
        const float NormalFov = 46f, KolFov = 38.5f; float nisanFov = 24f;
        // Silaha gore: nisanda kol gorus acisi, goze yukseltme, ileri/geri, namlu ucu
        static readonly float[] KolNisan = { 38.5f, 30f, 25f, 30f, 30f }, Yukari = { 0.060f, 0.052f, 0.037f, 0.052f, 0.05f }, Ileri = { 0.12f, 0f, -0.03f, -0.05f, 0f }, Namlu = { 0.17f, 0.62f, 0.62f, 0.52f, 0.62f };
        const int SolKemik = 25;   // iskelette ilk 25 kemik sol kol

        public TufekView(Transform camera)
        {
            cam = camera; kok = new GameObject("Kollar").transform; kok.SetParent(cam, false);
            Material kol = Gercek.Malzeme("kol", "Canli", "_Renk", "kol_renk", "_Normal", "kol_normal", "_Puruz", "kol_puruz");
            kol.SetColor("_Boya", new Color(1.1f, 1.1f, 1.1f)); kolM = kol;
            o = Gercek.Govde("kol", "kol_anim", kok, kol);
            nSilah = o.set.kemik - 2; nSarjor = o.set.kemik - 1;
            for (int i = 0; i < 4; i++)
            {
                alev[i] = Gercek.Dortgen("Alev", cam, "alev", true, new Color(1f, 1f, 1f, 1f), i * 0.25f, i * 0.25f + 0.25f);
                alev[i].SetActive(false);
            }
            kolR = kok.GetComponentInChildren<SkinnedMeshRenderer>(); if (kolR != null) { ikiKol = ElAyir(kolR.sharedMesh); tekKol = SolsuzKol(ikiKol); kolR.sharedMesh = ikiKol; kolR.sharedMaterials = new[] { kol, kol }; }
            o.Gec("bos", 0f, true); o.Ilerle(0f, 1f);
            sarjorBag = Quaternion.Inverse(o.kemik[nSilah].localRotation) * (o.kemik[nSarjor].localPosition - o.kemik[nSilah].localPosition);
            sarjorBagQ = Quaternion.Inverse(o.kemik[nSarjor].localRotation) * o.kemik[nSilah].localRotation;
        }

        readonly SkinnedMeshRenderer kolR; readonly Mesh ikiKol, tekKol;
        static Mesh SolsuzKol(Mesh m)
        {
            Mesh y = Object.Instantiate(m); BoneWeight[] w = m.boneWeights; 
            for (int a = 0; a < m.subMeshCount; a++)
            {
                int[] t = m.GetTriangles(a); List<int> k = new List<int>(t.Length); for (int i = 0; i < t.Length; i += 3) if (w[t[i]].boneIndex0 >= SolKemik && w[t[i + 1]].boneIndex0 >= SolKemik && w[t[i + 2]].boneIndex0 >= SolKemik) { k.Add(t[i]); k.Add(t[i + 1]); k.Add(t[i + 2]); }
                y.SetTriangles(k, a);
            }
            y.name = "tekKol"; return y;
        }

        static bool El(int b) { b %= SolKemik; return b >= 1 && b <= 17; }
        /// <summary>Kol iki parcaya ayrilir: 0 yen (kamuflaj), 1 eldiven.</summary>
        static Mesh ElAyir(Mesh m)
        {
            Mesh y = Object.Instantiate(m); y.name = "kolAyri"; BoneWeight[] w = m.boneWeights; int[] t = m.triangles; List<int> a = new List<int>(), b = new List<int>();
            for (int i = 0; i < t.Length; i += 3) { bool el = El(w[t[i]].boneIndex0) && El(w[t[i + 1]].boneIndex0) && El(w[t[i + 2]].boneIndex0); List<int> h = el ? b : a; h.Add(t[i]); h.Add(t[i + 1]); h.Add(t[i + 2]); }
            y.subMeshCount = 2; y.SetTriangles(a, 0); y.SetTriangles(b, 1); return y;
        }
        public override void Kur(SilahDurum[] d, Envanter e)
        {
            durum = d; for (int i = 0; i < 5; i++) { if (silahlar[i] != null) silahlar[i].Sil(); silahlar[i] = new SilahModel(o.kemik[nSilah], d[i].tanim.no, d[i].eklenti, d[i].kaplama, "el_", true); if (silahlar[i].sarjor != null) silahlar[i].sarjor.SetParent(kok, false); }
            GiysiTanim ka = Cephane.Giysiler[e.giyili[0]], el = Cephane.Giysiler[e.giyili[3]]; Material y = kolM, l = Gercek.Malzeme("eldiven" + el.no, "Canli", "_Renk", "kol_renk", "_Normal", "kol_normal", "_Puruz", "kol_puruz"); l.SetColor("_Boya", el.renk); SilahModel.Desen(l, el, 4f, 0.03f, 0.85f);
            if (ka.desen >= 0) { y = Gercek.Malzeme("yen" + ka.no, "Canli", "_Renk", "kol_renk", "_Normal", "kol_normal", "_Puruz", "kol_puruz"); y.SetColor("_Boya", kolM.GetColor("_Boya")); SilahModel.Desen(y, ka, 4f, 0.012f, 0.9f); }
            if (kolR != null) kolR.sharedMaterials = new[] { y, l }; mats.Clear(); mats.Add(y); mats.Add(l); for (int i = 0; i < 5; i++) foreach (Material m in silahlar[i].mats) if (!mats.Contains(m)) mats.Add(m); Swap(silah);
        }

        // Kollar kendi gorus acisiyla cizilir; namlu ucunun ekrandaki yeri buna gore bulunur
        Vector3 Gorunen(Vector3 yerel)
        {
            Vector3 p = cam.InverseTransformPoint(o.kemik[nSilah].TransformPoint(yerel)); float k = Olcek();
            return cam.TransformPoint(new Vector3(p.x * k, p.y * k, p.z));
        }
        float Olcek()
        {
            float a = Mathf.Lerp(NormalFov, nisanFov, yakin), b = Mathf.Lerp(KolFov, KolNisan[silah], nisan);
            return Mathf.Tan(a * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(b * 0.5f * Mathf.Deg2Rad);
        }

        public override Vector3 Muzzle { get { return Gorunen(silahlar[silah] != null ? silahlar[silah].namlu : new Vector3(0f, 0.066f, Namlu[silah])); } }
        public override Vector3 Eject { get { return Gorunen(new Vector3(0.03f, 0.07f, 0.06f)); } }
        public override float Fov { get { return Mathf.Lerp(NormalFov, nisanFov, yakin); } }
        public override float TamDurbun { get { return silahlar[silah] != null && (silahlar[silah].tamDurbun || durum[silah].Var(1)) && !dolar ? Mathf.InverseLerp(0.80f, 0.97f, nisan) : 0f; } }
        /// <summary>Ilk cizim takilmasin: bolum acilirken butun silahlar bir kez cizilir.</summary>
        public void HepsiniGoster(bool v) { for (int k = 0; k < 5; k++) if (silahlar[k] != null) silahlar[k].kok.gameObject.SetActive(v || k == silah); }
        public override void SetVisible(bool v) { kok.gameObject.SetActive(v); if (!v) for (int i = 0; i < 4; i++) alev[i].SetActive(false); }

        public override void Reset(int weapon)
        {
            nisan = yakin = tep = salin = yuru = alevT = birak = 0f; kalk = 1f; Swap(weapon); kalk = 1f; SetVisible(true); o.Gec("bos", 0f, true); o.Ilerle(0f, 1f);
        }
        public override void Swap(int i)
        {
            silah = i; pompa = i == 1; kalk = 0f; for (int k = 0; k < 5; k++) if (silahlar[k] != null) { silahlar[k].kok.gameObject.SetActive(k == i); if (silahlar[k].sarjor != null) silahlar[k].sarjor.gameObject.SetActive(k == i); }
            nisanFov = durum != null ? durum[i].cfg.gorus : 24f;
            if (kolR != null) kolR.sharedMesh = i == 0 ? tekKol : ikiKol;   // tabanca tek elle tutulur
        }

        public override void Bak(Vector2 hiz, float dt)
        {
            Vector2 h = Vector2.ClampMagnitude(hiz * 0.028f, 6f); gec = Vector2.Lerp(gec, h, 1f - Mathf.Exp(-11f * dt));
        }

        public override void Fire()
        {
            tep = pompa ? 2.2f : (silah == 0 ? 1.9f : Mathf.Min(silah == 3 ? 1.1f : 1.5f, tep + (silah == 3 ? 0.5f : 0.9f))); alevT = 0.035f;
            for (int i = 0; i < 4; i++) alev[i].SetActive(false);
            int k = Random.Range(0, 4); Vector3 m = Muzzle;
            alev[k].transform.position = m; alev[k].transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f)); alev[k].transform.localScale = Vector3.one * (nisan > 0.5f ? 0.16f : 0.30f) * (pompa ? 1.4f : 1f);
            if (durum == null || !durum[silah].alevsiz) alev[k].SetActive(true);
            GercekDunya d = GercekDunya.I; if (d != null && (durum == null || !durum[silah].alevsiz)) { d.alev = pompa ? 1.3f : 0.75f; d.alevYer = m; }
        }

        public override void Tick(WeaponModel w, float speed01, bool sway, bool aim, float dt)
        {
            bool dolum = w.Reloading;
            birak = aim && !dolum ? 0.08f : birak - dt;
            // Durbun dugmesi hep aninda cevap verir: goruntu silah hazir olmasa da yaklasir (dolumda yarim), silah arkasindan yetisir
            float ud = Mathf.Min(0.05f, Time.unscaledDeltaTime) * (GameRoot.SpeedMul > 1.01f ? GameRoot.SpeedMul : 1f), nh = durum != null ? durum[silah].nisanHiz : 1f; dolar = dolum; if (dt <= 0f) ud = 0f;
            yakin = Mathf.MoveTowards(yakin, aim ? (dolum ? 0.55f : 1f) : 0f, ud * 10f * nh); nisan = Mathf.MoveTowards(nisan, birak > 0f && !dolum && kalk > 0.5f ? 1f : 0f, ud * 10f * nh);
            tep *= Mathf.Exp(-dt * (pompa ? 5f : 11f)); kalk = Mathf.MoveTowards(kalk, 1f, dt * 3.2f * (durum != null ? durum[silah].degisHiz : 1f));
            yuru = Mathf.MoveTowards(yuru, sway ? speed01 : 0f, dt * 4f); salin = Mathf.Repeat(salin + dt * 9f, Mathf.PI * 4f);
            float inis = 0f;
            if (dolum && silah == 0)
            {
                // Tek elle: silah asagi iner, sarjor degisir, geri kalkar
                float u = 1f - w.ReloadLeft / w.cfg.reloadSeconds; inis = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI); inis = Mathf.Sqrt(Mathf.Max(0f, inis)); o.Gec("bos", 0.12f, false); o.Ilerle(dt, 1f);
            }
            else if (dolum)
            {
                o.Gec("doldur", 0.12f, false); HareketSeti.Klip k = o.set.klipler["doldur"];
                o.zaman = (1f - w.ReloadLeft / w.cfg.reloadSeconds) * 0.70f * (k.Sure - 1f / k.fps);   // klibin sonundaki bekleme atilir: el, sarjor ve mermi ayni anda biter o.Ilerle(0f, 1f); o.Ilerle(dt, 0f);
            }
            else { o.Gec(nisan > 0.02f && birak > 0f ? "nisan" : "bos", 0.17f, false); o.Ilerle(dt, 1f); }

            float e = nisan * nisan * (3f - 2f * nisan), s = 1f - e * 0.85f, a = 1f - (1f - kalk) * (1f - kalk);
            Vector3 hiza = Vector3.zero;
            if (e > 0.01f && silahlar[silah] != null && silahlar[silah].gozVar) { kok.localPosition = new Vector3(0f, Yukari[silah] * e, Ileri[silah] * e); kok.localRotation = Quaternion.identity; Vector3 gz = cam.InverseTransformPoint(o.kemik[nSilah].TransformPoint(silahlar[silah].goz)); hiza = new Vector3(-gz.x, -gz.y, 0f) * e; }
            Vector3 p = new Vector3(Mathf.Sin(salin) * 0.010f * yuru * s, -Mathf.Abs(Mathf.Cos(salin)) * 0.008f * yuru * s, -0.02f * tep * (1f - e * 0.55f));
            p.y += -0.35f * (1f - a) + Yukari[silah] * e - 0.20f * inis; p.z += Ileri[silah] * e; p.y += Mathf.Sin(Time.time * 1.3f) * 0.0012f; p.x += Mathf.Sin(Time.time * 0.9f) * 0.001f;
            kok.localPosition = p + hiza;
            kok.localRotation = Quaternion.Euler(-1.3f * tep * (1f - e * 0.7f) + 28f * (1f - a) + 34f * inis, Mathf.Sin(salin) * 0.6f * yuru * s, Mathf.Sin(salin) * 0.8f * yuru * s);
            float gk = 1f - e * 0.8f; kok.localRotation *= Quaternion.Euler(-gec.y * gk, -gec.x * gk, gec.x * 0.5f * gk); kok.localPosition += new Vector3(-gec.x * 0.0022f, gec.y * 0.0022f, 0f) * gk;
            // Sarjor yuvasindan cikip elle birlikte gider
            Transform g = o.kemik[nSilah], c = o.kemik[nSarjor], sj = silahlar[silah] != null ? silahlar[silah].sarjor : null;
            if (sj != null) { Quaternion q = c.localRotation * sarjorBagQ; Vector3 fark = c.localPosition - (g.localPosition + g.localRotation * sarjorBag); sj.localRotation = dolum ? q : g.localRotation; sj.localPosition = g.localPosition + (dolum ? fark : Vector3.zero); }
            if (alevT > 0f) { alevT -= Time.unscaledDeltaTime; if (alevT <= 0f) for (int i = 0; i < 4; i++) alev[i].SetActive(false); }
            float ol = Olcek(); for (int i = 0; i < mats.Count; i++) mats[i].SetVector("_Ayar", new Vector4(i < 2 ? 1.45f : 1f, i < 2 ? 0.025f : 0.09f, 1f, ol));
            bool gz2 = TamDurbun < 0.5f; if (kok.gameObject.activeSelf && kok.localScale.x > 0.5f != gz2) kok.localScale = gz2 ? Vector3.one : Vector3.one * 0.0001f;
        }
    }
}
