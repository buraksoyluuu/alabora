using System;
using UnityEngine;

namespace Alabora
{
    public enum Sfx { Pistol, Shotgun, Hit, Block, Fall, Splash, Creak, Warn, Reload, Swap, Click, Hurt, Win, Lose, Heli, Rain, Thunder, Rifle, Step, Sea, Orman, Dalga, Patlama, Vizilti, Hafif, Odul, SarjorCik, SarjorTak, Kurma, Kalp, Kart, Kanca, Dron, Susturuculu, Agir, Bombaatar, Pim, DronBirak, KafaVurus, Indirme, SonVurus, Can, Tahta, SuJeti, DonerMotor, DonerAtis, ZipkinAt, RaySarj, RayAtis, UltraHazir }

    /// <summary>Butun sesler kodla uretilir, dis dosya yok.</summary>
    public static class AudioSynth
    {
        public const int Rate = 22050;
        public static readonly int Count = Enum.GetValues(typeof(Sfx)).Length;

        public static bool IsLoop(Sfx s) { return s == Sfx.Creak || s == Sfx.Heli || s == Sfx.Rain || s == Sfx.Sea || s == Sfx.Orman || s == Sfx.SuJeti || s == Sfx.DonerMotor || s == Sfx.DonerAtis; }

        public static float[] Make(Sfx s)
        {
            System.Random r = new System.Random(1000 + (int)s);
            switch (s)
            {
                case Sfx.Pistol: return Shot(r, 0.16f, 900f, 28f, 0.9f);
                case Sfx.Rifle: return Rifle(r);
                case Sfx.Step: return Step(r);
                case Sfx.Sea: return Sea(r);
                case Sfx.Orman: return Orman(r);
                case Sfx.Dalga: return DalgaSesi(r);
                case Sfx.Patlama: return Patlama(r);
                case Sfx.Susturuculu: return Shot(r, 0.12f, 900f, 46f, 0.34f);
                case Sfx.Agir: return Shot(r, 0.5f, 380f, 8f, 1f);
                case Sfx.Bombaatar: return Shot(r, 0.30f, 120f, 14f, 0.9f);
                case Sfx.Pim: return Mekanik(r, 0.22f, new[] { 0.01f, 0.09f }, 3200f, 0.5f, false);
                case Sfx.DronBirak: return Mekanik(r, 0.3f, new[] { 0.01f, 0.05f }, 900f, 0.7f, true);
                case Sfx.SuJeti: return SuJeti(r); case Sfx.DonerMotor: return DonerMotor(r); case Sfx.DonerAtis: return DonerAtis(r); case Sfx.ZipkinAt: return ZipkinAt(r); case Sfx.RaySarj: return RaySarj(); case Sfx.RayAtis: return RayAtis(r); case Sfx.UltraHazir: return UltraHazir(r);
                case Sfx.KafaVurus: return KafaVurus(r);
                case Sfx.Indirme: return Tone(0.13f, 190f, 62f, 20f, 0.95f, r, 0.22f);
                case Sfx.SonVurus: return SonVurus(r);
                case Sfx.Can: return Can(0.55f, 880f);
                case Sfx.Tahta: return Tahta(r);
                case Sfx.Shotgun: return Shot(r, 0.42f, 260f, 9f, 1f);
                case Sfx.Hit: return Tone(0.07f, 1400f, 700f, 40f, 0.6f, r, 0.3f);
                case Sfx.Block: return Tone(0.12f, 2600f, 2400f, 30f, 0.5f, r, 0.1f);
                case Sfx.Fall: return Tone(0.45f, 700f, 180f, 5f, 0.5f, r, 0.05f);
                case Sfx.Splash: return SuSesi(r);
                case Sfx.Vizilti: return Vizilti(r);
                case Sfx.Hafif: return Shot(r, 0.13f, 1500f, 34f, 0.8f);
                case Sfx.Odul: return Melody(new[] { 659f, 784f, 988f, 1319f, 1568f }, 0.09f);
                case Sfx.Creak: return Creak(r, 1.2f);
                case Sfx.Warn: return Beeps(0.3f, 1760f, 2);
                case Sfx.Reload: return Clicks(r, 0.3f, new[] { 0.02f, 0.2f });
                case Sfx.SarjorCik: return Mekanik(r, 0.24f, new[] { 0.01f, 0.07f }, 1500f, 0.55f, true);
                case Sfx.SarjorTak: return Mekanik(r, 0.22f, new[] { 0.01f, 0.05f }, 760f, 1f, false);
                case Sfx.Kurma: return Mekanik(r, 0.30f, new[] { 0.01f, 0.13f }, 1900f, 0.85f, true);
                case Sfx.Kalp: return Kalp();
                case Sfx.Kanca: return Mekanik(r, 0.5f, new[] { 0.01f, 0.16f, 0.22f }, 1150f, 1f, true);
                case Sfx.Dron: return Tone(0.45f, 420f, 1250f, 3f, 0.35f, r, 0.12f);
                case Sfx.Kart: return Vizilti(new System.Random(5));
                case Sfx.Swap: return Clicks(r, 0.18f, new[] { 0.02f, 0.09f });
                case Sfx.Click: return Tone(0.05f, 900f, 900f, 60f, 0.4f, r, 0f);
                case Sfx.Hurt: return Tone(0.22f, 220f, 110f, 12f, 0.8f, r, 0.4f);
                case Sfx.Win: return Melody(new[] { 523f, 659f, 784f, 1047f }, 0.14f);
                case Sfx.Lose: return Melody(new[] { 392f, 330f, 262f, 196f }, 0.2f);
                case Sfx.Heli: return Heli(r, 1.0f);
                case Sfx.Thunder: return Thunder(r, 4.5f);
                default: return RainLoop(r, 2.0f);
            }
        }

        static float N(System.Random r) { return (float)(r.NextDouble() * 2.0 - 1.0); }

        static float[] Shot(System.Random r, float len, float cutoff, float decay, float gain)
        {
            int n = (int)(len * Rate); float[] d = new float[n];
            float lp = 0f, a = Mathf.Clamp01(cutoff * 6.2832f / Rate * 4f);
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate;
                lp += (N(r) - lp) * a;
                float thump = Mathf.Sin(6.2832f * (120f - 200f * t) * t) * Mathf.Exp(-t * decay * 1.5f);
                d[i] = Mathf.Clamp((lp * 1.6f + thump * 0.7f) * Mathf.Exp(-t * decay) * gain, -1f, 1f);
            }
            return d;
        }

        /// <summary>Tufek: catlak, govde gurlemesi ve acik denizde kuyruk.</summary>
        static float[] Rifle(System.Random r)
        {
            int n = (int)(0.55f * Rate); float[] d = new float[n]; float l1 = 0f, l2 = 0f, ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate, x = N(r);
                l1 += (x - l1) * 0.45f; l2 += (x - l2) * 0.06f; ph += 6.2832f * (46f + 110f * Mathf.Exp(-t * 26f)) / Rate;
                float v = x * Mathf.Exp(-t * 210f) * 0.9f + l1 * Mathf.Exp(-t * 34f) * 1.5f + Mathf.Sin(ph) * Mathf.Exp(-t * 17f) * 1.1f + l2 * Mathf.Exp(-t * 7f) * 1.3f;
                v *= 1.3f; d[i] = v / (1f + Mathf.Abs(v)) * Mathf.Min(1f, (n - i) / 400f) * 1.35f;
                d[i] = Mathf.Clamp(d[i], -1f, 1f);
            }
            return d;
        }

        /// <summary>Islak metalde adim.</summary>
        static float[] Step(System.Random r)
        {
            int n = (int)(0.16f * Rate); float[] d = new float[n]; float l = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate; l += (N(r) - l) * 0.25f;
                d[i] = (l * Mathf.Exp(-t * 45f) * 1.2f + Mathf.Sin(6.2832f * 96f * t) * Mathf.Exp(-t * 38f) * 0.5f + Mathf.Sin(6.2832f * 612f * t) * Mathf.Exp(-t * 30f) * 0.08f) * 0.8f;
                d[i] = Mathf.Clamp(d[i], -1f, 1f);
            }
            return d;
        }

        /// <summary>Kabaran deniz ve ruzgar dongusu; basi sonuna karistirilir ki dikis duyulmasin.</summary>
        static float[] Sea(System.Random r)
        {
            int n = 6 * Rate, k = Rate / 2; float[] w = new float[n + k]; float a = 0f, b = 0f;
            for (int i = 0; i < w.Length; i++)
            {
                float t = (float)i / Rate, x = N(r); a += (x - a) * 0.018f; b += (x - b) * 0.09f;
                w[i] = a * (2.6f + 1.4f * Mathf.Sin(6.2832f * t / 6f)) + b * (0.35f + 0.3f * Mathf.Sin(6.2832f * t / 3f + 1f));
            }
            float[] d = new float[n];
            for (int i = 0; i < n; i++) { float m = i < k ? (float)i / k : 1f; d[i] = Mathf.Clamp((w[i] * m + (i < k ? w[n + i] * (1f - m) : 0f)) * 0.9f, -1f, 1f); }
            return d;
        }

        /// <summary>Orman: agustos bocegi ve seyrek kus sesleri, 8 sn dongu.</summary>
        static float[] Orman(System.Random r)
        {
            int n = 8 * Rate; float[] d = new float[n]; float a = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate, z = 0.5f + 0.5f * Mathf.Sin(6.2832f * t / 4f), c = Mathf.Max(0f, Mathf.Sin(6.2832f * 11f * t)); a += (N(r) - a) * 0.12f;
                d[i] = Mathf.Sin(6.2832f * 4300f * t) * c * c * 0.05f * z + Mathf.Sin(6.2832f * 3650f * t) * Mathf.Max(0f, Mathf.Sin(6.2832f * 7.5f * t)) * 0.035f * (1f - z) + a * 0.06f;
            }
            for (int k = 0; k < 9; k++)
            {
                float t0 = 0.3f + k * 0.83f + (float)r.NextDouble() * 0.3f, f = 1500f + 1500f * (float)r.NextDouble(), g = 0.10f + 0.12f * (float)r.NextDouble(); int hece = 2 + r.Next(4);
                for (int h = 0; h < hece; h++)
                {
                    int b = (int)((t0 + h * 0.11f) * Rate), m = (int)(0.085f * Rate); float ph = 0f;
                    for (int i = 0; i < m && b + i < n; i++) { float u = (float)i / m; ph += 6.2832f * (f + 700f * Mathf.Sin(u * 3.1416f + h)) / Rate; d[b + i] += Mathf.Sin(ph) * Mathf.Sin(u * 3.1416f) * g; }
                }
            }
            return d;
        }

        /// <summary>Yaklasan buyuk dalga: govdenin iniltisi ve kabaran ugultu.</summary>
        static float[] DalgaSesi(System.Random r)
        {
            int n = (int)(3.4f * Rate); float[] d = new float[n]; float a = 0f, ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate, u = t / 3.4f, z = Mathf.Sin(3.1416f * u); a += (N(r) - a) * (0.02f + 0.16f * u * u);
                ph += 6.2832f * (58f + 26f * Mathf.Sin(t * 2.1f)) / Rate; float v = a * 3.4f * z * z + (Mathf.Sin(ph) + 0.5f * Mathf.Sin(ph * 2.01f)) * 0.3f * Mathf.Sin(3.1416f * Mathf.Min(1f, u * 1.9f));
                d[i] = Mathf.Clamp(v / (1f + Mathf.Abs(v)) * 1.3f, -1f, 1f);
            }
            return d;
        }

        /// <summary>Suya dusme: once tok bir 'plop', sonra kopuk hisirtisi. Silah sesine benzemesin diye ani catlak yok.</summary>
        static float[] SuSesi(System.Random r)
        {
            int n = (int)(0.9f * Rate); float[] d = new float[n]; float a = 0f, ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate; a += (N(r) - a) * (0.10f + 0.10f * Mathf.Min(1f, t * 5f)); ph += 6.2832f * (95f + 170f * t) / Rate;
                float v = Mathf.Sin(ph) * Mathf.Min(1f, t * 45f) * Mathf.Exp(-t * 11f) * 0.7f + a * 1.7f * Mathf.Min(1f, t * 9f) * Mathf.Exp(-t * 5f);
                d[i] = Mathf.Clamp(v * Mathf.Min(1f, (n - i) / 900f), -1f, 1f);
            }
            return d;
        }

        /// <summary>Yanindan gecen mermi.</summary>
        static float[] Vizilti(System.Random r)
        {
            int n = (int)(0.17f * Rate); float[] d = new float[n]; float ph = 0f;
            for (int i = 0; i < n; i++) { float u = (float)i / n; ph += 6.2832f * Mathf.Lerp(2900f, 900f, u) / Rate; d[i] = (Mathf.Sin(ph) * 0.35f + N(r) * 0.25f) * Mathf.Sin(3.1416f * Mathf.Sqrt(u)) * 0.8f; }
            return d;
        }

        static float[] Patlama(System.Random r)
        {
            int n = (int)(1.3f * Rate); float[] d = new float[n]; float l1 = 0f, l2 = 0f, ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate, x = N(r); l1 += (x - l1) * 0.3f; l2 += (x - l2) * 0.035f; ph += 6.2832f * (30f + 80f * Mathf.Exp(-t * 14f)) / Rate;
                float v = l1 * Mathf.Exp(-t * 16f) * 2.2f + l2 * Mathf.Exp(-t * 3.2f) * 4.5f + Mathf.Sin(ph) * Mathf.Exp(-t * 6f) * 1.6f;
                d[i] = Mathf.Clamp(v / (1f + Mathf.Abs(v)) * 1.4f * Mathf.Min(1f, (n - i) / 1200f), -1f, 1f);
            }
            return d;
        }

        /// <summary>Donguyu ek yeri duyulmadan kapatir: sonu basla karistirilir.</summary>
        static float[] Dongu(float[] h, int ek) { int n = h.Length - ek; float[] d = new float[n]; for (int i = 0; i < n; i++) { float k = i < ek ? i / (float)ek : 1f; d[i] = Mathf.Clamp(i < ek ? h[i] * Mathf.Sqrt(k) + h[n + i] * Mathf.Sqrt(1f - k) : h[i], -1f, 1f); } return d; }
        /// <summary>Basincli su: genis hisirti, alttan gurleyen pompa.</summary>
        static float[] SuJeti(System.Random r)
        {
            int n = (int)(1.7f * Rate); float[] d = new float[n]; float a = 0f, b = 0f, c = 0f; for (int i = 0; i < n; i++) { float t = i / (float)Rate, x = N(r); a += (x - a) * 0.52f; b += (x - b) * 0.16f; c += (x - c) * 0.02f; float g = 1f + 0.16f * Mathf.Sin(6.2832f * 13f * t) + 0.10f * Mathf.Sin(6.2832f * 31f * t); d[i] = Mathf.Clamp(((a - b) * 0.75f + b * 0.95f) * g + c * 3.0f + 0.10f * Mathf.Sin(6.2832f * 62f * t), -1f, 1f) * 0.85f; } return Dongu(d, Rate / 5);
        }
        static float[] DonerMotor(System.Random r) { int n = Rate; float[] d = new float[n]; float l = 0f; for (int i = 0; i < n; i++) { float t = i / (float)Rate; l += (N(r) - l) * 0.2f; d[i] = 0.26f * Mathf.Sin(6.2832f * 210f * t) + 0.18f * Mathf.Sin(6.2832f * 420f * t) + 0.10f * Mathf.Sin(6.2832f * 840f * t) * (1f + Mathf.Sin(6.2832f * 24f * t)) + l * 0.22f; } return d; }
        /// <summary>Saniyede 44 patlama: ayri ayri secilmeyen, yirtan ses.</summary>
        static float[] DonerAtis(System.Random r)
        {
            int n = Rate; float[] d = new float[n]; int per = Rate / 44; float l = 0f, k = 0f; for (int i = 0; i < n; i++) { float t = (i % per) / (float)Rate, x = N(r); l += (x - l) * 0.5f; k += (x - k) * 0.05f; float v = l * Mathf.Exp(-t * 95f) * 2.3f + Mathf.Sin(6.2832f * 88f * i / Rate) * 0.55f + k * 2.2f; d[i] = Mathf.Clamp(v / (1f + Mathf.Abs(v)) * 1.25f, -1f, 1f); } return d;
        }
        static float[] ZipkinAt(System.Random r)
        {
            int n = (int)(0.8f * Rate); float[] d = new float[n]; float l = 0f, b = 0f, ph = 0f; for (int i = 0; i < n; i++) { float t = i / (float)Rate, x = N(r); l += (x - l) * 0.35f; b += (x - b) * 0.04f; ph += 6.2832f * (44f + 120f * Mathf.Exp(-t * 20f)) / Rate; float v = l * Mathf.Exp(-t * 26f) * 2.4f + Mathf.Sin(ph) * Mathf.Exp(-t * 9f) * 1.6f + b * Mathf.Exp(-t * 5f) * 2.4f + (t > 0.05f ? 0.5f * l * Mathf.Exp(-(t - 0.05f) * 6f) * (0.5f + 0.5f * Mathf.Sin(6.2832f * 46f * t)) : 0f); d[i] = Mathf.Clamp(v / (1f + Mathf.Abs(v)) * 1.4f, -1f, 1f) * Mathf.Min(1f, (n - i) / 900f); } return d;
        }
        static float[] RaySarj() { int n = (int)(0.4f * Rate); float[] d = new float[n]; float ph = 0f; for (int i = 0; i < n; i++) { float u = i / (float)n; ph += 6.2832f * Mathf.Lerp(180f, 1900f, u * u) / Rate; d[i] = (Mathf.Sin(ph) * 0.4f + Mathf.Sin(ph * 2.01f) * 0.2f) * u * Mathf.Min(1f, (1f - u) * 12f); } return d; }
        /// <summary>Ray topu: once keskin elektrik catirtisi, ardindan derin gok gurultusu.</summary>
        static float[] RayAtis(System.Random r)
        {
            int n = (int)(1.5f * Rate); float[] d = new float[n]; float l = 0f, b = 0f, ph = 0f, el = 0f; for (int i = 0; i < n; i++) { float t = i / (float)Rate, x = N(r); if (r.NextDouble() < 0.02) el = x; el *= 0.985f; l += (x - l) * 0.6f; b += (x - b) * 0.03f; ph += 6.2832f * (32f + 150f * Mathf.Exp(-t * 16f)) / Rate; float v = l * Mathf.Exp(-t * 42f) * 3f + Mathf.Sin(ph) * Mathf.Exp(-t * 4.5f) * 2f + b * Mathf.Exp(-t * 2.8f) * 5f + el * Mathf.Exp(-t * 6f) * 0.8f + 0.25f * Mathf.Sin(6.2832f * (2600f - 1500f * Mathf.Min(1f, t * 4f)) * t) * Mathf.Exp(-t * 14f); d[i] = Mathf.Clamp(v / (1f + Mathf.Abs(v)) * 1.45f, -1f, 1f) * Mathf.Min(1f, (n - i) / 1500f); } return d;
        }
        /// <summary>Dolan ultra: agir metal kilit sesi, yukselen motor.</summary>
        static float[] UltraHazir(System.Random r)
        {
            int n = (int)(0.7f * Rate); float[] d = new float[n]; float l = 0f, ph = 0f; for (int i = 0; i < n; i++) { float t = i / (float)Rate; l += (N(r) - l) * 0.4f; ph += 6.2832f * Mathf.Lerp(70f, 230f, Mathf.Clamp01(t * 2.4f)) / Rate; float v = l * (Mathf.Exp(-t * 60f) + (t > 0.13f ? Mathf.Exp(-(t - 0.13f) * 48f) : 0f)) * 1.5f + (Mathf.Sin(ph) + 0.5f * Mathf.Sin(ph * 2f) + 0.3f * Mathf.Sin(ph * 3f)) * 0.42f * Mathf.Min(1f, t * 7f) * Mathf.Exp(-t * 3.2f) + 0.22f * Mathf.Sin(6.2832f * 1240f * t) * Mathf.Exp(-t * 16f); d[i] = Mathf.Clamp(v, -1f, 1f) * Mathf.Min(1f, (n - i) / 700f); } return d;
        }

        /// <summary>Kafa vurusu: kisa catirti ustune ince metal cinlamasi.</summary>
        static float[] KafaVurus(System.Random r)
        {
            int n = (int)(0.26f * Rate); float[] d = new float[n]; for (int i = 0; i < n; i++) { float t = i / (float)Rate; d[i] = 0.42f * (float)(r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 130f) + 0.27f * Mathf.Sin(6.2832f * 3150f * t) * Mathf.Exp(-t * 19f) + 0.14f * Mathf.Sin(6.2832f * 4870f * t) * Mathf.Exp(-t * 27f) + 0.15f * Mathf.Sin(6.2832f * 150f * t) * Mathf.Exp(-t * 34f); } return d;
        }
        /// <summary>Son dusman: uzun, derin gumleme.</summary>
        static float[] SonVurus(System.Random r)
        {
            int n = (int)(1.5f * Rate); float[] d = new float[n]; float faz = 0f, lp = 0f; for (int i = 0; i < n; i++) { float t = i / (float)Rate; faz += 6.2832f * (34f + 62f * Mathf.Exp(-t * 7f)) / Rate; lp += 0.05f * ((float)(r.NextDouble() * 2 - 1) - lp); d[i] = Mathf.Clamp(0.85f * Mathf.Sin(faz) * Mathf.Exp(-t * 2.6f) + 1.5f * lp * Mathf.Exp(-t * 4f), -1f, 1f) * Mathf.Min(1f, t * 300f); } return d;
        }
        /// <summary>Tek can sesi: zafer ekraninda perdesi yukselerek calar.</summary>
        static float[] Can(float len, float f)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; for (int i = 0; i < n; i++) { float t = i / (float)Rate; d[i] = (0.40f * Mathf.Sin(6.2832f * f * t) * Mathf.Exp(-t * 7f) + 0.22f * Mathf.Sin(6.2832f * f * 2.76f * t) * Mathf.Exp(-t * 15f) + 0.12f * Mathf.Sin(6.2832f * f * 5.4f * t) * Mathf.Exp(-t * 30f)) * Mathf.Min(1f, t * 400f); } return d;
        }
        /// <summary>Sandik kirilir: ardisik tahta catirtilari.</summary>
        static float[] Tahta(System.Random r)
        {
            int n = (int)(0.5f * Rate); float[] d = new float[n]; float lp = 0f; float[] a = { 0f, 0.035f, 0.08f, 0.15f, 0.24f }; for (int i = 0; i < n; i++) { float t = i / (float)Rate, v = 0f; for (int k = 0; k < a.Length; k++) if (t >= a[k]) { float u = t - a[k]; v += (1f - 0.16f * k) * Mathf.Exp(-u * 55f) * (0.6f * (float)(r.NextDouble() * 2 - 1) + 0.5f * Mathf.Sin(6.2832f * (420f + 170f * k) * u)); } lp += 0.45f * (v - lp); d[i] = Mathf.Clamp(lp, -1f, 1f); } return d;
        }

        static float[] Tone(float len, float f0, float f1, float decay, float gain, System.Random r, float noise)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                ph += 6.2832f * Mathf.Lerp(f0, f1, t) / Rate;
                d[i] = (Mathf.Sin(ph) * (1f - noise) + N(r) * noise) * Mathf.Exp(-t * len * decay) * gain;
            }
            return d;
        }

        static float[] NoiseBurst(System.Random r, float len, float lpA, float decay, float gain)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate;
                lp += (N(r) - lp) * (lpA + 0.3f * Mathf.Exp(-t * 20f));
                d[i] = Mathf.Clamp(lp * 2.5f * Mathf.Exp(-t * decay) * Mathf.Min(1f, t * 200f) * gain, -1f, 1f);
            }
            return d;
        }

        static float[] Creak(System.Random r, float len)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                float f = 90f + 40f * Mathf.Sin(6.2832f * t) + 15f * Mathf.Sin(6.2832f * 3f * t);
                ph += f / Rate;
                float saw = (ph - Mathf.Floor(ph)) * 2f - 1f;
                float grit = 0.5f + 0.5f * Mathf.Sin(6.2832f * 7f * t);
                d[i] = (saw * 0.35f + N(r) * 0.05f) * grit;
            }
            return d;
        }

        static float[] Beeps(float len, float f, int count)
        {
            int n = (int)(len * Rate); float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / n;
                float seg = t * count - Mathf.Floor(t * count);
                float env = seg < 0.6f ? 1f : 0f;
                d[i] = Mathf.Sign(Mathf.Sin(6.2832f * f * i / Rate)) * 0.25f * env;
            }
            return d;
        }

        static float[] Clicks(System.Random r, float len, float[] at)
        {
            int n = (int)(len * Rate); float[] d = new float[n];
            for (int k = 0; k < at.Length; k++)
            {
                int s = (int)(at[k] * Rate);
                for (int i = 0; i < 600 && s + i < n; i++)
                    d[s + i] += N(r) * Mathf.Exp(-i / 90f) * 0.7f + Mathf.Sin(i * 0.5f) * Mathf.Exp(-i / 150f) * 0.3f;
            }
            return d;
        }

        /// <summary>Metal parca sesi: kisa tok vurus + cinlama; surtme varsa araya hisirti girer.</summary>
        static float[] Mekanik(System.Random r, float len, float[] at, float f, float guc, bool surt)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; float l = 0f;
            for (int k = 0; k < at.Length; k++)
            {
                int s = (int)(at[k] * Rate); float a = 0f;
                for (int i = 0; s + i < n; i++)
                {
                    float t = (float)i / Rate; a += (N(r) - a) * 0.5f;
                    d[s + i] += (a * Mathf.Exp(-t * 95f) * 1.3f + Mathf.Sin(6.2832f * f * t) * Mathf.Exp(-t * 60f) * 0.35f + Mathf.Sin(6.2832f * f * 2.76f * t) * Mathf.Exp(-t * 85f) * 0.2f + Mathf.Sin(6.2832f * 150f * t) * Mathf.Exp(-t * 48f) * 0.5f) * guc * (k == 0 ? 0.7f : 1f);
                }
            }
            if (surt) for (int i = 0; i < n; i++) { float u = (float)i / n; l += (N(r) - l) * 0.35f; d[i] += l * 0.16f * Mathf.Sin(3.1416f * Mathf.Min(1f, u * 1.8f)); }
            for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(d[i] * Mathf.Min(1f, (n - i) / 300f), -1f, 1f);
            return d;
        }

        /// <summary>Kalp: iki tok vurus. Telefon hoparloru cok pes sesi vermedigi icin ust titresim eklenir.</summary>
        static float[] Kalp()
        {
            int n = (int)(0.42f * Rate); float[] d = new float[n];
            for (int k = 0; k < 2; k++)
            {
                int s = (int)((0.01f + k * 0.17f) * Rate); float ph = 0f, g = k == 0 ? 1f : 0.7f;
                for (int i = 0; s + i < n; i++) { float t = (float)i / Rate; ph += 6.2832f * (58f + 70f * Mathf.Exp(-t * 40f)) / Rate; d[s + i] += (Mathf.Sin(ph) + 0.5f * Mathf.Sin(ph * 2f) + 0.3f * Mathf.Sin(ph * 3f)) * Mathf.Min(1f, t * 250f) * Mathf.Exp(-t * 20f) * 0.62f * g; }
            }
            for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(d[i] * Mathf.Min(1f, (n - i) / 400f), -1f, 1f);
            return d;
        }

        static float[] Melody(float[] notes, float noteLen)
        {
            int per = (int)(noteLen * Rate); float[] d = new float[per * notes.Length + per];
            for (int k = 0; k < notes.Length; k++)
                for (int i = 0; i < per * 2 && k * per + i < d.Length; i++)
                {
                    float t = (float)i / Rate;
                    d[k * per + i] += (Mathf.Sin(6.2832f * notes[k] * t) + 0.3f * Mathf.Sin(12.5664f * notes[k] * t)) * Mathf.Exp(-t * 8f) * 0.35f;
                }
            return d;
        }

        static float[] Heli(System.Random r, float len)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate;
                float blade = Mathf.Pow(Mathf.Abs(Mathf.Sin(6.2832f * 6f * t)), 4f);   // saniyede 12 vurus, dongu tam oturur
                lp += (N(r) - lp) * 0.12f;
                d[i] = lp * 1.8f * (0.25f + blade) * 0.6f + Mathf.Sin(6.2832f * 70f * t) * 0.12f;
            }
            return d;
        }

        static float[] Thunder(System.Random r, float len)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; float a = 0f, b = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / Rate;
                a += (N(r) - a) * 0.03f; b += (a - b) * 0.05f;
                float roll = 0.6f + 0.4f * Mathf.Sin(t * 9f) * Mathf.Sin(t * 5.3f);
                d[i] = Mathf.Clamp(b * 14f * roll * Mathf.Clamp01(t * 1.1f) * Mathf.Clamp01(t * 1.1f) * Mathf.Exp(-t * 0.9f) * Mathf.Min(1f, (n - i) / 6000f), -1f, 1f);
            }
            return d;
        }

        static float[] RainLoop(System.Random r, float len)
        {
            int n = (int)(len * Rate); float[] d = new float[n]; float lp = 0f, prev = 0f;
            for (int i = 0; i < n; i++)
            {
                float x = N(r);
                lp += (x - lp) * 0.35f;
                float hp = lp - prev * 0.9f; prev = lp;
                d[i] = hp * 0.22f;
            }
            int fade = Rate / 20;   // dongu dikisini yumusat
            for (int i = 0; i < fade; i++)
            {
                float k = (float)i / fade;
                d[i] = d[i] * k + d[n - fade + i] * (1f - k);
            }
            float[] o = new float[n - fade];
            Array.Copy(d, o, o.Length);
            return o;
        }
    }
}
