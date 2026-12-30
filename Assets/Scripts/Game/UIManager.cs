using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Butun ekranlar: ana menu, bolum secimi, oyun, duraklatma, kazandin, kaybettin, ayarlar.</summary>
    public partial class UIManager : MonoBehaviour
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
        static readonly Color YildizDolu = new Color(0.95f, 0.66f, 0.28f), YildizBos = new Color(0.05f, 0.06f, 0.07f, 0.75f);
        static Image YildizKoy(Transform p, Vector2 yer, float boy) { return UIKit.Ikon(p, Ik.Yildiz, C, yer, boy, YildizBos); }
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
            cgo.AddComponent<GraphicRaycaster>(); canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3;   // levha ayarlari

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

            BuildMenu(); BuildOyna(); BuildLevelSelect(); BuildSettings(); BuildPause(); BuildWin(); BuildLose(); BuildGelistir(); BuildGorev(); BuildCephanelik(); BuildProfil(); BuildYas(); BuildDugmeler(); BuildOzel(); SonucEkle(); YeniKur(); BuildOrtak();
            ortu = UIKit.Box("Ortu", canvas.transform, Color.black, true); UIKit.Stretch(ortu.rectTransform); ortu.gameObject.SetActive(false);
            UIKit.Vur(UIKit.LabelAt(ortu.transform, "YÜKLENİYOR", 26, C, Vector2.zero, new Vector2(300f, 40f))).color = Pal.UiVurgu;
            ApplySafeArea();
        }

        Button zorBtn, devamBtn, kariyerBtn, bolumBtn; Text devamAlt, devamOdul, kariyerAlt, kariyerRekor, bolumAlt, menuAlt; Levha kariyerDolgu, devamFoto; static readonly Color UstaRenk = new Color(1f, 0.32f, 0.2f), EfsaneRenk = new Color(0.50f, 0.82f, 1f); Text efsaneNot; Color ZorRenk { get { return !g.save.usta ? YildizDolu : g.save.efsane ? EfsaneRenk : UstaRenk; } } string ZorAd { get { return !g.save.usta ? "NORMAL" : g.save.efsane ? "EFSANE" : "USTA"; } }
        Image ortu;
        /// <summary>Bolum acilirken birkac kare: ilk cizimler bunun altinda yapilir.</summary>
        public void Ortu(bool v) { if (ortu == null) return; ortu.gameObject.SetActive(v); if (v) ortu.transform.SetAsLastSibling(); }

        // ---------- Odul ve gelistirme ----------

        /// <summary>Donen kart: arkasi kapali gelir, donerek acilir. Zaman durmusken de oynar.</summary>
        class Kart
        {
            public readonly RectTransform rt, on; readonly GameObject arka; readonly UIManager u; float t = -1f, bekle; int tur; public bool Donuyor { get { return t >= 0f; } }
            public Kart(UIManager ui, Transform p, float x, float y) : this(ui, KutuYap(p, x, y)) { }
            static RectTransform KutuYap(Transform p, float x, float y) { Levha i = Levha.Koy("Kart", p, LevhaTur.Foto, Pal.UiDim, 16f); i.karartma = 0.12f; UIKit.Place(i.rectTransform, C, new Vector2(x, y), new Vector2(158f, 190f)); return i.rectTransform; }
            public Kart(UIManager ui, RectTransform r)
            {
                u = ui; rt = r; on = UIKit.Rect("On", r); UIKit.Stretch(on); ui.kartlar_.Add(this);
Levha a = Levha.Koy("Arka", r, LevhaTur.Plaka, Pal.UiDim, 16f); a.asinma = 0.8f; UIKit.Stretch(a.rectTransform); arka = a.gameObject; UIKit.Ikon(a.transform, Ik.Rutbe, C, Vector2.zero, 62f, new Color(0f, 0f, 0f, 0.55f)); arka.SetActive(false);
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
        readonly List<Kart> kartlar_ = new List<Kart>(); readonly Kart[] secKart = new Kart[3]; Kart winKart; int secilen = -1; float secT; Text kartBaslik; Image kartIsik; readonly Image[] sacilan = new Image[26];
        /// <summary>Kart yerine oturunca celikten kivilcim sicrar.</summary>
        void Sac(float t)
        {
            for (int i = 0; i < sacilan.Length; i++)
            {
                float u = Mathf.Clamp01(t / (0.45f + 0.11f * (i % 5))); bool v = t > 0f && u < 1f; if (sacilan[i].gameObject.activeSelf != v) sacilan[i].gameObject.SetActive(v); if (!v) continue;
                float a = i * 2.39996f, hz = 300f + 90f * (i % 4), vx = Mathf.Cos(a) * hz * 1.2f, vy = Mathf.Sin(a) * hz * 0.8f + 60f, k = t * (1f - 0.35f * u); RectTransform s = sacilan[i].rectTransform;
                s.anchoredPosition = new Vector2(Mathf.Cos(a) * 92f + vx * k, -32f + Mathf.Sin(a) * 104f + vy * k - 520f * t * t); s.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vy - 1040f * t, vx) * Mathf.Rad2Deg); s.localScale = new Vector3(1f - 0.6f * u, 1f, 1f);
                sacilan[i].color = Color.Lerp(new Color(1f, 0.86f, 0.55f, 1f), new Color(1f, 0.30f, 0.05f, 0f), u);
            }
        }

        /// <summary>Secilen kart doner, buyuyup ortaya gelir; otekiler cekilir. Sonra odul islenir.</summary>
        void KartaBas(int i)
        {
            if (secilen >= 0) return; for (int k = 0; k < 3; k++) if (secKart[k].Donuyor) { secKart[k].Bitir(); }
            secilen = i; secT = 0f; secKart[i].Cevir(0f, 2); kartBaslik.text = Techizat.Ad(Techizat.Kartlar(g.save)[i]) + " SENİN!"; kartKalan.text = ""; g.audioHub.Play(Sfx.Odul, 0.9f); g.Haptic(1);
        }
        /// <summary>Testler: suren kart hareketini sonuna getirir.</summary>
        public void KartlariBitir() { YeniBitir(); for (int i = 0; i < kartlar_.Count; i++) kartlar_[i].Bitir(); }
        void KartTick(float udt)
        {
            for (int i = 0; i < kartlar_.Count; i++) kartlar_[i].Tick(udt);
            if (secilen < 0) return;
            secT += udt; float u = Mathf.Clamp01(secT / 0.55f); u = u * u * (3f - 2f * u);
            for (int i = 0; i < 3; i++)
            {
                RectTransform r = secKart[i].rt; if (i == secilen) { r.anchoredPosition = Vector2.Lerp(KartYeri(i), new Vector2(0f, -32f), u); r.SetAsLastSibling(); if (!secKart[i].Donuyor) r.localScale = Vector3.one * Mathf.Lerp(1f, 1.10f, Mathf.Clamp01((secT - 1.0f) / 0.2f)); }
                else r.localScale = Vector3.one * Mathf.Max(0.001f, 1f - u);
            }
            Color c = kartIsik.color; c.a = 0.55f * Mathf.Clamp01((secT - 0.5f) / 0.4f) * Mathf.Clamp01((2.1f - secT) / 0.3f); kartIsik.color = c; float b = 1f + 0.06f * Mathf.Sin(secT * 7f); kartIsik.rectTransform.localScale = new Vector3(b, b, 1f);
            Sac(secT - 0.85f); if (secT >= 2.1f) { Sac(-1f); int s = secilen; secilen = -1; g.KartSec(s); }
        }
        static Vector2 KartYeri(int i) { return new Vector2((i - 1) * 214f, -32f); }

        class OdulKutu { public Text ust, ad, acik; public Levha foto; public GameObject kok; }
        OdulKutu winOdul, winSiradaki; Button menuGelistir, winNext; readonly Text[] kartAd = new Text[3], kartAcik = new Text[3]; readonly Button[] kartlar = new Button[3]; Text kartKalan;

        /// <summary>Kartin alt yarisina odulun adi yazilir; fotograf kartin kendisidir.</summary>
        OdulKutu Odul_(Kart k, float gen)
        {
            OdulKutu o = new OdulKutu(); o.foto = k.rt.GetComponent<Levha>(); Transform p = k.on; Vector2 a = new Vector2(0.5f, 0f);
            o.ust = UIKit.Vur(UIKit.LabelAt(p, "", 15, new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(gen - 30f, 18f), TextAnchor.MiddleLeft)); o.ust.color = Pal.UiVurgu;
            o.ad = UIKit.Vur(UIKit.LabelAt(p, "", 26, a, new Vector2(0f, 42f), new Vector2(gen - 26f, 30f), TextAnchor.MiddleLeft)); o.acik = UIKit.Iz(UIKit.LabelAt(p, "", 13, a, new Vector2(0f, 9f), new Vector2(gen - 26f, 32f), TextAnchor.UpperLeft)); o.acik.color = Pal.UiVurgu; return o;
        }
        /// <summary>Siradaki odul: koyu cam serit, solda fotograf.</summary>
        OdulKutu Serit(Transform p, Vector2 capa, Vector2 yer, Vector2 boy)
        {
            OdulKutu o = new OdulKutu(); Levha c = Levha.Koy("Odul", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.78f), 10f); UIKit.Place(c.rectTransform, capa, yer, boy); o.kok = c.gameObject; float f = boy.y - 12f, x = f * 1.25f + 14f, w = boy.x - x - 8f; Vector2 sol = new Vector2(0f, 0.5f);
            o.foto = Levha.Koy("Foto", c.transform, LevhaTur.Foto, Pal.UiDim, 7f); o.foto.karartma = 0.5f; UIKit.Place(o.foto.rectTransform, sol, new Vector2(6f, 0f), new Vector2(f * 1.25f, f));
            o.ust = UIKit.Vur(UIKit.LabelAt(c.transform, "", 13, sol, new Vector2(x, boy.y * 0.31f), new Vector2(w, 15f), TextAnchor.MiddleLeft)); o.ust.color = Pal.UiVurgu;
            o.ad = UIKit.Vur(UIKit.LabelAt(c.transform, "", 21, sol, new Vector2(x, boy.y * 0.02f), new Vector2(w, 22f), TextAnchor.MiddleLeft)); o.acik = UIKit.LabelAt(c.transform, "", 12, sol, new Vector2(x, -boy.y * 0.30f), new Vector2(w, 15f), TextAnchor.MiddleLeft); o.acik.color = Pal.UiSoluk; return o;
        }
        static string Foto_(Odul o) { return new[] { "odul_gelistirme", "odul_pompali", "odul_tabanca", "odul_hafif", "odul_yelek", "odul_mermi", "odul_tufek", "odul_krampon", "odul_termal", "odul_kutup" }[(int)o]; }
        static string Resim_(Odul o) { return o == Odul.Pompali ? "resim_pompali" : o == Odul.Tabanca ? "resim_tabanca" : o == Odul.Hafif ? "resim_hafif" : o == Odul.KaptanTufegi ? "resim_tufek" : null; }
        static void Doldur(OdulKutu k, int bolum, string ust, string acik)
        {
            bool v = bolum >= 0; if (k.kok != null) k.kok.SetActive(v); if (!v) { k.ust.text = k.ad.text = k.acik.text = ""; return; }
            Odul o = Techizat.Tablo[bolum]; k.ust.text = ust; k.ad.text = Techizat.Ad(o); k.acik.text = acik; k.foto.Foto(Foto_(o));
        }

        void BuildGelistir()
        {
            Transform p = Panel(ScreenId.Gelistir, "Gelistir", Gercek.Var ? 0.82f : 1f);
            kartBaslik = Baslik(p, "", 38, Top, new Vector2(0f, -10f), new Vector2(430f, 44f)); kartIsik = UIKit.Box("Isik", p, new Color(1f, 0.45f, 0.12f, 0f)); UIKit.Place(kartIsik.rectTransform, C, new Vector2(0f, -32f), new Vector2(520f, 520f)); if (Gercek.Var) UIKit.Resim(kartIsik, "isilti");
            kartKalan = UIKit.LabelAt(p, "", 15, Top, new Vector2(0f, -56f), new Vector2(430f, 20f)); kartKalan.color = Pal.UiSoluk;
            Geri(p, () => { if (secilen < 0) g.Back(); });
            for (int i = 0; i < sacilan.Length; i++) { sacilan[i] = UIKit.Box("Kivilcim", p, YildizDolu); UIKit.Place(sacilan[i].rectTransform, C, Vector2.zero, new Vector2(18f + 8f * (i % 3), 2.5f)); sacilan[i].gameObject.SetActive(false); }
            for (int i = 0; i < 3; i++)
            {
                int k = i; kartlar[i] = UIKit.Btn(p, "", C, KartYeri(i), new Vector2(188f, 226f), Click(() => KartaBas(k)), 15); Levha l = (Levha)kartlar[i].targetGraphic; l.tur = LevhaTur.Foto; l.kesik = 18f; l.karartma = 0.10f; l.color = Pal.UiDim;
                kartAcik[i] = kartlar[i].GetComponentInChildren<Text>(); kartAcik[i].font = UIKit.Font; kartAcik[i].color = Pal.UiVurgu; kartAcik[i].alignment = TextAnchor.UpperLeft; RectTransform r = kartAcik[i].rectTransform; r.offsetMin = new Vector2(16f, 10f); r.offsetMax = new Vector2(-12f, -178f);
                kartAd[i] = UIKit.Vur(UIKit.Label("Ad", kartlar[i].transform, "", 32, Pal.UiYazi, TextAnchor.MiddleLeft)); UIKit.Place(kartAd[i].rectTransform, new Vector2(0.5f, 0f), new Vector2(2f, 50f), new Vector2(160f, 36f));
                secKart[i] = new Kart(this, (RectTransform)kartlar[i].transform); kartAcik[i].transform.SetParent(secKart[i].on, false); kartAd[i].transform.SetParent(secKart[i].on, false); secKart[i].rt.pivot = C;
            }
        }
        static Text Baslik(Transform p, string s, int punto, Vector2 capa, Vector2 yer, Vector2 boy, TextAnchor h = TextAnchor.MiddleCenter) { Text t = UIKit.Vur(UIKit.LabelAt(p, s, punto, capa, yer, boy, h)); t.color = Pal.UiYazi; return t; }
        Button Geri(Transform p, Action a) { Button b = UIKit.Btn(p, "", TopLeft, new Vector2(18f, -14f), new Vector2(50f, 46f), Click(a)); b.name = "Geri"; b.targetGraphic.color = Pal.UiDim; UIKit.Ikon(b.transform, Ik.Geri, C, new Vector2(-1f, 0f), 22f, Pal.UiYazi); return b; }
        /// <summary>Sola yasli simge ve yazi; ana islem yanan yarikla ayrilir.</summary>
        static Button Simgeli(Button b, Ik n, bool ana = false)
        {
            float h = ((RectTransform)b.transform).sizeDelta.y, k = Mathf.Min(24f, h * 0.45f); UIKit.Ikon(b.transform, n, new Vector2(0f, 0.5f), new Vector2(ana ? 22f : 14f, 0f), k, ana ? Pal.UiYazi : Pal.UiVurgu); Text t = b.GetComponentInChildren<Text>(); t.alignment = TextAnchor.MiddleLeft; t.rectTransform.offsetMin = new Vector2((ana ? 32f : 24f) + k, 3f);
            if (ana) ((Levha)b.targetGraphic).isik = 1f; else b.targetGraphic.color = Pal.UiDim; return b;
        }
        Image Kahraman(Transform p) { Image i = UIKit.Resim2(p, "kahraman", new Vector2(1f, 0f), new Vector2(26f, -26f), new Vector2(312f, 416f)); return i; }

        void GelistirDoldur()
        {
            secilen = -1; Sac(-1f); for (int i = 0; i < 3; i++) ((Levha)kartlar[i].targetGraphic).Foto("guc_" + (int)Techizat.Kartlar(g.save)[i]); kartBaslik.text = "GELİŞTİRME SEÇ"; Color ik = kartIsik.color; ik.a = 0f; kartIsik.color = ik; for (int i = 0; i < 3; i++) { secKart[i].rt.localScale = Vector3.one; secKart[i].rt.anchoredPosition = KartYeri(i); secKart[i].Cevir(0.25f + 0.22f * i, 1); }
            int n = Techizat.Bekleyen(g.save); Guc[] k = Techizat.Kartlar(g.save); kartKalan.text = n > 1 ? n + " seçim hakkın var, seçtiğin kalıcı" : "Seçtiğin kalıcı olarak sende kalır";
            for (int i = 0; i < 3; i++) { kartAd[i].text = Techizat.Ad(k[i]); kartAcik[i].text = Techizat.Aciklama(k[i]) + (g.save.guc[(int)k[i]] > 0 ? "\n(2. kademe)" : ""); }
        }

        readonly Dictionary<ScreenId, RectTransform> icerik = new Dictionary<ScreenId, RectTransform>();
        Transform Panel(ScreenId id, string name, float alpha)
        {
            Color c = Pal.UiPanel; c.a = alpha;
            Image bg = UIKit.Box(name, canvas.transform, c, true);   // arkaya dokunmayi keser
            UIKit.Stretch(bg.rectTransform);
            if (Gercek.Var) { Image kn = UIKit.Box("Kenar", bg.transform, new Color(0f, 0f, 0f, 0.85f)); UIKit.Stretch(kn.rectTransform); UIKit.Resim(kn, "kenar"); }
            RectTransform inner = UIKit.Rect("Icerik", bg.transform); icerik[id] = inner;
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

        static readonly Vector2 Sol = new Vector2(0f, 0.5f);
        void BuildMenu()
        {
            Transform p = Panel(ScreenId.MainMenu, "AnaMenu", Gercek.Var ? 0.50f : 1f); menuKahraman = Kahraman(p); vitrinMenu = Vitrin.Kur(g, p, new Vector2(1f, 0f), Vector2.zero, new Vector2(300f, 380f), 220f); if (vitrinMenu != null) vitrinMenu.kadraj = 1;
            UIKit.Resim2(p, "logo", TopLeft, new Vector2(22f, -8f), new Vector2(330f, 122f));
            Button o = Simgeli(UIKit.Btn(p, "OYNA", Sol, new Vector2(26f, 14f), new Vector2(330f, 84f), Click(g.OpenOyna), 50), Ik.Oyna, true); o.GetComponentInChildren<Text>().rectTransform.offsetMin = new Vector2(58f, 24f);
            menuAlt = UIKit.Vur(UIKit.LabelAt(o.transform, "", 17, Vector2.zero, new Vector2(59f, 9f), new Vector2(262f, 20f), TextAnchor.MiddleLeft)); menuAlt.color = new Color(1f, 0.84f, 0.66f);
            Simgeli(UIKit.Btn(p, "AYARLAR", Sol, new Vector2(26f, -116f), new Vector2(159f, 48f), Click(g.OpenSettings), 22), Ik.Ayar);
            menuGelistir = Simgeli(UIKit.Btn(p, "", Sol, new Vector2(197f, -116f), new Vector2(159f, 48f), Click(g.OpenGelistir), 20), Ik.Yildiz); menuGelistir.targetGraphic.color = Pal.UiKan;
            MenuEkle(p);
        }


        /// <summary>OYNA'nin icindeki secim: kaldigin yer, kariyer modu, bolumler.</summary>
        void BuildOyna()
        {
            Transform p = Panel(ScreenId.Oyna, "Oyna", Gercek.Var ? 0.70f : 1f); Kahraman(p);
            Baslik(p, "OYNA", 36, TopLeft, new Vector2(82f, -15f), new Vector2(120f, 44f), TextAnchor.MiddleLeft); Geri(p, g.ToMenu);
            devamBtn = UIKit.Btn(p, "DEVAM ET", Sol, new Vector2(26f, 54f), new Vector2(476f, 130f), Yukle(() => g.TakviyeVar && g.cfg.levels[g.SonBolum].KaptanVar ? -1 : g.SonBolum, DevamBas), 52); ((Levha)devamBtn.targetGraphic).isik = 1f;
            KartYazi(devamBtn, 26f, 190f, 62f, 8f); devamAlt = AltYazi(devamBtn.transform, "", 19, new Vector2(27f, 36f), new Vector2(268f, 24f)); devamOdul = AltYazi(devamBtn.transform, "", 17, new Vector2(27f, 13f), new Vector2(268f, 20f)); devamOdul.color = new Color(1f, 0.80f, 0.58f);
            devamFoto = Levha.Koy("Bolum", devamBtn.transform, LevhaTur.Foto, Pal.UiDim, 10f); devamFoto.karartma = 0.45f; UIKit.Place(devamFoto.rectTransform, new Vector2(1f, 0.5f), new Vector2(-16f, 0f), new Vector2(158f, 100f));
            kariyerBtn = UIKit.Btn(p, "KARİYER", Sol, new Vector2(26f, -95f), new Vector2(232f, 138f), Yukle(() => g.save.unlocked > 6 ? GameConfig.SonsuzNo : -1, g.SonsuzOyna), 36);
            KartYazi(kariyerBtn, 18f, 50f, 92f, 6f); kariyerAlt = AltYazi(kariyerBtn.transform, "", 18, new Vector2(19f, 72f), new Vector2(200f, 22f)); UIKit.Ikon(kariyerBtn.transform, Ik.Rutbe, new Vector2(1f, 1f), new Vector2(-16f, -14f), 30f, Pal.UiVurgu);
            kariyerDolgu = Levha.Koy("Yol", kariyerBtn.transform, LevhaTur.Cubuk, Pal.UiVurgu, 4f); UIKit.Place(kariyerDolgu.rectTransform, Vector2.zero, new Vector2(18f, 54f), new Vector2(196f, 15f));
            kariyerRekor = AltYazi(kariyerBtn.transform, "", 16, new Vector2(19f, 8f), new Vector2(200f, 42f)); kariyerRekor.color = Pal.UiSoluk;
            kademeBtn = Simgeli(UIKit.Btn(p, "", Sol, new Vector2(26f, -142f), new Vector2(232f, 44f), Click(g.KademeSec), 19), Ik.Degis);
            Button gb = UIKit.Btn(p, "", TopLeft, new Vector2(214f, -14f), new Vector2(288f, 46f), Click(() => { g.ToMenu(); g.OpenGorev(); })); Levha gz = (Levha)gb.targetGraphic; gz.tur = LevhaTur.Cam; gz.kesik = 9f; gz.color = new Color(1f, 1f, 1f, 0.74f);
            gunUst = Baslik(gz.transform, "", 14, Sol, new Vector2(13f, 11f), new Vector2(264f, 16f), TextAnchor.MiddleLeft); gunUst.color = Pal.UiVurgu; gunAd = Baslik(gz.transform, "", 20, Sol, new Vector2(13f, -10f), new Vector2(208f, 22f), TextAnchor.MiddleLeft); gunSay = Baslik(gz.transform, "", 22, new Vector2(1f, 0.5f), new Vector2(-12f, -10f), new Vector2(50f, 22f), TextAnchor.MiddleRight);
            ozelBtn = UIKit.Btn(p, "ÖZEL OYUN", Sol, new Vector2(270f, -70f), new Vector2(232f, 88f), Click(g.OpenOzel), 36); UIKit.Ikon(ozelBtn.transform, Ik.Nisan, new Vector2(1f, 1f), new Vector2(-16f, -14f), 30f, Pal.UiVurgu);
            KartYazi(ozelBtn, 18f, 50f, 40f, 6f); ozelAlt = AltYazi(ozelBtn.transform, "", 17, new Vector2(19f, 12f), new Vector2(204f, 24f));
            bolumBtn = Simgeli(UIKit.Btn(p, "BÖLÜMLER", Sol, new Vector2(270f, -142f), new Vector2(232f, 44f), Click(g.OpenLevelSelect), 22), Ik.Harita); bolumAlt = Baslik(bolumBtn.transform, "", 17, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(74f, 24f), TextAnchor.MiddleRight); bolumAlt.color = Pal.UiVurgu;
        }
        Button ozelBtn; Text ozelAlt; Button kademeBtn; Text gunAd, gunSay, gunUst;
        /// <summary>Kademe acildiysa kariyer karti kisalir, altina baslangic secimi gelir.</summary>
        void KademeDoldur(bool ac)
        {
            int en = ac ? KariyerKurali.AcikKademe(g.save.enIyiAkin) : 0; bool v = en > 0; kademeBtn.gameObject.SetActive(v); if (v) kademeBtn.GetComponentInChildren<Text>().text = "BAŞLANGIÇ: " + KariyerKurali.KademeAd[Mathf.Min(en, g.save.basKademe)];
            RectTransform k = (RectTransform)kariyerBtn.transform; k.sizeDelta = new Vector2(232f, v ? 88f : 138f); k.anchoredPosition = new Vector2(26f, v ? -70f : -95f); Text t = kariyerBtn.GetComponentInChildren<Text>(); t.rectTransform.offsetMin = new Vector2(18f, v ? 48f : 92f);
            kariyerAlt.rectTransform.anchoredPosition = new Vector2(19f, v ? 27f : 72f); kariyerDolgu.rectTransform.anchoredPosition = new Vector2(18f, v ? 9f : 54f); kariyerRekor.gameObject.SetActive(!v); ((Levha)kariyerBtn.targetGraphic).SetVerticesDirty();
        }
        void GunDoldur()
        {
            Ilerleme l = g.save.iler; l.Hazirla(GameRoot.Bugun); int k = 0; for (int i = 2; i >= 0; i--) if (!l.GunBitti(i)) k = i; GorevTanim t = Gorevler.Gunluk[l.gunNo[k]]; int n = 0; for (int i = 0; i < 3; i++) if (l.GunBitti(i)) n++;
            gunAd.text = n == 3 ? "TAMAMLANDI" : Metin.Buyuk(t.ad); gunSay.text = n == 3 ? "" : l.gunSay[k] + "/" + t.hedef; gunUst.text = "GÜNLÜK GÖREV   " + n + "/3" + (l.Bekleyen > 0 ? "   ÖDÜL HAZIR" : "   +" + t.cp + " CP");
        }
        static void KartYazi(Button b, float sol, float sag, float alt, float ust) { Text t = b.GetComponentInChildren<Text>(); t.alignment = TextAnchor.MiddleLeft; t.rectTransform.offsetMin = new Vector2(sol, alt); t.rectTransform.offsetMax = new Vector2(-sag, -ust); }
        static Text AltYazi(Transform p, string s, int punto, Vector2 yer, Vector2 boy) { Text t = UIKit.Vur(UIKit.LabelAt(p, s, punto, Vector2.zero, yer, boy, TextAnchor.MiddleLeft)); t.color = Pal.UiYazi; return t; }

        void OynaDoldur()
        {
            int b = g.SonBolum; LevelCfg l = g.cfg.levels[b]; bool bitti = Techizat.Biten(g.save) >= Techizat.Tablo.Length; Odul o = Techizat.Tablo[b];
            devamAlt.text = (b + 1) + ". BÖLÜM: " + Metin.Buyuk(l.title) + ", " + Metin.Buyuk(Gorev(l)); devamOdul.text = bitti ? "BÜTÜN BÖLÜMLER BİTTİ" : "ÖDÜL: " + Techizat.Ad(o); devamFoto.Foto("bolum_" + b);
            bool ac = g.save.unlocked > 6; int k = g.save.kariyer, ru = g.save.Rutbe; kariyerBtn.interactable = ac; kariyerBtn.targetGraphic.color = ac ? Pal.UiKan : Pal.UiDim;
            kariyerAlt.text = ac ? "RÜTBE: " + KariyerKurali.Rutbeler[ru] : "6. BÖLÜMÜ BİTİRİNCE AÇILIR"; kariyerDolgu.Doluluk(ac ? KariyerKurali.Yol(k) : 0f);
            int rk = g.save.rekor[GameConfig.SonsuzNo]; kariyerRekor.text = !ac ? "KOLAYDAN USTAYA\nBİTMEYEN AKINLAR" : (rk > 0 ? "REKOR " + KariyerKurali.Sayi(rk) + (g.save.enIyiAkin > 0 ? "\nEN İYİ AKIN " + g.save.enIyiAkin : "") : "KOLAYDAN USTAYA\nDAYANABİLDİĞİN KADAR");
            KademeDoldur(ac); GunDoldur(); bolumAlt.text = g.save.ToplamYildiz + "/" + g.cfg.levels.Length * 3 + (g.save.usta ? " " + ZorAd : ""); bool oa = OzelKurali.Acik(g.save, 0); ozelBtn.targetGraphic.color = oa ? Pal.UiButton : Pal.UiDim; int ot = 0; foreach (int q in g.save.ozel) ot += q; ozelAlt.text = !oa ? "3. BÖLÜMDEN SONRA AÇILIR" : ot > 0 ? ot + " BÖLÜM GEÇTİN" : "8 MOD, BİTMEYEN BÖLÜMLER";
        }
        static string Gorev(LevelCfg l)
        {
            switch (l.hedef) { case Hedef.HayattaKal: return l.hedefSayi + " sn hayatta kal"; case Hedef.DenizeDok: return l.hedefSayi + " düşmanı denize dök"; case Hedef.NisanciAvi: return l.hedefSayi + " nişancıyı avla"; default: return "Hepsini temizle"; }
        }

        void BuildLevelSelect()
        {
            Transform p = Panel(ScreenId.LevelSelect, "BolumSecimi", Gercek.Var ? 0.80f : 1f);
            Baslik(p, "BÖLÜM SEÇ", 36, TopLeft, new Vector2(82f, -15f), new Vector2(220f, 44f), TextAnchor.MiddleLeft); Geri(p, g.OpenOyna);
            for (int i = 0; i < KisimAd.Length; i++)
            {
                int k = i; Button kb = UIKit.Btn(p, KisimAd[i], C, new Vector2(-262f, 86f - i * 88f), new Vector2(150f, 80f), Click(() => { kisim = k; KisimGoster(); }), 25); Levha kl = (Levha)kb.targetGraphic; kl.tur = LevhaTur.Foto; kl.kesik = 12f; kl.karartma = 0.42f; kl.Foto(new[] { "bolum_0", "bolum_6", "kuzey" }[i]);
                Text kt = kb.GetComponentInChildren<Text>(); kt.alignment = TextAnchor.LowerLeft; kt.rectTransform.offsetMin = new Vector2(12f, 28f); kisimAlt[i] = AltYazi(kb.transform, "", 14, new Vector2(12f, 9f), new Vector2(126f, 16f)); kisimAlt[i].color = Pal.UiVurgu; kisimB[i] = kb;
            }
            zorBtn = UIKit.Btn(p, "", C, new Vector2(0f, -164f), new Vector2(230f, 44f), Click(g.ZorlukDegis), 20); efsaneNot = UIKit.Vur(UIKit.LabelAt(p, "", 16, C, new Vector2(238f, -164f), new Vector2(230f, 22f), TextAnchor.MiddleLeft)); efsaneNot.color = Pal.UiSoluk;
            toplamYildiz = Baslik(p, "", 24, new Vector2(1f, 1f), new Vector2(-18f, -20f), new Vector2(130f, 30f), TextAnchor.MiddleRight); toplamYildiz.color = YildizDolu;
            int n = g.cfg.levels.Length;
            for (int i = 0; i < n; i++)
            {
                int index = i;
                int col = i % 3, row = i % 6 / 3;
                Button b = UIKit.Btn(p, "", C, new Vector2(-92f + col * 170f, 64f - row * 130f), new Vector2(162f, 122f), Yukle(() => index, () => g.Play(index)), 22);
                Levha l = (Levha)b.targetGraphic; l.tur = LevhaTur.Foto; l.kesik = 12f; l.karartma = 0.30f; l.color = Pal.UiDim; l.Foto("bolum_" + i);
                Text ad = b.GetComponentInChildren<Text>(); ad.alignment = TextAnchor.LowerLeft; ad.rectTransform.offsetMin = new Vector2(12f, 9f); ad.rectTransform.offsetMax = new Vector2(-6f, -84f);
                Text no = UIKit.Vur(UIKit.LabelAt(b.transform, (i + 1).ToString(), 30, new Vector2(0f, 1f), new Vector2(10f, -5f), new Vector2(40f, 34f), TextAnchor.MiddleLeft)); no.color = Pal.UiYazi;
                string rs = i < Techizat.Tablo.Length ? Resim_(Techizat.Tablo[i]) : null; if (rs != null && Gercek.Var) { Image ri = UIKit.Box("Odul", b.transform, Pal.UiVurgu); UIKit.Place(ri.rectTransform, new Vector2(1f, 0.5f), new Vector2(-12f, 2f), new Vector2(50f, 23f)); UIKit.Resim(ri, rs); ri.preserveAspect = true; }
                Image[] ys = new Image[3]; for (int k = 0; k < 3; k++) ys[k] = YildizKoy(b.transform, new Vector2(5f + k * 19f, 40f), 17f); bolumYildiz.Add(ys); kilitler.Add(UIKit.Ikon(b.transform, Ik.Kilit, new Vector2(1f, 1f), new Vector2(-14f, -9f), 18f, Pal.UiSoluk));
                levelButtons.Add(b);
                levelLabels.Add(ad);
            }
        }
        static readonly string[] KisimAd = { "PLATFORM", "ADA", "KUZEY" }; int kisim; readonly Button[] kisimB = new Button[3]; readonly Text[] kisimAlt = new Text[3];
        /// <summary>Bolum secimi: solda uc mekan, sagda o mekanin alti bolumu.</summary>
        public void KisimSec(int k) { kisim = k; KisimGoster(); }
        void KisimGoster()
        {
            for (int i = 0; i < levelButtons.Count; i++) levelButtons[i].gameObject.SetActive(i / 6 == kisim);
            for (int i = 0; i < 3; i++) { bool ac = g.save.unlocked > i * 6; int y = 0; for (int j = 0; j < 6; j++) y += g.save.YildizAl(i * 6 + j); kisimAlt[i].text = ac ? y + "/18 YILDIZ" : i == 1 ? "6. BÖLÜMDEN SONRA" : "12. BÖLÜMDEN SONRA"; Levha l = (Levha)kisimB[i].targetGraphic; l.acik = ac; l.color = kisim == i ? Color.white : Pal.UiDim; l.Isik(kisim == i ? 1f : 0f); l.karartma = kisim == i ? 0.22f : 0.5f; l.SetVerticesDirty(); }
        }
        readonly List<Image> kilitler = new List<Image>();

        void BuildSettings()
        {
            Transform p = Panel(ScreenId.Settings, "Ayarlar", Gercek.Var ? 0.78f : 1f);
            Baslik(p, "AYARLAR", 36, TopLeft, new Vector2(82f, -15f), new Vector2(220f, 44f), TextAnchor.MiddleLeft); Geri(p, g.Back);
            sensSlider = AyarSurgu(p, 0, "Hassasiyet", 0.3f, 2f, g.save.sensitivity, v => { g.save.sensitivity = v; g.SaveSettings(); }); volSlider = AyarSurgu(p, 1, "Ses", 0f, 1f, g.save.volume, v => { g.save.volume = v; g.SaveSettings(); });
            hapticBtn = AyarDugme(p, 2, "Titreşim", () => g.save.haptics = !g.save.haptics); sensorBtn = AyarDugme(p, 3, "Sensörle eğim", () => g.save.sensor = !g.save.sensor); shakeBtn = AyarDugme(p, 4, "Ekran sarsıntısı", () => g.save.shake = !g.save.shake);
            otoBtn = AyarDugme(p, 5, "Otomatik ateş", () => g.save.autoFire = !g.save.autoFire); omuzBtn = AyarDugme(p, 6, "Kamera", () => g.save.omuz = !g.save.omuz); bildirimBtn = AyarDugme(p, 7, "Telsiz mesajları", () => { if (Bildirim.P == null) { Bilgi("Bildirimler telefonda çalışır"); return; } g.gelir.BildirimAc(!g.save.bildirim); });
            nisanBtn = AyarDugme(p, 8, "Nişan yardımı", () => g.save.nisanY = (g.save.nisanY + 1) % 3); akilliBtn = AyarDugme(p, 9, "Akıllı zorluk", () => { g.save.akilli = !g.save.akilli; g.save.sertlik = 0; });
            UIKit.Btn(p, "DÜĞMELERİ DÜZENLE", C, new Vector2(-212f, -146f), new Vector2(200f, 48f), Click(g.OpenDugmeler), 18); dilBtn = UIKit.Btn(p, "DİL: TÜRKÇE", C, new Vector2(0f, -146f), new Vector2(200f, 48f), Click(g.DilDegis), 18); UIKit.Btn(p, "GİZLİLİK", C, new Vector2(212f, -146f), new Vector2(200f, 48f), Click(GizlilikAc), 20).targetGraphic.color = Pal.UiDim;
        }
        /// <summary>Reklam izni istenen ulkelerde once secim sorulur, digerlerinde dogrudan politika acilir.</summary>
        void GizlilikAc()
        {
            Action politika = () => Application.OpenURL(GizlilikAdres); if (Reklam.P == null || !Reklam.P.IzinAyari) { politika(); return; }
            Soru("GİZLİLİK", "Reklam iznini buradan değiştirebilir ya da gizlilik politikasını okuyabilirsin.", "REKLAM İZNİ", "POLİTİKA", Reklam.P.IzinAc, politika);
        }
        public const string GizlilikAdres = "https://buraksoyluuu.github.io/alabora/gizlilik/"; Button omuzBtn, bildirimBtn, dilBtn, nisanBtn, akilliBtn;
        static Vector2 AyarYer(int i) { return new Vector2(i % 2 == 0 ? -160f : 160f, 103f - i / 2 * 49f); }
        static Transform AyarKutu(Transform p, int i, string ad) { Levha k = Levha.Koy("Ayar", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.76f), 10f); UIKit.Place(k.rectTransform, C, AyarYer(i), new Vector2(312f, 46f)); UIKit.LabelAt(k.transform, ad, 18, new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(138f, 30f), TextAnchor.MiddleLeft); return k.transform; }
        Slider AyarSurgu(Transform p, int i, string ad, float a, float b, float v, Action<float> f) { return UIKit.SliderAt(AyarKutu(p, i, ad), new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(146f, 44f), a, b, v, f); }
        Button AyarDugme(Transform p, int i, string ad, Action a) { return UIKit.Btn(AyarKutu(p, i, ad), "", new Vector2(1f, 0.5f), new Vector2(-3f, 0f), new Vector2(118f, 42f), Click(() => { a(); g.SaveSettings(); RefreshSettings(); }), 18); }

        Button bitirBtn;
        void BuildPause()
        {
            Transform p = Panel(ScreenId.Pause, "Duraklatma", Gercek.Var ? 0.70f : 0.85f); Vector2 bz = new Vector2(270f, 52f);
            Baslik(p, "DURAKLATILDI", 42, C, new Vector2(0f, 138f), new Vector2(340f, 50f));
            Simgeli(UIKit.Btn(p, "DEVAM", C, new Vector2(0f, 76f), new Vector2(270f, 58f), Click(g.Resume), 30), Ik.Oyna, true);
            bitirBtn = Simgeli(UIKit.Btn(p, "YENİDEN BAŞLA", C, new Vector2(0f, 14f), bz, Click(() => { if (g.Sonsuz) g.KariyerBitir(); else g.Restart(); }), 24), Ik.Tekrar);
            Simgeli(UIKit.Btn(p, "AYARLAR", C, new Vector2(0f, -45f), bz, Click(g.OpenSettings), 24), Ik.Ayar);
            Simgeli(UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -104f), bz, Click(g.ToMenu), 24), Ik.Ev);
        }

        void BuildWin()
        {
            Transform p = Panel(ScreenId.Win, "Kazandin", Gercek.Var ? 0.66f : 0.9f);
            winBaslik = Baslik(p, "KAZANDIN", 54, C, new Vector2(0f, 154f), new Vector2(360f, 58f));
            for (int i = 0; i < 3; i++) winYildiz[i] = YildizKoy(p, new Vector2((i - 1) * 46f, 106f), 36f);
            winInfo = UIKit.Iz(UIKit.LabelAt(p, "", 17, C, new Vector2(0f, 60f), new Vector2(600f, 40f)));
            winKart = new Kart(this, p, 242f, -78f); winKart.rt.sizeDelta = new Vector2(180f, 206f); winOdul = Odul_(winKart, 180f); winSiradaki = Serit(p, C, new Vector2(-237f, -14f), new Vector2(204f, 74f));
            nextBtn = Simgeli(UIKit.Btn(p, "SONRAKİ BÖLÜM", C, new Vector2(0f, 2f), new Vector2(250f, 58f), Click(SonrakiBas), 27), Ik.Oyna, true);
            Simgeli(UIKit.Btn(p, "TEKRAR OYNA", C, new Vector2(0f, -60f), new Vector2(250f, 50f), Click(g.Restart), 23), Ik.Tekrar);
            winEv = Simgeli(UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -118f), new Vector2(250f, 50f), Click(EveDon), 23), Ik.Ev);
        }

        Text loseBaslik, rutbeYazi; Kart rutbeKart;
        void BuildLose()
        {
            Transform p = Panel(ScreenId.Lose, "Kaybettin", Gercek.Var ? 0.74f : 0.9f);
            loseBaslik = Baslik(p, "KAYBETTİN", 54, C, new Vector2(0f, 122f), new Vector2(460f, 60f)); rutbeYazi = UIKit.Vur(UIKit.LabelAt(p, "", 18, C, new Vector2(0f, 48f), new Vector2(520f, 20f))); rutbeYazi.color = Pal.UiVurgu; rutbeKart = RutbeKartKur(p);
            loseInfo = UIKit.Iz(UIKit.LabelAt(p, "Bölüm baştan başlar", 17, C, new Vector2(0f, 74f), new Vector2(520f, 26f)));
            Simgeli(UIKit.Btn(p, "TEKRAR DENE", C, new Vector2(0f, 0f), new Vector2(270f, 60f), Click(g.Restart), 30), Ik.Tekrar, true);
            loseEv = Simgeli(UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -64f), new Vector2(270f, 52f), Click(EveDon), 24), Ik.Ev);
        }

        /// <summary>Kaybedene o anki eksigine gore tek satir yol gosterir.</summary>
        string Ipucu()
        {
            if (g.ozel != null) return OzelIpucu(); if (g.egmeSayisi == 0) return "İpucu: EĞ'ye basılı tut, gemi yatsın; düşman denize kayar. Telefonu yatırman gerekmez";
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
            b.targetGraphic.color = v ? Pal.UiButton : Pal.UiDim; ((Levha)b.targetGraphic).Isik(v ? 1f : 0f); b.GetComponentInChildren<Text>().color = v ? Pal.UiYazi : Pal.UiSoluk;
        }

        public void RefreshSettings()
        {
            SetToggle(hapticBtn, g.save.haptics); dilBtn.GetComponentInChildren<Text>().text = Dil.En ? "DİL: İNGİLİZCE" : "DİL: TÜRKÇE";
            SetToggle(sensorBtn, g.save.sensor);
            SetToggle(shakeBtn, g.save.shake); SetToggle(otoBtn, g.save.autoFire); SetToggle(omuzBtn, g.save.omuz); omuzBtn.GetComponentInChildren<Text>().text = g.save.omuz ? "3. ŞAHIS" : "1. ŞAHIS"; omuzBtn.targetGraphic.color = Pal.UiButton; omuzBtn.GetComponentInChildren<Text>().color = Pal.UiYazi; SetToggle(bildirimBtn, g.save.bildirim); SetToggle(akilliBtn, g.save.akilli); SetToggle(nisanBtn, g.save.nisanY > 0); nisanBtn.GetComponentInChildren<Text>().text = NisanKurali.Ad[g.save.nisanY];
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
                    Levha lv = (Levha)levelButtons[i].targetGraphic; lv.acik = open; lv.SetVerticesDirty(); kilitler[i].gameObject.SetActive(!open);
                    int yi = g.save.YildizAl(i); for (int k = 0; k < 3; k++) { bolumYildiz[i][k].color = k < yi ? ZorRenk : YildizBos; bolumYildiz[i][k].gameObject.SetActive(open); }
                    levelLabels[i].text = open ? Metin.Buyuk(g.cfg.levels[i].title) : "KİLİTLİ"; levelLabels[i].color = open ? Pal.UiYazi : Pal.UiSoluk;
                }
            }
            if (id == ScreenId.LevelSelect) { zorBtn.GetComponentInChildren<Text>().text = "ZORLUK: " + ZorAd; zorBtn.targetGraphic.color = !g.save.usta ? Pal.UiDim : g.save.efsane ? Pal.UiButton : Pal.UiKan; efsaneNot.text = !g.save.usta || !Yenilik.Acik(Yeni.Efsane) ? "" : g.save.efsane ? "Can kendiliğinden dolmaz" : g.save.EfsaneAcik ? "Bir üstü: EFSANE" : "EFSANE için " + g.save.UstaBiten + "/" + EfsaneKurali.Gerek + " bölüm"; }
            if (id == ScreenId.Oyna) OynaDoldur(); else if (id == ScreenId.Ozel) OzelDoldur(); else if (id == ScreenId.Gorev) GorevDoldur(); else if (id == ScreenId.Cephanelik) CepDoldur(); else if (id == ScreenId.Profil) ProfilDoldur(); else if (id == ScreenId.Dugmeler) { duzen = g.save.dugmeler; secD = -1; DuzenCiz(); } else if (id == ScreenId.Win || id == ScreenId.Lose) SonucDoldur(id == ScreenId.Win);
            if (id == ScreenId.LevelSelect) { toplamYildiz.text = g.save.ToplamYildiz + " / " + g.cfg.levels.Length * 3; kisim = g.SonBolum / 6; KisimGoster(); }
            else if (id == ScreenId.Settings) RefreshSettings();
            else if (id == ScreenId.Gelistir) GelistirDoldur();
            else if (id == ScreenId.Pause) { bitirBtn.GetComponentInChildren<Text>().text = g.Sonsuz ? "BİTİR VE KAYDET" : "YENİDEN BAŞLA"; pauseGuc.text = GucListe(); }
            else if (id == ScreenId.MainMenu)
            {
                MenuDoldur(); int sb = g.SonBolum; menuAlt.text = Techizat.Biten(g.save) >= Techizat.Tablo.Length ? "BÜTÜN BÖLÜMLER BİTTİ" : (sb + 1) + ". BÖLÜM: " + Metin.Buyuk(g.cfg.levels[sb].title);
                int b = Techizat.Bekleyen(g.save);
                menuGelistir.gameObject.SetActive(b > 0); menuGelistir.GetComponentInChildren<Text>().text = "GELİŞTİR (" + b + ")";
            }
            else if (id == ScreenId.Win)
            {
                winBaslik.text = "KAZANDIN"; winEv.GetComponentInChildren<Text>().text = g.Ozel ? "ÖZEL OYUN" : "ANA MENÜ"; if (g.Ozel) { OzelSonuc(); return; }
                bool last = g.levelIndex >= g.cfg.levels.Length - 1;
                nextBtn.gameObject.SetActive(!last || (!GameRoot.BotMode && Techizat.Bekleyen(g.save) > 0)); nextBtn.GetComponentInChildren<Text>().text = !GameRoot.BotMode && Techizat.Bekleyen(g.save) > 0 ? "ÖDÜLÜNÜ SEÇ" : "SONRAKİ BÖLÜM";
                Doldur(winOdul, g.kazanilan, "KAZANDIN", g.kazanilan < 0 ? "" : Techizat.Aciklama(Techizat.Tablo[g.kazanilan])); YolDoldur();
                winKart.Goster(g.kazanilan >= 0); if (g.kazanilan >= 0) winKart.Cevir(0.6f, 3);
                int tp = g.sonToplam; bool az = Yildiz.AzHasar(g.player.health.Toplam, tp), cok = Yildiz.Denge(g.bolumDenize, tp);
                string eksik = az && cok ? "Üç yıldız! Kusursuz" : (!cok ? (Yildiz.DenizYeter(g.bolumDenize, tp) ? "Yıldız için: düşmanların en az dörtte birini silahla ya da bombayla indir" : "Yıldız için: düşmanların en az dörtte birini denize dök") : "Yıldız için: en fazla " + Mathf.RoundToInt(Yildiz.HasarSiniri(tp)) + " hasar al");
                ZaferBasla(pn => (last ? "Amiral yenildi. Kuzey temiz, filo dağıldı!" : g.levelIndex == 11 ? "Kaptan yenildi!   Sıradaki durak: KUZEY" : (g.levelCfgHeli ? "Platformdan kurtuldun!   Sıradaki durak: ADA" : "Puan " + pn + (g.rekorOldu ? (pn >= g.puan.Toplam ? "   YENİ REKOR!" : "") : "   ·   rekor " + g.save.rekor[g.levelIndex]) + "   ·   " + Mathf.RoundToInt(g.levelTime) + " sn")) + "\n" + eksik);
            }
            else if (id == ScreenId.Lose)
            {
                loseEv.GetComponentInChildren<Text>().text = g.Ozel ? "ÖZEL OYUN" : "ANA MENÜ"; bool k = g.Sonsuz; loseBaslik.text = k ? "AKIN " + (g.Akin + 1) + "  " + KariyerKurali.KademeAd[g.Kademe] : g.HasarAsti ? "SINIRI AŞTIN" : "KAYBETTİN"; loseBaslik.color = k ? Pal.UiYazi : new Color(0.80f, 0.20f, 0.14f); int ru = g.save.Rutbe; bool terfi = k && ru > g.rutbeOnce;
                loseInfo.text = k ? "Puan " + KariyerKurali.Sayi(g.puan.Toplam) + (g.rekorOldu ? "   YENİ REKOR!" : "   ·   rekor " + KariyerKurali.Sayi(g.save.rekor[GameConfig.SonsuzNo])) : Ipucu();
                rutbeYazi.text = !k ? "" : "RÜTBE: " + KariyerKurali.Rutbeler[ru] + (ru < KariyerKurali.Esik.Length - 1 ? "     " + KariyerKurali.Rutbeler[ru + 1] + " İÇİN " + KariyerKurali.Sayi(KariyerKurali.Esik[ru + 1] - g.save.kariyer) + " PUAN" : "");
                rutbeKart.Goster(terfi); if (terfi) { RutbeKartDoldur(ru); rutbeKart.Cevir(0.5f, 3); } AzKaldiDoldur();
            }
        }

        void Update()
        {
            if (Screen.safeArea != lastSafe) ApplySafeArea();
            KartTick(Time.unscaledDeltaTime); YeniTick(Time.unscaledDeltaTime); OrtakTick(Time.unscaledDeltaTime); Su.Tick(g, g.flow != null && g.flow.Current == ScreenId.Game, Time.unscaledDeltaTime);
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
                Set(icerik[kv.Key], min, max);
            }
        }

        static void Set(RectTransform r, Vector2 min, Vector2 max)
        {
            r.anchorMin = min; r.anchorMax = max; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
        }
    }
}
