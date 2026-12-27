using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Oyun ici gostergeler ve dokunmatik dugmeler.</summary>
    public class Hud : MonoBehaviour
    {
        GameRoot g;
        Canvas canvas;
        Image vignette, cross, joyBase, joyKnob; Levha canCubuk, tiltImg; Image tiltIkon, atesIkon, dronIkon;
        Text tiltLabel, enemyText, ammoText, tiltText, healthText;
        Button swapBtn;
        float flash, isabetT, yonT, nabiz;
        Image isabet, yon, karart; Vector3 yonYer;
        readonly Image[] oklar = new Image[3]; readonly float[] okA = new float[3], okD = new float[3];
        Text solYazi, sagYazi; Image solAlan, sagAlan, bakHalka;
        Text ders, dersAlt; float kucukAra;
        int lastAmmo = -1, lastWeapon = -1, lastRemain = -1, lastHp = -1, lastAngle = -1;
        bool lastReload;

        GameObject tam; RectTransform grup; DronEkrani dronEkran; Image durbunHalka, durbunSol, durbunSag; Levha bombaImg; Image bombaIkon; Text bombaYazi; Button omuzBtn; readonly Vector3[] temelOlcek = new Vector3[1];
        public DronEkrani Dron_ { get { return dronEkran; } }
        public Vector2 NisanYeri { get { return cross.rectTransform.position; } }
        void OnEnable() { if (tam != null) tam.SetActive(true); }
        void OnDisable() { if (tam != null) tam.SetActive(false); }

        public RectTransform TiltRect { get { return tiltImg.rectTransform; } }
        /// <summary>Ham dokunusla okunan dugmeler (Unity Button degil).</summary>
        public RectTransform[] HamDugmeler { get { return new[] { tiltImg.rectTransform, atesImg.rectTransform, durbunImg.rectTransform, ziplaImg.rectTransform, comelImg.rectTransform, dronImg.rectTransform, bombaImg.rectTransform, ultraImg.rectTransform }; } }
        bool bakDendi;
        Image hedefZemin, hedefDolgu; float hedefT, hedefOran;
        Text puanText;
        Duyuru duyuru; Levha dalgaZemin, bombaZemin, dersZemin, gorevZemin; public Duyuru Duyurular { get { return duyuru; } }
        public void PuanGoster(int p, int carpan) { duyuru.Kazanc(p, ""); }
        Levha bossCubuk; Text bossAd;
        Text dalgaYazi; float dalgaNabiz, kalpT, kalpVur; RectTransform canKutu;
        RectTransform odulKart; GameObject odulOn, odulArka; Levha odulFoto; Text odulUst, odulAd, odulNot; float odulT;
        /// <summary>Oyun durmadan, sol ustte donerek acilan odul karti.</summary>
        public void OdulKarti(string ust, string ad, string not, string foto = null) { odulUst.text = ust; odulAd.text = ad; odulNot.text = not; odulFoto.Foto(foto != null ? foto : ad == "SAĞLIK PAKETİ" ? "odul_yelek" : ad == "DOLU KEMER" ? "guc_1" : ad == "DENGE SERUMU" ? "guc_0" : "odul_mermi"); odulT = 3.6f; g.audioHub.Play(Sfx.Kart, 0.6f); }
        void OdulTick(float udt)
        {
            bool v = odulT > 0f; if (odulKart.gameObject.activeSelf != v) odulKart.gameObject.SetActive(v); if (!v) return;
            odulT -= udt; float t = 3.6f - odulT, a = Mathf.Clamp01(t / 0.7f), c = Mathf.Cos((1f - a) * (1f - a) * Mathf.PI * 1f); bool on = c >= 0f;
            odulOn.SetActive(on); odulArka.SetActive(!on); float kap = Mathf.Clamp01(odulT / 0.25f); odulKart.localScale = new Vector3(Mathf.Max(0.02f, Mathf.Abs(c)) * kap, kap * (1f + 0.12f * Mathf.Sin(Mathf.PI * a)), 1f);
        }
        Levha ultraImg; Image ultraIkon; Text ultraYazi; int ultraNo = -1; bool ultraElde; Levha ziplaImg, comelImg; Text swapYazi;
        Levha atesImg, durbunImg, mermiImg, dronImg; Text dronYazi;

        public void Build(GameRoot root, Canvas cv, Transform canvasRoot)
        {
            g = root; canvas = cv;
            grup = UIKit.Rect("Grup", transform); UIKit.Stretch(grup); Transform p = grup;

            // Tam ekran katmani: nisan noktasi ekranin tam ortasinda olmali, centikli telefonda guvenli alana gore kaymamali
            RectTransform tr = UIKit.Rect("TamEkran", canvasRoot); UIKit.Stretch(tr); tr.SetAsFirstSibling(); tam = tr.gameObject;
            vignette = UIKit.Box("Hasar", tr, new Color(0.8f, 0f, 0f, 0f));
            UIKit.Stretch(vignette.rectTransform); if (Gercek.Var) UIKit.Resim(vignette, "kenar");
            karart = UIKit.Box("Karart", tr, new Color(0f, 0f, 0f, 0f)); UIKit.Stretch(karart.rectTransform);

            if (Gercek.Var)
            {
                Image k = UIKit.Box("Kenar", tr, new Color(0f, 0f, 0f, 1f)); UIKit.Stretch(k.rectTransform); UIKit.Resim(k, "kenar");
                isabet = UIKit.Box("Isabet", tr, Color.white); UIKit.Place(isabet.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46f, 46f)); UIKit.Resim(isabet, "isabet");
                yon = UIKit.Box("HasarYonu", tr, new Color(1f, 0.15f, 0.1f, 0f)); UIKit.Place(yon.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300f, 300f)); UIKit.Resim(yon, "yon");
                for (int i = 0; i < 3; i++)
                {
                    oklar[i] = UIKit.Box("DusmanYonu", tr, new Color(1f, 0.62f, 0.15f, 0.6f)); UIKit.Place(oklar[i].rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(215f, 215f));
                    UIKit.Resim(oklar[i], "yon"); oklar[i].gameObject.SetActive(false);
                }
                isabet.gameObject.SetActive(false); yon.gameObject.SetActive(false);
            }
            // Ilk bolumde iki elin alani gorunur: sol yari yurur, sag yari bakar
            solAlan = Alan(tr, 0f, 0.5f, out solYazi); sagAlan = Alan(tr, 0.5f, 1f, out sagYazi);
            hedefZemin = UIKit.Box("HedefCani", tr, new Color(0f, 0f, 0f, 0.65f)); UIKit.Place(hedefZemin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -36f), new Vector2(64f, 6f));
            hedefDolgu = UIKit.Box("Dolgu", hedefZemin.transform, new Color(1f, 0.25f, 0.18f)); UIKit.Stretch(hedefDolgu.rectTransform); hedefZemin.gameObject.SetActive(false);
            cross = UIKit.Box("Nisan", tr, Color.white);
            UIKit.Place(cross.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(6f, 6f)); UIKit.Yuvarla(cross, true);

            canCubuk = Levha.Koy("Can", p, LevhaTur.Cubuk, CanYesil, 6f); UIKit.Place(canCubuk.rectTransform, new Vector2(0f, 1f), new Vector2(16f, -14f), new Vector2(172f, 24f)); canKutu = canCubuk.rectTransform;
            healthText = Sert(UIKit.LabelAt(p, "100", 24, new Vector2(0f, 1f), new Vector2(195f, -12f), new Vector2(46f, 28f), TextAnchor.MiddleLeft));

            gorevZemin = Levha.Koy("Gorev", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.72f), 7f); gorevZemin.isik = 1f; UIKit.Place(gorevZemin.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -7f), new Vector2(216f, 29f));
            enemyText = Sert(UIKit.LabelAt(p, "", 22, new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(196f, 26f)));
            puanText = Sert(UIKit.LabelAt(p, "", 25, new Vector2(1f, 1f), new Vector2(-136f, -13f), new Vector2(102f, 28f), TextAnchor.MiddleRight)); puanText.color = Pal.UiVurgu;

            bossCubuk = Levha.Koy("KaptanCani", p, LevhaTur.Cubuk, new Color(0.78f, 0.15f, 0.09f), 5f); UIKit.Place(bossCubuk.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -99f), new Vector2(236f, 15f));
            bossAd = UIKit.Vur(UIKit.Label("Ad", bossCubuk.transform, "KAPTAN", 18, Pal.UiYazi, TextAnchor.MiddleRight)); UIKit.Place(bossAd.rectTransform, new Vector2(0f, 0.5f), new Vector2(-66f, 0f), new Vector2(60f, 22f)); bossCubuk.gameObject.SetActive(false);
            // Dalga uyarisi kendi yerinde: baska buyuk yazilar silemez
            dalgaZemin = Levha.Koy("Dalga", p, LevhaTur.Plaka, new Color(0.07f, 0.24f, 0.30f), 8f); UIKit.Place(dalgaZemin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-190f, 88f), new Vector2(134f, 32f)); dalgaZemin.gameObject.SetActive(false); dalgaYazi = Sert(UIKit.LabelAt(dalgaZemin.transform, "", 24, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(118f, 28f))); dalgaYazi.color = new Color(0.80f, 0.95f, 1f);
            Levha ok = Levha.Koy("OdulKarti", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.86f), 10f); ok.isik = 0f; odulKart = ok.rectTransform; UIKit.Place(odulKart, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(214f, 74f)); odulKart.pivot = new Vector2(0.5f, 0.5f); odulKart.anchoredPosition = new Vector2(-28f, 56f);   // alt orta: hicbir dugmenin ustune gelmez
            RectTransform oo = UIKit.Rect("On", odulKart); UIKit.Stretch(oo); odulOn = oo.gameObject; Vector2 os = new Vector2(0f, 0.5f);
            odulFoto = Levha.Koy("Foto", oo, LevhaTur.Foto, Pal.UiDim, 7f); odulFoto.karartma = 0.5f; UIKit.Place(odulFoto.rectTransform, os, new Vector2(6f, 0f), new Vector2(66f, 62f));
            odulUst = UIKit.Vur(UIKit.LabelAt(oo, "", 13, os, new Vector2(79f, 22f), new Vector2(130f, 16f), TextAnchor.MiddleLeft)); odulUst.color = Pal.UiVurgu; odulAd = UIKit.Vur(UIKit.LabelAt(oo, "", 23, os, new Vector2(79f, 2f), new Vector2(130f, 26f), TextAnchor.MiddleLeft)); odulAd.color = Pal.UiYazi; odulNot = UIKit.LabelAt(oo, "", 12, os, new Vector2(79f, -21f), new Vector2(130f, 16f), TextAnchor.MiddleLeft); odulNot.color = Pal.UiSoluk;
            Levha oa = Levha.Koy("Arka", odulKart, LevhaTur.Plaka, Pal.UiButton, 10f); UIKit.Stretch(oa.rectTransform); odulArka = oa.gameObject; odulKart.gameObject.SetActive(false);
            dersZemin = Levha.Koy("Ders", p, LevhaTur.Plaka, Pal.UiButton, 14f); dersZemin.isik = 1f; UIKit.Place(dersZemin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 48f), new Vector2(430f, 92f)); dersZemin.gameObject.SetActive(false);
            ders = Sert(UIKit.LabelAt(p, "", 44, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(400f, 52f)));
            dersAlt = UIKit.Vur(UIKit.LabelAt(p, "", 21, new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(400f, 26f))); duyuru = new Duyuru(p);

            Button pause = UIKit.Btn(p, "", new Vector2(1f, 1f), new Vector2(-14f, -12f), new Vector2(50f, 46f), g.PauseGame, 22); pause.targetGraphic.color = Pal.UiDim; UIKit.Ikon(pause.transform, Ik.Dur, new Vector2(0.5f, 0.5f), Vector2.zero, 20f, Pal.UiYazi);
            g.touch.blockers.Add((RectTransform)pause.transform);
            omuzBtn = UIKit.Btn(p, "", new Vector2(1f, 1f), new Vector2(-70f, -12f), new Vector2(60f, 46f), g.OmuzDegis, 22); omuzBtn.targetGraphic.color = Pal.UiDim; sahis1 = UIKit.Resim2(omuzBtn.transform, "sahis_1", new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(40f, 25f)); sahis3 = UIKit.Resim2(omuzBtn.transform, "sahis_3", new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(40f, 25f)); sahisY = UIKit.Vur(UIKit.LabelAt(omuzBtn.transform, "", 12, new Vector2(0.5f, 0f), new Vector2(0f, 3f), new Vector2(57f, 15f))); sahisY.color = Pal.UiYazi;
            bombaZemin = Levha.Koy("BombaNot", p, LevhaTur.Cam, new Color(1f, 1f, 1f, 0.84f), 7f); bombaZemin.isik = 1f; UIKit.Place(bombaZemin.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -58f), new Vector2(240f, 32f)); bombaZemin.gameObject.SetActive(false); bombaNot = Sert(UIKit.LabelAt(bombaZemin.transform, "", 20, new Vector2(0.5f, 0.5f), new Vector2(4f, 0f), new Vector2(214f, 26f))); g.touch.blockers.Add((RectTransform)omuzBtn.transform);

            // Sag basparmak: ates ve durbun. Ikisi de suruklenince bakar.
            Image bos; atesImg = Ham(p, "ATEŞ", Ik.Mermi, new Vector2(-32f, 30f), 118f, 28, new Color(0.80f, 0.36f, 0.09f), out atesIkon); durbunImg = Ham(p, "DÜRBÜN", Ik.Nisan, new Vector2(-16f, 158f), 82f, 0, Soguk, out bos);
            ziplaImg = Ham(p, "ZIPLA", Ik.Zipla, new Vector2(-110f, 156f), 62f, 0, Soguk, out bos); comelImg = Ham(p, "ÇÖMEL", Ik.Comel, new Vector2(-180f, 150f), 62f, 0, Soguk, out bos); g.touch.jumpButton = ziplaImg.rectTransform; g.touch.crouchButton = comelImg.rectTransform;
            bombaImg = Ham(p, "BOMBA", Ik.Bomba, Vector2.zero, 66f, 0, Soguk, out bombaIkon); bombaYazi = bombaImg.GetComponentInChildren<Text>(); bombaYazi.fontSize = bombaYazi.resizeTextMaxSize = 19; bombaYazi.alignment = TextAnchor.LowerRight; UIKit.Place(bombaYazi.rectTransform, new Vector2(1f, 0f), new Vector2(-11f, 5f), new Vector2(24f, 22f)); g.touch.bombButton = bombaImg.rectTransform;
            g.touch.fireButton = atesImg.rectTransform; g.touch.aimButton = durbunImg.rectTransform;

            // EG dugmesi solda: egerken sag el nisan alip ates edebilir. Ham dokunusla okunur (basili tutma + surukleme)
            // Gostergedeki sivi kalan enerjidir ve geminin yatisiyla yatar
            tiltImg = Ham(p, "EĞ", Ik.Egme, Vector2.zero, 112f, 32, new Color(0.17f, 0.47f, 0.52f), out tiltIkon); tiltLabel = tiltImg.GetComponentInChildren<Text>(); tiltImg.raycastTarget = false;
            tiltText = Sert(UIKit.LabelAt(p, "", 18, Vector2.zero, new Vector2(18f, 290f), new Vector2(104f, 20f)));

            // DRON: solda, EG'in ustunde; durbunun onune gelmez. Cizgi dolunca hazir.
            dronImg = Ham(p, "DRON", Ik.Dron, Vector2.zero, 70f, 24, new Color(0.36f, 0.50f, 0.30f), out dronIkon); dronYazi = dronImg.GetComponentInChildren<Text>(); UIKit.Stretch(dronYazi.rectTransform); dronYazi.text = ""; dronIkon.rectTransform.anchoredPosition = Vector2.zero; g.touch.dronButton = dronImg.rectTransform;

            // ULTRA: dolan gosterge, icinde silahin kendisi. Elde iken kalan sureyi sayar
            ultraImg = Ham(p, "ULTRA", Ik.Silah, Vector2.zero, 74f, 0, UltraRenk, out ultraIkon); ultraYazi = ultraImg.GetComponentInChildren<Text>(); ultraYazi.fontSize = ultraYazi.resizeTextMaxSize = 15; g.touch.ultraButton = ultraImg.rectTransform;

            swapBtn = UIKit.Btn(p, "", new Vector2(1f, 0f), new Vector2(-160f, 88f), new Vector2(124f, 46f), g.touch.PressSwap, 18); swapYazi = swapBtn.GetComponentInChildren<Text>(); swapYazi.alignment = TextAnchor.MiddleLeft; swapYazi.rectTransform.offsetMin = new Vector2(38f, 3f); swapBtn.targetGraphic.color = Pal.UiDim; UIKit.Ikon(swapBtn.transform, Ik.Degis, new Vector2(0f, 0.5f), new Vector2(11f, 0f), 20f, Pal.UiVurgu);
            g.touch.blockers.Add((RectTransform)swapBtn.transform);
            // Mermi: silahin ustune binmesin diye dugmenin yukarisinda; dokununca doldurur
            Button mermi = UIKit.Btn(p, "", new Vector2(1f, 0f), new Vector2(-160f, 26f), new Vector2(124f, 54f), () => g.player.Yenile(), 27); mermiImg = (Levha)mermi.targetGraphic;
            mermiImg.color = Pal.UiDim; ammoText = mermi.GetComponentInChildren<Text>(); ammoText.alignment = TextAnchor.MiddleLeft; ammoText.rectTransform.offsetMin = new Vector2(14f, 17f); ammoAlt = UIKit.Vur(UIKit.LabelAt(mermi.transform, "", 14, Vector2.zero, new Vector2(14f, 5f), new Vector2(104f, 16f), TextAnchor.MiddleLeft)); ammoAlt.color = Pal.UiVurgu;
            g.touch.blockers.Add((RectTransform)mermi.transform);

            // Joystick gorseli tuvalin kokune baglanir (ekran pikselinden cevrilir)
            joyBase = UIKit.Box("JoystickTaban", canvasRoot, new Color(1f, 1f, 1f, 0.15f));
            UIKit.Yuvarla(joyBase, true);
            UIKit.Place(joyBase.rectTransform, Vector2.zero, Vector2.zero, new Vector2(120f, 120f));
            joyBase.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            joyKnob = UIKit.Box("JoystickTopuz", canvasRoot, new Color(1f, 1f, 1f, 0.45f));
            UIKit.Yuvarla(joyKnob, true);
            UIKit.Place(joyKnob.rectTransform, Vector2.zero, Vector2.zero, new Vector2(52f, 52f));
            joyKnob.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            bakHalka = UIKit.Box("BakisHalkasi", canvasRoot, new Color(1f, 1f, 1f, 0.22f)); UIKit.Yuvarla(bakHalka, true);
            UIKit.Place(bakHalka.rectTransform, Vector2.zero, Vector2.zero, new Vector2(76f, 76f)); bakHalka.rectTransform.pivot = new Vector2(0.5f, 0.5f); bakHalka.gameObject.SetActive(false);
            joyBase.gameObject.SetActive(false); joyKnob.gameObject.SetActive(false);

            g.touch.tiltButton = tiltImg.rectTransform;

            // Tam ekran durbun: Mizrak ve 4x nisangah
            durbunSol = UIKit.Box("DurbunSol", tr, Color.black); durbunSag = UIKit.Box("DurbunSag", tr, Color.black); RectTransform a = durbunSol.rectTransform, b = durbunSag.rectTransform; a.anchorMin = Vector2.zero; a.anchorMax = new Vector2(0.5f, 1f); a.offsetMin = Vector2.zero; a.offsetMax = new Vector2(-194f, 0f); b.anchorMin = new Vector2(0.5f, 0f); b.anchorMax = Vector2.one; b.offsetMin = new Vector2(194f, 0f); b.offsetMax = Vector2.zero;
            durbunHalka = UIKit.Resim2(tr, "durbun_halka", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(390f, 390f)); durbunHalka.transform.SetAsFirstSibling(); durbunSol.transform.SetAsFirstSibling(); durbunSag.transform.SetAsFirstSibling(); DurbunGoster(0f);
            ozel = new OzelHud(g, p, canvasRoot as RectTransform); dronEkran = new DronEkrani(g, tr, transform); DuzenUygula();
        }
        OzelHud ozel; void DurbunGoster(float k) { bool v = k > 0.01f; if (durbunHalka.gameObject.activeSelf != v) { durbunHalka.gameObject.SetActive(v); durbunSol.gameObject.SetActive(v); durbunSag.gameObject.SetActive(v); } if (!v) return; Color c = new Color(1f, 1f, 1f, k); durbunHalka.color = c; durbunSol.color = durbunSag.color = new Color(0f, 0f, 0f, k); }
        /// <summary>Dugmeleri oyuncunun kaydettigi yere koyar.</summary>
        public void DuzenUygula()
        {
            RectTransform[] r = Dugmeler; for (int i = 0; i < r.Length; i++) DugmeDuzeni.Koy(r[i], i, g.save.dugmeler); Olcekle(tiltImg, 0.36f, 0.13f, 0.20f); Olcekle(atesImg, 0.36f, 0.13f, 0.20f); Olcekle(ultraImg, 0.80f, 0.09f, 0.27f); foreach (Levha l in new[] { ziplaImg, comelImg, durbunImg, bombaImg, dronImg }) l.transform.GetChild(0).GetComponent<RectTransform>().sizeDelta = Vector2.one * (l.rectTransform.sizeDelta.x * 0.46f);
        }
        static void Olcekle(Levha l, float simge, float ust, float alt) { float b = l.rectTransform.sizeDelta.x; RectTransform s = (RectTransform)l.transform.GetChild(0), y = (RectTransform)l.transform.GetChild(1); s.sizeDelta = Vector2.one * (b * simge); s.anchoredPosition = new Vector2(0f, b * ust); y.sizeDelta = new Vector2(b * 0.8f, b * 0.34f); y.anchoredPosition = new Vector2(0f, -b * alt); }
        public RectTransform[] Dugmeler { get { return new[] { tiltImg.rectTransform, ziplaImg.rectTransform, comelImg.rectTransform, atesImg.rectTransform, durbunImg.rectTransform, bombaImg.rectTransform, dronImg.rectTransform, (RectTransform)swapBtn.transform, mermiImg.rectTransform, ultraImg.rectTransform }; } }

        static readonly Color UltraRenk = new Color(0.62f, 0.13f, 0.07f);
        void UltraCiz(PlayerController pl, float udt)
        {
            UltraSilah u = pl.ultra; bool v = u != null && u.Var; Ac(ultraImg, v); if (!v) { ultraElde = false; return; }
            if (ultraNo != u.No) { ultraNo = u.No; Texture2D t = Resources.Load<Texture2D>("Arayuz/silah_" + u.No); if (t != null) { ultraIkon.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect); ultraIkon.preserveAspect = true; } }
            bool hz = u.m.Hazir, ac = u.m.Acik; ultraImg.Duzey(u.m.Oran); ultraImg.Basili(ac); ultraImg.Renk(hz ? new Color(0.95f, 0.42f, 0.08f) : ac ? new Color(0.90f, 0.20f, 0.08f) : UltraRenk); string s = ac ? Mathf.CeilToInt(u.m.Kalan).ToString() : hz ? "ULTRA" : ""; if (DilMetin.HamMetin(ultraYazi) != s) ultraYazi.text = s;
            ultraIkon.color = hz || ac ? Color.white : new Color(0.62f, 0.62f, 0.62f, 0.85f); float k = hz ? 1f + 0.07f * Mathf.Sin(Time.unscaledTime * 6f) : 1f; ultraImg.rectTransform.localScale = new Vector3(k, k, 1f); ultraElde = ac;
        }
        static readonly Color Soguk = new Color(0.30f, 0.46f, 0.54f), CanYesil = new Color(0.42f, 0.56f, 0.24f), CanTurun = new Color(0.80f, 0.42f, 0.10f), CanKan = new Color(0.78f, 0.13f, 0.08f); Text ammoAlt;
        static Text Sert(Text t) { UIKit.Vur(t); t.color = Pal.UiYazi; return t; }
        /// <summary>Yuvarlak celik gosterge: simge ustte, varsa yazi altta.</summary>
        static Levha Ham(Transform p, string ad, Ik n, Vector2 yer, float boy, int punto, Color sivi, out Image simge)
        {
            Levha i = Levha.Koy(ad, p, LevhaTur.Gosterge, sivi, 0f); UIKit.Place(i.rectTransform, new Vector2(1f, 0f), yer, new Vector2(boy, boy)); Vector2 c = new Vector2(0.5f, 0.5f); bool yz = punto > 0;
            simge = UIKit.Ikon(i.transform, n, c, new Vector2(0f, yz ? boy * 0.13f : 0f), boy * (yz ? 0.36f : 0.46f), Pal.UiYazi); Text t = UIKit.Vur(UIKit.Label("Yazi", i.transform, yz ? ad : "", yz ? punto : 10, Pal.UiYazi)); UIKit.Place(t.rectTransform, c, new Vector2(0f, -boy * 0.20f), new Vector2(boy * 0.8f, boy * 0.34f)); return i;
        }

        static Image Alan(Transform tr, float x0, float x1, out Text yazi)
        {
            Image a = UIKit.Box("Alan", tr, new Color(1f, 1f, 1f, 0f)); RectTransform r = a.rectTransform; r.anchorMin = new Vector2(x0, 0f); r.anchorMax = new Vector2(x1, 0.8f); r.offsetMin = new Vector2(6f, 6f); r.offsetMax = new Vector2(-6f, 0f); UIKit.Yuvarla(a);
            yazi = UIKit.LabelAt(a.transform, "", 26, new Vector2(x0 < 0.1f ? 0.55f : 0.45f, x0 < 0.1f ? 0.15f : 0.86f), Vector2.zero, new Vector2(300f, 60f)); return a;
        }

        /// <summary>Yurumeyi ve bakmayi yapana kadar alani gosterir; sonra kaybolur. Uzun sure bakmayana tek satir hatirlatir.</summary>
        void ElOgret(PlayerController pl, float udt)
        {
            bool ilk = !GameRoot.BotMode && g.levelIndex == 0 && g.levelTime < 9f && !g.Ders && !g.world.tilt.Active, yuru = ilk && pl.toplamYol < 1.5f, bak = ilk && pl.toplamBakis < 25f;
            Goster(solAlan, solYazi, yuru, "SOL TARAF\nsürükle: yürü", udt); Goster(sagAlan, sagYazi, bak, "SAĞ TARAF\nkaydır: bak", udt);
            if (!GameRoot.BotMode && g.levelIndex == 0 && !bakDendi && pl.sonBakis > 12f && !g.Ders && duyuru.Bos) { Message("Sağ tarafı kaydırarak bakabilir ve nişan alabilirsin", 3f); bakDendi = true; }
        }

        static void Goster(Image a, Text y, bool v, string s, float udt)
        {
            Color c = a.color; c.a = Mathf.MoveTowards(c.a, v ? 0.10f : 0f, udt * 0.4f); a.color = c;
            Color t = y.color; t.a = c.a * 10f; y.color = t; string m = c.a > 0f ? s : ""; if (y.text != m) y.text = m;
        }

        /// <summary>Ogretici ya da aciklama: koyu cam serit.</summary>
        public void Message(string s, float seconds) { duyuru.Soyle(DuyuruTur.Ipucu, s, seconds); }
        /// <summary>Hemen tepki isteyen: seritli kirmizi celik levha.</summary>
        public void Tehlike(string s, float sure, bool kucuk = false) { if (kucuk) { if (!duyuru.Bos || kucukAra > 0f) return; kucukAra = 4f; } duyuru.Soyle(DuyuruTur.Tehlike, s, sure); }
        /// <summary>Oyuncunun basardigi: nisanin sag ustunde puanin yaninda.</summary>
        public void Basari(string s) { duyuru.Kazanc(0, s); }
        public void Buyuk(string s, float sure, bool kucuk = false)
        {
            if (kucuk && (!duyuru.Bos || kucukAra > 0f)) return;   // surekli yazi cikmasin
            if (kucuk) kucukAra = 4f;
            duyuru.Soyle(DuyuruTur.Haber, s, sure + 0.25f);
        }
        /// <summary>Buyuk dalga: geminin yatacagi yon, dalga gecene kadar oyuncunun bakisina gore yazar. Donunce ok da doner.</summary>
        /// <summary>Ilk bolum yalniz yuru, eg, ates: bomba ve comelme 2., dron 3. bolumde acilir.</summary>
        static void Ac(Levha l, bool v) { if (l.gameObject.activeSelf != v) l.gameObject.SetActive(v); }
        Image sahis1, sahis3; Text sahisY, bombaNot;
        /// <summary>Bomba nisaninda alandaki asker sayisi; -1 gizler.</summary>
        public void BombaBilgi(int n, bool yakin) { if (bombaNot == null) return; string s = n < 0 ? "" : yakin ? "ÇOK YAKIN, SEN DE YARALANIRSIN" : n > 0 ? n + " ASKER ALANDA, BIRAK" : "ALAN BOŞ"; if (DilMetin.HamMetin(bombaNot) != s) { bombaNot.text = s; bombaZemin.gameObject.SetActive(s != ""); if (s != "") { bombaZemin.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(bombaNot.preferredWidth + 46f, 110f, 330f), 32f); bombaNot.rectTransform.sizeDelta = new Vector2(bombaZemin.rectTransform.sizeDelta.x - 26f, 26f); bombaZemin.SetVerticesDirty(); } } bombaNot.color = yakin ? new Color(1f, 0.78f, 0.25f) : n > 0 ? Pal.UiYazi : Pal.UiSoluk; }
        void SahisCiz() { bool o = g.save.omuz; if (sahis3.gameObject.activeSelf != o || sahisY.text == "") { sahis3.gameObject.SetActive(o); sahis1.gameObject.SetActive(!o); sahisY.text = o ? "3. ŞAHIS" : "1. ŞAHIS"; } }
        void DalgaTick(PlayerController pl, float udt)
        {
            DalgaModel d = g.world.dalga; bool v = d != null && (d.Uyariyor || d.Vuruyor);
            if (!v) { if (dalgaYazi.text != "") { dalgaYazi.text = ""; dalgaZemin.gameObject.SetActive(false); } dalgaNabiz = 0f; return; }
            dalgaNabiz += udt; float a = Mathf.DeltaAngle(pl.yaw, d.Yon > 0f ? 90f : -90f), m = Mathf.Abs(a);
            string s = m < 40f ? "DALGA  ^^^" : (m > 140f ? "DALGA  vvv" : (a > 0f ? "DALGA  >>>" : "<<<  DALGA")); if (dalgaYazi.text != s) { dalgaYazi.text = s; dalgaZemin.gameObject.SetActive(true); }
            dalgaZemin.rectTransform.anchoredPosition = new Vector2(a > 0f && m >= 40f && m <= 140f ? 190f : -190f, 88f);
            Color c = dalgaYazi.color; c.a = 0.75f + 0.25f * Mathf.Sin(dalgaNabiz * 9f); dalgaYazi.color = c; float k = 1f + 0.07f * Mathf.Sin(dalgaNabiz * 9f); dalgaZemin.rectTransform.localScale = new Vector3(k, k, 1f);
        }
        void DronGoster()
        {
            DronModel d = g.dron; string s = d.Hazir || d.Acik ? "" : Mathf.CeilToInt(d.SarjSn).ToString(); if (dronYazi.text != s) dronYazi.text = s;
            bool ik = s == ""; if (dronIkon.enabled != ik) dronIkon.enabled = ik; dronImg.Duzey(d.Doluluk); dronImg.Renk(d.Acik ? new Color(0.90f, 0.42f, 0.10f) : (d.Hazir ? new Color(0.36f, 0.50f, 0.30f) : new Color(0.28f, 0.33f, 0.36f)));
            bool nis = !d.Acik; if (cross.enabled != nis) cross.enabled = nis; bool gr = !g.dronGorus.Acik; if (grup.gameObject.activeSelf != gr) grup.gameObject.SetActive(gr); if (!gr) { joyBase.gameObject.SetActive(false); joyKnob.gameObject.SetActive(false); bakHalka.gameObject.SetActive(false); } dronEkran.Tick(Time.unscaledDeltaTime);
        }
        float egT; /// <summary>Silahla indirince EG gostergesi turuncu yanar: neyin doldurdugu gorunsun.</summary>
        public void EgDoldu() { egT = 0.35f; }
        /// <summary>Isyanda dumen Kaptan'dayken EG dugmesi TUTUN olur ve siren calinca yanar.</summary>
        void TutunCiz()
        {
            bool t = g.ozel != null && g.ozel.EgKapali; bool kl = !t && g.EgKilitli; string s = t ? "TUTUN" : kl ? "KİLİT " + g.EgKilitSn : "EĞ"; if (egT > 0f) { egT -= Time.unscaledDeltaTime; if (!t) { float ek = 1f + 0.12f * Mathf.Sin(Mathf.Clamp01(egT / 0.35f) * Mathf.PI); tiltImg.rectTransform.localScale = new Vector3(ek, ek, 1f); if (!kl) tiltImg.Renk(new Color(0.85f, 0.45f, 0.12f)); } } if (kl) { tiltImg.Duzey(0f); tiltImg.Renk(new Color(0.28f, 0.33f, 0.36f)); } if (tiltLabel.text != s) { tiltLabel.text = s; tiltLabel.resizeTextForBestFit = true; if (!t) tiltImg.rectTransform.localScale = Vector3.one; }
            if (!t) return; bool uy = g.ozel.isyan.Uyariyor || g.ozel.isyan.Yatiyor, tut = g.ozel.Tutunuyor; tiltImg.Duzey(tut ? 1f : uy ? 0.75f : 0.25f); tiltImg.Basili(tut); tiltImg.Renk(tut ? new Color(0.42f, 0.56f, 0.24f) : uy ? new Color(0.80f, 0.24f, 0.09f) : new Color(0.28f, 0.33f, 0.36f)); float k = uy && !tut ? 1f + 0.10f * Mathf.Sin(Time.unscaledTime * 16f) : 1f; tiltImg.rectTransform.localScale = new Vector3(k, k, 1f);
        }
        public void DamageFlash() { flash = 1f; }
        public void Isabet(bool kill, bool kafa = false) { isabetT = kafa ? 0.42f : kill ? 0.32f : 0.14f; if (isabet == null) return; isabet.color = kafa ? new Color(1f, 0.74f, 0.22f) : kill ? new Color(1f, 0.2f, 0.12f) : Color.white; isabetBoy = kafa ? 1.55f : kill ? 1.25f : 1f; }
        float isabetBoy = 1f;
        /// <summary>Vurulan dusmanin kalan cani, nisanin hemen altinda kisa sure gorunur.</summary>
        public void HedefCan(float oran) { hedefOran = Mathf.Clamp01(oran); hedefT = 1.1f; }
        public void DamageFrom(Vector3 p) { yonT = 1.1f; yonYer = p; }

        public void OnShown(bool visible)
        {
            if (!visible && duyuru != null) { odulT = 0f; odulKart.gameObject.SetActive(false); dalgaYazi.text = ""; dalgaZemin.gameObject.SetActive(false); canKutu.localScale = Vector3.one; duyuru.Temizle(); dersZemin.gameObject.SetActive(false); ders.text = dersAlt.text = ""; karart.color = new Color(0f, 0f, 0f, 0f); flash = 0f; }
            if (!visible && ozel != null) ozel.Kapat(); if (!visible && bakHalka != null) bakHalka.gameObject.SetActive(false);
            if (!visible && joyBase != null) { joyBase.gameObject.SetActive(false); joyKnob.gameObject.SetActive(false); }
            if (!visible) { Shader.SetGlobalVector("_AlTermal", Vector4.zero); if (dronEkran != null) { dronEkran.Kapat(); DurbunGoster(0f); grup.gameObject.SetActive(true); } }
            lastAmmo = lastWeapon = lastRemain = lastHp = lastAngle = -1;
        }

        float ornekT;
        /// <summary>Gemi ornek olarak yatarken: EG dugmesi parlar, ne oldugu yazar.</summary>
        public void EgmeGoster() { ornekT = 0.3f; duyuru.Kal(DuyuruTur.Haber, "EĞ BÖYLE ÇALIŞIR", "Basılı tut, sen yatır"); }

        /// <summary>Egmeyi denemeyen oyuncuya dugme nabiz gibi atar ve yazi cikar; bir kez egince susar.</summary>
        void Ogret(float udt)
        {
            bool yakin = false;
            for (int i = 0; i < g.enemies.Count; i++) if (g.enemies[i].Alive && (g.enemies[i].transform.position - g.player.transform.position).sqrMagnitude < 240f) yakin = true;
            bool goster = g.levelIndex < 3 && g.egmeSayisi == 0 && g.levelTime > (g.levelIndex == 0 ? 6f : 14f) && yakin && g.world.energy.Value > 0.9f;
            // Ders: ekran kararir, ne yapilacagi ortada yazar. Ilk egiste "simdi yatir" adimi da gosterilir.
            bool sensor = g.touch.UseSensor, bas = g.Ders && !g.world.tilt.Active, yatir = !GameRoot.BotMode && g.levelIndex == 0 && g.egmeSayisi == 1 && g.world.tilt.Active && g.world.tilt.Angle < 7f;
            karart.color = new Color(0f, 0f, 0f, Mathf.MoveTowards(karart.color.a, bas ? 0.5f : 0f, udt * 3f));
            string b1 = bas ? "EĞ'E BASILI TUT" : (yatir ? (sensor ? "ŞİMDİ TELEFONU YATIR" : "PARMAĞINI KAYDIR") : ""), b2 = bas ? "Platform yatar, düşman denize kayar" : (yatir ? "Sağa, sola ya da ileri" : "");
            if (ders.text != b1) { ders.text = b1; dersAlt.text = b2; dersZemin.gameObject.SetActive(b1 != ""); }
            if (bas) { goster = true; duyuru.IpucuSil(); }
            if (ornekT > 0f) { ornekT -= udt; goster = true; }
            nabiz = goster ? nabiz + udt : 0f;
            float k = goster ? 1f + (bas ? 0.2f : 0.09f) * Mathf.Sin(nabiz * 7f) : 1f; tiltImg.rectTransform.localScale = new Vector3(k, k, 1f);
            if (goster && !bas && ornekT <= 0f && duyuru.Bos) Message("EĞ'ye basılı tut: gemi yatar, düşman denize kayar", 1f);
        }

        /// <summary>Gorus disindaki en yakin uc dusmanin yonu, nisanin cevresinde turuncu yay.</summary>
        void Oklar(PlayerController pl)
        {
            if (oklar[0] == null) return;
            for (int i = 0; i < 3; i++) okD[i] = float.MaxValue;
            for (int i = 0; i < g.enemies.Count; i++)
            {
                Enemy e = g.enemies[i]; if (!e.Alive) continue;
                Vector3 v = e.transform.position - pl.transform.position; float a = Mathf.DeltaAngle(pl.yaw, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg), d = v.sqrMagnitude;
                if (Mathf.Abs(a) < 38f) continue;
                for (int k = 0; k < 3; k++) if (d < okD[k]) { for (int m = 2; m > k; m--) { okD[m] = okD[m - 1]; okA[m] = okA[m - 1]; } okD[k] = d; okA[k] = a; break; }
            }
            for (int i = 0; i < 3; i++)
            {
                bool a = okD[i] < 900f && !g.dron.Acik; if (oklar[i].gameObject.activeSelf != a) oklar[i].gameObject.SetActive(a);
                if (!a) continue;
                oklar[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, -okA[i]);
                oklar[i].color = new Color(0.95f, 0.45f, 0.12f, Mathf.Lerp(0.75f, 0.25f, Mathf.Sqrt(okD[i]) / 25f));
            }
        }

        public void Refresh()
        {
            PlayerController pl = g.player;
            float udt = Time.unscaledDeltaTime;

            if (flash > 0f) flash = Mathf.Max(0f, flash - udt * 2f);
            if (isabet != null)
            {
                isabetT -= udt; bool a = isabetT > 0f; if (isabet.gameObject.activeSelf != a) isabet.gameObject.SetActive(a); if (a) { isabetBoy = Mathf.MoveTowards(isabetBoy, 1f, udt * 4f); isabet.rectTransform.localScale = Vector3.one * isabetBoy; }
                yonT -= udt; a = yonT > 0f; if (yon.gameObject.activeSelf != a) yon.gameObject.SetActive(a);
                if (a)
                {
                    Vector3 d = yonYer - pl.transform.position; yon.color = new Color(1f, 0.15f, 0.1f, Mathf.Clamp01(yonT) * 0.85f);
                    yon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, pl.yaw - Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                }
            }
            kucukAra -= udt; hedefT -= udt; bool hc = hedefT > 0f; if (hedefZemin.gameObject.activeSelf != hc) hedefZemin.gameObject.SetActive(hc);
            if (hc) hedefDolgu.rectTransform.anchorMax = new Vector2(hedefOran, 1f);
            Ogret(udt); Oklar(pl); ElOgret(pl, udt); DalgaTick(pl, udt); SahisCiz(); ozel.Tick(pl, udt); OdulTick(udt); UltraCiz(pl, udt); DronGoster();
            float oran = pl.health.Ratio, kan = CanGosterge.Kan(oran); int kd = CanGosterge.Kademe(oran);
            // Tehlike: kalp sesiyle ayni anda kenarlar kanar ve can cubugu atar
            if (kan > 0f)
            {
                kalpT -= udt; if (kalpT <= 0f) { kalpT = CanGosterge.KalpAraligi(oran); kalpVur = 1f; g.audioHub.Play(Sfx.Kalp, 0.95f); }
                kan += 0.28f * kalpVur - 0.08f;
            }
            else kalpT = 0f;
            kalpVur = Mathf.MoveTowards(kalpVur, 0f, udt * 3f); canKutu.localScale = Vector3.one * (1f + 0.16f * kalpVur); healthText.color = kan > 0f ? Color.Lerp(new Color(1f, 0.35f, 0.3f), Color.white, kalpVur) : Pal.UiYazi;
            canCubuk.Renk(kd == 0 ? CanYesil : (kd == 1 ? CanTurun : CanKan));
            vignette.color = new Color(0.8f, 0f, 0f, Mathf.Clamp01(Gercek.Var ? flash * 0.75f + kan : flash * 0.4f + kan * 0.3f));

            canCubuk.Doluluk(pl.health.Ratio);
            int hp = Mathf.CeilToInt(pl.health.Hp);
            if (hp != lastHp) { lastHp = hp; healthText.text = hp.ToString(); }

            tiltImg.Duzey(g.world.energy.Value); tiltImg.Basili(g.world.tilt.Active); tiltImg.Renk(g.world.energy.Value < 0.2f && !g.world.tilt.Active ? new Color(0.45f, 0.16f, 0.10f) : new Color(0.17f, 0.47f, 0.52f)); TutunCiz();
            bool ates = g.touch.Fire && !GameRoot.BotMode, nis = g.touch.Aim; WeaponModel wm = pl.Weapon;
            atesImg.Basili(ates); atesImg.Duzey(wm.Reloading ? 0.02f : (float)wm.Ammo / Mathf.Max(1, wm.cfg.magazine)); atesImg.Renk(wm.Ammo * 4 <= wm.cfg.magazine ? new Color(0.62f, 0.12f, 0.06f) : new Color(0.80f, 0.36f, 0.09f));
            durbunImg.Duzey(nis ? 1f : 0f); comelImg.Duzey(pl.Comelik ? 1f : 0f); ziplaImg.Duzey(pl.Havada ? 1f : 0f);
            if (durbunImg.gameObject.activeSelf != pl.DurbunVar) durbunImg.gameObject.SetActive(pl.DurbunVar);
            DurbunGoster(pl.TamDurbun); int acik = Mathf.Max(g.levelIndex + 1, g.save.unlocked); Ac(bombaImg, acik > 1); Ac(comelImg, acik > 1); Ac(dronImg, acik > 2); bool bv = pl.bomba > 0; bombaImg.Duzey(pl.BombaNisan ? 1f : (bv ? 0.45f : 0f)); bombaImg.Basili(pl.BombaNisan); string bs_ = pl.bomba.ToString(); if (bombaYazi.text != bs_) bombaYazi.text = bs_; bombaIkon.color = bv ? Pal.UiYazi : new Color(0.5f, 0.52f, 0.54f, 0.7f);
            int ang = Mathf.RoundToInt(g.world.tilt.Angle);
            if (ang != lastAngle) { lastAngle = ang; tiltText.text = ang > 0 && g.ozel == null ? "EĞİM " + ang + "°" : ""; }

            float cb = nis && pl.DurbunVar ? 8f : 6f; if (cross.rectTransform.sizeDelta.x != cb) cross.rectTransform.sizeDelta = new Vector2(cb, cb);
            cross.enabled = !g.dron.Acik && pl.TamDurbun < 0.5f; cross.color = pl.OnTarget || (nis && pl.DurbunVar) ? (Gercek.Var ? new Color(1f, 0.12f, 0.08f) : Pal.Warn) : new Color(1f, 1f, 1f, 0.8f);

            WeaponModel w = pl.Weapon;
            if (w.Ammo != lastAmmo || pl.current != lastWeapon || w.Reloading != lastReload)
            {
                lastAmmo = w.Ammo; lastWeapon = pl.current; lastReload = w.Reloading;
                swapYazi.text = pl.durumlar[pl.donanim.Sonraki(pl.current)].tanim.ad; ammoText.text = w.Ammo + " / " + w.cfg.magazine; ammoAlt.text = pl.Durum.tanim.ad + (w.Reloading ? ": DOLUYOR" : (w.Ammo < w.cfg.magazine ? ": DOLDUR" : ""));
                bool az = !w.Reloading && w.Ammo * 4 <= w.cfg.magazine; mermiImg.Renk(az ? Pal.UiKan : Pal.UiDim); mermiImg.Isik(az ? 1f : 0f); ammoText.rectTransform.offsetMin = new Vector2(az ? 22f : 14f, 17f);
            }
            bool sv = pl.hasShotgun && !ultraElde; if (swapBtn.gameObject.activeSelf != sv) swapBtn.gameObject.SetActive(sv); Ac(mermiImg, !ultraElde);

            string hy = g.director != null && g.level != null ? g.HedefYazi() : ""; if (DilMetin.HamMetin(enemyText) != hy) { enemyText.text = hy; bool gv = hy != ""; gorevZemin.gameObject.SetActive(gv); if (gv) { gorevZemin.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(enemyText.preferredWidth + 44f, 100f, 216f), 29f); gorevZemin.SetVerticesDirty(); } } duyuru.Tick(udt);
            string py = g.puan.Toplam.ToString() + (g.puan.Carpan > 1 ? "  x" + g.puan.Carpan : ""); if (puanText.text != py) puanText.text = py;
            bool bs = g.boss != null && g.boss.Alive; if (bossCubuk.gameObject.activeSelf != bs) bossCubuk.gameObject.SetActive(bs); if (bs) { string ba = g.Sonsuz ? "SV. " + KariyerKurali.BossSeviye(g.Akin) : g.BossAd; if (bossAd.text != ba) bossAd.text = ba; } if (bs) bossCubuk.Doluluk(g.boss.hp / g.boss.hpMax);

            TouchInput ti = g.touch;
            bool joy = ti.JoyActive && !GameRoot.BotMode;
            if (joyKnob.gameObject.activeSelf != joy) { joyBase.gameObject.SetActive(joy); joyKnob.gameObject.SetActive(joy); }
            bool bh = ti.AimActive && !GameRoot.BotMode; if (bakHalka.gameObject.activeSelf != bh) bakHalka.gameObject.SetActive(bh);
            if (bh) bakHalka.rectTransform.anchoredPosition = ti.AimPos / Mathf.Max(0.01f, canvas.scaleFactor);
            if (!joy && !GameRoot.BotMode && !g.dronGorus.Acik) { if (!joyBase.gameObject.activeSelf) joyBase.gameObject.SetActive(true); joyBase.color = new Color(1f, 1f, 1f, 0.07f); joyBase.rectTransform.anchoredPosition = DugmeDuzeni.Cubuk + new Vector2(Screen.safeArea.xMin, Screen.safeArea.yMin) / Mathf.Max(0.01f, canvas.scaleFactor); }
            if (joy)
            {
                joyBase.color = new Color(1f, 1f, 1f, 0.15f);
                float sf = Mathf.Max(0.01f, canvas.scaleFactor);
                Vector2 o = ti.JoyOrigin / sf;
                Vector2 d = Vector2.ClampMagnitude(ti.JoyPos / sf - o, g.cfg.player.joystickRadiusPt);
                joyBase.rectTransform.anchoredPosition = o;
                joyKnob.rectTransform.anchoredPosition = o + d;
            }
        }
    }
}
