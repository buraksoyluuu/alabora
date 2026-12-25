using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Ozel oyunun ekran parcalari: durum satiri ve cubugu, dumen isareti, Kaptan'in yatirma uyarisi.</summary>
    public class OzelHud
    {
        readonly GameRoot g; readonly RectTransform tuval; readonly Text durum, isaret, uyari, uyariAlt; readonly Levha cubuk; readonly Image ok; readonly GameObject kok, isaretKok, uyariKok; float nabiz;
        static readonly Color Sicak = new Color(0.72f, 0.16f, 0.08f), Dolu = new Color(0.86f, 0.42f, 0.12f);
        public OzelHud(GameRoot root, Transform p, RectTransform kokTuval)
        {
            g = root; tuval = kokTuval; RectTransform k = UIKit.Rect("OzelOyun", p); UIKit.Stretch(k); kok = k.gameObject; Vector2 orta = new Vector2(0.5f, 0.5f), ust = new Vector2(0f, 1f);
            cubuk = Levha.Koy("Durum", k, LevhaTur.Cubuk, Dolu, 5f); UIKit.Place(cubuk.rectTransform, ust, new Vector2(16f, -66f), new Vector2(172f, 14f));
            durum = UIKit.Vur(UIKit.LabelAt(k, "", 19, ust, new Vector2(17f, -42f), new Vector2(190f, 22f), TextAnchor.MiddleLeft)); durum.color = Pal.UiYazi;
            RectTransform ik = UIKit.Rect("DumenIsareti", kokTuval); ik.anchorMin = ik.anchorMax = Vector2.zero; ik.pivot = orta; ik.sizeDelta = new Vector2(96f, 44f); isaretKok = ik.gameObject; ok = UIKit.Ikon(ik, Ik.Nisan, orta, new Vector2(0f, 10f), 20f, Pal.UiVurgu); isaret = UIKit.Vur(UIKit.LabelAt(ik, "", 15, orta, new Vector2(0f, -10f), new Vector2(96f, 18f))); isaret.color = Pal.UiYazi; isaretKok.transform.SetAsFirstSibling();
            RectTransform u = UIKit.Rect("Yatirma", k); u.anchorMin = u.anchorMax = orta; u.pivot = orta; u.sizeDelta = new Vector2(420f, 80f); u.anchoredPosition = new Vector2(0f, 78f); uyariKok = u.gameObject;
            uyari = UIKit.Vur(UIKit.LabelAt(u, "", 44, orta, new Vector2(0f, 12f), new Vector2(420f, 50f))); uyariAlt = UIKit.Vur(UIKit.LabelAt(u, "", 18, orta, new Vector2(0f, -22f), new Vector2(420f, 22f))); uyariAlt.color = Pal.UiYazi; Goster(false);
        }
        void Goster(bool v) { Ac(kok, v); if (!v) { Ac(isaretKok, false); Ac(uyariKok, false); } }
        public void Kapat() { Goster(false); }
        static void Ac(GameObject o, bool v) { if (o.activeSelf != v) o.SetActive(v); }
        static void Yaz(Text t, string s) { if (t.text != s) t.text = s; }

        public void Tick(PlayerController pl, float udt, float olcek)
        {
            OzelMotor o = g.ozel; bool v = o != null && !g.dronGorus.Acik; Goster(v); if (!v) return; nabiz += udt;
            float d; bool sicak; Yaz(durum, o.Durum(out d, out sicak)); Ac(cubuk.gameObject, d >= 0f); if (d >= 0f) { cubuk.Doluluk(d); cubuk.Renk(sicak ? Sicak : Dolu); }
            IsyanModel i = o.isyan; if (i == null) { Ac(isaretKok, false); Ac(uyariKok, false); return; }

            // Dumen: ekrandaysa ustunde, degilse kenarda
            bool acik = i.DumenAcik && o.DumenUzak > OzelMotor.DumenMenzil; Ac(isaretKok, acik);
            if (acik)
            {
                Vector3 s = g.cam.WorldToScreenPoint(o.dumenYer + Vector3.up * 1.9f); float w = Screen.width, h = Screen.height, mx = 0.30f * w, y = Mathf.Clamp(s.y, h * 0.42f, h * 0.74f), x = s.x; if (s.z < 0f) { x = Mathf.DeltaAngle(pl.yaw, Mathf.Atan2(o.dumenYer.x - pl.transform.position.x, o.dumenYer.z - pl.transform.position.z) * Mathf.Rad2Deg) > 0f ? w : 0f; y = h * 0.5f; }
                ((RectTransform)isaretKok.transform).anchoredPosition = new Vector2(Mathf.Clamp(x, mx, w - mx), y) / Mathf.Max(0.01f, olcek); Yaz(isaret, (x < mx ? "< " : "") + "DÜMEN " + Mathf.RoundToInt(o.DumenUzak) + " M" + (x > w - mx ? " >" : ""));
            }
            bool uy = i.Uyariyor || i.Yatiyor; Ac(uyariKok, uy); if (!uy) return;
            float a = Mathf.DeltaAngle(pl.yaw, i.Yon > 0f ? 90f : -90f), m = Mathf.Abs(a); string yon = m < 40f ? "^^^" : m > 140f ? "vvv" : a > 0f ? ">>>" : "<<<";
            Yaz(uyari, o.Tutunuyor ? "TUTUNDUN" : m < 40f || m > 140f ? yon + " TUTUN " + yon : a > 0f ? "TUTUN " + yon : yon + " TUTUN"); Yaz(uyariAlt, o.Tutunuyor ? "Ateş edebilirsin, yürüyemezsin" : i.Uyariyor ? "Kaptan gemiyi yatırıyor" : "");
            Color c = o.Tutunuyor ? Pal.UiYazi : Color.Lerp(new Color(0.95f, 0.30f, 0.12f), new Color(1f, 0.72f, 0.40f), 0.5f + 0.5f * Mathf.Sin(nabiz * 14f)); uyari.color = c; float b = o.Tutunuyor ? 0.8f : 1f + 0.05f * Mathf.Sin(nabiz * 14f); uyari.rectTransform.localScale = new Vector3(b, b, 1f);
        }
    }
}
