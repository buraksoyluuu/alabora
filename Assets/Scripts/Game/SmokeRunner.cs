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
            if (Application.isEditor) return;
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
            if (Application.isMobilePlatform) yield return Olc(g, 0);   // masaustu sunucusunda ekran karti yok: orada yalniz kurallar denenir
            for (int lv = 0; lv < g.cfg.levels.Length; lv++)
            {
                if (lv == 6 && Application.isMobilePlatform) GercekDunya.Tut = true;
                if ((lv == 6 || lv == 12) && Application.isMobilePlatform) yield return Olc(g, lv);   // adanin parcalari da tek tek olculur
                if (lv == 0) g.PlayLatest(); else g.Play(lv);
                yield return null;
                if (g.flow.Current != ScreenId.Game) { Finish("bolum " + (lv + 1) + " acilmadi"); yield break; }
                float t0 = Time.realtimeSinceStartup; int kare = 0;
                g.cam.enabled = Application.isMobilePlatform;
                while (g.flow.Current == ScreenId.Game)
                {
                    if (++kare <= 12) t0 = Time.realtimeSinceStartup;   // yazilimla cizen emulator dokulari dakikalarca acar: sure ilk cizimlerden sonra baslar
                    if (kare == 12) g.cam.enabled = false;   // ilk kareler cizilir, kalani hizli gecer
                    if (firstError != null) { Finish("hata"); yield break; }
                    if (Time.realtimeSinceStartup - t0 > 240f) { Finish("bolum " + (lv + 1) + " takildi " + Durum(g)); yield break; }
                    yield return null;
                }
                Debug.Log("[SMOKE] bolum " + (lv + 1) + " -> " + g.flow.Current + " sure " + g.levelTime.ToString("0") + " denize " + g.fellCount);
                g.ToMenu();
                yield return null;
            }
            // Ozel oyun: her moddan bir erken, bir ileri bolum
            for (int m = 0; m < OzelKurali.Adet; m++) for (int k = 0; k < 2; k++)
                {
                    g.Play(OzelKurali.No(m, k == 0 ? 1 : 12)); yield return null; if (g.flow.Current != ScreenId.Game) { Finish("ozel " + m + " acilmadi"); yield break; }
                    float t0 = Time.realtimeSinceStartup; int kare = 0; while (g.flow.Current == ScreenId.Game) { if (++kare <= 12) t0 = Time.realtimeSinceStartup; if (firstError != null) { Finish("hata"); yield break; } if (Time.realtimeSinceStartup - t0 > 240f) { Finish("ozel " + m + " takildi " + Durum(g)); yield break; } yield return null; }
                    Debug.Log("[SMOKE] ozel " + (m + 1) + " -> " + g.flow.Current + " sure " + g.levelTime.ToString("0")); g.ToMenu(); yield return null;
                }
            Finish(null);
        }

        /// <summary>Her malzemeyi tek basina cizdirip suresini yazar: takilan ya da agir parca hemen gorunur.</summary>
        IEnumerator Olc(GameRoot g, int bolum)
        {
            float acilis = Time.realtimeSinceStartup; g.Play(bolum); yield return null; g.player.gun.SetVisible(true);
            for (int i = 0; i < 200 && g.enemies.Count == 0; i++) yield return null;
            Renderer[] hepsi = FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            System.Collections.Generic.List<string> adlar = new System.Collections.Generic.List<string>(); bool[] eski = new bool[hepsi.Length];
            for (int i = 0; i < hepsi.Length; i++)
            {
                eski[i] = hepsi[i].enabled; hepsi[i].enabled = false;
                string ad = hepsi[i].sharedMaterial != null ? hepsi[i].sharedMaterial.name : "yok"; if (!adlar.Contains(ad)) adlar.Add(ad);
            }
            Debug.Log("[SMOKE] bolum " + (bolum + 1) + " acilis " + (Time.realtimeSinceStartup - acilis).ToString("0") + " sn");
            g.cam.enabled = true;
            string[] tur = { "yalin", "msaa", "aniso", "hepsi", "hafif" };
            for (int k = 0; k < (bolum == 0 ? 5 : 1); k++)
            {
                Kalite.HafifYap(k == 4); g.cam.allowMSAA = k == 1 || k == 3; QualitySettings.anisotropicFiltering = k == 2 || k == 3 ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable;
                foreach (string ad in adlar)
                {
                    if (k > 0 && ad != "deniz" && ad != "asker3" && ad != "sabit" && ad != "guverte") continue;
                    Debug.Log("[SMOKE] deneniyor " + tur[k] + " " + ad);
                    for (int i = 0; i < hepsi.Length; i++) if (hepsi[i] != null && hepsi[i].sharedMaterial != null && hepsi[i].sharedMaterial.name == ad) hepsi[i].enabled = true;
                    yield return null; float t = Time.realtimeSinceStartup; yield return null; yield return null; yield return null;
                    Debug.Log("[SMOKE] cizim " + tur[k] + " " + ad + " " + ((Time.realtimeSinceStartup - t) * 333f).ToString("0") + " ms");
                    for (int i = 0; i < hepsi.Length; i++) if (hepsi[i] != null) hepsi[i].enabled = false;
                }
            }
            for (int i = 0; i < hepsi.Length; i++) if (hepsi[i] != null) hepsi[i].enabled = eski[i];
            Kalite.HafifYap(false); g.PauseGame(); g.ToMenu(); yield return null;
        }

        /// <summary>Bir bolum uzarsa neyin takildigini yazar.</summary>
        public static string Durum(GameRoot g)
        {
            System.Text.StringBuilder b = new System.Text.StringBuilder(); Vector3 p = g.player.transform.position; b.Append("sn ").Append(Mathf.RoundToInt(g.levelTime)).Append(" oyuncu ").Append(p.ToString("0.0")).Append(" can ").Append(Mathf.RoundToInt(g.player.health.Hp)).Append(" av ").Append(g.avlanan).Append(" kacis ").Append(g.Escaping).Append(" pist ").Append(g.level.heliPad.ToString("0.0")).Append(" hiz ").Append(Time.timeScale.ToString("0.0")).Append(" akin ").Append(g.director.WaveIndex + 1).Append(" canli ").Append(g.director.Alive).Append(" liste ").Append(g.enemies.Count);
            foreach (Enemy e in g.enemies) b.Append(" | ").Append(e.kind).Append(' ').Append(e.transform.position.ToString("0.0")).Append(" can ").Append(Mathf.RoundToInt(e.hp)).Append(" kayar ").Append(e.Sliding).Append(" tirman ").Append(e.Tirmaniyor).Append(" asili ").Append(e.Asili).Append(" sag ").Append(e.Alive).Append(" gorur ").Append(!Physics.Linecast(g.player.EyePos, e.Center, Layers.LevelMask));
            return b.ToString();
        }
        void Finish(string problem)
        {
            bool ok = problem == null && firstError == null;
            Debug.Log("[SMOKE] dil " + (Dil.En ? "en" : "tr") + " eksik " + Dil.Eksik.Count + ": " + string.Join(" | ", Dil.Eksik));
            Debug.Log("[SMOKE] " + (ok ? "GECTI" : "KALDI: " + problem + " | " + firstError));
            Application.Quit(ok ? 0 : 1);
        }
    }
}
