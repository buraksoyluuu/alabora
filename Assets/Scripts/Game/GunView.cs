using UnityEngine;

namespace Alabora
{
    /// <summary>Kamerayla gelen silah ve eller: geri tepme, dolum, degistirme, yurume salinimi.</summary>
    public class GunView : SilahView
    {
        readonly Transform root;
        readonly Transform[] guns = new Transform[2], moving = new Transform[2];
        readonly Vector3 rest = new Vector3(0.17f, -0.17f, 0.46f);
        float recoil, raise = 1f, bob, move;
        int shown;

        public GunView(Transform cam)
        {
            root = new GameObject("Silah").transform;
            root.SetParent(cam, false);
            root.localPosition = rest;
            root.localScale = Vector3.one * 0.85f;
            for (int i = 0; i < 2; i++)
            {
                guns[i] = new GameObject(i == 0 ? "Tabanca" : "Pompali").transform; guns[i].SetParent(root, false);
                moving[i] = new GameObject("Hareketli").transform; moving[i].SetParent(guns[i], false);
            }
            Transform p = guns[0];
            Box(p, 0f, 0.03f, 0.06f, 0.045f, 0.05f, 0.26f, Pal.Metal);
            Box(p, 0f, -0.005f, 0.05f, 0.04f, 0.03f, 0.22f, Pal.Gun);
            Box(p, 0f, 0.065f, 0.17f, 0.01f, 0.018f, 0.015f, Pal.Warn);      // arpacik
            Box(p, 0f, -0.075f, -0.04f, 0.04f, 0.13f, 0.06f, Pal.Gun);
            Box(p, 0f, -0.08f, -0.035f, 0.075f, 0.085f, 0.09f, Pal.Glove);   // el
            Box(p, 0.03f, -0.16f, -0.22f, 0.085f, 0.09f, 0.32f, Pal.Heli);   // on kol
            Box(moving[0], 0f, -0.15f, -0.04f, 0.034f, 0.04f, 0.05f, Pal.Metal);
            Box(moving[0], -0.03f, -0.19f, -0.05f, 0.08f, 0.07f, 0.1f, Pal.Glove);
            Transform s = guns[1];
            Box(s, 0f, 0.03f, 0.3f, 0.035f, 0.035f, 0.62f, Pal.Metal);
            Box(s, 0f, -0.01f, 0.24f, 0.03f, 0.03f, 0.48f, Pal.Gun);
            Box(s, 0f, 0.01f, -0.04f, 0.055f, 0.09f, 0.2f, Pal.Gun);
            Box(s, 0f, -0.05f, -0.2f, 0.05f, 0.1f, 0.2f, Pal.Crate);
            Box(s, 0f, -0.07f, -0.1f, 0.08f, 0.08f, 0.09f, Pal.Glove);
            Box(s, 0.03f, -0.15f, -0.28f, 0.085f, 0.09f, 0.32f, Pal.Heli);
            Box(moving[1], 0f, -0.015f, 0.26f, 0.06f, 0.055f, 0.17f, Pal.Crate);
            Box(moving[1], -0.02f, -0.05f, 0.26f, 0.085f, 0.06f, 0.11f, Pal.Glove);
            Box(moving[1], -0.08f, -0.14f, 0.1f, 0.08f, 0.08f, 0.3f, Pal.Heli);
            Show(0);
        }

        static void Box(Transform t, float x, float y, float z, float sx, float sy, float sz, Color c)
        {
            Prims.Make(PrimitiveType.Cube, "Parca", t, new Vector3(x, y, z), new Vector3(sx, sy, sz), c);
        }

        public override Vector3 Muzzle { get { return guns[shown].TransformPoint(new Vector3(0f, 0.03f, shown == 0 ? 0.22f : 0.64f)); } }
        public override Vector3 Eject { get { return guns[shown].TransformPoint(new Vector3(0.03f, 0.05f, 0f)); } }
        public override void SetVisible(bool v) { root.gameObject.SetActive(v); }

        public override void Reset(int weapon) { recoil = 0f; raise = 1f; bob = 0f; move = 0f; Show(weapon == 1 ? 1 : 0); SetVisible(true); }
        void Show(int i) { shown = i; guns[0].gameObject.SetActive(i == 0); guns[1].gameObject.SetActive(i == 1); }
        public override void Swap(int i) { Show(i == 1 ? 1 : 0); raise = 0f; }
        public override void Fire() { recoil = 1f; }

        public override void Tick(WeaponModel w, float speed01, bool sway, bool aim, float dt)
        {
            recoil = Mathf.MoveTowards(recoil, 0f, dt * (shown == 0 ? 7f : 1.8f));
            raise = Mathf.MoveTowards(raise, 1f, dt * 4.5f);
            move = Mathf.MoveTowards(move, sway ? speed01 : 0f, dt * 5f);
            bob = Mathf.Repeat(bob + dt * 9f, Mathf.PI * 2f);
            Vector3 pos, rot, mag;
            GunPose.Eval(shown == 1, w.Reloading ? 1f - w.ReloadLeft / w.cfg.reloadSeconds : -1f, recoil, raise, bob, move, out pos, out rot, out mag);
            root.localPosition = rest + pos;
            root.localRotation = Quaternion.Euler(rot.x, rot.y, rot.z);
            moving[shown].localPosition = mag;
        }
    }
}
