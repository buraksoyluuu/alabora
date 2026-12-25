using UnityEngine;
using UnityEngine.AI;

namespace Alabora
{
    /// <summary>Ozel oyun modlarinin oyun icindeki isleyisi. Kurallar OzelOyun.cs'te; burasi sahneye ve ekrana baglar.</summary>
    public class OzelMotor
    {
        readonly GameRoot g; public readonly OzelMod mod; public readonly int no;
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

        void DumenKur()
        {
            Transform kok = g.level.root.transform; dumenYer = Vector3.zero; float en = float.MaxValue;
            // Guvertenin ortasina en yakin bos yer: her yandan ulasilir
            for (float z = -4f; z <= 8f; z += 0.5f) for (float x = -3f; x <= 3f; x += 0.5f)
                {
                    Vector3 p = new Vector3(x, 0f, z); float u = Mathf.Abs(x) * 1.2f + Mathf.Abs(z - 2f); if (u >= en) continue; NavMeshHit h;
                    if (Physics.CheckBox(p + Vector3.up * 0.9f, new Vector3(1.0f, 0.75f, 1.0f), Quaternion.identity, Layers.LevelMask) || !NavMesh.SamplePosition(p, out h, 0.3f, NavMesh.AllAreas)) continue; en = u; dumenYer = p;
                }
            GameObject go = new GameObject("Dumen"); dumen = go.transform; dumen.SetParent(kok, false); dumen.localPosition = dumenYer;
            BoxCollider b = go.AddComponent<BoxCollider>(); b.center = new Vector3(0f, 0.62f, 0.02f); b.size = new Vector3(0.62f, 1.25f, 0.62f); NavMeshObstacle o = go.AddComponent<NavMeshObstacle>(); o.shape = NavMeshObstacleShape.Box; o.center = b.center; o.size = new Vector3(0.9f, 1.3f, 0.9f); o.carving = true;
            if (Gercek.Var)
            {
                Material mt = Gercek.Malzeme("dumen", "Canli", "_Renk", "dumen_renk", "_Normal", "duz_normal", "_Puruz", "dumen_puruz"); mt.SetVector("_Ayar", new Vector4(1f, 0.05f, 1f, 1f)); GameObject m = Gercek.Koy("dumen", dumen, mt); m.transform.localScale = Vector3.one * 1.12f;
                GameObject s = Gercek.Dortgen("Golge", dumen, "leke", false, new Color(0f, 0f, 0f, 0.6f)); s.transform.localPosition = new Vector3(0f, 0.012f, 0f); s.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); s.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
            }
            else Prims.Make(PrimitiveType.Cube, "Kaide", dumen, new Vector3(0f, 0.6f, 0f), new Vector3(0.6f, 1.2f, 0.6f), Pal.Metal);
        }

        // ---------- Her kare ----------

        public void Tick(IGameInput inp, float dt)
        {
            PlayerController p = g.player; Kayis = Vector3.zero; Tutunuyor = false;
            if (isyan != null) IsyanTick(p, inp, dt);
            if (mod == OzelMod.TekMermi) TekTick(p);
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
        public void Bitir() { g.world.zorla = 0f; Shader.SetGlobalVector("_AlTermal", Vector4.zero); }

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
                case OzelMod.Karartma: dolu = pil.Deger; sicak = pil.Bos; return hs != "" ? hs : pil.Bos ? "PİL DOLUYOR" : "DÜRBÜN PİLİ";
                default: if (hs != "") { dolu = 1f - g.player.health.Toplam / c.hasarSinir; sicak = dolu < 0.35f; return hs; } return seri > 1 ? "SERİ " + seri : "";
            }
        }
    }
}
