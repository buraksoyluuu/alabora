using UnityEngine;

namespace Alabora
{
    /// <summary>
    /// Kacis helikopteri: denizden gelir, burnunu kaldirip yavaslar, platforma iner. Kapisina varan oyuncu biner.
    /// Gercekci varliklar yoksa sade govde kullanilir.
    /// </summary>
    public class Helicopter : MonoBehaviour
    {
        public bool Landed;
        public Vector3 pad;
        Transform rotor, tail, golge, disk;
        float t, duration, windT, flyT = -1f, devir;
        bool gercek;
        public void Leave() { flyT = 0f; }
        const float Yon = 90f;   // burun +X'e: acik yan kapi oyuncuya bakar, kuyruk denizin ustunde kalir

        public static Helicopter Create(Transform parent, Vector3 pad, float descendSeconds, bool pist = true)
        {
            GameObject go = new GameObject("Helikopter");
            go.transform.SetParent(parent, false);
            Helicopter h = go.AddComponent<Helicopter>();
            h.pad = pad; h.duration = Mathf.Max(0.5f, descendSeconds); h.gercek = Gercek.Var;
            if (h.gercek) h.KurGercek(parent); else h.KurSade(parent);
            if (!pist) { h.Sus(parent); h.transform.localPosition = pad; h.transform.localRotation = Quaternion.Euler(0f, Yon, 0f); return h; }
            h.Yerles(0f);
            return h;
        }

        void KurGercek(Transform parent)
        {
            Transform tr = transform;
            Material m = Gercek.Malzeme("heli", "Canli", "_Renk", "heli_renk", "_Normal", "duz_normal", "_Puruz", "heli_puruz");
            m.SetVector("_Ayar", new Vector4(1f, 0.075f, 1f, 1f)); m.SetColor("_Boya", new Color(1.7f, 1.7f, 1.7f));
            Material p = Gercek.Malzeme("pervane", "Canli", "_Renk", "pervane_renk", "_Normal", "duz_normal", "_Puruz", "pervane_puruz");
            p.SetVector("_Ayar", new Vector4(1f, 0.08f, 1f, 1f)); p.SetColor("_Boya", new Color(1.5f, 1.5f, 1.5f));
            Gercek.Koy("heli", tr, m);
            rotor = Gercek.Koy("pervane", tr, p).transform; rotor.localPosition = new Vector3(0f, 3.5f, 0f);
            Transform mil = new GameObject("KuyrukMili").transform; mil.SetParent(tr, false); mil.localPosition = new Vector3(0.27f, 3.62f, -7.42f); mil.localRotation = Quaternion.Euler(0f, 0f, 90f); mil.localScale = Vector3.one * 0.2f;
            tail = Gercek.Koy("pervane", mil, p).transform;
            disk = Gercek.Dortgen("PervaneBulaniklik", tr, "disk", false, new Color(0.10f, 0.11f, 0.11f, 0.9f)).transform;
            disk.localPosition = new Vector3(0f, 3.47f, 0f); disk.localRotation = Quaternion.Euler(90f, 0f, 0f); disk.localScale = Vector3.one * 11.1f;
            Isik(tr, new Vector3(-1.2f, 1.5f, -2.2f), new Color(1f, 0.08f, 0.05f), 0f); Isik(tr, new Vector3(1.2f, 1.5f, -2.2f), new Color(0.05f, 1f, 0.25f), 0f);
            Isik(tr, new Vector3(0f, 4.05f, -7.6f), new Color(1f, 1f, 1f), 1.1f); Isik(tr, new Vector3(0f, 0.45f, -1.6f), new Color(1f, 0.12f, 0.08f), 0.9f);
            golge = Gercek.Dortgen("HeliGolge", parent, "leke", false, new Color(0f, 0f, 0f, 0.75f)).transform; golge.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Transform pist = Gercek.Dortgen("Pist", parent, "pist", false, new Color(0.52f, 0.42f, 0.14f, 1f)).transform;
            pist.localPosition = pad + Vector3.up * 0.03f; pist.localRotation = Quaternion.Euler(90f, 0f, 0f); pist.localScale = Vector3.one * 7f;
        }

        /// <summary>Yalniz tepeden gecis: pist ve golge olmasin.</summary>
        void Sus(Transform parent) { Transform p = parent.Find("Pist"); if (p != null) p.gameObject.SetActive(false); if (golge != null) { golge.gameObject.SetActive(false); golge = null; } gecis = true; }
        bool gecis;

        static void Isik(Transform tr, Vector3 p, Color c, float yanip)
        {
            GameObject g = Gercek.Dortgen("SeyirIsigi", tr, "isilti", true, c); g.transform.localPosition = p; g.transform.localScale = Vector3.one * 0.9f; g.AddComponent<Parilti>().yanip = yanip;
        }

        void KurSade(Transform parent)
        {
            Transform tr = transform;
            Prims.Make(PrimitiveType.Cube, "Govde", tr, new Vector3(0f, 1.6f, 0f), new Vector3(1.8f, 1.6f, 3.4f), Pal.Heli);
            Prims.Make(PrimitiveType.Sphere, "Cam", tr, new Vector3(0f, 1.7f, 1.6f), new Vector3(1.6f, 1.3f, 1.6f), Pal.Sea);
            Prims.Make(PrimitiveType.Cube, "Kuyruk", tr, new Vector3(0f, 1.9f, -3.2f), new Vector3(0.35f, 0.35f, 3.2f), Pal.Heli);
            tail = Prims.Make(PrimitiveType.Cube, "KuyrukPervane", tr, new Vector3(0.25f, 2f, -4.6f), new Vector3(0.05f, 1.2f, 0.15f), Pal.Metal).transform;
            rotor = new GameObject("Pervane").transform; rotor.SetParent(tr, false); rotor.localPosition = new Vector3(0f, 2.6f, 0f);
            Prims.Make(PrimitiveType.Cube, "Kanat", rotor, Vector3.zero, new Vector3(7f, 0.06f, 0.3f), Pal.Metal);
            Prims.Make(PrimitiveType.Cube, "Kanat", rotor, Vector3.zero, new Vector3(0.3f, 0.06f, 7f), Pal.Metal);
            Prims.Make(PrimitiveType.Cylinder, "Pist", parent, pad + new Vector3(0f, 0.02f, 0f), new Vector3(5f, 0.02f, 5f), new Color(0.2f, 0.9f, 0.3f), false, true);
            Prims.Shadows(gameObject, true, false);
        }

        /// <summary>Gelis: denizin ustunden alcak ucus, burun yukari yavaslama, dikey inis.</summary>
        void Yerles(float k)
        {
            float a = Mathf.Clamp01(k / 0.72f), b = Mathf.Clamp01((k - 0.62f) / 0.38f); float ka = 1f - (1f - a) * (1f - a); b = b * b * (3f - 2f * b);
            float x = Mathf.Lerp(-95f, 0f, ka), y = Mathf.Lerp(Mathf.Lerp(24f, 9f, ka), 0f, b), hiz = (1f - a);
            float sal = (1f - b) * 0.12f;
            transform.localPosition = pad + new Vector3(x, y + Mathf.Sin(t * 2.1f) * sal, Mathf.Sin(t * 1.3f) * sal);
            float burun = a < 0.55f ? 9f * hiz : -13f * Mathf.Sin(Mathf.Clamp01((a - 0.55f) / 0.45f) * Mathf.PI);   // once burun asagi, frenlerken yukari
            transform.localRotation = Quaternion.Euler(burun, Yon, Mathf.Sin(t * 1.7f) * 1.6f * (1f - b));
        }

        /// <summary>Pervane ruzgari: su tozu, denizde halkalar, savrulan kucuk esyalar.</summary>
        void Wind(float dt)
        {
            GameRoot g = GameRoot.I;
            if (gecis || g == null || g.level == null || transform.position.y > 11f || dt <= 0f || flyT > 3f) return;
            for (int i = 0; i < g.level.props.Count; i++)
            {
                LooseProp lp = g.level.props[i];
                if (lp == null || !lp.gameObject.activeSelf) continue;
                Vector3 d = lp.transform.position - pad; d.y = 0f;
                if (d.magnitude < 8f) lp.rb.AddForce((d.normalized + Vector3.up * 0.2f) * 14f * dt, ForceMode.VelocityChange);
            }
            windT -= dt;
            if (windT > 0f) return;
            windT = gercek ? 0.05f : 0.22f;
            float a = Random.Range(0f, 6.28f);
            Vector3 o = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            if (gercek) g.fx.SuTozu(pad + o * Random.Range(2.5f, 4.5f) + Vector3.up * 0.15f, o * Random.Range(5f, 9f) + Vector3.up * Random.Range(0.4f, 1.4f));
            else g.fx.Burst(pad + o * 2.8f + Vector3.up * 0.1f, Pal.Rain, 3, 3.5f);
            if (Random.value < 0.2f) g.fx.Ripple(new Vector3(o.x * 6f, g.cfg.feel.seaLevel + g.world.SeaRise, g.level.halfL + 5f + o.z * 3f), Vector3.up, 4f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            t += dt;
            if (flyT < 0f) Yerles(Mathf.Clamp01(t / duration));
            else
            {
                // Kalkis: dikine yukselir, doner, burun asagi ufuktaki adaya hizlanir (kule solda kalir)
                flyT += dt;
                float yk = Mathf.Clamp01(flyT / 2.2f), f = Mathf.Max(0f, flyT - 1.5f); yk = yk * yk * (3f - 2f * yk);
                float don = Mathf.Clamp01((flyT - 0.8f) / 2f); don = don * don * (3f - 2f * don);
                Vector3 yon = Quaternion.Euler(0f, AdaYonu, 0f) * Vector3.forward;
                transform.localPosition = pad + Vector3.up * (yk * 6.5f + f * 0.9f) + yon * (f * f * 2.6f);
                transform.localRotation = Quaternion.Euler(Mathf.Min(14f, f * 9f), Mathf.Lerp(Yon, AdaYonu, don), Mathf.Sin(don * Mathf.PI) * 11f);
            }
            devir = Mathf.Repeat(devir + 1150f * dt, 360f);
            rotor.localRotation = Quaternion.Euler(0f, devir, 0f);
            if (gercek) tail.localRotation = Quaternion.Euler(0f, devir * 3f, 0f); else tail.localRotation = Quaternion.Euler(devir, 0f, 0f);
            if (golge != null)
            {
                float y = Mathf.Max(0f, transform.localPosition.y), k = Mathf.Clamp01(1f - y / 12f); Vector3 p = transform.localPosition;
                golge.localPosition = new Vector3(p.x, 0.04f, p.z); golge.localScale = new Vector3(9f, 4.2f, 1f) * Mathf.Lerp(0.3f, 1f, k); golge.gameObject.SetActive(k > 0.05f && Mathf.Abs(p.x) < 5f);
            }
            Wind(dt);
            if (t >= duration) Landed = true;
        }

        public const float AdaYonu = 62f;

        /// <summary>Kacis sahnesinde ufukta beliren ada.</summary>
        public static Transform AdaGoster(Transform parent, Vector3 pad, float deniz)
        {
            if (!Gercek.Var) return null;
            Transform a = Gercek.Dortgen("UfuktakiAda", parent, "ada", false, new Color(1f, 0.86f, 0.76f, 0.9f)).transform;
            a.localPosition = pad + Quaternion.Euler(0f, AdaYonu, 0f) * Vector3.forward * 620f + Vector3.up * (deniz + 41f);
            a.localRotation = Quaternion.Euler(0f, AdaYonu, 0f); a.localScale = new Vector3(400f, 88f, 1f); return a;
        }
    }
}
