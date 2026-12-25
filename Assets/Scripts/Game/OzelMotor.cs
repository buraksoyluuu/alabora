using UnityEngine;
using UnityEngine.AI;

namespace Alabora
{
    /// <summary>Ozel oyun modlarinin oyun icindeki isleyisi. Kurallar OzelOyun.cs'te; burasi sahneye ve ekrana baglar.</summary>
    public class OzelMotor
    {
        readonly GameRoot g; public BatanModel batan; public FitilModel fitil; public BordaModel borda; BotGemi bot; public readonly Vector3[] pompa = new Vector3[2]; public float[] PompaUzak = new float[2]; public int sonen; float suT, suHiz = 1f, vanaD; readonly Transform[] pompaT = new Transform[2]; Barrel yakinVaril;
        /// <summary>Suda yurume yavaslar.</summary>
        public float SuHiz { get { return suHiz; } }
        /// <summary>Gemi battiysa ya da patladiysa bolum kaybedilir.</summary>
        public bool Kayip { get { return fitil != null && fitil.Govde <= 0; } }
        public readonly OzelMod mod; public readonly int no;
        public readonly IsyanModel isyan; public readonly MerdivenModel merdiven; public readonly PilModel pil;
        /// <summary>Tek mermi: iskalamadan ust uste indirilen dusman.</summary>
        public int seri, enSeri; bool carpti, atti, tekDendi; int atisNo; float termal, pilUyari;
        public Vector3 dumenYer; Transform dumen; public float DumenUzak { get; private set; } public const float DumenMenzil = 2.1f;
        /// <summary>Kaptan yatirinca guvertede suruklenme (m/sn).</summary>
        public Vector3 Kayis { get; private set; }
        /// <summary>Oyuncu bir yere tutunuyor: kaymaz ama yuruyemez.</summary>
        public bool Tutunuyor { get; private set; }
        /// <summary>EG dugmesi gemiyi degil oyuncuyu tutar.</summary>
        public bool EgKapali { get { return isyan != null && isyan.Sende <= 0f; } }
        /// <summary>Silah degistirme kapali.</summary>
        public bool TekSilah { get { return mod == OzelMod.TekMermi || mod == OzelMod.Merdiven; } }

        public OzelMotor(GameRoot root, int index)
        {
            g = root; mod = (OzelMod)OzelKurali.ModNo(index); no = OzelKurali.BolumNo(index); LevelCfg c = g.level.cfg;
            if (mod == OzelMod.Isyan) { isyan = new IsyanModel(no, c.seed); DumenKur(); }
            else if (mod == OzelMod.Merdiven) merdiven = new MerdivenModel(OzelKurali.Merdiven(no, c.hedef == Hedef.Merdiven ? c.hedefSayi : 6));
            else if (mod == OzelMod.Karartma) pil = new PilModel();
            else if (mod == OzelMod.Batan) { batan = new BatanModel(no, g.level.halfL); pompa[0] = YerBul(-3f, -3f); pompa[1] = YerBul(7f, 3f); for (int i = 0; i < 2; i++) pompaT[i] = Dik("Pompa", "pompa", pompa[i], 1.25f, new Vector3(0.95f, 1.6f, 0.5f)); g.world.zorlaZ = -batan.yatma; }
            else if (mod == OzelMod.Fitil) fitil = new FitilModel(no);
            else if (mod == OzelMod.Borda) { borda = new BordaModel(no, c.seed); bot = BotGemi.Kur(g, this); }
        }

        /// <summary>Oyuncu yerlestikten sonra: modun silah kurali.</summary>
        public void SilahKur()
        {
            if (mod == OzelMod.TekMermi)
            {
                g.player.TekSilahAl(-1); WeaponCfg w = g.player.Weapon.cfg; w.magazine = 1; w.damage = 160f / Mathf.Max(1, w.pellets); w.reloadSeconds = 1.5f; w.shotsPerSecond = Mathf.Max(3f, w.shotsPerSecond); w.hipSpread *= 0.4f; w.fullDamageRange = 0f; w.range = Mathf.Max(38f, w.range); g.player.Weapon.Reset();
            }
            else if (mod == OzelMod.Merdiven) g.player.TekSilahAl(merdiven.Silah);
        }

        // ---------- Dumen ----------

        void DumenKur() { dumenYer = YerBul(2f, 0f); dumen = Dik("Dumen", "dumen", dumenYer, 1.12f, new Vector3(0.62f, 1.25f, 0.62f)); }

        /// <summary>Istenen yere en yakin bos guverte: her yandan ulasilir.</summary>
        Vector3 YerBul(float hz, float hx)
        {
            Vector3 r = new Vector3(hx, 0f, hz); float en = float.MaxValue;
            for (float z = hz - 5f; z <= hz + 5f; z += 0.5f) for (float x = -4f; x <= 4f; x += 0.5f)
                {
                    Vector3 p = new Vector3(x, 0f, z); float u = Mathf.Abs(x - hx) * 1.2f + Mathf.Abs(z - hz); if (u >= en) continue; NavMeshHit h;
                    if (Physics.CheckBox(p + Vector3.up * 0.9f, new Vector3(1.0f, 0.75f, 1.0f), Quaternion.identity, Layers.LevelMask) || !NavMesh.SamplePosition(p, out h, 0.3f, NavMesh.AllAreas)) continue; en = u; r = p;
                }
            return r;
        }
        Transform Dik(string ad, string model, Vector3 yer, float olcek, Vector3 kutu)
        {
            GameObject go = new GameObject(ad); go.transform.SetParent(g.level.root.transform, false); go.transform.localPosition = yer;
            BoxCollider b = go.AddComponent<BoxCollider>(); b.center = new Vector3(0f, kutu.y * 0.5f, 0.02f); b.size = kutu; NavMeshObstacle o = go.AddComponent<NavMeshObstacle>(); o.shape = NavMeshObstacleShape.Box; o.center = b.center; o.size = new Vector3(kutu.x + 0.3f, kutu.y, kutu.z + 0.3f); o.carving = true;
            if (Gercek.Var)
            {
                Material mt = Gercek.Malzeme(model, "Canli", "_Renk", model + "_renk", "_Normal", "duz_normal", "_Puruz", model + "_puruz"); mt.SetVector("_Ayar", new Vector4(1f, 0.05f, 1f, 1f)); GameObject m = Gercek.Koy(model, go.transform, mt); m.transform.localScale = Vector3.one * olcek;
                GameObject s = Gercek.Dortgen("Golge", go.transform, "leke", false, new Color(0f, 0f, 0f, 0.6f)); s.transform.localPosition = new Vector3(0f, 0.012f, 0f); s.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); s.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
            }
            else Prims.Make(PrimitiveType.Cube, "Kaide", go.transform, new Vector3(0f, 0.6f, 0f), new Vector3(0.6f, 1.2f, 0.6f), Pal.Metal);
            return go.transform;
        }

        // ---------- Her kare ----------

        public void Tick(IGameInput inp, float dt)
        {
            PlayerController p = g.player; Kayis = Vector3.zero; Tutunuyor = false;
            if (isyan != null) IsyanTick(p, inp, dt);
            if (mod == OzelMod.TekMermi) TekTick(p); if (batan != null) BatanTick(p, dt); if (fitil != null) FitilTick(p, dt); if (borda != null) BordaTick(p, dt);
        }

        void IsyanTick(PlayerController p, IGameInput inp, float dt)
        {
            Vector3 v = p.transform.position - dumenYer; v.y = 0f; DumenUzak = v.magnitude; bool yeni, aldi, bitti, once = isyan.Yatiyor;
            float a = isyan.Tick(dt, DumenUzak <= DumenMenzil, out yeni, out aldi, out bitti); g.world.zorla = a;
            if (yeni) { carpti = false; g.audioHub.Play(Sfx.Dalga, 1f); g.audioHub.Play(Sfx.Warn, 1f); g.Haptic(0); if (isyan.Sayi == 1) g.ui.hud.Message("Kaptan gemiyi yatırıyor! TUTUN'a basılı tut", 3.5f); }
            if (aldi) { g.world.energy.Reset(); g.ui.hud.Buyuk("DÜMEN SENDE!", 1.4f); g.ui.hud.Message("Şimdi sen yatır: EĞ'e basılı tut", 3f); g.audioHub.Play(Sfx.Odul, 0.8f); g.Haptic(1); }
            if (bitti) { g.ui.hud.Buyuk("KAPTAN DÜMENİ ALDI", 1.4f); g.audioHub.Play(Sfx.Block, 0.8f); }
            Tutunuyor = EgKapali && inp.TiltHeld;
            float egim = isyan.Sende > 0f ? 0f : g.world.tilt.Angle; if (egim < 6f || Tutunuyor || p.Havada) return;
            Vector3 yon = g.world.SlideVector(); if (yon.sqrMagnitude < 1e-5f) return; yon.Normalize(); float hiz = Mathf.Lerp(1.5f, 6.2f, Mathf.InverseLerp(6f, 17f, egim)) * (p.Comelik ? 0.7f : 1f); Kayis = yon * hiz;
            float kx = g.level.halfW - g.cfg.player.edgeMargin - 0.06f; if (!carpti && Mathf.Abs(p.transform.position.x) >= kx && Mathf.Sign(yon.x) == Mathf.Sign(p.transform.position.x) && hiz > 2.5f)
            { carpti = true; p.Damage(15f * g.HasarK); p.Sars(1.6f); g.ui.hud.Buyuk("KÜPEŞTEYE ÇARPTIN", 1.1f); g.audioHub.Play(Sfx.Block, 1f); }
        }

        // ---------- Batan gemi ----------

        void BatanTick(PlayerController p, float dt)
        {
            int yakin = -1; for (int i = 0; i < 2; i++) { Vector3 v = p.transform.position - pompa[i]; v.y = 0f; PompaUzak[i] = v.magnitude; if (PompaUzak[i] <= DumenMenzil) yakin = i; }
            int c = batan.Tick(dt, yakin); if (c >= 0) { g.ui.hud.Buyuk("POMPA ÇALIŞTI", 1.3f); g.ui.hud.Message("Su çekiliyor", 2f); g.audioHub.Play(Sfx.Odul, 0.8f); g.audioHub.Play(Sfx.Kurma, 1f); g.Haptic(1); }
            if (yakin >= 0 && batan.tutus[yakin] > 0f && pompaT[yakin] != null) { vanaD += dt; if (vanaD > 0.45f) { vanaD = 0f; g.audioHub.Play(Sfx.Kart, 0.4f); } }
            float s = Mathf.Sin(batan.yatma * Mathf.Deg2Rad); g.world.zorlaZ = -batan.yatma; g.world.SeaRise = Mathf.MoveTowards(g.world.SeaRise, batan.Su * s - g.cfg.feel.seaLevel, dt * 6f);
            float derin = -g.world.HeightAboveSea(p.transform.position); suHiz = derin > 0.15f ? Mathf.Lerp(0.75f, 0.45f, derin / 0.9f) : 1f; if (derin > 0.3f) { suT += dt; if (suT > 0.55f) { suT = 0f; p.Damage(4f * Mathf.Max(1f, g.HasarK)); g.audioHub.Play(Sfx.Splash, 0.35f); g.ui.hud.Buyuk("SUDASIN, YUKARI ÇIK", 0.8f, true); } } else suT = 0f;
            for (int i = g.enemies.Count - 1; i >= 0; i--) { if (i >= g.enemies.Count) continue; Enemy e = g.enemies[i]; if (!e.Alive || e.Tirmaniyor || e.cfg.yuvada || e.kind == EnemyKind.Kaptan) continue; if (g.world.HeightAboveSea(e.transform.position) < -0.6f) e.Bogul(); }
        }

        // ---------- Fitil ----------

        void FitilTick(PlayerController p, float dt)
        {
            int acik = 0; Barrel yk = null; float en = 1e9f; foreach (Barrel b in g.level.barrels) { if (!b.gorev || !b.gameObject.activeSelf) continue; acik++; float u = (b.transform.position - p.transform.position).sqrMagnitude; if (u < en) { en = u; yk = b; } }
            yakinVaril = yk;
            if (fitil.Tick(dt, acik))
            {
                float yan = Random.value < 0.5f ? -1f : 1f; Vector3 k = new Vector3(yan * (g.level.halfW + 1.6f), 2.6f, Random.Range(-8f, 9f)); g.level.barrels.Add(Barrel.Firlat(g.level.root.transform, k, new Vector3(-yan * Random.Range(4.2f, 6.2f), 3.2f, 0f), fitil.sure)); g.audioHub.Play(Sfx.Warn, 0.8f); float a = Mathf.DeltaAngle(p.yaw, Mathf.Atan2(k.x - p.transform.position.x, k.z - p.transform.position.z) * Mathf.Rad2Deg);
                g.ui.hud.Buyuk(Mathf.Abs(a) > 135f ? "ARKANDA FİTİL!" : a > 0f ? "SAĞDA FİTİL!" : "SOLDA FİTİL!", 1f);
            }
            if (yk == null) return; if (en < 2.0f * 2.0f) { yk.tutus += dt; if (yk.tutus >= FitilModel.Sondur) { yk.Sondur(); sonen++; g.ui.hud.Buyuk("SÖNDÜ", 0.8f); g.audioHub.Play(Sfx.Odul, 0.6f); g.Haptic(0); g.puan.Toplam += 200; g.ui.hud.PuanGoster(200, 1); } } else yk.tutus = Mathf.Max(0f, yk.tutus - dt);
        }
        public void VarilDustu(Barrel b)
        {
            if (b.gorev) { b.gorev = false; sonen++; g.ui.hud.Buyuk("DENİZE GİTTİ", 0.9f); g.audioHub.Play(Sfx.Patlama, 0.35f); g.puan.Toplam += 300; g.ui.hud.PuanGoster(300, 1); }
            else if (b.patlar && borda != null && borda.Vurulur && borda.Yakin > 0.9f && Mathf.Sign(b.transform.position.x) == borda.Yan) { g.fx.Patla(b.transform.position); g.audioHub.Play(Sfx.Patlama, 0.9f); BotHasar(borda.canMax * 0.45f); g.ui.hud.Buyuk("VARİL BOTA DÜŞTÜ", 1.2f); }
        }
        public void FitilPatladi() { if (fitil == null) return; bool son = fitil.Patladi(); g.player.Sars(2.4f); g.Haptic(2); g.ui.hud.Buyuk(son ? "GEMİ PARÇALANDI" : "GEMİ HASAR ALDI  " + fitil.Govde + "/3", 1.6f); }

        // ---------- Borda ----------

        void BordaTick(PlayerController p, float dt)
        {
            bool geldi; bool cik = borda.Tick(dt, out geldi); if (geldi) { float a = Mathf.DeltaAngle(p.yaw, borda.Yan > 0f ? 90f : -90f); g.ui.hud.Buyuk(Mathf.Abs(a) > 135f ? "ARKADAN BOT!" : Mathf.Abs(a) < 45f ? "ÖNDEN BOT!" : a > 0f ? "SAĞDAN BOT!" : "SOLDAN BOT!", 1.5f); if (borda.Sayi == 1) g.ui.hud.Message("Damındaki kırmızı yakıt varillerini vur", 4f); g.audioHub.Play(Sfx.Warn, 1f); }
            if (cik && g.BotAskeri(borda.Yan, borda.Adam % 2 == 1)) borda.Adam++; bot.Tick(dt);
        }
        /// <summary>true: bot batti.</summary>
        public bool BotHasar(float v)
        {
            if (borda == null) return false; g.ui.hud.HedefCan(Mathf.Clamp01((borda.Can - v) / borda.canMax)); if (!borda.Hasar(v)) return false;
            g.fx.Patla(bot.Yakit); g.audioHub.Play(Sfx.Patlama, 1f); g.player.Sars(1.6f); g.Haptic(2); g.ui.hud.Buyuk("BOT BATIYOR!", 1.8f); g.puan.Toplam += 1500; g.ui.hud.PuanGoster(1500, 1); return true;
        }
        public void PatlamaOldu(Vector3 p, float R, float hasar) { if (borda != null && borda.Vurulur && (bot.Yakit - p).magnitude < R + 7f) BotHasar(borda.canMax * 0.34f); }
        public Vector3 BotYakit { get { return bot.Yakit; } }

        // ---------- Dunyadaki isaretler ----------

        /// <summary>Ekranda gosterilecek i. isaret; yoksa false.</summary>
        public bool Isaret(int i, out Vector3 yer, out string ad, out bool sicak)
        {
            yer = Vector3.zero; ad = ""; sicak = false;
            if (isyan != null) { if (i > 0 || !isyan.DumenAcik || DumenUzak <= DumenMenzil) return false; yer = dumenYer + Vector3.up * 1.9f; ad = "DÜMEN " + Mathf.RoundToInt(DumenUzak) + " M"; return true; }
            if (batan != null) { if (i > 1 || !batan.PompaAcik(i) || PompaUzak[i] <= DumenMenzil) return false; yer = pompa[i] + Vector3.up * 2.1f; ad = "POMPA " + Mathf.RoundToInt(PompaUzak[i]) + " M"; return true; }
            if (borda != null) { if (i > 0 || !borda.Vurulur) return false; yer = bot.Yakit + Vector3.up * 1.2f; ad = "YAKIT"; sicak = true; return true; }
            if (fitil != null) { int k = 0; foreach (Barrel b in g.level.barrels) { if (!b.gorev || !b.gameObject.activeSelf || k++ != i) continue; yer = b.transform.position + Vector3.up * 1.3f; ad = Mathf.CeilToInt(b.sayac) + " SN"; sicak = b.sayac < 7f; return true; } }
            return false;
        }

        void TekTick(PlayerController p) { if (atti && p.Weapon.Reloading) { atti = false; if (seri >= 3) g.ui.hud.Buyuk("SERİ BİTTİ  " + seri, 0.9f); seri = 0; if (!tekDendi) { tekDendi = true; g.ui.hud.Message("Iskaladın: mermi dolana kadar siper al", 3f); } } }

        /// <summary>Isi durbunu: oyuncu kamerasindan sonra, dron kapaliyken.</summary>
        public void Durbun(float udt)
        {
            if (pil == null) return; bool ist = g.player.NisanAcik && !g.dronGorus.Acik; bool bosOnce = pil.Bos, a = pil.Tick(udt, ist); if (pil.Bos && !bosOnce) { g.ui.hud.Buyuk("PİL BİTTİ", 0.9f); g.audioHub.Play(Sfx.Click, 0.8f); }
            termal = Mathf.MoveTowards(termal, a ? 1f : 0f, udt * 6f); if (g.dronGorus.Acik) return; Shader.SetGlobalVector("_AlTermal", termal <= 0f ? Vector4.zero : new Vector4(termal, termal, GercekDunya.Acik ? Mathf.Lerp(0.55f, 6.5f, GercekDunya.I.Karanlik) : 0f, 0f));
        }

        // ---------- Olaylar ----------

        public void Atti() { atti = true; }
        public void Dustu(Enemy e, bool deniz)
        {
            if (mod == OzelMod.TekMermi && e.kaynak == Kaynak.Silah && !deniz) { atti = false; seri++; enSeri = Mathf.Max(enSeri, seri); WeaponModel w = g.player.Weapon; w.Doldur(); w.Cooldown = Mathf.Min(w.Cooldown, 0.12f); g.audioHub.Play(Sfx.Kurma, 0.8f); if (seri >= 3) g.ui.hud.Buyuk("SERİ " + seri, 0.7f, seri % 5 != 0); if (seri % 5 == 0) { g.player.health.Heal(12f); g.audioHub.Play(Sfx.Odul, 0.5f); } }
            if (pil != null) pil.Doldur(0.12f);
            if (merdiven == null || !merdiven.Indirdi()) return;
            if (merdiven.Bitti) { if (g.level.cfg.hedef != Hedef.Merdiven) { merdiven.Basamak = merdiven.silah.Length - 1; } return; }
            g.player.TekSilahAl(merdiven.Silah); SilahDe("BASAMAK " + (merdiven.Basamak + 1) + "  "); g.audioHub.Play(Sfx.Odul, 0.6f); g.Haptic(0);
        }
        void SilahDe(string on) { g.ui.hud.Buyuk(on + Cephane.Silahlar[merdiven.Silah].ad, 1.1f); }
        public void Hasar(float v)
        {
            if (merdiven != null && merdiven.Hasar(v)) { g.player.TekSilahAl(merdiven.Silah); SilahDe("DÜŞTÜN  "); g.audioHub.Play(Sfx.Fall, 0.7f); }
        }

        /// <summary>Bolumden cikarken: dunyada iz birakmaz.</summary>
        public void Bitir() { if (bot != null) bot.Sil(); g.world.zorla = g.world.zorlaZ = 0f; g.world.SeaRise = 0f; Shader.SetGlobalVector("_AlTermal", Vector4.zero); }

        // ---------- Ekran satiri ----------

        /// <summary>Sol ustteki durum satiri ve cubugun doluluğu (-1: cubuk yok).</summary>
        public string Durum(out float dolu, out bool sicak)
        {
            sicak = false; dolu = -1f; LevelCfg c = g.level.cfg; string hs = c.hasarSinir > 0 ? "HASAR " + Mathf.CeilToInt(g.player.health.Toplam) + "/" + c.hasarSinir : "";
            switch (mod)
            {
                case OzelMod.Isyan:
                    if (isyan.Sende > 0f) { dolu = isyan.Sende / isyan.sende; return "DÜMEN SENDE  " + Mathf.CeilToInt(isyan.Sende); }
                    if (!isyan.DumenAcik) { dolu = 1f - isyan.Bekle / IsyanModel.DumenBekle; sicak = true; return "DÜMEN KİLİTLİ  " + Mathf.CeilToInt(isyan.Bekle); }
                    dolu = isyan.Tutus / IsyanModel.DumenSure; return DumenUzak <= DumenMenzil ? "DÜMENİ BIRAKMA" : "DÜMENE KOŞ  " + Mathf.RoundToInt(DumenUzak) + " M";
                case OzelMod.Merdiven: dolu = merdiven.Adam / (float)OzelKurali.BasamakAdam; return merdiven.Basamak >= merdiven.silah.Length - 1 ? "SON BASAMAK  " + merdiven.Adam + "/" + OzelKurali.BasamakAdam : "SIRADA " + Cephane.Silahlar[merdiven.silah[merdiven.Basamak + 1]].ad;
                case OzelMod.Batan:
                    int pk = PompaUzak[0] <= DumenMenzil ? 0 : PompaUzak[1] <= DumenMenzil ? 1 : -1; if (pk >= 0 && batan.PompaAcik(pk)) { dolu = batan.tutus[pk] / BatanModel.PompaSure; return "VANAYI ÇEVİR"; }
                    float m = Mathf.Max(0f, g.player.transform.position.z - batan.Su); dolu = 1f - Mathf.Clamp01((batan.Su - batan.bas) / (batan.son - batan.bas)); sicak = m < 4f; if (g.world.HeightAboveSea(g.player.transform.position) < -0.15f) return "SUDASIN"; return hs != "" ? hs : "SU " + Mathf.RoundToInt(m) + " M GERİDE";
                case OzelMod.Fitil: if (yakinVaril != null && yakinVaril.gorev && yakinVaril.tutus > 0f) { dolu = yakinVaril.tutus / FitilModel.Sondur; return "SÖNDÜRÜYORSUN"; } dolu = fitil.Govde / 3f; sicak = fitil.Govde == 1; return hs != "" ? hs : "GEMİ " + fitil.Govde + "/3";
                case OzelMod.Borda: if (hs != "" && !borda.Vurulur) return hs; if (borda.Vurulur) { dolu = borda.Can / borda.canMax; sicak = true; return borda.hal == BordaModel.Hal.Yanasiyor ? "BOT YANAŞIYOR" : borda.hal == BordaModel.Hal.Ayriliyor ? "BOT KAÇIYOR" : "BOT BORDADA"; } return "UFKU KOLLA";
                case OzelMod.Karartma: dolu = pil.Deger; sicak = pil.Bos; return hs != "" ? hs : pil.Bos ? "PİL DOLUYOR" : "DÜRBÜN PİLİ";
                default: if (hs != "") { dolu = 1f - g.player.health.Toplam / c.hasarSinir; sicak = dolu < 0.35f; return hs; } return seri > 1 ? "SERİ " + seri : "";
            }
        }
    }
}
