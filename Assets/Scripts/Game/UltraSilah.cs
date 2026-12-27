using System.Collections.Generic;
using UnityEngine;

namespace Alabora
{
    /// <summary>ULTRA yuvasi: dolum, eline alma, dort silahin atesi ve gorunusu.</summary>
    public class UltraSilah
    {
        readonly GameRoot g; readonly PlayerController p; public readonly UltraModel m = new UltraModel(); public int No { get; private set; } = Cephane.Poseidon;
        /// <summary>Bu bolumde ultra kullanilabilir mi.</summary>
        public bool Var { get; private set; } public bool Acik { get { return m.Acik; } }
        int onceki = 2, vurus; float don, isi, sarj, tik, suyol, basT, zipkinT; bool atesli, dendi; readonly Serit su, sis, ip, isin; float isinT; Vector3 isinA, isinB; readonly Transform ucan; Transform hedefT; Vector3 ucA, ucB, sonYon = Vector3.forward; float ucT = -1f, ipT; Enemy tutulan; float tutX, damlaT, puskT;
        public static bool BotKapali;

        public UltraSilah(GameRoot root, PlayerController pl)
        {
            g = root; p = pl; if (!Gercek.Var) return; Transform k = root.transform;
            sis = new Serit(k, "su_sis", 18, new Color(0.84f, 0.91f, 0.95f, 0.60f)); su = new Serit(k, "su_huzme", 18, new Color(1f, 1f, 1f, 1f)); ip = new Serit(k, "ip", 12, new Color(0.62f, 0.52f, 0.36f, 1f)); isin = new Serit(k, "isin", 10, new Color(0.72f, 0.90f, 1f, 1f), true);
            ucan = new GameObject("UcanZipkin").transform; ucan.SetParent(k, false); Gercek.Koy("capa_zipkin", ucan, SilahModel.Kapla("ucan_capa", "capa", 1.6f, Cephane.Ilk(GiysiTur.Kaplama))).transform.localPosition = new Vector3(0f, -0.066f, -0.6f); ucan.localScale = Vector3.one * 1.7f; ucan.gameObject.SetActive(false);
        }
        public void Kur(int no, bool var, float bas) { Birak(false); No = no; Var = var && Yenilik.Acik(Yeni.Ultra); m.Reset(Var ? bas : 0f); dendi = false; Sustur(); }
        /// <summary>Tek silahli gorevlerde kapali.</summary>
        public void Kapat() { Birak(false); Var = false; m.Reset(0f); }
        public void Oldu(Enemy e, bool deniz) { if (Var) m.Ekle(UltraKurali.Dolum(e.kind, deniz)); }

        public bool Ac()
        {
            if (!Var || p.health.Dead || g.dron.Acik || !m.Ac()) return false; onceki = p.current == UltraKurali.Yuva ? 2 : p.current; don = isi = tik = 0f; sarj = No == Cephane.Simsek ? 0.45f : 0f; vurus = 0; p.UltraTak(UltraKurali.Yuva);
            g.audioHub.Play(Sfx.UltraHazir, 0.9f); g.audioHub.Play(Sfx.Kurma, 0.9f); g.Haptic(2); p.Sars(0.5f); g.ui.hud.Buyuk(Cephane.Silahlar[No].ad, 1.1f); g.AgirCekim(0.22f); Olcum.Olay("ultra_use", ("weapon", Cephane.Silahlar[No].kod)); return true;
        }
        void Birak(bool ses)
        {
            if (p.current == UltraKurali.Yuva) p.UltraTak(onceki); m.Kalan = 0f; atesli = false; Sustur(); if (ses) { g.audioHub.Play(Sfx.Swap, 0.8f); Olcum.Olay("ultra_end", ("weapon", Cephane.Silahlar[No].kod), ("kills", vurus)); }
        }
        void Sustur() { if (g.audioHub != null) { g.audioHub.Loop(Sfx.SuJeti, 0f); g.audioHub.Loop(Sfx.DonerMotor, 0f); g.audioHub.Loop(Sfx.DonerAtis, 0f); } if (su != null) { su.Gizle(); sis.Gizle(); ip.Gizle(); isin.Gizle(); ucan.gameObject.SetActive(false); } isinT = 0f; ucT = -1f; ipT = 0f; tutulan = null; }

        /// <summary>true: bu karede silah ultra; asil ates calismaz.</summary>
        public bool Tick(IGameInput inp, float dt, bool bas, Vector3 goz, Vector3 yon, WeaponModel w)
        {
            if (!Var) return false; bool acikti = m.Acik; m.Tick(dt); if (m.Doldu) { m.Doldu = false; g.audioHub.Play(Sfx.UltraHazir, 0.6f); g.Haptic(0); if (!dendi && !GameRoot.BotMode) { dendi = true; g.ui.hud.Message(Cephane.Silahlar[No].ad + " HAZIR: ULTRA düğmesine bas", 2.6f); } }
            if (inp.ConsumeUltra() && !m.Acik) Ac(); if (acikti && !m.Acik) { Birak(true); return false; } if (!m.Acik) { Efekt(dt); return false; }
            atesli = bas && !g.dron.Acik; sonYon = yon; basT = atesli ? 0.12f : basT - dt;
            switch (No)
            {
                case Cephane.Kasirga:
                    don = Mathf.MoveTowards(don, atesli ? 1f : 0f, dt * (atesli ? 3.6f : 0.9f)); bool at = atesli && don > 0.85f; isi = Mathf.MoveTowards(isi, at ? 1f : 0f, dt * (at ? 0.32f : 0.16f));
                    if (at && w.CanFire) { p.UltraAtes(w, goz, yon); w.Ammo = w.cfg.magazine; if (Random.value < 0.35f) g.fx.NamluDumani(p.UltraNamlu, yon); }
                    g.audioHub.Loop(Sfx.DonerMotor, don * 0.55f); g.audioHub.Loop(Sfx.DonerAtis, at ? 0.95f : 0f); if (at) p.Sars(0.20f); break;
                case Cephane.Poseidon:
                    tik -= dt; g.audioHub.Loop(Sfx.SuJeti, atesli ? 0.95f : 0f); if (atesli) { p.Sars(0.13f); suyol = Mathf.MoveTowards(suyol, 1f, dt * 5f); if (tik <= 0f) { tik = 1f / w.cfg.shotsPerSecond; Su(w, goz, yon); } } else suyol = 0f; break;
                case Cephane.Capa: if (atesli && w.CanFire) { w.Fire(); w.Ammo = w.cfg.magazine; Zipkin(w, goz, yon); } break;
                default:
                    if (sarj > 0f) sarj -= dt; if (atesli && sarj <= 0f) { sarj = 1f / w.cfg.shotsPerSecond; Ray(w, goz, yon); } else if (sarj > 0f && sarj - dt <= 0f) g.audioHub.Play(Sfx.RaySarj, 0.35f); break;
            }
            Efekt(dt); return true;
        }

        // ---------- POSEIDON ----------

        void Su(WeaponModel w, Vector3 o, Vector3 d)
        {
            g.OlayAtis(); float R = w.cfg.range * Mathf.Max(0.35f, suyol); bool any = false; RaycastHit h; Vector3 son = o + d * R; if (Physics.Raycast(o, d, out h, R, Layers.LevelMask)) { son = h.point; g.fx.SuCarpti(h.point, h.normal, 0.8f); }
            for (int i = g.enemies.Count - 1; i >= 0; i--)
            {
                if (i >= g.enemies.Count) continue; Enemy e = g.enemies[i]; if (!e.Alive) continue; Vector3 v = e.Center - o; float b = Vector3.Dot(v, d); if (b < 0.2f || b > R + 0.5f || (v - d * b).magnitude > 0.65f + b * 0.09f || Physics.Linecast(o, e.Center, Layers.LevelMask)) continue;
                any = true; bool canli = e.Alive; e.SuVur(UltraKurali.SuYonu(d, e.transform.position.x, b, w.cfg.range), w.cfg.damage * p.kosuHasar); g.fx.SuCarpti(e.Center - d * 0.3f, -d, 1f); if (canli && !e.Alive) vurus++;
            }
            for (int i = 0; i < g.level.barrels.Count; i++) { Barrel q = g.level.barrels[i]; if (!q.gameObject.activeSelf) continue; Vector3 v = q.transform.position + Vector3.up * 0.3f - o; float b = Vector3.Dot(v, d); if (b < 0f || b > R || (v - d * b).magnitude > 0.7f + b * 0.09f) continue; q.SuVur(UltraKurali.SuYonu(d, q.transform.position.x, b, w.cfg.range) * 0.5f); }
            if (g.ozel != null && Physics.Raycast(o, d, out h, R, Layers.ShotMask)) { BotParca bp = h.collider.GetComponent<BotParca>(); if (bp != null) { bp.Vur(14f * p.kosuHasar, h.point); any = true; } }
            if (any) g.ui.hud.Isabet(false);
        }

        // ---------- CAPA ----------

        static readonly RaycastHit[] vur = new RaycastHit[32]; class Sira : IComparer<RaycastHit> { public static readonly Sira I = new Sira(); public int Compare(RaycastHit a, RaycastHit b) { return a.distance.CompareTo(b.distance); } }
        void Zipkin(WeaponModel w, Vector3 o, Vector3 d)
        {
            g.OlayAtis(); g.audioHub.Play(Sfx.ZipkinAt, 1f); g.Haptic(2); p.UltraTep(6f, 0.95f); g.fx.Flash(p.UltraNamlu); for (int i = 0; i < 3; i++) g.fx.NamluDumani(p.UltraNamlu, d);
            float R = w.cfg.range; int n = Physics.SphereCastNonAlloc(o, 0.28f, d, vur, R, Layers.ShotMask); System.Array.Sort(vur, 0, n, Sira.I); Vector3 son = o + d * R; Enemy ilk = null; int say = 0; bool oldu = false;
            for (int i = 0; i < n && say < 5; i++)
            {
                RaycastHit h = vur[i]; Enemy e = h.collider.GetComponent<Enemy>(); if (e == null) { Barrel b = h.collider.GetComponentInParent<Barrel>(); if (b != null) { b.Vur(200f); if (b.sandik) b.Kir(true); continue; } BotParca bp = h.collider.GetComponent<BotParca>(); if (bp != null) { bp.Vur(w.cfg.damage * p.kosuHasar, h.point); son = h.point; break; } if (h.distance <= 0f || h.collider.GetComponent<IpBag>() != null) continue; if (ilk == null) { son = h.point; g.fx.Burst(h.point, Pal.Metal, 10, 5f); } break; }
                if (!e.Alive || ilk != null && (e.Center - ilk.Center).magnitude > 9f) continue; say++; if (ilk == null) { ilk = e; son = e.Center; } bool cn = e.Alive; e.Cek(UltraKurali.CekisYonu(e.transform.position.x), e.kind == EnemyKind.Kaptan ? UltraKurali.KaptanHasar(w.cfg.damage * p.kosuHasar, e.hpMax) : w.cfg.damage * p.kosuHasar); oldu |= cn; g.fx.Kan_(e.Center, d, 5f, true); if (cn && !e.Alive) vurus++;
            }
            // Halat gerilince ilk dusmanin yanindakileri de supurur
            if (ilk != null) { Vector3 yer = son; for (int i = g.enemies.Count - 1; i >= 0 && say < 5; i--) { if (i >= g.enemies.Count) continue; Enemy e = g.enemies[i]; if (e == ilk || !e.Alive || e.Sliding || e.cfg.yuvada || e.kind == EnemyKind.Kaptan || (e.Center - yer).magnitude > 2.6f) continue; e.Cek(UltraKurali.CekisYonu(yer.x) * 0.9f, w.cfg.damage * 0.5f * p.kosuHasar); say++; } }
            if (say > 0) { g.ui.hud.Isabet(true); g.ui.hud.Basari(say > 1 ? "ÇAPA x" + say : "ÇAPA"); g.HitStop(1.4f); g.audioHub.Play(Sfx.KafaVurus, 0.7f); }
            ucA = p.UltraNamlu; ucB = son; ucT = 0f; tutulan = ilk != null && ilk.kind != EnemyKind.Kaptan ? ilk : null; tutX = son.x >= 0f ? 1f : -1f; ipT = 1.3f; zipkinT = 0.42f;
        }

        // ---------- SIMSEK ----------

        void Ray(WeaponModel w, Vector3 o, Vector3 d)
        {
            g.OlayAtis(); g.audioHub.Play(Sfx.RayAtis, 1f); g.Haptic(2); p.UltraTep(7.5f, 1.35f); float R = w.cfg.range; int n = 0; bool any = false;
            for (int i = g.enemies.Count - 1; i >= 0; i--)
            {
                if (i >= g.enemies.Count) continue; Enemy e = g.enemies[i]; if (!e.Alive) continue; Vector3 v = e.Center - o; float b = Vector3.Dot(v, d); if (b < 0f || b > R || (v - d * b).magnitude > 1.15f) continue; any = true;
                float hs = w.cfg.damage * p.kosuHasar; if (e.kind == EnemyKind.Kaptan) hs = UltraKurali.KaptanHasar(hs, e.hpMax); Vector3 c = e.Center; if (e.RayVur(c, d, hs)) { n++; vurus++; } g.fx.Kan_(c, d, 6f, true); g.fx.Burst(c, Pal.Metal, 8, 7f);
            }
            for (int i = 0; i < g.level.barrels.Count; i++) { Barrel q = g.level.barrels[i]; if (!q.gameObject.activeSelf) continue; Vector3 v = q.transform.position + Vector3.up * 0.4f - o; float b = Vector3.Dot(v, d); if (b < 0f || b > R || (v - d * b).magnitude > 0.8f) continue; if (q.sandik) q.Kir(true); else if (q.patlar) q.Tutustur(); }
            RaycastHit h; Vector3 son = o + d * R; if (Physics.Raycast(o, d, out h, R, Layers.ShotMask)) { BotParca bp = h.collider.GetComponent<BotParca>(); if (bp != null) { bp.Vur(260f * p.kosuHasar, h.point); any = true; } if (h.collider.GetComponent<Enemy>() == null) { g.fx.Burst(h.point, Pal.Warn, 14, 7f); g.fx.MermiIzi(h.point, h.normal, 10); } }
            isinA = p.UltraNamlu; son = o + d * 45f; isinB = son; isinT = 0.5f; g.fx.RayNamlu(isinA, d); g.fx.RayIzi(isinA, son); if (any) { g.ui.hud.Isabet(n > 0); g.HitStop(1.6f); } if (n > 1) g.ui.hud.Buyuk("ŞİMŞEK x" + n, 1.1f); else if (n == 1) g.ui.hud.Basari("ŞİMŞEK");
        }

        // ---------- Gorunus ----------

        void Efekt(float dt)
        {
            if (su == null) return; Vector3 cam = g.cam.transform.position; SilahModel sm = p.UltraModel_; if (zipkinT > 0f) zipkinT -= dt;
            if (sm != null) { sm.Don(don * 1500f * dt); sm.Kor(No == Cephane.Kasirga ? isi : No == Cephane.Simsek ? (sarj <= 0f ? 1f : 0.25f + 0.6f * (1f - Mathf.Clamp01(sarj * 0.8f))) : 0.6f); sm.MermiGoster(zipkinT <= 0f); }
            if (m.Acik && No == Cephane.Poseidon && atesli)
            {
                Vector3 a = p.UltraNamlu; float R = 19f * suyol; RaycastHit h; Vector3 y = sonYon; if (Physics.Raycast(a, y, out h, R, Layers.LevelMask)) R = h.distance; su.Kay += dt * 5.5f; sis.Kay += dt * 3.2f;
                float k = R / 19f; su.Yay(cam, a, y, R, 0.15f, 0.15f + 1.9f * k, 0.9f); sis.Yay(cam, a, y, R, 0.24f, 0.24f + 3.6f * k, 1.0f);
                damlaT += dt * 34f; while (damlaT > 1f) { damlaT -= 1f; g.fx.SuDamla(a + y * Random.Range(0.4f, R * 0.7f), y, 0.4f + k); } puskT -= dt; if (puskT <= 0f) { puskT = 0.055f; g.fx.SuPuskur(a + y * (R * 0.92f) + Vector3.down * (0.8f * k * k), y, 0.8f + 1.1f * k); }
            }
            else { su.Gizle(); sis.Gizle(); }
            if (ucT >= 0f)
            {
                ucT += dt * 75f / Mathf.Max(1f, (ucB - ucA).magnitude); bool vardi = ucT >= 1f; if (vardi && tutulan != null && tutulan.Alive) ucB = tutulan.Center; Vector3 uc = Vector3.Lerp(ucA, ucB, ucT); Vector3 y = (ucB - ucA).normalized; ucan.gameObject.SetActive(true); ucan.position = uc; if (!vardi && y.sqrMagnitude > 0.5f) ucan.rotation = Quaternion.LookRotation(y); ipT -= dt;
                // Halat once topa, saplaninca kupesteden denize gerilir
                Vector3 kok = vardi && tutulan != null ? new Vector3(tutX * (g.level.halfW + 0.6f), -1.6f, ucB.z) : p.UltraNamlu; ip.Duz(cam, kok, uc, 0.03f + 0.004f * (kok - cam).magnitude, 0.03f + 0.004f * (uc - cam).magnitude, vardi ? 0.06f : 0.25f, 14f); if (ipT <= 0f || g.level == null) { ucT = -1f; ucan.gameObject.SetActive(false); ip.Gizle(); }
            }
            if (isinT > 0f) { isinT -= dt; float k = Mathf.Clamp01(isinT / 0.5f); isin.Kay += dt * 2f; isin.Duz(cam, isinA, isinB, 0.04f + 0.09f * k, (0.15f + 0.028f * (isinB - isinA).magnitude) * (0.25f + 0.75f * k * k), 0f, 6f, Mathf.Sqrt(k)); if (isinT <= 0f) isin.Gizle(); }
        }
        /// <summary>Oyun durunca surekli sesler susar.</summary>
        public void Durdu() { if (g.audioHub != null) { g.audioHub.Loop(Sfx.SuJeti, 0f); g.audioHub.Loop(Sfx.DonerMotor, 0f); g.audioHub.Loop(Sfx.DonerAtis, 0f); } }
        public float Isi { get { return isi; } }
    }

    /// <summary>Kameraya donuk serit: su huzmesi, halat, isin. Kose dizileri bir kez ayrilir.</summary>
    public class Serit
    {
        readonly GameObject go; readonly Mesh m; readonly int n; readonly Vector3[] v; readonly Vector2[] u; readonly Color[] c; readonly Color renk; public float Kay;
        public Serit(Transform ust, string doku, int bolme, Color r, bool ek = false)
        {
            n = bolme; renk = r; go = new GameObject("Serit_" + doku); go.transform.SetParent(ust, false); m = new Mesh(); m.MarkDynamic(); v = new Vector3[(n + 1) * 2]; u = new Vector2[v.Length]; c = new Color[v.Length]; int[] t = new int[n * 6];
            for (int i = 0; i < n; i++) { int a = i * 2, k = i * 6; t[k] = a; t[k + 1] = a + 2; t[k + 2] = a + 1; t[k + 3] = a + 1; t[k + 4] = a + 2; t[k + 5] = a + 3; }
            m.vertices = v; m.uv = u; m.colors = c; m.triangles = t; go.AddComponent<MeshFilter>().sharedMesh = m; Gercek.Ciz(go, Gercek.Isilti(doku, ek)); go.SetActive(false);
        }
        public void Gizle() { if (go.activeSelf) go.SetActive(false); }
        void Ciz(Vector3 cam, System.Func<float, Vector3> yer, float w0, float w1, float uzun, float sik, float alfa, bool agizSon)
        {
            if (!go.activeSelf) go.SetActive(true); go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); Vector3 once = yer(0f);
            for (int i = 0; i <= n; i++)
            {
                float k = i / (float)n, kk = k * k * 0.4f + k * 0.6f; Vector3 q = yer(kk), ileri = i < n ? yer(Mathf.Min(1f, kk + 0.03f)) - q : q - once; once = q; Vector3 yan = Vector3.Cross(ileri, cam - q); yan = yan.sqrMagnitude > 1e-8f ? yan.normalized : Vector3.right; float w = Mathf.Lerp(w0, w1, kk) * 0.5f;
                v[i * 2] = q - yan * w; v[i * 2 + 1] = q + yan * w; u[i * 2] = new Vector2(0f, kk * uzun / sik - Kay); u[i * 2 + 1] = new Vector2(1f, kk * uzun / sik - Kay); Color r = renk; r.a *= alfa * (agizSon ? Mathf.Clamp01(k * 9f) * Mathf.Clamp01((1f - k) * 3.2f) : 1f); c[i * 2] = c[i * 2 + 1] = r;
            }
            m.vertices = v; m.uv = u; m.colors = c; m.bounds = new Bounds(yer(0.5f), Vector3.one * (uzun + 4f));
        }
        /// <summary>Yercekimiyle hafif dusen huzme.</summary>
        public void Yay(Vector3 cam, Vector3 a, Vector3 y, float R, float w0, float w1, float dus) { Ciz(cam, k => a + y * (R * k) + Vector3.down * (dus * k * k * R / 19f), w0, w1, R, 3.2f, 1f, true); }
        public void Duz(Vector3 cam, Vector3 a, Vector3 b, float w0, float w1, float sark, float sik, float alfa = 1f) { Ciz(cam, k => Vector3.Lerp(a, b, k) + Vector3.down * (Mathf.Sin(k * Mathf.PI) * sark), w0, w1, (b - a).magnitude, 1f / sik, alfa, false); }
    }
}
