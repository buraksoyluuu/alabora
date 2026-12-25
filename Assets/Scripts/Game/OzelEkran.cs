using System;
using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>OZEL OYUN ekrani: solda modlar, sagda secili modun bolumu, gorevi ve odulu.</summary>
    public partial class UIManager
    {
        readonly Button[] modBtn = new Button[Kart8]; readonly Text[] modAlt = new Text[Kart8]; readonly Image[] modKilit = new Image[Kart8]; const int Kart8 = OzelKurali.Adet + 1, Akin_ = OzelKurali.Adet; Text winBaslik, ozAd, ozNot, ozBolum, ozGorev, ozOdul, ozKural; Button winEv, loseEv, ozGeri, ozIleri, ozOyna; Levha ozFoto; int ozMod, ozNo;
        /// <summary>Sonuc ekranindan: ozel oyunda mod listesine, yoksa ana menuye.</summary>
        void EveDon() { if (g.Ozel) g.OzeleDon(); else g.ToMenu(); }

        void BuildOzel()
        {
            Transform p = Panel(ScreenId.Ozel, "Ozel", Gercek.Var ? 0.80f : 1f); Baslik(p, "ÖZEL OYUN", 36, TopLeft, new Vector2(82f, -15f), new Vector2(240f, 44f), TextAnchor.MiddleLeft); Geri(p, g.OpenOyna);
            for (int i = 0; i < modBtn.Length; i++)
            {
                int k = i; Button b = UIKit.Btn(p, i == Akin_ ? "AKIN" : OzelKurali.Ad[i], C, new Vector2(-255f + i % 2 * 160f, 93f - i / 2 * 71f), new Vector2(153f, 65f), Click(() => ModSec(k)), 23); modBtn[i] = b; Levha l = (Levha)b.targetGraphic; l.tur = LevhaTur.Foto; l.kesik = 10f; l.karartma = 0.42f; l.color = Pal.UiDim; l.Foto("ozel_" + i);
                Text t = b.GetComponentInChildren<Text>(); t.alignment = TextAnchor.MiddleLeft; t.rectTransform.offsetMin = new Vector2(12f, 23f); t.rectTransform.offsetMax = new Vector2(-10f, -8f); modAlt[i] = AltYazi(b.transform, "", 15, new Vector2(13f, 6f), new Vector2(128f, 18f)); modAlt[i].color = Pal.UiVurgu; modKilit[i] = UIKit.Ikon(b.transform, Ik.Kilit, new Vector2(1f, 1f), new Vector2(-11f, -10f), 17f, Pal.UiSoluk);
            }
            Levha s = Levha.Koy("Secili", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.84f), 14f); UIKit.Place(s.rectTransform, C, new Vector2(160f, -16f), new Vector2(344f, 280f)); Transform q = s.transform;
            ozFoto = Levha.Koy("Bolge", q, LevhaTur.Foto, Pal.UiDim, 9f); ozFoto.karartma = 0.4f; UIKit.Place(ozFoto.rectTransform, new Vector2(1f, 1f), new Vector2(-14f, -14f), new Vector2(96f, 62f));
            ozAd = Baslik(q, "", 32, TopLeft, new Vector2(18f, -14f), new Vector2(208f, 36f), TextAnchor.MiddleLeft); ozNot = UIKit.LabelAt(q, "", 15, TopLeft, new Vector2(18f, -52f), new Vector2(212f, 60f), TextAnchor.UpperLeft); ozNot.color = Pal.UiSoluk;
            ozGeri = UIKit.Btn(q, "", TopLeft, new Vector2(18f, -116f), new Vector2(54f, 48f), Click(() => NoDegis(-1)), 28); ozGeri.targetGraphic.color = Pal.UiDim; ozIleri = UIKit.Btn(q, "", new Vector2(1f, 1f), new Vector2(-18f, -116f), new Vector2(54f, 48f), Click(() => NoDegis(1)), 28); ozIleri.targetGraphic.color = Pal.UiDim; UIKit.Ikon(ozGeri.transform, Ik.Geri, C, Vector2.zero, 22f, Pal.UiYazi); UIKit.Ikon(ozIleri.transform, Ik.Geri, C, Vector2.zero, 22f, Pal.UiYazi).rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            ozBolum = Baslik(q, "", 30, Top, new Vector2(0f, -114f), new Vector2(186f, 34f)); ozKural = Baslik(q, "", 15, Top, new Vector2(0f, -147f), new Vector2(186f, 18f)); ozKural.color = Pal.UiVurgu;
            UIKit.Ikon(q, Ik.Gorev, new Vector2(0f, 0f), new Vector2(18f, 80f), 20f, Pal.UiVurgu); ozGorev = Baslik(q, "", 18, new Vector2(0f, 0f), new Vector2(46f, 78f), new Vector2(284f, 24f), TextAnchor.MiddleLeft);
            ozOyna = Simgeli(UIKit.Btn(q, "OYNA", new Vector2(0f, 0f), new Vector2(18f, 14f), new Vector2(194f, 58f), Yukle(() => ozMod == Akin_ ? GameConfig.SonsuzNo : OzelKurali.No(ozMod, ozNo), () => { if (ozMod == Akin_) g.SonsuzOyna(); else g.OzelOyna(ozMod, ozNo); }), 32), Ik.Oyna, true);
            UIKit.Ikon(q, Ik.Para, new Vector2(1f, 0f), new Vector2(-96f, 32f), 22f, Pal.UiVurgu); ozOdul = Baslik(q, "", 22, new Vector2(1f, 0f), new Vector2(-14f, 28f), new Vector2(78f, 30f), TextAnchor.MiddleRight);
        }

        void OzelDoldur() { ModSec(OzelKurali.Acik(g.save, g.save.ozelMod) ? g.save.ozelMod : 0); }
        public void ModSec(int m)
        {
            ozMod = m; if (m != Akin_) ozNo = g.save.OzelSira(m); if (g.Ozel && g.OzelModNo == m && g.wins + g.losses > 0 && g.OzelNo < ozNo - 1) ozNo = g.OzelNo;
            for (int i = 0; i < modBtn.Length; i++) { bool a = KartAcik(i); Levha l = (Levha)modBtn[i].targetGraphic; l.acik = a; l.Isik(i == m ? 1f : 0f); l.SetVerticesDirty(); modKilit[i].gameObject.SetActive(!a); modAlt[i].text = i == Akin_ ? (a ? "EN İYİ AKIN " + g.save.enIyiAkin : "6. BÖLÜMÜ BİTİR") : a ? (g.save.ozel[i] > 0 ? g.save.ozel[i] + " BÖLÜM GEÇTİN" : "YENİ") : OzelKurali.Acilis[i] + ". BÖLÜMÜ BİTİR"; modBtn[i].GetComponentInChildren<Text>().color = a ? Pal.UiYazi : Pal.UiSoluk; }
            OzelCiz();
        }
        bool KartAcik(int i) { return i == Akin_ ? g.save.unlocked > 6 : OzelKurali.Acik(g.save, i); }
        void NoDegis(int d) { ozNo = Mathf.Clamp(ozNo + d, 1, g.save.OzelSira(ozMod)); OzelCiz(); }
        void OzelCiz()
        {
            bool ak = ozMod == Akin_; ozGeri.gameObject.SetActive(!ak); ozIleri.gameObject.SetActive(!ak);
            if (ak)
            {
                bool kc = KartAcik(Akin_); ozAd.text = "AKIN"; ozNot.text = "Kariyerin. Akınlar bitmez, her beşinde Kaptan daha güçlü döner."; ozBolum.text = KariyerKurali.Rutbeler[g.save.Rutbe]; ozKural.text = g.save.enIyiAkin > 0 ? "EN İYİ AKIN " + g.save.enIyiAkin : ""; ozGorev.text = "DAYANABİLDİĞİN KADAR DAYAN"; ozOdul.text = CpKurali.Akin + "/AKIN"; ozOyna.interactable = kc; ozOyna.GetComponentInChildren<Text>().text = kc ? "OYNA" : "KİLİTLİ"; ozFoto.Foto("bolum_7"); return;
            }
            bool a = OzelKurali.Acik(g.save, ozMod); LevelCfg c = g.cfg.Bolum(OzelKurali.No(ozMod, ozNo)); bool ilk = ozNo > g.save.ozel[ozMod]; ozAd.text = OzelKurali.Ad[ozMod]; ozNot.text = OzelKurali.Not[ozMod]; ozBolum.text = "BÖLÜM " + ozNo; string kr = OzelKurali.KuralAd(ozNo); ozKural.text = c.hedef == Hedef.KaptanAvi ? "KAPTAN BÖLÜMÜ" + (kr != "" ? ", " + kr : "") : kr != "" ? kr : ilk ? "" : "GEÇİLDİ";
            ozGorev.text = Metin.Buyuk(OzelKurali.HedefAd(c)); ozOdul.text = "+" + OzelKurali.Cp(ozNo, ilk, c.hedef == Hedef.KaptanAvi) + " CP"; ozGeri.interactable = ozNo > 1; ozIleri.interactable = ozNo < g.save.OzelSira(ozMod); ozOyna.interactable = a; ozOyna.GetComponentInChildren<Text>().text = a ? "OYNA" : "KİLİTLİ"; ozFoto.Foto(c.mekan == 2 ? "kuzey" : "bolum_" + (c.mekan == 0 ? ozNo % 5 : 6 + ozNo % 5));
        }

        /// <summary>Kazandin ekrani: siradaki bolumun gorevi hemen gorunur.</summary>
        void OzelSonuc()
        {
            int n = g.OzelNo; LevelCfg s = g.cfg.Bolum(OzelKurali.No(g.OzelModNo, n + 1)); winBaslik.text = OzelKurali.Ad[g.OzelModNo] + "  " + n; nextBtn.gameObject.SetActive(true); nextBtn.GetComponentInChildren<Text>().text = "BÖLÜM " + (n + 1); winKart.Goster(false); Doldur(winSiradaki, -1, "", ""); for (int k = 0; k < 3; k++) winYildiz[k].color = k < g.sonYildiz ? YildizDolu : YildizBos;
            winInfo.text = "Puan " + KariyerKurali.Sayi(g.puan.Toplam) + "   ·   " + Mathf.RoundToInt(g.levelTime) + " sn" + (g.ozel != null && g.ozel.enSeri >= 3 ? "   ·   en uzun seri " + g.ozel.enSeri : "") + "\nSıradaki: " + OzelKurali.HedefAd(s) + (OzelKurali.YeniKural(n + 1) ? ", yeni kural " + OzelKurali.KuralAd(n + 1) : ""); g.cfg.Bolum(g.levelIndex);
        }

        string OzelIpucu()
        {
            if (g.HasarAsti) return "İpucu: bu bölümde hasar sınırı var, siperden siperi geç";
            switch (g.ozel.mod)
            {
                case OzelMod.Isyan: return g.ozel.isyan.Sayi % 2 == 0 ? "İpucu: siren çalınca TUTUN'a bas, küpeşteye çarpma" : "İpucu: dümeni 2,5 saniye tut, gemi senin olsun";
                case OzelMod.TekMermi: return "İpucu: acele etme, ıskalayınca 1,5 saniye savunmasız kalırsın";
                case OzelMod.Batan: return "İpucu: vananın yanında 2 saniye dur, su 8 metre çekilir";
                case OzelMod.Fitil: return g.ozel.Kayip ? "Üç varil patladı. İpucu: hepsine koşma, EĞ ile yuvarla" : "İpucu: fitilli variller EĞ ile denize yuvarlanır";
                case OzelMod.Borda: return "İpucu: kırmızı yakıt varilleri botu 2,5 kat hızlı batırır";
                case OzelMod.Merdiven: return "İpucu: 45 hasar alınca basamak düşer, siperden çık ve geri gir";
                default: return "İpucu: dürbünü kısa kısa aç, her düşman pili biraz doldurur";
            }
        }
    }
}
