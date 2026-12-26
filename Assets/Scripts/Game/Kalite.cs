using UnityEngine;

namespace Alabora
{
    /// <summary>Telefon zorlanirsa cizimi kademeli hafifletir; yavas cihazda da akici kalsin diye. Arayuz olculeri degismez.</summary>
    public class Kalite : MonoBehaviour
    {
        const string Kayit = "alabora.kalite2";
        public static bool Hafif { get; private set; }
        readonly KaliteKurali kural = new KaliteKurali(); int kare, w0, h0; float sure;

        void Start()
        {
            if (!Application.isMobilePlatform) { enabled = false; return; }
            float k = Mathf.Min(1f, 1080f / Mathf.Min(Screen.width, Screen.height));
            w0 = Mathf.RoundToInt(Screen.width * k); h0 = Mathf.RoundToInt(Screen.height * k);
            int z = Application.platform == RuntimePlatform.Android ? KaliteKurali.Baslangic(SystemInfo.graphicsDeviceName, SystemInfo.systemMemorySize) : 0;
            kural.kademe = KaliteKurali.Sinirla(Mathf.Max(z, PlayerPrefs.GetInt(Kayit, 0)));
            Uygula();
        }

        void Uygula()
        {
            float o = KaliteKurali.Oran[kural.kademe]; Screen.SetResolution(Mathf.RoundToInt(w0 * o), Mathf.RoundToInt(h0 * o), true);
            GameRoot g = GameRoot.I; if (g != null && g.cam != null) g.cam.allowMSAA = kural.kademe == 0;
            HafifYap(kural.Hafif); Application.targetFrameRate = kural.otuz ? 30 : 60; kare = 0; sure = -1.5f;
        }

        /// <summary>Hafif golgelendirici: normal haritasi, lamba parlamalari ve ikinci dalga katmani yok; asker derisi iki kemikle.</summary>
        public static void HafifYap(bool v)
        {
            Hafif = v; if (v) Shader.EnableKeyword("AL_HAFIF"); else Shader.DisableKeyword("AL_HAFIF");
            foreach (SkinnedMeshRenderer r in FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) r.quality = Deri;
        }
        public static SkinQuality Deri { get { return Hafif ? SkinQuality.Bone2 : SkinQuality.Bone4; } }

        void Update()
        {
            GameRoot g = GameRoot.I;
            if (g == null || g.flow == null || g.flow.Current != ScreenId.Game) { kare = 0; sure = -1f; return; }
            float dt = Time.unscaledDeltaTime; if (dt > 0.5f) return;
            sure += dt; if (sure > 0f) kare++;
            if (sure < 4f) return;
            float fps = kare / sure; kare = 0; sure = 0f; int k0 = kural.kademe; if (!kural.Olc(fps)) return;
            Olcum.Olay("quality_step", ("from", k0), ("to", kural.kademe), ("fps", Mathf.RoundToInt(fps)), ("cap30", kural.otuz ? 1 : 0));
            PlayerPrefs.SetInt(Kayit, kural.kademe); Uygula();
        }
    }
}
