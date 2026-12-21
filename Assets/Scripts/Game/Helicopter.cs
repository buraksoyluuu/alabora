using UnityEngine;

namespace Alabora
{
    /// <summary>Final bolumunde kacis helikopteri. Inince altindaki alana giren oyuncu kazanir.</summary>
    public class Helicopter : MonoBehaviour
    {
        public bool Landed;
        public Vector3 pad;
        Transform rotor, tail;
        float t, duration;
        const float StartHeight = 30f, HoverHeight = 3.2f;

        public static Helicopter Create(Transform parent, Vector3 pad, float descendSeconds)
        {
            GameObject go = new GameObject("Helikopter");
            go.transform.SetParent(parent, false);
            Helicopter h = go.AddComponent<Helicopter>();
            h.pad = pad; h.duration = Mathf.Max(0.5f, descendSeconds);
            Transform tr = go.transform;
            Prims.Make(PrimitiveType.Cube, "Govde", tr, Vector3.zero, new Vector3(1.8f, 1.6f, 3.4f), Pal.Heli);
            Prims.Make(PrimitiveType.Sphere, "Cam", tr, new Vector3(0f, 0.1f, 1.6f), new Vector3(1.6f, 1.3f, 1.6f), Pal.Sea);
            Prims.Make(PrimitiveType.Cube, "Kuyruk", tr, new Vector3(0f, 0.3f, -3.2f), new Vector3(0.35f, 0.35f, 3.2f), Pal.Heli);
            h.tail = Prims.Make(PrimitiveType.Cube, "KuyrukPervane", tr, new Vector3(0.25f, 0.4f, -4.6f), new Vector3(0.05f, 1.2f, 0.15f), Pal.Metal).transform;
            h.rotor = new GameObject("Pervane").transform;
            h.rotor.SetParent(tr, false);
            h.rotor.localPosition = new Vector3(0f, 1f, 0f);
            Prims.Make(PrimitiveType.Cube, "Kanat", h.rotor, Vector3.zero, new Vector3(7f, 0.06f, 0.3f), Pal.Metal);
            Prims.Make(PrimitiveType.Cube, "Kanat", h.rotor, Vector3.zero, new Vector3(0.3f, 0.06f, 7f), Pal.Metal);
            for (int s = -1; s <= 1; s += 2)
                Prims.Make(PrimitiveType.Cube, "Kizak", tr, new Vector3(s * 0.8f, -1.1f, 0f), new Vector3(0.12f, 0.12f, 3f), Pal.Metal);
            // Inis alani isareti
            Prims.Make(PrimitiveType.Cylinder, "Pist", parent, pad + new Vector3(0f, 0.02f, 0f), new Vector3(5f, 0.02f, 5f), new Color(0.2f, 0.9f, 0.3f), false, true);
            tr.position = pad + Vector3.up * StartHeight;
            return h;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            t += dt;
            float k = Mathf.Clamp01(t / duration);
            k = k * k * (3f - 2f * k);
            transform.position = pad + Vector3.up * Mathf.Lerp(StartHeight, HoverHeight, k) + Vector3.up * Mathf.Sin(t * 2f) * 0.1f;
            rotor.Rotate(0f, 900f * dt, 0f, Space.Self);
            tail.Rotate(900f * dt, 0f, 0f, Space.Self);
            if (t >= duration) Landed = true;
        }
    }
}
