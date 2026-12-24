using UnityEngine;

namespace Alabora
{
    /// <summary>El bombasi atilmadan once gidecegi yay. Gemi yatikken inis yerinden sonra yuvarlanacagi yonu de gosterir.</summary>
    public class BombaYay
    {
        const int N = 22, Y = 5; readonly Transform[] nokta = new Transform[N + Y]; Transform halka, kok;
        public BombaYay(Transform ust)
        {
            if (!Gercek.Var) return; kok = new GameObject("BombaYayi").transform; kok.SetParent(ust, false);
            for (int i = 0; i < nokta.Length; i++) { nokta[i] = Gercek.Dortgen("Nokta", kok, "isilti", true, i < N ? new Color(1f, 0.62f, 0.25f, 1f) : new Color(0.45f, 0.85f, 1f, 1f)).transform; nokta[i].gameObject.AddComponent<Parilti>(); nokta[i].localScale = Vector3.one * (i < N ? 0.16f : 0.22f); }
            halka = Gercek.Dortgen("Halka", kok, "disk", true, new Color(0.85f, 0.30f, 0.08f, 0.6f)).transform; halka.localRotation = Quaternion.Euler(90f, 0f, 0f); halka.localScale = Vector3.one * (ElBombasi.Alan * 2f); kok.gameObject.SetActive(false);
        }
        public void Ciz(PlayerController p, bool v)
        {
            if (kok == null) return; if (kok.gameObject.activeSelf != v) kok.gameObject.SetActive(v); if (!v) return; Vector3 o = p.BombaCikis, h = p.BombaHiz, son = o, once = o; bool indi = false; int n = 0; RaycastHit k;
            for (int i = 0; i < N; i++)
            {
                Vector3 q = ElBombasi.Yol(o, h, (i + 1) * 0.075f); if (!indi && Physics.Linecast(once, q, out k, Layers.LevelMask)) { indi = true; q = k.point; son = q; }
                nokta[i].gameObject.SetActive(!indi || son == q); nokta[i].position = q; once = q; if (indi) { for (int j = i + 1; j < N; j++) nokta[j].gameObject.SetActive(false); n = i; break; }
            }
            halka.gameObject.SetActive(indi); if (indi) halka.position = son + Vector3.up * 0.06f; Vector3 s = GameRoot.I.world.SlideVector(); s.y = 0f; bool yuv = indi && s.magnitude > 0.05f;
            for (int i = 0; i < Y; i++) { nokta[N + i].gameObject.SetActive(yuv); if (yuv) nokta[N + i].position = son + s.normalized * (0.7f * (i + 1)) + Vector3.up * 0.12f; }
        }
        public void Kapat() { if (kok != null) kok.gameObject.SetActive(false); }
    }
}
