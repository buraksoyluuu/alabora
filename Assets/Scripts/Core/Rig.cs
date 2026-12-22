using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>Dusman iskeletinin eklemleri. Kalkan govdeye bagli ayri bir eklemdir.</summary>
    public enum Bone { Hips, Torso, Head, ArmL, ForeL, ArmR, ForeR, LegL, ShinL, LegR, ShinR, Shield }
    public enum RigColor { Main, Dark, Metal, Light, Visor }
    public enum PoseState { Move, Windup, Strike, Stumble, Fall, Limp, Dying }

    public class RigPart
    {
        public Bone joint; public Vector3 center, size; public RigColor color; public bool foot;
        public RigPart(Bone j, Vector3 c, Vector3 s, RigColor col, bool isFoot = false) { joint = j; center = c; size = s; color = col; foot = isFoot; }
    }

    /// <summary>Iskelet olculeri ve kutulari: hem oyun hem Unity'siz onizleme ayni veriyi kullanir.</summary>
    public class RigDef
    {
        public const int Count = 12;
        public static readonly int[] Parent = { -1, 0, 1, 1, 3, 1, 5, 0, 7, 0, 9, 1 };
        public readonly Vector3[] pivot = new Vector3[Count];   // ebeveyn eklemine gore
        public readonly List<RigPart> parts = new List<RigPart>();
        public float thigh, shin, hip;
        public EnemyKind kind;

        public static RigDef Build(EnemyKind kind, EnemyCfg c)
        {
            RigDef d = new RigDef();
            d.kind = kind;
            float h = c.height;
            float w = kind == EnemyKind.Kosucu ? 0.42f : (kind == EnemyKind.Kalkanli ? 0.56f : 0.74f);   // omuz genisligi
            float limb = kind == EnemyKind.Kosucu ? 0.13f : (kind == EnemyKind.Kalkanli ? 0.17f : 0.21f);
            d.thigh = 0.24f * h; d.shin = 0.24f * h; d.hip = d.thigh + d.shin;
            float torso = 0.32f * h, arm = 0.17f * h, fore = 0.17f * h, head = 0.16f * h;

            d.pivot[(int)Bone.Hips] = new Vector3(0f, d.hip, 0f);
            d.pivot[(int)Bone.Torso] = new Vector3(0f, 0.03f * h, 0f);
            d.pivot[(int)Bone.Head] = new Vector3(0f, torso + 0.01f * h, 0f);
            d.pivot[(int)Bone.ArmL] = new Vector3(-w * 0.5f - limb * 0.45f, torso * 0.9f, 0f);
            d.pivot[(int)Bone.ArmR] = new Vector3(w * 0.5f + limb * 0.45f, torso * 0.9f, 0f);
            d.pivot[(int)Bone.ForeL] = d.pivot[(int)Bone.ForeR] = new Vector3(0f, -arm, 0f);
            d.pivot[(int)Bone.LegL] = new Vector3(-w * 0.26f, 0f, 0f);
            d.pivot[(int)Bone.LegR] = new Vector3(w * 0.26f, 0f, 0f);
            d.pivot[(int)Bone.ShinL] = d.pivot[(int)Bone.ShinR] = new Vector3(0f, -d.thigh, 0f);
            d.pivot[(int)Bone.Shield] = new Vector3(0f, torso * 0.45f, w * 0.5f + 0.24f);

            d.Add(Bone.Hips, new Vector3(0f, 0f, 0f), new Vector3(w * 0.78f, 0.1f * h, w * 0.5f), RigColor.Dark);
            d.Add(Bone.Torso, new Vector3(0f, torso * 0.28f, 0f), new Vector3(w * 0.76f, torso * 0.5f, w * 0.48f), RigColor.Main);
            d.Add(Bone.Torso, new Vector3(0f, torso * 0.74f, 0f), new Vector3(w, torso * 0.5f, w * 0.58f), RigColor.Main);
            d.Add(Bone.Head, new Vector3(0f, head * 0.5f, 0f), new Vector3(head * 0.85f, head, head * 0.95f), RigColor.Dark);
            d.Add(Bone.Head, new Vector3(0f, head * 0.55f, head * 0.45f), new Vector3(head * 0.7f, head * 0.28f, head * 0.12f), RigColor.Visor);
            for (int s = 0; s < 2; s++)
            {
                Bone a = s == 0 ? Bone.ArmL : Bone.ArmR, f = s == 0 ? Bone.ForeL : Bone.ForeR;
                Bone l = s == 0 ? Bone.LegL : Bone.LegR, k = s == 0 ? Bone.ShinL : Bone.ShinR;
                d.Add(a, new Vector3(0f, -arm * 0.45f, 0f), new Vector3(limb, arm * 1.1f, limb), RigColor.Main);
                d.Add(f, new Vector3(0f, -fore * 0.5f, 0f), new Vector3(limb * 0.85f, fore, limb * 0.85f), RigColor.Dark);
                d.Add(l, new Vector3(0f, -d.thigh * 0.5f, 0f), new Vector3(limb * 1.25f, d.thigh * 1.08f, limb * 1.25f), RigColor.Main);
                float footH = 0.07f * h, footL = kind == EnemyKind.Miknatisli ? 0.5f : 0.28f, footW = kind == EnemyKind.Miknatisli ? 0.32f : limb * 1.1f;
                d.Add(k, new Vector3(0f, -(d.shin - footH) * 0.5f, 0f), new Vector3(limb, d.shin - footH, limb), RigColor.Dark);
                d.Add(k, new Vector3(0f, -d.shin + footH * 0.5f, footL * 0.2f), new Vector3(footW, footH, footL), RigColor.Metal, true);
                if (kind == EnemyKind.Miknatisli)   // U miknatis: kol ucunda iki kutup
                {
                    d.Add(f, new Vector3(0f, -fore * 1.05f, 0f), new Vector3(0.34f, 0.1f, 0.14f), RigColor.Metal);
                    d.Add(f, new Vector3(-0.12f, -fore * 1.05f - 0.13f, 0f), new Vector3(0.09f, 0.18f, 0.13f), RigColor.Light);
                    d.Add(f, new Vector3(0.12f, -fore * 1.05f - 0.13f, 0f), new Vector3(0.09f, 0.18f, 0.13f), RigColor.Light);
                }
            }
            if (kind == EnemyKind.Kalkanli)
            {
                d.Add(Bone.Shield, Vector3.zero, new Vector3(0.95f, 0.72f * h, 0.07f), RigColor.Metal);
                d.Add(Bone.Shield, new Vector3(0f, 0.22f * h, 0.045f), new Vector3(0.55f, 0.09f, 0.03f), RigColor.Visor);
                d.Add(Bone.Shield, new Vector3(0f, -0.08f * h, 0.045f), new Vector3(0.16f, 0.4f * h, 0.03f), RigColor.Main);
            }
            return d;
        }

        void Add(Bone j, Vector3 c, Vector3 s, RigColor col, bool foot = false) { parts.Add(new RigPart(j, c, s, col, foot)); }
    }

    public struct PoseInput
    {
        public PoseState state;
        public float phase;      // yuruyus dongusu, radyan
        public float speed01;    // 0 duruyor, 1 tam hiz
        public float t;          // durum icindeki ilerleme 0..1
        public float clock;      // saniye
        public Vector2 slide;    // yerel kayma yonu (x sag, y ileri), siddet 0..1
        public Vector2 flinch;   // isabet itmesi (yerel), siddet 0..1
    }

    /// <summary>Elle anahtar kare yerine hesaplanan pozlar. Euler derece; x+ = one egilme, uzuvda geriye savrulma.</summary>
    public static class Poses
    {
        public static float StrideAngle(EnemyKind k) { return k == EnemyKind.Kosucu ? 44f : (k == EnemyKind.Kalkanli ? 27f : 20f); }

        /// <summary>Bir tam dongude alinan yol: ayak yerde kaymasin diye faz hizdan turetilir.</summary>
        public static float StrideLength(RigDef d) { return 4f * d.hip * Mathf.Sin(StrideAngle(d.kind) * Mathf.Deg2Rad); }

        static float S(float a) { return Mathf.Sin(a); }
        static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

        public static void Eval(RigDef d, PoseInput p, Vector3[] r)
        {
            for (int i = 0; i < r.Length; i++) r[i] = Vector3.zero;
            float A = StrideAngle(d.kind) * Mathf.Clamp01(p.speed01);
            float idle = S(p.clock * 2.2f) * 1.5f;
            bool runner = d.kind == EnemyKind.Kosucu, shield = d.kind == EnemyKind.Kalkanli, magnet = d.kind == EnemyKind.Miknatisli;

            Leg(r, Bone.LegL, Bone.ShinL, p.phase, A, runner ? 75f : 38f);
            Leg(r, Bone.LegR, Bone.ShinR, p.phase + Mathf.PI, A, runner ? 75f : 38f);
            float swing = S(p.phase);
            Set(r, Bone.Hips, 0f, -swing * A * 0.15f, 0f);
            Set(r, Bone.Torso, (runner ? 16f : 6f) * p.speed01 + 3f + idle, swing * A * 0.3f, 0f);
            Set(r, Bone.Head, -(runner ? 12f : 4f) * p.speed01, -swing * A * 0.15f, 0f);
            float elbow = runner ? -30f - 55f * p.speed01 : -30f;
            Set(r, Bone.ArmL, swing * A * 0.95f + 4f, 0f, -7f); Set(r, Bone.ForeL, elbow, 0f, 0f);
            Set(r, Bone.ArmR, -swing * A * 0.95f + 4f, 0f, 7f); Set(r, Bone.ForeR, elbow, 0f, 0f);
            if (shield) { Set(r, Bone.ArmL, -48f, 22f, 0f); Set(r, Bone.ForeL, -38f, 20f, 0f); Set(r, Bone.Shield, S(p.phase * 2f) * 2f * p.speed01, 0f, S(p.phase) * 2f * p.speed01); }
            if (magnet)
            {
                Set(r, Bone.ArmL, -58f + idle * 2f, 0f, -6f); Set(r, Bone.ForeL, -24f, 0f, 0f);
                Set(r, Bone.ArmR, -58f - idle * 2f, 0f, 6f); Set(r, Bone.ForeR, -24f, 0f, 0f);
                Set(r, Bone.Torso, 5f, 0f, swing * 5f * p.speed01);
            }

            switch (p.state)
            {
                case PoseState.Windup:
                {
                    float k = Ease(p.t * 1.4f);
                    Crouch(r, 16f * k, 22f * k);
                    if (magnet)
                    {
                        float shake = S(p.clock * 60f) * 3f * k;   // yuklenme titresimi
                        Set(r, Bone.Torso, -12f * k, 0f, shake);
                        Set(r, Bone.ArmL, -58f - 30f * k + shake, 14f * k, 0f); Set(r, Bone.ArmR, -58f - 30f * k - shake, -14f * k, 0f);
                    }
                    else
                    {
                        Set(r, Bone.Torso, -10f * k, 32f * k, 0f);
                        Set(r, Bone.ArmR, -150f * k, 0f, 18f * k); Set(r, Bone.ForeR, -30f - 55f * k, 0f, 0f);
                        if (runner) { Set(r, Bone.ArmL, -55f * k, 0f, -12f); Set(r, Bone.ForeL, -50f, 0f, 0f); }
                    }
                    break;
                }
                case PoseState.Strike:
                {
                    float k = 1f - Ease(p.t);   // vurus aninda tam, sonra toparlanir
                    Crouch(r, 26f * k, 24f * k);
                    if (magnet) { Set(r, Bone.Torso, -20f * k, 0f, 0f); Set(r, Bone.ArmL, -70f - 22f * k, 0f, -6f); Set(r, Bone.ArmR, -70f - 22f * k, 0f, 6f); }
                    else
                    {
                        Set(r, Bone.Torso, 30f * k + 4f, -38f * k, 0f);
                        Set(r, Bone.ArmR, -78f * k, -14f * k, 0f); Set(r, Bone.ForeR, -10f - 20f * (1f - k), 0f, 0f);
                    }
                    break;
                }
                case PoseState.Stumble:
                {
                    // Govde yokus yukari yaslanir, kollar savrulur, ayaklar tutunmaya calisir
                    float c = p.clock;
                    Set(r, Bone.Hips, -14f * p.slide.y, 0f, 14f * p.slide.x);
                    Set(r, Bone.Torso, -24f * p.slide.y + S(c * 9f) * 8f, S(c * 7f) * 14f, 24f * p.slide.x);
                    Set(r, Bone.Head, 12f, S(c * 5f) * 18f, 0f);
                    Set(r, Bone.ArmL, -40f + S(c * 13f) * 55f, 0f, -75f + S(c * 11f) * 25f); Set(r, Bone.ForeL, -35f, 0f, 0f);
                    Set(r, Bone.ArmR, -40f + S(c * 12f + 2f) * 55f, 0f, 75f + S(c * 10f + 1f) * 25f); Set(r, Bone.ForeR, -35f, 0f, 0f);
                    Leg(r, Bone.LegL, Bone.ShinL, c * 17f, 24f, 40f); Leg(r, Bone.LegR, Bone.ShinR, c * 17f + Mathf.PI, 24f, 40f);
                    r[(int)Bone.LegL].z = -12f; r[(int)Bone.LegR].z = 12f;
                    break;
                }
                case PoseState.Fall:
                {
                    float c = p.clock;
                    Set(r, Bone.Hips, 18f + S(c * 4f) * 10f, 0f, S(c * 3f) * 12f);
                    Set(r, Bone.Torso, -16f, S(c * 6f) * 12f, 0f); Set(r, Bone.Head, -24f, 0f, 0f);
                    Set(r, Bone.ArmL, -150f + S(c * 15f) * 35f, 0f, -25f); Set(r, Bone.ForeL, -25f, 0f, 0f);
                    Set(r, Bone.ArmR, -150f + S(c * 15f + 2.4f) * 35f, 0f, 25f); Set(r, Bone.ForeR, -25f, 0f, 0f);
                    Leg(r, Bone.LegL, Bone.ShinL, c * 13f, 42f, 60f); Leg(r, Bone.LegR, Bone.ShinR, c * 13f + Mathf.PI, 42f, 60f);
                    break;
                }
                case PoseState.Limp:   // devrilen kalkanli: govdeyi fizik dondurur, uzuvlar gevser
                    Set(r, Bone.Torso, -8f, 0f, 0f); Set(r, Bone.Head, S(p.clock * 6f) * 12f, 0f, 0f);
                    Set(r, Bone.ArmL, -95f + S(p.clock * 9f) * 18f, 0f, -30f); Set(r, Bone.ArmR, -110f + S(p.clock * 8f + 1f) * 25f, 0f, 35f);
                    Set(r, Bone.LegL, -18f + S(p.clock * 7f) * 14f, 0f, -10f); Set(r, Bone.LegR, -10f - S(p.clock * 7f) * 14f, 0f, 10f);
                    Set(r, Bone.ShinL, 24f, 0f, 0f); Set(r, Bone.ShinR, 30f, 0f, 0f);
                    break;
                case PoseState.Dying:
                {
                    float buckle = Ease(p.t * 2.2f), drop = p.t * p.t;   // once dizler cozulur, sonra govde devrilir
                    drop = Mathf.Clamp01(drop * 1.6f);
                    Set(r, Bone.Hips, -86f * drop, 0f, 6f * drop);
                    Set(r, Bone.Torso, -10f * buckle * (1f - drop), 8f * buckle, 0f); Set(r, Bone.Head, -22f * buckle * (1f - drop), 14f * drop, 0f);
                    Set(r, Bone.ArmL, -35f * buckle * (1f - drop), 0f, -58f * buckle); Set(r, Bone.ForeL, -18f, 0f, 0f);
                    Set(r, Bone.ArmR, -45f * buckle * (1f - drop), 0f, 66f * buckle); Set(r, Bone.ForeR, -12f, 0f, 0f);
                    float knee = 62f * buckle * (1f - 0.55f * drop);
                    Set(r, Bone.LegL, -knee * 0.5f, 0f, -7f); Set(r, Bone.ShinL, knee, 0f, 0f);
                    Set(r, Bone.LegR, -knee * 0.35f, 0f, 9f); Set(r, Bone.ShinR, knee * 0.7f, 0f, 0f);
                    break;
                }
            }
            r[(int)Bone.Torso] += new Vector3(p.flinch.y * 28f, 0f, -p.flinch.x * 28f);
            r[(int)Bone.Head] += new Vector3(p.flinch.y * 22f, 0f, -p.flinch.x * 22f);
        }

        /// <summary>Kalca yuksekligi: en alttaki ayak tam zemine basacak sekilde hesaplanir.</summary>
        public static float HipHeight(RigDef d, Vector3[] r, PoseState st, float t)
        {
            float a = LegReach(d, r[(int)Bone.LegL].x, r[(int)Bone.ShinL].x), b = LegReach(d, r[(int)Bone.LegR].x, r[(int)Bone.ShinR].x);
            float y = Mathf.Max(a, b);
            if (st == PoseState.Dying) y = Mathf.Lerp(y, 0.17f * d.hip / 0.48f, Mathf.Clamp01(t * t * 1.6f));
            return y;
        }

        /// <summary>Kalkanin govdeye uzakligi: olunce govdenin ustune coker, havada kalmaz.</summary>
        public static Vector3 ShieldPivot(RigDef d, PoseState st, float t)
        {
            Vector3 v = d.pivot[(int)Bone.Shield];
            if (st == PoseState.Dying) v.z = Mathf.Lerp(v.z, 0.24f, Mathf.Clamp01(t * t * 1.6f));
            return v;
        }

        static float LegReach(RigDef d, float hipX, float kneeX)
        {
            return Mathf.Cos(hipX * Mathf.Deg2Rad) * d.thigh + Mathf.Cos((hipX + kneeX) * Mathf.Deg2Rad) * d.shin;
        }

        static void Leg(Vector3[] r, Bone leg, Bone shin, float ph, float amp, float knee)
        {
            Set(r, leg, -amp * S(ph), 0f, 0f);
            Set(r, shin, 6f + knee * Mathf.Clamp01(amp / 25f) * Mathf.Max(0f, Mathf.Cos(ph)), 0f, 0f);   // one savrulurken diz bukulur
        }

        static void Crouch(Vector3[] r, float spread, float bend)
        {
            Set(r, Bone.LegL, -spread - bend * 0.5f, 0f, -6f); Set(r, Bone.ShinL, bend, 0f, 0f);
            Set(r, Bone.LegR, spread - bend * 0.5f, 0f, 6f); Set(r, Bone.ShinR, bend, 0f, 0f);
        }

        static void Set(Vector3[] r, Bone j, float x, float y, float z) { r[(int)j] = new Vector3(x, y, z); }
    }

    /// <summary>Silahin goruntu pozu: geri tepme, dolum, yurume salinimi, silah degistirme.</summary>
    public static class GunPose
    {
        /// <param name="reload">0..1 dolum ilerlemesi, dolum yoksa -1</param>
        /// <param name="recoil">1 = atis ani, 0 = dinlenme</param>
        /// <param name="raise">0 = asagida (degistirme), 1 = hazir</param>
        public static void Eval(bool shotgun, float reload, float recoil, float raise, float bobPhase, float move, out Vector3 pos, out Vector3 rot, out Vector3 mag)
        {
            pos = new Vector3(Mathf.Sin(bobPhase) * 0.012f * move, -Mathf.Abs(Mathf.Cos(bobPhase)) * 0.014f * move, 0f);
            rot = new Vector3(0f, 0f, Mathf.Sin(bobPhase) * 1.4f * move);
            mag = Vector3.zero;
            float k = recoil * recoil;
            pos += new Vector3(0f, k * 0.018f, -k * (shotgun ? 0.13f : 0.06f));
            rot.x -= k * (shotgun ? 16f : 11f);
            float low = 1f - Mathf.Clamp01(raise);
            pos.y -= low * 0.3f; rot.x += low * 45f;
            if (reload >= 0f)
            {
                float env = Mathf.Clamp01(Mathf.Min(reload * 6f, (1f - reload) * 6f));
                rot += new Vector3(-14f, -10f, 26f) * env;
                pos += new Vector3(-0.05f, 0.02f, -0.03f) * env;
                if (shotgun)
                {
                    float pump = Mathf.Abs(Mathf.Sin(reload * Mathf.PI * 5f)) * env;   // bes fisek, bes hareket
                    mag = new Vector3(0f, 0f, -0.1f * pump);
                    pos.y -= 0.01f * pump;
                }
                else mag = new Vector3(0f, -0.35f * Mathf.Clamp01(Mathf.Min((reload - 0.12f) * 5f, (0.75f - reload) * 5f)), 0f);   // sarjor cikar, yenisi girer
            }
            else if (shotgun) mag = new Vector3(0f, 0f, -0.1f * Mathf.Sin(Mathf.Clamp01((1f - recoil) * 1.2f) * Mathf.PI) * (recoil > 0.001f ? 1f : 0f));
        }
    }

    public static class Waves
    {
        public const float MaxHeight = 0.85f;
        public static float Height(float x, float z, float t)
        {
            return Mathf.Sin(x * 0.16f + t * 0.9f) * 0.38f + Mathf.Sin(z * 0.23f - t * 1.15f + x * 0.07f) * 0.29f + Mathf.Sin((x + z) * 0.41f + t * 1.9f) * 0.18f;
        }
    }

    /// <summary>Simsek: tek, yumusak darbe. Ardisik yanip sonme yok (isiga duyarli oyuncular icin).</summary>
    public static class Lightning
    {
        public const float Duration = 0.7f;
        public static float Curve(float t)
        {
            if (t < 0f || t > Duration) return 0f;
            return t < 0.12f ? t / 0.12f : Mathf.Pow(1f - (t - 0.12f) / (Duration - 0.12f), 2f);
        }
    }
}
