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

        void Finish(string problem)
        {
            bool ok = problem == null && firstError == null;
            Debug.Log("[SMOKE] " + (ok ? "GECTI" : "KALDI: " + problem + " | " + firstError));
            Application.Quit(ok ? 0 : 1);
        }
    }
}
