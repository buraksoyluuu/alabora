using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>
    /// Bir silahin gorunen hali: govde, takili eklentiler ve kaplama. Elde, askerin elinde ve atolyede ayni kod kurar;
    /// boylece oyuncu ne taktiysa her yerde onu gorur.
    /// </summary>
    public class SilahModel
    {
        /// <summary>Eklentilerin baglandigi yerler (silah uzayi, metre).</summary>
        struct Yer { public float rayY, rayZ, namluY, namluZ, elY, elZ, kes, sarjorY, sarjorZ, sarjorAci, gozY; public bool gozVar; }
        static Yer Y(float rayY, float rayZ, float namluY, float namluZ, float elY, float elZ, float kes, float sarjorY, float sarjorZ, float sarjorAci, float goz) { return new Yer { rayY = rayY, rayZ = rayZ, namluY = namluY, namluZ = namluZ, elY = elY, elZ = elZ, kes = kes, sarjorY = sarjorY, sarjorZ = sarjorZ, sarjorAci = sarjorAci, gozY = goz, gozVar = goz > 0f }; }
        static readonly Yer[] yerler =
        {
            Y(0.088f, 0.03f, 0.068f, 0.158f, 0f, 0f, -9f, -0.086f, -0.022f, 14f, 0f), Y(0.096f, 0.05f, 0.076f, 0.62f, 0.022f, 0.33f, -0.105f, 0f, 0f, 0f, 0f),
            Y(0.0955f, 0.055f, 0.066f, 0.606f, 0.042f, 0.375f, -0.105f, -0.136f, 0.146f, -15f, 0f), Y(0.098f, 0.055f, 0.066f, 0.516f, 0.046f, 0.36f, -0.105f, -0.150f, 0.118f, 0f, 0f),
            Y(0.0955f, 0.055f, 0.066f, 0.606f, 0.036f, 0.30f, -0.105f, -0.158f, 0.156f, -20f, 0.139f), Y(0.0975f, 0.06f, 0.074f, 0.612f, 0.012f, 0.33f, -0.105f, 0f, 0f, 0f, 0.118f),
            Y(0.098f, 0.065f, 0.066f, 0.436f, 0.014f, 0.30f, -0.057f, -0.192f, 0.142f, -10f, 0.139f), Y(0.0965f, 0.06f, 0.066f, 0.806f, 0.040f, 0.36f, -0.115f, -0.066f, 0.134f, -6f, 0.139f),
            Y(0.1f, 0.06f, 0.066f, 0.592f, 0.022f, 0.34f, -0.105f, 0f, 0f, 0f, 0.103f), Y(0.1115f, 0.02f, 0.066f, 0.675f, 0.017f, 0.30f, -0.075f, -0.12f, 0.115f, 0f, 0.139f),
            Y(0.1255f, 0.034f, 0.072f, 0.492f, 0.022f, 0.36f, -0.105f, 0f, 0f, 0f, 0.150f), Y(0.0905f, 0.02f, 0.066f, 0.2305f, 0f, 0f, -9f, 0f, 0f, 0f, 0.097f),
            Y(0.12f, 0.02f, 0.066f, 0.625f, 0f, 0.33f, -9f, 0f, 0f, 0f, 0f), Y(0.12f, 0.02f, 0.066f, 0.685f, 0f, 0.215f, -9f, 0f, 0f, 0f, 0f), Y(0.12f, 0.02f, 0.066f, 0.56f, 0f, 0.265f, -9f, 0f, 0f, 0f, 0f), Y(0.12f, 0.02f, 0.066f, 0.72f, 0f, 0.30f, -9f, 0f, 0f, 0f, 0f),
        };
        static readonly string[] govde = { "tabanca", "pompali", "tufek", "hafif", "golge", "cekic", "ari", "mizrak", "lodos", "firtina", "kraken", "akrep", "poseidon", "kasirga", "capa", "simsek" };
        static readonly float[] parlak = { 1.35f, 1.2f, 1.25f, 1.3f, 1.5f, 1.5f, 1.5f, 1.6f, 1.6f, 1.6f, 1.6f, 1.5f, 1.7f, 1.7f, 1.7f, 1.7f };
        const float Nisangah = 0.0435f;   // eklenti nisangahlarinin ray ustundeki yuksekligi

        public readonly Transform kok; public readonly List<Material> mats = new List<Material>(); public Transform sarjor; public readonly int no;
        public Vector3 namlu; public Vector3 goz; public bool gozVar, tamDurbun;

        public SilahModel(Transform ust, int no, int[] eklenti, int kaplama, string onek, bool sarjorAyri)
        {
            this.no = no; Yer y = yerler[no]; kok = new GameObject("Silah_" + govde[no]).transform; kok.SetParent(ust, false);
            Material m = Kapla(onek + govde[no], govde[no], parlak[no], kaplama); mats.Add(m);
            bool dip = eklenti[1] >= 0, nis = eklenti[0] >= 0; string a = govde[no];
            Mesh ag = Gercek.Ag(a); if (dip || nis && no == 2) ag = Kes(a, dip ? y.kes : -9f, nis && no == 2);
            GameObject go = new GameObject(a); go.transform.SetParent(kok, false); go.AddComponent<MeshFilter>().sharedMesh = ag; Gercek.Ciz(go, m);
            if (Cephane.Silahlar[no].Ultra)
            {
                string ek = no == Cephane.Kasirga ? "kasirga_namlu" : no == Cephane.Capa ? "capa_zipkin" : null; m.SetColor(KorNo, Color.black); korM = m;
                if (ek != null)
                {
                    Material n = Kapla(onek + ek, a, parlak[no], kaplama); mats.Add(n); donen = new GameObject(ek).transform; donen.SetParent(kok, false); donen.localPosition = new Vector3(0f, 0.066f, 0f); GameObject g = Gercek.Koy(ek, donen, n); g.transform.localPosition = new Vector3(0f, -0.066f, 0f); n.SetColor(KorNo, Color.black); if (no == Cephane.Kasirga) korM = n;
                }
            }
            Transform mag = kok; if (no == 2 && !sarjorAyri) Gercek.Koy("sarjor", kok, m); else if (no == 2) { sarjor = Gercek.Koy("sarjor", ust, m).transform; mag = sarjor; }
            namlu = new Vector3(0f, y.namluY, y.namluZ); goz = new Vector3(0f, y.gozY, 0.06f); gozVar = y.gozVar; tamDurbun = no == Cephane.Mizrak;
            Material p = null; for (int i = 0; i < 5; i++) if (eklenti[i] >= 0 && p == null) { p = Kapla(onek + "parca", "parca", 1.5f, kaplama); mats.Add(p); }
            if (nis) { Koy(eklenti[0], kok, p, new Vector3(0f, y.rayY, y.rayZ), 0f); goz = new Vector3(0f, y.rayY + Nisangah, y.rayZ); gozVar = true; }
            if (dip) Koy(eklenti[1], kok, p, Vector3.zero, 0f);
            if (eklenti[2] >= 0) Koy(eklenti[2], kok, p, new Vector3(0f, y.elY, y.elZ), 0f);
            if (eklenti[3] >= 0) { Koy(eklenti[3], kok, p, namlu, 0f); namlu.z += eklenti[3] == 6 ? 0.158f : 0.054f; }
            if (eklenti[4] >= 0) Koy(eklenti[4], mag, p, new Vector3(0f, y.sarjorY, y.sarjorZ), y.sarjorAci);
        }
        const string KorNo = "_Kor"; Transform donen; Material korM; float korDeger = -1f;
        public void Don(float derece) { if (donen != null && no == Cephane.Kasirga && derece != 0f) donen.localRotation *= Quaternion.Euler(0f, 0f, derece); }
        public void MermiGoster(bool v) { if (donen != null && no == Cephane.Capa && donen.gameObject.activeSelf != v) donen.gameObject.SetActive(v); }
        /// <summary>0-1: isinan namlu ya da parlayan bobin gostergesi.</summary>
        public void Kor(float k)
        {
            if (korM == null || Mathf.Abs(korDeger - k) < 0.01f) return; korDeger = k; Color c = no == Cephane.Kasirga ? new Color(0.62f, 0.085f, 0.012f) * (k * k) : no == Cephane.Simsek ? new Color(0.75f, 1.55f, 2.2f) * k : new Color(1.1f, 0.12f, 0.06f) * k; c.a = no == Cephane.Kasirga ? 2f : 1f; korM.SetColor(KorNo, c);
        }
        static void Koy(int e, Transform ust, Material m, Vector3 p, float aci) { Transform t = Gercek.Koy(Cephane.Eklentiler[e].kod, ust, m).transform; t.localPosition = p; t.localRotation = Quaternion.Euler(aci, 0f, 0f); }

        /// <summary>Kaplama: ayni golgelendirici, uzerine boya deseni.</summary>
        public static Material Kapla(string anahtar, string doku, float guc, int kaplama)
        {
            GiysiTanim k = Cephane.Giysiler[kaplama]; Material m = Gercek.Malzeme(anahtar + "_" + kaplama, "Canli", "_Renk", doku + "_renk", "_Normal", "duz_normal", "_Puruz", doku + "_puruz");
            m.SetColor("_Boya", new Color(guc, guc, guc)); Desen(m, k, 2.2f, 0.035f, 0.9f); bool usta = kaplama == UstalikKurali.Altin || kaplama == UstalikKurali.Elmas;
            if (usta) { m.SetColor("_Boya", new Color(guc, guc, guc, 0f)); m.SetTexture("_Desen", Texture2D.whiteTexture); m.SetColor("_DesenRenk", k.renk); m.SetVector("_DesenAyar", new Vector4(0.96f, 1f, 0.55f, 0f)); }   // boya saydamligi 0: metal
            m.SetVector("_Ayar", new Vector4(usta ? 0.55f : 1f, 0.09f, 1f, 1f)); return m;
        }
        public static void Desen(Material m, GiysiTanim k, float sik, float taban, float guc)
        {
            if (k.desen < 0) { m.SetVector("_DesenAyar", new Vector4(0f, sik, taban, 0f)); return; }
            m.SetTexture("_Desen", Gercek.Doku("desen" + k.desen)); m.SetColor("_DesenRenk", k.renk); m.SetVector("_DesenAyar", new Vector4(guc, sik, taban, 1f));
        }

        static readonly Dictionary<string, Mesh> kesik = new Dictionary<string, Mesh>();
        /// <summary>Dipcik ya da kendi nisangahi degisecekse o ucgenler atilir.</summary>
        static Mesh Kes(string ad, float z, bool nisangahsiz)
        {
            string a = ad + z.ToString("0.000") + nisangahsiz; Mesh y; if (kesik.TryGetValue(a, out y) && y != null) return y;
            Mesh m = Gercek.Ag(ad); Vector3[] v = m.vertices; int[] t = m.triangles; List<int> k = new List<int>(t.Length);
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 p = v[t[i]], q = v[t[i + 1]], r = v[t[i + 2]]; if (p.z < z && q.z < z && r.z < z) continue;
                if (nisangahsiz && Mathf.Min(p.y, Mathf.Min(q.y, r.y)) > 0.0938f && Mathf.Min(p.z, Mathf.Min(q.z, r.z)) > -0.01f && Mathf.Max(p.z, Mathf.Max(q.z, r.z)) < 0.115f && Mathf.Max(p.y, Mathf.Max(q.y, r.y)) > 0.0958f) continue;
                k.Add(t[i]); k.Add(t[i + 1]); k.Add(t[i + 2]);
            }
            y = Object.Instantiate(m); y.triangles = k.ToArray(); y.name = a; kesik[a] = y; return y;
        }
        public void Sil() { if (kok != null) Object.Destroy(kok.gameObject); if (sarjor != null) Object.Destroy(sarjor.gameObject); }
    }
}
