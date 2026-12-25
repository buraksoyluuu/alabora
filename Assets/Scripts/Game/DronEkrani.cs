using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Dron kamerasinin ekrani: kose cizgileri, REC, yukseklik ve mesafe, pil, hedef kutulari; ayrica birinci sahista kalan isaretler.</summary>
    public class DronEkrani
    {
        class Kutu { public RectTransform rt; public Image[] c = new Image[8]; public Text ad; } readonly GameRoot g; readonly RectTransform tam, ekran, dugmeler; readonly List<Kutu> kutular = new List<Kutu>(); readonly Text rec, sol, sag, alt; readonly Image nokta, kumlanma, ben; readonly Levha pil; readonly Button termal, bomba; float sure, kum; Image isabetHalka;
        static readonly Color Acik = new Color(0.90f, 0.95f, 0.93f), Tehlike = new Color(1f, 0.32f, 0.20f), Altin = new Color(1f, 0.76f, 0.30f);
        static readonly string[] TurAd = { "", "KALKAN", "MIKNATIS", "", "NİŞANCI", "KAPTAN", "KOMUTAN" };

        public DronEkrani(GameRoot root, Transform tamEkran, Transform guvenli)
        {
            g = root; tam = (RectTransform)tamEkran; ekran = UIKit.Rect("DronEkrani", tamEkran); UIKit.Stretch(ekran); kumlanma = UIKit.Box("Kumlanma", ekran, new Color(1f, 1f, 1f, 0.07f)); UIKit.Stretch(kumlanma.rectTransform); kumlanma.sprite = Kum(); kumlanma.type = Image.Type.Tiled; kumlanma.pixelsPerUnitMultiplier = 0.5f;
            if (Gercek.Var) { Image k = UIKit.Box("Kenar", ekran, new Color(0f, 0f, 0f, 1f)); UIKit.Stretch(k.rectTransform); UIKit.Resim(k, "kenar"); }
            for (int i = 0; i < 4; i++) for (int k = 0; k < 2; k++) { Vector2 a = new Vector2(i % 2 == 0 ? 0.27f : 0.73f, i < 2 ? 0.12f : 0.86f); Image q = Cizgi(ekran, k == 0 ? new Vector2(30f, 1.5f) : new Vector2(1.5f, 30f), 0.65f); UIKit.Place(q.rectTransform, a, Vector2.zero, q.rectTransform.sizeDelta); q.rectTransform.pivot = new Vector2(i % 2, i < 2 ? 0f : 1f); }
            for (int i = 0; i < 4; i++) { Image q = Cizgi(ekran, i < 2 ? new Vector2(16f, 1.5f) : new Vector2(1.5f, 16f), 0.85f); q.rectTransform.anchoredPosition = i < 2 ? new Vector2(i == 0 ? -19f : 19f, 0f) : new Vector2(0f, i == 2 ? -19f : 19f); }
            ben = UIKit.Ikon(ekran, Ik.Oyna, new Vector2(0f, 0f), Vector2.zero, 16f, new Color(0.45f, 0.85f, 1f)); ben.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            dugmeler = UIKit.Rect("DronDugmeleri", guvenli); UIKit.Stretch(dugmeler); nokta = UIKit.Box("Rec", dugmeler, Tehlike); UIKit.Place(nokta.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -21f), new Vector2(11f, 11f)); UIKit.Yuvarla(nokta, true);
            rec = Yazi("", 19, new Vector2(0f, 1f), new Vector2(42f, -14f), new Vector2(150f, 24f), TextAnchor.MiddleLeft); sol = Yazi("", 16, new Vector2(0f, 1f), new Vector2(24f, -40f), new Vector2(180f, 66f), TextAnchor.UpperLeft); sag = Yazi("", 19, new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(260f, 24f), TextAnchor.MiddleCenter);
            alt = Yazi("Sürükle: gezdir   İki parmak: yakınlaştır", 15, new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(330f, 20f), TextAnchor.MiddleCenter); alt.color = Pal.UiSoluk;
            pil = Levha.Koy("Pil", dugmeler, LevhaTur.Cubuk, new Color(0.42f, 0.56f, 0.24f), 4f); UIKit.Place(pil.rectTransform, new Vector2(1f, 1f), new Vector2(-84f, -18f), new Vector2(120f, 18f));
            Button kapat = UIKit.Btn(dugmeler, "", new Vector2(1f, 1f), new Vector2(-14f, -12f), new Vector2(54f, 48f), () => { g.dron.Kapat(); g.audioHub.Play(Sfx.Click, 0.6f); }); kapat.targetGraphic.color = Pal.UiDim; UIKit.Ikon(kapat.transform, Ik.Kapat, new Vector2(0.5f, 0.5f), Vector2.zero, 22f, Pal.UiYazi);
            termal = UIKit.Btn(dugmeler, "TERMAL", new Vector2(0f, 0f), new Vector2(18f, 18f), new Vector2(136f, 58f), () => { g.dronGorus.Termal = !g.dronGorus.Termal; g.audioHub.Play(Sfx.Swap, 0.6f); }, 22); termal.targetGraphic.color = Pal.UiDim;
            bomba = UIKit.Btn(dugmeler, "BOMBA BIRAK", new Vector2(1f, 0f), new Vector2(-18f, 18f), new Vector2(178f, 66f), () => { if (g.dronGorus.Birak(g)) g.Haptic(1); }, 25);
            foreach (Button b in new[] { kapat, termal, bomba }) g.touch.blockers.Add((RectTransform)b.transform); ekran.gameObject.SetActive(false); dugmeler.gameObject.SetActive(false);
        }
        Text Yazi(string s, int p, Vector2 a, Vector2 y, Vector2 b, TextAnchor h) { Text t = UIKit.Vur(UIKit.LabelAt(dugmeler, s, p, a, y, b, h)); t.color = Acik; return t; }
        static Image Cizgi(Transform p, Vector2 b, float a) { Image q = UIKit.Box("Cizgi", p, new Color(Acik.r, Acik.g, Acik.b, a)); UIKit.Place(q.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, b); return q; }
        static Sprite kumS;
        static Sprite Kum()
        {
            if (kumS != null) return kumS; const int n = 128; Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false); Color32[] c = new Color32[n * n]; System.Random r = new System.Random(3);
            for (int i = 0; i < c.Length; i++) { byte v = (byte)r.Next(256); c[i] = new Color32(v, v, v, (byte)(((i / n) % 4 == 0 ? 60 : 0) + r.Next(196))); }
            t.SetPixels32(c); t.Apply(false, true); t.wrapMode = TextureWrapMode.Repeat; kumS = Sprite.Create(t, new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect); return kumS;
        }
        Kutu Al(int n)
        {
            while (kutular.Count <= n) { Kutu k = new Kutu(); k.rt = UIKit.Rect("Hedef", tam); k.rt.anchorMin = k.rt.anchorMax = Vector2.zero; k.rt.pivot = new Vector2(0.5f, 0.5f); for (int i = 0; i < 8; i++) { k.c[i] = UIKit.Box("K", k.rt, Acik); Vector2 a = new Vector2(i / 2 % 2, i / 4); UIKit.Place(k.c[i].rectTransform, a, Vector2.zero, i % 2 == 0 ? new Vector2(7f, 1.6f) : new Vector2(1.6f, 7f)); } k.ad = UIKit.Vur(UIKit.Label("Ad", k.rt, "", 13, Acik, TextAnchor.UpperCenter)); UIKit.Place(k.ad.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -17f), new Vector2(110f, 16f)); kutular.Add(k); } return kutular[n];
        }

        public bool Acik_ { get { return ekran.gameObject.activeSelf; } }
        public void Kapat() { ekran.gameObject.SetActive(false); dugmeler.gameObject.SetActive(false); for (int i = 0; i < kutular.Count; i++) kutular[i].rt.gameObject.SetActive(false); }
        public void Tick(float udt)
        {
            bool v = g.dronGorus.Acik && g.dronGorus.Pay > 0.7f; if (ekran.gameObject.activeSelf != v) { ekran.gameObject.SetActive(v); sure = 0f; } if (dugmeler.gameObject.activeSelf != v) dugmeler.gameObject.SetActive(v);
            if (v)
            {
                sure += udt; kum -= udt; if (kum <= 0f) { kum = 0.05f; kumlanma.rectTransform.offsetMin = new Vector2(-Random.Range(0f, 90f), -Random.Range(0f, 90f)); } nokta.enabled = Mathf.Repeat(sure, 1f) < 0.6f; int s = Mathf.FloorToInt(sure); Yaz(rec, "REC  00:" + s.ToString("00") + ":" + Mathf.FloorToInt((sure - s) * 25f).ToString("00"));
                float mes = (g.cam.transform.position - g.dronGorus.Merkez).magnitude; Yaz(sol, "YÜK  " + Mathf.RoundToInt(g.cam.transform.position.y - g.cfg.feel.seaLevel) + " m\nMES  " + mes.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " m\nYÖN  " + Mathf.RoundToInt(Mathf.Repeat(g.dronGorus.yaw, 360f)).ToString("000") + "   " + g.dronGorus.Yakin.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "x"); int n = 0; for (int i = 0; i < g.enemies.Count; i++) if (g.enemies[i].Alive) n++; Yaz(sag, n + " HEDEF");
                pil.Doluluk(g.dron.Doluluk); pil.Renk(g.dron.Doluluk < 0.3f ? new Color(0.78f, 0.15f, 0.09f) : new Color(0.42f, 0.56f, 0.24f)); Yaz(termal.GetComponentInChildren<Text>(), g.dronGorus.Termal ? "NORMAL" : "TERMAL"); bool b = g.dronGorus.BombaVar; if (bomba.gameObject.activeSelf != b) bomba.gameObject.SetActive(b); alt.enabled = sure < 4f;
                Vector3 bv = g.cam.WorldToViewportPoint(g.player.transform.position + Vector3.up); bool ic = bv.z > 0f && bv.x > 0f && bv.x < 1f && bv.y > 0f && bv.y < 1f; ben.enabled = ic; ben.rectTransform.anchoredPosition = new Vector2(bv.x * tam.rect.width, bv.y * tam.rect.height); ben.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f + g.dronGorus.yaw - g.player.yaw);
            }
            // Hedef kutulari: dronda herkes; dron kapaninca yalniz isaretli olanlar, siperin arkasinda da
            int k = 0; if (!g.dronGorus.Acik || v) for (int i = 0; i < g.enemies.Count; i++)
            {
                Enemy e = g.enemies[i]; if (!e.Alive || !v && !e.Isaretli) continue; Vector3 a = g.cam.WorldToViewportPoint(e.transform.position), u = g.cam.WorldToViewportPoint(e.transform.position + Vector3.up * e.cfg.height); if (a.z < 0.5f || a.x < -0.05f || a.x > 1.05f || u.y < 0f || a.y > 1f) continue;
                Kutu q = Al(k++); if (!q.rt.gameObject.activeSelf) q.rt.gameObject.SetActive(true); float w = tam.rect.width, h = tam.rect.height, by = Mathf.Max(v ? 26f : 16f, Mathf.Abs(u.y - a.y) * h * 1.12f); q.rt.anchoredPosition = new Vector2((a.x + u.x) * 0.5f * w, (a.y + u.y) * 0.5f * h); q.rt.sizeDelta = new Vector2(Mathf.Max(by * 0.55f, v ? 24f : 12f), by);
                bool gizli = !v && Physics.Linecast(g.cam.transform.position, e.Center, Layers.LevelMask); if (!v && !gizli) { q.rt.gameObject.SetActive(false); k--; continue; }
                Color c = e.kind == EnemyKind.Kaptan || e.kind == EnemyKind.Nisanci ? Tehlike : e.kind == EnemyKind.Komutan ? Altin : e.Kancali || e.Zipkinci ? new Color(1f, 0.62f, 0.25f) : Acik; c.a = v ? 0.9f : Mathf.Clamp01(e.isaretT * 0.6f) * 0.85f; for (int j = 0; j < 8; j++) q.c[j].color = c;
                q.ad.color = c; Yaz(q.ad, v && ((a.y + u.y) * 0.5f * h > h - 78f || (a.y + u.y) * 0.5f * h < 60f) ? "" : v ? (e.Tirmaniyor ? "TIRMANIYOR" : e.Zipkinci && e.kind == EnemyKind.Asker ? "ZIPKINCI" : e.Kancali ? "KANCALI" : TurAd[(int)e.kind]) : Mathf.RoundToInt((e.transform.position - g.player.transform.position).magnitude) + " m");
            }
            for (int i = k; i < kutular.Count; i++) if (kutular[i].rt.gameObject.activeSelf) kutular[i].rt.gameObject.SetActive(false);
        }
        static void Yaz(Text t, string s) { if (t.text != s) t.text = s; }
    }
}
