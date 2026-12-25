using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>
    /// DRON kamerasi: gemiye egik acidan bakan, havada hafifce salinan askeri kamera. Oyun ayni sahnede surer;
    /// askerler o an ne yapiyorsa o gorunur, boylari degistirilmez. Parmakla gezdirilir, iki parmakla yakinlastirilir.
    /// </summary>
    public class DronGorus
    {
        public const float Yukseklik = 17f, IsaretSure = 10f; const float EnGenis = 48f, EnDar = 15f, Egiklik = 58f;
        float t, sallan, tarama; public float yaw; public bool Acik { get; private set; } public float Pay { get; private set; }
        public bool Termal; public float Yakin = 1f; public bool BombaVar; public Vector3 Merkez; Vector3 hedef; readonly Dictionary<Enemy, float> bakis = new Dictionary<Enemy, float>();
        public float Fov { get { return EnGenis / Yakin; } } public const float EnYakin = EnGenis / EnDar;

        public void Ac(GameRoot g, bool bomba)
        {
            Acik = true; t = 0f; yaw = Mathf.Round(g.player.yaw / 90f) * 90f; Yakin = 1f; BombaVar = bomba; Termal = GercekDunya.Acik && GercekDunya.I.karart > 0.5f; bakis.Clear();
            hedef = g.player.transform.position + Quaternion.Euler(0f, g.player.yaw, 0f) * Vector3.forward * 7f; Enemy yk = null; float en = 900f; for (int i = 0; i < g.enemies.Count; i++) { Enemy e = g.enemies[i]; if (!e.Alive) continue; float d = (e.transform.position - g.player.transform.position).sqrMagnitude; if (d < en) { en = d; yk = e; } } if (yk != null) hedef = Vector3.Lerp(g.player.transform.position, yk.transform.position, 0.8f); Sinirla(g);   // kamera en yakin askerin ustunde acilir Merkez = hedef;
        }
        public void Kapat(GameRoot g) { Acik = false; Pay = 0f; Shader.SetGlobalVector("_AlTermal", Vector4.zero); }
        void Sinirla(GameRoot g) { float w = g.level != null ? g.level.halfW : 5f, l = g.level != null ? g.level.halfL : 16f; hedef = new Vector3(Mathf.Clamp(hedef.x, -w, w), 0f, Mathf.Clamp(hedef.z, -l, l)); }
        /// <summary>Parmak hareketi (pt): tuttugun yer parmaginla gelir.</summary>
        public void Gez(GameRoot g, Vector2 pt) { float k = 2f * Yukseklik * Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad) / 390f * 1.15f; hedef -= Quaternion.Euler(0f, yaw, 0f) * new Vector3(pt.x * k, 0f, pt.y * k / Mathf.Sin(Egiklik * Mathf.Deg2Rad)); Sinirla(g); }
        public void Yaklas(float k) { Yakin = Mathf.Clamp(Yakin * k, 1f, EnYakin); }
        public bool Birak(GameRoot g)
        {
            if (!BombaVar || !Acik || t < 0.4f) return false; BombaVar = false; Vector3 p = new Vector3(Merkez.x, 13f, Merkez.z) - g.world.GravityDir * 0f;
            ElBombasi.At(g, p, Vector3.down * 9f, true); g.audioHub.Play(Sfx.DronBirak, 0.9f); return true;
        }

        /// <summary>Oyuncu kamerasindan sonra cagrilir ve onu ezer.</summary>
        public void Ciz(GameRoot g, float udt)
        {
            t += udt; sallan += udt; float k = Mathf.Clamp01(t / 0.35f); k = k * k * (3f - 2f * k); Pay = k; Transform c = g.cam.transform; Merkez = Vector3.Lerp(Merkez, hedef, 1f - Mathf.Exp(-14f * udt));
            Quaternion y = Quaternion.Euler(0f, yaw, 0f); float ger = Yukseklik / Mathf.Tan(Egiklik * Mathf.Deg2Rad); Vector3 titre = new Vector3(Mathf.Sin(sallan * 1.3f) * 0.16f + Mathf.Sin(sallan * 7.1f) * 0.012f, Mathf.Sin(sallan * 0.9f) * 0.12f, Mathf.Cos(sallan * 1.1f) * 0.14f);
            Vector3 yer = Merkez - y * Vector3.forward * ger + Vector3.up * Yukseklik + titre; Quaternion q = Quaternion.LookRotation(Merkez - yer + titre * 0.4f) * Quaternion.Euler(0f, 0f, Mathf.Sin(sallan * 0.8f) * 0.5f);
            c.SetPositionAndRotation(Vector3.Lerp(c.position, yer, k), Quaternion.Slerp(c.rotation, q, k)); g.cam.fieldOfView = Mathf.Lerp(g.cam.fieldOfView, Fov, k);
            float g_ = Mathf.Clamp01((k - 0.45f) / 0.4f); Shader.SetGlobalVector("_AlTermal", new Vector4(Termal ? g_ : 0f, g_, GercekDunya.Acik ? Mathf.Lerp(0.55f, 6.5f, GercekDunya.I.Karanlik) : 0f, 0f)); if (g_ >= 1f) Isaretle(g, udt);
        }
        /// <summary>Goruntude yarim saniye kalan asker isaretlenir; isaret, siperin arkasinda bile 10 saniye gorunur.</summary>
        void Isaretle(GameRoot g, float udt)
        {
            tarama -= udt; if (tarama > 0f) return; tarama = 0.1f; int yeni = 0;
            for (int i = 0; i < g.enemies.Count; i++)
            {
                Enemy e = g.enemies[i]; if (!e.Alive) continue; Vector3 v = g.cam.WorldToViewportPoint(e.Center); if (v.z < 0f || v.x < 0.03f || v.x > 0.97f || v.y < 0.03f || v.y > 0.97f) continue;
                float s; bakis.TryGetValue(e, out s); s += 0.1f; bakis[e] = s; if (s < 0.45f) continue; if (!e.Isaretli) yeni++; e.isaretT = IsaretSure;
            }
            if (yeni > 0) { g.audioHub.Play(Sfx.Click, 0.35f); g.Say(Sayac.Dron, yeni); }
        }
    }
}
