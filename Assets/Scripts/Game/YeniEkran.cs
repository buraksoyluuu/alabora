using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Akin arasi guc karti, bolum acilis yazisi, sirayla acilan zafer ekrani, az kaldi cubugu.</summary>
    public partial class UIManager
    {
        // ---------- Guc karti ----------

        GameObject gucKok; readonly Kart[] gucK = new Kart[3]; readonly OdulKutu[] gucO = new OdulKutu[3]; readonly CanvasGroup[] gucG = new CanvasGroup[3]; Text gucBas, gucAlt; int gucSecilen = -1; readonly int[] gucNo = new int[3]; float gucT, gucAcilis;   /* ates ederken acilan karta yanlislikla basilmasin */ public bool GucGorunur { get { return gucKok != null && gucKok.activeSelf; } }
        static Vector2 GucYeri(int i) { return new Vector2((i - 1) * 216f, -22f); }
        void BuildGuc()
        {
            Image s = UIKit.Box("GucKarti", panels[ScreenId.Game].transform, new Color(0.01f, 0.015f, 0.02f, 0.93f), true); UIKit.Stretch(s.rectTransform); s.rectTransform.offsetMin = new Vector2(-300f, -60f); s.rectTransform.offsetMax = new Vector2(300f, 60f); gucKok = s.gameObject;
            gucBas = Baslik(s.transform, "GÜCÜNÜ SEÇ", 40, C, new Vector2(0f, 152f), new Vector2(460f, 46f)); gucAlt = UIKit.Iz(UIKit.LabelAt(s.transform, "Bölüm bitene kadar senin", 16, C, new Vector2(0f, 118f), new Vector2(460f, 22f))); gucAlt.color = Pal.UiSoluk;
            for (int i = 0; i < 3; i++)
            {
                int k = i; Button b = UIKit.Btn(s.transform, "", C, GucYeri(i), new Vector2(196f, 232f), Click(() => GucBas(k)), 15); Levha l = (Levha)b.targetGraphic; l.tur = LevhaTur.Foto; l.kesik = 18f; l.karartma = 0.16f; l.color = Pal.UiDim; b.GetComponentInChildren<Text>().text = "";
                gucK[i] = new Kart(this, (RectTransform)b.transform); gucK[i].rt.pivot = C; gucO[i] = Odul_(gucK[i], 196f); gucO[i].acik.color = Pal.UiYazi; gucG[i] = b.gameObject.AddComponent<CanvasGroup>();
            }
            gucKok.SetActive(false);
        }
        public void GucAc(KosuGucu[] k)
        {
            gucSecilen = -1; gucT = 0f; gucAcilis = Time.unscaledTime; gucBas.text = "GÜCÜNÜ SEÇ"; gucKok.SetActive(true); gucKok.transform.SetAsLastSibling();
            for (int i = 0; i < 3; i++)
            {
                bool v = i < k.Length; gucK[i].Goster(v); if (!v) continue; int n = gucNo[i] = (int)k[i]; gucG[i].alpha = 1f; gucK[i].rt.anchoredPosition = GucYeri(i);
                gucO[i].ust.text = g.guc.sahip[n] > 0 ? "GÜÇLENİR" : "YENİ GÜÇ"; gucO[i].ad.text = KosuGucleri.Ad_[n]; gucO[i].acik.text = KosuGucleri.Not_[n]; gucO[i].foto.Foto(KosuGucleri.Foto[n]); gucK[i].Cevir(0.05f + 0.13f * i, 1);
            }
        }
        /// <summary>Testler ve dokunus ayni yoldan secer.</summary>
        public void GucBas(int i)
        {
            if (!GucGorunur || gucSecilen >= 0 || Time.unscaledTime - gucAcilis < 0.55f) return; for (int k = 0; k < 3; k++) gucK[k].Bitir(); gucSecilen = i; gucT = 0f; gucBas.text = KosuGucleri.Ad_[gucNo[i]]; g.GucSec(i); gucK[i].Cevir(0f, 2);
        }
        public void GucKapat() { if (gucKok != null) gucKok.SetActive(false); gucSecilen = -1; }
        void GucTick(float udt)
        {
            if (!GucGorunur || gucSecilen < 0) return; gucT += udt; float u = Mathf.Clamp01(gucT / 0.35f); u = u * u * (3f - 2f * u);
            for (int i = 0; i < 3; i++) if (i == gucSecilen) gucK[i].rt.anchoredPosition = Vector2.Lerp(GucYeri(i), new Vector2(0f, -22f), u); else gucG[i].alpha = 1f - u;
            if (gucT < 0.95f) return; GucKapat(); g.GucBitti(); g.ui.hud.Buyuk("AKIN GELİYOR", 0.9f);
        }
        /// <summary>Duraklat ekraninda bu kosunun gucleri.</summary>
        string GucListe()
        {
            string s = ""; for (int i = 0; i < KosuGucleri.Adet; i++) if (g.guc.sahip[i] > 0) s += (s == "" ? "" : "  ·  ") + KosuGucleri.Ad_[i] + (g.guc.sahip[i] > 1 ? " x2" : ""); return s;
        }

        // ---------- Bolum acilis yazisi ----------

        CanvasGroup acilisKok; Text acilisUst, acilisAd;
        void BuildAcilis()
        {
            RectTransform r = UIKit.Rect("AcilisYazi", safe); UIKit.Place(r, new Vector2(0f, 0f), new Vector2(34f, 34f), new Vector2(560f, 96f)); acilisKok = r.gameObject.AddComponent<CanvasGroup>(); acilisKok.blocksRaycasts = acilisKok.interactable = false;
            acilisUst = Baslik(r, "", 22, TopLeft, new Vector2(16f, -4f), new Vector2(540f, 28f), TextAnchor.MiddleLeft); acilisUst.color = Pal.UiVurgu; acilisAd = Baslik(r, "", 50, TopLeft, new Vector2(16f, -32f), new Vector2(540f, 58f), TextAnchor.MiddleLeft);
            Image c = UIKit.Box("Cizgi", r, Pal.UiVurgu); UIKit.Place(c.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(4f, 84f)); r.gameObject.SetActive(false);
        }
        public void AcilisYazi(string ust, string ad, float a)
        {
            if (acilisKok == null) return; bool v = ust != null && a > 0.01f; if (acilisKok.gameObject.activeSelf != v) acilisKok.gameObject.SetActive(v); if (!v) return;
            if (ad == "") { ad = ust; ust = ""; } if (acilisUst.text != ust) acilisUst.text = ust; if (acilisAd.text != ad) acilisAd.text = ad; acilisKok.alpha = a;
        }

        /// <summary>Ince ilerleme cizgisi.</summary>
        class Cubukcuk
        {
            readonly RectTransform dolu; readonly GameObject kok; readonly float w, h;
            public Cubukcuk(Transform p, Vector2 capa, Vector2 yer, Vector2 boy) { w = boy.x; h = boy.y; Image a = UIKit.Box("Yol", p, new Color(0f, 0f, 0f, 0.75f)); UIKit.Place(a.rectTransform, capa, yer, boy); kok = a.gameObject; Image d = UIKit.Box("Dolu", a.transform, Pal.UiVurgu); dolu = d.rectTransform; UIKit.Place(dolu, new Vector2(0f, 0.5f), new Vector2(1f, 0f), new Vector2(0f, h - 2f)); }
            public void Doluluk(float v) { dolu.sizeDelta = new Vector2((w - 2f) * Mathf.Clamp01(v), h - 2f); }
            public void Goster(bool v) { kok.SetActive(v); }
        }

        // ---------- Zafer sirasi ----------

        const int ZAdim = 14; float zT = -1f, yolA, yolB; int zYildiz, zSayim, zNo = -1; Cubukcuk winYol; System.Func<int, string> zBilgi;
        /// <summary>Odul tek tek acilir: yildizlar, puan ve CP, sonra siradaki silaha giden yol. Dugmeler hep calisir.</summary>
        void ZaferBasla(System.Func<int, string> bilgi)
        {
            zBilgi = bilgi; bool ayni = zNo == g.wins; zNo = g.wins; if (ayni || !Yenilik.Acik(Yeni.ZaferSirasi) || GameRoot.BotMode) { ZaferSon(); return; }
            zT = 0f; zYildiz = zSayim = 0; for (int k = 0; k < 3; k++) winYildiz[k].color = YildizBos; winInfo.text = bilgi(0); CpYaz(0f); winYol.Doluluk(yolA);
        }
        void CpYaz(float k) { int cp = Mathf.RoundToInt(g.bolumCp * k); winCp.text = "+" + KariyerKurali.Sayi(cp) + " CP" + (g.cpKatlandi ? "  (x2)" : ""); }
        void ZaferSon()
        {
            zT = -1f; for (int k = 0; k < 3; k++) { winYildiz[k].color = k < g.sonYildiz ? ZorRenk : YildizBos; winYildiz[k].rectTransform.localScale = Vector3.one; } if (zBilgi != null) winInfo.text = zBilgi(g.puan.Toplam); CpYaz(1f); winYol.Doluluk(yolB);
        }
        void ZaferTick(float udt)
        {
            if (zT < 0f) return; if (g.flow.Current != ScreenId.Win) { zT = -1f; return; } zT += udt; const float Y0 = 0.35f, YA = 0.34f; float son = Y0 + YA * g.sonYildiz + 0.05f;
            for (int k = 0; k < g.sonYildiz; k++)
            {
                float t = zT - Y0 - YA * k; if (t < 0f) break; if (k >= zYildiz) { zYildiz = k + 1; winYildiz[k].color = ZorRenk; g.audioHub.PlayPerde(Sfx.Can, 0.9f, 1f + 0.25f * k); g.Haptic(k == 2 ? 1 : 0); }
                float u = Mathf.Clamp01(t / 0.22f); winYildiz[k].rectTransform.localScale = Vector3.one * Mathf.Lerp(2.1f, 1f, 1f - (1f - u) * (1f - u));
            }
            int a = Mathf.Clamp(Mathf.FloorToInt((zT - son) / 0.055f), 0, ZAdim); if (a > zSayim) { zSayim = a; float k = a / (float)ZAdim; winInfo.text = zBilgi(Mathf.RoundToInt(g.puan.Toplam * k)); CpYaz(k); g.audioHub.PlayPerde(Sfx.Click, 0.5f, 0.9f + 0.8f * k); }
            float y = Mathf.Clamp01((zT - son - 0.9f) / 0.55f); winYol.Doluluk(Mathf.Lerp(yolA, yolB, y * y * (3f - 2f * y))); if (y >= 1f) { if (yolB > yolA) g.audioHub.PlayPerde(Sfx.Can, 0.6f, yolB >= 0.999f ? 1.6f : 1.2f); ZaferSon(); PuanIste(); }
        }
        /// <summary>App Store'un kendi puan penceresi: 5. ve 12. bolumde, uc yildizla gecince. Hic odul verilmez; kac kez gosterilecegine iOS karar verir.</summary>
        void PuanIste()
        {
            if (!PuanKurali.Sor(GameRoot.BotMode, Gelir.TestSurumu(Application.version), g.Sonsuz || g.Ozel, g.levelIndex, g.sonYildiz)) return;
#if UNITY_IOS && !UNITY_EDITOR
            Olcum.Olay("rating_ask", ("chapter", g.levelIndex + 1)); UnityEngine.iOS.Device.RequestStoreReview();
#endif
        }
        /// <summary>Siradaki buyuk odule kalan yol; hepsi alindiysa eldeki silahin ustaligi.</summary>
        void YolDoldur()
        {
            int b = Techizat.Biten(g.save), sr = Techizat.Siradaki(b); winSiradaki.kok.SetActive(true);
            if (sr >= 0 && !g.Ozel)
            {
                int ilk = b; while (ilk > 0 && Techizat.Siradaki(ilk - 1) == sr) ilk--; int kalan = sr + 1 - b; float boy = Mathf.Max(1, sr + 1 - ilk); Doldur(winSiradaki, sr, "SIRADAKİ BÜYÜK ÖDÜL", kalan == 1 ? "Son bölüm kaldı" : kalan + " bölüm kaldı"); yolB = (b - ilk) / boy; yolA = g.kazanilan >= 0 ? Mathf.Max(0f, yolB - 1f / boy) : yolB;
                if (kalan > 0 && yolB <= 0f) yolA = yolB = 0.03f; return;
            }
            if (!Yenilik.Acik(Yeni.Ustalik)) { winSiradaki.kok.SetActive(false); yolA = yolB = 0f; return; }
            int no = g.player.durumlar[Gercek.Var ? 2 : 0].tanim.no, n = g.save.iler.silahOlum[no], k = UstalikKurali.Kademe(n); winSiradaki.ust.text = "SİLAH USTALIĞI"; winSiradaki.ad.text = Cephane.Silahlar[no].ad; winSiradaki.acik.text = k >= UstalikKurali.Esik.Length ? "Bütün kademeler açık" : UstalikKurali.Ad[k + 1] + " için " + (UstalikKurali.Esik[k] - n); winSiradaki.foto.Foto("odul_gelistirme"); yolA = yolB = UstalikKurali.Yol(n);
        }

        // ---------- Az kaldi ----------

        Cubukcuk loseYol; float loseHedef, loseT = -1f;
        void AzKaldiDoldur()
        {
            float o = Yenilik.Acik(Yeni.AzKaldi) ? g.Ilerleme : -1f; bool v = o >= 0f && !g.HasarAsti; loseYol.Goster(v); if (!v) return;
            rutbeYazi.text = "%" + Mathf.FloorToInt(o * 100f) + "   " + AzKaldi.Yazi(o); loseHedef = o; loseT = 0f; loseYol.Doluluk(0f);
        }
        void AzKaldiTick(float udt) { if (loseT < 0f) return; loseT += udt; float u = Mathf.Clamp01((loseT - 0.25f) / 0.7f); loseYol.Doluluk(loseHedef * (1f - (1f - u) * (1f - u))); if (u >= 1f) loseT = -1f; }

        // ---------- Kurulum ----------

        Text pauseGuc;
        void YeniKur()
        {
            BuildGuc(); BuildAcilis(); winYol = new Cubukcuk(winSiradaki.kok.transform, new Vector2(0.5f, 0f), new Vector2(0f, 1f), new Vector2(200f, 5f));
            loseYol = new Cubukcuk(icerik[ScreenId.Lose], C, new Vector2(0f, 35f), new Vector2(262f, 6f)); pauseGuc = UIKit.Vur(UIKit.LabelAt(icerik[ScreenId.Pause], "", 15, C, new Vector2(0f, -150f), new Vector2(760f, 22f))); pauseGuc.color = Pal.UiVurgu;
        }
        void YeniTick(float udt) { GucTick(udt); ZaferTick(udt); AzKaldiTick(udt); }
        public void YeniBitir() { if (zT >= 0f) ZaferSon(); if (loseT >= 0f) { loseT = -1f; loseYol.Doluluk(loseHedef); } }
    }
}
