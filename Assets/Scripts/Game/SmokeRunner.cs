using System;
using System.Collections;
using UnityEngine;

namespace Alabora
{
    /// <summary>
    /// Paketlenmis oyunun kendini denemesi: "-smoke" argumaniyla acilinca OYNA dugmesine basar, botla bolumleri oynar.
    /// Hata ya da takilma varsa cikis kodu 1. Normal acilista hicbir sey yapmaz.
    /// </summary>
    public class SmokeRunner : MonoBehaviour
    {
        string firstError;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            if (Application.isEditor || Application.isMobilePlatform) return;
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-smoke") < 0) return;
            Application.runInBackground = true;   // sanal ekranda pencere odagi yok
            GameRoot.CizimKapali = true;
            GameRoot.BotMode = true; GameRoot.SpeedMul = 3f; GameRoot.StoreOverride = new MemoryStore();
            GameObject go = new GameObject("Smoke");
            DontDestroyOnLoad(go);
            go.AddComponent<SmokeRunner>();
        }

        void Awake()
        {
            Application.logMessageReceived += (msg, stack, type) =>
            {
                if (firstError == null && (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)) firstError = msg + "\n" + stack;
            };
        }

        IEnumerator Start()
        {
            yield return null; yield return null;
            GameRoot g = GameRoot.I;
            if (g == null) { Finish("GameRoot yok"); yield break; }
            Debug.Log("[SMOKE] basladi");
            yield return Olc(g);
            for (int lv = 0; lv < g.cfg.levels.Length; lv++)
            {
                if (lv == 0) g.PlayLatest(); else g.Play(lv);
                yield return null;
                if (g.flow.Current != ScreenId.Game) { Finish("bolum " + (lv + 1) + " acilmadi"); yield break; }
                float t0 = Time.realtimeSinceStartup; int kare = 0;
                g.cam.enabled = true;
                while (g.flow.Current == ScreenId.Game)
                {
                    if (++kare == 12) g.cam.enabled = false;   // ilk kareler cizilir, kalani hizli gecer
                    if (firstError != null) { Finish("hata"); yield break; }
                    if (Time.realtimeSinceStartup - t0 > 240f) { Finish("bolum " + (lv + 1) + " takildi"); yield break; }
                    yield return null;
                }
                Debug.Log("[SMOKE] bolum " + (lv + 1) + " -> " + g.flow.Current + " sure " + g.levelTime.ToString("0") + " denize " + g.fellCount);
                g.ToMenu();
                yield return null;
            }
            Finish(null);
        }

        /// <summary>Her malzemeyi tek basina cizdirip suresini yazar: takilan ya da agir parca hemen gorunur.</summary>
        IEnumerator Olc(GameRoot g)
        {
            g.Play(0); yield return null; g.player.gun.SetVisible(true);
            for (int i = 0; i < 200 && g.enemies.Count == 0; i++) yield return null;
            Renderer[] hepsi = FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            System.Collections.Generic.List<string> adlar = new System.Collections.Generic.List<string>(); bool[] eski = new bool[hepsi.Length];
            for (int i = 0; i < hepsi.Length; i++)
            {
                eski[i] = hepsi[i].enabled; hepsi[i].enabled = false;
                string ad = hepsi[i].sharedMaterial != null ? hepsi[i].sharedMaterial.name : "yok"; if (!adlar.Contains(ad)) adlar.Add(ad);
            }
            g.cam.enabled = true;
            float t = Time.realtimeSinceStartup; yield return null; yield return null; yield return null;
            Debug.Log("[SMOKE] cizim bos " + ((Time.realtimeSinceStartup - t) * 333f).ToString("0") + " ms");
            foreach (string ad in adlar)
            {
                Debug.Log("[SMOKE] cizim deneniyor " + ad);
                for (int i = 0; i < hepsi.Length; i++) if (hepsi[i] != null && hepsi[i].sharedMaterial != null && hepsi[i].sharedMaterial.name == ad) hepsi[i].enabled = true;
                yield return null; t = Time.realtimeSinceStartup; yield return null; yield return null; yield return null;
                Debug.Log("[SMOKE] cizim " + ad + " " + ((Time.realtimeSinceStartup - t) * 333f).ToString("0") + " ms");
                for (int i = 0; i < hepsi.Length; i++) if (hepsi[i] != null) hepsi[i].enabled = false;
            }
            for (int i = 0; i < hepsi.Length; i++) if (hepsi[i] != null) hepsi[i].enabled = eski[i];
            g.PauseGame(); g.ToMenu(); yield return null;
        }

        void Finish(string problem)
        {
            bool ok = problem == null && firstError == null;
            Debug.Log("[SMOKE] " + (ok ? "GECTI" : "KALDI: " + problem + " | " + firstError));
            Application.Quit(ok ? 0 : 1);
        }
    }
}
