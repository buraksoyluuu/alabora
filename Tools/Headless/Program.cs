// Unity olmadan calisan denetim: (1) kural testleri, (2) kural simulasyonu.
// DIKKAT: Simulasyon gercek Unity fizigini/NavMesh'i KULLANMAZ; yalnizca Core kural siniflarini
// (egim, enerji, silah, can, kayma, dalga) basit bir 2B hareket modeliyle oynatir.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Alabora;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : "TestSonuclari";
        Directory.CreateDirectory(outDir);
        int failed = 0;
        StringBuilder log = new StringBuilder();

        // ---- 1) Kural testleri (Assets/Tests/EditMode/CoreTests.cs ile ayni dosya) ----
        object inst = new Alabora.Tests.CoreTests();
        int passed = 0;
        foreach (MethodInfo m in inst.GetType().GetMethods())
        {
            if (m.GetCustomAttribute<NUnit.Framework.TestAttribute>() == null) continue;
            try { m.Invoke(inst, null); passed++; log.AppendLine("GECTI   " + m.Name); }
            catch (TargetInvocationException e) { failed++; log.AppendLine("KALDI   " + m.Name + " -> " + e.InnerException.Message); }
        }
        log.AppendLine("Kural testleri: " + passed + " gecti, " + failed + " kaldi");
        File.WriteAllText(Path.Combine(outDir, "kural_testleri.txt"), log.ToString());
        Console.Write(log.ToString());

        // ---- 2) Kural simulasyonu: her bolum 10 kez ----
        GameConfig cfg = ScriptableObject.CreateInstance<GameConfig>();
        StringBuilder csv = new StringBuilder("bolum;tur;sonuc;oyun_suresi_sn;denize_dusen;vurulan\n");
        int stuck = 0;
        for (int lv = 0; lv < cfg.levels.Length; lv++)
        {
            int wins = 0; float tSum = 0f;
            for (int run = 0; run < 10; run++)
            {
                RuleSim sim = new RuleSim(cfg, lv, 1000 * lv + run);
                string res = sim.Run();
                if (res == "takildi") stuck++;
                if (res == "kazandi") wins++;
                tSum += sim.time;
                csv.Append(lv + 1).Append(';').Append(run + 1).Append(';').Append(res).Append(';')
                   .Append(sim.time.ToString("0.0", CultureInfo.InvariantCulture)).Append(';').Append(sim.fell).Append(';').Append(sim.shot).Append('\n');
            }
            Console.WriteLine("Bolum " + (lv + 1) + ": 10 turda " + wins + " kazanma, " + (10 - wins) + " kaybetme, ort. sure " + (tSum / 10f).ToString("0", CultureInfo.InvariantCulture) + " sn");
        }
        File.WriteAllText(Path.Combine(outDir, "kural_simulasyonu.csv"), csv.ToString());
        Console.WriteLine("Simulasyon: takilan tur = " + stuck);
        return failed + stuck > 0 ? 1 : 0;
    }
}

public class RuleSim
{
    class E
    {
        public EnemyKind kind; public EnemyCfg c; public Vector3 pos, vel; public float hp, cooldown, windup, calm, fall;
        public int footHits; public bool sliding, falling, winding;
    }

    readonly GameConfig cfg; readonly LevelCfg lv; readonly System.Random rng;
    readonly List<E> enemies = new List<E>();
    public float time; public int fell, shot;

    public RuleSim(GameConfig c, int level, int seed) { cfg = c; lv = c.levels[level]; rng = new System.Random(seed); }

    float R(float a, float b) { return a + (float)rng.NextDouble() * (b - a); }

    public string Run()
    {
        float halfW = lv.width * 0.5f, halfL = lv.length * 0.5f;
        Vector3 player = new Vector3(0f, 0f, -halfL + 2.5f), pad = new Vector3(0f, 0f, halfL - 5f);
        HealthModel hp = new HealthModel(cfg.player);
        WeaponModel gun = new WeaponModel(cfg.weapons[0]);
        TiltModel tilt = new TiltModel(cfg.tilt);
        EnergyModel energy = new EnergyModel(cfg.tilt);
        WaveDirector dir = new WaveDirector(lv, cfg.feel.maxAliveEnemies);
        bool tiltHeld = false; float strafe = 1f, strafeT = 0f, heliT = 0f;
        const float udt = 0.02f;

        while (time < 900f)
        {
            E target = null; float best = float.MaxValue;
            foreach (E e in enemies) { float d = (e.pos - player).sqrMagnitude; if (!e.falling && d < best) { best = d; target = e; } }
            float dist = target != null ? Mathf.Sqrt(best) : 999f;

            // Egim (bot): enerji doluyken basla, bitene kadar tut
            if (!tiltHeld && target != null && energy.Value > 0.95f && dist < 16f) tiltHeld = true;
            else if (tiltHeld && !energy.Active && energy.Value < 0.9f) tiltHeld = false;
            if (target == null) tiltHeld = false;
            bool was = tilt.Active, act = energy.Tick(udt, tiltHeld);
            if (act && !was) tilt.Begin(Vector3.down);
            if (!act && was) tilt.End();
            float sx = target != null && target.pos.x < 0f ? -1f : 1f;
            tilt.Update(act ? new Vector2(sx * cfg.tilt.maxAngle, 0f) : Vector2.zero, udt);
            Vector3 g = tilt.GravityDir(Vector3.right, Vector3.forward);
            Vector3 slide = new Vector3(g.x, 0f, g.z);
            float angle = tilt.Angle;
            float dt = udt * TimeRule.Scale(false, false, tilt.Active, cfg.tilt.timeScale);
            time += dt;

            // Oyuncu (bot): mesafe korur; oyuncu kaymaz
            Vector3 wish = Vector3.zero;
            if (target != null)
            {
                Vector3 n = (target.pos - player).normalized;
                strafeT -= dt; if (strafeT <= 0f) { strafeT = 1.5f; strafe = -strafe; }
                Vector3 side = new Vector3(n.z, 0f, -n.x) * strafe;
                wish = dist < 7f ? -n + side * 0.6f : (dist > 13f ? n : side);
            }
            else if (dir.Cleared && lv.helicopter) wish = pad - player;
            if (player.x > halfW - 1.5f) wish.x -= 2f; else if (player.x < -halfW + 1.5f) wish.x += 2f;
            if (player.z > halfL - 1.5f) wish.z -= 2f; else if (player.z < -halfL + 1.5f) wish.z += 2f;
            if (wish.sqrMagnitude > 1e-4f) player += wish.normalized * cfg.player.speed * dt;
            player.x = Mathf.Clamp(player.x, -halfW + cfg.player.edgeMargin, halfW - cfg.player.edgeMargin);
            player.z = Mathf.Clamp(player.z, -halfL + cfg.player.edgeMargin, halfL - cfg.player.edgeMargin);
            hp.Tick(dt);

            // Ates: nisan dusmandaysa otomatik
            gun.Tick(dt);
            if (target != null && dist <= gun.cfg.range && gun.CanFire)
            {
                gun.Fire();
                if (rng.NextDouble() < 0.85)
                {
                    Vector3 shotDir = (target.pos - player).normalized;
                    Vector3 facing = (player - target.pos).normalized;
                    if (!EnemyRules.ShieldBlocks(target.c, facing, shotDir, target.sliding))
                    {
                        if (target.c.footHitsNeeded > 0 && target.footHits < target.c.footHitsNeeded && !target.sliding) target.footHits++;
                        target.hp -= gun.cfg.damage;
                        if (target.hp <= 0f) { enemies.Remove(target); dir.OnDead(); shot++; }
                    }
                }
            }

            // Dalga
            dir.Tick(dt, k =>
            {
                Vector3 p = new Vector3(R(-halfW + 1.2f, halfW - 1.2f), 0f, halfL - 1.5f);
                if ((p - player).magnitude < cfg.feel.spawnMinDistance) p.z = -halfL + 1.5f;
                enemies.Add(new E { kind = k, c = cfg.Enemy(k), pos = p, hp = cfg.Enemy(k).hp, cooldown = 0.5f });
                return true;
            });

            // Dusmanlar
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                E e = enemies[i];
                e.cooldown -= dt;
                if (e.falling)
                {
                    e.fall -= dt;
                    if (e.fall <= 0f) { enemies.RemoveAt(i); dir.OnDead(); fell++; }
                    continue;
                }
                bool should = EnemyRules.ShouldSlide(e.c, e.footHits, angle);
                if (!e.sliding && should) { e.sliding = true; e.winding = false; e.vel = slide * 1.5f; e.calm = 0f; }
                if (e.sliding)
                {
                    e.vel += slide * 9.81f * cfg.tilt.slideBoost * dt;
                    e.pos += e.vel * dt;
                    if (Mathf.Abs(e.pos.x) > halfW + e.c.radius || Mathf.Abs(e.pos.z) > halfL + e.c.radius) { e.falling = true; e.fall = 0.9f; continue; }
                    if (!EnemyRules.ShouldSlide(e.c, e.footHits, angle + cfg.tilt.recoverHysteresis))
                    {
                        e.calm += dt;
                        if (e.calm > 0.2f) { e.sliding = false; e.vel = Vector3.zero; e.cooldown = Mathf.Max(e.cooldown, 0.4f); }
                    }
                    continue;
                }
                Vector3 to = player - e.pos; float d = to.magnitude;
                if (e.winding)
                {
                    e.windup -= dt;
                    if (e.windup <= 0f)
                    {
                        e.winding = false; e.cooldown = e.c.attackCooldown;
                        if (d <= e.c.attackRange * (e.c.ranged ? 1.1f : 1.3f)) hp.Damage(e.c.damage);
                    }
                    continue;
                }
                if (d <= e.c.attackRange && e.cooldown <= 0f) { e.winding = true; e.windup = e.c.warnTime; continue; }
                float stop = e.c.attackRange * (e.c.ranged ? 0.8f : 0.7f);
                if (d > stop) e.pos += to / d * Mathf.Min(e.c.speed * dt, d - stop);
            }

            if (hp.Dead) return "kaybetti";
            if (dir.Cleared)
            {
                if (!lv.helicopter) return "kazandi";
                heliT += dt;
                if (heliT >= cfg.feel.heliDescendSeconds && (player - pad).magnitude <= cfg.feel.heliBoardRadius) return "kazandi";
            }
        }
        return "takildi";
    }
}
