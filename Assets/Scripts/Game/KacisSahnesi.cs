using UnityEngine;

namespace Alabora
{
    /// <summary>
    /// Platformdan kacis: oyuncunun askeri helikoptere kosar, atlar, oturur; kamera onunla iceride kalkar,
    /// sonra disaridan adaya ucusu izler. Asker modeli dusmanlarla ayni govdedir, giysi rengi aciktir.
    /// </summary>
    public class KacisSahnesi : MonoBehaviour
    {
        public const float Kos = 2.1f, Bin = 0.85f, Otur = 0.9f, Icerde = 3.9f, Dis = 3.4f, Sure = Kos + Bin + Otur + Icerde + Dis;
        Helicopter heli; OyuncuGovde o; float kosT, durT; Transform model, golge; Vector3 pad; float t; bool kalkti, bindi, adim; float adimT;
        static readonly Vector3 Koltuk = new Vector3(0.32f, 0.205f, -0.70f), Esik = new Vector3(0.55f, 0.70f, 0.05f); const float Taban = 0.69f, Bilek = 0.11f;   // kabin tabani ve ayak bilegi yuksekligi

        public static KacisSahnesi Kur(Transform kok, Helicopter h)
        {
            GameObject go = new GameObject("KacisSahnesi"); go.transform.SetParent(kok, false);
            KacisSahnesi k = go.AddComponent<KacisSahnesi>(); k.heli = h; k.pad = h.pad;
            if (Gercek.Var)
            {
                k.model = new GameObject("Biz").transform; k.model.SetParent(go.transform, false);
                k.o = new OyuncuGovde(k.model, "biz_", false); Envanter e = GameRoot.I.save.env; k.o.Giydir(e); int sl = GameRoot.I.player.SilahNo; int[] ek = new int[5]; for (int i = 0; i < 5; i++) ek[i] = e.Takili(sl, (EklentiTur)i); k.o.SilahTak(sl, ek, e.kaplama[sl]);
                k.golge = Gercek.Dortgen("Golge", go.transform, "leke", false, new Color(0f, 0f, 0f, 0.62f)).transform; k.golge.localRotation = Quaternion.Euler(90f, 0f, 0f); k.golge.localScale = new Vector3(1.25f, 1.25f, 1f);
            }
            k.Poz(0f); return k;
        }

        static float Yumusak(float a) { a = Mathf.Clamp01(a); return a * a * (3f - 2f * a); }

        /// <summary>Askerin yeri ve durusu.</summary>
        void Poz(float dt)
        {
            if (model == null) return;
            Transform h = heli.transform; Vector3 kapi = pad + new Vector3(0.05f, 0f, -1.75f);
            if (t < Kos)
            {
                float u = t / Kos; Vector3 b = pad + new Vector3(-0.9f, 0f, -8.6f); model.position = Vector3.Lerp(b, kapi, u);
                model.rotation = Quaternion.LookRotation(kapi - b); kosT += dt * 0.88f; o.Klip("kosu", kosT, 1f, null, 0f, -10f);
                adimT -= dt; if (adimT <= 0f && dt > 0f) { adimT = 0.31f; GameRoot.I.audioHub.Play(Sfx.Step, 0.7f); }
            }
            else if (t < Kos + Bin)
            {
                float u = (t - Kos) / Bin; Vector3 s = h.TransformPoint(Esik); model.position = Vector3.Lerp(kapi, s, Yumusak(u)) + Vector3.up * (Mathf.Sin(Mathf.Min(1f, u * 1.15f) * Mathf.PI) * 0.28f);
                model.rotation = Quaternion.LookRotation(Vector3.forward); durT += dt; if (u < 0.55f) o.Klip("cok", durT, Yumusak(u / 0.2f), "kosu", kosT, -10f); else o.Klip("nisan", durT, Yumusak((u - 0.55f) / 0.25f), "cok", durT, -10f);
                if (!adim && u > 0.8f) { adim = true; GameRoot.I.audioHub.Play(Sfx.Block, 0.5f); }
            }
            else
            {
                if (!bindi) { bindi = true; model.SetParent(h, true); golge.gameObject.SetActive(false); }
                float u = Yumusak((t - Kos - Bin) / Otur);
                model.localPosition = Vector3.Lerp(Esik, Koltuk, u); model.localRotation = Quaternion.Slerp(Quaternion.Euler(0f, -90f, 0f), Quaternion.identity, u);
                durT += dt; o.Klip("otur", durT, u, "nisan", durT, Taban + Bilek - model.localPosition.y);
            }
            if (!bindi) { golge.position = new Vector3(model.position.x, 0.05f, model.position.z); golge.gameObject.SetActive(model.position.y < 0.3f); }
        }

        /// <summary>Kamerayi ve denizi surer; sahne bitince true doner.</summary>
        public bool Ilerle(float dt, Camera cam, Transform dunya, out float deniz)
        {
            t += dt; Transform h = heli.transform, c = cam.transform; deniz = 0f; Poz(dt);
            if (!kalkti && t > Kos + Bin + Otur * 0.55f) { kalkti = true; heli.Leave(); }
            float ucus = Mathf.Max(0f, t - (Kos + Bin + Otur * 0.55f)); deniz = Mathf.Clamp01(ucus / 9f); deniz *= deniz;
            Vector3 biz = model != null ? model.position : pad;
            if (t < Kos)
            {
                // Omuz ustunden, kosana yetisir
                float u = Yumusak(t / Kos); Vector3 p = biz + new Vector3(Mathf.Lerp(1.9f, 2.5f, u), Mathf.Lerp(1.25f, 1.55f, u), Mathf.Lerp(-3.1f, -3.4f, u));
                c.position = p + Vector3.up * (Mathf.Sin(t * 13f) * 0.018f); c.rotation = Quaternion.LookRotation(Vector3.Lerp(biz + Vector3.up * 1.15f, pad + Vector3.up * 1.7f, 0.35f) - c.position); cam.fieldOfView = 46f;
            }
            else if (t < Kos + Bin + Otur)
            {
                float u = Yumusak((t - Kos) / (Bin + Otur)); c.position = pad + Vector3.Lerp(new Vector3(2.5f, 1.55f, -5.1f), new Vector3(1.5f, 1.75f, -3.7f), u);
                c.rotation = Quaternion.LookRotation(h.TransformPoint(new Vector3(0.4f, 1.45f, -0.35f)) - c.position); cam.fieldOfView = Mathf.Lerp(46f, 40f, u);
            }
            else if (t < Kos + Bin + Otur + Icerde)
            {
                // Kabin ici: karsi koltuktan askere ve acik kapidan uzaklasan platforma bakar
                float u = (t - Kos - Bin - Otur) / Icerde, y = Yumusak((u - 0.35f) / 0.65f); Vector3 y0 = new Vector3(-0.72f, 1.72f, 0.66f), b0 = new Vector3(0.62f, 1.38f, -0.62f), b1 = new Vector3(1.6f, 1.12f, -0.30f);
                c.position = h.TransformPoint(y0 + new Vector3(Mathf.Sin(t * 1.9f) * 0.012f, Mathf.Sin(t * 2.7f) * 0.012f, 0f)); c.rotation = Quaternion.LookRotation(h.TransformPoint(Vector3.Lerp(b0, b1, y)) - c.position, Vector3.Lerp(Vector3.up, h.up, 0.6f)); cam.fieldOfView = 58f;
            }
            else
            {
                Quaternion ay = Quaternion.Euler(0f, Helicopter.AdaYonu, 0f); float d = t - Kos - Bin - Otur - Icerde;
                c.position = pad + ay * new Vector3(11f, 0f, -11f) + Vector3.up * (8.2f + d * 0.55f); c.rotation = Quaternion.LookRotation(h.position + Vector3.up * 1.5f - c.position); cam.fieldOfView = Mathf.Lerp(34f, 24f, d / Dis);
            }
            return t >= Sure;
        }
    }
}
