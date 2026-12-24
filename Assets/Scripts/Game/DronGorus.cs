using UnityEngine;

namespace Alabora
{
    /// <summary>DRON gorusu: kamera tepeye cikar ve termal goruntuye gecer. Oyun ayni sahnede surer; isaretleri Hud cizer.</summary>
    public class DronGorus
    {
        public const float Yukseklik = 18f; const float Aci = 62f, Buyume = 1.15f;
        float t; public float yaw; public bool Acik { get; private set; } public float Pay { get; private set; }

        public void Ac(GameRoot g) { Acik = true; t = 0f; yaw = Mathf.Round(g.player.yaw / 90f) * 90f; }   // ekran yonu en yakin dik aciya oturur: gemi egik durmaz
        public void Kapat(GameRoot g) { Acik = false; Pay = 0f; Shader.SetGlobalVector("_AlTermal", Vector4.zero); if (g != null) for (int i = 0; i < g.enemies.Count; i++) g.enemies[i].Buyut(1f); }

        /// <summary>Oyuncu kamerasindan sonra cagrilir ve onu ezer.</summary>
        public void Ciz(GameRoot g, float udt)
        {
            t += udt; float k = Mathf.Clamp01(t / 0.3f); k = k * k * (3f - 2f * k); Pay = k; Transform c = g.cam.transform; Vector3 p = g.player.transform.position;
            Vector3 orta = p + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 3.5f, hedef = new Vector3(Mathf.Clamp(orta.x, -3.5f, 3.5f), Yukseklik, Mathf.Clamp(orta.z, -9f, 9f));   // arkan da gorunur
            c.SetPositionAndRotation(Vector3.Lerp(c.position, hedef, k), Quaternion.Slerp(c.rotation, Quaternion.Euler(90f, yaw, 0f), k)); g.cam.fieldOfView = Mathf.Lerp(g.cam.fieldOfView, Aci, k);
            Shader.SetGlobalVector("_AlTermal", new Vector4(Mathf.Clamp01((k - 0.45f) / 0.4f), 0f, 0f, 0f));
            for (int i = 0; i < g.enemies.Count; i++) g.enemies[i].Buyut(1f + Buyume * k);
        }
    }
}
