using UnityEngine;

namespace Alabora
{
    /// <summary>Telefon zorlanirsa cizim cozunurlugunu kademeli dusurur; yavas cihazda da akici kalsin diye. Arayuz olculeri degismez.</summary>
    public class Kalite : MonoBehaviour
    {
        static readonly float[] Oran = { 1f, 0.82f, 0.68f, 0.55f };
        int kademe, kare; float sure, onceki; int w0, h0;

        void Start()
        {
            if (!Application.isMobilePlatform) { enabled = false; return; }
            float k = Mathf.Min(1f, 1080f / Mathf.Min(Screen.width, Screen.height));
            w0 = Mathf.RoundToInt(Screen.width * k); h0 = Mathf.RoundToInt(Screen.height * k);
            kademe = Mathf.Clamp(PlayerPrefs.GetInt("alabora.kalite", 0), 0, Oran.Length - 1);
            Uygula();
        }

        void Uygula() { Screen.SetResolution(Mathf.RoundToInt(w0 * Oran[kademe]), Mathf.RoundToInt(h0 * Oran[kademe]), true); kare = 0; sure = -1.5f; }

        void Update()
        {
            GameRoot g = GameRoot.I;
            if (g == null || g.flow == null || g.flow.Current != ScreenId.Game) { kare = 0; sure = -1f; return; }
            float dt = Time.unscaledDeltaTime; if (dt > 0.5f) return;
            sure += dt; if (sure > 0f) kare++;
            if (sure < 4f) return;
            float fps = kare / sure; kare = 0; sure = 0f;
            // Cozunurluk dusunce hizlanmadiysa (ornegin dusuk guc modu 30'a kilitler) geri al ve birak
            if (onceki > 0f && fps < onceki * 1.12f) { kademe--; PlayerPrefs.SetInt("alabora.kalite", kademe); Uygula(); enabled = false; return; }
            onceki = 0f;
            if (fps < 44f && kademe < Oran.Length - 1) { onceki = fps; kademe++; PlayerPrefs.SetInt("alabora.kalite", kademe); Uygula(); }
        }
    }
}
