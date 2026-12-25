using System;
using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Arayuz kodla kurulur. Olcu birimi pt: referans 844x390 (iPhone 12 yatay).</summary>
    public static class UIKit
    {
        public const float MinTouch = 44f;
        static Font font;

        public static Font Font
        {
            get
            {
                if (font == null) font = Resources.Load<Font>("Yazi/BarlowSemiCondensed");
                if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);
                return font;
            }
        }

        static Font sert;
        /// <summary>Tersane levhasi yazisi: basliklar ve dugmeler.</summary>
        public static Font Sert { get { if (sert == null) sert = Resources.Load<Font>("Yazi/BigShoulders"); return sert != null ? sert : Font; } }
        /// <summary>Yaziyi sert yazi tipine cevirir ve sacin ustunde okunsun diye koyu iz verir.</summary>
        public static Text Vur(Text t) { t.font = Sert; Iz(t); return t; }
        public static Text Iz(Text t) { Shadow g = t.gameObject.AddComponent<Shadow>(); g.effectColor = new Color(0f, 0f, 0f, 0.85f); g.effectDistance = new Vector2(1f, -1.4f); return t; }

        static readonly Sprite[] ikon = new Sprite[25];
        /// <summary>Tek dokudaki simgeler (5 sutun, 102 px adim).</summary>
        public static Image Ikon(Transform p, Ik n, Vector2 anchor, Vector2 pos, float boy, Color c)
        {
            Image i = Box("Simge", p, c); Place(i.rectTransform, anchor, pos, new Vector2(boy, boy)); int k = (int)n;
            if (ikon[k] == null) { Texture2D t = Resources.Load<Texture2D>("Arayuz/ikon"); if (t == null) { i.enabled = false; return i; } float o = t.width / 512f; ikon[k] = Sprite.Create(t, new Rect((k % 5 * 102 + 4) * o, (512 - (k / 5 * 102 + 98)) * o, 94f * o, 94f * o), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect); }
            i.sprite = ikon[k]; i.type = Image.Type.Simple; return i;
        }
        public static Image Resim2(Transform p, string ad, Vector2 anchor, Vector2 pos, Vector2 boy)
        {
            Image i = Box(ad, p, Color.white); Place(i.rectTransform, anchor, pos, boy); i.preserveAspect = true; Texture2D t = Resources.Load<Texture2D>("Arayuz/" + ad); if (t == null) { i.enabled = false; return i; }
            i.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect); i.type = Image.Type.Simple; return i;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = Layers.UI;
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Place(RectTransform r, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = anchor;
            r.anchoredPosition = pos; r.sizeDelta = size;
        }

        public static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(0.5f, 0.5f);
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }

        public static Image Box(string name, Transform parent, Color c, bool raycast = false)
        {
            RectTransform r = Rect(name, parent);
            Image img = r.gameObject.AddComponent<Image>();
            img.color = c; img.raycastTarget = raycast;
            return img;
        }

        static Sprite kose, daire;
        /// <summary>Yumusak koseli kutu (ya da daire); doku yoksa duz kutu kalir.</summary>
        public static void Yuvarla(Image img, bool tam = false)
        {
            if (!Gercek.Var) return;
            if (kose == null)
            {
                Texture2D a = Gercek.Doku("yuvarlak"), b = Gercek.Doku("daire");
                kose = Sprite.Create(a, new Rect(0f, 0f, a.width, a.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(14f, 14f, 14f, 14f));
                daire = Sprite.Create(b, new Rect(0f, 0f, b.width, b.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            }
            img.sprite = tam ? daire : kose; img.type = tam ? Image.Type.Simple : Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1.4f;
        }

        public static void Resim(Image img, string doku)
        {
            Texture2D t = Gercek.Doku(doku);
            img.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect); img.type = Image.Type.Simple;
        }

        public static Text Label(string name, Transform parent, string s, int size, Color c, TextAnchor align = TextAnchor.MiddleCenter)
        {
            RectTransform r = Rect(name, parent);
            Text t = r.gameObject.AddComponent<DilMetin>();
            t.font = Font; t.text = s; t.fontSize = size; t.color = c; t.alignment = align;
            t.raycastTarget = false; t.supportRichText = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 8; t.resizeTextMaxSize = size;   // tasma olmaz
            return t;
        }

        public static Text LabelAt(Transform parent, string s, int size, Vector2 anchor, Vector2 pos, Vector2 boxSize,
                                   TextAnchor align = TextAnchor.MiddleCenter)
        {
            Text t = Label("Yazi", parent, s, size, Color.white, align);
            Place(t.rectTransform, anchor, pos, boxSize);
            return t;
        }

        public static Button Btn(Transform parent, string s, Vector2 anchor, Vector2 pos, Vector2 size, Action onClick, int fontSize = 20)
        {
            size = new Vector2(Mathf.Max(size.x, MinTouch), Mathf.Max(size.y, MinTouch));
            Levha img = Levha.Koy("Dugme " + s, parent, LevhaTur.Plaka, Pal.UiButton, Mathf.Clamp(Mathf.Min(size.x, size.y) * 0.2f, 8f, 18f), true);
            Place(img.rectTransform, anchor, pos, size);
            Button b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img; ColorBlock cb = b.colors; cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f); cb.disabledColor = new Color(0.62f, 0.62f, 0.62f, 1f); b.colors = cb;
            Basma bs = img.gameObject.AddComponent<Basma>(); bs.l = img; bs.b = b;
            Text t = Vur(Label("Yazi", img.transform, s, fontSize, Pal.UiYazi));
            Stretch(t.rectTransform);
            t.rectTransform.offsetMin = new Vector2(8f, 3f);
            t.rectTransform.offsetMax = new Vector2(-8f, -3f);
            if (onClick != null) b.onClick.AddListener(() => onClick());
            return b;
        }

        public static Slider SliderAt(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, float min, float max, float value,
                                      Action<float> onChange)
        {
            GameObject go = DefaultControls.CreateSlider(new DefaultControls.Resources());
            go.name = "Surgu";
            Prims.SetLayer(go, Layers.UI);
            RectTransform r = (RectTransform)go.transform;
            r.SetParent(parent, false);
            Place(r, anchor, pos, new Vector2(size.x, Mathf.Max(size.y, MinTouch)));
            Image[] imgs = go.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < imgs.Length; i++) imgs[i].color = new Color(0f, 0f, 0f, 0f);   // Unity'nin duz parcalari gorunmez kalir, dokunma alani onlarda
            Levha yuva = Levha.Koy("Yuva", go.transform, LevhaTur.Cubuk, Pal.UiVurgu, 5f); Place(yuva.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size.x, 22f)); yuva.transform.SetAsFirstSibling();
            Slider sl = go.GetComponent<Slider>();
            sl.minValue = min; sl.maxValue = max; sl.wholeNumbers = false; sl.value = value; go.AddComponent<SurguGosterge>().Kur(sl, yuva);
            if (onChange != null) sl.onValueChanged.AddListener(v => onChange(v));
            return sl;
        }
    }

    public enum Ik { Egme, Nisan, Mermi, Comel, Zipla, Dron, Yildiz, Dur, Geri, Oyna, Harita, Rutbe, Degis, Ayar, Kilit, Tekrar, Ev, Kapat, Kamera, Bomba, Gorev, Para, Silah, Kisi, Telsiz }

    /// <summary>Sessizce degisen (kayittan gelen) deger de cubukta gorunsun.</summary>
    public class SurguGosterge : MonoBehaviour
    {
        Slider s; Levha l; public void Kur(Slider a, Levha b) { s = a; l = b; }
        void OnEnable() { Yaz(); } void LateUpdate() { Yaz(); }
        void Yaz() { if (s != null) l.Doluluk(Mathf.InverseLerp(s.minValue, s.maxValue, s.value)); }
    }
}
