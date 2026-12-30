using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Alabora
{
    // 0.8.0 ekranlari: gorevler, cephanelik (silah, giyim, magaza), profil, dogum yili, dugme duzeni, bilgi ve soru kutulari.
    public partial class UIManager
    {
        // ---------- Ortak ----------

        Text bilgiYazi; GameObject bilgiKok; float bilgiT; GameObject soruKok; Text soruBas, soruMetin, soruEvetY, soruHayirY; Action soruEvet, soruHayir; Button soruHayirB; GameObject guncelKok; readonly List<Text> cpYazi = new List<Text>(); Vitrin vitrinCep, vitrinPro, vitrinMenu;
        public void Bilgi(string s) { if (bilgiYazi == null) return; bilgiYazi.text = s; bilgiT = 3.2f; bilgiKok.SetActive(true); bilgiKok.transform.SetAsLastSibling(); }
        public void Soru(string bas, string metin, string evet, string hayir, Action e, Action h) { soruBas.text = bas; soruMetin.text = metin; soruEvetY.text = evet; soruHayirY.text = hayir ?? ""; soruHayirB.gameObject.SetActive(hayir != null); soruEvet = e; soruHayir = h; soruKok.SetActive(true); soruKok.transform.SetAsLastSibling(); }
        public bool SoruAcik { get { return soruKok != null && soruKok.activeSelf; } }
        public void SoruCevap(bool evet) { if (!SoruAcik) return; soruKok.SetActive(false); Action a = evet ? soruEvet : soruHayir; soruEvet = soruHayir = null; if (a != null) a(); }
        public void Yenile() { if (g != null && g.flow != null && g.flow.Current != ScreenId.Game) Show(g.flow.Current); }
        public void Guncelle() { bool v = g.gelir.GuncellemeSart; if (guncelKok.activeSelf != v) guncelKok.SetActive(v); if (v) { guncelKok.transform.SetAsLastSibling(); if (g.flow.Current == ScreenId.Game) g.PauseGame(); } }

        Text CpKutu(Transform p, Vector2 capa, Vector2 yer) { Levha l = Levha.Koy("Cp", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.80f), 9f); UIKit.Place(l.rectTransform, capa, yer, new Vector2(126f, 42f)); UIKit.Ikon(l.transform, Ik.Para, Sol, new Vector2(10f, 0f), 22f, Pal.UiVurgu); Text t = Baslik(l.transform, "", 23, Sol, new Vector2(38f, 0f), new Vector2(82f, 28f), TextAnchor.MiddleLeft); cpYazi.Add(t); return t; }
        void CpYaz() { string s = KariyerKurali.Sayi(g.save.env.cp); for (int i = 0; i < cpYazi.Count; i++) cpYazi[i].text = s; }

        public Vitrin VitrinMenu { get { return vitrinMenu; } } public Vitrin VitrinProfil { get { return vitrinPro; } } public Vitrin VitrinCep { get { return vitrinCep; } }
        Button soruKapatB; /// <summary>Vazgec: hicbir sey secilmemis gibi pencere kapanir.</summary>
        public void SoruKapat() { soruKok.SetActive(false); }
        void BuildOrtak()
        {
            Image s = UIKit.Box("Soru", canvas.transform, new Color(0f, 0f, 0f, 0.72f), true); UIKit.Stretch(s.rectTransform); soruKok = s.gameObject; Levha k = Levha.Koy("Kutu", s.transform, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.95f), 18f); UIKit.Place(k.rectTransform, C, Vector2.zero, new Vector2(470f, 226f));
            soruBas = Baslik(k.transform, "", 34, Top, new Vector2(0f, -16f), new Vector2(350f, 42f)); soruMetin = UIKit.LabelAt(k.transform, "", 19, C, new Vector2(0f, 10f), new Vector2(420f, 76f)); soruMetin.color = Pal.UiYazi; Vector2 a = new Vector2(0.5f, 0f);
            Button h = UIKit.Btn(k.transform, "", a, new Vector2(-114f, 18f), new Vector2(210f, 56f), Click(() => SoruCevap(false)), 22), e = UIKit.Btn(k.transform, "", a, new Vector2(114f, 18f), new Vector2(210f, 56f), Click(() => SoruCevap(true)), 22); h.targetGraphic.color = Pal.UiDim; soruHayirB = h; soruHayirY = h.GetComponentInChildren<Text>(); soruEvetY = e.GetComponentInChildren<Text>(); soruKok.SetActive(false);
            Button kx = UIKit.Btn(k.transform, "", new Vector2(1f, 1f), new Vector2(-10f, -10f), new Vector2(46f, 44f), Click(SoruKapat)); kx.name = "SoruKapat"; kx.targetGraphic.color = Pal.UiDim; UIKit.Ikon(kx.transform, Ik.Kapat, C, Vector2.zero, 18f, Pal.UiYazi); soruKapatB = kx; Button bos = s.gameObject.AddComponent<Button>(); bos.transition = Selectable.Transition.None; bos.onClick.AddListener(() => { if (soruKapatB.gameObject.activeSelf) SoruKapat(); }); BuildIsim();
            Image gu = UIKit.Box("Guncelleme", canvas.transform, new Color(0.01f, 0.014f, 0.018f, 0.97f), true); UIKit.Stretch(gu.rectTransform); guncelKok = gu.gameObject; Baslik(gu.transform, "YENİ SÜRÜM GEREKLİ", 46, C, new Vector2(0f, 78f), new Vector2(560f, 56f)); UIKit.LabelAt(gu.transform, "Bu sürüm artık desteklenmiyor. Güncelleyince kaldığın yerden devam edersin; silahların, CP'n ve rekorların silinmez.", 19, C, new Vector2(0f, 14f), new Vector2(520f, 60f)); Simgeli(UIKit.Btn(gu.transform, "GÜNCELLE", C, new Vector2(0f, -68f), new Vector2(270f, 64f), Click(MagazaAc), 30), Ik.Oyna, true); guncelKok.SetActive(false);
            Levha b = Levha.Koy("Bilgi", canvas.transform, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.94f), 10f); UIKit.Place(b.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(500f, 48f)); bilgiYazi = UIKit.LabelAt(b.transform, "", 17, C, Vector2.zero, new Vector2(474f, 40f)); bilgiYazi.color = Pal.UiYazi; bilgiKok = b.gameObject; bilgiKok.SetActive(false);
        }
        public const string IosMagaza = "https://apps.apple.com/app/id", AndroidMagaza = "https://play.google.com/store/apps/details?id=com.kilimgames.alabora"; public static string IosNo = "6850707207";
        static void MagazaAc() { Application.OpenURL(Application.platform == RuntimePlatform.IPhonePlayer && IosNo.Length > 0 ? IosMagaza + IosNo : AndroidMagaza); }

        void OrtakTick(float udt)
        {
            IsimTick(udt); MagazaTick(udt); if (bilgiT > 0f) { bilgiT -= udt; if (bilgiT <= 0f) bilgiKok.SetActive(false); } if (g.flow == null) return; ScreenId id = g.flow.Current;
            if (vitrinCep != null) { vitrinCep.Goster(id == ScreenId.Cephanelik && sekme < 2); vitrinCep.Ciz(udt); } if (vitrinPro != null) { vitrinPro.Goster(id == ScreenId.Profil); vitrinPro.Ciz(udt); } if (vitrinMenu != null) { vitrinMenu.Goster(id == ScreenId.MainMenu && menuUc); vitrinMenu.Ciz(udt); }
            if (levelT > 0f) { levelT -= udt; if (levelT <= 0f || id != ScreenId.Win && id != ScreenId.Lose) levelKok.SetActive(false); }
        }

        // ---------- Ana menu ekleri ----------

        Button gorevBtn, profilBtn; Text profilAd, profilAlt; Levha profilYol; bool menuUc; Image menuKahraman; Image gorevIsaret; Text gorevSay;
        void MenuEkle(Transform p)
        {
            Simgeli(UIKit.Btn(p, "CEPHANELİK", Sol, new Vector2(26f, -60f), new Vector2(159f, 48f), Click(g.OpenCephanelik), 21), Ik.Silah); gorevBtn = Simgeli(UIKit.Btn(p, "GÖREVLER", Sol, new Vector2(197f, -60f), new Vector2(159f, 48f), Click(g.OpenGorev), 21), Ik.Gorev);
            gorevIsaret = UIKit.Box("Isaret", gorevBtn.transform, Pal.UiButton); UIKit.Place(gorevIsaret.rectTransform, new Vector2(1f, 1f), new Vector2(6f, 7f), new Vector2(25f, 25f)); UIKit.Yuvarla(gorevIsaret, true); gorevSay = UIKit.Vur(UIKit.Label("Say", gorevIsaret.transform, "", 17, Pal.UiYazi)); UIKit.Stretch(gorevSay.rectTransform);
            profilBtn = UIKit.Btn(p, "", new Vector2(1f, 0f), new Vector2(-16f, 14f), new Vector2(270f, 60f), Click(g.OpenProfil), 20); Levha l = (Levha)profilBtn.targetGraphic; l.tur = LevhaTur.Cam; l.color = new Color(1f, 1f, 1f, 0.90f); UIKit.Ikon(profilBtn.transform, Ik.Kisi, Sol, new Vector2(12f, 0f), 30f, Pal.UiVurgu);
            profilAd = Baslik(profilBtn.transform, "", 23, Sol, new Vector2(54f, 13f), new Vector2(206f, 26f), TextAnchor.MiddleLeft); DilMetin.Duz(profilAd); profilAlt = Baslik(profilBtn.transform, "", 14, Sol, new Vector2(54f, -6f), new Vector2(206f, 16f), TextAnchor.MiddleLeft); profilAlt.color = Pal.UiVurgu; profilYol = Levha.Koy("Yol", profilBtn.transform, LevhaTur.Cubuk, Pal.UiVurgu, 3f); UIKit.Place(profilYol.rectTransform, Sol, new Vector2(54f, -20f), new Vector2(204f, 9f)); CpKutu(p, new Vector2(1f, 1f), new Vector2(-16f, -14f));
        }
        void MenuDoldur()
        {
            SaveData s = g.save; profilAd.text = Isim(s); profilAlt.text = "LEVEL " + Level.Hesap(s.kariyer) + "   " + KariyerKurali.Rutbeler[s.Rutbe]; profilYol.Doluluk(Level.Yol(s.kariyer)); s.iler.Hazirla(GameRoot.Bugun); int b = s.iler.Bekleyen; gorevIsaret.gameObject.SetActive(b > 0); gorevSay.text = b.ToString(); CpYaz();
            // Giydigi bir sey varsa menude kendi askeri durur
            menuUc = vitrinMenu != null && (s.env.giyili[0] != 0 || s.env.giyili[1] != 6 || s.env.giyili[2] != 11 || s.env.secili[2] != 2); menuKahraman.gameObject.SetActive(!menuUc); if (vitrinMenu != null) { vitrinMenu.resim.gameObject.SetActive(menuUc); if (menuUc) vitrinMenu.Asker(s.env, -1); } Guncelle();
            if (g.gelir.GuncellemeOneri && !g.gelir.GuncellemeSart && !SoruAcik) { g.gelir.oneriGecildi = true; Soru("YENİ SÜRÜM VAR", "Yeni sürüm mağazada. Güncellemek kısa sürer, kayıtların yerinde kalır.", "GÜNCELLE", "SONRA", MagazaAc, null); }
        }

        // ---------- Gorevler ----------

        class Satir { public GameObject kok; public Text ad, say; public Levha dolu; public Button al; public Text alYazi; } readonly Satir[] gunS = new Satir[3], haftaS = new Satir[3], basS = new Satir[12]; Satir sandikS; GameObject gorevKok, basariKok; Button gorevSekme, basariSekme; Text gunNot; bool basariAcik;
        Satir SatirKur(Transform p, float x, float y, float w, float h, Action al)
        {
            Satir s = new Satir(); Levha c = Levha.Koy("Gorev", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.80f), 9f); UIKit.Place(c.rectTransform, C, new Vector2(x, y), new Vector2(w, h)); s.kok = c.gameObject; float bw = 82f; s.ad = Baslik(c.transform, "", 18, Sol, new Vector2(13f, h * 0.20f), new Vector2(w - bw - 30f, 22f), TextAnchor.MiddleLeft);
            s.dolu = Levha.Koy("Dolu", c.transform, LevhaTur.Cubuk, Pal.UiVurgu, 3f); UIKit.Place(s.dolu.rectTransform, Sol, new Vector2(13f, -h * 0.22f), new Vector2(w - bw - 100f, 10f)); s.say = Baslik(c.transform, "", 14, Sol, new Vector2(w - bw - 80f, -h * 0.22f), new Vector2(66f, 16f), TextAnchor.MiddleLeft); s.say.color = Pal.UiSoluk;
            s.al = UIKit.Btn(c.transform, "", new Vector2(1f, 0.5f), new Vector2(-5f, 0f), new Vector2(bw, Mathf.Max(44f, h - 10f)), Click(al), 19); s.alYazi = s.al.GetComponentInChildren<Text>(); return s;
        }
        static void SatirYaz(Satir s, string ad, int say, int hedef, bool alindi, string odul) { s.ad.text = ad; s.say.text = KariyerKurali.Sayi(Mathf.Min(say, hedef)) + " / " + KariyerKurali.Sayi(hedef); s.dolu.Doluluk(hedef <= 0 ? 0f : say / (float)hedef); bool h = say >= hedef && !alindi; s.al.interactable = h; s.alYazi.text = alindi ? "ALINDI" : (h ? "AL " + odul : odul); Levha l = (Levha)s.al.targetGraphic; l.color = h ? Pal.UiButton : Pal.UiDim; l.Isik(h ? 1f : 0f); s.alYazi.color = alindi ? Pal.UiSoluk : Pal.UiYazi; }

        void BuildGorev()
        {
            Transform p = Panel(ScreenId.Gorev, "Gorevler", Gercek.Var ? 0.82f : 1f); Baslik(p, "GÖREVLER", 36, TopLeft, new Vector2(82f, -15f), new Vector2(140f, 44f), TextAnchor.MiddleLeft); Geri(p, g.ToMenu); CpKutu(p, new Vector2(1f, 1f), new Vector2(-16f, -14f));
            gorevSekme = UIKit.Btn(p, "GÜNLÜK VE HAFTALIK", Top, new Vector2(-24f, -14f), new Vector2(174f, 44f), Click(() => { basariAcik = false; GorevDoldur(); }), 17); basariSekme = UIKit.Btn(p, "BAŞARILAR", Top, new Vector2(126f, -14f), new Vector2(116f, 44f), Click(() => { basariAcik = true; GorevDoldur(); }), 17); gorevRozet = RozetKur(gorevSekme.transform); basariRozet = RozetKur(basariSekme.transform);
            RectTransform a = UIKit.Rect("Gorev", p), b = UIKit.Rect("Basari", p); UIKit.Stretch(a); UIKit.Stretch(b); gorevKok = a.gameObject; basariKok = b.gameObject;
            Baslik(a, "GÜNLÜK", 20, C, new Vector2(-250f, 112f), new Vector2(130f, 24f), TextAnchor.MiddleLeft).color = Pal.UiVurgu; gunNot = Baslik(a, "", 14, C, new Vector2(-96f, 111f), new Vector2(170f, 20f), TextAnchor.MiddleRight); gunNot.color = Pal.UiSoluk; Baslik(a, "HAFTALIK", 20, C, new Vector2(74f, 112f), new Vector2(130f, 24f), TextAnchor.MiddleLeft).color = Pal.UiVurgu;
            for (int i = 0; i < 3; i++) { int k = i; gunS[i] = SatirKur(a, -162f, 72f - i * 62f, 308f, 56f, () => { if (g.save.iler.GunAl(g.save, k)) Odendi("daily"); }); haftaS[i] = SatirKur(a, 162f, 72f - i * 62f, 308f, 56f, () => { if (g.save.iler.HaftaAl(g.save, k)) Odendi("weekly"); }); }
            sandikS = SatirKur(a, 162f, -121f, 308f, 64f, () => { if (g.save.iler.SandikAl(g.save)) Odendi("chest"); }); gorevDegis = UIKit.Btn(a, "BİR GÖREVİ DEĞİŞTİR (REKLAM)", C, new Vector2(-162f, -121f), new Vector2(308f, 52f), Click(GorevDegis), 18); gorevDegis.targetGraphic.color = Pal.UiDim;
            for (int i = 0; i < 12; i++) { int k = i; basS[i] = SatirKur(b, i % 2 == 0 ? -162f : 162f, 102f - i / 2 * 51f, 308f, 48f, () => { if (g.save.iler.BasariAl(g.save, k)) Odendi("achievement"); }); }
        }
        Button gorevDegis; Text gorevRozet, basariRozet;
        /// <summary>Alinacak odul sayisi: dugmenin kosesinde turuncu yuvarlak.</summary>
        static Text RozetKur(Transform p) { Image i = UIKit.Box("Rozet", p, new Color(0.95f, 0.45f, 0.10f)); UIKit.Place(i.rectTransform, new Vector2(1f, 1f), new Vector2(5f, 6f), new Vector2(23f, 23f)); UIKit.Yuvarla(i, true); Text t = UIKit.Vur(UIKit.Label("Say", i.transform, "", 16, Pal.UiYazi)); UIKit.Stretch(t.rectTransform); return t; }
        static void Rozet(Text t, int n) { t.transform.parent.gameObject.SetActive(n > 0); t.text = n.ToString(); }
        /// <summary>Gorevler ekrani odul bekleyen sekmede acilir.</summary>
        public void GorevSekmeSec() { Ilerleme l = g.save.iler; basariAcik = l.BekleyenGorev == 0 && l.BekleyenBasari > 0; }
        void GorevDegis() { int k = -1; for (int i = 0; i < 3; i++) if (!g.save.iler.gunAl[i] && !g.save.iler.GunBitti(i)) { k = i; break; } if (k < 0 || g.save.iler.degisti) return; g.gelir.Odullu("swap_mission", () => { if (g.save.iler.Degistir(k)) { g.Kaydet(); Yenile(); } }); }
        void Odendi(string tur) { g.Kaydet(); g.audioHub.Play(Sfx.Odul, 0.8f); g.Haptic(1); Olcum.Olay("mission_claim", ("type", tur)); Yenile(); }
        void GorevDoldur()
        {
            CpYaz(); Ilerleme l = g.save.iler; gorevKok.SetActive(!basariAcik); basariKok.SetActive(basariAcik); int bg = l.BekleyenGorev, bb = l.BekleyenBasari; Rozet(gorevRozet, bg); Rozet(basariRozet, bb); gorevSekme.targetGraphic.color = basariAcik ? Pal.UiDim : Pal.UiButton; basariSekme.targetGraphic.color = basariAcik ? Pal.UiButton : Pal.UiDim;
            for (int i = 0; i < 3; i++) { GorevTanim a = Gorevler.Gunluk[l.gunNo[i]], b = Gorevler.Haftalik[l.haftaNo[i]]; SatirYaz(gunS[i], Metin.Buyuk(a.ad), l.gunSay[i], a.hedef, l.gunAl[i], a.cp + " CP"); SatirYaz(haftaS[i], Metin.Buyuk(b.ad), l.haftaSay[i], b.hedef, l.haftaAl[i], b.cp + " CP"); }
            int n = 0; for (int i = 0; i < 3; i++) if (l.haftaAl[i]) n++; SatirYaz(sandikS, "HAFTA SANDIĞI: ÜÇÜNÜ DE BİTİR", n, 3, l.sandik, Gorevler.SandikCp + " CP"); gunNot.text = l.seri > 0 ? l.seri + " GÜN ÜST ÜSTE" : "HER GÜN YENİLENİR"; bool dv = g.gelir.OdulluVar && !l.degisti && !(l.GunBitti(0) && l.GunBitti(1) && l.GunBitti(2)); gorevDegis.gameObject.SetActive(dv);
            for (int i = 0; i < 12; i++) { Gorevler.Basari b = Gorevler.Genel[i]; int k = Mathf.Min(l.basari[i], b.kademe.Length - 1); bool bitti = l.basari[i] >= b.kademe.Length; bool kiyafet = !bitti && k == b.kademe.Length - 1 && b.odulGiysi >= 0; SatirYaz(basS[i], b.ad + (bitti ? "" : "  " + (k + 1) + "/" + b.kademe.Length), l.sayac[(int)b.tur], b.kademe[k], bitti, kiyafet ? "GİYSİ" : b.cp[k] + " CP"); }
        }

        // ---------- Cephanelik ----------

        int sekme, yuva = 2, bakilan = 2, eklentiTur = -1, eklentiSec = -1, giysiTur, giysiSec; readonly Button[] sekmeB = new Button[3], solB = new Button[5], sagB = new Button[6], ekB = new Button[5]; readonly Text[] sagAlt = new Text[6]; readonly Image[] ekIsik = new Image[5]; readonly Levha[] olcu = new Levha[5]; readonly Text[] olcuY = new Text[5]; GameObject vitrinKok, olcuKok, ekKok, magazaKok; Text urunAd, urunNot, ekNot; Button ana, dene; Text anaY, deneY;  
        static readonly string[] YuvaAd = { "TABANCA", "POMPALI", "ANA SİLAH", "HAFİF", "ULTRA" }, OlcuAd = { "HASAR/SN", "MENZİL", "ŞARJÖR", "KOŞU", "İSABET" };

        void BuildCephanelik()
        {
            Transform p = Panel(ScreenId.Cephanelik, "Cephanelik", Gercek.Var ? 0.86f : 1f); Geri(p, g.CephaneliktenDon); CpKutu(p, new Vector2(1f, 1f), new Vector2(-16f, -14f)); string[] sa = { "SİLAH", "GİYİM", "MAĞAZA" };
            for (int i = 0; i < 3; i++) { int k = i; sekmeB[i] = UIKit.Btn(p, sa[i], Top, new Vector2((i - 1) * 130f - 28f, -14f), new Vector2(122f, 46f), Click(() => { sekme = k; eklentiTur = -1; CepDoldur(); }), 23); }
            RectTransform v = UIKit.Rect("Vitrin", p); UIKit.Stretch(v); vitrinKok = v.gameObject;
            for (int i = 0; i < 5; i++) { int k = i; solB[i] = UIKit.Btn(v, "", C, new Vector2(-264f, 104f - i * 52f), new Vector2(108f, 47f), Click(() => SolBas(k)), 17); }
            Levha z = cepZemin = Levha.Koy("Zemin", v, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.55f), 14f); UIKit.Place(z.rectTransform, C, new Vector2(-46f, 26f), new Vector2(316f, 204f)); vitrinCep = Vitrin.Kur(g, v, C, new Vector2(-46f, 26f), new Vector2(312f, 200f), 80f); if (vitrinCep != null) { vitrinCep.kadraj = 2; vitrinCep.resim.transform.SetSiblingIndex(0); } z.transform.SetSiblingIndex(0);
            urunAd = Baslik(v, "", 28, C, new Vector2(-46f, 112f), new Vector2(296f, 26f), TextAnchor.MiddleLeft); urunNot = UIKit.LabelAt(v, "", 15, C, new Vector2(-122f, 66f), new Vector2(144f, 64f), TextAnchor.UpperLeft); urunNot.color = Pal.UiVurgu;
            RectTransform o = UIKit.Rect("Olculer", v); UIKit.Stretch(o); olcuKok = o.gameObject; for (int i = 0; i < 5; i++) { float x = -174f + i * 64f; olcuY[i] = Baslik(o, "", 12, C, new Vector2(x, -52f), new Vector2(62f, 14f)); olcuY[i].color = Pal.UiSoluk; olcu[i] = Levha.Koy("Olcu", o, LevhaTur.Cubuk, Pal.UiVurgu, 3f); UIKit.Place(olcu[i].rectTransform, C, new Vector2(x, -65f), new Vector2(56f, 9f)); }
            RectTransform e = UIKit.Rect("Eklentiler", v); UIKit.Stretch(e); ekKok = e.gameObject; for (int i = 0; i < 5; i++) { int k = i; ekB[i] = UIKit.Btn(e, "", C, new Vector2(-174f + i * 64f, -104f), new Vector2(60f, 48f), Click(() => { eklentiTur = eklentiTur == k ? -1 : k; eklentiSec = -1; CepDoldur(); }), 13); }
            ekNot = UIKit.LabelAt(v, "", 15, C, new Vector2(-46f, -154f), new Vector2(320f, 40f)); ekNot.color = Pal.UiYazi;
            for (int i = 0; i < 6; i++) { int k = i; sagB[i] = UIKit.Btn(v, "", C, new Vector2(222f, 112f - i * 44.2f), new Vector2(204f, 44f), Click(() => SagBas(k)), 19); Text t = sagB[i].GetComponentInChildren<Text>(); t.alignment = TextAnchor.MiddleLeft; t.rectTransform.offsetMin = new Vector2(18f, 15f); sagAlt[i] = UIKit.LabelAt(sagB[i].transform, "", 12, Vector2.zero, new Vector2(18f, 5f), new Vector2(180f, 15f), TextAnchor.MiddleLeft); sagAlt[i].color = Pal.UiVurgu; kilitB[i] = UIKit.Ikon(sagB[i].transform, Ik.Kilit, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), 18f, Pal.UiSoluk); kilitB[i].gameObject.SetActive(false); }
            dene = UIKit.Btn(v, "", C, new Vector2(173f, -158f), new Vector2(106f, 50f), Click(DeneBas), 15); deneY = dene.GetComponentInChildren<Text>(); dene.targetGraphic.color = Pal.UiDim; ana = UIKit.Btn(v, "", C, new Vector2(222f, -158f), new Vector2(204f, 50f), Click(AnaBas), 23); anaY = ana.GetComponentInChildren<Text>();
            RectTransform m = UIKit.Rect("Magaza", p); UIKit.Stretch(m); magazaKok = m.gameObject; MagazaKur(m);
            UIKit.LabelAt(m, "Rastgele kutu yok: ne alıyorsan o gelir. CP silahları da oyunu bitirmeye yeter.", 14, C, new Vector2(-92f, -166f), new Vector2(460f, 20f), TextAnchor.MiddleLeft).color = Pal.UiSoluk; UIKit.Btn(m, "GERİ YÜKLE", C, new Vector2(265f, -166f), new Vector2(118f, 44f), Click(() => { if (Magaza.P == null) { Bilgi("Mağaza şu an kapalı"); return; } Magaza.P.GeriYukle(ok => { Bilgi(ok ? "Satın alımların geri yüklendi" : "Geri yükleme tamamlanmadı"); Yenile(); }); }), 17).targetGraphic.color = Pal.UiDim;
        }

        readonly Image[] kilitB = new Image[6];
        List<int> YuvaSilahlari() { List<int> l = new List<int>(); for (int i = 0; i < Cephane.Silahlar.Length; i++) if (Cephane.Silahlar[i].yuva == yuva) l.Add(i); return l; }
        List<int> TurEklentileri() { List<int> l = new List<int>(); for (int i = 0; i < Cephane.Eklentiler.Length; i++) if ((int)Cephane.Eklentiler[i].tur == eklentiTur) l.Add(i); return l; }
        List<int> TurGiysileri() { List<int> l = new List<int>(); for (int i = 0; i < Cephane.Giysiler.Length; i++) if ((int)Cephane.Giysiler[i].tur == giysiTur && (i != UstalikKurali.Altin && i != UstalikKurali.Elmas || Yenilik.Acik(Yeni.Ustalik))) l.Add(i); return l; }
        /// <summary>Oyunun baska yerinden dogrudan bir silaha gitmek icin.</summary>
        public void SilahaBak(int no) { sekme = 0; yuva = Cephane.Silahlar[no].yuva; bakilan = no; eklentiTur = -1; if (g.flow.Current == ScreenId.Cephanelik) CepDoldur(); }
        public void SekmeAc(int s) { sekme = s; eklentiTur = -1; if (g.flow.Current == ScreenId.Cephanelik) CepDoldur(); }

        /// <summary>Eldeki silahin kaplama sayfasini acar.</summary>
        public void KaplamaBak(int no) { sekme = 1; giysiTur = 4; giysiSec = no; sagSayfa = TurGiysileri().IndexOf(no) >= 5 ? 1 : 0; CepDoldur(); }
        /// <summary>Altidan uzun listede son satir oteki sayfayi acar.</summary>
        int sagSayfa; int SagNo(List<int> l, int i) { if (l.Count <= 6) return i < l.Count ? l[i] : -1; if (i == 5) return -2; int k = sagSayfa * 5 + i; return k < l.Count ? l[k] : -1; }
        /// <summary>Ustalik kaplamasi silah basina acilir.</summary>
        bool GiysiVar(int no) { return g.save.env.giysi[no] && (Cephane.Giysiler[no].tur != GiysiTur.Kaplama || UstalikKurali.Acik(no, g.save.iler.silahOlum[bakilan])); }

        static bool UltraVar { get { return Gercek.Var && Yenilik.Acik(Yeni.Ultra); } }
        Levha cepZemin;
        /// <summary>ULTRA sekmesinde parca dugmeleri yoktur: silah o yeri de kaplar.</summary>
        void VitrinBoyu(bool buyuk)
        {
            Vector2 y = new Vector2(-46f, buyuk ? -2f : 26f), b = new Vector2(316f, buyuk ? 260f : 204f); UIKit.Place(cepZemin.rectTransform, C, y, b); cepZemin.SetVerticesDirty(); if (vitrinCep != null) UIKit.Place(vitrinCep.resim.rectTransform, C, y, buyuk ? new Vector2(566f, 240f) : new Vector2(472f, 200f)); olcuKok.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, buyuk ? -56f : 0f);
        }
        void SolBas(int k) { if (sekme == 0) { if (k > 3 && !UltraVar) return; yuva = k; bakilan = g.save.env.secili[k]; eklentiTur = -1; } else { giysiTur = k; giysiSec = k < 4 ? g.save.env.giyili[k] : g.save.env.kaplama[bakilan]; int s = TurGiysileri().IndexOf(giysiSec); sagSayfa = s >= 5 ? 1 : 0; } CepDoldur(); }
        void SagBas(int k)
        {
            if (sekme == 1) { int n = SagNo(TurGiysileri(), k); if (n == -2) { sagSayfa = 1 - sagSayfa; } else if (n >= 0) giysiSec = n; } else if (eklentiTur >= 0) { List<int> l = TurEklentileri(); if (k < l.Count) eklentiSec = l[k]; } else { List<int> l = YuvaSilahlari(); if (k < l.Count) bakilan = l[k]; } CepDoldur();
        }
        bool SilahAcik(int no) { SilahTanim t = Cephane.Silahlar[no]; if (t.yol != Edinme.Oyun) return g.save.env.silah[no]; Donanim d = g.Donanimim(false); return no == 2 || (no == Cephane.Poseidon ? d.ultra : d.silah[no]); }

        void AnaBas()
        {
            Envanter e = g.save.env; bool ok = false; string ne = "";
            if (sekme == 1)
            {
                GiysiTanim t = Cephane.Giysiler[giysiSec]; ne = t.kod; if (GiysiVar(giysiSec)) { if (t.tur == GiysiTur.Kaplama) e.Kapla(bakilan, giysiSec); else e.Giy(giysiSec); g.Kaydet(); CepDoldur(); return; }
                if (t.yol == Edinme.Para) { g.gelir.SatinAl(Cephane.GiysiUrunu(giysiSec).kod, null); return; } if (t.yol != Edinme.Cp) return; if (e.cp < t.fiyat) { CpYok(t.fiyat - e.cp); return; } ok = e.GiysiAl(giysiSec); if (ok) { if (t.tur == GiysiTur.Kaplama) e.Kapla(bakilan, giysiSec); else e.Giy(giysiSec); }
            }
            else if (eklentiTur >= 0 && eklentiSec >= 0) { EklentiTanim t = Cephane.Eklentiler[eklentiSec]; ne = t.kod; if (e.eklenti[eklentiSec]) { e.Tak(bakilan, eklentiSec); g.audioHub.Play(Sfx.SarjorTak, 0.8f); g.Kaydet(); CepDoldur(); return; } if (e.cp < t.fiyat) { CpYok(t.fiyat - e.cp); return; } ok = e.EklentiAl(eklentiSec); if (ok) e.Tak(bakilan, eklentiSec); }
            else
            {
                SilahTanim t = Cephane.Silahlar[bakilan]; ne = t.kod; if (e.silah[bakilan]) { if (!SilahAcik(bakilan)) return; e.Kullan(bakilan); g.audioHub.Play(Sfx.Kurma, 0.8f); g.Kaydet(); CepDoldur(); return; }
                if (t.yol == Edinme.Para) { g.gelir.SatinAl(Cephane.SilahUrunu(bakilan).kod, null); return; } if (e.cp < t.fiyat) { CpYok(t.fiyat - e.cp); return; } ok = e.SilahAl(bakilan);
            }
            if (ok) { g.Kaydet(); g.audioHub.Play(Sfx.Odul, 0.9f); g.Haptic(1); Olcum.Olay("cp_spend", ("item", ne)); CepDoldur(); }
        }
        void CpYok(int eksik) { Soru("CP YETMİYOR", KariyerKurali.Sayi(eksik) + " CP daha gerekiyor. Görevlerden ve yıldızlardan kazanabilirsin.", "MAĞAZA", "TAMAM", () => SekmeAc(2), null); }
        void DeneBas() { if (sekme == 0 && Cephane.Silahlar[bakilan].yol == Edinme.Cp) { if (!g.save.env.silah[bakilan] && Cephane.SilahUrunu(bakilan) != null) g.gelir.SatinAl(Cephane.SilahUrunu(bakilan).kod, null); return; } if (sekme == 0 && eklentiTur < 0 && !g.save.env.silah[bakilan]) g.SilahDene(bakilan); }

        static void Sec(Button b, bool v) { Levha l = (Levha)b.targetGraphic; l.color = v ? Pal.UiButton : Pal.UiDim; l.Isik(v ? 1f : 0f); }
        /// <summary>Silahta aciklama tek satir; giyimde askerin soluna, dar sutuna satir satir yazilir.</summary>
        void NotYeri(bool dar) { UIKit.Place(urunNot.rectTransform, C, dar ? new Vector2(-126f, 62f) : new Vector2(-46f, 88f), dar ? new Vector2(136f, 72f) : new Vector2(296f, 20f)); urunNot.alignment = dar ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft; }
        /// <summary>Basariyla acilan giysinin sarti; ilerleme varsa yazilir.</summary>
        string Sart(GiysiTanim q) { if (q.no == UstalikKurali.Altin || q.no == UstalikKurali.Elmas) return KariyerKurali.Sayi(g.save.iler.silahOlum[bakilan]) + " / " + UstalikKurali.Esik[q.no == UstalikKurali.Altin ? 1 : 2] + " DÜŞMAN"; return q.no == 10 ? "ALBAY OLUNCA AÇILIR" : q.no == 4 ? "SV. 3 KAPTANI YENİNCE" : q.no == 23 ? "2.000 DENİZE DÖK" : q.no == 24 ? "AMİRAL'İ YENİNCE" : "BAŞARIYLA AÇILIR"; }
        string SetFiyat(int giysi) { Cephane.Urun u = Cephane.GiysiUrunu(giysi); string f = g.gelir.Fiyat(u); return f != "" ? f : ""; }
        void CepDoldur()
        {
            CpYaz(); Envanter e = g.save.env; for (int i = 0; i < 3; i++) Sec(sekmeB[i], sekme == i); vitrinKok.SetActive(sekme < 2); magazaKok.SetActive(sekme == 2); if (sekme == 2) { MagazaDoldur(); return; }
            bool sil = sekme == 0, ult = sil && yuva == UltraKurali.Yuva; if (sil) foreach (Image ki in kilitB) ki.gameObject.SetActive(false); olcuKok.SetActive(sil); ekKok.SetActive(sil && !ult); if (ult) eklentiTur = -1; VitrinBoyu(ult); List<int> l; string s = ""; bool etkin = true, deneV = false;
            if (sil)
            {
                if (Cephane.Silahlar[bakilan].yuva != yuva) bakilan = e.secili[yuva]; for (int i = 0; i < 5; i++) { solB[i].gameObject.SetActive(i < 4 || UltraVar); solB[i].GetComponentInChildren<Text>().text = YuvaAd[i]; Sec(solB[i], i == yuva); }
                SilahTanim t = Cephane.Silahlar[bakilan]; int[] ek = new int[5]; for (int i = 0; i < 5; i++) ek[i] = e.Takili(bakilan, (EklentiTur)i); if (eklentiSec >= 0 && eklentiTur >= 0) ek[eklentiTur] = eklentiSec; if (vitrinCep != null) vitrinCep.Silah(bakilan, ek, e.kaplama[bakilan]);
                urunAd.text = t.ad; NotYeri(false); urunNot.text = t.not; Olculer(ek);
                for (int i = 0; i < 5; i++) { bool u = Cephane.Uyar(bakilan, (EklentiTur)i); ekB[i].interactable = u; int tk = e.Takili(bakilan, (EklentiTur)i); ekB[i].GetComponentInChildren<Text>().text = Cephane.TurAd[i] + (tk >= 0 ? "\n" + Cephane.Eklentiler[tk].ad : u ? "\nBOŞ" : "\nSABİT"); Sec(ekB[i], eklentiTur == i); if (tk >= 0 && eklentiTur != i) ekB[i].targetGraphic.color = Pal.UiKan; }
                if (eklentiTur >= 0)
                {
                    l = TurEklentileri(); for (int i = 0; i < 6; i++) { bool v = i < l.Count; sagB[i].gameObject.SetActive(v); if (!v) continue; EklentiTanim q = Cephane.Eklentiler[l[i]]; sagB[i].GetComponentInChildren<Text>().text = q.ad; sagAlt[i].text = e.Takili(bakilan, q.tur) == l[i] ? "TAKILI" : e.eklenti[l[i]] ? "SENDE VAR" : KariyerKurali.Sayi(q.fiyat) + " CP"; Sec(sagB[i], eklentiSec == l[i]); }
                    if (eklentiSec < 0) { ekNot.text = "Bir parça seç. Her parçanın bir artısı, bir eksisi var"; etkin = false; s = "SEÇ"; } else { EklentiTanim q = Cephane.Eklentiler[eklentiSec]; ekNot.text = "+ " + q.arti + "\n- " + q.eksi; s = e.Takili(bakilan, q.tur) == eklentiSec ? "ÇIKAR" : e.eklenti[eklentiSec] ? "TAK" : KariyerKurali.Sayi(q.fiyat) + " CP"; }
                }
                else
                {
                    l = YuvaSilahlari(); for (int i = 0; i < 6; i++) { bool v = i < l.Count; sagB[i].gameObject.SetActive(v); if (!v) continue; SilahTanim q = Cephane.Silahlar[l[i]]; sagB[i].GetComponentInChildren<Text>().text = q.ad; sagAlt[i].text = e.secili[yuva] == l[i] && SilahAcik(l[i]) ? "KULLANILIYOR" : SilahAcik(l[i]) ? "SENDE VAR" : q.yol == Edinme.Oyun ? "BÖLÜM ÖDÜLÜ" : q.yol == Edinme.Cp ? KariyerKurali.Sayi(q.fiyat) + " CP" : q.Ultra ? "SATILIK ULTRA" : q.ustun ? "SATILIK, DAHA GÜÇLÜ" : "SATILIK, EŞİT GÜÇTE"; Sec(sagB[i], bakilan == l[i]); }
                    bool var = e.silah[bakilan]; if (var) { bool ac = SilahAcik(bakilan), ku = e.secili[yuva] == bakilan; s = !ac ? "BÖLÜMDE KAZANILIR" : ku ? "KULLANILIYOR" : "KULLAN"; etkin = ac && !ku; ekNot.text = ult ? (ac ? "Düşman indirdikçe dolar. Dolunca ULTRA düğmesine bas, 8 saniye senin" : UltraKurali.AcilanBolum + ". bölümü bitirince senin olur") : "Silahın altındaki parçalara dokunup değiştir"; } else if (t.yol == Edinme.Cp) { s = KariyerKurali.Sayi(t.fiyat) + " CP"; ekNot.text = ult ? "CP ile ya da mağazadan alınır. Dolunca 8 saniye senin" : "Oyunda kazandığın CP ile alınır"; } else { string f = g.gelir.Fiyat(Cephane.SilahUrunu(bakilan)); s = f == "" ? "YAKINDA" : f; etkin = f != "" && g.gelir.Goster(Cephane.SilahUrunu(bakilan)); ekNot.text = t.ustun ? "Gerçek parayla satılır. CP silahlarından daha güçlüdür" : "Gerçek parayla satılır. CP silahlarıyla aynı güçte, farklı oynanır"; }
                    deneV = !var && t.yol == Edinme.Para && g.gelir.OdulluVar && g.player.denemeSilah != bakilan; deneY.text = "1 BÖLÜM\nDENE"; Cephane.Urun pu = var || t.yol != Edinme.Cp ? null : Cephane.SilahUrunu(bakilan); if (pu != null && g.gelir.Goster(pu) && g.gelir.Fiyat(pu) != "") { deneV = true; deneY.text = g.gelir.Fiyat(pu); }
                }
            }
            else
            {
                for (int i = 0; i < 5; i++) { solB[i].gameObject.SetActive(true); solB[i].GetComponentInChildren<Text>().text = i == 4 ? "KAPLAMA" : Cephane.GiysiAd[i]; Sec(solB[i], i == giysiTur); } if ((int)Cephane.Giysiler[giysiSec].tur != giysiTur) giysiSec = giysiTur < 4 ? e.giyili[giysiTur] : e.kaplama[bakilan]; GiysiTanim t = Cephane.Giysiler[giysiSec]; bool kap = t.tur == GiysiTur.Kaplama; urunAd.text = t.ad; NotYeri(!kap); urunNot.text = t.not; if (vitrinCep != null) vitrinCep.elYakin = t.tur == GiysiTur.Eldiven;
                if (vitrinCep != null) { if (kap) { int[] ek = new int[5]; for (int i = 0; i < 5; i++) ek[i] = e.Takili(bakilan, (EklentiTur)i); vitrinCep.Silah(bakilan, ek, giysiSec); } else vitrinCep.Asker(e, giysiSec); }
                l = TurGiysileri(); int takili = kap ? e.kaplama[bakilan] : e.giyili[giysiTur]; for (int i = 0; i < 6; i++) { int no = SagNo(l, i); sagB[i].gameObject.SetActive(no != -1); if (no == -1) continue; if (no == -2) { sagB[i].GetComponentInChildren<Text>().text = "DİĞERLERİ"; sagAlt[i].text = sagSayfa + 1 + " / 2"; Sec(sagB[i], false); kilitB[i].gameObject.SetActive(false); continue; } GiysiTanim q = Cephane.Giysiler[no]; sagB[i].GetComponentInChildren<Text>().text = q.ad; sagAlt[i].text = takili == no ? "ÜZERİNDE" : GiysiVar(no) ? "SENDE VAR" : q.yol == Edinme.Cp ? KariyerKurali.Sayi(q.fiyat) + " CP" : q.yol == Edinme.Basari ? Sart(q) : "PARALI SET " + SetFiyat(no); Sec(sagB[i], giysiSec == no); kilitB[i].gameObject.SetActive(!GiysiVar(no) && q.yol != Edinme.Cp); }
                bool var = GiysiVar(giysiSec); etkin = var ? takili != giysiSec : t.yol == Edinme.Cp; s = var ? (takili == giysiSec ? "ÜZERİNDE" : "KULLAN") : t.yol == Edinme.Cp ? KariyerKurali.Sayi(t.fiyat) + " CP" : t.yol == Edinme.Basari ? Sart(t) : "MAĞAZADA YAKINDA"; if (!var && t.yol == Edinme.Para) { Cephane.Urun u = Cephane.GiysiUrunu(giysiSec); string f = g.gelir.Fiyat(u); if (f != "") { s = "SETİ AL  " + f; etkin = true; }   // oyuncu parcaya kendi bakti: satin alma dogrudan acik
                }
                ekNot.text = kap ? Cephane.Silahlar[bakilan].ad + (Yenilik.Acik(Yeni.Ustalik) ? ": " + UstalikKurali.Ad[UstalikKurali.Kademe(g.save.iler.silahOlum[bakilan])] : " için") : t.tur == GiysiTur.Yelek ? "Yeleklerin etkisi gerçek: seçince oyunda geçerli olur" : "Yalnız görünüş; menüde, 3. şahıs kamerada ve helikopterde görünür";
            }
            anaY.text = s; ana.interactable = etkin; Levha al = (Levha)ana.targetGraphic; al.color = etkin ? Pal.UiButton : Pal.UiDim; al.Isik(etkin ? 1f : 0f); dene.gameObject.SetActive(deneV); RectTransform ar = (RectTransform)ana.transform; ar.sizeDelta = new Vector2(deneV ? 94f : 204f, 50f); ar.anchoredPosition = new Vector2(deneV ? 277f : 222f, -158f);
        }
        /// <summary>Cubuklar oyundaki gercek sayilardan hesaplanir; takilan parca aninda yansir.</summary>
        void Olculer(int[] ek)
        {
            Envanter o = Envanter.Oku(g.save.env.Yaz()); for (int i = 0; i < 5; i++) { o.takili[bakilan * 5 + i] = ek[i]; if (ek[i] >= 0) o.eklenti[ek[i]] = true; } SilahDurum d = o.Kur(g.cfg, yuva, g.Donanimim(false), bakilan); WeaponCfg w = d.cfg; float dps = w.damage * w.pellets * w.shotsPerSecond;
            float[] v = { dps / 210f, w.range / 46f, w.magazine / 75f, Mathf.InverseLerp(0.75f, 1.3f, w.kosu), 1f - Mathf.Clamp01((w.tepki + w.spread * 0.25f) / 2.2f) }; string[] y = { Mathf.RoundToInt(dps).ToString(), Mathf.RoundToInt(w.range) + " m", yuva == UltraKurali.Yuva ? Mathf.RoundToInt(UltraKurali.Sure) + " sn" : w.magazine.ToString(), "%" + Mathf.RoundToInt(w.kosu * 100f), "" }; for (int i = 0; i < 5; i++) { olcu[i].Doluluk(Mathf.Clamp01(v[i])); olcuY[i].text = (i == 2 && yuva == UltraKurali.Yuva ? "SÜRE" : OlcuAd[i]) + (y[i] == "" ? "" : " " + y[i]); }
        }
// ---------- Magaza: solda buyuk vitrin, altta silah seridi, sagda CP ve paketler ----------

        static readonly string[] vitrinUrun = { "ultra_paket", "silah_kasirga", "silah_capa", "silah_simsek", "silah_kraken", "silah_firtina", "silah_akrep", "silah_mizrak", "silah_lodos", "set_komando" }, listeUrun = { "baslangic", "reklamsiz", "cp_1000", "cp_6000", "cp_14000" };
        readonly Button[] seritB = new Button[10], listeB = new Button[5]; readonly Text[] listeFiyat = new Text[5]; Image[] vitrinFoto; RawImage gosteri; Text vAd, vNot, vDurum; Button vAl, vDene; Text vAlY; int vSec = 1; float gosteriT; string gosteriAd = "";
        public const int GosteriKare = 20, GosteriSutun = 4; public const float GosteriHiz = 10f;
        void MagazaKur(RectTransform m)
        {
            Levha z = Levha.Koy("Vitrin", m, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.72f), 14f); UIKit.Place(z.rectTransform, C, new Vector2(-109f, 16f), new Vector2(430f, 206f)); RectTransform gr = UIKit.Rect("Gosteri", z.transform); gosteri = gr.gameObject.AddComponent<RawImage>(); gosteri.raycastTarget = false; UIKit.Place(gr, C, new Vector2(0f, 25f), new Vector2(418f, 145f));
            vitrinFoto = new Image[3]; for (int i = 0; i < 3; i++) { vitrinFoto[i] = UIKit.Box("Foto", z.transform, Color.white); vitrinFoto[i].raycastTarget = false; vitrinFoto[i].preserveAspect = true; } Image kr = UIKit.Box("Karart", z.transform, new Color(0.02f, 0.025f, 0.03f, 0.62f)); kr.raycastTarget = false; UIKit.Place(kr.rectTransform, C, new Vector2(0f, -72f), new Vector2(418f, 50f));
            vAd = Baslik(z.transform, "", 34, new Vector2(0f, 1f), new Vector2(18f, -10f), new Vector2(238f, 40f), TextAnchor.MiddleLeft); vDurum = Baslik(z.transform, "", 14, new Vector2(1f, 1f), new Vector2(-18f, -18f), new Vector2(150f, 20f), TextAnchor.MiddleRight); vDurum.color = Pal.UiVurgu; vNot = UIKit.LabelAt(z.transform, "", 15, Vector2.zero, new Vector2(18f, 10f), new Vector2(178f, 42f), TextAnchor.MiddleLeft); vNot.color = Pal.UiYazi;
            vDene = UIKit.Btn(z.transform, "1 BÖLÜM\nDENE", new Vector2(1f, 0f), new Vector2(-128f, 9f), new Vector2(92f, 46f), Click(() => g.SilahDene(Cephane.UrunBul(vitrinUrun[vSec]).silah)), 14); vDene.targetGraphic.color = Pal.UiDim; vAl = UIKit.Btn(z.transform, "", new Vector2(1f, 0f), new Vector2(-8f, 9f), new Vector2(114f, 46f), Click(() => UrunBas(vitrinUrun[vSec])), 22); vAlY = vAl.GetComponentInChildren<Text>();
            for (int i = 0; i < 10; i++)
            {
                int k = i; seritB[i] = UIKit.Btn(m, "", C, new Vector2(-297f + i * 66f, -120f), new Vector2(64f, 44f), Click(() => { vSec = k; gosteriT = 0f; MagazaDoldur(); }), 13); Cephane.Urun u = Cephane.UrunBul(vitrinUrun[i]);
                if (u.silah >= 0) UIKit.Resim2(seritB[i].transform, "silah_" + u.silah, C, Vector2.zero, new Vector2(53f, 32f)); else { Text t = seritB[i].GetComponentInChildren<Text>(); t.text = u.kod == "ultra_paket" ? "ULTRA\nPAKET" : "GİYİM\nSETİ"; }
            }
            for (int i = 0; i < 5; i++)
            {
                string kod = listeUrun[i]; Cephane.Urun u = Cephane.UrunBul(kod); listeB[i] = UIKit.Btn(m, u.ad, C, new Vector2(220f, 104f - i * 44.5f), new Vector2(212f, 44f), Click(() => UrunBas(kod)), 18); listeB[i].targetGraphic.color = Pal.UiDim; Text t = listeB[i].GetComponentInChildren<Text>(); t.alignment = TextAnchor.UpperLeft; t.rectTransform.offsetMin = new Vector2(12f, 16f); t.rectTransform.offsetMax = new Vector2(-70f, -4f);
                Text n = UIKit.LabelAt(listeB[i].transform, kod == "reklamsiz" ? "Bölüm arası reklam biter" : u.not == "" ? "Silah, eklenti ve giyim için" : u.not, 11, Vector2.zero, new Vector2(12f, 4f), new Vector2(136f, 14f), TextAnchor.MiddleLeft); n.color = Pal.UiSoluk; listeFiyat[i] = Baslik(listeB[i].transform, "", 18, new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(76f, 34f), TextAnchor.MiddleRight); listeFiyat[i].color = Pal.UiVurgu;
            }
        }
        void UrunBas(string kod) { Cephane.Urun u = Cephane.UrunBul(kod); if (g.gelir.Goster(u)) g.gelir.SatinAl(kod, null); else Bilgi("Bu ürün " + u.acilanBolum + ". bölümden sonra açılır"); }
        /// <summary>Urunun durumu: SENDE, kilitli, magaza kapali ya da fiyat.</summary>
        string UrunFiyat(Cephane.Urun u, out bool etkin)
        {
            string f = g.gelir.Fiyat(u); bool al = g.gelir.Sahip(u), ac = g.gelir.Goster(u); etkin = !al && ac && f != ""; return al ? "SENDE" : g.gelir.PaketPahali(u) ? "TEK TEK AL" : !ac ? u.acilanBolum + ". BÖLÜM" : f == "" ? "YAKINDA" : f;
        }
        public void VitrinSec(string kod) { int i = System.Array.IndexOf(vitrinUrun, kod); if (i >= 0) vSec = i; sekme = 2; gosteriT = 0f; if (g.flow.Current == ScreenId.Cephanelik) CepDoldur(); }
        static void FotoKoy(Image i, string ad, Vector2 yer, Vector2 boy, bool v) { i.gameObject.SetActive(v); if (!v) return; Texture2D t = Resources.Load<Texture2D>("Arayuz/" + ad); if (t == null) { i.gameObject.SetActive(false); return; } if (i.sprite == null || i.sprite.texture != t) i.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect); i.type = Image.Type.Simple; UIKit.Place(i.rectTransform, C, yer, boy); }
        void MagazaDoldur()
        {
            bool et; for (int i = 0; i < 5; i++) { Cephane.Urun q = Cephane.UrunBul(listeUrun[i]); listeFiyat[i].text = UrunFiyat(q, out et); listeB[i].interactable = et; listeFiyat[i].color = et ? Pal.UiVurgu : Pal.UiSoluk; }
            Cephane.Urun u = Cephane.UrunBul(vitrinUrun[vSec]); for (int i = 0; i < 10; i++) { Sec(seritB[i], i == vSec); if (i != vSec) seritB[i].targetGraphic.color = new Color(0.10f, 0.12f, 0.14f); } vAd.text = u.ad; bool sil = u.silah >= 0, paket = u.silahlar.Length > 0; SilahTanim t = sil ? Cephane.Silahlar[u.silah] : null; vNot.text = sil ? t.not : u.not;
            vDurum.text = paket ? "ÜÇ ULTRA BİR ARADA" : !sil ? "GÖRÜNÜŞ" : t.Ultra ? "ULTRA" : t.ustun ? "DAHA GÜÇLÜ" : "EŞİT GÜÇTE"; vAlY.text = UrunFiyat(u, out et); vAl.interactable = et; Levha al = (Levha)vAl.targetGraphic; al.color = et ? Pal.UiButton : Pal.UiDim; al.Isik(et ? 1f : 0f);
            vDene.gameObject.SetActive(sil && !g.save.env.silah[u.silah] && g.gelir.OdulluVar && g.gelir.Goster(u) && g.player.denemeSilah != u.silah);
            Texture2D film = sil ? Resources.Load<Texture2D>("Arayuz/gosteri_" + u.silah) : null; gosteri.gameObject.SetActive(film != null); if (film != null) { gosteri.texture = film; GosteriCiz(); } gosteriAd = film != null ? film.name : "";
            FotoKoy(vitrinFoto[0], paket ? "silah_" + u.silahlar[0] : sil ? "silah_" + u.silah : "kahraman", paket ? new Vector2(98f, 40f) : new Vector2(0f, 10f), paket ? new Vector2(212f, 92f) : new Vector2(390f, 128f), film == null); FotoKoy(vitrinFoto[1], paket ? "silah_" + u.silahlar[1] : "", new Vector2(-94f, 18f), new Vector2(212f, 92f), paket); FotoKoy(vitrinFoto[2], paket ? "silah_" + u.silahlar[2] : "", new Vector2(62f, -18f), new Vector2(212f, 92f), paket);
        }
        void GosteriCiz() { int k = (int)(gosteriT * GosteriHiz) % GosteriKare, x = k % GosteriSutun, y = k / GosteriSutun, sat = GosteriKare / GosteriSutun; gosteri.uvRect = new Rect((x + 0.004f) / GosteriSutun, 1f - (y + 0.995f) / sat, 0.992f / GosteriSutun, 0.74f / sat); }
        void MagazaTick(float udt) { if (gosteriAd == "" || sekme != 2 || g.flow.Current != ScreenId.Cephanelik) return; gosteriT += udt; GosteriCiz(); }

        // ---------- Profil ----------

        Text proAd, proRutbe, proLevel, proKalan; Levha proYol; readonly Text[] proSay = new Text[8], proEt = new Text[8]; readonly Image[] madalya = new Image[12];
        void BuildProfil()
        {
            Transform p = Panel(ScreenId.Profil, "Profil", Gercek.Var ? 0.84f : 1f); Geri(p, g.ToMenu); Baslik(p, "PROFİL", 36, TopLeft, new Vector2(82f, -15f), new Vector2(140f, 44f), TextAnchor.MiddleLeft); CpKutu(p, new Vector2(1f, 1f), new Vector2(-16f, -14f)); vitrinPro = Vitrin.Kur(g, p, C, new Vector2(-218f, -28f), new Vector2(226f, 324f), 90f);
            Button ad = UIKit.Btn(p, "", C, new Vector2(100f, 100f), new Vector2(404f, 54f), Click(IsimYaz), 28); ((Levha)ad.targetGraphic).tur = LevhaTur.Cam; ad.targetGraphic.color = new Color(1f, 1f, 1f, 0.85f); proAd = ad.GetComponentInChildren<Text>(); proAd.alignment = TextAnchor.MiddleLeft; DilMetin.Duz(proAd); proAd.rectTransform.offsetMin = new Vector2(16f, 3f); Text dz = UIKit.LabelAt(ad.transform, "adını değiştir", 14, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(110f, 20f), TextAnchor.MiddleRight); dz.color = Pal.UiSoluk;
            proLevel = Baslik(p, "", 40, C, new Vector2(-50f, 49f), new Vector2(104f, 44f), TextAnchor.MiddleLeft); proLevel.color = Pal.UiVurgu; proRutbe = Baslik(p, "", 24, C, new Vector2(156f, 59.5f), new Vector2(292f, 24f), TextAnchor.MiddleLeft); proYol = Levha.Koy("Yol", p, LevhaTur.Cubuk, Pal.UiVurgu, 4f); UIKit.Place(proYol.rectTransform, C, new Vector2(108f, 38f), new Vector2(196f, 14f)); proKalan = Baslik(p, "", 14, C, new Vector2(262f, 38f), new Vector2(100f, 18f), TextAnchor.MiddleLeft); proKalan.color = Pal.UiSoluk;
            for (int i = 0; i < 8; i++) { Levha k = Levha.Koy("Kutu", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.78f), 8f); UIKit.Place(k.rectTransform, C, new Vector2(-52f + i % 4 * 102f, -8f - i / 4 * 62f), new Vector2(98f, 57f)); proSay[i] = Baslik(k.transform, "", 22, C, new Vector2(0f, 9f), new Vector2(90f, 28f)); proEt[i] = Baslik(k.transform, "", 12, C, new Vector2(0f, -15f), new Vector2(90f, 16f)); proEt[i].color = Pal.UiSoluk; }
            Baslik(p, "MADALYALAR", 16, C, new Vector2(-48f, -114f), new Vector2(106f, 20f), TextAnchor.MiddleLeft).color = Pal.UiVurgu; for (int i = 0; i < 12; i++) madalya[i] = UIKit.Ikon(p, Ik.Yildiz, C, new Vector2(-86f + i * 34f, -146f), 28f, YildizBos);
        }
        // Ad degistirme: yazilan harf aninda gorunur; KAYDET'e basmadan ad degismez
        GameObject isimKok; Text isimYazi, isimSay; Button isimKaydet; TouchScreenKeyboard tus; string isimTaslak = ""; float imlec;
        public bool IsimAcik { get { return isimKok != null && isimKok.activeSelf; } } public string IsimTaslak { get { return isimTaslak; } }
        void BuildIsim()
        {
            Image s = UIKit.Box("IsimYaz", canvas.transform, new Color(0f, 0f, 0f, 0.80f), true); UIKit.Stretch(s.rectTransform); isimKok = s.gameObject; Levha k = Levha.Koy("Kutu", s.transform, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.96f), 16f); UIKit.Place(k.rectTransform, Top, new Vector2(0f, -10f), new Vector2(560f, 150f));   // ust yari: klavye alt yariyi kaplar
            Baslik(k.transform, "ADINI YAZ", 26, TopLeft, new Vector2(20f, -12f), new Vector2(200f, 32f), TextAnchor.MiddleLeft); isimSay = Baslik(k.transform, "", 17, Top, new Vector2(96f, -16f), new Vector2(120f, 24f), TextAnchor.MiddleRight); isimSay.color = Pal.UiSoluk;
            Button x = UIKit.Btn(k.transform, "", new Vector2(1f, 1f), new Vector2(-10f, -10f), new Vector2(46f, 44f), Click(IsimVazgec)); x.name = "IsimKapat"; x.targetGraphic.color = Pal.UiDim; UIKit.Ikon(x.transform, Ik.Kapat, C, Vector2.zero, 18f, Pal.UiYazi);
            Button kutu = UIKit.Btn(k.transform, "", new Vector2(0f, 0f), new Vector2(18f, 18f), new Vector2(366f, 60f), Click(KlavyeAc)); Levha z = (Levha)kutu.targetGraphic; z.tur = LevhaTur.Cam; z.color = new Color(1f, 1f, 1f, 0.9f); isimYazi = Baslik(kutu.transform, "", 34, Sol, new Vector2(18f, 0f), new Vector2(336f, 44f), TextAnchor.MiddleLeft); DilMetin.Duz(isimYazi);
            isimKaydet = UIKit.Btn(k.transform, "KAYDET", new Vector2(1f, 0f), new Vector2(-18f, 18f), new Vector2(146f, 60f), Click(IsimKaydet), 25); isimKok.SetActive(false);
        }
        /// <summary>Ad secmemis oyuncu secili dilde "asker" gorunur.</summary>
        static string Isim(SaveData s) { return s.isim == "ASKER" ? Dil.Cevir(s.isim) : s.isim; }
        public void IsimYaz() { isimTaslak = Isim(g.save); isimKok.SetActive(true); isimKok.transform.SetAsLastSibling(); IsimCiz(); KlavyeAc(); }
        void KlavyeAc() { if (!TouchScreenKeyboard.isSupported) return; TouchScreenKeyboard.hideInput = true; tus = TouchScreenKeyboard.Open(isimTaslak, TouchScreenKeyboardType.Default, false, false, false, false, "", 14); }
        /// <summary>Klavyeden ya da testten gelen harfler.</summary>
        public void IsimHarf(string s) { System.Text.StringBuilder b = new System.Text.StringBuilder(); foreach (char c in s ?? "") if (b.Length < 14 && (char.IsLetterOrDigit(c) || c == ' ' || c == '_' || c == '-')) b.Append(c); string y = Dil.En ? b.ToString().ToUpperInvariant() : Metin.Buyuk(b.ToString()); if (y == isimTaslak) return; isimTaslak = y; IsimCiz(); }
        void IsimCiz() { isimYazi.text = isimTaslak + (imlec % 1f < 0.5f ? "_" : ""); isimSay.text = isimTaslak.Length + " / 14"; bool dolu = isimTaslak.Trim().Length > 0; isimKaydet.interactable = dolu; isimKaydet.targetGraphic.color = dolu ? Pal.UiButton : Pal.UiDim; }
        void KlavyeKapat() { if (tus != null) { tus.active = false; tus = null; } isimKok.SetActive(false); }
        public void IsimVazgec() { KlavyeKapat(); }
        public void IsimKaydet() { string s = isimTaslak.Trim(); if (s.Length == 0) return; g.save.IsimVer(s); g.Kaydet(); KlavyeKapat(); Yenile(); }
        void IsimTick(float udt)
        {
            if (!IsimAcik) return; imlec += udt; if (tus != null) { if (tus.status == TouchScreenKeyboard.Status.Visible) IsimHarf(tus.text); else { if (tus.status == TouchScreenKeyboard.Status.Done && !string.IsNullOrEmpty(tus.text)) IsimHarf(tus.text); tus = null; } } IsimCiz();   // klavye kapaninca pencere kalir: karar KAYDET ya da X ile verilir
        }
        static readonly Color[] MadalyaRenk = { new Color(0.27f, 0.31f, 0.34f), new Color(0.72f, 0.42f, 0.22f), new Color(0.76f, 0.80f, 0.84f), new Color(0.96f, 0.72f, 0.26f) };
        void ProfilDoldur()
        {
            CpYaz(); SaveData s = g.save; Ilerleme l = s.iler; proAd.text = Isim(s); proLevel.text = "LV " + Level.Hesap(s.kariyer); proRutbe.text = KariyerKurali.Rutbeler[s.Rutbe]; proYol.Doluluk(Level.Yol(s.kariyer)); int kal = Level.Kalan(s.kariyer); proKalan.text = kal > 0 ? KariyerKurali.Sayi(kal) + " puan" : "EN ÜST"; if (vitrinPro != null) vitrinPro.Asker(s.env, -1);
            string[] v = { KariyerKurali.Sayi(l.sayac[(int)Sayac.Deniz]), KariyerKurali.Sayi(l.sayac[(int)Sayac.Indir]), KariyerKurali.Sayi(l.sayac[(int)Sayac.Kafa]), l.sayac[(int)Sayac.Kaptan].ToString(), s.enIyiAkin.ToString(), KariyerKurali.Sayi(s.rekor[GameConfig.SonsuzNo]), s.ToplamYildiz + "/" + g.cfg.levels.Length * 3, l.silahOlum[l.Favori] > 0 ? Cephane.Silahlar[l.Favori].ad : "-" }, a = { "DENİZE DÖKTÜĞÜN", "İNDİRDİĞİN", "KAFA VURUŞU", "YENDİĞİN KAPTAN", "EN İYİ AKIN", "KARİYER REKORU", "YILDIZ", "EN SEVDİĞİN" }; for (int i = 0; i < 8; i++) { proSay[i].text = v[i]; proEt[i].text = a[i]; } for (int i = 0; i < 12; i++) madalya[i].color = MadalyaRenk[Mathf.Clamp(l.basari[i], 0, 3)];
        }

        // ---------- Dogum yili ----------

        int yasYil; Text yasYazi; void BuildYas()
        {
            Transform p = Panel(ScreenId.Yas, "Yas", Gercek.Var ? 0.84f : 1f); Baslik(p, "DOĞUM YILIN", 44, C, new Vector2(0f, 128f), new Vector2(400f, 52f)); Text t = UIKit.LabelAt(p, "Reklam ayarı için yaş aralığın kullanılır. Doğum yılın telefonundan çıkmaz.", 18, C, new Vector2(0f, 88f), new Vector2(520f, 26f)); t.color = Pal.UiSoluk; yasYil = DateTime.Now.Year; yasYazi = Baslik(p, "", 72, C, new Vector2(0f, 16f), new Vector2(220f, 84f)); yasYazi.color = Pal.UiVurgu;
            int[] d = { -10, -1, 1, 10 }; float[] x = { -238f, -156f, 156f, 238f }; for (int i = 0; i < 4; i++) { int k = d[i]; UIKit.Btn(p, (k > 0 ? "+" : "") + k, C, new Vector2(x[i], 16f), new Vector2(72f, 64f), Click(() => { yasYil = Mathf.Clamp(yasYil + k, 1920, DateTime.Now.Year); YasYaz(); }), 26).targetGraphic.color = Pal.UiDim; } yasDevam = Simgeli(UIKit.Btn(p, "DEVAM", C, new Vector2(0f, -86f), new Vector2(250f, 62f), Click(YasTamam), 30), Ik.Oyna, true); YasYaz();
        }
        Button yasDevam; void YasYaz() { bool v = yasYil < DateTime.Now.Year; yasYazi.text = v ? yasYil.ToString() : "----"; yasDevam.interactable = v; }
        public void YasTamam() { if (yasYil >= DateTime.Now.Year) return; g.save.dogum = yasYil; g.Kaydet(); g.gelir.YasBelli(); g.flow.Go(ScreenId.MainMenu); }

        // ---------- Dugme duzeni ----------

        class Tasinan : MonoBehaviour, IDragHandler, IPointerDownHandler { public UIManager u; public int i; public void OnPointerDown(PointerEventData e) { u.DugmeSec(i); } public void OnDrag(PointerEventData e) { u.DugmeTasi(i, e.delta / Mathf.Max(0.01f, u.canvas.scaleFactor)); } }
        readonly Levha[] tasi = new Levha[DugmeDuzeni.Adet]; string duzen = ""; int secD = -1; Text duzenNot; Slider boySurgu;
        void BuildDugmeler()
        {
            Transform p = Panel(ScreenId.Dugmeler, "Dugmeler", Gercek.Var ? 0.72f : 1f); Levha ust = Levha.Koy("Ust", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.88f), 12f); UIKit.Place(ust.rectTransform, Top, new Vector2(0f, -6f), new Vector2(420f, 80f)); duzenNot = Baslik(ust.transform, "", 16, Top, new Vector2(0f, -5f), new Vector2(400f, 20f));
            boySurgu = UIKit.SliderAt(ust.transform, new Vector2(0.5f, 0f), new Vector2(-112f, 7f), new Vector2(170f, 44f), 0.75f, 1.5f, 1f, v => { if (secD < 0) return; float[] k = DugmeDuzeni.Oku(duzen, secD); duzen = DugmeDuzeni.Yaz(duzen, secD, new Vector2(k[0], k[1]), v); DuzenCiz(); });
            UIKit.Btn(ust.transform, "SIFIRLA", new Vector2(0.5f, 0f), new Vector2(34f, 6f), new Vector2(100f, 46f), Click(() => { duzen = ""; DuzenCiz(); }), 18).targetGraphic.color = Pal.UiDim; UIKit.Btn(ust.transform, "KAYDET", new Vector2(0.5f, 0f), new Vector2(146f, 6f), new Vector2(112f, 46f), Click(() => { g.save.dugmeler = duzen; g.Kaydet(); hud.DuzenUygula(); g.flow.Go(ScreenId.Settings); }), 20);
            for (int i = 0; i < tasi.Length; i++) { bool plaka = i == 7 || i == 8; tasi[i] = Levha.Koy("T" + DugmeDuzeni.Ad[i], p, plaka ? LevhaTur.Plaka : LevhaTur.Gosterge, plaka ? Pal.UiDim : new Color(0.30f, 0.46f, 0.54f), plaka ? 9f : 0f, true); tasi[i].Duzey(0.4f); Text t = UIKit.Vur(UIKit.Label("Yazi", tasi[i].transform, DugmeDuzeni.Ad[i], i == 3 || i == 0 ? 24 : 15, Pal.UiYazi)); UIKit.Stretch(t.rectTransform); Tasinan h = tasi[i].gameObject.AddComponent<Tasinan>(); h.u = this; h.i = i; }
        }
        void DugmeSec(int i) { secD = i; boySurgu.SetValueWithoutNotify(DugmeDuzeni.Oku(duzen, i)[2]); DuzenCiz(); }
        public void DugmeTasi(int i, Vector2 d)
        {
            float[] k = DugmeDuzeni.Oku(duzen, i); Vector2 a = DugmeDuzeni.Asil(i), b = DugmeDuzeni.Boy(i) * k[2] * 0.5f, n = a + new Vector2(k[0], k[1]) + d; float gen = icerik[ScreenId.Dugmeler].rect.width, yuk = 390f; if (gen < 100f) gen = 844f; if (DugmeDuzeni.Sagda(i)) n.x = Mathf.Clamp(n.x, -gen * 0.5f + b.x, -b.x - 4f); else n.x = Mathf.Clamp(n.x, b.x + 4f, gen * 0.5f - b.x); n.y = Mathf.Clamp(n.y, b.y + 4f, yuk - b.y - 48f); duzen = DugmeDuzeni.Yaz(duzen, i, n - a, k[2]); DuzenCiz();
        }
        void DuzenCiz()
        {
            for (int i = 0; i < tasi.Length; i++) DugmeDuzeni.Koy(tasi[i].rectTransform, i, duzen); int cak = 0; for (int i = 0; i < tasi.Length; i++) { bool c = false; for (int j = 0; j < tasi.Length; j++) if (i != j && DugmeDuzeni.Sagda(i) == DugmeDuzeni.Sagda(j)) { RectTransform a = tasi[i].rectTransform, b = tasi[j].rectTransform; Vector2 d = a.anchoredPosition - b.anchoredPosition, t = (a.sizeDelta + b.sizeDelta) * 0.5f; if (i < 7 && j < 7 ? d.magnitude < t.x - 6f : Mathf.Abs(d.x) < t.x - 6f && Mathf.Abs(d.y) < t.y - 6f) c = true; } if (c) cak++; tasi[i].Renk(c ? Pal.UiKan : i == secD ? Pal.UiButton : i >= 7 ? Pal.UiDim : new Color(0.30f, 0.46f, 0.54f)); }
            duzenNot.text = cak > 0 ? "Kırmızı düğmeler üst üste biniyor" : secD < 0 ? "Düğmeyi sürükle, taşı" : DugmeDuzeni.Ad[secD] + ": sürükle, sürgüyle büyüt";
        }

        // ---------- Sonuc ekranlari: CP, level ----------

        Text winCp, loseCp; Button winKat, loseCan, loseKat; GameObject levelKok; Text levelYazi, levelAlt; float levelT;
        void SonucEkle()
        {
            Transform w = icerik[ScreenId.Win], l = icerik[ScreenId.Lose]; winCp = CpSatir(w, new Vector2(-237f, -74f)); winKat = UIKit.Btn(w, "REKLAM İZLE: CP x2", C, new Vector2(-237f, -122f), new Vector2(204f, 46f), Click(g.CpKatla), 18); winKat.targetGraphic.color = Pal.UiKan;
            loseCp = CpSatir(l, new Vector2(-250f, 2f)); loseKat = UIKit.Btn(l, "REKLAM İZLE: CP x2", C, new Vector2(-250f, -48f), new Vector2(204f, 46f), Click(g.CpKatla), 18); loseKat.targetGraphic.color = Pal.UiKan; loseCan = Simgeli(UIKit.Btn(l, "REKLAM İZLE, KALK", C, new Vector2(0f, -126f), new Vector2(270f, 50f), Click(g.Canlan), 21), Ik.Yildiz); loseCan.targetGraphic.color = Pal.UiKan;
            Levha k = Levha.Koy("Level", canvas.transform, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.95f), 14f); UIKit.Place(k.rectTransform, TopLeft, new Vector2(12f, -12f), new Vector2(232f, 58f)); UIKit.Ikon(k.transform, Ik.Rutbe, Sol, new Vector2(16f, 0f), 32f, Pal.UiVurgu); levelYazi = Baslik(k.transform, "", 25, Sol, new Vector2(56f, 10f), new Vector2(170f, 28f), TextAnchor.MiddleLeft); levelAlt = Baslik(k.transform, "", 15, Sol, new Vector2(56f, -13f), new Vector2(170f, 18f), TextAnchor.MiddleLeft); levelAlt.color = Pal.UiVurgu; levelKok = k.gameObject; levelKok.SetActive(false);
        }
        Text CpSatir(Transform p, Vector2 yer) { Levha l = Levha.Koy("CpSatiri", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.82f), 9f); UIKit.Place(l.rectTransform, C, yer, new Vector2(204f, 42f)); UIKit.Ikon(l.transform, Ik.Para, Sol, new Vector2(11f, 0f), 22f, Pal.UiVurgu); return Baslik(l.transform, "", 21, Sol, new Vector2(40f, 0f), new Vector2(158f, 28f), TextAnchor.MiddleLeft); }
        void SonucDoldur(bool kazandi)
        {
            int cp = g.bolumCp; Text t = kazandi ? winCp : loseCp; t.transform.parent.gameObject.SetActive(cp > 0); t.text = "+" + KariyerKurali.Sayi(cp) + " CP" + (g.cpKatlandi ? "  (x2)" : ""); bool k = cp > 0 && !g.cpKatlandi && g.gelir.OdulluVar; (kazandi ? winKat : loseKat).gameObject.SetActive(k && (kazandi || g.Sonsuz)); if (!kazandi) loseCan.gameObject.SetActive(g.CanlanVar);
            if (g.save.yeniLevel > 0) { bool trf = KariyerKurali.Rutbe(Mathf.Max(0, g.save.kariyer - g.bolumXp)) < g.save.Rutbe; levelYazi.text = trf ? "TERFİ ETTİN" : "LEVEL " + g.save.yeniLevel; levelAlt.text = KariyerKurali.Rutbeler[g.save.Rutbe] + "   +" + Level.Cp(g.save.yeniLevel) + " CP"; g.save.yeniLevel = 0; if (trf && !kazandi && g.Sonsuz) return; levelT = 3.5f; levelKok.SetActive(true); levelKok.transform.SetAsLastSibling(); g.audioHub.Play(Sfx.Odul, 0.7f); }
        }
        /// <summary>Sonraki bolum: 3. bolumden sonra bir kez bildirim sorulur, sonra devam eder.</summary>
        void SonrakiBas()
        {
            if (g.gelir.BildirimSor) { Soru("TELSİZİ AÇ?", "Yeni görev gelince ve Kaptan döndüğünde haber veririz. Günde en çok bir mesaj; istediğin an kapatırsın.", "TELSİZİ AÇ", "SESSİZ KAL", () => { g.gelir.BildirimAc(true); g.NextLevel(); }, () => { g.gelir.BildirimAc(false); g.NextLevel(); }); return; } g.NextLevel();
        }
        /// <summary>Kaptan bolumunden once istege bagli takviye.</summary>
        void DevamBas() { if (g.cfg.levels[g.SonBolum].KaptanVar && g.TakviyeVar && !GameRoot.BotMode) { Soru(g.cfg.levels[g.SonBolum].amiral ? "AMİRAL GÜVERTEDE" : "KAPTAN GÜVERTEDE", "Kısa bir reklam izlersen bu bölüme 1 el bombası ve 20 can fazlasıyla başlarsın.", "REKLAM İZLE", "BÖYLE GİR", () => g.Takviye(), g.PlayLatest); return; } g.PlayLatest(); }

        // ---------- Rutbe karti: kunye, apolet, damga ----------

        RectTransform apolet; Text kunyeAd, kunyeRutbe, kunyeNot;
        Kart RutbeKartKur(Transform p)
        {
            Levha g0 = Levha.Koy("RutbeKarti", p, LevhaTur.Plaka, Pal.UiDim, 16f); g0.asinma = 0.9f; UIKit.Place(g0.rectTransform, C, new Vector2(256f, -62f), new Vector2(172f, 216f)); Kart k = new Kart(this, g0.rectTransform); Transform o = k.on; Image b = UIKit.Box("Bant", o, new Color(0.42f, 0.095f, 0.07f, 0.95f)); UIKit.Place(b.rectTransform, Top, new Vector2(0f, -14f), new Vector2(172f, 26f)); Text t = Baslik(b.transform, "TERFİ ETTİN", 20, C, Vector2.zero, new Vector2(160f, 24f)); t.color = Pal.UiYazi;
            Levha ap = Levha.Koy("Apolet", o, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.95f), 10f); UIKit.Place(ap.rectTransform, Top, new Vector2(0f, -48f), new Vector2(92f, 80f)); apolet = ap.rectTransform; kunyeAd = Baslik(o, "", 14, new Vector2(0.5f, 0f), new Vector2(0f, 64f), new Vector2(150f, 18f)); kunyeAd.color = Pal.UiSoluk; DilMetin.Duz(kunyeAd); kunyeRutbe = Baslik(o, "", 27, new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(156f, 30f)); kunyeNot = Baslik(o, "", 14, new Vector2(0.5f, 0f), new Vector2(0f, 13f), new Vector2(150f, 18f)); kunyeNot.color = Pal.UiVurgu; return k;
        }
        /// <summary>Apolet rutbeye gore cizilir: er-bascavus sirma, tegmen-yuzbasi yildiz, ust rutbe yildiz ve kusak.</summary>
        void RutbeKartDoldur(int r)
        {
            for (int i = apolet.childCount - 1; i >= 0; i--) Destroy(apolet.GetChild(i).gameObject); Color al = new Color(0.95f, 0.70f, 0.28f); int sirma = r <= 4 ? r : 0, yildiz = r >= 5 && r <= 7 ? r - 4 : r >= 8 && r <= 10 ? r - 7 : r == 11 ? 1 : 0;
            for (int i = 0; i < sirma; i++) for (int s = -1; s <= 1; s += 2) { Image c = UIKit.Box("Sirma", apolet, al); UIKit.Place(c.rectTransform, C, new Vector2(s * 15f, (i - (sirma - 1) * 0.5f) * 14f), new Vector2(36f, 6f)); c.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -s * 26f); }
            for (int i = 0; i < yildiz; i++) UIKit.Ikon(apolet, Ik.Yildiz, C, new Vector2((i - (yildiz - 1) * 0.5f) * 27f, r >= 8 ? 10f : 0f), r == 11 ? 46f : 25f, al); if (r >= 8) for (int i = 0; i < (r == 11 ? 2 : 1); i++) { Image k = UIKit.Box("Kusak", apolet, al); UIKit.Place(k.rectTransform, C, new Vector2(0f, -22f - i * 9f), new Vector2(66f, 6f)); }
            kunyeAd.text = Isim(g.save); kunyeRutbe.text = KariyerKurali.Rutbeler[r]; kunyeNot.text = "KARİYERDE +" + Mathf.RoundToInt(KariyerKurali.RutbeCan * r) + " CAN";
        }
    }
}
