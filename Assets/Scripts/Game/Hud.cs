using UnityEngine;
using UnityEngine.UI;

namespace Alabora
{
    /// <summary>Oyun ici gostergeler ve dokunmatik dugmeler.</summary>
    public class Hud : MonoBehaviour
    {
        GameRoot g;
        Canvas canvas;
        Image vignette, cross, healthFill, energyFill, tiltImg, joyBase, joyKnob;
        Text tiltLabel, enemyText, messageText, ammoText, tiltText, healthText;
        Button swapBtn;
        float flash, messageT, isabetT, yonT, nabiz;
        Image isabet, yon, karart; Vector3 yonYer;
        readonly Image[] oklar = new Image[3]; readonly float[] okA = new float[3], okD = new float[3];
        Text solYazi, sagYazi; Image solAlan, sagAlan, bakHalka;
        Text buyuk, ders, dersAlt; float buyukT, kucukAra; const float BuyukSure = 0.25f;
        int lastAmmo = -1, lastWeapon = -1, lastRemain = -1, lastHp = -1, lastAngle = -1;
        bool lastReload;

        GameObject tam;
        public Vector2 NisanYeri { get { return cross.rectTransform.position; } }
        void OnEnable() { if (tam != null) tam.SetActive(true); }
        void OnDisable() { if (tam != null) tam.SetActive(false); }

        public RectTransform TiltRect { get { return tiltImg.rectTransform; } }
        /// <summary>Ham dokunusla okunan dugmeler (Unity Button degil).</summary>
        public RectTransform[] HamDugmeler { get { return new[] { tiltImg.rectTransform, atesImg.rectTransform, durbunImg.rectTransform, ziplaImg.rectTransform, comelImg.rectTransform }; } }
        bool bakDendi;
        Image hedefZemin, hedefDolgu; float hedefT, hedefOran;
        Text puanText, puanArti; float puanT;
        public void PuanGoster(int p, int carpan) { puanArti.text = "+" + p; puanT = 0.8f; }
        Image bossZemin, bossDolgu; Text bossAd;
        Image ziplaImg, comelImg; Text swapYazi;
        Image atesImg, durbunImg, mermiImg;

        public void Build(GameRoot root, Canvas cv, Transform canvasRoot)
        {
            g = root; canvas = cv;
            Transform p = transform;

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

            Image hb = UIKit.Box("CanZemin", p, new Color(0f, 0f, 0f, 0.6f));
            UIKit.Place(hb.rectTransform, new Vector2(0f, 1f), new Vector2(16f, -14f), new Vector2(190f, 20f));
            healthFill = UIKit.Box("CanDolgu", hb.transform, new Color(0.3f, 0.9f, 0.35f));
            UIKit.Stretch(healthFill.rectTransform);
            healthText = UIKit.LabelAt(p, "100", 16, new Vector2(0f, 1f), new Vector2(212f, -12f), new Vector2(40f, 24f), TextAnchor.MiddleLeft);

            enemyText = UIKit.LabelAt(p, "", 18, new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(158f, 26f));
            puanText = UIKit.LabelAt(p, "", 19, new Vector2(1f, 1f), new Vector2(-72f, -12f), new Vector2(130f, 24f), TextAnchor.MiddleRight); puanText.color = new Color(1f, 0.86f, 0.35f);
            puanArti = UIKit.LabelAt(p, "", 20, new Vector2(0.5f, 0.5f), new Vector2(92f, 6f), new Vector2(110f, 26f), TextAnchor.MiddleLeft); puanArti.color = new Color(1f, 0.86f, 0.35f);
            messageText = UIKit.LabelAt(p, "", 22, new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(520f, 32f));

            bossZemin = UIKit.Box("KaptanCani", p, new Color(0f, 0f, 0f, 0.65f)); UIKit.Place(bossZemin.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -76f), new Vector2(280f, 10f));
            bossDolgu = UIKit.Box("Dolgu", bossZemin.transform, new Color(0.95f, 0.18f, 0.12f)); UIKit.Stretch(bossDolgu.rectTransform); bossAd = UIKit.Label("Ad", bossZemin.transform, "KAPTAN", 13, Color.white); UIKit.Place(bossAd.rectTransform, new Vector2(0f, 0.5f), new Vector2(-62f, 0f), new Vector2(58f, 18f)); bossZemin.gameObject.SetActive(false);
            buyuk = UIKit.LabelAt(p, "", 40, new Vector2(0.5f, 0.5f), new Vector2(0f, 82f), new Vector2(420f, 54f)); buyuk.color = new Color(1f, 0.86f, 0.35f);
            ders = UIKit.LabelAt(p, "", 44, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(560f, 60f)); ders.color = new Color(1f, 0.86f, 0.35f);
            dersAlt = UIKit.LabelAt(p, "", 24, new Vector2(0.5f, 0.5f), new Vector2(0f, 18f), new Vector2(560f, 36f));

            Button pause = UIKit.Btn(p, "II", new Vector2(1f, 1f), new Vector2(-12f, -12f), new Vector2(48f, 48f), g.PauseGame, 22);
            g.touch.blockers.Add((RectTransform)pause.transform);

            // Sag basparmak: ates ve durbun. Ikisi de suruklenince bakar.
            atesImg = Ham(p, "ATEŞ", new Vector2(-34f, 34f), 112f, 26); durbunImg = Ham(p, "DÜRBÜN", new Vector2(-16f, 156f), 84f, 17);
            ziplaImg = Ham(p, "ZIPLA", new Vector2(-110f, 152f), 60f, 15); comelImg = Ham(p, "ÇÖMEL", new Vector2(-176f, 152f), 60f, 15); g.touch.jumpButton = ziplaImg.rectTransform; g.touch.crouchButton = comelImg.rectTransform;
            g.touch.fireButton = atesImg.rectTransform; g.touch.aimButton = durbunImg.rectTransform;

            // EG dugmesi solda: egerken sag el nisan alip ates edebilir. Ham dokunusla okunur (basili tutma + surukleme)
            tiltImg = UIKit.Box("EG", p, Pal.UiButton); UIKit.Yuvarla(tiltImg, true); if (Gercek.Var) UIKit.Resim(tiltImg, "dugme");
            UIKit.Place(tiltImg.rectTransform, Vector2.zero, new Vector2(50f, 128f), new Vector2(104f, 104f));
            tiltLabel = UIKit.Label("Yazi", tiltImg.transform, "EĞ", 34, Color.white);
            UIKit.Stretch(tiltLabel.rectTransform);
            Image eb = UIKit.Box("EnerjiZemin", p, new Color(0f, 0f, 0f, 0.5f));
            UIKit.Place(eb.rectTransform, Vector2.zero, new Vector2(50f, 238f), new Vector2(104f, 10f));
            energyFill = UIKit.Box("EnerjiDolgu", eb.transform, new Color(0.3f, 0.8f, 1f));
            UIKit.Stretch(energyFill.rectTransform);
            tiltText = UIKit.LabelAt(p, "", 14, Vector2.zero, new Vector2(50f, 252f), new Vector2(104f, 18f));

            swapBtn = UIKit.Btn(p, "DEĞİŞTİR", new Vector2(1f, 0f), new Vector2(-158f, 88f), new Vector2(104f, 48f), g.touch.PressSwap, 15); swapYazi = swapBtn.GetComponentInChildren<Text>(); swapBtn.targetGraphic.color = new Color(0f, 0f, 0f, 0.5f);
            g.touch.blockers.Add((RectTransform)swapBtn.transform);
            // Mermi: silahin ustune binmesin diye dugmenin yukarisinda; dokununca doldurur
            Button mermi = UIKit.Btn(p, "", new Vector2(1f, 0f), new Vector2(-158f, 30f), new Vector2(118f, 52f), () => g.player.Yenile(), 18); mermiImg = (Image)mermi.targetGraphic;
            mermi.targetGraphic.color = new Color(0f, 0f, 0f, 0.45f); ammoText = mermi.GetComponentInChildren<Text>();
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
        }

        static Image Ham(Transform p, string ad, Vector2 yer, float boy, int punto)
        {
            Image i = UIKit.Box(ad, p, Pal.UiButton); UIKit.Yuvarla(i, true); if (Gercek.Var) UIKit.Resim(i, "dugme"); UIKit.Place(i.rectTransform, new Vector2(1f, 0f), yer, new Vector2(boy, boy));
            UIKit.Stretch(UIKit.Label("Yazi", i.transform, ad, punto, Color.white).rectTransform); return i;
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
            if (!GameRoot.BotMode && g.levelIndex == 0 && !bakDendi && pl.sonBakis > 12f && !g.Ders && messageT <= 0f) { Message("Sağ tarafı kaydırarak bakabilir ve nişan alabilirsin", 3f); bakDendi = true; }
        }

        static void Goster(Image a, Text y, bool v, string s, float udt)
        {
            Color c = a.color; c.a = Mathf.MoveTowards(c.a, v ? 0.10f : 0f, udt * 0.4f); a.color = c;
            Color t = y.color; t.a = c.a * 10f; y.color = t; string m = c.a > 0f ? s : ""; if (y.text != m) y.text = m;
        }

        public void Message(string s, float seconds) { messageText.text = s; messageT = seconds; }
        public void Buyuk(string s, float sure, bool kucuk = false)
        {
            if (kucuk && (buyukT > 0f || kucukAra > 0f)) return;   // nisanin ustunu surekli yazi kaplamasin
            if (kucuk) kucukAra = 4f;
            buyuk.resizeTextMaxSize = kucuk ? 24 : 40; buyuk.text = s; buyukT = sure + BuyukSure;
        }
        /// <summary>Buyuk dalga: vuracagi yon oyuncunun bakisina gore yazilir.</summary>
        public void DalgaUyari(float yon) { float a = Mathf.DeltaAngle(g.player.yaw, yon > 0f ? 90f : -90f); Buyuk(Mathf.Abs(Mathf.Abs(a) - 90f) > 55f ? "DALGA GELİYOR" : (a > 0f ? "DALGA  >>>" : "<<<  DALGA"), 1.7f); }
        public void DamageFlash() { flash = 1f; }
        public void Isabet(bool kill) { isabetT = kill ? 0.32f : 0.14f; if (isabet != null) isabet.color = kill ? new Color(1f, 0.2f, 0.12f) : Color.white; }
        /// <summary>Vurulan dusmanin kalan cani, nisanin hemen altinda kisa sure gorunur.</summary>
        public void HedefCan(float oran) { hedefOran = Mathf.Clamp01(oran); hedefT = 1.1f; }
        public void DamageFrom(Vector3 p) { yonT = 1.1f; yonYer = p; }

        public void OnShown(bool visible)
        {
            if (!visible && buyuk != null) { buyukT = 0f; buyuk.text = ders.text = dersAlt.text = ""; karart.color = new Color(0f, 0f, 0f, 0f); flash = 0f; }
            if (!visible && bakHalka != null) bakHalka.gameObject.SetActive(false);
            if (!visible && joyBase != null) { joyBase.gameObject.SetActive(false); joyKnob.gameObject.SetActive(false); }
            lastAmmo = lastWeapon = lastRemain = lastHp = lastAngle = -1;
        }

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
            if (ders.text != b1) { ders.text = b1; dersAlt.text = b2; }
            if (bas) { goster = true; messageT = Mathf.Max(messageT, 0.31f); if (messageText.text != "") messageText.text = ""; }
            nabiz = goster ? nabiz + udt : 0f;
            float k = goster ? 1f + (bas ? 0.2f : 0.09f) * Mathf.Sin(nabiz * 7f) : 1f; tiltImg.rectTransform.localScale = new Vector3(k, k, 1f);
            if (goster && messageT < 0.3f) Message("EĞ'ye basılı tut, telefonu yatır: düşmanı denize dök", 1f);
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
                bool a = okD[i] < 900f; if (oklar[i].gameObject.activeSelf != a) oklar[i].gameObject.SetActive(a);
                if (!a) continue;
                oklar[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, -okA[i]);
                oklar[i].color = new Color(1f, 0.62f, 0.15f, Mathf.Lerp(0.75f, 0.25f, Mathf.Sqrt(okD[i]) / 25f));
            }
        }

        public void Refresh()
        {
            PlayerController pl = g.player;
            float udt = Time.unscaledDeltaTime;

            if (flash > 0f) flash = Mathf.Max(0f, flash - udt * 2f);
            if (isabet != null)
            {
                isabetT -= udt; bool a = isabetT > 0f; if (isabet.gameObject.activeSelf != a) isabet.gameObject.SetActive(a);
                yonT -= udt; a = yonT > 0f; if (yon.gameObject.activeSelf != a) yon.gameObject.SetActive(a);
                if (a)
                {
                    Vector3 d = yonYer - pl.transform.position; yon.color = new Color(1f, 0.15f, 0.1f, Mathf.Clamp01(yonT) * 0.85f);
                    yon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, pl.yaw - Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                }
            }
            kucukAra -= udt; hedefT -= udt; bool hc = hedefT > 0f; if (hedefZemin.gameObject.activeSelf != hc) hedefZemin.gameObject.SetActive(hc);
            if (hc) hedefDolgu.rectTransform.anchorMax = new Vector2(hedefOran, 1f);
            Ogret(udt); Oklar(pl); ElOgret(pl, udt);
            if (buyukT > 0f)
            {
                buyukT -= udt; if (buyukT <= 0f) buyuk.text = "";
                Color bc = buyuk.color; bc.a = Mathf.Clamp01(buyukT / BuyukSure); buyuk.color = bc;
            }
            float oran = pl.health.Ratio, kan = CanGosterge.Kan(oran); int kd = CanGosterge.Kademe(oran);
            if (kan > 0f) kan += 0.12f * Mathf.Sin(Time.realtimeSinceStartup * 6f);   // nabiz
            healthFill.color = kd == 0 ? new Color(0.3f, 0.9f, 0.35f) : (kd == 1 ? new Color(1f, 0.58f, 0.12f) : new Color(1f, 0.16f, 0.12f));
            vignette.color = new Color(0.8f, 0f, 0f, Mathf.Clamp01(Gercek.Var ? flash * 0.75f + kan : flash * 0.4f + kan * 0.3f));

            healthFill.rectTransform.anchorMax = new Vector2(pl.health.Ratio, 1f);
            int hp = Mathf.CeilToInt(pl.health.Hp);
            if (hp != lastHp) { lastHp = hp; healthText.text = hp.ToString(); }

            energyFill.rectTransform.anchorMax = new Vector2(g.world.energy.Value, 1f);
            tiltLabel.color = Color.white;
            tiltImg.color = g.world.tilt.Active ? Color.white : (g.world.energy.Value > 0.05f ? Pal.UiButton : Pal.UiDim);
            bool ates = g.touch.Fire && !GameRoot.BotMode, nis = g.touch.Aim;
            Color ac = ates ? new Color(1f, 0.45f, 0.2f, 1f) : Pal.UiButton; ac.a = ates ? 1f : 0.92f; atesImg.color = ac;
            durbunImg.color = nis ? new Color(0.25f, 0.6f, 0.85f, 0.95f) : new Color(0.44f, 0.52f, 0.60f, 0.9f);
            comelImg.color = pl.Comelik ? new Color(0.25f, 0.6f, 0.85f, 0.95f) : new Color(0.44f, 0.52f, 0.60f, 0.9f); ziplaImg.color = pl.Havada ? new Color(0.25f, 0.6f, 0.85f, 0.95f) : new Color(0.44f, 0.52f, 0.60f, 0.9f);
            if (durbunImg.gameObject.activeSelf != (pl.current != 1)) durbunImg.gameObject.SetActive(pl.current != 1);
            int ang = Mathf.RoundToInt(g.world.tilt.Angle);
            if (ang != lastAngle) { lastAngle = ang; tiltText.text = ang > 0 ? "EĞİM " + ang + "°" : ""; }

            float cb = nis && pl.current != 1 ? 8f : 6f; if (cross.rectTransform.sizeDelta.x != cb) cross.rectTransform.sizeDelta = new Vector2(cb, cb);
            cross.color = pl.OnTarget || (nis && pl.current != 1) ? (Gercek.Var ? new Color(1f, 0.12f, 0.08f) : Pal.Warn) : new Color(1f, 1f, 1f, 0.8f);

            WeaponModel w = pl.Weapon;
            if (w.Ammo != lastAmmo || pl.current != lastWeapon || w.Reloading != lastReload)
            {
                lastAmmo = w.Ammo; lastWeapon = pl.current; lastReload = w.Reloading;
                swapYazi.text = "DEĞİŞTİR\n" + g.cfg.weapons[pl.donanim.Sonraki(pl.current)].name; ammoText.text = w.cfg.name + "  " + w.Ammo + "/" + w.cfg.magazine + "\n" + (w.Reloading ? "DOLUYOR" : (w.Ammo < w.cfg.magazine ? "DOLDUR" : "DOLU"));
                bool az = !w.Reloading && w.Ammo * 4 <= w.cfg.magazine; mermiImg.color = az ? Pal.UiButton : new Color(0f, 0f, 0f, 0.5f);
            }
            if (swapBtn.gameObject.activeSelf != pl.hasShotgun) swapBtn.gameObject.SetActive(pl.hasShotgun);

            string hy = g.director != null && g.level != null ? g.HedefYazi() : ""; if (enemyText.text != hy) enemyText.text = hy;
            string py = g.puan.Toplam.ToString() + (g.puan.Carpan > 1 ? "  x" + g.puan.Carpan : ""); if (puanText.text != py) puanText.text = py;
            if (puanT > 0f) { puanT -= udt; if (puanT <= 0f) puanArti.text = ""; }
            bool bs = g.boss != null && g.boss.Alive; if (bossZemin.gameObject.activeSelf != bs) bossZemin.gameObject.SetActive(bs); if (bs) bossDolgu.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(g.boss.hp / g.boss.cfg.hp), 1f);
            if (messageT > 0f) { messageT -= udt; if (messageT <= 0f) messageText.text = ""; }

            TouchInput ti = g.touch;
            bool joy = ti.JoyActive && !GameRoot.BotMode;
            if (joyBase.gameObject.activeSelf != joy) { joyBase.gameObject.SetActive(joy); joyKnob.gameObject.SetActive(joy); }
            bool bh = ti.AimActive && !GameRoot.BotMode; if (bakHalka.gameObject.activeSelf != bh) bakHalka.gameObject.SetActive(bh);
            if (bh) bakHalka.rectTransform.anchoredPosition = ti.AimPos / Mathf.Max(0.01f, canvas.scaleFactor);
            if (joy)
            {
                float sf = Mathf.Max(0.01f, canvas.scaleFactor);
                Vector2 o = ti.JoyOrigin / sf;
                Vector2 d = Vector2.ClampMagnitude(ti.JoyPos / sf - o, g.cfg.player.joystickRadiusPt);
                joyBase.rectTransform.anchoredPosition = o;
                joyKnob.rectTransform.anchoredPosition = o + d;
            }
        }
    }
}
