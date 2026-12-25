using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>
    /// Atolye vitrini: secilen silah ya da asker, kendi isiginda ayri kamerayla cizilir ve doner.
    /// Oyunun genel isiklari yalniz bu cizim suresince degistirilir, sonra geri konur.
    /// </summary>
    public class Vitrin
    {
        const int Katman = 30;   // deniz ve gok kamerayi izler; vitrine girmesinler
        static void Katla(Transform t) { t.gameObject.layer = Katman; for (int i = 0; i < t.childCount; i++) Katla(t.GetChild(i)); }
        static readonly Vector3 Yer = new Vector3(0f, 900f, 0f); readonly GameRoot g; readonly Transform kok, doner; readonly Camera cam; readonly RenderTexture rt; public readonly RawImage resim;
        Vector2Int olcu; SilahModel silah; OyuncuGovde asker; string anahtar = ""; float aci, sure; bool askerMi; float boy = 1f, elle; public int kadraj;   // 0 tam boy, 1 menude bel ustu, 2 cephanelikte goguste

        public static Vitrin Kur(GameRoot g, Transform ust, Vector2 capa, Vector2 yer, Vector2 boyut, float pay = 0f)
        {
            if (!Gercek.Var) return null; return new Vitrin(g, ust, capa, yer, boyut, pay);
        }
        Vitrin(GameRoot root, Transform ust, Vector2 capa, Vector2 yer, Vector2 dokun, float pay)
        {
            Vector2 boyut = dokun + new Vector2(pay * 2f, 0f);   // pay: uzun namlu cerceve kenarinda dumduz kesilmesin diye iki yana cizim payi; dokunma alani buyumez
            g = root; kok = new GameObject("Vitrin").transform; kok.SetParent(g.transform, false); kok.position = Yer; doner = new GameObject("Doner").transform; doner.SetParent(kok, false);
            olcu = new Vector2Int(Mathf.RoundToInt(boyut.x * 2.4f), Mathf.RoundToInt(boyut.y * 2.4f)); rt = new RenderTexture(Mathf.RoundToInt(boyut.x * 2.4f), Mathf.RoundToInt(boyut.y * 2.4f), 24); GameObject c = new GameObject("VitrinKamera"); c.transform.SetParent(kok, false); cam = c.AddComponent<Camera>(); cam.enabled = false; cam.targetTexture = rt; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0f, 0f, 0f, 0f); cam.nearClipPlane = 0.05f; cam.farClipPlane = 12f; cam.cullingMask = 1 << Katman;
            RectTransform r = UIKit.Rect("VitrinResmi", ust); UIKit.Place(r, capa, yer + new Vector2(pay * (capa.x * 2f - 1f), 0f), boyut); resim = r.gameObject.AddComponent<RawImage>(); resim.texture = rt; resim.raycastTarget = false; Image dk = UIKit.Box("Dokun", r, new Color(0f, 0f, 0f, 0f), true); UIKit.Place(dk.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, dokun); VitrinDokun d = dk.gameObject.AddComponent<VitrinDokun>(); d.v = this; kok.gameObject.SetActive(false);
        }
        /// <summary>Olcum: cizim cercevenin sol ya da sag kenarina degiyor mu (degiyorsa silah dumduz kesik gorunur).</summary>
        public int KenarDolu()
        {
            Vector2Int bo = olcu; RenderTexture eski = RenderTexture.active; RenderTexture.active = rt; Texture2D t = new Texture2D(bo.x, bo.y, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0f, 0f, bo.x, bo.y), 0, 0); t.Apply(); RenderTexture.active = eski; Color32[] p = t.GetPixels32(); int n = 0, w = bo.x;
            for (int y = 0; y < bo.y; y++) for (int k = 0; k < 2; k++) { if (p[y * w + k].a > 40) n++; if (p[y * w + w - 1 - k].a > 40) n++; } Object.Destroy(t); return n;
        }
        /// <summary>Eldiven sekmesinde kamera ellere yaklasir.</summary>
        public bool elYakin; float yakin;
        public void Cevir(float dx) { aci -= dx * 0.5f; elle = 2.5f; }

        public void Silah(int no, int[] eklenti, int kaplama)
        {
            string a = "s" + no + "," + string.Join(",", eklenti) + "," + kaplama; askerMi = false; if (asker != null) asker.Goster(false); if (a == anahtar) return; aci = -28f; elle = 0f; sure = 0f; anahtar = a; if (silah != null) silah.Sil();
            silah = new SilahModel(doner, no, eklenti, kaplama, "vitrin_", false); Bounds b = new Bounds(Vector3.zero, Vector3.zero); bool ilk = true; foreach (MeshFilter m in silah.kok.GetComponentsInChildren<MeshFilter>(false)) { Bounds k = m.sharedMesh.bounds; k.center += m.transform.localPosition; if (ilk) { b = k; ilk = false; } else b.Encapsulate(k); }
            silah.kok.localPosition = -b.center; boy = Mathf.Max(0.40f, b.size.z); Katla(doner);
        }
        public void Asker(Envanter e, int dene)
        {
            askerMi = true; if (silah != null) { silah.Sil(); silah = null; } if (asker == null) asker = new OyuncuGovde(doner, "vitrin_", false) { rahat = true }; asker.Goster(true); string a = "a" + dene + "," + string.Join(",", e.giyili) + "," + string.Join(",", e.secili) + "," + string.Join(",", e.takili) + "," + string.Join(",", e.kaplama); if (a == anahtar) return; if (anahtar.Length == 0 || anahtar[0] != 'a') aci = 158f; anahtar = a;
            asker.Giydir(e, dene); int s = e.secili[2]; int[] ek = new int[5]; for (int i = 0; i < 5; i++) ek[i] = e.Takili(s, (EklentiTur)i); asker.SilahTak(s, ek, dene >= 0 && Cephane.Giysiler[dene].tur == GiysiTur.Kaplama ? dene : e.kaplama[s]); Katla(doner);
        }

        public void Goster(bool v) { if (kok.gameObject.activeSelf != v) kok.gameObject.SetActive(v); }
        public void Ciz(float udt)
        {
            if (!kok.gameObject.activeSelf || !resim.gameObject.activeInHierarchy) return; sure += udt; elle -= udt; if (elle <= 0f && !askerMi) aci = Mathf.Lerp(aci, -28f + Mathf.Sin(sure * 0.55f) * 46f, udt * 2f); else if (elle <= 0f) aci = Mathf.Lerp(aci, 158f + Mathf.Sin(sure * 0.5f) * 14f, udt * 1.5f);
            Transform c = cam.transform; Vector3 b;
            if (askerMi) { doner.localRotation = Quaternion.Euler(0f, aci, 0f); asker.Tick(Vector2.zero, 0f, 0f, false, false, udt); yakin = Mathf.MoveTowards(yakin, elYakin ? 1f : 0f, udt * 3f); float yv = yakin * yakin * (3f - 2f * yakin), yk = kadraj == 1 ? 1.36f : kadraj == 2 ? Mathf.Lerp(1.30f, 1.10f, yv) : 0.98f, uz = kadraj == 1 ? 1.62f : kadraj == 2 ? Mathf.Lerp(1.92f, 1.15f, yv) : 2.75f, x = kadraj == 2 ? Mathf.Lerp(-0.30f, -0.27f, yv) : 0f; c.localPosition = new Vector3(x, yk + 0.10f, -uz); b = new Vector3(x, yk, 0f); cam.fieldOfView = 40f; }
            else { doner.localRotation = Quaternion.Euler(8f, 90f + aci, 0f); c.localPosition = new Vector3(0f, boy * 0.10f, -boy * 1.42f); b = Vector3.zero; cam.fieldOfView = 34f; }
            c.localRotation = Quaternion.LookRotation(b - c.localPosition);
            // Sicak yan isik, soguk karsi isik, ustten dolgu: menudeki kahraman resmiyle ayni duzen
            Vector4[] p = new Vector4[4], y = new Vector4[4], r = new Vector4[4]; float k = askerMi ? 1f : boy * 0.55f; Isik(p, y, r, 0, b + new Vector3(-2.2f, 1.6f, 1.3f) * k, b, new Vector3(1f, 0.44f, 0.14f) * (21f * k * k)); Isik(p, y, r, 1, b + new Vector3(2.4f, 1.8f, 1.5f) * k, b, new Vector3(0.45f, 0.70f, 1f) * (24f * k * k)); Isik(p, y, r, 2, b + new Vector3(1.3f, 2.1f, -2.2f) * k, b, new Vector3(0.95f, 0.97f, 1f) * ((askerMi ? 8f : 4f) * k * k)); Isik(p, y, r, 3, b + new Vector3(-1.4f, -0.6f, -2.2f) * k, b, new Vector3(0.6f, 0.7f, 0.8f) * (1.6f * k * k));
            Shader.SetGlobalVectorArray("_AlLamba", p); Shader.SetGlobalVectorArray("_AlLambaYon", y); Shader.SetGlobalVectorArray("_AlLambaRenk", r); Shader.SetGlobalVector("_AlGok", askerMi ? new Vector4(0.30f, 0.34f, 0.40f, 0f) : new Vector4(0.15f, 0.17f, 0.20f, 0f)); Shader.SetGlobalVector("_AlYer", new Vector4(0.12f, 0.11f, 0.10f, 0f)); Shader.SetGlobalVector("_AlTon", Vector4.one); Shader.SetGlobalVector("_AlSis", Vector4.zero); Shader.SetGlobalVector("_AlFener", Vector4.zero); Shader.SetGlobalVector("_AlAlev", Vector4.zero);
            cam.Render(); if (GercekDunya.Acik) GercekDunya.I.IsikYenile();
        }
        static void Isik(Vector4[] p, Vector4[] y, Vector4[] r, int i, Vector3 yer, Vector3 hedef, Vector3 renk) { Vector3 d = Yer + yer, v = (hedef - yer).normalized; p[i] = new Vector4(d.x, d.y, d.z, 1f); y[i] = new Vector4(v.x, v.y, v.z, 0.3f); r[i] = new Vector4(renk.x, renk.y, renk.z, 0f); }
    }
    /// <summary>Vitrini parmakla cevirme.</summary>
    public class VitrinDokun : MonoBehaviour, UnityEngine.EventSystems.IDragHandler { public Vitrin v; public void OnDrag(UnityEngine.EventSystems.PointerEventData e) { v.Cevir(e.delta.x * 390f / Mathf.Max(1, Screen.height)); } }
}
