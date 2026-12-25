using UnityEngine;

namespace Alabora
{
    /// <summary>Bomba basili tutulurken havadaki yol, dusecegi yer ve alandaki asker sayisi. Cizilen yol ile atilan bomba ayni hesaptir.</summary>
    public class BombaYay
    {
        const int N = 22, Y = 4; readonly Transform[] nokta = new Transform[N + Y]; Transform halka, dolu, uc, direk, kok; public int Asker { get; private set; } public Vector3 Yer { get; private set; } public bool Indi { get; private set; }
        public BombaYay(Transform ust)
        {
            if (!Gercek.Var) return; kok = new GameObject("BombaYayi").transform; kok.SetParent(ust, false);
            for (int i = 0; i < nokta.Length; i++) { nokta[i] = Gercek.Dortgen("Nokta", kok, "isilti", true, i < N ? new Color(1f, 0.70f, 0.28f, 1f) : new Color(0.45f, 0.85f, 1f, 1f)).transform; nokta[i].gameObject.AddComponent<Parilti>(); }
            halka = Halka("Halka", new Color(1f, 0.80f, 0.36f), 0.055f, 0.10f); dolu = Halka("HalkaDolu", new Color(1f, 0.16f, 0.06f), 0.09f, 0.24f); direk = Gercek.Dortgen("Direk", kok, "isilti", true, new Color(1f, 0.62f, 0.24f, 0.9f)).transform; uc = Gercek.Dortgen("Uc", kok, "isilti", true, new Color(1f, 0.85f, 0.5f, 1f)).transform; uc.gameObject.AddComponent<Parilti>(); kok.gameObject.SetActive(false);
        }
        /// <summary>Birim capli keskin halka: kenar cizgisi parlak, ici hafif boyali, dort yonde centik.</summary>
        Transform Halka(string ad, Color c, float kalin, float ic)
        {
            GameObject go = new GameObject(ad); go.transform.SetParent(kok, false); const int S = 64; Vector3[] v = new Vector3[S * 8]; Color[] r = new Color[S * 8]; Vector2[] u = new Vector2[S * 8]; int[] t = new int[S * 12];
            for (int i = 0; i < S; i++)
            {
                float a = i * Mathf.PI * 2f / S, b = (i + 1) * Mathf.PI * 2f / S; Vector3 A = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.5f, B = new Vector3(Mathf.Sin(b), 0f, Mathf.Cos(b)) * 0.5f; float k = 1f - kalin * (i % 16 == 0 || i % 16 == 15 ? 3.2f : 1f); int n = i * 8, m = i * 12;
                v[n] = A; v[n + 1] = B; v[n + 2] = B * k; v[n + 3] = A * k; v[n + 4] = A * k; v[n + 5] = B * k; v[n + 6] = B * 0.02f; v[n + 7] = A * 0.02f; for (int j = 0; j < 8; j++) { u[n + j] = new Vector2(0.5f, 0.5f); r[n + j] = new Color(c.r, c.g, c.b, j < 4 ? 0.95f : j < 6 ? ic : 0.02f); }
                for (int j = 0; j < 2; j++) { int o = n + j * 4, q = m + j * 6; t[q] = o; t[q + 1] = o + 1; t[q + 2] = o + 2; t[q + 3] = o; t[q + 4] = o + 2; t[q + 5] = o + 3; }
            }
            Mesh h = new Mesh(); h.vertices = v; h.colors = r; h.uv = u; h.triangles = t; h.RecalculateBounds(); go.AddComponent<MeshFilter>().sharedMesh = h; Gercek.Ciz(go, Gercek.Isilti("daire", false)); return go.transform;
        }
        public void Ciz(PlayerController p, bool v)
        {
            GameRoot g = GameRoot.I; if (!v) { Asker = 0; Indi = false; if (g.ui.hud != null) g.ui.hud.BombaBilgi(-1, false); } if (kok == null) return; if (kok.gameObject.activeSelf != v) kok.gameObject.SetActive(v); if (!v) return;
            Vector3 o = p.BombaCikis, h = p.BombaHiz, son = o, once = o; float sure = p.BombaSure; bool indi = false; RaycastHit k;
            for (int i = 0; i < N; i++)
            {
                if (indi) { nokta[i].gameObject.SetActive(false); continue; } Vector3 q = ElBombasi.Yol(o, h, sure * 1.08f * (i + 1) / N); Vector3 u = q - once; if (Physics.SphereCast(once, 0.09f, u.normalized, out k, u.magnitude, Layers.LevelMask)) { indi = true; q = son = k.point; }
                nokta[i].gameObject.SetActive(true); nokta[i].position = q; nokta[i].localScale = Vector3.one * Mathf.Clamp((q - p.EyePos).magnitude * 0.028f, 0.10f, 0.52f); once = q;   // uzaktaki nokta da ayni boyda gorunur
            }
            float R = ElBombasi.Alan + p.donanim.patlamaAlan * 0.6f; Indi = indi; Yer = son; Asker = 0; if (indi) for (int i = 0; i < g.enemies.Count; i++) if (g.enemies[i].Alive && (g.enemies[i].Center - son).magnitude < R) Asker++;
            float nb = 1f + 0.03f * Mathf.Sin(Time.unscaledTime * 9f); halka.gameObject.SetActive(indi && Asker == 0); dolu.gameObject.SetActive(indi && Asker > 0); uc.gameObject.SetActive(indi); direk.gameObject.SetActive(indi); float du = Mathf.Lerp(3.4f, 8f, (son - p.EyePos).magnitude / 22f); direk.position = son + Vector3.up * (du * 0.36f); direk.rotation = Quaternion.Euler(0f, p.yaw, 0f); direk.localScale = new Vector3(Mathf.Clamp((son - p.EyePos).magnitude * 0.03f, 0.22f, 0.7f), du, 1f); halka.position = dolu.position = son + Vector3.up * 0.09f;   // uzakta halka yandan gorunur: isik diregi yeri belli eder
            halka.localScale = Vector3.one * (R * 2f); dolu.localScale = Vector3.one * (R * 2f * nb); uc.position = son + Vector3.up * 0.15f; uc.localScale = Vector3.one * Mathf.Clamp((son - p.EyePos).magnitude * 0.07f, 0.4f, 1.4f);
            if (g.ui.hud != null) g.ui.hud.BombaBilgi(indi ? Asker : 0, indi && (p.AimPoint - son).magnitude < R * 0.7f);
            Vector3 s = g.world.SlideVector(); s.y = 0f; bool yuv = indi && s.magnitude > 0.05f; for (int i = 0; i < Y; i++) { nokta[N + i].gameObject.SetActive(yuv); if (yuv) { nokta[N + i].position = son + s.normalized * (0.22f * (i + 1)) + Vector3.up * 0.12f; nokta[N + i].localScale = Vector3.one * 0.24f; } }
        }
        public void Kapat() { if (kok != null) kok.gameObject.SetActive(false); }
    }
}
