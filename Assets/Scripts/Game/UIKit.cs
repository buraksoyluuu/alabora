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
            Text t = r.gameObject.AddComponent<Text>();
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
            Image img = Box("Dugme " + s, parent, Pal.UiButton, true);
            Place(img.rectTransform, anchor, pos, size); Yuvarla(img);
            Button b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            Text t = Label("Yazi", img.transform, s, fontSize, Color.white);
            Stretch(t.rectTransform);
            t.rectTransform.offsetMin = new Vector2(6f, 4f);
            t.rectTransform.offsetMax = new Vector2(-6f, -4f);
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
            for (int i = 0; i < imgs.Length; i++)
            {
                Yuvarla(imgs[i], i == 2); if (i == 2) imgs[i].preserveAspect = true;
                imgs[i].color = i == 0 ? Pal.UiDim : (i == 1 ? Pal.UiButton : Color.white);
            }
            Slider sl = go.GetComponent<Slider>();
            sl.minValue = min; sl.maxValue = max; sl.wholeNumbers = false; sl.value = value;
            if (onChange != null) sl.onValueChanged.AddListener(v => onChange(v));
            return sl;
        }
    }
}
