using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Ozel oyunun ekran parcalari: durum satiri ve cubugu, dumen isareti, Kaptan'in yatirma uyarisi.</summary>
    public class OzelHud
    {
        readonly GameRoot g; readonly RectTransform tuval; readonly Text durum; readonly Text[] isaretler = new Text[4]; readonly Image[] oklar = new Image[4]; readonly Levha cubuk; readonly GameObject kok;
        static readonly Color Sicak = new Color(0.72f, 0.16f, 0.08f), Dolu = new Color(0.86f, 0.42f, 0.12f);
        public OzelHud(GameRoot root, Transform p, RectTransform kokTuval)
        {
            g = root; tuval = kokTuval; RectTransform k = UIKit.Rect("OzelOyun", p); UIKit.Stretch(k); kok = k.gameObject; Vector2 orta = new Vector2(0.5f, 0.5f), ust = new Vector2(0f, 1f);
            cubuk = Levha.Koy("Durum", k, LevhaTur.Cubuk, Dolu, 5f); UIKit.Place(cubuk.rectTransform, ust, new Vector2(16f, -66f), new Vector2(172f, 14f));
            Levha dz = Levha.Koy("DurumZemin", k, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.72f), 6f); UIKit.Place(dz.rectTransform, ust, new Vector2(12f, -41f), new Vector2(180f, 24f));
            durum = UIKit.Vur(UIKit.LabelAt(k, "", 19, ust, new Vector2(17f, -42f), new Vector2(190f, 22f), TextAnchor.MiddleLeft)); durum.color = Pal.UiYazi;
            for (int i = 0; i < isaretler.Length; i++) { RectTransform ik = UIKit.Rect("YerIsareti", kokTuval); ik.anchorMin = ik.anchorMax = Vector2.zero; ik.pivot = orta; ik.sizeDelta = new Vector2(96f, 44f); Levha iz = Levha.Koy("Zemin", ik, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.72f), 5f); UIKit.Place(iz.rectTransform, orta, new Vector2(0f, -10f), new Vector2(92f, 19f)); oklar[i] = UIKit.Ikon(ik, Ik.Nisan, orta, new Vector2(0f, 10f), 20f, Pal.UiVurgu); isaretler[i] = UIKit.Vur(UIKit.LabelAt(ik, "", 15, orta, new Vector2(0f, -10f), new Vector2(96f, 18f))); isaretler[i].color = Pal.UiYazi; ik.transform.SetAsFirstSibling(); }
            Goster(false);
        }
        void Goster(bool v) { Ac(kok, v); if (!v) { foreach (Text t in isaretler) Ac(t.transform.parent.gameObject, false); } }
        public void Kapat() { Goster(false); }
        static void Ac(GameObject o, bool v) { if (o.activeSelf != v) o.SetActive(v); }
        static void Yaz(Text t, string s) { if (t.text != s) t.text = s; }

        public void Tick(PlayerController pl, float udt)
        {
            OzelMotor o = g.ozel; bool v = o != null && !g.dronGorus.Acik; Goster(v); if (!v) return;
            float d; bool sicak; Yaz(durum, o.Durum(out d, out sicak)); Ac(cubuk.gameObject, d >= 0f); if (d >= 0f) { cubuk.Doluluk(d); cubuk.Renk(sicak ? Sicak : Dolu); }
            for (int k = 0; k < isaretler.Length; k++)
            {
                Vector3 yer; string ad; bool isi, var = o.Isaret(k, out yer, out ad, out isi); GameObject kk = isaretler[k].transform.parent.gameObject; Ac(kk, var); if (!var) continue;
                // Ekrandaysa ustunde, degilse kenarda yonuyle
                Vector3 s = g.cam.WorldToViewportPoint(yer); float w = tuval.rect.width, h = tuval.rect.height, mx = 0.38f * w; s.x *= w; s.y *= h; float y = Mathf.Clamp(s.y, h * 0.50f, h * 0.70f), x = s.x; if (s.z < 0f) { x = Mathf.DeltaAngle(pl.yaw, Mathf.Atan2(yer.x - pl.transform.position.x, yer.z - pl.transform.position.z) * Mathf.Rad2Deg) > 0f ? w : 0f; y = h * (0.5f + 0.09f * k); }
                ((RectTransform)kk.transform).anchoredPosition = new Vector2(Mathf.Clamp(x, mx, w - mx), y); Yaz(isaretler[k], ad); Color ic = isi ? new Color(1f, 0.30f, 0.12f) : Pal.UiVurgu; if (oklar[k].color != ic) oklar[k].color = ic;
            }
            IsyanModel i = o.isyan; if (i == null || !i.Uyariyor && !i.Yatiyor) return;
            float a = Mathf.DeltaAngle(pl.yaw, i.Yon > 0f ? 90f : -90f), m = Mathf.Abs(a); string yon = m < 40f ? "^^^" : m > 140f ? "vvv" : a > 0f ? ">>>" : "<<<";
            if (o.Tutunuyor) g.ui.hud.Duyurular.Kal(DuyuruTur.Haber, "TUTUNDUN", "Ateş edebilirsin, yürüyemezsin");
            else g.ui.hud.Duyurular.Kal(DuyuruTur.Tehlike, m < 40f || m > 140f ? yon + "  TUTUN  " + yon : a > 0f ? "TUTUN  " + yon : yon + "  TUTUN", "Kaptan gemiyi yatırıyor");
        }
    }
}
