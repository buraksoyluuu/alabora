using UnityEngine;

namespace Alabora
{
    /// <summary>Ada kisminin sonu: on parcadan guverteye inen iskele. Varan oyuncu ormana gecer.</summary>
    public class Iskele : MonoBehaviour
    {
        public bool Indi; public Vector3 yer;
        Transform tahta; float t; bool ses;
        const float Boy = 5.2f;

        public static Iskele Create(Transform parent, float halfL)
        {
            GameObject go = new GameObject("Iskele"); go.transform.SetParent(parent, false); go.transform.localPosition = new Vector3(0f, 0.16f, halfL + 4.1f);
            Iskele s = go.AddComponent<Iskele>(); s.yer = new Vector3(0f, 0f, halfL - 1.6f);
            s.tahta = new GameObject("Tahta").transform; s.tahta.SetParent(go.transform, false);
            for (int i = 0; i < 11; i++) Prims.Make(PrimitiveType.Cube, "Kalas", s.tahta, new Vector3(0f, 0f, -0.25f - i * 0.47f), new Vector3(1.5f, 0.06f, 0.43f), i % 3 == 0 ? Pal.Crate : Pal.Wet);
            for (int k = -1; k <= 1; k += 2) Prims.Make(PrimitiveType.Cube, "Kiris", s.tahta, new Vector3(k * 0.6f, -0.08f, -Boy * 0.5f), new Vector3(0.12f, 0.12f, Boy), Pal.Metal);
            if (Gercek.Var)
            {
                GameObject h = Gercek.Dortgen("Hedef", parent, "pist", false, new Color(0.35f, 1f, 0.45f, 0.9f)); h.transform.localPosition = s.yer + Vector3.up * 0.03f; h.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); h.transform.localScale = Vector3.one * 2.8f;
                GameObject p = Gercek.Dortgen("Isaret", parent, "isilti", true, new Color(0.35f, 1f, 0.45f, 1f)); p.transform.localPosition = s.yer + Vector3.up * 2.2f; p.transform.localScale = Vector3.one * 1.8f; p.AddComponent<Parilti>().yanip = 0.9f;
            }
            s.Koy(0f); return s;
        }

        void Koy(float k) { tahta.localRotation = Quaternion.Euler(Mathf.Lerp(82f, 0f, k * k), 0f, 0f); }

        void Update()
        {
            t += Time.deltaTime; float k = Mathf.Clamp01((t - 0.6f) / 0.9f); Koy(k);
            if (k >= 1f && !ses) { ses = true; Indi = true; GameRoot g = GameRoot.I; g.audioHub.Play(Sfx.Block, 0.9f); g.fx.Burst(yer + Vector3.up * 0.1f, Pal.PlatformDark, 5, 3f); g.player.Sars(0.4f); }
        }
    }
}
