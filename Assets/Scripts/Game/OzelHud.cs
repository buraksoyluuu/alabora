using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Ozel oyunun ekran parcalari: durum satiri ve cubugu, dumen isareti, Kaptan'in yatirma uyarisi.</summary>
    public class OzelHud
    {
        readonly GameRoot g; readonly RectTransform tuval; readonly Text durum, uyari, uyariAlt; readonly Text[] isaretler = new Text[4]; readonly Image[] oklar = new Image[4]; readonly Levha cubuk; readonly GameObject kok, uyariKok; float nabiz;
        static readonly Color Sicak = new Color(0.72f, 0.16f, 0.08f), Dolu = new Color(0.86f, 0.42f, 0.12f);
        public OzelHud(GameRoot root, Transform p, RectTransform kokTuval)
        {
            g = root; tuval = kokTuval; RectTransform k = UIKit.Rect("OzelOyun", p); UIKit.Stretch(k); kok = k.gameObject; Vector2 orta = new Vector2(0.5f, 0.5f), ust = new Vector2(0f, 1f);
            cubuk = Levha.Koy("Durum", k, LevhaTur.Cubuk, Dolu, 5f); UIKit.Place(cubuk.rectTransform, ust, new Vector2(16f, -66f), new Vector2(172f, 14f));
            durum = UIKit.Vur(UIKit.LabelAt(k, "", 19, ust, new Vector2(17f, -42f), new Vector2(190f, 22f), TextAnchor.MiddleLeft)); durum.color = Pal.UiYazi;
            for (int i = 0; i < isaretler.Length; i++) { RectTransform ik = UIKit.Rect("YerIsareti", kokTuval); ik.anchorMin = ik.anchorMax = Vector2.zero; ik.pivot = orta; ik.sizeDelta = new Vector2(96f, 44f); oklar[i] = UIKit.Ikon(ik, Ik.Nisan, orta, new Vector2(0f, 10f), 20f, Pal.UiVurgu); isaretler[i] = UIKit.Vur(UIKit.LabelAt(ik, "", 15, orta, new Vector2(0f, -10f), new Vector2(96f, 18f))); isaretler[i].color = Pal.UiYazi; ik.transform.SetAsFirstSibling(); }
            RectTransform u = UIKit.Rect("Yatirma", k); u.anchorMin = u.anchorMax = orta; u.pivot = orta; u.sizeDelta = new Vector2(420f, 80f); u.anchoredPosition = new Vector2(0f, 78f); uyariKok = u.gameObject;
            uyari = UIKit.Vur(UIKit.LabelAt(u, "", 44, orta, new Vector2(0f, 12f), new Vector2(420f, 50f))); uyariAlt = UIKit.Vur(UIKit.LabelAt(u, "", 18, orta, new Vector2(0f, -22f), new Vector2(420f, 22f))); uyariAlt.color = Pal.UiYazi; Goster(false);
        }
        void Goster(bool v) { Ac(kok, v); if (!v) { foreach (Text t in isaretler) Ac(t.transform.parent.gameObject, false); Ac(uyariKok, false); } }
        public void Kapat() { Goster(false); }
        static void Ac(GameObject o, bool v) { if (o.activeSelf != v) o.SetActive(v); }
        static void Yaz(Text t, string s) { if (t.text != s) t.text = s; }

        public void Tick(PlayerController pl, float udt)
        {
            OzelMotor o = g.ozel; bool v = o != null && !g.dronGorus.Acik; Goster(v); if (!v) return; nabiz += udt;
            float d; bool sicak; Yaz(durum, o.Durum(out d, out sicak)); Ac(cubuk.gameObject, d >= 0f); if (d >= 0f) { cubuk.Doluluk(d); cubuk.Renk(sicak ? Sicak : Dolu); }
            for (int k = 0; k < isaretler.Length; k++)
            {
                Vector3 yer; string ad; bool isi, var = o.Isaret(k, out yer, out ad, out isi); GameObject kk = isaretler[k].transform.parent.gameObject; Ac(kk, var); if (!var) continue;
                // Ekrandaysa ustunde, degilse kenarda yonuyle
                Vector3 s = g.cam.WorldToViewportPoint(yer); float w = tuval.rect.width, h = tuval.rect.height, mx = 0.30f * w; s.x *= w; s.y *= h; float y = Mathf.Clamp(s.y, h * 0.42f, h * 0.74f), x = s.x; if (s.z < 0f) { x = Mathf.DeltaAngle(pl.yaw, Mathf.Atan2(yer.x - pl.transform.position.x, yer.z - pl.transform.position.z) * Mathf.Rad2Deg) > 0f ? w : 0f; y = h * (0.5f + 0.09f * k); }
                ((RectTransform)kk.transform).anchoredPosition = new Vector2(Mathf.Clamp(x, mx, w - mx), y); Yaz(isaretler[k], ad); Color ic = isi ? new Color(1f, 0.30f, 0.12f) : Pal.UiVurgu; if (oklar[k].color != ic) oklar[k].color = ic;
            }
            IsyanModel i = o.isyan; if (i == null) { Ac(uyariKok, false); return; }
            bool uy = i.Uyariyor || i.Yatiyor; Ac(uyariKok, uy); if (!uy) return;
            float a = Mathf.DeltaAngle(pl.yaw, i.Yon > 0f ? 90f : -90f), m = Mathf.Abs(a); string yon = m < 40f ? "^^^" : m > 140f ? "vvv" : a > 0f ? ">>>" : "<<<";
            Yaz(uyari, o.Tutunuyor ? "TUTUNDUN" : m < 40f || m > 140f ? yon + " TUTUN " + yon : a > 0f ? "TUTUN " + yon : yon + " TUTUN"); Yaz(uyariAlt, o.Tutunuyor ? "Ateş edebilirsin, yürüyemezsin" : i.Uyariyor ? "Kaptan gemiyi yatırıyor" : "");
            Color c = o.Tutunuyor ? Pal.UiYazi : Color.Lerp(new Color(0.95f, 0.30f, 0.12f), new Color(1f, 0.72f, 0.40f), 0.5f + 0.5f * Mathf.Sin(nabiz * 14f)); uyari.color = c; float b = o.Tutunuyor ? 0.8f : 1f + 0.05f * Mathf.Sin(nabiz * 14f); uyari.rectTransform.localScale = new Vector3(b, b, 1f);
        }
    }
}
