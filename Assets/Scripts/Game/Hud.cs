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
        float flash, messageT;
        int lastAmmo = -1, lastWeapon = -1, lastRemain = -1, lastHp = -1, lastAngle = -1;
        bool lastReload;

        public RectTransform TiltRect { get { return tiltImg.rectTransform; } }

        public void Build(GameRoot root, Canvas cv, Transform canvasRoot)
        {
            g = root; canvas = cv;
            Transform p = transform;

            vignette = UIKit.Box("Hasar", p, new Color(0.8f, 0f, 0f, 0f));
            UIKit.Stretch(vignette.rectTransform);

            cross = UIKit.Box("Nisan", p, Color.white);
            UIKit.Place(cross.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(6f, 6f)); UIKit.Yuvarla(cross, true);

            Image hb = UIKit.Box("CanZemin", p, new Color(0f, 0f, 0f, 0.5f));
            UIKit.Place(hb.rectTransform, new Vector2(0f, 1f), new Vector2(16f, -16f), new Vector2(170f, 16f));
            healthFill = UIKit.Box("CanDolgu", hb.transform, new Color(0.3f, 0.9f, 0.35f));
            UIKit.Stretch(healthFill.rectTransform);
            healthText = UIKit.LabelAt(p, "100", 16, new Vector2(0f, 1f), new Vector2(194f, -12f), new Vector2(60f, 24f), TextAnchor.MiddleLeft);

            enemyText = UIKit.LabelAt(p, "", 18, new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(150f, 26f));
            messageText = UIKit.LabelAt(p, "", 22, new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(380f, 32f));

            Button pause = UIKit.Btn(p, "II", new Vector2(1f, 1f), new Vector2(-12f, -12f), new Vector2(48f, 48f), g.PauseGame, 22);
            g.touch.blockers.Add((RectTransform)pause.transform);

            // EG dugmesi: ham dokunusla okunur (basili tutma + surukleme)
            tiltImg = UIKit.Box("EG", p, Pal.UiButton); UIKit.Yuvarla(tiltImg, true);
            UIKit.Place(tiltImg.rectTransform, new Vector2(1f, 0f), new Vector2(-20f, 20f), new Vector2(100f, 100f));
            tiltLabel = UIKit.Label("Yazi", tiltImg.transform, "EĞ", 34, Color.white);
            UIKit.Stretch(tiltLabel.rectTransform);
            Image eb = UIKit.Box("EnerjiZemin", p, new Color(0f, 0f, 0f, 0.5f));
            UIKit.Place(eb.rectTransform, new Vector2(1f, 0f), new Vector2(-20f, 126f), new Vector2(100f, 10f));
            energyFill = UIKit.Box("EnerjiDolgu", eb.transform, new Color(0.3f, 0.8f, 1f));
            UIKit.Stretch(energyFill.rectTransform);
            tiltText = UIKit.LabelAt(p, "", 14, new Vector2(1f, 0f), new Vector2(-20f, 140f), new Vector2(100f, 18f));

            swapBtn = UIKit.Btn(p, "DEĞİŞTİR", new Vector2(1f, 0f), new Vector2(-134f, 20f), new Vector2(96f, 52f), g.touch.PressSwap, 16);
            g.touch.blockers.Add((RectTransform)swapBtn.transform);
            Image ab = UIKit.Box("MermiZemin", p, new Color(0f, 0f, 0f, 0.45f));
            UIKit.Yuvarla(ab);
            UIKit.Place(ab.rectTransform, new Vector2(1f, 0f), new Vector2(-134f, 76f), new Vector2(96f, 40f));
            ammoText = UIKit.LabelAt(p, "", 16, new Vector2(1f, 0f), new Vector2(-134f, 76f), new Vector2(96f, 40f));

            // Joystick gorseli tuvalin kokune baglanir (ekran pikselinden cevrilir)
            joyBase = UIKit.Box("JoystickTaban", canvasRoot, new Color(1f, 1f, 1f, 0.15f));
            UIKit.Yuvarla(joyBase, true);
            UIKit.Place(joyBase.rectTransform, Vector2.zero, Vector2.zero, new Vector2(120f, 120f));
            joyBase.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            joyKnob = UIKit.Box("JoystickTopuz", canvasRoot, new Color(1f, 1f, 1f, 0.45f));
            UIKit.Yuvarla(joyKnob, true);
            UIKit.Place(joyKnob.rectTransform, Vector2.zero, Vector2.zero, new Vector2(52f, 52f));
            joyKnob.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            joyBase.gameObject.SetActive(false); joyKnob.gameObject.SetActive(false);

            g.touch.tiltButton = tiltImg.rectTransform;
        }

        public void Message(string s, float seconds) { messageText.text = s; messageT = seconds; }
        public void DamageFlash() { flash = 1f; }

        public void OnShown(bool visible)
        {
            if (!visible && joyBase != null) { joyBase.gameObject.SetActive(false); joyKnob.gameObject.SetActive(false); }
            lastAmmo = lastWeapon = lastRemain = lastHp = lastAngle = -1;
        }

        public void Refresh()
        {
            PlayerController pl = g.player;
            float udt = Time.unscaledDeltaTime;

            if (flash > 0f) flash = Mathf.Max(0f, flash - udt * 2f);
            float low = 1f - pl.health.Ratio;
            vignette.color = new Color(0.8f, 0f, 0f, Mathf.Clamp01(flash * 0.4f + low * low * 0.25f));

            healthFill.rectTransform.anchorMax = new Vector2(pl.health.Ratio, 1f);
            int hp = Mathf.CeilToInt(pl.health.Hp);
            if (hp != lastHp) { lastHp = hp; healthText.text = hp.ToString(); }

            energyFill.rectTransform.anchorMax = new Vector2(g.world.energy.Value, 1f);
            tiltLabel.color = g.world.tilt.Active ? Pal.Gun : Color.white;
            tiltImg.color = g.world.tilt.Active ? Color.white : (g.world.energy.Value > 0.05f ? Pal.UiButton : Pal.UiDim);
            int ang = Mathf.RoundToInt(g.world.tilt.Angle);
            if (ang != lastAngle) { lastAngle = ang; tiltText.text = ang > 0 ? "EĞİM " + ang + "°" : ""; }

            cross.color = pl.OnTarget ? (Gercek.Var ? new Color(1f, 0.12f, 0.08f) : Pal.Warn) : new Color(1f, 1f, 1f, 0.8f);

            WeaponModel w = pl.Weapon;
            if (w.Ammo != lastAmmo || pl.current != lastWeapon || w.Reloading != lastReload)
            {
                lastAmmo = w.Ammo; lastWeapon = pl.current; lastReload = w.Reloading;
                ammoText.text = w.cfg.name + "\n" + (w.Reloading ? "DOLUYOR" : w.Ammo + " / " + w.cfg.magazine);
            }
            if (swapBtn.gameObject.activeSelf != pl.hasShotgun) swapBtn.gameObject.SetActive(pl.hasShotgun);

            int remain = g.director != null ? g.director.Remaining : 0;
            if (remain != lastRemain)
            {
                lastRemain = remain;
                enemyText.text = g.director != null && g.director.WaveCount > 1
                    ? "Dalga " + Mathf.Min(g.director.WaveIndex + 1, g.director.WaveCount) + "/" + g.director.WaveCount + "  Düşman: " + remain
                    : "Düşman: " + remain;
            }

            if (messageT > 0f) { messageT -= udt; if (messageT <= 0f) messageText.text = ""; }

            TouchInput ti = g.touch;
            bool joy = ti.JoyActive && !GameRoot.BotMode;
            if (joyBase.gameObject.activeSelf != joy) { joyBase.gameObject.SetActive(joy); joyKnob.gameObject.SetActive(joy); }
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
