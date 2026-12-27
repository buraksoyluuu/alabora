using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    public enum DuyuruTur { Ipucu, Haber, Tehlike }

    /// <summary>
    /// Oyun ici butun yazilar tek yerden: ustte tek levha (ipucu koyu cam, haber islak celik, tehlike seritli kirmizi celik) ve
    /// nisanin sag ustunde kazanc satirlari. Ayni yere iki yazi hic binmez: onemli olan digerinin yerini alir, digeri sirasini bekler.
    /// </summary>
    public class Duyuru
    {
        class Kayit { public DuyuruTur tur; public string ana, alt; public float sure, yas; }
        class Satir { public Levha l; public Text puan, ad; public float t, yas; public int deger; }
        readonly RectTransform kok; readonly Levha levha; readonly Text ana, alt; readonly RectTransform sol, sag; readonly Satir[] satir = new Satir[2]; readonly List<Kayit> sira = new List<Kayit>();
        Kayit simdi; string kalAna, kalAlt; float kalT, kalYas, nabiz; DuyuruTur kalTur;
        static readonly Color Kirmizi = new Color(0.56f, 0.085f, 0.05f), Celik = new Color(0.17f, 0.20f, 0.225f), Turuncu = new Color(1f, 0.62f, 0.24f);

        public Duyuru(Transform p)
        {
            Vector2 ust = new Vector2(0.5f, 1f), orta = new Vector2(0.5f, 0.5f);
            levha = Levha.Koy("Duyuru", p, LevhaTur.Plaka, Celik, 11f); kok = levha.rectTransform; UIKit.Place(kok, ust, new Vector2(0f, -45f), new Vector2(300f, 44f)); kok.pivot = new Vector2(0.5f, 1f);
            sol = Serit("SeritSol", new Vector2(0f, 0.5f), 1f); sag = Serit("SeritSag", new Vector2(1f, 0.5f), -1f);
            ana = UIKit.Vur(UIKit.LabelAt(kok, "", 30, orta, Vector2.zero, new Vector2(280f, 36f))); alt = UIKit.Vur(UIKit.LabelAt(kok, "", 17, orta, Vector2.zero, new Vector2(280f, 20f))); levha.gameObject.SetActive(false);
            for (int i = 0; i < satir.Length; i++)
            {
                Satir s = satir[i] = new Satir(); s.l = Levha.Koy("Kazanc", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.80f), 6f); s.l.isik = 1f; UIKit.Place(s.l.rectTransform, orta, Vector2.zero, new Vector2(150f, 24f)); s.l.rectTransform.pivot = new Vector2(0f, 0.5f);
                s.puan = UIKit.Vur(UIKit.LabelAt(s.l.transform, "", 21, new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(52f, 22f), TextAnchor.MiddleLeft)); s.puan.color = Turuncu; s.ad = UIKit.Vur(UIKit.LabelAt(s.l.transform, "", 17, new Vector2(0f, 0.5f), new Vector2(68f, 0f), new Vector2(120f, 22f), TextAnchor.MiddleLeft)); s.ad.color = Pal.UiYazi; s.l.gameObject.SetActive(false);
            }
        }
        RectTransform Serit(string ad, Vector2 capa, float yon) { Image i = UIKit.Resim2(kok, "serit", capa, new Vector2(7f * yon, 0f), new Vector2(26f, 30f)); i.name = ad; i.rectTransform.localScale = new Vector3(yon, 1f, 1f); if (yon < 0f) i.rectTransform.pivot = new Vector2(0f, 0.5f); return i.rectTransform; }

        /// <summary>Yon bildiren tehlike, gosterdigi yana dogru ok alir.</summary>
        static string Oklu(string s) { return s.StartsWith("SAĞ") ? s + "  >>>" : s.StartsWith("SOL") ? "<<<  " + s : s; }
        public void Soyle(DuyuruTur tur, string a, float sure)
        {
            if (tur == DuyuruTur.Tehlike) a = Oklu(a); Kayit k = new Kayit { tur = tur, ana = a, sure = sure };
            // Haberin hemen ardindan gelen ipucu onun alt satiri olur
            if (tur == DuyuruTur.Ipucu && simdi != null && simdi.tur != DuyuruTur.Ipucu && simdi.yas < 0.05f && simdi.alt == null) { simdi.alt = a; simdi.sure = Mathf.Max(simdi.sure, Mathf.Min(sure, 3.5f)); if (kalT <= 0f) Ciz(simdi.tur, simdi.ana, simdi.alt); return; }
            if (simdi == null || tur >= simdi.tur) { if (simdi != null && simdi.tur < tur && simdi.sure - simdi.yas > 1.2f) Bekle(simdi); Goster(k); return; }
            Bekle(k);
        }
        /// <summary>Bekleyenler: her turden en yenisi. Eskimis haber gosterilmez.</summary>
        void Bekle(Kayit k) { for (int i = sira.Count - 1; i >= 0; i--) if (sira[i].tur == k.tur) sira.RemoveAt(i); sira.Add(k); }
        void Goster(Kayit k) { simdi = k; k.yas = 0f; if (kalT <= 0f) Ciz(k.tur, k.ana, k.alt); }
        /// <summary>Durum surdukce her karede cagrilir (gemi yatiyor, tutundun). Digerleri altinda bekler.</summary>
        public void Kal(DuyuruTur tur, string a, string b) { if (kalT <= 0f || a != kalAna || b != kalAlt || tur != kalTur) { if (kalT <= 0f || tur != kalTur) kalYas = 0f; kalAna = a; kalAlt = b; kalTur = tur; Ciz(tur, a, b); } kalT = 0.12f; }
        public bool Bos { get { return simdi == null && kalT <= 0f; } }
        public string Yazi { get { return levha.gameObject.activeSelf ? DilMetin.HamMetin(ana) : ""; } }

        void Ciz(DuyuruTur t, string a, string b)
        {
            bool te = t == DuyuruTur.Tehlike, ip = t == DuyuruTur.Ipucu, iki = !string.IsNullOrEmpty(b); levha.gameObject.SetActive(true); levha.tur = ip ? LevhaTur.Cam : LevhaTur.Plaka; levha.color = ip ? new Color(1f, 1f, 1f, 0.86f) : te ? Kirmizi : Celik; levha.asinma = te ? 0.62f : 0.5f; levha.isik = te ? 0f : 1f;
            ana.fontSize = ana.resizeTextMaxSize = ip ? 19 : 30; ana.text = a; alt.text = iki ? b : ""; ana.color = ip ? Pal.UiYazi : te ? new Color(1f, 0.93f, 0.84f) : Pal.UiYazi; alt.color = te ? new Color(1f, 0.80f, 0.58f) : Pal.UiVurgu;
            float pay = te ? 88f : ip ? 34f : 48f, w = Mathf.Max(ana.preferredWidth, iki ? alt.preferredWidth : 0f), en = Mathf.Clamp(w + pay, 150f, 410f); bool sar = ip && w + pay > 450f; float boy = iki ? 60f : ip ? (sar ? 50f : 34f) : 42f;
            kok.sizeDelta = new Vector2(en, boy); UIKit.Place(ana.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(ip ? 6f : 0f, iki ? 11f : 0f), new Vector2(en - pay + (ip ? 2f : 16f), sar ? 42f : ip ? 26f : iki ? 32f : 34f)); UIKit.Place(alt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -16f), new Vector2(en - pay + 16f, 20f));
            sol.gameObject.SetActive(te); sag.gameObject.SetActive(te); sol.sizeDelta = sag.sizeDelta = new Vector2(26f, boy - 12f); levha.SetVerticesDirty();
        }

        /// <summary>Kazanc satiri. Puan once gelir, ayni karede gelen ad onun yanina yazilir.</summary>
        public void Kazanc(int puan, string ad)
        {
            Satir s = satir[0]; if (!(ad != "" && puan == 0 && s.t > 0f && s.yas < 0.05f && s.ad.text == "")) { Satir u = satir[1]; satir[1] = satir[0]; satir[0] = s = u; s.ad.text = ""; s.deger = puan; s.puan.text = puan > 0 ? "+" + puan : ""; }
            if (ad != "") s.ad.text = ad; s.t = 1.5f; s.yas = 0f; float pw = s.deger > 0 ? s.puan.preferredWidth + 8f : 0f, aw = s.ad.text != "" ? s.ad.preferredWidth + 4f : 0f; aw = Mathf.Min(aw, 150f);
            s.l.rectTransform.sizeDelta = new Vector2(16f + pw + aw + 8f, 24f); s.puan.rectTransform.sizeDelta = new Vector2(Mathf.Max(0f, pw - 3f), 22f); s.ad.rectTransform.sizeDelta = new Vector2(aw, 22f); s.ad.rectTransform.anchoredPosition = new Vector2(16f + pw, 0f); s.l.gameObject.SetActive(true); s.l.SetVerticesDirty();
        }

        public void Tick(float udt)
        {
            nabiz += udt; float yas; DuyuruTur t;
            if (kalT > 0f) { kalT -= Mathf.Min(udt, 0.05f); kalYas += udt; yas = kalYas; t = kalTur; if (kalT <= 0f) { if (simdi != null) Ciz(simdi.tur, simdi.ana, simdi.alt); else levha.gameObject.SetActive(false); } }
            else if (simdi != null)
            {
                simdi.yas += udt; if (simdi.yas > simdi.sure) { simdi = null; levha.gameObject.SetActive(false); if (sira.Count > 0) { Kayit k = sira[0]; for (int i = 1; i < sira.Count; i++) if (sira[i].tur > k.tur) k = sira[i]; sira.Remove(k); k.sure = Mathf.Min(k.sure, 3f); Goster(k); } }
                yas = simdi != null ? simdi.yas : 1f; t = simdi != null ? simdi.tur : DuyuruTur.Ipucu; for (int i = sira.Count - 1; i >= 0; i--) { sira[i].yas += udt; if (sira[i].tur != DuyuruTur.Ipucu && sira[i].yas > 2.5f) sira.RemoveAt(i); }
            }
            else { yas = 1f; t = DuyuruTur.Ipucu; }
            if (levha.gameObject.activeSelf)
            {
                // Tehlike levhasi vurarak oturur ve atar; haber yukaridan iner; ipucu sessizdir
                float g = Mathf.Clamp01(yas / 0.13f), k = t == DuyuruTur.Tehlike ? Mathf.Lerp(1.38f, 1f, g * g) + (g >= 1f ? 0.022f * Mathf.Sin(nabiz * 13f) : 0f) : 1f; kok.localScale = new Vector3(k, k, 1f);
                float y = t != DuyuruTur.Haber ? 0f : Mathf.Lerp(26f, 0f, 1f - (1f - g) * (1f - g)); kok.anchoredPosition = new Vector2(0f, -45f + y); if (t == DuyuruTur.Tehlike) levha.Renk(Color.Lerp(Kirmizi, new Color(0.86f, 0.17f, 0.06f), 0.5f + 0.5f * Mathf.Sin(nabiz * 13f)));
            }
            for (int i = 0; i < satir.Length; i++)
            {
                Satir s = satir[i]; if (s.t <= 0f) continue; s.t -= udt; s.yas += udt; if (s.t <= 0f) { s.l.gameObject.SetActive(false); s.ad.text = s.puan.text = ""; continue; }
                float g = Mathf.Clamp01(s.yas / 0.12f), c = Mathf.Clamp01(s.t / 0.25f); float yari = ((RectTransform)s.l.transform.parent).rect.width * 0.5f, x = Mathf.Min(56f, yari - 184f - s.l.rectTransform.sizeDelta.x); s.l.rectTransform.anchoredPosition = new Vector2(x + 22f * (1f - g), 33f + 27f * i);   // dar ekranda bomba dugmesine binmez
                float k = i == 0 ? Mathf.Lerp(1.25f, 1f, g) : 1f; s.l.rectTransform.localScale = new Vector3(k, k * c, 1f);
            }
        }
        public void Temizle() { simdi = null; sira.Clear(); kalT = 0f; levha.gameObject.SetActive(false); foreach (Satir s in satir) { s.t = 0f; s.ad.text = s.puan.text = ""; s.l.gameObject.SetActive(false); } }
        /// <summary>Kalici mesaj (Helikoptere kos) yerine yenisi gelsin.</summary>
        public void IpucuSil() { if (simdi != null && simdi.tur == DuyuruTur.Ipucu) { simdi = null; levha.gameObject.SetActive(false); } }
    }
}
