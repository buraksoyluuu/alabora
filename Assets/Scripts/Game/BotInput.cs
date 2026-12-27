using UnityEngine;

namespace Alabora
{
    /// <summary>Otomatik oyuncu. Testlerde her bolumu oynamak icin kullanilir; gercek girdiyle ayni arayuzden gecer.</summary>
    public class BotInput : IGameInput
    {
        readonly GameRoot g;
        Vector2 move, look, drag;
        bool tiltHeld;
        float strafeSign = 1f, strafeTimer, wobble, fark, egKarar;
        Enemy son; float yon = 1f; bool dur;
        int isSayi; bool isTut; float isGec; float gorT, takT, dolan, dolanYon = 1f; Vector3 takP;
        public static BotKisi Kisi = BotKisi.Olagan;

        public BotInput(GameRoot root) { g = root; }

        public Vector2 Move { get { return move; } }
        public Vector2 ConsumeLook() { Vector2 v = look; look = Vector2.zero; return v; }
        public bool TiltHeld { get { return tiltHeld; } }
        public bool UseSensor { get { return false; } }
        public Vector3 DeviceGravity { get { return new Vector3(0f, -1f, 0f); } }
        public Vector2 TiltDrag { get { return drag; } }
        bool nisan;
        public bool Fire { get { return Kisi.ates && g.player != null && g.player.OnTarget && fark <= 0f; } }
        public bool Aim { get { return nisan; } }
        public bool ConsumeSwap() { return false; }
        public bool ConsumeJump() { return false; }
        public bool ConsumeDron() { return false; }
        float ultraBek; public bool ConsumeUltra() { bool u = ultraBek < 0f; if (u) ultraBek = 0f; return u; }
        /// <summary>Insan gibi: dolunca hemen degil, onunde en az iki dusman (ya da patron) varken basar.</summary>
        void UltraTick(PlayerController p, Enemy t, float dt)
        {
            if (!Kisi.ates || p.ultra == null || !p.ultra.m.Hazir || t == null) { ultraBek = 0f; return; } int n = 0; for (int i = 0; i < g.enemies.Count; i++) { Vector3 v = g.enemies[i].transform.position - p.transform.position; if (g.enemies[i].Alive && v.magnitude < 17f && Vector3.Angle(Quaternion.Euler(0f, p.yaw, 0f) * Vector3.forward, v) < 60f) n++; } if (n < 2 && t.kind != EnemyKind.Kaptan) return; ultraBek += dt; if (ultraBek > 0.4f + Kisi.tepki * 2f) ultraBek = -1f;
        }
        public bool Crouch { get { return false; } }
        float bombaT, bombaBek = 6f; public bool BombaTut { get { return bombaT > 0f; } } public bool BombaIptal { get { return false; } }

        public void Tick(float dt)
        {
            PlayerController p = g.player;
            move = Vector2.zero; look = Vector2.zero;
            if (p == null || g.level == null) { tiltHeld = false; return; }
            Vector3 pos = p.transform.position;

            Enemy target = null; float best = float.MaxValue;
            for (int i = 0; i < g.enemies.Count; i++)
            {
                Enemy e = g.enemies[i];
                if (!e.Alive) continue;
                float d = (e.transform.position - pos).sqrMagnitude; if (e.cfg.yuvada) d *= 0.35f;
                if (d < best) { best = d; target = e; }
            }

            Vector3 wish = Vector3.zero;
            if (target == null)
            {
                tiltHeld = false;
                if (g.Escaping)
                {
                    wish = g.level.heliPad - pos; wish.y = 0f;
                    // Engele dumduz yuruyup kalmasin: ilerleyemiyorsa yandan dolanir
                    takT += dt; if (takT > 0.8f) { takT = 0f; if (wish.magnitude > 3f && (pos - takP).sqrMagnitude < 1f) { dolan = 1.2f; dolanYon = -dolanYon; } takP = pos; }
                    if (dolan > 0f) { dolan -= dt; Vector3 dn = wish.normalized; wish = new Vector3(dn.z, 0f, -dn.x) * dolanYon - dn * 0.35f; } AimAt(p, g.level.heliPad + Vector3.up * 1.5f, dt); }
            }
            else
            {
                Vector3 to = target.transform.position - pos; to.y = 0f;
                float dist = to.magnitude;
                Vector3 n = dist > 0.01f ? to / dist : Vector3.forward;
                strafeTimer -= dt; nisan = dist > 9f && !tiltHeld;
                if (strafeTimer <= 0f) { strafeTimer = 1.5f; strafeSign = -strafeSign; dur = Random.value > Kisi.hareket; }
                if (target != son) { son = target; fark = Kisi.tepki; }
                fark -= dt;
                Vector3 side = new Vector3(n.z, 0f, -n.x) * strafeSign;
                float tam = p.Durum.cfg.fullDamageRange, uz = tam > 0f ? Mathf.Clamp(tam * 0.85f, 7f, 13f) : 13f, yk = Mathf.Min(7f, uz * 0.6f);   // kisa menzilli silahla insan gibi sokulur
                if (dist < yk) wish = -n + side * 0.6f;
                else if (dist > uz) wish = n;
                else wish = side;

                // Siperin arkasinda kalan hedef: insan gibi yerini degistirir, oldugu yerde beklemez
                gorT = p.OnTarget ? 0f : gorT + dt;
                if (gorT > 10f) { float gy = gorT - 10f; wish = gy % 6f < 3.5f ? new Vector3(n.z, 0f, -n.x) * ((int)(gy / 6f) % 2 == 0 ? 1f : -1f) : n; dur = false; }

                bool feet = target.cfg.footHitsNeeded > 0 && target.footHits < target.cfg.footHitsNeeded;
                if (fark <= 0f) AimAt(p, feet ? target.Feet : target.Center, dt);

                // Egim: enerji doluyken baslat, bitene kadar tut. En yakin dusmani yakin kenara dogru dok.
                egKarar -= dt;
                if (!tiltHeld && egKarar <= 0f && fark <= 0f && g.world.energy.Value > 0.95f && dist < 16f || (!tiltHeld && egKarar <= 0f && target.cfg.yuvada && g.world.energy.Value > 0.95f))
                {
                    egKarar = 1.5f; tiltHeld = Random.value < Kisi.egme; yon = Random.value < Kisi.yanlis ? -1f : 1f;
                }
                else if (tiltHeld && !g.world.energy.Active && g.world.energy.Value < 0.9f) tiltHeld = false;
                if (g.EgKilitli) tiltHeld = false; if (tiltHeld)
                {
                    float sx = target.transform.position.x >= 0f ? 1f : -1f;
                    Vector3 dir = new Vector3(sx * yon, 0f, 0f);
                    Quaternion q = Quaternion.Euler(0f, p.yaw, 0f);
                    drag = new Vector2(Vector3.Dot(dir, q * Vector3.right), Vector3.Dot(dir, q * Vector3.forward)) * g.cfg.tilt.maxAngle;
                }
            }

            UltraTick(p, target, dt);

            // Bomba: menzildeki kalabaliga, arada bir
            bombaBek -= dt; if (bombaT > 0f) bombaT -= dt; else if (Kisi.ates && target != null && fark <= 0f && bombaBek <= 0f && p.bomba > 0 && !tiltHeld)
            {
                float bd = (target.transform.position - pos).magnitude; int yak = 0; for (int i = 0; i < g.enemies.Count; i++) if (g.enemies[i].Alive && (g.enemies[i].transform.position - target.transform.position).sqrMagnitude < 9f) yak++;
                if (bd > 7f && bd < 11.5f && yak >= 2 && p.OnTarget) { bombaT = 0.35f; bombaBek = 11f; }
            }

            // Isyan: siren calinca tutunur; yakinda dusman yokken dumene kosar
            if (g.ozel != null && g.ozel.EgKapali)
            {
                IsyanModel im = g.ozel.isyan; if (im.Sayi != isSayi) { isSayi = im.Sayi; isTut = Random.value > Kisi.yanlis * 0.6f + 0.1f; isGec = Kisi.tepki * 1.5f; } if (im.Uyariyor || im.Yatiyor) isGec -= dt;
                tiltHeld = (im.Uyariyor || im.Yatiyor) && isTut && isGec <= 0f; Vector3 dv = g.ozel.dumenYer - pos; dv.y = 0f; float yk2 = target != null ? (target.transform.position - pos).magnitude : 99f; if (im.DumenAcik && yk2 > 5f) { wish = dv.magnitude > 1.7f ? dv.normalized : Vector3.zero; dur = false; }
            }

            if (g.ozel != null) OzelTick(p, pos, target, ref wish, dt);

            // Kenarlardan uzak dur
            float mx = g.level.halfW - 1.5f, mz = g.level.halfL - 1.5f;
            if (pos.x > mx) wish.x -= 2f; else if (pos.x < -mx) wish.x += 2f;
            if (pos.z > mz) wish.z -= 2f; else if (pos.z < -mz) wish.z += 2f;

            wish.y = 0f;
            if (dur && target != null) wish = Vector3.zero;
            if (wish.sqrMagnitude > 0.001f)
            {
                Vector3 local = Quaternion.Euler(0f, -p.yaw, 0f) * wish.normalized;
                move = new Vector2(local.x, local.z);
            }
        }

        /// <summary>Batan gemi, fitil, borda: insan gibi once yakindaki dusmana, bos kalinca goreve bakar.</summary>
        void OzelTick(PlayerController p, Vector3 pos, Enemy target, ref Vector3 wish, float dt)
        {
            OzelMotor o = g.ozel; float yk = target != null ? (target.transform.position - pos).magnitude : 99f;
            if (o.batan != null)
            {
                float su = pos.z - o.batan.Su; int k = o.batan.PompaAcik(1) ? 1 : o.batan.PompaAcik(0) && o.pompa[0].z > o.batan.Su + 1f ? 0 : -1;
                if (su < 4f) { wish = Vector3.forward; dur = false; } else if (k >= 0 && yk > 5f && o.batan.Su > o.batan.bas + 5f) { Vector3 v = o.pompa[k] - pos; v.y = 0f; wish = v.magnitude > 1.7f ? v.normalized : Vector3.zero; dur = false; }
            }
            if (o.fitil != null)
            {
                Barrel b = null; float en = 1e9f; foreach (Barrel q in g.level.barrels) { if (!q.gorev || !q.gameObject.activeSelf) continue; float u = q.sayac; if (u < en && (q.transform.position - pos).magnitude < u * 3.2f) { en = u; b = q; } }
                if (b != null && (yk > 4f || en < 8f)) { Vector3 v = b.transform.position - pos; v.y = 0f; wish = v.magnitude > 1.5f ? v.normalized : Vector3.zero; dur = false; }
            }
            if (o.borda != null && o.borda.Vurulur && Kisi.ates && yk > 7f && o.borda.Yakin > 0.6f) { look = Vector2.zero; AimAt(p, o.BotYakit, dt); fark = 0f; Vector3 v = new Vector3(-o.borda.Yan * 1.5f, 0f, Mathf.Clamp(BotGemi.YanZ(o.borda.Yan), -9f, 5f)) - pos; v.y = 0f; wish = v.magnitude > 2f ? v.normalized : Vector3.zero; }
        }

        void AimAt(PlayerController p, Vector3 point, float dt)
        {
            Vector3 d = Quaternion.Inverse(g.world.Rotation) * (point - p.EyePos);
            if (d.sqrMagnitude < 1e-4f) return;
            d.Normalize();
            // Insan benzeri nisan: sinirli donus hizi ve gezen hata payi
            wobble += dt;
            float h = Kisi.hata, ex = (Mathf.Sin(wobble * 1.7f) * 3f + Mathf.Sin(wobble * 4.3f) * 1.5f) * h, ey = Mathf.Sin(wobble * 2.3f) * 2f * h;
            float yawT = ex + Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            float pitchT = ey - Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg;
            float max = Kisi.donus * Mathf.Max(dt, 0.001f);
            look = new Vector2(Mathf.Clamp(Mathf.DeltaAngle(p.yaw, yawT), -max, max),
                               Mathf.Clamp(pitchT - p.pitch, -max, max));
        }
    }
}
