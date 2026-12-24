using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Butun ekranlar: ana menu, bolum secimi, oyun, duraklatma, kazandin, kaybettin, ayarlar.</summary>
    public class UIManager : MonoBehaviour
    {
        public Hud hud;
        public Canvas canvas;
        public RectTransform safe;
        public readonly Dictionary<ScreenId, GameObject> panels = new Dictionary<ScreenId, GameObject>();

        GameRoot g;
        Rect lastSafe;
        readonly List<Button> levelButtons = new List<Button>();
        readonly List<Text> levelLabels = new List<Text>();
        Text winInfo, loseInfo; readonly Image[] winYildiz = new Image[3]; readonly List<Image[]> bolumYildiz = new List<Image[]>(); Text toplamYildiz;
        static readonly Color YildizDolu = new Color(1f, 0.80f, 0.22f), YildizBos = new Color(1f, 1f, 1f, 0.18f);
        static Image YildizKoy(Transform p, Vector2 yer, float boy) { Image i = UIKit.Box("Yildiz", p, YildizBos); UIKit.Place(i.rectTransform, C, yer, new Vector2(boy, boy)); if (Gercek.Var) UIKit.Resim(i, "yildiz"); return i; }
        Button nextBtn, hapticBtn, sensorBtn, shakeBtn, otoBtn;
        Slider sensSlider, volSlider;

        static readonly Vector2 C = new Vector2(0.5f, 0.5f), Top = new Vector2(0.5f, 1f), TopLeft = new Vector2(0f, 1f);
        static readonly Vector2 BtnSize = new Vector2(240f, 50f);

        public void Build(GameRoot root)
        {
            g = root;
            GameObject cgo = new GameObject("Arayuz", typeof(RectTransform));
            cgo.layer = Layers.UI;
            cgo.transform.SetParent(transform, false);
            canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler sc = cgo.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(844f, 390f);
            sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            sc.matchWidthOrHeight = 1f;   // yukseklige gore: 1 birim = 1 pt (iPhone 12)
            cgo.AddComponent<GraphicRaycaster>();

            if (EventSystem.current == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.transform.SetParent(transform, false);
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            safe = UIKit.Rect("GuvenliAlan", cgo.transform);
            UIKit.Stretch(safe);

            // Oyun ici
            RectTransform hudRt = UIKit.Rect("Oyun", safe);
            UIKit.Stretch(hudRt);
            hud = hudRt.gameObject.AddComponent<Hud>();
            hud.Build(g, canvas, cgo.transform);
            panels[ScreenId.Game] = hudRt.gameObject;

            BuildMenu(); BuildOyna(); BuildLevelSelect(); BuildSettings(); BuildPause(); BuildWin(); BuildLose(); BuildGelistir();
            ortu = UIKit.Box("Ortu", canvas.transform, Color.black, true); UIKit.Stretch(ortu.rectTransform); ortu.gameObject.SetActive(false);
            UIKit.LabelAt(ortu.transform, "YÜKLENİYOR", 22, C, Vector2.zero, new Vector2(300f, 40f)).color = Pal.UiButton;
            ApplySafeArea();
        }

        Button zorBtn, devamBtn, kariyerBtn, bolumBtn; Text devamAlt, devamOdul, kariyerAlt, kariyerRekor, bolumAlt, menuAlt; Image kariyerDolgu, devamResim; static readonly Color UstaRenk = new Color(1f, 0.32f, 0.2f);
        Image ortu;
        /// <summary>Bolum acilirken birkac kare: ilk cizimler bunun altinda yapilir.</summary>
        public void Ortu(bool v) { if (ortu == null) return; ortu.gameObject.SetActive(v); if (v) ortu.transform.SetAsLastSibling(); }

        // ---------- Odul ve gelistirme ----------

        /// <summary>Donen kart: arkasi kapali gelir, donerek acilir. Zaman durmusken de oynar.</summary>
        class Kart
        {
            public readonly RectTransform rt, on; readonly GameObject arka; readonly UIManager u; float t = -1f, bekle; int tur; public bool Donuyor { get { return t >= 0f; } }
            public Kart(UIManager ui, Transform p, float x, float y) : this(ui, KutuYap(p, x, y)) { }
            static RectTransform KutuYap(Transform p, float x, float y) { Image i = UIKit.Box("Kart", p, KartKoyu); UIKit.Yuvarla(i); UIKit.Place(i.rectTransform, C, new Vector2(x, y), new Vector2(158f, 158f)); return i.rectTransform; }
            public Kart(UIManager ui, RectTransform r)
            {
                u = ui; rt = r; on = UIKit.Rect("On", r); UIKit.Stretch(on); ui.kartlar_.Add(this);
                Image a = UIKit.Box("Arka", r, new Color(0.16f, 0.26f, 0.30f, 1f)); UIKit.Yuvarla(a); UIKit.Stretch(a.rectTransform); arka = a.gameObject;
                Image ic = UIKit.Box("Cerceve", a.transform, new Color(1f, 0.80f, 0.22f, 0.16f)); UIKit.Yuvarla(ic); UIKit.Stretch(ic.rectTransform); ic.rectTransform.offsetMin = new Vector2(9f, 9f); ic.rectTransform.offsetMax = new Vector2(-9f, -9f);
                Image y = UIKit.Box("Yildiz", a.transform, YildizDolu); UIKit.Place(y.rectTransform, C, Vector2.zero, new Vector2(64f, 64f)); if (Gercek.Var) UIKit.Resim(y, "yildiz"); arka.SetActive(false);
            }
            public void Goster(bool v) { rt.gameObject.SetActive(v); }
            /// <summary>yarim: tek sayi ise kapali baslar, acik biter.</summary>
            public void Cevir(float gecikme, int yarim) { bekle = gecikme; tur = yarim; t = 0f; Ciz(0f); }
            public void Bitir() { if (t < 0f) return; t = -1f; bekle = 0f; Ciz(1f); }
            void Ciz(float k) { float e = 1f - (1f - k) * (1f - k) * (1f - k), c = Mathf.Cos((1f - e) * tur * Mathf.PI); bool o = c >= 0f; on.gameObject.SetActive(o); arka.SetActive(!o); rt.localScale = new Vector3(Mathf.Max(0.02f, Mathf.Abs(c)), 1f + 0.10f * Mathf.Sin(Mathf.PI * k), 1f); }
            public void Tick(float udt)
            {
                if (t < 0f || !rt.gameObject.activeInHierarchy) return;
                if (bekle > 0f) { bekle -= udt; if (bekle <= 0f) u.g.audioHub.Play(Sfx.Kart, 0.7f); return; }
                t += udt; float k = Mathf.Clamp01(t / (0.32f + 0.18f * tur)); Ciz(k); if (k >= 1f) t = -1f;
            }
        }
        readonly List<Kart> kartlar_ = new List<Kart>(); readonly Kart[] secKart = new Kart[3]; Kart winKart; int secilen = -1; float secT; Text kartBaslik; Image kartIsik; readonly Image[] sacilan = new Image[14];
        /// <summary>Kart yerine oturunca cevresine yildizlar sacilir.</summary>
        void Sac(float t)
        {
            for (int i = 0; i < sacilan.Length; i++)
            {
                float d = (i % 3) * 0.05f, u = Mathf.Clamp01((t - d) / 0.95f); bool v = t > d && u < 1f; if (sacilan[i].gameObject.activeSelf != v) sacilan[i].gameObject.SetActive(v); if (!v) continue;
                float a = i * 2f * Mathf.PI / sacilan.Length + (i % 2) * 0.2f, e = 1f - (1f - u) * (1f - u), r = 90f + (150f + 40f * (i % 3)) * e; RectTransform s = sacilan[i].rectTransform;
                s.anchoredPosition = new Vector2(Mathf.Cos(a) * r * 1.25f, -28f + Mathf.Sin(a) * r * 0.75f - 40f * u * u); s.localRotation = Quaternion.Euler(0f, 0f, u * 220f * (i % 2 == 0 ? 1f : -1f)); float b = (0.7f + 0.3f * (i % 3)) * (1f - 0.5f * u); s.localScale = new Vector3(b, b, 1f);
                Color c = YildizDolu; c.a = Mathf.Clamp01((1f - u) * 2.2f); sacilan[i].color = c;
            }
        }

        /// <summary>Secilen kart doner, buyuyup ortaya gelir; otekiler cekilir. Sonra odul islenir.</summary>
        void KartaBas(int i)
        {
            if (secilen >= 0) return; for (int k = 0; k < 3; k++) if (secKart[k].Donuyor) { secKart[k].Bitir(); }
            secilen = i; secT = 0f; secKart[i].Cevir(0f, 4); kartBaslik.text = Techizat.Ad(Techizat.Kartlar(g.save)[i]) + " SENİN!"; kartKalan.text = ""; g.audioHub.Play(Sfx.Odul, 0.9f); g.Haptic(1);
        }
        /// <summary>Testler: suren kart hareketini sonuna getirir.</summary>
        public void KartlariBitir() { for (int i = 0; i < kartlar_.Count; i++) kartlar_[i].Bitir(); }
        void KartTick(float udt)
        {
            for (int i = 0; i < kartlar_.Count; i++) kartlar_[i].Tick(udt);
            if (secilen < 0) return;
            secT += udt; float u = Mathf.Clamp01(secT / 0.55f); u = u * u * (3f - 2f * u);
            for (int i = 0; i < 3; i++)
            {
                RectTransform r = secKart[i].rt; if (i == secilen) { r.anchoredPosition = Vector2.Lerp(KartYeri(i), new Vector2(0f, -28f), u); r.SetAsLastSibling(); if (!secKart[i].Donuyor) r.localScale = Vector3.one * Mathf.Lerp(1f, 1.22f, Mathf.Clamp01((secT - 1.0f) / 0.2f)); }
                else r.localScale = Vector3.one * Mathf.Max(0.001f, 1f - u);
            }
            Color c = kartIsik.color; c.a = 0.55f * Mathf.Clamp01((secT - 0.5f) / 0.4f) * Mathf.Clamp01((2.1f - secT) / 0.3f); kartIsik.color = c; float b = 1f + 0.06f * Mathf.Sin(secT * 7f); kartIsik.rectTransform.localScale = new Vector3(b, b, 1f);
            Sac(secT - 0.85f); if (secT >= 2.1f) { Sac(-1f); int s = secilen; secilen = -1; g.KartSec(s); }
        }
        static Vector2 KartYeri(int i) { return new Vector2((i - 1) * 204f, -28f); }

        class OdulKutu { public Text ust, ad, acik; public Image resim; public GameObject[] hepsi; }
        OdulKutu winOdul, winSiradaki, menuSiradaki; Button menuGelistir, winNext; readonly Text[] kartAd = new Text[3], kartAcik = new Text[3]; readonly Button[] kartlar = new Button[3]; Text kartKalan;

        OdulKutu Odul_(Transform p, float x, float y)
        {
            OdulKutu o = new OdulKutu();
            o.ust = UIKit.LabelAt(p, "", 14, C, new Vector2(x, y), new Vector2(190f, 20f)); o.ust.color = YildizDolu;
            o.resim = UIKit.Box("OdulResim", p, Color.white); UIKit.Place(o.resim.rectTransform, C, new Vector2(x, y - 40f), new Vector2(128f, 58f)); o.resim.preserveAspect = true;
            o.ad = UIKit.LabelAt(p, "", 19, C, new Vector2(x, y - 82f), new Vector2(190f, 24f)); o.acik = UIKit.LabelAt(p, "", 13, C, new Vector2(x, y - 113f), new Vector2(190f, 36f)); return o;
        }
        static string Resim_(Odul o) { return o == Odul.Pompali ? "resim_pompali" : o == Odul.Tabanca ? "resim_tabanca" : o == Odul.Hafif ? "resim_hafif" : o == Odul.KaptanTufegi ? "resim_tufek" : null; }
        static void Doldur(OdulKutu k, int bolum, string ust, string acik)
        {
            bool v = bolum >= 0; k.ust.text = v ? ust : ""; Odul o = v ? Techizat.Tablo[bolum] : Odul.Gelistirme; k.ad.text = v ? Techizat.Ad(o) : ""; k.acik.text = v ? acik : "";
            string r = v ? Resim_(o) : null; k.resim.gameObject.SetActive(v && Gercek.Var); if (v && Gercek.Var) { UIKit.Resim(k.resim, r ?? "yildiz"); k.resim.color = r == null ? YildizDolu : (o == Odul.KaptanTufegi ? new Color(1f, 0.82f, 0.45f) : Color.white); }
        }

        void BuildGelistir()
        {
            Transform p = Panel(ScreenId.Gelistir, "Gelistir", Gercek.Var ? 0.7f : 1f);
            kartBaslik = UIKit.LabelAt(p, "", 30, Top, new Vector2(0f, -16f), new Vector2(420f, 44f)); kartBaslik.color = Pal.UiButton; kartIsik = UIKit.Box("Isik", p, new Color(1f, 0.78f, 0.25f, 0f)); UIKit.Place(kartIsik.rectTransform, C, new Vector2(0f, -28f), new Vector2(420f, 420f)); if (Gercek.Var) UIKit.Resim(kartIsik, "isilti");
            kartKalan = UIKit.LabelAt(p, "", 16, Top, new Vector2(0f, -62f), new Vector2(420f, 22f));
            UIKit.Btn(p, "SONRA", TopLeft, new Vector2(16f, -16f), new Vector2(96f, 44f), Click(() => { if (secilen < 0) g.Back(); }), 18);
            for (int i = 0; i < sacilan.Length; i++) { sacilan[i] = UIKit.Box("Sacilan", p, YildizDolu); UIKit.Place(sacilan[i].rectTransform, C, Vector2.zero, new Vector2(34f, 34f)); if (Gercek.Var) UIKit.Resim(sacilan[i], "yildiz"); sacilan[i].gameObject.SetActive(false); }
            for (int i = 0; i < 3; i++)
            {
                int k = i; kartlar[i] = UIKit.Btn(p, "", C, new Vector2((i - 1) * 204f, -28f), new Vector2(188f, 176f), Click(() => KartaBas(k)), 15);
                RectTransform r = kartlar[i].GetComponentInChildren<Text>().rectTransform; r.offsetMin = new Vector2(12f, 12f); r.offsetMax = new Vector2(-12f, -70f); kartAcik[i] = kartlar[i].GetComponentInChildren<Text>();
                kartAd[i] = UIKit.Label("Ad", kartlar[i].transform, "", 21, Color.white); UIKit.Place(kartAd[i].rectTransform, Top, new Vector2(0f, -22f), new Vector2(164f, 34f));
                secKart[i] = new Kart(this, (RectTransform)kartlar[i].transform); kartAcik[i].transform.SetParent(secKart[i].on, false); kartAd[i].transform.SetParent(secKart[i].on, false); secKart[i].rt.pivot = C;
            }
        }

        void GelistirDoldur()
        {
            secilen = -1; Sac(-1f); kartBaslik.text = "GELİŞTİRME SEÇ"; Color ik = kartIsik.color; ik.a = 0f; kartIsik.color = ik; for (int i = 0; i < 3; i++) { secKart[i].rt.localScale = Vector3.one; secKart[i].rt.anchoredPosition = KartYeri(i); secKart[i].Cevir(0.25f + 0.22f * i, 1); }
            int n = Techizat.Bekleyen(g.save); Guc[] k = Techizat.Kartlar(g.save); kartKalan.text = n > 1 ? n + " seçim hakkın var, seçtiğin kalıcı" : "Seçtiğin kalıcı olarak sende kalır";
            for (int i = 0; i < 3; i++) { kartAd[i].text = Techizat.Ad(k[i]); kartAcik[i].text = Techizat.Aciklama(k[i]) + (g.save.guc[(int)k[i]] > 0 ? "\n(2. kademe)" : ""); }
        }

        Transform Panel(ScreenId id, string name, float alpha)
        {
            Color c = Pal.UiPanel; c.a = alpha;
            Image bg = UIKit.Box(name, canvas.transform, c, true);   // arkaya dokunmayi keser
            UIKit.Stretch(bg.rectTransform);
            RectTransform inner = UIKit.Rect("Icerik", bg.transform);
            inner.anchorMin = safe.anchorMin; inner.anchorMax = safe.anchorMax;
            inner.offsetMin = Vector2.zero; inner.offsetMax = Vector2.zero;
            panels[id] = bg.gameObject;
            return inner;
        }

        /// <summary>Bir bolge ilk kez aciliyorsa once YUKLENIYOR gorunur, yukleme sonraki karede baslar: dokunus donuk menude kalmaz.</summary>
        Action Yukle(Func<int> hangi, Action a) { return Click(() => { if (!g.IlkAcilis(hangi())) { a(); return; } if (yukleniyor) return; yukleniyor = true; Ortu(true); StartCoroutine(Sonra(a)); }); }
        bool yukleniyor;
        System.Collections.IEnumerator Sonra(Action a) { yield return null; yield return null; yukleniyor = false; Ortu(false); a(); }

        Action Click(Action a) { return () => { g.audioHub.Play(Sfx.Click, 0.7f); a(); }; }

        void BuildMenu()
        {
            Transform p = Panel(ScreenId.MainMenu, "AnaMenu", Gercek.Var ? 0.38f : 1f);
            UIKit.LabelAt(p, "ALABORA", 60, Top, new Vector2(0f, -34f), new Vector2(440f, 74f)).color = Pal.UiButton;
            UIKit.LabelAt(p, "Platformu yatır, düşmanı denize dök", 16, Top, new Vector2(0f, -110f), new Vector2(440f, 24f));
            UIKit.Btn(p, "OYNA", C, new Vector2(0f, -10f), new Vector2(240f, 56f), Click(g.OpenOyna), 24);
            menuAlt = UIKit.LabelAt(p, "", 16, C, new Vector2(0f, -51f), new Vector2(240f, 20f)); menuAlt.color = YildizDolu;
            UIKit.Btn(p, "AYARLAR", C, new Vector2(0f, -90f), BtnSize, Click(g.OpenSettings));
            menuSiradaki = Odul_(p, 230f, 44f); menuGelistir = UIKit.Btn(p, "", C, new Vector2(-230f, -70f), new Vector2(180f, 50f), Click(g.OpenGelistir), 17);
        }

        static readonly Color KartKoyu = new Color(0.12f, 0.19f, 0.22f, 0.94f);

        /// <summary>OYNA'nin icindeki secim: kaldigin yer, kariyer modu, bolumler.</summary>
        void BuildOyna()
        {
            Transform p = Panel(ScreenId.Oyna, "Oyna", Gercek.Var ? 0.55f : 1f);
            UIKit.LabelAt(p, "OYNA", 30, Top, new Vector2(0f, -16f), new Vector2(300f, 44f));
            UIKit.Btn(p, "GERİ", TopLeft, new Vector2(16f, -16f), new Vector2(96f, 44f), Click(g.ToMenu), 18);
            devamBtn = UIKit.Btn(p, "DEVAM ET", C, new Vector2(0f, 66f), new Vector2(560f, 100f), Yukle(() => g.SonBolum, g.PlayLatest), 30);
            KartYazi(devamBtn, 22f, 230f, 48f, 8f); devamAlt = AltYazi(devamBtn.transform, "", 18, new Vector2(22f, 14f), new Vector2(330f, 26f));
            devamOdul = UIKit.LabelAt(devamBtn.transform, "", 15, new Vector2(1f, 0f), new Vector2(-14f, 12f), new Vector2(180f, 22f));
            devamResim = UIKit.Box("Resim", devamBtn.transform, Color.white); UIKit.Place(devamResim.rectTransform, new Vector2(1f, 1f), new Vector2(-44f, -10f), new Vector2(120f, 52f)); devamResim.preserveAspect = true;
            kariyerBtn = UIKit.Btn(p, "KARİYER", C, new Vector2(-143f, -78f), new Vector2(274f, 152f), Yukle(() => g.save.unlocked > 6 ? GameConfig.SonsuzNo : -1, g.SonsuzOyna), 26);
            ColorBlock cbk = kariyerBtn.colors; cbk.disabledColor = Color.white; kariyerBtn.colors = cbk; KartYazi(kariyerBtn, 18f, 12f, 106f, 10f); kariyerAlt = AltYazi(kariyerBtn.transform, "", 17, new Vector2(18f, 76f), new Vector2(240f, 28f));
            Image yol = UIKit.Box("Yol", kariyerBtn.transform, new Color(1f, 1f, 1f, 0.16f)); UIKit.Place(yol.rectTransform, Vector2.zero, new Vector2(18f, 62f), new Vector2(238f, 8f)); kariyerDolgu = UIKit.Box("Dolgu", yol.transform, YildizDolu); UIKit.Stretch(kariyerDolgu.rectTransform);
            kariyerRekor = AltYazi(kariyerBtn.transform, "", 16, new Vector2(18f, 10f), new Vector2(240f, 46f));
            bolumBtn = UIKit.Btn(p, "BÖLÜMLER", C, new Vector2(143f, -78f), new Vector2(274f, 152f), Click(g.OpenLevelSelect), 26);
            KartYazi(bolumBtn, 18f, 12f, 106f, 10f); bolumAlt = AltYazi(bolumBtn.transform, "", 17, new Vector2(18f, 10f), new Vector2(240f, 92f)); bolumBtn.targetGraphic.color = KartKoyu;
        }
        static void KartYazi(Button b, float sol, float sag, float alt, float ust) { Text t = b.GetComponentInChildren<Text>(); t.alignment = TextAnchor.MiddleLeft; t.rectTransform.offsetMin = new Vector2(sol, alt); t.rectTransform.offsetMax = new Vector2(-sag, -ust); }
        static Text AltYazi(Transform p, string s, int punto, Vector2 yer, Vector2 boy) { return UIKit.LabelAt(p, s, punto, Vector2.zero, yer, boy, TextAnchor.MiddleLeft); }

        void OynaDoldur()
        {
            int b = g.SonBolum; LevelCfg l = g.cfg.levels[b]; bool bitti = Techizat.Biten(g.save) >= Techizat.Tablo.Length; Odul o = Techizat.Tablo[b];
            devamAlt.text = (b + 1) + ". Bölüm  ·  " + l.title + "  ·  " + Gorev(l); devamOdul.text = bitti ? "Hepsi bitti" : "Ödül: " + Techizat.Ad(o);
            string r = Resim_(o); if (Gercek.Var) { UIKit.Resim(devamResim, r ?? "yildiz"); devamResim.color = r == null ? YildizDolu : Color.white; }
            bool ac = g.save.unlocked > 6; int k = g.save.kariyer, ru = g.save.Rutbe; kariyerBtn.interactable = ac; kariyerBtn.targetGraphic.color = ac ? new Color(0.55f, 0.13f, 0.10f, 0.96f) : KartKoyu;
            kariyerAlt.text = ac ? "Rütbe: " + KariyerKurali.Rutbeler[ru] : "6. bölümü bitirince açılır"; kariyerDolgu.rectTransform.anchorMax = new Vector2(ac ? KariyerKurali.Yol(k) : 0f, 1f);
            int rk = g.save.rekor[GameConfig.SonsuzNo]; kariyerRekor.text = !ac ? "Kolaydan ustaya bitmeyen akınlar" : (rk > 0 ? "Rekor " + KariyerKurali.Sayi(rk) + (g.save.enIyiAkin > 0 ? "\nEn iyi akın " + g.save.enIyiAkin : "") : "Kolaydan ustaya, dayanabildiğin kadar");
            bolumAlt.text = g.cfg.levels.Length + " bölüm: Platform ve Ada\nYıldız " + g.save.ToplamYildiz + " / " + g.cfg.levels.Length * 3 + "\nZorluk: " + (g.save.usta ? "Usta" : "Normal");
        }
        static string Gorev(LevelCfg l)
        {
            switch (l.hedef) { case Hedef.HayattaKal: return l.hedefSayi + " sn hayatta kal"; case Hedef.DenizeDok: return l.hedefSayi + " düşmanı denize dök"; case Hedef.NisanciAvi: return l.hedefSayi + " nişancıyı avla"; default: return "Hepsini temizle"; }
        }

        void BuildLevelSelect()
        {
            Transform p = Panel(ScreenId.LevelSelect, "BolumSecimi", Gercek.Var ? 0.62f : 1f);
            UIKit.LabelAt(p, "BÖLÜM SEÇ", 30, Top, new Vector2(0f, -16f), new Vector2(300f, 44f));
            UIKit.Btn(p, "GERİ", TopLeft, new Vector2(16f, -16f), new Vector2(96f, 44f), Click(g.OpenOyna), 18);
            UIKit.LabelAt(p, "PLATFORM", 17, C, new Vector2(0f, 92f), new Vector2(300f, 22f)).color = Pal.UiButton; UIKit.LabelAt(p, "ADA", 17, C, new Vector2(0f, -34f), new Vector2(300f, 22f)).color = Pal.UiButton;
            zorBtn = UIKit.Btn(p, "", C, new Vector2(0f, -160f), new Vector2(260f, 44f), Click(g.ZorlukDegis), 16);
            toplamYildiz = UIKit.LabelAt(p, "", 18, new Vector2(1f, 1f), new Vector2(-16f, -20f), new Vector2(130f, 30f), TextAnchor.MiddleRight); toplamYildiz.color = YildizDolu;
            int n = g.cfg.levels.Length;
            for (int i = 0; i < n; i++)
            {
                int index = i;
                int col = i % 6, row = i / 6;
                Button b = UIKit.Btn(p, "", C, new Vector2((col - 2.5f) * 104f, 36f - row * 126f), new Vector2(96f, 84f),
                                     Yukle(() => index, () => g.Play(index)), 16);
                RectTransform yz = b.GetComponentInChildren<Text>().rectTransform; yz.offsetMin = new Vector2(5f, 24f);
                string rs = i < Techizat.Tablo.Length ? Resim_(Techizat.Tablo[i]) : null; if (rs != null && Gercek.Var) { Image ri = UIKit.Box("Odul", b.transform, new Color(1f, 1f, 1f, 0.9f)); UIKit.Place(ri.rectTransform, new Vector2(1f, 1f), new Vector2(-4f, -3f), new Vector2(40f, 18f)); UIKit.Resim(ri, rs); ri.preserveAspect = true; }
                Image[] ys = new Image[3]; for (int k = 0; k < 3; k++) ys[k] = YildizKoy(b.transform, new Vector2((k - 1) * 20f, -29f), 16f); bolumYildiz.Add(ys);
                levelButtons.Add(b);
                levelLabels.Add(b.GetComponentInChildren<Text>());
            }
        }

        void BuildSettings()
        {
            Transform p = Panel(ScreenId.Settings, "Ayarlar", Gercek.Var ? 0.62f : 1f);
            UIKit.LabelAt(p, "AYARLAR", 30, Top, new Vector2(0f, -12f), new Vector2(300f, 44f));
            UIKit.Btn(p, "GERİ", TopLeft, new Vector2(16f, -16f), new Vector2(96f, 44f), Click(g.Back), 18);
            float y = 92f; const float adim = 47f;
            Vector2 ls = new Vector2(190f, 44f), cs = new Vector2(200f, 44f);
            UIKit.LabelAt(p, "Hassasiyet", 18, C, new Vector2(-105f, y), ls, TextAnchor.MiddleLeft);
            sensSlider = UIKit.SliderAt(p, C, new Vector2(105f, y), cs, 0.3f, 2f, g.save.sensitivity, v => { g.save.sensitivity = v; g.SaveSettings(); });
            y -= adim;
            UIKit.LabelAt(p, "Ses", 18, C, new Vector2(-105f, y), ls, TextAnchor.MiddleLeft);
            volSlider = UIKit.SliderAt(p, C, new Vector2(105f, y), cs, 0f, 1f, g.save.volume, v => { g.save.volume = v; g.SaveSettings(); });
            y -= adim;
            UIKit.LabelAt(p, "Titreşim", 18, C, new Vector2(-105f, y), ls, TextAnchor.MiddleLeft);
            hapticBtn = UIKit.Btn(p, "", C, new Vector2(105f, y), cs, Click(() => { g.save.haptics = !g.save.haptics; g.SaveSettings(); RefreshSettings(); }), 18);
            y -= adim;
            UIKit.LabelAt(p, "Sensörle eğim", 18, C, new Vector2(-105f, y), ls, TextAnchor.MiddleLeft);
            sensorBtn = UIKit.Btn(p, "", C, new Vector2(105f, y), cs, Click(() => { g.save.sensor = !g.save.sensor; g.SaveSettings(); RefreshSettings(); }), 18);
            y -= adim;
            UIKit.LabelAt(p, "Ekran sarsıntısı", 18, C, new Vector2(-105f, y), ls, TextAnchor.MiddleLeft);
            Button sb = UIKit.Btn(p, "", C, new Vector2(105f, y), cs, Click(() => { g.save.shake = !g.save.shake; g.SaveSettings(); RefreshSettings(); }), 18); shakeBtn = sb;
            y -= adim;
            UIKit.LabelAt(p, "Otomatik ateş", 18, C, new Vector2(-105f, y), ls, TextAnchor.MiddleLeft);
            otoBtn = UIKit.Btn(p, "", C, new Vector2(105f, y), cs, Click(() => { g.save.autoFire = !g.save.autoFire; g.SaveSettings(); RefreshSettings(); }), 18);
        }

        Button bitirBtn;
        void BuildPause()
        {
            Transform p = Panel(ScreenId.Pause, "Duraklatma", Gercek.Var ? 0.6f : 0.85f);
            UIKit.LabelAt(p, "DURAKLATILDI", 30, C, new Vector2(0f, 130f), new Vector2(320f, 44f));
            UIKit.Btn(p, "DEVAM", C, new Vector2(0f, 62f), BtnSize, Click(g.Resume));
            bitirBtn = UIKit.Btn(p, "YENİDEN BAŞLA", C, new Vector2(0f, 4f), BtnSize, Click(() => { if (g.Sonsuz) g.KariyerBitir(); else g.Restart(); }));
            UIKit.Btn(p, "AYARLAR", C, new Vector2(0f, -54f), BtnSize, Click(g.OpenSettings));
            UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -112f), BtnSize, Click(g.ToMenu));
        }

        void BuildWin()
        {
            Transform p = Panel(ScreenId.Win, "Kazandin", Gercek.Var ? 0.55f : 0.9f);
            UIKit.LabelAt(p, "KAZANDIN!", 46, C, new Vector2(0f, 142f), new Vector2(360f, 56f)).color = Pal.UiButton;
            for (int i = 0; i < 3; i++) winYildiz[i] = YildizKoy(p, new Vector2((i - 1) * 50f, 92f), 42f);
            winInfo = UIKit.LabelAt(p, "", 18, C, new Vector2(0f, 46f), new Vector2(600f, 40f));
            winKart = new Kart(this, p, 216f, -57f); winKart.rt.sizeDelta = new Vector2(180f, 164f); winOdul = Odul_(winKart.on, 0f, 66f); winSiradaki = Odul_(p, -230f, 8f);
            nextBtn = UIKit.Btn(p, "SONRAKİ BÖLÜM", C, new Vector2(0f, -6f), BtnSize, Click(g.NextLevel));
            UIKit.Btn(p, "TEKRAR OYNA", C, new Vector2(0f, -64f), BtnSize, Click(g.Restart));
            UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -122f), BtnSize, Click(g.ToMenu));
        }

        Text loseBaslik, rutbeYazi; Kart rutbeKart; OdulKutu rutbeKutu;
        void BuildLose()
        {
            Transform p = Panel(ScreenId.Lose, "Kaybettin", Gercek.Var ? 0.6f : 0.9f);
            loseBaslik = UIKit.LabelAt(p, "KAYBETTİN", 46, C, new Vector2(0f, 110f), new Vector2(420f, 60f)); rutbeYazi = UIKit.LabelAt(p, "", 17, C, new Vector2(0f, 36f), new Vector2(520f, 20f)); rutbeYazi.color = YildizDolu; rutbeKart = new Kart(this, p, 262f, -58f); rutbeKutu = Odul_(rutbeKart.on, 0f, 61f); foreach (Text rt_ in new[] { rutbeKutu.ust, rutbeKutu.ad, rutbeKutu.acik }) rt_.rectTransform.sizeDelta = new Vector2(148f, rt_.rectTransform.sizeDelta.y);
            loseInfo = UIKit.LabelAt(p, "Bölüm baştan başlar", 18, C, new Vector2(0f, 60f), new Vector2(520f, 28f));
            UIKit.Btn(p, "TEKRAR DENE", C, new Vector2(0f, 0f), BtnSize, Click(g.Restart));
            UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -58f), BtnSize, Click(g.ToMenu));
        }

        /// <summary>Kaybedene o anki eksigine gore tek satir yol gosterir.</summary>
        string Ipucu()
        {
            if (g.egmeSayisi == 0) return "İpucu: EĞ'ye basılı tut, telefonu yatır (yatırmasan da olur); düşman denize kaysın";
            if (g.level != null && g.levelIndex >= 2 && g.yardim.Seri % 2 == 1) return "İpucu: kalkan önden mermi geçirmez, EĞ ile devir";
            if (g.levelIndex == 11) return "İpucu: Kaptan'ın ayaklarına ateş et; dalgayla aynı anda EĞ";
            if (g.level != null && g.level.nests.Count > 0 && g.yardim.Seri % 2 == 0) return "İpucu: lazer üzerine gelince yana koş; kırmızı varilleri kalabalığa patlat";
            if (g.levelIndex >= 4) return "İpucu: mıknatıslının ayaklarına ateş et, sonra EĞ";
            return "İpucu: sandığın arkasına geç, canın dolsun";
        }

        static string OnOff(bool v) { return v ? "AÇIK" : "KAPALI"; }

        void SetToggle(Button b, bool v)
        {
            b.GetComponentInChildren<Text>().text = OnOff(v);
            b.targetGraphic.color = v ? Pal.UiButton : Pal.UiDim;
        }

        public void RefreshSettings()
        {
            SetToggle(hapticBtn, g.save.haptics);
            SetToggle(sensorBtn, g.save.sensor);
            SetToggle(shakeBtn, g.save.shake); SetToggle(otoBtn, g.save.autoFire);
            sensSlider.SetValueWithoutNotify(g.save.sensitivity);
            volSlider.SetValueWithoutNotify(g.save.volume);
        }

        public void Show(ScreenId id)
        {
            foreach (KeyValuePair<ScreenId, GameObject> kv in panels)
            {
                bool on = kv.Key == id || (!Gercek.Var && kv.Key == ScreenId.Game && (id == ScreenId.Pause || id == ScreenId.Win || id == ScreenId.Lose));
                if (kv.Value.activeSelf != on) kv.Value.SetActive(on);
            }
            hud.OnShown(id == ScreenId.Game);
            if (id == ScreenId.LevelSelect)
            {
                for (int i = 0; i < levelButtons.Count; i++)
                {
                    bool open = g.save.IsUnlocked(i);
                    levelButtons[i].interactable = open;
                    levelButtons[i].targetGraphic.color = open ? Pal.UiButton : Pal.UiDim;
                    int yi = g.save.YildizAl(i); for (int k = 0; k < 3; k++) { bolumYildiz[i][k].color = k < yi ? (g.save.usta ? UstaRenk : YildizDolu) : YildizBos; bolumYildiz[i][k].gameObject.SetActive(open); }
                    levelLabels[i].text = (i + 1) + "\n" + (open ? g.cfg.levels[i].title : "KİLİTLİ");
                }
            }
            if (id == ScreenId.LevelSelect) { zorBtn.GetComponentInChildren<Text>().text = g.save.usta ? "ZORLUK: USTA" : "ZORLUK: NORMAL"; zorBtn.targetGraphic.color = g.save.usta ? new Color(0.62f, 0.10f, 0.08f, 0.95f) : Pal.UiDim; }
            if (id == ScreenId.Oyna) OynaDoldur();
            if (id == ScreenId.LevelSelect) toplamYildiz.text = g.save.ToplamYildiz + " / " + g.cfg.levels.Length * 3;
            else if (id == ScreenId.Settings) RefreshSettings();
            else if (id == ScreenId.Gelistir) GelistirDoldur();
            else if (id == ScreenId.Pause) bitirBtn.GetComponentInChildren<Text>().text = g.Sonsuz ? "BİTİR VE KAYDET" : "YENİDEN BAŞLA";
            else if (id == ScreenId.MainMenu)
            {
                int sb = g.SonBolum; menuAlt.text = Techizat.Biten(g.save) >= Techizat.Tablo.Length ? "Bütün bölümler bitti" : (sb + 1) + ". Bölüm  ·  " + g.cfg.levels[sb].title;
                int s = Techizat.Siradaki(Techizat.Biten(g.save)), b = Techizat.Bekleyen(g.save); Doldur(menuSiradaki, s, "SIRADAKİ BÜYÜK ÖDÜL", s < 0 ? "" : (s + 1) + ". bölümün sonunda");
                menuGelistir.gameObject.SetActive(b > 0); menuGelistir.GetComponentInChildren<Text>().text = "GELİŞTİRME (" + b + ")";
            }
            else if (id == ScreenId.Win)
            {
                bool last = g.levelIndex >= g.cfg.levels.Length - 1;
                nextBtn.gameObject.SetActive(!last || (!GameRoot.BotMode && Techizat.Bekleyen(g.save) > 0)); nextBtn.GetComponentInChildren<Text>().text = !GameRoot.BotMode && Techizat.Bekleyen(g.save) > 0 ? "ÖDÜLÜNÜ SEÇ" : "SONRAKİ BÖLÜM";
                Doldur(winOdul, g.kazanilan, "KAZANDIN", g.kazanilan < 0 ? "" : Techizat.Aciklama(Techizat.Tablo[g.kazanilan])); int sr = Techizat.Siradaki(Techizat.Biten(g.save)); Doldur(winSiradaki, sr, "SIRADAKİ BÜYÜK ÖDÜL", sr < 0 ? "" : (sr + 1) + ". bölümün sonunda");
                winKart.Goster(g.kazanilan >= 0); if (g.kazanilan >= 0) winKart.Cevir(0.6f, 3);
                for (int k = 0; k < 3; k++) winYildiz[k].color = k < g.sonYildiz ? (g.save.usta ? UstaRenk : YildizDolu) : YildizBos;
                int tp = g.sonToplam; bool az = Yildiz.AzHasar(g.player.health.Toplam, tp), cok = Yildiz.CokDeniz(g.bolumDenize, tp);
                string eksik = az && cok ? "Üç yıldız! Kusursuz" : (!cok ? "Yıldız için: düşmanların en az %40'ını denize dök" : "Yıldız için: en fazla " + Mathf.RoundToInt(Yildiz.HasarSiniri(tp)) + " hasar al");
                winInfo.text = (last ? "Kaptan yenildi!   Sıradaki durak: ORMAN (çok yakında)" : (g.levelCfgHeli ? "Platformdan kurtuldun!   Sıradaki durak: ADA" : "Puan " + g.puan.Toplam + (g.rekorOldu ? "   YENİ REKOR!" : "   ·   rekor " + g.save.rekor[g.levelIndex]) + "   ·   " + Mathf.RoundToInt(g.levelTime) + " sn")) + "\n" + eksik;
            }
            else if (id == ScreenId.Lose)
            {
                bool k = g.Sonsuz; loseBaslik.text = k ? "AKIN " + (g.Akin + 1) + "  ·  " + KariyerKurali.KademeAd[g.Kademe] : "KAYBETTİN"; loseBaslik.color = k ? Pal.UiButton : Pal.Enemy; int ru = g.save.Rutbe; bool terfi = k && ru > g.rutbeOnce;
                loseInfo.text = k ? "Puan " + KariyerKurali.Sayi(g.puan.Toplam) + (g.rekorOldu ? "   YENİ REKOR!" : "   ·   rekor " + KariyerKurali.Sayi(g.save.rekor[GameConfig.SonsuzNo])) : Ipucu();
                rutbeYazi.text = !k ? "" : "Rütbe: " + KariyerKurali.Rutbeler[ru] + (ru < KariyerKurali.Esik.Length - 1 ? "   ·   " + KariyerKurali.Rutbeler[ru + 1] + " için " + KariyerKurali.Sayi(KariyerKurali.Esik[ru + 1] - g.save.kariyer) + " puan" : "");
                rutbeKart.Goster(terfi); if (terfi) { rutbeKutu.ust.text = "TERFİ ETTİN"; rutbeKutu.ad.text = KariyerKurali.Rutbeler[ru]; rutbeKutu.acik.text = "Kariyerde +" + Mathf.RoundToInt(KariyerKurali.RutbeCan * ru) + " can"; if (Gercek.Var) { UIKit.Resim(rutbeKutu.resim, "yildiz"); rutbeKutu.resim.color = YildizDolu; } rutbeKart.Cevir(0.5f, 3); }
            }
        }

        void Update()
        {
            if (Screen.safeArea != lastSafe) ApplySafeArea();
            KartTick(Time.unscaledDeltaTime);
        }

        /// <summary>Centik ve yuvarlak koselerde tasmayi onler.</summary>
        void ApplySafeArea()
        {
            lastSafe = Screen.safeArea;
            float w = Mathf.Max(1, Screen.width), h = Mathf.Max(1, Screen.height);
            Vector2 min = new Vector2(lastSafe.xMin / w, lastSafe.yMin / h);
            Vector2 max = new Vector2(lastSafe.xMax / w, lastSafe.yMax / h);
            if (max.x <= min.x || max.y <= min.y) { min = Vector2.zero; max = Vector2.one; }
            Set(safe, min, max);
            foreach (KeyValuePair<ScreenId, GameObject> kv in panels)
            {
                if (kv.Key == ScreenId.Game) continue;
                Set((RectTransform)kv.Value.transform.GetChild(0), min, max);
            }
        }

        static void Set(RectTransform r, Vector2 min, Vector2 max)
        {
            r.anchorMin = min; r.anchorMax = max; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }
    }
}
