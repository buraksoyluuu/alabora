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
            if (n > 1) g.ui.hud.Basari("PATLAMA x" + n); if (g.ozel != null) g.ozel.PatlamaOldu(p, R, hasar);
            if (od < R * 0.7f && k != Kaynak.Dron) g.player.Damage(Mathf.Lerp(30f, 10f, od / (R * 0.7f)) * g.HasarK, p);
            for (int i = 0; i < g.level.barrels.Count; i++) { Barrel b = g.level.barrels[i]; if (b != kendisi && b.sandik && b.gameObject.activeSelf && (b.transform.position - p).magnitude < R) { b.Kir(true); continue; } if (b != kendisi && b.patlar && b.gameObject.activeSelf && (b.transform.position - p).magnitude < R) b.Tutustur(); }
            return n;
        }
    }

    /// <summary>
    /// El bombasi: gercek fizikle ucar, seker ve YATAN GUVERTEDE YUVARLANIR (yercekimi gemiyle birlikte doner).
    /// Ayni kural havadaki yol cizgisine de uygulanir; gordugun yay bombanin gidecegi yaydir.
    /// </summary>
    public class ElBombasi : MonoBehaviour
    {
        public const float Fitil = 2.4f, Alan = 4f, Guc = 160f, EnUzak = 22f, DususSonra = 0.7f;
        Rigidbody rb; float t, havada; Vector3 hedef; bool dronun, indi; Transform kor;

        /// <summary>Baktigin yer hedeftir: duvara bakarsan dibine, askere bakarsan ayagina. En cok EnUzak metre.</summary>
        public static Vector3 Hedef(GameRoot g, Vector3 goz, Vector3 yon)
        {
            float en = 4.5f; Enemy sec = null;
            for (int i = 0; i < g.enemies.Count; i++) { Enemy e = g.enemies[i]; if (!e.Alive) continue; Vector3 v = e.Center - goz; float a = Vector3.Angle(yon, v); if (a >= en || v.magnitude > EnUzak || Physics.Linecast(goz, e.Center, Layers.LevelMask)) continue; en = a; sec = e; }
            if (sec != null) return sec.transform.position;
            Vector3 yatay = new Vector3(yon.x, 0f, yon.z).normalized, h = goz + yatay * EnUzak; RaycastHit k;
            if (Physics.Raycast(goz, yon, out k, 60f, Layers.LevelMask)) { if (k.normal.y > 0.6f) h = k.point; else h = k.point + new Vector3(k.normal.x, 0f, k.normal.z).normalized * 0.4f; }
            Vector3 d = h - goz; d.y = 0f; if (d.magnitude > EnUzak) { h = goz + d.normalized * EnUzak; h.y = goz.y; }
            if (Physics.Raycast(h + Vector3.up * 0.3f, Vector3.down, out k, 30f, Layers.LevelMask)) return k.point; h.y = goz.y - 1.6f; return h;
        }
        /// <summary>Hedefe tam varan hiz. Yol kapaliysa daha yuksekten asirtir. sure: havada kalacagi saniye.</summary>
        public static Vector3 HedefHiz(Vector3 o, Vector3 h, out float sure)
        {
            Vector3 d = h - o; float t0 = Mathf.Clamp(new Vector2(d.x, d.z).magnitude / 15f, 0.45f, 1.45f), t = t0;
            for (int i = 0; i < 4; i++) { if (YolAcik(o, h, t)) { sure = t; return HizIcin(o, h, t); } t *= 1.28f; } sure = t0; return HizIcin(o, h, t0);
        }
        static Vector3 HizIcin(Vector3 o, Vector3 h, float t) { return (h - o) / t - Physics.gravity * (0.5f * t); }
        static bool YolAcik(Vector3 o, Vector3 h, float t) { Vector3 v = HizIcin(o, h, t), once = o; for (int i = 1; i <= 10; i++) { Vector3 q = Yol(o, v, t * i / 10f * 0.96f); Vector3 u = q - once; RaycastHit k; if (Physics.SphereCast(once, 0.13f, u.normalized, out k, u.magnitude, Layers.LevelMask) && (k.point - h).magnitude > 0.7f) return false; once = q; } return true; }
        /// <summary>Atis yayi: s saniye sonraki yer.</summary>
        public static Vector3 Yol(Vector3 o, Vector3 v, float s) { return o + v * s + Physics.gravity * (0.5f * s * s); }

        public static ElBombasi At(GameRoot g, Vector3 p, Vector3 hiz, bool dron = false, float fitil = Fitil)
        {
            GameObject go = new GameObject(dron ? "DronBombasi" : "ElBombasi"); go.transform.SetParent(g.level.root.transform, false); go.transform.position = p; go.layer = Layers.Player;
            SphereCollider c = go.AddComponent<SphereCollider>(); c.radius = 0.09f; PhysicsMaterial m = new PhysicsMaterial("Bomba"); m.dynamicFriction = 0.35f; m.staticFriction = 0.35f; m.bounciness = dron ? 0.32f : 0.05f; c.sharedMaterial = m; Physics.IgnoreCollision(c, g.player.GetComponent<Collider>()); if (!dron) { for (int i = 0; i < g.level.barrels.Count; i++) { Collider vc = g.level.barrels[i].GetComponent<Collider>(); if (vc != null) Physics.IgnoreCollision(c, vc); } for (int i = 0; i < g.enemies.Count; i++) { Collider ec = g.enemies[i].GetComponent<Collider>(); if (ec != null) Physics.IgnoreCollision(c, ec); } }   // yoldaki asker ya da kayan varil bombayi sektirmez, cizilen yere duser
            ElBombasi b = go.AddComponent<ElBombasi>(); b.rb = go.AddComponent<Rigidbody>(); b.rb.mass = 0.4f; b.rb.angularDamping = 0.4f; b.rb.linearVelocity = hiz; b.rb.angularVelocity = new Vector3(9f, 3f, 5f); b.rb.interpolation = RigidbodyInterpolation.Interpolate; b.rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; b.dronun = dron; b.t = dron ? 6f : fitil;
            if (Gercek.Var) { Transform t = Gercek.Koy("bomba", go.transform, SilahModel.Kapla("el_parca", "parca", 1.6f, Cephane.Ilk(GiysiTur.Kaplama))).transform; t.localScale = Vector3.one * (dron ? 3.2f : 2.1f); b.kor = Gercek.Dortgen("Kor", go.transform, "isilti", true, new Color(1f, 0.35f, 0.12f, 1f)).transform; b.kor.localScale = Vector3.one * 0.7f; b.kor.gameObject.AddComponent<Parilti>().yanip = 0.34f; }
            else Prims.Make(PrimitiveType.Sphere, "Govde", go.transform, Vector3.zero, Vector3.one * 0.2f, Pal.EnemyDark);
            if (!dron) { b.havada = fitil - DususSonra; b.hedef = Yol(p, hiz, b.havada); }
            return b;
        }
        // Dalga ucus sirasinda yercekimini cevirir: bomba yine de gosterilen yere iner
        void FixedUpdate() { if (dronun || indi || havada <= 0f) return; havada -= Time.fixedDeltaTime; if (havada > 0.08f) rb.linearVelocity = HizIcin(rb.position, hedef, havada); }

        void Update()
        {
            GameRoot g = GameRoot.I; if (g == null || g.level == null) return; t -= Time.deltaTime;
            if (g.world.HeightAboveSea(transform.position) < 0f || transform.position.y < -60f) { g.fx.Splash(transform.position, -g.world.GravityDir, 0.7f); g.audioHub.Play(Sfx.Splash, 0.3f); Destroy(gameObject); return; }
            if (t <= 0f) Patlat(g);
        }
        void Patlat(GameRoot g) { Vector3 p = transform.position; gameObject.SetActive(false); Destroy(gameObject); Patlama.Yap(g, p + Vector3.up * 0.2f, Alan + g.player.donanim.patlamaAlan * 0.6f, Guc * g.player.donanim.patlamaHasar, 11f, dronun ? Kaynak.Dron : Kaynak.Bomba); }
        void OnCollisionEnter(Collision c)
        {
            GameRoot g = GameRoot.I; if (g == null || g.level == null) return; if (dronun) { Patlat(g); return; } if (!indi && c.contactCount > 0 && c.GetContact(0).normal.y < 0.5f) havada = 0f; else if (!indi) { indi = true; rb.linearVelocity = rb.angularVelocity = Vector3.zero; rb.linearDamping = 4f; rb.angularDamping = 6f; }   // yayin gosterdigi yerde kalir; gemi yatarsa oradan yuvarlanir
            if (c.relativeVelocity.magnitude > 1.5f) g.audioHub.Play(Sfx.Block, Mathf.Clamp01(c.relativeVelocity.magnitude / 12f) * 0.35f);
        }
    }
}
