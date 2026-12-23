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

            BuildMenu(); BuildLevelSelect(); BuildSettings(); BuildPause(); BuildWin(); BuildLose(); BuildGelistir();
            ortu = UIKit.Box("Ortu", canvas.transform, Color.black, true); UIKit.Stretch(ortu.rectTransform); ortu.gameObject.SetActive(false);
            UIKit.LabelAt(ortu.transform, "YÜKLENİYOR", 22, C, Vector2.zero, new Vector2(300f, 40f)).color = Pal.UiButton;
            ApplySafeArea();
        }

        Button zorBtn, sonsuzBtn; static readonly Color UstaRenk = new Color(1f, 0.32f, 0.2f);
        Image ortu;
        /// <summary>Bolum acilirken birkac kare: ilk cizimler bunun altinda yapilir.</summary>
        public void Ortu(bool v) { if (ortu == null) return; ortu.gameObject.SetActive(v); if (v) ortu.transform.SetAsLastSibling(); }

        // ---------- Odul ve gelistirme ----------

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
            UIKit.LabelAt(p, "GELİŞTİRME SEÇ", 30, Top, new Vector2(0f, -16f), new Vector2(320f, 44f)).color = Pal.UiButton;
            kartKalan = UIKit.LabelAt(p, "", 16, Top, new Vector2(0f, -62f), new Vector2(420f, 22f));
            UIKit.Btn(p, "SONRA", TopLeft, new Vector2(16f, -16f), new Vector2(96f, 44f), Click(g.Back), 18);
            for (int i = 0; i < 3; i++)
            {
                int k = i; kartlar[i] = UIKit.Btn(p, "", C, new Vector2((i - 1) * 204f, -28f), new Vector2(188f, 176f), Click(() => g.KartSec(k)), 15);
                RectTransform r = kartlar[i].GetComponentInChildren<Text>().rectTransform; r.offsetMin = new Vector2(12f, 12f); r.offsetMax = new Vector2(-12f, -70f); kartAcik[i] = kartlar[i].GetComponentInChildren<Text>();
                kartAd[i] = UIKit.Label("Ad", kartlar[i].transform, "", 21, Color.white); UIKit.Place(kartAd[i].rectTransform, Top, new Vector2(0f, -22f), new Vector2(164f, 34f));
            }
        }

        void GelistirDoldur()
        {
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
            UIKit.Btn(p, "OYNA", C, new Vector2(0f, -10f), BtnSize, Yukle(() => g.SonBolum, g.PlayLatest));
            UIKit.Btn(p, "BÖLÜMLER", C, new Vector2(0f, -70f), BtnSize, Click(g.OpenLevelSelect));
            UIKit.Btn(p, "AYARLAR", C, new Vector2(0f, -130f), BtnSize, Click(g.OpenSettings));
            menuSiradaki = Odul_(p, 230f, 44f); menuGelistir = UIKit.Btn(p, "", C, new Vector2(-230f, -70f), new Vector2(180f, 50f), Click(g.OpenGelistir), 17);
        }

        void BuildLevelSelect()
        {
            Transform p = Panel(ScreenId.LevelSelect, "BolumSecimi", Gercek.Var ? 0.62f : 1f);
            UIKit.LabelAt(p, "BÖLÜM SEÇ", 30, Top, new Vector2(0f, -16f), new Vector2(300f, 44f));
            UIKit.Btn(p, "GERİ", TopLeft, new Vector2(16f, -16f), new Vector2(96f, 44f), Click(g.ToMenu), 18);
            UIKit.LabelAt(p, "PLATFORM", 17, C, new Vector2(0f, 92f), new Vector2(300f, 22f)).color = Pal.UiButton; UIKit.LabelAt(p, "ADA", 17, C, new Vector2(0f, -34f), new Vector2(300f, 22f)).color = Pal.UiButton;
            zorBtn = UIKit.Btn(p, "", C, new Vector2(-128f, -160f), new Vector2(244f, 44f), Click(g.ZorlukDegis), 15); sonsuzBtn = UIKit.Btn(p, "", C, new Vector2(128f, -160f), new Vector2(244f, 44f), Yukle(() => g.save.unlocked > 6 ? GameConfig.SonsuzNo : -1, g.SonsuzOyna), 15);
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

        void BuildPause()
        {
            Transform p = Panel(ScreenId.Pause, "Duraklatma", Gercek.Var ? 0.6f : 0.85f);
            UIKit.LabelAt(p, "DURAKLATILDI", 30, C, new Vector2(0f, 130f), new Vector2(320f, 44f));
            UIKit.Btn(p, "DEVAM", C, new Vector2(0f, 62f), BtnSize, Click(g.Resume));
            UIKit.Btn(p, "YENİDEN BAŞLA", C, new Vector2(0f, 4f), BtnSize, Click(g.Restart));
            UIKit.Btn(p, "AYARLAR", C, new Vector2(0f, -54f), BtnSize, Click(g.OpenSettings));
            UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -112f), BtnSize, Click(g.ToMenu));
        }

        void BuildWin()
        {
            Transform p = Panel(ScreenId.Win, "Kazandin", Gercek.Var ? 0.55f : 0.9f);
            UIKit.LabelAt(p, "KAZANDIN!", 46, C, new Vector2(0f, 142f), new Vector2(360f, 56f)).color = Pal.UiButton;
            for (int i = 0; i < 3; i++) winYildiz[i] = YildizKoy(p, new Vector2((i - 1) * 50f, 92f), 42f);
            winInfo = UIKit.LabelAt(p, "", 18, C, new Vector2(0f, 46f), new Vector2(600f, 40f));
            winOdul = Odul_(p, 230f, 8f); winSiradaki = Odul_(p, -230f, 8f);
            nextBtn = UIKit.Btn(p, "SONRAKİ BÖLÜM", C, new Vector2(0f, -6f), BtnSize, Click(g.NextLevel));
            UIKit.Btn(p, "TEKRAR OYNA", C, new Vector2(0f, -64f), BtnSize, Click(g.Restart));
            UIKit.Btn(p, "ANA MENÜ", C, new Vector2(0f, -122f), BtnSize, Click(g.ToMenu));
        }

        void BuildLose()
        {
            Transform p = Panel(ScreenId.Lose, "Kaybettin", Gercek.Var ? 0.6f : 0.9f);
            UIKit.LabelAt(p, "KAYBETTİN", 46, C, new Vector2(0f, 110f), new Vector2(360f, 60f)).color = Pal.Enemy;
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
            if (id == ScreenId.LevelSelect) { zorBtn.GetComponentInChildren<Text>().text = g.save.usta ? "ZORLUK: USTA" : "ZORLUK: NORMAL"; bool so = g.save.unlocked > 6; sonsuzBtn.interactable = so; sonsuzBtn.targetGraphic.color = so ? Pal.UiButton : Pal.UiDim; int rs2 = g.save.rekor[GameConfig.SonsuzNo]; sonsuzBtn.GetComponentInChildren<Text>().text = so ? (rs2 > 0 ? "SONSUZ MOD  ·  rekor " + rs2 : "SONSUZ MOD") : "SONSUZ MOD: 6. bölümden sonra"; zorBtn.targetGraphic.color = g.save.usta ? new Color(0.62f, 0.13f, 0.08f, 0.95f) : Pal.UiDim; toplamYildiz.color = g.save.usta ? UstaRenk : YildizDolu; }
            if (id == ScreenId.LevelSelect) toplamYildiz.text = g.save.ToplamYildiz + " / " + g.cfg.levels.Length * 3;
            else if (id == ScreenId.Settings) RefreshSettings();
            else if (id == ScreenId.Gelistir) GelistirDoldur();
            else if (id == ScreenId.MainMenu)
            {
                int s = Techizat.Siradaki(Techizat.Biten(g.save)), b = Techizat.Bekleyen(g.save); Doldur(menuSiradaki, s, "SIRADAKİ BÜYÜK ÖDÜL", s < 0 ? "" : (s + 1) + ". bölümün sonunda");
                menuGelistir.gameObject.SetActive(b > 0); menuGelistir.GetComponentInChildren<Text>().text = "GELİŞTİRME (" + b + ")";
            }
            else if (id == ScreenId.Win)
            {
                bool last = g.levelIndex >= g.cfg.levels.Length - 1;
                nextBtn.gameObject.SetActive(!last); nextBtn.GetComponentInChildren<Text>().text = !GameRoot.BotMode && Techizat.Bekleyen(g.save) > 0 ? "ÖDÜLÜNÜ SEÇ" : "SONRAKİ BÖLÜM";
                Doldur(winOdul, g.kazanilan, "KAZANDIN", g.kazanilan < 0 ? "" : Techizat.Aciklama(Techizat.Tablo[g.kazanilan])); int sr = Techizat.Siradaki(Techizat.Biten(g.save)); Doldur(winSiradaki, sr, "SIRADAKİ BÜYÜK ÖDÜL", sr < 0 ? "" : (sr + 1) + ". bölümün sonunda");
                for (int k = 0; k < 3; k++) winYildiz[k].color = k < g.sonYildiz ? (g.save.usta ? UstaRenk : YildizDolu) : YildizBos;
                int tp = g.sonToplam; bool az = Yildiz.AzHasar(g.player.health.Toplam, tp), cok = Yildiz.CokDeniz(g.bolumDenize, tp);
                string eksik = az && cok ? "Üç yıldız! Kusursuz" : (!cok ? "Yıldız için: düşmanların en az %40'ını denize dök" : "Yıldız için: en fazla " + Mathf.RoundToInt(Yildiz.HasarSiniri(tp)) + " hasar al");
                winInfo.text = (last ? "Kaptan yenildi!   Sıradaki durak: ORMAN (çok yakında)" : (g.levelCfgHeli ? "Platformdan kurtuldun!   Sıradaki durak: ADA" : "Puan " + g.puan.Toplam + (g.rekorOldu ? "   YENİ REKOR!" : "   ·   rekor " + g.save.rekor[g.levelIndex]) + "   ·   " + Mathf.RoundToInt(g.levelTime) + " sn")) + "\n" + eksik;
            }
            else if (id == ScreenId.Lose) loseInfo.text = g.Sonsuz ? "Dalga " + (g.director != null ? g.director.WaveIndex + 1 : 1) + "   ·   puan " + g.puan.Toplam + (g.rekorOldu ? "   YENİ REKOR!" : "   ·   rekor " + g.save.rekor[GameConfig.SonsuzNo]) : Ipucu();
        }

        void Update()
        {
            if (Screen.safeArea != lastSafe) ApplySafeArea();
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
