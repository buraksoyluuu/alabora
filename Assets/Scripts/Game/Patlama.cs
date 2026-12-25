using UnityEngine;

namespace Alabora
{
    /// <summary>Dusmani kimin indirdigi: gorev ve puan sayaci icin.</summary>
    public enum Kaynak { Silah, Varil, Bomba, Dron }

    /// <summary>Varil, el bombasi, bombaatar ve dron bombasi ayni kurali kullanir: yakinda agir hasar, uzakta savurma.</summary>
    public static class Patlama
    {
        public static int Yap(GameRoot g, Vector3 p, float R, float hasar, float itme, Kaynak k, Barrel kendisi = null)
        {
            g.fx.Patla(p); g.audioHub.PlayUzak(Sfx.Patlama, Mathf.Max(0f, (p - g.player.transform.position).magnitude - 6f)); float od = (g.player.AimPoint - p).magnitude; g.player.Sars(Mathf.Lerp(1.3f, 0.3f, od / 14f)); g.Haptic(2); int n = 0;
            for (int i = g.enemies.Count - 1; i >= 0; i--)
            {
                if (i >= g.enemies.Count) continue; Enemy e = g.enemies[i]; if (!e.Alive) continue;
                Vector3 v = e.Center - p; float d = v.magnitude; if (d > R) continue;
                v.y = 0f; e.Savrul(v.normalized * Mathf.Lerp(itme, itme * 0.45f, d / R) + Vector3.up * 3.5f, Mathf.Lerp(hasar, hasar * 0.3f, d / R), k); n++;
            }
            if (n > 1) g.ui.hud.Buyuk("PATLAMA x" + n, 1.1f); if (g.ozel != null) g.ozel.PatlamaOldu(p, R, hasar);
            if (od < R * 0.7f && k != Kaynak.Dron) g.player.Damage(Mathf.Lerp(30f, 10f, od / (R * 0.7f)) * g.HasarK, p);
            for (int i = 0; i < g.level.barrels.Count; i++) { Barrel b = g.level.barrels[i]; if (b != kendisi && b.patlar && b.gameObject.activeSelf && (b.transform.position - p).magnitude < R) b.Tutustur(); }
            return n;
        }
    }

    /// <summary>
    /// El bombasi: gercek fizikle ucar, seker ve YATAN GUVERTEDE YUVARLANIR (yercekimi gemiyle birlikte doner).
    /// Ayni kural havadaki yol cizgisine de uygulanir; gordugun yay bombanin gidecegi yaydir.
    /// </summary>
    public class ElBombasi : MonoBehaviour
    {
        public const float Fitil = 2.4f, Hiz = 11.5f, Alan = 4f, Guc = 160f; const float Yukari = 0.34f;
        Rigidbody rb; float t; bool dronun; Transform kor;

        public static Vector3 IlkHiz(Vector3 yon) { return (yon + Vector3.up * Yukari).normalized * Hiz; }
        /// <summary>Atis yayi: s saniye sonraki yer.</summary>
        public static Vector3 Yol(Vector3 o, Vector3 v, float s) { return o + v * s + Physics.gravity * (0.5f * s * s); }

        public static ElBombasi At(GameRoot g, Vector3 p, Vector3 hiz, bool dron = false)
        {
            GameObject go = new GameObject(dron ? "DronBombasi" : "ElBombasi"); go.transform.SetParent(g.level.root.transform, false); go.transform.position = p; go.layer = Layers.Player;
            SphereCollider c = go.AddComponent<SphereCollider>(); c.radius = 0.09f; PhysicsMaterial m = new PhysicsMaterial("Bomba"); m.dynamicFriction = 0.35f; m.staticFriction = 0.35f; m.bounciness = 0.32f; c.sharedMaterial = m; Physics.IgnoreCollision(c, g.player.GetComponent<Collider>());
            ElBombasi b = go.AddComponent<ElBombasi>(); b.rb = go.AddComponent<Rigidbody>(); b.rb.mass = 0.4f; b.rb.angularDamping = 0.4f; b.rb.linearVelocity = hiz; b.rb.angularVelocity = new Vector3(9f, 3f, 5f); b.rb.interpolation = RigidbodyInterpolation.Interpolate; b.rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; b.dronun = dron; b.t = dron ? 6f : Fitil;
            if (Gercek.Var) { Transform t = Gercek.Koy("bomba", go.transform, SilahModel.Kapla("el_parca", "parca", 1.6f, Cephane.Ilk(GiysiTur.Kaplama))).transform; t.localScale = Vector3.one * (dron ? 3.2f : 2.1f); b.kor = Gercek.Dortgen("Kor", go.transform, "isilti", true, new Color(1f, 0.35f, 0.12f, 1f)).transform; b.kor.localScale = Vector3.one * 0.7f; b.kor.gameObject.AddComponent<Parilti>().yanip = 0.34f; }
            else Prims.Make(PrimitiveType.Sphere, "Govde", go.transform, Vector3.zero, Vector3.one * 0.2f, Pal.EnemyDark);
            return b;
        }

        void Update()
        {
            GameRoot g = GameRoot.I; if (g == null || g.level == null) return; t -= Time.deltaTime;
            if (g.world.HeightAboveSea(transform.position) < 0f || transform.position.y < -60f) { g.fx.Splash(transform.position, -g.world.GravityDir, 0.7f); g.audioHub.Play(Sfx.Splash, 0.3f); Destroy(gameObject); return; }
            if (t <= 0f) Patlat(g);
        }
        void Patlat(GameRoot g) { Vector3 p = transform.position; gameObject.SetActive(false); Destroy(gameObject); Patlama.Yap(g, p + Vector3.up * 0.2f, Alan + g.player.donanim.patlamaAlan * 0.6f, Guc * g.player.donanim.patlamaHasar, 11f, dronun ? Kaynak.Dron : Kaynak.Bomba); }
        void OnCollisionEnter(Collision c)
        {
            GameRoot g = GameRoot.I; if (g == null || g.level == null) return; if (dronun) { Patlat(g); return; }
            if (c.relativeVelocity.magnitude > 1.5f) g.audioHub.Play(Sfx.Block, Mathf.Clamp01(c.relativeVelocity.magnitude / 12f) * 0.35f);
        }
    }
}
