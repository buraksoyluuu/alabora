using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>DRON gorusu: kamera tepeye cikar, dusmanlar kirmizi, oyuncu yesil isaretlenir. Oyun ayni sahnede surer.</summary>
    public class DronGorus
    {
        const float Yukseklik = 21f, Aci = 62f;
        readonly List<Transform> isaret = new List<Transform>(); Transform kok, ben, yon; float t, yaw; public bool Acik { get; private set; }

        public void Ac(GameRoot g)
        {
            Acik = true; t = 0f; yaw = Mathf.Round(g.player.yaw / 90f) * 90f; if (!Gercek.Var) return;   // ekran yonu en yakin dik aciya oturur: gemi egik durmaz
            if (kok == null)
            {
                kok = new GameObject("DronIsaret").transform; kok.SetParent(g.transform, false);
                ben = Isaret(new Color(0.25f, 1f, 0.45f, 1f)); yon = Isaret(new Color(0.25f, 1f, 0.45f, 1f)); yon.localScale = Vector3.one * 0.5f; ben.localScale = Vector3.one * 1.1f;
            }
            kok.gameObject.SetActive(true);
        }
        /// <summary>Beyaz cerceveli dolu daire: kirmizi guvertede de secilir.</summary>
        Transform Isaret(Color c)
        {
            Transform d = new GameObject("Isaret").transform; d.SetParent(kok, false); d.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Transform a = Gercek.Dortgen("Cerceve", d, "daire", false, Color.white).transform; a.localScale = Vector3.one * 1.3f; a.localPosition = new Vector3(0f, 0f, 0.12f); Gercek.Dortgen("Dolgu", d, "daire", false, c); return d;
        }
        public void Kapat() { Acik = false; if (kok != null) kok.gameObject.SetActive(false); }

        /// <summary>Oyuncu kamerasindan sonra cagrilir ve onu ezer.</summary>
        public void Ciz(GameRoot g, float udt)
        {
            t += udt; float k = Mathf.Clamp01(t / 0.3f); k = k * k * (3f - 2f * k); Transform c = g.cam.transform; Vector3 p = g.player.transform.position;
            Vector3 orta = p + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 3.5f, hedef = new Vector3(Mathf.Clamp(orta.x, -3.5f, 3.5f), Yukseklik, Mathf.Clamp(orta.z, -9f, 9f));   // arkan da gorunur
            c.SetPositionAndRotation(Vector3.Lerp(c.position, hedef, k), Quaternion.Slerp(c.rotation, Quaternion.Euler(90f, yaw, 0f), k)); g.cam.fieldOfView = Mathf.Lerp(g.cam.fieldOfView, Aci, k);
            if (kok == null) return;
            float a = 1f + 0.16f * Mathf.Sin(t * 9f); int n = 0;
            for (int i = 0; i < g.enemies.Count; i++)
            {
                Enemy e = g.enemies[i]; if (!e.Alive) continue;
                if (n == isaret.Count) isaret.Add(Isaret(new Color(1f, 0.12f, 0.08f, 1f)));
                Transform s = isaret[n++]; s.gameObject.SetActive(true); Vector3 q = e.transform.position; s.position = new Vector3(q.x, Mathf.Max(2.6f, q.y + 2.6f), q.z); s.localScale = Vector3.one * ((e == g.boss || e == g.komutan ? 1.9f : 1.15f) * a);
            }
            for (; n < isaret.Count; n++) isaret[n].gameObject.SetActive(false);
            ben.position = p + Vector3.up * 2.4f; yon.position = p + Vector3.up * 2.4f + Quaternion.Euler(0f, g.player.yaw, 0f) * Vector3.forward * 1.3f;
        }
    }
}
