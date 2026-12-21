using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Alabora.Tests
{
    class ScriptedInput : IGameInput
    {
        public Vector2 move, drag;
        public bool tilt;
        public Vector2 Move { get { return move; } }
        public Vector2 ConsumeLook() { return Vector2.zero; }
        public bool TiltHeld { get { return tilt; } }
        public bool UseSensor { get { return false; } }
        public Vector3 DeviceGravity { get { return Vector3.down; } }
        public Vector2 TiltDrag { get { return drag; } }
        public bool ConsumeSwap() { return false; }
    }

    /// <summary>Gercek Unity fizigi, NavMesh ve arayuz uzerinde calisan testler.</summary>
    public class PlayTests
    {
        const string OutDir = "TestSonuclari";
        GameRoot g;
        MemoryStore store;

        IEnumerator Boot(bool bot, float speed)
        {
            if (GameRoot.I != null) Object.Destroy(GameRoot.I.gameObject);
            yield return null;
            GameRoot.BotMode = bot;
            GameRoot.SpeedMul = speed;
            store = new MemoryStore();
            GameRoot.StoreOverride = store;
            g = new GameObject("GameRoot").AddComponent<GameRoot>();
            yield return null;
            if (!Directory.Exists(OutDir)) Directory.CreateDirectory(OutDir);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (g != null) Object.Destroy(g.gameObject);
            GameRoot.BotMode = false; GameRoot.SpeedMul = 1f; GameRoot.StoreOverride = null;
            yield return null;
        }

        IEnumerator WaitReal(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        // ---------- Bot: her bolum 10 kez ----------

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_HerBolumu10KezOynar_Takilmaz()
        {
            yield return Boot(true, 4f);
            StringBuilder sb = new StringBuilder("bolum;tur;sonuc;oyun_suresi_sn\n");
            int n = g.cfg.levels.Length;
            for (int lv = 0; lv < n; lv++)
            {
                for (int run = 0; run < 10; run++)
                {
                    g.Play(lv);
                    Assert.AreEqual(ScreenId.Game, g.flow.Current);
                    float t0 = Time.realtimeSinceStartup;
                    while (g.flow.Current == ScreenId.Game)
                    {
                        if (g.levelTime > 900f || Time.realtimeSinceStartup - t0 > 400f)
                            Assert.Fail("Takildi: bolum " + (lv + 1) + " tur " + (run + 1) + " sure " + g.levelTime);
                        yield return null;
                    }
                    bool win = g.flow.Current == ScreenId.Win;
                    Assert.IsTrue(win || g.flow.Current == ScreenId.Lose);
                    sb.Append(lv + 1).Append(';').Append(run + 1).Append(';').Append(win ? "kazandi" : "kaybetti")
                      .Append(';').Append(g.levelTime.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
                    g.ToMenu();
                    yield return null;
                }
            }
            File.WriteAllText(Path.Combine(OutDir, "bot.csv"), sb.ToString());
            Assert.AreEqual(n * 10, g.wins + g.losses);
        }

        // ---------- Egim ve kayma (gercek fizik) ----------

        IEnumerator FirstEnemy()
        {
            float end = Time.realtimeSinceStartup + 15f;
            while (g.enemies.Count == 0 && Time.realtimeSinceStartup < end) yield return null;
            Assert.Greater(g.enemies.Count, 0, "dusman dogmadi");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Egim_KosucuKayarDenizeDuser_OyuncuVeGeometriSabit()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput();
            g.input = inp;
            g.Play(0);
            yield return FirstEnemy();
            Enemy e = g.enemies[0];
            Vector3 playerBefore = g.player.transform.position;
            inp.tilt = true; inp.drag = new Vector2(18f, 0f);
            yield return WaitReal(1f);
            Assert.AreEqual(0.5f * 1f, Time.timeScale, 0.01f, "EG basiliyken zaman yari hiz");
            Assert.AreEqual(18f, Vector3.Angle(Vector3.down, Physics.gravity), 0.5f, "yercekimi 18 derece yatmali");
            Assert.AreEqual(Quaternion.identity, g.level.root.transform.rotation, "geometri donmemeli");
            Assert.IsTrue(e.Sliding || !e.Alive, "kosucu 8 derecede kaymali");
            float end = Time.realtimeSinceStartup + 3.5f;
            while (g.director.Killed == 0 && Time.realtimeSinceStartup < end) yield return null;
            Assert.Greater(g.director.Killed, 0, "kosucu denize dusmeli");
            Vector3 d = g.player.transform.position - playerBefore; d.y = 0f;
            Assert.Less(d.magnitude, 0.05f, "oyuncu kaymaz");
            inp.tilt = false;
            yield return WaitReal(0.6f);
            Assert.AreEqual(1f, Time.timeScale, 0.01f);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.down, Physics.gravity), 0.5f);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Egim_BitinceDusmanNavMesheDoner()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput();
            g.input = inp;
            g.Play(0);
            yield return FirstEnemy();
            Enemy e = g.enemies[0];
            inp.tilt = true; inp.drag = new Vector2(0f, -18f);   // guverte boyunca: dusmez
            yield return WaitReal(0.9f);
            Assert.IsTrue(e.Sliding, "kayma baslamali");
            inp.tilt = false;
            float end = Time.realtimeSinceStartup + 5f;
            while (e.Alive && e.Sliding && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsTrue(e.Alive, "guvertede kaldi, olmemeli");
            Assert.IsFalse(e.Sliding, "egim bitince NavMesh'e donmeli");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Enerji_4SaniyedeBiter_EgimKendiligindenBiter()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput();
            g.input = inp;
            g.Play(0);
            yield return null;
            inp.tilt = true; inp.drag = new Vector2(0f, 18f);
            yield return WaitReal(3.5f);
            Assert.IsTrue(g.world.tilt.Active);
            yield return WaitReal(1.2f);
            Assert.IsFalse(g.world.tilt.Active, "4 sn sonra enerji biter");
            Assert.Less(g.world.tilt.Angle, 1f);
        }

        // ---------- Gecisler, duraklatma, kayit ----------

        [UnityTest, Timeout(120000)]
        public IEnumerator Gecisler_Duraklatma_Kayit()
        {
            yield return Boot(false, 1f);
            Assert.AreEqual(ScreenId.MainMenu, g.flow.Current);
            g.OpenLevelSelect(); yield return null;
            Assert.AreEqual(ScreenId.LevelSelect, g.flow.Current);
            g.Play(0); yield return null;
            Assert.AreEqual(ScreenId.Game, g.flow.Current);
            Assert.Greater(Time.timeScale, 0f);

            g.SendMessage("OnApplicationPause", true);        // arama gelince
            yield return null;
            Assert.AreEqual(ScreenId.Pause, g.flow.Current);
            Assert.AreEqual(0f, Time.timeScale, 1e-4f);
            g.OpenSettings(); yield return null;
            Assert.AreEqual(ScreenId.Settings, g.flow.Current);
            g.Back(); yield return null;
            Assert.AreEqual(ScreenId.Pause, g.flow.Current);
            g.Resume(); yield return null;
            Assert.AreEqual(ScreenId.Game, g.flow.Current);

            g.player.Damage(1000f); yield return null; yield return null;
            Assert.AreEqual(ScreenId.Lose, g.flow.Current);
            g.Restart(); yield return null;                   // olunce bolum bastan
            Assert.AreEqual(ScreenId.Game, g.flow.Current);
            Assert.AreEqual(100f, g.player.health.Hp, 0.01f);
            Assert.AreEqual(0, g.director.Killed);

            g.ForceWin(); yield return null;
            Assert.AreEqual(ScreenId.Win, g.flow.Current);
            Assert.AreEqual(2, SaveData.Load(store, g.cfg.levels.Length).unlocked, "ilerleme saklanmali");
            g.NextLevel(); yield return null;
            Assert.AreEqual(ScreenId.Game, g.flow.Current);
            Assert.AreEqual(1, g.levelIndex);
            g.PauseGame(); g.ToMenu(); yield return null;
            Assert.AreEqual(ScreenId.MainMenu, g.flow.Current);
            Assert.AreEqual(0, g.enemies.Count);
        }

        // ---------- Ekranlar: tasma, ust uste binme, 44 pt, goruntu ----------

        [UnityTest, Timeout(120000)]
        public IEnumerator Ekranlar_TasmaVeUstUsteBinmeYok_GoruntuAlinir()
        {
            yield return Boot(false, 1f);
            yield return Shot(ScreenId.MainMenu);
            g.OpenLevelSelect(); yield return Shot(ScreenId.LevelSelect);
            g.ToMenu(); g.OpenSettings(); yield return Shot(ScreenId.Settings);
            g.Back(); g.Play(3); yield return Shot(ScreenId.Game);
            g.PauseGame(); yield return Shot(ScreenId.Pause);
            g.Resume(); g.ForceWin(); yield return Shot(ScreenId.Win);
            g.Restart(); g.ForceLose(); yield return Shot(ScreenId.Lose);
        }

        IEnumerator Shot(ScreenId id)
        {
            yield return null; yield return null;
            Assert.AreEqual(id, g.flow.Current);
            Canvas.ForceUpdateCanvases();
            CheckLayout(id);
            ScreenCapture.CaptureScreenshot(Path.Combine(OutDir, "ekran_" + id + ".png"));
            yield return null; yield return null;
        }

        static Rect ScreenRect(RectTransform r)
        {
            Vector3[] c = new Vector3[4];
            r.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        void CheckLayout(ScreenId id)
        {
            GameObject panel = g.ui.panels[id];
            float sf = g.ui.canvas.scaleFactor;
            Rect screen = new Rect(-1f, -1f, Screen.width + 2f, Screen.height + 2f);
            List<RectTransform> touch = new List<RectTransform>();
            foreach (Button b in panel.GetComponentsInChildren<Button>(false)) touch.Add((RectTransform)b.transform);
            if (id == ScreenId.Game) touch.Add(g.ui.hud.TiltRect);
            foreach (Slider s in panel.GetComponentsInChildren<Slider>(false)) touch.Add((RectTransform)s.transform);
            Assert.Greater(touch.Count, 0);

            for (int i = 0; i < touch.Count; i++)
            {
                Rect a = ScreenRect(touch[i]);
                string name = id + "/" + touch[i].name;
                Assert.IsTrue(a.xMin >= screen.xMin && a.yMin >= screen.yMin && a.xMax <= screen.xMax && a.yMax <= screen.yMax, "ekrandan tasiyor: " + name);
                Assert.IsTrue(a.width / sf >= 43.5f && a.height / sf >= 43.5f, "44 pt'den kucuk: " + name);
                for (int k = i + 1; k < touch.Count; k++)
                    Assert.IsFalse(a.Overlaps(ScreenRect(touch[k])), "ust uste: " + name + " / " + touch[k].name);
            }
            foreach (Text t in panel.GetComponentsInChildren<Text>(false))
            {
                Rect a = ScreenRect(t.rectTransform);
                Assert.IsTrue(a.xMin >= screen.xMin && a.yMin >= screen.yMin && a.xMax <= screen.xMax && a.yMax <= screen.yMax,
                              "yazi ekrandan tasiyor: " + id + "/" + t.text);
            }
        }
    }
}
