using System;
using UnityEngine;

namespace Alabora
{
    public enum Sfx { Pistol, Shotgun, Hit, Block, Fall, Splash, Creak, Warn, Reload, Swap, Click, Hurt, Win, Lose, Heli, Rain, Thunder, Rifle }

    /// <summary>Butun sesler kodla uretilir, dis dosya yok.</summary>
    public static class AudioSynth
    {
        public const int Rate = 22050;
        public static readonly int Count = Enum.GetValues(typeof(Sfx)).Length;

        public static bool IsLoop(Sfx s) { return s == Sfx.Creak || s == Sfx.Heli || s == Sfx.Rain; }

        public static float[] Make(Sfx s)
        {
            System.Random r = new System.Random(1000 + (int)s);
            switch (s)
            {
                case Sfx.Pistol: return Shot(r, 0.16f, 900f, 28f, 0.9f);
                case Sfx.Rifle: return Shot(r, 0.34f, 420f, 15f, 1f);
                case Sfx.Shotgun: return Shot(r, 0.42f, 260f, 9f, 1f);
                case Sfx.Hit: return Tone(0.07f, 1400f, 700f, 40f, 0.6f, r, 0.3f);
                case Sfx.Block: return Tone(0.12f, 2600f, 2400f, 30f, 0.5f, r, 0.1f);
                case Sfx.Fall: return Tone(0.45f, 700f, 180f, 5f, 0.5f, r, 0.05f);
                case Sfx.Splash: return NoiseBurst(r, 0.6f, 0.08f, 5f, 0.8f);
                case Sfx.Creak: return Creak(r, 1.2f);
                case Sfx.Warn: return Beeps(0.3f, 1760f, 2);
                case Sfx.Reload: return Clicks(r, 0.3f, new[] { 0.02f, 0.2f });
                case Sfx.Swap: return Clicks(r, 0.18f, new[] { 0.02f, 0.09f });
                case Sfx.Click: return Tone(0.05f, 900f, 900f, 60f, 0.4f, r, 0f);
                case Sfx.Hurt: return Tone(0.22f, 220f, 110f, 12f, 0.8f, r, 0.4f);
                case Sfx.Win: return Melody(new[] { 523f, 659f, 784f, 1047f }, 0.14f);
                case Sfx.Lose: return Melody(new[] { 392f, 330f, 262f, 196f }, 0.2f);
                case Sfx.Heli: return Heli(r, 1.0f);
                case Sfx.Thunder: return Thunder(r, 2.4f);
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
                d[i] = Mathf.Clamp(b * 14f * roll * Mathf.Min(1f, t * 8f) * Mathf.Exp(-t * 1.6f), -1f, 1f);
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
