using UnityEngine;

namespace Alabora
{
    /// <summary>Kodla kurulan eklemli govde. Pozlar Core/Rig.cs icinde hesaplanir, burada yumusatilip uygulanir.</summary>
    public class EnemyRig : RigBase
    {
        public readonly RigDef def;
        public readonly MeshRenderer[] feet = new MeshRenderer[2];
        readonly Transform[] joints = new Transform[RigDef.Count];
        readonly Vector3[] target = new Vector3[RigDef.Count], current = new Vector3[RigDef.Count];
        PoseInput p;
        float hipY;

        public EnemyRig(EnemyKind kind, EnemyCfg cfg, Transform root)
        {
            def = RigDef.Build(kind, cfg);
            for (int i = 0; i < RigDef.Count; i++)
            {
                Transform t = new GameObject(((Bone)i).ToString()).transform;
                t.SetParent(RigDef.Parent[i] < 0 ? root : joints[RigDef.Parent[i]], false);
                t.localPosition = def.pivot[i];
                joints[i] = t;
            }
            int f = 0;
            for (int i = 0; i < def.parts.Count; i++)
            {
                RigPart q = def.parts[i];
                GameObject go = Prims.Make(PrimitiveType.Cube, "Parca", joints[(int)q.joint], q.center, q.size, ColorOf(q.color));
                if (q.foot) feet[f++] = go.GetComponent<MeshRenderer>();
            }
            Prims.Shadows(root.gameObject, true, true);
        }

        public override void BotDurum(int kalan, int toplam)
        {
            for (int i = 0; i < feet.Length; i++) if (feet[i] != null) feet[i].sharedMaterial = Prims.Mat(kalan <= 0 || i == 1 && kalan * 2 <= toplam ? Pal.EnemyDark : Pal.Metal);
        }

        static Color ColorOf(RigColor c)
        {
            switch (c)
            {
                case RigColor.Main: return Pal.Enemy;
                case RigColor.Dark: return Pal.EnemyDark;
                case RigColor.Metal: return Pal.Metal;
                case RigColor.Light: return Pal.Foam;
                default: return Pal.Gun;
            }
        }

        public override void Reset(float phase)
        {
            p = new PoseInput(); p.phase = phase; p.clock = phase * 3f;
            Step(PoseState.Move, 0f, Vector2.zero, 10f);
        }

        /// <summary>Isabet: govde merminin gittigi yone savrulur.</summary>
        public override void Flinch(Vector3 localDir, float amount)
        {
            p.flinch = Vector2.ClampMagnitude(p.flinch + new Vector2(localDir.x, localDir.z) * amount, 1f);
        }

        public override void Tick(PoseState st, float t, float speed, float maxSpeed, Vector2 slide, float dt)
        {
            p.clock += dt;
            p.phase = Mathf.Repeat(p.phase + speed * dt * 2f * Mathf.PI / Poses.StrideLength(def), 2f * Mathf.PI);
            p.speed01 = Mathf.MoveTowards(p.speed01, Mathf.Clamp01(speed / maxSpeed), dt * 6f);
            p.flinch = Vector2.MoveTowards(p.flinch, Vector2.zero, dt * 5f);
            Step(st, t, slide, dt);
        }

        void Step(PoseState st, float t, Vector2 slide, float dt)
        {
            p.state = st; p.t = t; p.slide = slide;
            Poses.Eval(def, p, target);
            float k = 1f - Mathf.Exp(-(st == PoseState.Strike ? 40f : 20f) * dt);
            for (int i = 0; i < current.Length; i++)
            {
                current[i] = Vector3.Lerp(current[i], target[i], k);
                joints[i].localRotation = Quaternion.Euler(current[i].x, current[i].y, current[i].z);
            }
            joints[(int)Bone.Shield].localPosition = Poses.ShieldPivot(def, st, t);
            hipY = Mathf.Lerp(hipY, Poses.HipHeight(def, current, st, t), dt > 1f ? 1f : Mathf.Clamp01(k * 1.5f));
            joints[0].localPosition = new Vector3(0f, hipY, 0f);
        }
    }
}
