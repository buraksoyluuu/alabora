using UnityEngine;

namespace Alabora
{
    /// <summary>ULTRA silah kurali: dusman indirdikce dolar, basinca 8 saniye elde kalir, sonra biter.</summary>
    public static class UltraKurali
    {
        public const int Yuva = 4, AcilanBolum = 6; public const float Sure = 8f, Baslangic = 0.30f, Indirme = 0.085f, Deniz = 0.12f, Agir = 0.10f, Pasif = 1f / 95f, AcikPay = 0.30f, KaptanPay = 0.22f, Zirh = 0.6f;
        /// <summary>Bir dusmanin doldurdugu pay. Denize dokmek daha cok, zirhli dusman daha da cok doldurur.</summary>
        public static float Dolum(EnemyKind k, bool deniz) { return (deniz ? Deniz : Indirme) + (k == EnemyKind.Kaptan || k == EnemyKind.Miknatisli || k == EnemyKind.Kalkanli ? Agir * 0.5f : 0f); }
        /// <summary>Patron tek atista en cok caninin bu kadarini kaybeder: ultra, patron dovusunu bitirmez.</summary>
        public static float KaptanHasar(float hasar, float enCokCan) { return Mathf.Min(hasar, enCokCan * KaptanPay); }
        /// <summary>Su jeti: dusman ileri ve yakin oldugu kuseteye dogru surulur (m/sn).</summary>
        public static Vector3 SuYonu(Vector3 yon, float x, float uzaklik, float menzil)
        {
            yon.y = 0f; if (yon.sqrMagnitude < 1e-4f) yon = Vector3.forward; yon = yon.normalized; float yan = Mathf.Abs(yon.x) > 0.55f ? 0f : x >= 0f ? 0.75f : -0.75f;
            return (yon + new Vector3(yan, 0f, 0f)).normalized * Mathf.Lerp(11f, 7f, Mathf.Clamp01(uzaklik / menzil));
        }
        /// <summary>Zipkin halati: en yakin kuseteye, biraz yukari.</summary>
        public static Vector3 CekisYonu(float x) { return new Vector3(x >= 0f ? 11.5f : -11.5f, 4.2f, 0f); }
    }

    public class UltraModel
    {
        public float Sarj, Kalan; public bool Acik { get { return Kalan > 0f; } } public bool Hazir { get { return Kalan <= 0f && Sarj >= 1f; } }
        /// <summary>Bu karede doldu ya da bitti mi (ses ve yazi icin).</summary>
        public bool Doldu, Bitti;
        public void Reset(float sarj) { Sarj = Mathf.Clamp01(sarj); Kalan = 0f; Doldu = Bitti = false; }
        public void Ekle(float p) { if (Sarj >= 1f) return; Sarj = Mathf.Min(1f, Sarj + p * (Acik ? UltraKurali.AcikPay : 1f)); if (Sarj >= 1f) Doldu = true; }
        public bool Ac() { if (!Hazir) return false; Sarj = 0f; Kalan = UltraKurali.Sure; Doldu = false; return true; }
        public void Tick(float dt) { Bitti = false; if (Kalan > 0f) { Kalan -= dt; if (Kalan <= 0f) { Kalan = 0f; Bitti = true; } } else if (dt > 0f) Ekle(UltraKurali.Pasif * dt); }
        /// <summary>Dugmedeki sivi: doluyorsa sarj, eldeyse kalan sure.</summary>
        public float Oran { get { return Acik ? Kalan / UltraKurali.Sure : Sarj; } }
    }
}
