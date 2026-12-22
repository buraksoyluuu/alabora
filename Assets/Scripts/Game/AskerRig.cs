using UnityEngine;

namespace Alabora
{
    /// <summary>Dusman govdesinin ortak yuzu: sade (kutulu) ve gercekci govde ayni kurallarla surulur.</summary>
    public abstract class RigBase
    {
        public abstract void Reset(float phase);
        public abstract void Flinch(Vector3 localDir, float amount);
        public abstract void Tick(PoseState st, float t, float speed, float maxSpeed, Vector2 slide, float dt);
        public virtual void FootBroken(bool v) { }
        public virtual void ShieldBroken(bool v) { }
        public virtual Vector3 Muzzle(Transform t, float h) { return t.TransformPoint(new Vector3(0f, h * 0.55f, 0.6f)); }
    }

    /// <summary>Gercek hareket yakalamayla oynayan asker govdesi.</summary>
    public class AskerRig : RigBase
    {
        readonly Oynatici o;
        readonly Transform model, golge;
        readonly GameObject kalkan; readonly GameObject[] bot = new GameObject[2];
        Vector2 sarsil; float egilY, egilX;
        PoseState son; Vector3 silahP; Quaternion silahQ; float yan = 1f;
        const float KosuHizi = 3.77f;   // klip 1 hizda oynarken m/sn

        public AskerRig(EnemyKind kind, EnemyCfg c, Transform root)
        {
            model = new GameObject("Model").transform; model.SetParent(root, false);
            float s = kind == EnemyKind.Miknatisli ? 1.1f : (kind == EnemyKind.Kalkanli ? 1.04f : 1f);
            model.localScale = kind == EnemyKind.Miknatisli ? new Vector3(1.2f, s, 1.2f) : Vector3.one * s;
            o = Gercek.Govde("asker", "asker_anim", model, Gercek.Asker((int)kind));
            GameObject g = Gercek.Dortgen("Golge", root, "leke", false, new Color(0f, 0f, 0f, 0.62f));
            golge = g.transform; golge.localRotation = Quaternion.Euler(90f, 0f, 0f); golge.localScale = new Vector3(1.25f, 1.25f, 1f); golge.localPosition = new Vector3(0f, 0.02f, 0f);
            if (kind == EnemyKind.Kalkanli)
            {
                kalkan = new GameObject("Kalkan"); kalkan.transform.SetParent(model, false); kalkan.transform.localPosition = new Vector3(0.02f, 1.02f, 0.62f);
                for (int i = -1; i <= 1; i++)
                {
                    GameObject p = Prims.Make(PrimitiveType.Cube, "Levha", kalkan.transform, new Vector3(i * 0.2f, 0f, -Mathf.Abs(i) * 0.045f), new Vector3(0.215f, 1.25f, 0.025f), Pal.Gun);
                    p.transform.localRotation = Quaternion.Euler(0f, i * 24f, 0f);
                }
                Prims.Make(PrimitiveType.Cube, "Cam", kalkan.transform, new Vector3(0f, 0.38f, 0.008f), new Vector3(0.2f, 0.14f, 0.025f), Pal.Metal);
                Prims.Make(PrimitiveType.Cube, "Serit", kalkan.transform, new Vector3(0f, -0.2f, 0.01f), new Vector3(0.2f, 0.05f, 0.025f), Pal.Warn);
            }
            if (kind == EnemyKind.Miknatisli)
                for (int i = 0; i < 2; i++)
                {
                    bot[i] = Gercek.Dortgen("BotIsigi", root, "isilti", true, new Color(0.25f, 0.65f, 1f, 1f));
                    bot[i].transform.localPosition = new Vector3(i == 0 ? -0.16f : 0.16f, 0.16f, 0.12f); bot[i].transform.localScale = Vector3.one * 0.7f; bot[i].AddComponent<Parilti>();
                }
        }

        public override void Reset(float phase)
        {
            sarsil = Vector2.zero; egilX = egilY = 0f; son = PoseState.Move;
            o.Gec("kosu", 0f, true); o.zaman = phase; o.Ilerle(0f, 1f);
            model.localRotation = Quaternion.identity; model.localPosition = Vector3.zero;
            FootBroken(false);
        }

        public override void FootBroken(bool v) { for (int i = 0; i < 2; i++) if (bot[i] != null) bot[i].SetActive(!v); }

        public override void ShieldBroken(bool v) { if (kalkan != null) kalkan.SetActive(!v); }

        public override void Flinch(Vector3 d, float a) { sarsil = Vector2.ClampMagnitude(sarsil + new Vector2(d.x, d.z) * a, 1f); }

        public override Vector3 Muzzle(Transform t, float h) { return model.TransformPoint(new Vector3(0.09f, 1.45f, 0.85f)); }

        public override void Tick(PoseState st, float t, float speed, float maxSpeed, Vector2 slide, float dt)
        {
            sarsil = Vector2.MoveTowards(sarsil, Vector2.zero, dt * 4f);
            float hiz = 1f, hx = 0f, hy = 0f, y = 0f; bool ucar = false;
            switch (st)
            {
                case PoseState.Dying:
                    if (son != st) { Transform s0 = o.kemik[o.set.kemik - 1]; silahP = s0.position; silahQ = s0.rotation; yan = Random.value < 0.5f ? -1f : 1f; }
                    o.Gec("dus", 0.14f, son != st);
                    hiz = 0.35f; y = t * t * (3f - 2f * t); break;
                case PoseState.Stumble: case PoseState.Limp:
                    o.Gec("sendele", 0.15f, false); hiz = 1.7f; hx = slide.x * 24f; hy = slide.y * 24f; break;
                case PoseState.Fall:
                    o.Gec("sendele", 0.1f, false); hiz = 2.6f; hy = 38f; ucar = true; break;
                case PoseState.Windup: case PoseState.Strike:
                    o.Gec("nisan", 0.14f, false); if (st == PoseState.Strike) hy = -7f * (1f - t); break;
                default:
                    if (speed > 0.5f) { o.Gec("kosu", 0.16f, false); hiz = Mathf.Clamp(speed / KosuHizi, 0.45f, 1.5f); }
                    else o.Gec("nisan", 0.2f, false);
                    break;
            }
            son = st;
            o.Ilerle(dt, hiz);
            float k = 1f - Mathf.Exp(-9f * dt);
            egilX = Mathf.Lerp(egilX, hx + sarsil.x * 16f, k); egilY = Mathf.Lerp(egilY, hy + sarsil.y * 16f, k);
            // Yigilma: dizler cozulur, govde geriye devrilir
            model.localRotation = Quaternion.Euler(egilY - y * 88f, 0f, -egilX);
            model.localRotation *= Quaternion.Euler(0f, 0f, st == PoseState.Dying ? yan * y * 14f : 0f);
            model.localPosition = new Vector3(0f, y * 0.13f, y * 0.35f);
            if (st == PoseState.Dying)   // tufek elden kayip yana duser
            {
                Transform s0 = o.kemik[o.set.kemik - 1], r0 = model.parent; float u = Mathf.Clamp01(t * 1.35f);
                Vector3 yer = r0.TransformPoint(new Vector3(yan * 0.75f, 0.05f, 0.35f));
                s0.position = Vector3.Lerp(silahP, yer, u) + Vector3.up * (Mathf.Sin(u * Mathf.PI) * 0.12f - (1f - u) * u * 0.3f);
                s0.rotation = Quaternion.Slerp(silahQ, r0.rotation * Quaternion.Euler(0f, yan * 55f, yan * 90f), u);
            }
            if (golge.gameObject.activeSelf == ucar) golge.gameObject.SetActive(!ucar);
        }
    }
}
