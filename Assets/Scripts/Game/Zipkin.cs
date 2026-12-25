using UnityEngine;

namespace Alabora
{
    /// <summary>
    /// Zipkinci: uzaktan halatli zipkin atar ve oyuncuyu kendine ceker. Halat, atani vurunca kopar.
    /// Halat takiliyken atan denize duserse oyuncuyu da kenara savurur: EG'den once ipi kes.
    /// </summary>
    public class Zipkin
    {
        readonly GameRoot g; Transform halat; public Enemy Atan { get; private set; } float t, kopT; int dayanim; Vector3 savur; float savurT; bool dendi;
        public Zipkin(GameRoot root) { g = root; }
        public bool Takili { get { return Atan != null; } }
        /// <summary>Oyuncuya eklenen hiz (m/sn).</summary>
        public Vector3 Cekis
        {
            get
            {
                Vector3 v = savurT > 0f ? savur * Mathf.Clamp01(savurT / ZipkinKurali.SavurSure) : Vector3.zero; if (Atan == null) return v;
                Vector3 y = Atan.transform.position - g.player.transform.position; y.y = 0f; float d = y.magnitude; return d < 0.5f ? v : v + y / d * ZipkinKurali.Hiz(d, g.player.Comelik, Atan.Kayiyor);
            }
        }
        public void Tak(Enemy e) { Atan = e; t = 0f; dayanim = e.kind == EnemyKind.Kaptan ? ZipkinKurali.AmiralDayanim : 1; g.audioHub.Play(Sfx.Kanca, 1f); g.Haptic(1); g.player.Sars(0.6f); g.ui.hud.Buyuk("ZIPKIN!", 1.1f); if (!dendi) { dendi = true; g.ui.hud.Message("Seni çekiyor: atanı vur, halat kopsun. ÇÖMELİRSEN yavaş çeker", 4.5f); } }
        /// <summary>Atan vuruldu. true: halat koptu.</summary>
        public bool Vuruldu(Enemy e) { if (e != Atan || --dayanim > 0) return false; Kop(); g.ui.hud.Buyuk("HALAT KOPTU", 0.9f); g.audioHub.Play(Sfx.Kart, 0.9f); g.puan.Toplam += 100; g.ui.hud.PuanGoster(100, 1); g.Say(Sayac.Ip); return true; }
        void Kop() { Atan = null; if (halat != null) halat.gameObject.SetActive(false); }
        public void Bitir() { Kop(); savurT = 0f; dendi = false; if (halat != null) { Object.Destroy(halat.gameObject); halat = null; } }
        public void Dustu(Enemy e, bool deniz)
        {
            if (e != Atan) return; Vector3 y = e.transform.position - g.player.transform.position; y.y = 0f; Kop(); if (!deniz) return;
            savur = y.normalized * (g.player.Comelik ? 3.5f : 7f); savurT = ZipkinKurali.SavurSure; g.player.Damage(8f * g.HasarK, e.transform.position); g.player.Sars(1.2f); g.ui.hud.Buyuk("SENİ DE ÇEKTİ!", 1.1f);
        }
        public void Tick(float dt)
        {
            if (savurT > 0f) savurT -= dt; if (Atan == null) return; t += dt; if (!Atan.Alive) { Kop(); return; }
            Vector3 a = Atan.Namlu, b = g.player.EyePos + Quaternion.Euler(0f, g.player.yaw, 0f) * new Vector3(-0.10f, -0.62f, 0.20f), v = b - a; float l = v.magnitude;
            if (t > ZipkinKurali.Sure || l > 26f) { Kop(); return; }
            if (l < ZipkinKurali.Yakin) { Enemy e = Atan; Kop(); g.player.Damage(16f * g.HasarK, e.transform.position); g.ui.hud.Buyuk("DİPÇİKLE VURDU", 0.9f); return; }
            if (halat == null) { halat = new GameObject("ZipkinHalati").transform; halat.SetParent(g.level.root.transform, false); GameObject h = Prims.Make(PrimitiveType.Cylinder, "Halat", halat, Vector3.zero, Vector3.one, Pal.Rope); h.GetComponent<MeshFilter>().sharedMesh = Enemy.OrguHalat(); GameObject u = Prims.Make(PrimitiveType.Cube, "Uc", halat, Vector3.zero, new Vector3(0.05f, 0.05f, 0.34f), Pal.Metal); u.transform.localPosition = new Vector3(0f, 0f, 0.5f); }
            if (!halat.gameObject.activeSelf) halat.gameObject.SetActive(true); float tit = Mathf.Sin(Time.time * 60f) * 0.012f; halat.SetPositionAndRotation((a + b) * 0.5f + Vector3.up * tit, Quaternion.LookRotation(v / l)); halat.GetChild(0).localScale = new Vector3(1.5f, 1.5f, l); halat.GetChild(1).localPosition = new Vector3(0f, 0f, l * 0.5f - 0.1f);
        }
    }
}
