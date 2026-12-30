using NUnit.Framework;
using UnityEngine;

namespace Alabora.Tests
{
    /// <summary>Kural testleri: egim, enerji, kayma, hasar, kayit, gecisler.</summary>
    public class CoreTests
    {
        static GameConfig Cfg() { return ScriptableObject.CreateInstance<GameConfig>(); }

        // ---------- Egim ----------

        [Test]
        public void Egim_OluBolgeAltiYokSayilir()
        {
            Assert.AreEqual(0f, TiltModel.Shape(new Vector2(2.9f, 0f), 3f, 18f).magnitude, 1e-4f);
            Assert.AreEqual(5f, TiltModel.Shape(new Vector2(5f, 0f), 3f, 18f).magnitude, 1e-4f);
        }

        [Test]
        public void Egim_EnFazla18Derece()
        {
            Assert.AreEqual(18f, TiltModel.Shape(new Vector2(40f, 30f), 3f, 18f).magnitude, 1e-3f);
            GameConfig c = Cfg();
            TiltModel t = new TiltModel(c.tilt);
            t.Begin(new Vector3(0f, -1f, 0f));
            for (int i = 0; i < 200; i++) t.Update(new Vector2(90f, 0f), 0.02f);
            Assert.AreEqual(18f, t.Angle, 1e-3f);
        }

        [Test]
        public void Egim_BasmaAnindakiDurusSifirdir()
        {
            Vector3 held = new Vector3(0.2f, -0.7f, -0.68f).normalized;
            Assert.AreEqual(0f, TiltModel.FromGravity(held, held).magnitude, 1e-3f);
            // Dik tutarken saga 10 derece yatirma
            float r = 10f * Mathf.Deg2Rad;
            Vector2 v = TiltModel.FromGravity(new Vector3(0f, -1f, 0f), new Vector3(Mathf.Sin(r), -Mathf.Cos(r), 0f));
            Assert.AreEqual(10f, v.x, 0.05f);
            Assert.AreEqual(0f, v.y, 0.05f);
            // Duz tutarken saga 10 derece yatirma: ayni sonuc
            v = TiltModel.FromGravity(new Vector3(0f, 0f, -1f), new Vector3(Mathf.Sin(r), 0f, -Mathf.Cos(r)));
            Assert.AreEqual(10f, v.x, 0.05f);
            // Ust kenari ileri itme: one egim
            v = TiltModel.FromGravity(new Vector3(0f, -1f, 0f), new Vector3(0f, -Mathf.Cos(r), -Mathf.Sin(r)));
            Assert.AreEqual(10f, v.y, 0.05f);
            Assert.AreEqual(0f, v.x, 0.05f);
        }

        [Test]
        public void Egim_YercekimiYonuAciKadarDoner_GeometriDonmez()
        {
            GameConfig c = Cfg();
            TiltModel t = new TiltModel(c.tilt);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.down, t.GravityDir(Vector3.right, Vector3.forward)), 1e-3f);
            t.Begin(Vector3.down);
            for (int i = 0; i < 100; i++) t.Update(new Vector2(12f, 0f), 0.02f);
            Vector3 g = t.GravityDir(Vector3.right, Vector3.forward);
            Assert.AreEqual(12f, Vector3.Angle(Vector3.down, g), 0.01f);
            Assert.Greater(g.x, 0f);   // saga yatinca nesneler saga kayar
            t.End();
            for (int i = 0; i < 100; i++) t.Update(Vector2.zero, 0.02f);
            Assert.AreEqual(0f, t.Angle, 1e-4f);
        }

        // ---------- Enerji ----------

        [Test]
        public void Enerji_4SaniyeKullanim()
        {
            EnergyModel e = new EnergyModel(Cfg().tilt);
            float t = 0f;
            while (e.Tick(0.01f, true) && t < 10f) t += 0.01f;
            Assert.AreEqual(4f, t, 0.05f);
            Assert.AreEqual(0f, e.Value, 1e-4f);
        }

        [Test]
        public void Enerji_6SaniyedeDolar_BitinceBirakmadanCalismaz()
        {
            EnergyModel e = new EnergyModel(Cfg().tilt);
            for (int i = 0; i < 500; i++) e.Tick(0.01f, true);
            Assert.IsFalse(e.Active);
            Assert.IsFalse(e.Tick(0.01f, true));     // parmak hala basili: yeniden baslamaz
            e.Reset();
            while (e.Tick(0.01f, true)) { }
            float t = 0f;
            while (e.Value < 1f && t < 20f) { e.Tick(0.01f, false); t += 0.01f; }
            Assert.AreEqual(6f, t, 0.1f);
            Assert.IsTrue(e.Tick(0.01f, true));
        }

        [Test]
        public void Zaman_EgerkenHafifAgir()
        {
            Assert.AreEqual(0.75f, TimeRule.Scale(false, false, true, Cfg().tilt.timeScale), 1e-5f);   // testciler: yari hiz agir geliyor
            Assert.AreEqual(1f, TimeRule.Scale(false, false, false, 0.5f), 1e-5f);
            Assert.AreEqual(0f, TimeRule.Scale(true, false, true, 0.5f), 1e-5f);
            Assert.AreEqual(0f, TimeRule.Scale(false, true, false, 0.5f), 1e-5f);
        }

        // ---------- Kayma ----------

        [Test]
        public void Kayma_Kosucu8Derece()
        {
            EnemyCfg c = Cfg().Enemy(EnemyKind.Kosucu);
            Assert.IsFalse(EnemyRules.ShouldSlide(c, 0, 7.9f));
            Assert.IsTrue(EnemyRules.ShouldSlide(c, 0, 8f));
        }

        [Test]
        public void Kayma_Kalkanli14Derece()
        {
            EnemyCfg c = Cfg().Enemy(EnemyKind.Kalkanli);
            Assert.IsFalse(EnemyRules.ShouldSlide(c, 0, 13.9f));
            Assert.IsTrue(EnemyRules.ShouldSlide(c, 0, 14f));
            Assert.IsTrue(c.topples);
        }

        [Test]
        public void Kayma_MiknatisliAncakIkiAyakIsabetindenSonra()
        {
            EnemyCfg c = Cfg().Enemy(EnemyKind.Miknatisli);
            Assert.IsFalse(EnemyRules.ShouldSlide(c, 0, 18f));
            Assert.IsFalse(EnemyRules.ShouldSlide(c, 1, 18f));
            Assert.IsFalse(EnemyRules.ShouldSlide(c, 2, 7.9f));
            Assert.IsTrue(EnemyRules.ShouldSlide(c, 2, 8f));
            Assert.IsTrue(EnemyRules.IsFootHit(c, 0.3f));
            Assert.IsFalse(EnemyRules.IsFootHit(c, 1.2f));
        }

        // ---------- Hasar ----------

        [Test]
        public void Silah_Tabanca()
        {
            WeaponModel w = new WeaponModel(Cfg().weapons[0]);
            Assert.AreEqual(25f, w.ShotDamage, 1e-4f);
            Assert.AreEqual(12, w.Ammo);
            int shots = 0; float t = 0f;
            while (t < 1f - 1e-4f) { if (w.Fire()) shots++; w.Tick(0.01f); t += 0.01f; }
            Assert.AreEqual(4, shots);                       // saniyede 4 atis
            while (w.Ammo > 0) { if (!w.Fire()) w.Tick(0.01f); }
            Assert.IsTrue(w.Reloading);                      // sarjor bitince otomatik dolum
            float r = 0f;
            while (w.Reloading) { w.Tick(0.01f); r += 0.01f; }
            Assert.AreEqual(1.2f, r, 0.03f);
            Assert.AreEqual(12, w.Ammo);
        }

        [Test]
        public void Silah_Pompali()
        {
            WeaponCfg c = Cfg().weapons[1];
            WeaponModel w = new WeaponModel(c);
            Assert.AreEqual(8, c.pellets);
            Assert.AreEqual(14f, c.damage, 1e-4f);
            Assert.AreEqual(112f, w.ShotDamage, 1e-4f);
            Assert.Greater(w.ShotDamage, Cfg().Enemy(EnemyKind.Asker).hp, "yakindan tam isabet askeri tek atista durdurur (oyuncu istegi)");
            Assert.AreEqual(5, w.Ammo);
            Assert.IsTrue(w.Fire());
            Assert.IsFalse(w.Fire());                        // saniyede 1 atis
            for (int i = 0; i < 101; i++) w.Tick(0.01f);
            Assert.IsTrue(w.Fire());
            while (w.Ammo > 0) { if (!w.Fire()) w.Tick(0.05f); }
            float r = 0f;
            while (w.Reloading) { w.Tick(0.01f); r += 0.01f; }
            Assert.AreEqual(1.8f, r, 0.03f);
        }

        [Test]
        public void Hasar_KalkanOndenKorur()
        {
            EnemyCfg c = Cfg().Enemy(EnemyKind.Kalkanli);
            Vector3 fwd = Vector3.forward;
            Assert.IsTrue(EnemyRules.ShieldBlocks(c, fwd, Vector3.back, false));     // onden gelen atis
            Assert.IsFalse(EnemyRules.ShieldBlocks(c, fwd, Vector3.forward, false)); // arkadan
            Assert.IsFalse(EnemyRules.ShieldBlocks(c, fwd, Vector3.right, false));   // yandan
            Assert.IsFalse(EnemyRules.ShieldBlocks(c, fwd, Vector3.back, true));     // devrilmisken
            Assert.IsFalse(EnemyRules.ShieldBlocks(Cfg().Enemy(EnemyKind.Kosucu), fwd, Vector3.back, false));
        }

        [Test]
        public void Oyuncu_CanVeYenilenme()
        {
            GameConfig c = Cfg();
            HealthModel h = new HealthModel(c.player);
            Assert.AreEqual(100f, h.Hp, 1e-4f);
            Assert.AreEqual(5f, c.player.speed, 1e-4f);
            h.Damage(60f);
            for (int i = 0; i < 490; i++) h.Tick(0.01f);
            Assert.AreEqual(40f, h.Hp, 1e-3f);               // 5 sn dolmadan yenilenmez
            for (int i = 0; i < 110; i++) h.Tick(0.01f);
            Assert.AreEqual(50f, h.Hp, 1.5f);                // sonra saniyede 10
            for (int i = 0; i < 1000; i++) h.Tick(0.01f);
            Assert.AreEqual(60f, h.Hp, 1e-3f, "kendiliginden yuzde 60'a kadar"); h.Heal(30f); h.Tick(1f); Assert.AreEqual(90f, h.Hp, 1e-3f, "ustundeki can azalmaz");
            h.Damage(500f);
            Assert.IsTrue(h.Dead);
            h.Tick(10f);
            Assert.IsTrue(h.Dead);
        }

        [Test]
        public void Dusman_SayilarTasarimaUyar()
        {
            GameConfig c = Cfg();
            EnemyCfg k = c.Enemy(EnemyKind.Kosucu), s = c.Enemy(EnemyKind.Kalkanli), m = c.Enemy(EnemyKind.Miknatisli);
            Assert.AreEqual(50f, k.hp, 0f); Assert.AreEqual(4.5f, k.speed, 0f); Assert.AreEqual(15f, k.damage, 0f);
            Assert.AreEqual(75f, s.hp, 0f); Assert.AreEqual(2.5f, s.speed, 0f); Assert.AreEqual(25f, s.damage, 0f);
            Assert.AreEqual(100f, m.hp, 0f); Assert.AreEqual(1.5f, m.speed, 0f); Assert.AreEqual(10f, m.damage, 0f);
            Assert.AreEqual(15f, m.attackRange, 0f);
            Assert.IsTrue(m.ranged);
            Assert.AreEqual(0.5f, k.warnTime, 0f); Assert.AreEqual(0.5f, s.warnTime, 0f); Assert.AreEqual(0.5f, m.warnTime, 0f);
            Assert.AreEqual(0.04f, c.feel.hitStopSeconds, 1e-6f);
            Assert.AreEqual(3f, c.feel.aimAssistDegrees, 0f);
        }

        // ---------- Bolumler ve dalgalar ----------

        [Test]
        public void Bolumler_DusmanSayilari()
        {
            GameConfig c = Cfg();
            Assert.AreEqual(18, c.levels.Length);
            // kosucu, kalkanli, miknatisli, asker
            int[][] want = { new[] { 3, 0, 0, 9 }, new[] { 9, 0, 0, 9 }, new[] { 6, 5, 0, 7 }, new[] { 12, 5, 0, 7 }, new[] { 4, 2, 2, 7 }, new[] { 9, 4, 3, 6 } };
            for (int i = 0; i < 6; i++)
            {
                int r = 0, s = 0, m = 0, a = 0;
                foreach (WaveCfg w in c.levels[i].waves) { r += w.runners; s += w.shields; m += w.magnets; a += w.soldiers; }
                Assert.AreEqual(want[i][0], r); Assert.AreEqual(want[i][1], s); Assert.AreEqual(want[i][2], m); Assert.AreEqual(want[i][3], a);
            }
            Assert.Greater(c.levels[1].barrels, 0);
            Assert.IsFalse(c.levels[2].shotgun);
            Assert.IsTrue(c.levels[3].shotgun);
            Assert.AreEqual(3, c.levels[5].waves.Length);
            Assert.IsTrue(c.levels[5].helicopter);
        }

        [Test]
        public void Ada_HerBolumGecerli_GiderekKalabalik()
        {
            GameConfig c = Cfg();
            for (int i = 6; i < 12; i++)
            {
                LevelCfg l = c.levels[i]; Assert.AreEqual(1, l.mekan); Assert.IsTrue(l.barrels >= 3, "patlayan varil");
                foreach (WaveCfg w in l.waves) Assert.IsTrue(w.nisanci <= 2, "iki kule var");
            }
            Assert.IsTrue(c.levels[11].iskele); Assert.AreEqual(1, c.levels[11].waves[2].kaptan);
        }

        [Test]
        public void Kuzey_BolumlerGecerli_EskiKayitTasinir()
        {
            GameConfig c = Cfg(); for (int i = 12; i < 18; i++) { LevelCfg l = c.levels[i]; Assert.AreEqual(2, l.mekan); foreach (WaveCfg w in l.waves) Assert.IsTrue(w.nisanci <= 2, "iki kule var"); } Assert.IsTrue(c.levels[17].amiral && c.levels[17].KaptanVar); Assert.IsFalse(c.levels[16].KaptanVar); Assert.IsTrue(c.levels.Length < GameConfig.SonsuzNo);
            SaveData s = SaveData.Parse("v=1;unlocked=12;yildiz=333333333331;rekor=5,0,0,0,0,0,0,0,0,0,0,7,15300;kariyer=15300", 18); Assert.AreEqual(13, s.unlocked, "Kaptan'i yenen KUZEY'e gecer"); Assert.AreEqual(15300, s.rekor[GameConfig.SonsuzNo], "kariyer rekoru kaybolmaz"); Assert.AreEqual(0, s.rekor[12]); Assert.AreEqual(7, s.rekor[11]);
            SaveData y = SaveData.Parse(s.Serialize(), 18); Assert.AreEqual(15300, y.rekor[GameConfig.SonsuzNo]); Assert.AreEqual(12, SaveData.Parse("v=1;unlocked=12;yildiz=333333333330", 18).unlocked, "Kaptan yenilmeden acilmaz");
        }

        [Test]
        public void EgVeSilah_Dengesi()
        {
            Assert.AreEqual(6f, EgKurali.Dolum(0)); Assert.Greater(EgKurali.Dolum(6), 10f); Assert.Greater(EgKurali.Silah(EnemyKind.Asker, true, false), EgKurali.Silah(EnemyKind.Asker, false, false)); Assert.Greater(EgKurali.Silah(EnemyKind.Asker, false, false), 0.23f * EgKurali.DenizK(6), "silah EG'i denizden cok doldurur");
            Assert.IsFalse(EgKurali.Kilit(0, 3)); Assert.IsFalse(EgKurali.Kilit(2, 0)); Assert.IsTrue(EgKurali.Kilit(2, 1)); Assert.IsFalse(EgKurali.Kilit(2, 2)); Assert.IsTrue(EgKurali.Kilit(4, 7));
            Assert.IsTrue(Yildiz.Denge(10, 20)); Assert.IsFalse(Yildiz.Denge(20, 20), "yalniz EG yildiz getirmez"); Assert.IsFalse(Yildiz.Denge(0, 20)); GameConfig c = Cfg(); for (int i = 0; i < 3; i++) Assert.AreEqual(0, c.levels[i].egKilit);
        }

        [Test]
        public void Kariyer_MekanDegisir_AkinlarAyniKalir()
        {
            for (int i = 0; i < 10; i++) Assert.AreEqual(1, KariyerKurali.Mekan(i)); for (int i = 10; i < 15; i++) Assert.AreEqual(2, KariyerKurali.Mekan(i)); Assert.AreEqual(1, KariyerKurali.Mekan(15)); Assert.AreEqual(2, KariyerKurali.Mekan(20)); Assert.IsFalse(KariyerKurali.Yagmur(20));
            LevelCfg c = Cfg().sonsuz; WaveCfg[] w = c.waves; KariyerKurali.MekanKur(c, 10); Assert.AreEqual(2, c.mekan); Assert.Greater(c.zipkinHer, 2); KariyerKurali.MekanKur(c, 15); Assert.AreEqual(1, c.mekan); Assert.AreEqual(0, c.zipkinHer); Assert.AreEqual(1f, c.iadeK); Assert.IsTrue(w == c.waves);
        }

        [Test]
        public void Zipkin_VeBuzVurusu_Kurallari()
        {
            float kosu = Cfg().player.speed; Assert.Less(ZipkinKurali.Hiz(10f, false, false), kosu, "yuruyen kurtulabilir"); Assert.Less(ZipkinKurali.Hiz(10f, true, false), ZipkinKurali.Hiz(10f, false, false)); int n = 0; for (int i = 0; i < 9; i++) if (ZipkinKurali.Zipkinci(EnemyKind.Asker, 3, i)) n++; Assert.AreEqual(3, n); Assert.IsFalse(ZipkinKurali.Zipkinci(EnemyKind.Kosucu, 3, 2)); Assert.IsFalse(ZipkinKurali.Zipkinci(EnemyKind.Asker, 0, 2));
            BuzVurusu b = new BuzVurusu(); float ilk = -1f, uy = -1f, enCok = 0f, t = 0f; for (int i = 0; i < 1200; i++) { bool u, v; t += 0.02f; float a = b.Tick(0.02f, 1f, out u, out v); if (u && uy < 0f) uy = t; if (v && ilk < 0f) ilk = t; if (b.Sayi == 1) enCok = Mathf.Max(enCok, Mathf.Abs(a)); } Assert.AreEqual(BuzVurusu.Uyari, ilk - uy, 0.1f, "sirenden sonra kacacak sure"); Assert.AreEqual(BuzVurusu.Aci, enCok, 0.3f);
        }

        [Test]
        public void Techizat_SozVerir_KalicidirVeSinirlidir()
        {
            Assert.AreEqual(18, Techizat.Tablo.Length); MemoryStore st = new MemoryStore(); SaveData s = SaveData.Load(st, 18);
            Assert.AreEqual(2, Techizat.Siradaki(0)); Assert.AreEqual(0, Techizat.Bekleyen(s)); Donanim d = Donanim.Hesapla(0, s.guc, true); Assert.AreEqual(1, d.Adet); Assert.AreEqual(2, d.Sonraki(2));
            for (int i = 0; i < 18; i++) { s.CompleteLevel(i, 18); s.YildizVer(i, 1); }
            Assert.AreEqual(18, Techizat.Biten(s)); Assert.AreEqual(-1, Techizat.Siradaki(18)); int hak = Techizat.Bekleyen(s); Assert.AreEqual(9, hak); Gorevler.GiysiKontrol(s); Assert.IsTrue(s.env.giysi[24], "Amiral kaplamasi");
            for (int i = 0; i < hak; i++) { Guc[] k = Techizat.Kartlar(s); Assert.IsTrue(k[0] != k[1] && k[1] != k[2] && k[0] != k[2]); Assert.IsTrue(Techizat.Sec(s, k[i % 3])); }
            Assert.IsFalse(Techizat.Sec(s, Guc.Denge), "hak bitti"); s.Store(st); SaveData r = SaveData.Load(st, 18); int t = 0; foreach (int x in r.guc) t += x; Assert.AreEqual(9, t); Assert.AreEqual(0, Techizat.Bekleyen(r));
            d = Donanim.Hesapla(12, r.guc, true); Assert.IsFalse(d.krampon || d.termal); Assert.IsTrue(Donanim.Hesapla(18, r.guc, true).krampon && Donanim.Hesapla(18, r.guc, true).termal); Assert.AreEqual(4, d.Adet); Assert.IsTrue(d.delici && d.can >= 25f); int c = 2; for (int i = 0; i < 4; i++) c = d.Sonraki(c); Assert.AreEqual(2, c, "dort basista basa doner");
            Assert.AreEqual(27f, d.Silah(Cfg().weapons[2], 2).damage, 1e-3f); Assert.AreEqual(20f, Cfg().weapons[2].damage, 1e-3f, "asil sayi bozulmaz");
        }

        [Test]
        public void Atis_HareketEdenZorVurulur_MenzilAcilir()
        {
            float dur = AtisKurali.Sans(13f, 0f, false, false), kos = AtisKurali.Sans(13f, 1f, false, false); Assert.IsTrue(dur > 0.6f && kos < dur * 0.5f, dur + " " + kos);
            Assert.Less(AtisKurali.Sans(13f, 0f, true, false), dur); Assert.Less(AtisKurali.Sans(13f, 0f, false, true), dur); Assert.Less(AtisKurali.Sans(20f, 0f, false, false), dur);
            Assert.AreEqual(0f, AtisKurali.EkMenzil(0, 0), 1e-4f); Assert.Greater(AtisKurali.EkMenzil(10, 0), 4f); Assert.IsTrue(AtisKurali.EkMenzil(40, 11) <= 9f);
        }

        [Test]
        public void Gorev_Puan_Sonsuz()
        {
            GameConfig c = Cfg(); foreach (LevelCfg l in c.levels)
            {
                int n = 0; foreach (WaveCfg w in l.waves) n += w.nisanci;
                if (l.hedef == Hedef.NisanciAvi) Assert.IsTrue(n >= l.hedefSayi); if (l.hedef == Hedef.DenizeDok) Assert.IsTrue(l.Total >= l.hedefSayi + 6, "gorev icin yeterli dusman");
            }
            Puan p = new Puan(); Assert.AreEqual(100, p.Ekle(100)); p.Tick(1f); Assert.AreEqual(200, p.Ekle(100)); for (int i = 0; i < 6; i++) p.Ekle(100); Assert.AreEqual(5, p.Carpan); p.Tick(Puan.Sure + 0.1f); Assert.AreEqual(1, p.Carpan);
            Assert.IsTrue(Puan.Taban(EnemyKind.Asker, true, false, true) > Puan.Taban(EnemyKind.Asker, false, true, false));
            WaveCfg[] d = c.Bolum(GameConfig.SonsuzNo).waves; for (int i = 10; i < d.Length; i++) { Assert.IsTrue(d[i].Total > d[i - 10].Total, "akin " + i); Assert.IsTrue(d[i].nisanci <= 2); }
            MemoryStore st = new MemoryStore(); SaveData s = SaveData.Load(st, 12); Assert.IsTrue(s.RekorMu(12, 5400)); Assert.IsFalse(s.RekorMu(12, 300)); s.usta = true; s.YildizVer(3, 2); s.Store(st); SaveData r = SaveData.Load(st, 12); Assert.AreEqual(5400, r.rekor[12]); Assert.IsTrue(r.usta); Assert.AreEqual(2, r.YildizAl(3)); r.usta = false; Assert.AreEqual(0, r.YildizAl(3));
        }

        [Test]
        public void Kariyer_KademeBossKomutanRutbe()
        {
            WaveCfg[] d = Cfg().Bolum(GameConfig.SonsuzNo).waves; for (int i = 0; i < 30; i++) { Assert.AreEqual(i % 5 == 4 ? 1 : 0, d[i].kaptan, "akin " + i); if (i % 5 == 2) Assert.AreEqual(1, d[i].komutan); }
            for (int i = 1; i < 40; i++) { Assert.IsTrue(KariyerKurali.Kademe(i) >= KariyerKurali.Kademe(i - 1)); Assert.IsTrue(KariyerKurali.Hasar(i) > KariyerKurali.Hasar(i - 1)); Assert.IsTrue(KariyerKurali.Uyari(i) <= KariyerKurali.Uyari(i - 1) + 1e-4f); }
            Assert.AreEqual(0, KariyerKurali.Kademe(0)); Assert.AreEqual(3, KariyerKurali.Kademe(15)); Assert.IsTrue(KariyerKurali.BossCan(9) > KariyerKurali.BossCan(4) * 1.4f);
            Assert.AreEqual(0, KariyerKurali.Rutbe(9999)); Assert.AreEqual(1, KariyerKurali.Rutbe(10000)); Assert.AreEqual(KariyerKurali.Rutbeler.Length, KariyerKurali.Esik.Length); Assert.AreEqual("1.215.300", KariyerKurali.Sayi(1215300)); Assert.AreEqual("900", KariyerKurali.Sayi(900));
            SaveData s = SaveData.Parse("v=1;unlocked=9;rekor=0,0,0,0,0,0,0,0,0,0,0,0,15300", 12); Assert.AreEqual(15300, s.kariyer, "eski rekor rutbeye sayilir"); s.kariyer = 70000; s.enIyiAkin = 8; SaveData r = SaveData.Parse(s.Serialize(), 12); Assert.AreEqual(70000, r.kariyer); Assert.AreEqual(8, r.enIyiAkin); Assert.AreEqual(3, r.Rutbe);
        }

        [Test]
        public void Sarjor_AdimAdim_MermiTakilincaGelir()
        {
            WeaponModel w = new WeaponModel(Cfg().weapons[2]); w.Ammo = 4; w.StartReload(); string a = ""; float t = 0f, tak = 0f;
            while (w.Reloading && t < 5f) { w.Tick(0.01f); t += 0.01f; if (w.Adim > 0) a += w.Adim; if (w.Adim == 1) Assert.AreEqual(4, w.Ammo); if (w.Adim == 2) { tak = t; Assert.AreEqual(20, w.Ammo); Assert.IsFalse(w.CanFire); } }
            Assert.AreEqual("123", a); Assert.AreEqual(2f, t, 0.03f); Assert.IsTrue(tak > 0.9f && tak < 1.4f, "" + tak);
            WeaponModel b = new WeaponModel(Cfg().weapons[2]); b.Ammo = 1; b.StartReload(); b.Tick(5f); Assert.AreEqual(20, b.Ammo, "tek uzun karede de dolar"); Assert.IsTrue(b.CanFire);
        }

        [Test]
        public void Dron_SureSarjVeTirmanis()
        {
            DronModel d = new DronModel(0f); Assert.IsTrue(d.Hazir && d.Ac()); Assert.IsFalse(d.Ac()); d.Tick(DronModel.Sure - 0.1f); Assert.IsTrue(d.Acik); d.Tick(0.2f); Assert.IsFalse(d.Acik); Assert.IsFalse(d.Hazir); d.Tick(DronModel.Sarj - 1f); Assert.IsFalse(d.Hazir); d.Tick(1.1f); Assert.IsTrue(d.Hazir);
            d.Ac(); d.Kapat(); Assert.IsFalse(d.Hazir, "erken kapatmak sarji atlatmaz"); DronModel g = new DronModel(2f); g.Ac(); g.Tick(DronModel.Sure + 2.5f); Assert.IsTrue(g.Acik);
            float y, dis; Tirmanis.Yer(0f, out y, out dis); Assert.IsTrue(y < -2f && dis > 0f); Tirmanis.Yer(Tirmanis.Toplam, out y, out dis); Assert.AreEqual(0f, y, 1e-3f); Assert.AreEqual(-0.9f, dis, 1e-3f); Assert.AreEqual(0, Tirmanis.Siklik(0));
        }

        [Test]
        public void DenizDalgasi_UyarirVurur_SinirIcinde_TekliArali()
        {
            DalgaModel d = new DalgaModel(10f, 4); int uyari = 0; float enCok = 0f, t = 0f; bool vurdu = false;
            while (t < 120f)
            {
                bool u; float a = d.Tick(0.02f, out u); t += 0.02f; if (u) uyari++;
                if (d.Uyariyor) Assert.IsTrue(Mathf.Abs(a) < 8f, "uyari evresinde kimse kaymaz");
                if (d.Vuruyor && Mathf.Abs(a) > 8f) { vurdu = true; Assert.IsTrue(a * d.Yon > 0f); }
                enCok = Mathf.Max(enCok, Mathf.Abs(a));
            }
            Assert.IsTrue(vurdu); Assert.IsTrue(uyari >= 7 && uyari <= 12, "" + uyari); Assert.AreEqual(DalgaModel.Tepe, enCok, 0.2f);
            bool x; DalgaModel yok = new DalgaModel(0f, 1); for (int i = 0; i < 2000; i++) Assert.AreEqual(0f, yok.Tick(0.05f, out x), 0f);
            TiltModel m = new TiltModel(Cfg().tilt); for (int i = 0; i < 200; i++) m.Update(Vector2.zero, 0.02f, new Vector2(12f, 0f)); Assert.AreEqual(12f, m.Angle, 0.2f);
            m.Begin(Vector3.down); for (int i = 0; i < 200; i++) m.Update(new Vector2(18f, 0f), 0.02f, new Vector2(12f, 0f)); Assert.AreEqual(18f, m.Angle, 0.2f);
        }

        [Test]
        public void Yildiz_VeKayit()
        {
            Assert.AreEqual(3, Yildiz.Hesap(50f, 10, 20)); Assert.AreEqual(3, Yildiz.Hesap(130f, 14, 33), "kalabalik bolumde sinir genis"); Assert.AreEqual(1, Yildiz.Hesap(200f, 2, 20)); Assert.AreEqual(2, Yildiz.Hesap(200f, 8, 20));
            MemoryStore st = new MemoryStore(); SaveData s = SaveData.Load(st, 12); s.YildizVer(0, 2); s.YildizVer(0, 1); s.YildizVer(7, 3); s.Store(st);
            SaveData r = SaveData.Load(st, 12); Assert.AreEqual(2, r.YildizAl(0)); Assert.AreEqual(3, r.YildizAl(7)); Assert.AreEqual(5, r.ToplamYildiz);
            Assert.AreEqual(7, SaveData.Parse("v=1;unlocked=6", 12).unlocked, "eski surumde sona gelen adaya gecebilir"); Assert.AreEqual(6, SaveData.Parse("unlocked=6;yildiz=333330", 12).unlocked);
        }

        [Test]
        public void Dalga_AyniAndaEnFazla8_VeHepsiDogar()
        {
            GameConfig c = Cfg();
            for (int li = 0; li < c.levels.Length; li++)
            {
                WaveDirector d = new WaveDirector(c.levels[li], c.feel.maxAliveEnemies);
                int maxAlive = 0; float t = 0f;
                while (!d.Cleared && t < 2000f)
                {
                    d.Tick(0.1f, k => true);
                    if (d.Alive > maxAlive) maxAlive = d.Alive;
                    if (d.Alive >= 8 || (d.Alive > 0 && (int)(t * 10) % 37 == 0)) d.OnDead();
                    t += 0.1f;
                }
                Assert.IsTrue(d.Cleared, "bolum " + (li + 1));
                Assert.AreEqual(c.levels[li].Total, d.Spawned);
                Assert.AreEqual(c.levels[li].Total, d.Killed);
                Assert.IsTrue(maxAlive <= 8);
            }
        }

        [Test]
        public void Pompali_AskerinAtesMesafesineYetisir()
        {
            GameConfig c = Cfg(); WeaponCfg p = c.weapons[1];
            Assert.Greater(p.range, c.Enemy(EnemyKind.Asker).attackRange * 1.5f, "asker ates ederken pompali da ulasmali");
            Assert.AreEqual(1f, WeaponModel.MesafeCarpani(p, 8f), 1e-4f); Assert.AreEqual(0.35f, WeaponModel.MesafeCarpani(p, 30f), 1e-3f);
            Assert.Less(WeaponModel.MesafeCarpani(p, 20f), 1f); Assert.AreEqual(1f, WeaponModel.MesafeCarpani(c.weapons[2], 30f), 1e-4f);
        }

        [Test]
        public void Kenari_GecenDusmanGeriCekilmez()
        {
            Assert.IsFalse(EnemyRules.KenariGecti(5.0f, 0f, 5.5f, 17f)); Assert.IsTrue(EnemyRules.KenariGecti(5.45f, 0f, 5.5f, 17f));
            Assert.IsTrue(EnemyRules.KenariGecti(-5.6f, 3f, 5.5f, 17f)); Assert.IsTrue(EnemyRules.KenariGecti(0f, 16.95f, 5.5f, 17f));
        }

        static float Oynat(System.Func<int, Vector2> ham, int kare, float yonKendi, out int terslik, out float ilkAsker, out float gezinme)
        {
            TiltCfg c = Cfg().tilt; EgimKarari k = new EgimKarari(); TiltModel t = new TiltModel(c); k.Basla(); t.Begin(Vector3.down);
            terslik = 0; ilkAsker = -1f; gezinme = 0f; float once = 0f, d0 = 0f;
            for (int i = 0; i < kare; i++)
            {
                t.Update(k.Tick(ham(i), () => new Vector2(yonKendi, 0f), c, 1f / 60f), 1f / 60f);
                float x = t.Current.x, d = x - once; once = x;
                if (Mathf.Abs(d) > 0.15f) { if (d * d0 < 0f) terslik++; d0 = d; }
                if (ilkAsker < 0f && t.Angle >= 8f) ilkAsker = (i + 1) / 60f;
                if (i > 40) gezinme += Mathf.Abs(d);
            }
            return t.Current.x;
        }

        [Test]
        public void Egme_ElTitremesiPlatformuSallamaz()
        {
            // Kayittaki hata: hafif yatik ve titreyen elde ekran saniyede 11 kez yon degistiriyordu
            System.Random r = new System.Random(5); int ters; float ilk, gez;
            float x = Oynat(i => new Vector2(4f + (float)(r.NextDouble() * 8.0 - 4.0), (float)(r.NextDouble() * 6.0 - 3.0)), 180, 1f, out ters, out ilk, out gez);
            Assert.IsTrue(ters <= 1, "yon degisimi " + ters); Assert.Greater(x, 9f); Assert.Less(gez, 6f, "gezinme " + gez);
            x = Oynat(i => new Vector2((float)(r.NextDouble() * 6.0 - 3.0), 0f), 180, -1f, out ters, out ilk, out gez);   // telefon duz, el titrek
            Assert.IsTrue(ters <= 1); Assert.Less(x, -9f); Assert.Less(gez, 6f);
        }

        [Test]
        public void Egme_Seri_VeBelirginTersYatistaDoner()
        {
            int ters; float ilk, gez;
            Oynat(i => new Vector2(9f, 0f), 60, -1f, out ters, out ilk, out gez);
            Assert.IsTrue(ilk > 0f && ilk < 0.2f, "asker 0,2 sn icinde kaymali: " + ilk); Assert.AreEqual(0, ters);
            float x = Oynat(i => new Vector2(i < 60 ? 12f : -12f, 0f), 150, 1f, out ters, out ilk, out gez); Assert.Less(x, -9f, "bilerek ters yatirinca doner");
            x = Oynat(i => Vector2.zero, 60, 1f, out ters, out ilk, out gez); Assert.IsTrue(ilk < 0.45f && x > 12f, "duz telefonda kendisi yatar");
        }

        [Test]
        public void Egme_BasarkenYapilanYatisKaybolmaz()
        {
            DogalDurus d = new DogalDurus(); Vector3 duz = new Vector3(0f, -0.8f, -0.6f);
            for (int i = 0; i < 180; i++) d.Tick(duz, 1f / 60f);
            float a = 10f * Mathf.Deg2Rad; Vector3 yatik = new Vector3(-duz.y * Mathf.Sin(a), duz.y * Mathf.Cos(a), duz.z);
            for (int i = 0; i < 9; i++) d.Tick(yatik, 1f / 60f);
            Assert.Greater(Mathf.Abs(TiltModel.FromGravity(d.Yon, yatik).x) * Cfg().tilt.sensorGain, 5f);
        }

        [Test]
        public void Can_RenkVeEkranEsikleri()
        {
            Assert.AreEqual(0, CanGosterge.Kademe(0.61f)); Assert.AreEqual(1, CanGosterge.Kademe(0.6f)); Assert.AreEqual(1, CanGosterge.Kademe(0.36f)); Assert.AreEqual(2, CanGosterge.Kademe(0.35f));
            Assert.AreEqual(0f, CanGosterge.Kan(0.36f), 0f); Assert.AreEqual(0f, CanGosterge.Kan(0f), 0f); Assert.Less(CanGosterge.KalpAraligi(0.05f), CanGosterge.KalpAraligi(0.34f));
            Assert.Greater(CanGosterge.Kan(0.24f), 0.2f); Assert.Greater(CanGosterge.Kan(0.05f), CanGosterge.Kan(0.2f));
        }

        [Test]
        public void Zincir_SuresiDolunca_Sifirlanir()
        {
            Zincir z = new Zincir();
            Assert.AreEqual(1, z.Dustu()); z.Tick(1f); Assert.AreEqual(2, z.Dustu()); z.Tick(3.9f); Assert.AreEqual(3, z.Dustu());
            z.Tick(Zincir.Sure + 0.1f); Assert.AreEqual(1, z.Dustu()); Assert.AreEqual(3, z.EnIyi); Assert.AreEqual(1f, Zincir.IadeK(5)); Assert.AreEqual(0.5f, Zincir.IadeK(6)); Assert.AreEqual(0.2f, Zincir.IadeK(11));
        }

        [Test]
        public void Silah_DoldurmaOyuncuda_YalnizSonMermilerdeKendiliginden()
        {
            WeaponModel w = new WeaponModel(Cfg().weapons[2]);
            Assert.IsFalse(w.TazeleGerek(5f), "dolu sarjor");
            w.Ammo = 8; Assert.IsFalse(w.TazeleGerek(9f), "8 mermi varken karar oyuncunun"); w.Ammo = 3; Assert.IsFalse(w.TazeleGerek(1f), "hedef yeni kayboldu"); Assert.IsTrue(w.TazeleGerek(3f));
            w.StartReload(); Assert.IsFalse(w.TazeleGerek(3f), "zaten doluyor");
            w.Doldur(); Assert.AreEqual(20, w.Ammo); Assert.IsFalse(w.Reloading);
        }

        [Test]
        public void KafaVurusu_YalnizUstBolge_VeCanSiniri()
        {
            GameConfig c = Cfg(); EnemyCfg a = c.Enemy(EnemyKind.Asker);
            Assert.IsTrue(EnemyRules.IsHeadHit(a, 1.65f)); Assert.IsFalse(EnemyRules.IsHeadHit(a, 1.2f));
            HealthModel h = new HealthModel(c.player); h.Damage(5f); h.Heal(10f); Assert.AreEqual(100f, h.Hp, 1e-3f);
            h.Damage(200f); h.Heal(10f); Assert.IsTrue(h.Dead, "olu oyuncu iyilesmez");
        }

        [Test]
        public void Dalga_DogamazsaTekrarDener()
        {
            GameConfig c = Cfg();
            WaveDirector d = new WaveDirector(c.levels[0], 8);
            for (int i = 0; i < 100; i++) d.Tick(0.1f, k => false);
            Assert.AreEqual(0, d.Spawned);
            Assert.IsFalse(d.Cleared);
            for (int i = 0; i < 20; i++) d.Tick(0.1f, k => true);
            Assert.Greater(d.Spawned, 0);
        }

        [Test]
        public void Yardim_SeriKaybettikceKolaylasir_KazanincaSifirlanir()
        {
            Yardim y = new Yardim(); y.Basla(2); float once = y.Hasar;
            Assert.AreEqual(1f, once, 1e-4f);
            for (int i = 0; i < 6; i++) { y.Kaybetti(); Assert.IsTrue(y.Hasar <= once && y.Hasar > 0.3f); once = y.Hasar; y.Basla(2); }
            y.Kazandi(); Assert.AreEqual(1f, y.Hasar, 1e-4f);
            y.Kaybetti(); y.Basla(3); Assert.AreEqual(1f, y.Hasar, 1e-4f);
        }

        // ---------- Kayit ----------

        [Test]
        public void Kayit_YazOku()
        {
            MemoryStore store = new MemoryStore();
            SaveData s = new SaveData();
            s.CompleteLevel(0, 6); s.CompleteLevel(1, 6);
            s.sensitivity = 1.5f; s.volume = 0.25f; s.haptics = false; s.sensor = false; s.shake = false; s.autoFire = true;
            s.Store(store);
            SaveData r = SaveData.Load(store, 6);
            Assert.AreEqual(3, r.unlocked);
            Assert.AreEqual(1.5f, r.sensitivity, 1e-3f);
            Assert.AreEqual(0.25f, r.volume, 1e-3f);
            Assert.IsFalse(r.haptics); Assert.IsFalse(r.sensor); Assert.IsFalse(r.shake); Assert.IsTrue(r.autoFire);
            Assert.IsTrue(r.IsUnlocked(2)); Assert.IsFalse(r.IsUnlocked(3));
        }

        [Test]
        public void Kayit_BozukVeriVarsayilanaDoner_KilitSinirlari()
        {
            SaveData d = SaveData.Parse("cop;;=;unlocked=abc;vol=9;bakis=-4", 6);
            Assert.AreEqual(1, d.unlocked);
            Assert.AreEqual(1f, d.volume, 1e-4f);
            Assert.AreEqual(0.3f, d.sensitivity, 1e-4f);
            Assert.AreEqual(1, SaveData.Parse(null, 6).unlocked);
            Assert.AreEqual(6, SaveData.Parse("unlocked=99", 6).unlocked);
            SaveData s = new SaveData();
            s.CompleteLevel(5, 6);
            Assert.AreEqual(6, s.unlocked);
            s.CompleteLevel(0, 6);
            Assert.AreEqual(6, s.unlocked);   // ilerleme geri gitmez
        }

        // ---------- Gecisler ----------

        [Test]
        public void Gecis_TumAkis()
        {
            ScreenFlow f = new ScreenFlow();
            int changes = 0; f.Changed += id => changes++;
            Assert.IsTrue(f.Go(ScreenId.LevelSelect));
            Assert.IsTrue(f.Go(ScreenId.Game));
            Assert.IsTrue(f.Go(ScreenId.Pause));
            Assert.IsTrue(f.Go(ScreenId.Settings));
            Assert.IsTrue(f.Back());
            Assert.AreEqual(ScreenId.Pause, f.Current);
            Assert.IsTrue(f.Go(ScreenId.Game));
            Assert.IsTrue(f.Go(ScreenId.Lose));
            Assert.IsTrue(f.Go(ScreenId.Game));
            Assert.IsTrue(f.Go(ScreenId.Win));
            Assert.IsTrue(f.Go(ScreenId.MainMenu));
            Assert.IsTrue(f.Go(ScreenId.Settings));
            Assert.IsTrue(f.Back());
            Assert.AreEqual(ScreenId.MainMenu, f.Current);
            Assert.AreEqual(12, changes);
        }

        [Test]
        public void Gecis_IzinsizlerReddedilir()
        {
            ScreenFlow f = new ScreenFlow();
            Assert.IsFalse(f.Go(ScreenId.Pause));
            Assert.IsFalse(f.Go(ScreenId.Win));
            Assert.IsFalse(f.Back());
            f.Go(ScreenId.Game);
            Assert.IsFalse(f.Go(ScreenId.MainMenu));     // oyundan cikis duraklatma uzerinden
            Assert.IsFalse(f.Go(ScreenId.Settings));
            f.Go(ScreenId.Win);
            Assert.IsFalse(f.Go(ScreenId.Pause));
            Assert.AreEqual(ScreenId.Win, f.Current);
        }

        // ---------- Animasyon ----------

        [Test]
        public void Poz_TumDurumlarGecerli_AyakZemineBasar()
        {
            GameConfig c = Cfg();
            Vector3[] r = new Vector3[RigDef.Count];
            foreach (EnemyKind k in System.Enum.GetValues(typeof(EnemyKind)))
            {
                RigDef d = RigDef.Build(k, c.Enemy(k));
                foreach (PoseState st in System.Enum.GetValues(typeof(PoseState)))
                    for (int i = 0; i <= 40; i++)
                    {
                        PoseInput p = new PoseInput();
                        p.state = st; p.t = i / 40f; p.phase = i * 0.157f; p.clock = i * 0.05f; p.speed01 = 1f; p.slide = new Vector2(1f, 0f);
                        Poses.Eval(d, p, r);
                        for (int j = 0; j < r.Length; j++) Assert.IsTrue(r[j].magnitude < 260f, k + " " + st);
                        float y = Poses.HipHeight(d, r, st, p.t);
                        Assert.IsTrue(y > 0.05f && y <= d.hip + 1e-3f, k + " " + st + " kalca " + y);
                    }
            }
        }

        [Test]
        public void Animasyon_AyakKaymaz_AdimHizaUyar()
        {
            // Destek evresinde ayak (gercek poz acilarindan) govdenin ilerledigi kadar geri gitmeli
            foreach (EnemyKind k in System.Enum.GetValues(typeof(EnemyKind)))
            {
                RigDef d = RigDef.Build(k, Cfg().Enemy(k));
                Vector3[] r = new Vector3[RigDef.Count];
                float[] z = new float[2];
                for (int i = 0; i < 2; i++)
                {
                    PoseInput p = new PoseInput();
                    p.speed01 = 1f; p.phase = Mathf.PI * (i == 0 ? 0.5f : 1.5f);
                    Poses.Eval(d, p, r);
                    float hip = r[(int)Bone.LegL].x * Mathf.Deg2Rad, knee = r[(int)Bone.ShinL].x * Mathf.Deg2Rad;
                    z[i] = -(Mathf.Sin(hip) * d.thigh + Mathf.Sin(hip + knee) * d.shin);   // x+ geriye savurur
                }
                float travel = Poses.StrideLength(d) * 0.5f;
                Assert.Greater(z[0], z[1], k.ToString());
                Assert.AreEqual(travel, z[0] - z[1], travel * 0.05f, k.ToString());
            }
        }

        [Test]
        public void Silah_GorunumuDinlenmedeSabit_DolumdaHareketli()
        {
            Vector3 pos, rot, mag;
            GunPose.Eval(false, -1f, 0f, 1f, 0f, 0f, out pos, out rot, out mag);
            Assert.AreEqual(0f, pos.magnitude + rot.magnitude + mag.magnitude, 1e-4f);
            GunPose.Eval(false, 0.45f, 0f, 1f, 0f, 0f, out pos, out rot, out mag);
            Assert.Less(mag.y, -0.3f);
            GunPose.Eval(false, 0.999f, 0f, 1f, 0f, 0f, out pos, out rot, out mag);
            Assert.AreEqual(0f, mag.magnitude, 1e-3f);
        }

        [Test]
        public void Deniz_DalgaSinirli_GuverteyiAsmaz()
        {
            GameConfig c = Cfg();
            float worst = 0f, halfDiag = 0f;
            foreach (LevelCfg l in c.levels) halfDiag = Mathf.Max(halfDiag, new Vector2(l.width, l.length).magnitude * 0.5f);
            for (int i = 0; i < 4000; i++) worst = Mathf.Max(worst, Mathf.Abs(Waves.Height(i * 0.37f - 90f, i * 0.91f % 97f, i * 0.05f)));
            Assert.IsTrue(worst <= Waves.MaxHeight + 1e-3f);
            Assert.Less(halfDiag * Mathf.Sin(c.tilt.maxAngle * Mathf.Deg2Rad) + Waves.MaxHeight, -c.feel.seaLevel);
        }

        [Test]
        public void Simsek_TekDarbe()
        {
            int peaks = 0; float a = 0f, b = 0f;
            for (float t = 0f; t < 1.2f; t += 0.01f) { float v = Lightning.Curve(t); if (b > a && b > v) peaks++; a = b; b = v; }
            Assert.AreEqual(1, peaks);
            Assert.AreEqual(0f, Lightning.Curve(Lightning.Duration + 0.01f), 0f);
            Assert.IsTrue(Cfg().feel.lightningMin >= 5f);
        }

        // ---------- Ses ----------

        [Test]
        public void Ses_HerSesAyriVeGecerli()
        {
            float[][] all = new float[AudioSynth.Count][];
            for (int i = 0; i < AudioSynth.Count; i++)
            {
                float[] d = AudioSynth.Make((Sfx)i);
                all[i] = d;
                Assert.Greater(d.Length, 500, ((Sfx)i).ToString());
                float peak = 0f;
                for (int k = 0; k < d.Length; k++)
                {
                    Assert.IsFalse(float.IsNaN(d[k]) || float.IsInfinity(d[k]));
                    if (Mathf.Abs(d[k]) > peak) peak = Mathf.Abs(d[k]);
                }
                Assert.Greater(peak, 0.05f, ((Sfx)i).ToString());
                Assert.IsTrue(peak <= 1.0001f, ((Sfx)i).ToString());
            }
            for (int a = 0; a < all.Length; a++)
                for (int b = a + 1; b < all.Length; b++)
                {
                    bool same = all[a].Length == all[b].Length;
                    for (int k = 0; same && k < all[a].Length; k++) if (all[a][k] != all[b][k]) same = false;
                    Assert.IsFalse(same);
                }
        }
    
        [Test]
        public void Kariyer_AcilanKademedenBaslanir()
        {
            Assert.AreEqual(0, KariyerKurali.AcikKademe(0)); Assert.AreEqual(0, KariyerKurali.AcikKademe(5)); Assert.AreEqual(1, KariyerKurali.AcikKademe(6)); Assert.AreEqual(3, KariyerKurali.AcikKademe(40));
            WaveDirector d = new WaveDirector(new GameConfig().Bolum(GameConfig.SonsuzNo), 8, 1f, 10); Assert.AreEqual(10, d.WaveIndex); Assert.AreEqual(2, KariyerKurali.Kademe(d.WaveIndex));
        }

        [Test]
        public void Gunluk_BirKezOdul_SeriArtar_KaciranSifirlar_KayittaKalir()
        {
            SaveData s = new SaveData(); Ilerleme l = s.iler; l.Hazirla(100); int cp0 = s.env.cp; GorevTanim t = Gorevler.Gunluk[l.gunNo[0]]; Assert.IsFalse(l.GunAl(s, 0), "bitmeden alinmaz");
            l.Ekle(t.tur, t.hedef - 1); Assert.IsFalse(l.GunBitti(0)); SaveData y = SaveData.Parse(s.Serialize(), 12); Assert.AreEqual(t.hedef - 1, y.iler.gunSay[0]); Assert.AreEqual(100, y.iler.gun); l = y.iler;
            l.Ekle(t.tur, 1); Assert.IsTrue(l.GunAl(y, 0)); Assert.AreEqual(cp0 + t.cp, y.env.cp); Assert.IsFalse(l.GunAl(y, 0), "ayni gorev iki kez odemez");
            for (int i = 1; i < 3; i++) { GorevTanim q = Gorevler.Gunluk[l.gunNo[i]]; l.Ekle(q.tur, q.hedef); Assert.IsTrue(l.GunAl(y, i)); } Assert.AreEqual(1, l.seri);
            l.Hazirla(99); Assert.IsTrue(l.gunAl[0], "saati geri almak yenilemez"); l.Hazirla(101); Assert.IsFalse(l.gunAl[0]); Assert.AreEqual(1, l.seri); l.Hazirla(103); Assert.AreEqual(0, l.seri, "gun kacarsa seri sifirlanir");
        }

        [Test]
        public void Envanter_AlTakYaz_OkuncaAyni_ParasizAlinmaz()
        {
            Envanter e = new SaveData().env; e.cp = 0; Assert.IsFalse(e.SilahAl(4)); e.cp = Cephane.Silahlar[4].fiyat; Assert.IsTrue(e.SilahAl(4)); Assert.AreEqual(0, e.cp); Assert.IsFalse(e.SilahAl(4)); Assert.IsFalse(e.SilahAl(9), "paralı silah CP ile alinmaz");
            Assert.IsTrue(e.UrunVer("silah_firtina", "t1")); Assert.IsTrue(e.silah[9]); Envanter y = Envanter.Oku(e.Yaz()); Assert.AreEqual(e.Yaz(), y.Yaz()); Assert.IsTrue(y.silah[4] && y.silah[9]);
        }

        [Test]
        public void ParaliSilah_EsitOlanEsit_UstunOlanGercektenUstun()
        {
            GameConfig c = new GameConfig(); Donanim d = Donanim.Hesapla(12, new int[Techizat.GucSayisi], true); Envanter e = new SaveData().env; for (int i = 0; i < e.silah.Length; i++) e.silah[i] = true; float[] g = new float[Cephane.Silahlar.Length];
            for (int i = 0; i < g.Length; i++) { WeaponCfg w = e.Kur(c, Cephane.Silahlar[i].yuva, d, i).cfg; float bosalt = w.magazine / w.shotsPerSecond; g[i] = w.damage * w.pellets * w.magazine / (bosalt + w.reloadSeconds) * (Cephane.Silahlar[i].patlar ? 1.5f : 1f); }   // patlama ortalama 1,5 hedefe isabet sayilir; asil olcu oyun ici testte
            for (int i = 0; i < g.Length; i++) { SilahTanim t = Cephane.Silahlar[i]; if (t.yol != Edinme.Para || t.Ultra) continue; float cp = 0f; for (int k = 0; k < g.Length; k++) if (Cephane.Silahlar[k].yuva == t.yuva && Cephane.Silahlar[k].yol != Edinme.Para) cp = Mathf.Max(cp, g[k]); System.Console.WriteLine(t.ad + " " + g[i] + " / " + cp); if (t.ustun) Assert.Greater(g[i], cp * 1.08f, t.ad + " ustun satiliyor ama degil"); else Assert.Less(Mathf.Abs(g[i] / cp - 1f), 0.20f, t.ad + " esit satiliyor ama degil"); }
        }

        [Test]
        public void OzelOyun_BolumlerUretilir_ZorlukTavandaDurur_KayitDonusur()
        {
            for (int m = 0; m < OzelKurali.Adet; m++) for (int n = 1; n <= 300; n++)
                {
                    int no = OzelKurali.No(m, n); Assert.IsTrue(OzelKurali.Mu(no)); Assert.AreEqual(m, OzelKurali.ModNo(no)); Assert.AreEqual(n, OzelKurali.BolumNo(no)); LevelCfg c = OzelKurali.Bolum(no); string ad = OzelKurali.Ad[m] + " " + n;
                    if (c.hedef == Hedef.Indir) Assert.IsTrue(c.Total >= c.hedefSayi, ad + ": yeterli dusman"); if (c.hedef == Hedef.DenizeDok) Assert.IsTrue(c.Total >= c.hedefSayi * 2, ad); if (c.hedef == Hedef.Merdiven) Assert.IsTrue(c.Total >= c.hedefSayi * OzelKurali.BasamakAdam * 2, ad); int kap = 0; foreach (WaveCfg w in c.waves) { kap += w.kaptan; Assert.Greater(w.Total, 0, ad); Assert.IsTrue(w.interval >= 0.69f, ad); }
                    Assert.AreEqual(n % 5 == 0 ? 1 : 0, kap, ad + ": her 5. bolumde Kaptan"); Assert.IsTrue(c.hedefSayi <= 120, ad); Assert.IsTrue(c.canK <= 1.51f); Assert.IsTrue(c.hasarK <= 2.61f); if (c.hasarSinir > 0) Assert.IsTrue(c.hasarSinir >= 34, ad); Assert.IsTrue(c.hava >= 0 && c.hava <= 15); if (OzelKurali.YeniKural(n)) Assert.IsTrue(OzelKurali.KuralAd(n) != "", ad);
                }
            int a = OzelKurali.No(1, 37); LevelCfg x = OzelKurali.Bolum(a); OzelKurali.Bolum(a + 1); LevelCfg y = OzelKurali.Bolum(a); Assert.IsTrue(x != y); Assert.AreEqual(x.Total, y.Total); Assert.AreEqual(x.seed, y.seed); Assert.AreEqual(x.hedefSayi, y.hedefSayi);
            SaveData s = new SaveData(); Assert.IsTrue(s.OzelGec(1, 1)); Assert.IsFalse(s.OzelGec(1, 1)); s.ozelMod = 2; SaveData k = SaveData.Parse(s.Serialize(), 12); Assert.AreEqual(1, k.ozel[1]); Assert.AreEqual(2, k.OzelSira(1)); Assert.AreEqual(2, k.ozelMod); Assert.AreEqual(1, k.unlocked, "hikaye ilerlemesi degismez"); Assert.IsFalse(OzelKurali.Acik(k, 0)); k.unlocked = 4; Assert.IsTrue(OzelKurali.Acik(k, 0)); Assert.AreEqual(10, OzelKurali.Cp(5, false, true)); Assert.AreEqual(70, OzelKurali.Cp(400, true, false));
        }

        [Test]
        public void OzelOyun_Isyan_Merdiven_Pil()
        {
            IsyanModel m = new IsyanModel(1, 3); bool yeni, aldi, bitti; float en = 0f; int siren = 0, al = 0, bit = 0; for (float t = 0f; t < 60f; t += 0.02f) { float a = m.Tick(0.02f, false, out yeni, out aldi, out bitti); en = Mathf.Max(en, Mathf.Abs(a)); if (yeni) siren++; if (m.Uyariyor) Assert.AreEqual(0f, a, "siren calarken yatmaz"); } Assert.Greater(en, 12f); Assert.IsTrue(siren >= 4 && siren <= 9, "siren " + siren);
            for (float t = 0f; t < 20f; t += 0.02f) { float a = m.Tick(0.02f, true, out yeni, out aldi, out bitti); if (aldi) al++; if (bitti) bit++; if (m.Sende > 0f) Assert.AreEqual(0f, a, "dumen oyuncudayken Kaptan yatirmaz"); } Assert.AreEqual(1, al); Assert.AreEqual(1, bit); Assert.IsFalse(m.DumenAcik);
            int[] s = OzelKurali.Merdiven(4, 5); Assert.AreEqual(5, s.Length); Assert.AreEqual(0, s[4]); MerdivenModel d = new MerdivenModel(s); Assert.IsFalse(d.Hasar(50f), "ilk basamaktan dusulmez"); for (int i = 0; i < 2; i++) Assert.IsFalse(d.Indirdi()); Assert.IsTrue(d.Indirdi()); Assert.AreEqual(1, d.Basamak); Assert.IsFalse(d.Hasar(30f)); Assert.IsTrue(d.Hasar(20f)); Assert.AreEqual(0, d.Basamak); for (int i = 0; i < 15; i++) d.Indirdi(); Assert.IsTrue(d.Bitti);
            for (int n = 1; n < 40; n++) { System.Collections.Generic.HashSet<int> h = new System.Collections.Generic.HashSet<int>(OzelKurali.Merdiven(n, 10)); Assert.AreEqual(10, h.Count, "ayni silah iki kez gelmez"); }
            PilModel p = new PilModel(); float ac = 0f; while (p.Tick(0.05f, true)) ac += 0.05f; Assert.AreEqual(PilModel.Omur, ac, 0.3f); Assert.IsTrue(p.Bos); Assert.IsFalse(p.Tick(0.05f, true)); for (int i = 0; i < 90; i++) p.Tick(0.05f, false); Assert.IsTrue(p.Tick(0.05f, true));
        }

        [Test]
        public void OzelOyun_Batan_Fitil_Borda()
        {
            BatanModel b = new BatanModel(1, 17f); for (int i = 0; i < 1500; i++) b.Tick(0.1f, -1); Assert.AreEqual(b.son, b.Su, 0.6f, "su en ileride durur"); int cal = 0; for (int i = 0; i < 60; i++) if (b.Tick(0.1f, 1) == 1) cal++; Assert.AreEqual(1, cal, "pompa bir kez calisir"); Assert.IsFalse(b.PompaAcik(1)); Assert.IsTrue(b.PompaAcik(0)); Assert.Less(b.Su, b.son - 5f);
            FitilModel f = new FitilModel(1); int at = 0; for (int i = 0; i < 600; i++) if (f.Tick(0.1f, 0)) at++; Assert.IsTrue(at >= 5 && at <= 8, "varil " + at); Assert.IsFalse(f.Tick(60f, f.enCok), "sinirdan cok varil gelmez"); Assert.IsFalse(f.Patladi()); Assert.IsFalse(f.Patladi()); Assert.IsTrue(f.Patladi());
            BordaModel d = new BordaModel(1, 4); bool g; int adam = 0, gel = 0; for (int i = 0; i < 500; i++) { if (d.Tick(0.1f, out g)) { adam++; d.Adam++; } if (g) gel++; Assert.IsTrue(d.Yakin >= -0.02f && d.Yakin <= 1.02f); } Assert.IsTrue(gel >= 1 && adam >= d.adam, "bot " + gel + " adam " + adam); while (d.hal != BordaModel.Hal.Bordada) d.Tick(0.1f, out g); Assert.IsFalse(d.Hasar(d.canMax * 0.5f)); Assert.IsTrue(d.Hasar(d.canMax)); Assert.AreEqual(1, d.Batan); Assert.IsFalse(d.Hasar(99f), "batan bota hasar islemez");
        }

        [Test]
        public void Dil_IngilizceKaliplar()
        {
            string yol = "Assets/Resources/Dil/en.txt"; if (!System.IO.File.Exists(yol)) yol = "../../" + yol; Dil.Yukle(System.IO.File.ReadAllText(yol)); Dil.Sec(0, true); Assert.AreEqual("KAZANDIN", Dil.Cevir("KAZANDIN"), "Turk telefonunda Turkce kalir"); Dil.Sec(0, false); Assert.IsTrue(Dil.En);
            string[,] c = { { "KAZANDIN", "VICTORY" }, { "MIZRAK SENİN!", "MIZRAK IS YOURS!" }, { "18. BÖLÜM: KUŞATMA, ZOR", "CHAPTER 18: SIEGE, HARD" }, { "Puan 1.250   ·   73 sn   ·   rekor 2.100", "Score 1,250   ·   73 s   ·   record 2,100" }, { "AMİRAL ÖFKELENDİ", "ADMIRAL IS ENRAGED" },
                { "EĞ enerjisi dolar, +0,5 sn", "TILT energy refills, +0.5 s" }, { "120 düşman indir, en çok 60 hasar al", "Take down 120 enemies, take 60 damage at most" }, { "KAPTAN DENİZDE!", "CAPTAIN OVERBOARD!" }, { "7. Bölüm: Enkaz", "Chapter 7: Wreck" }, { "TÜFEK: DOLUYOR", "RIFLE: RELOADING" }, { "12  x3", "12  x3" }, { "AL 500 CP", "GET 500 CP" }, { "TAMAM", "OK" }, { "+ Nişan %40 hızlı açılır", "+ Aims 40% faster" }, { "KOŞU %118", "SPEED 118%" }, { "Amiral yenildi. Kuzey temiz, filo dağıldı!\nYıldız için: düşmanların en az dörtte birini denize dök", "The Admiral is beaten. The North is clear, the fleet has scattered!\nFor the star: dump at least a quarter into the sea" }, { "14.000 CP", "14,000 CP" } };
            for (int i = 0; i < c.GetLength(0); i++) Assert.AreEqual(c[i, 1], Dil.Cevir(c[i, 0]));
            Assert.AreEqual(0, Dil.Eksik.Count, string.Join(" | ", Dil.Eksik)); Dil.Cevir("Bu metin yok"); Assert.AreEqual(1, Dil.Eksik.Count);
            // Kural tablolarindaki butun adlar ve aciklamalar cevrilmis olmali
            Dil.Eksik.Clear(); GameConfig g = ScriptableObject.CreateInstance<GameConfig>(); foreach (LevelCfg l in g.levels) { Dil.Cevir(l.title); Dil.Cevir(Metin.Buyuk(l.title)); } foreach (string r in KariyerKurali.Rutbeler) Dil.Cevir(r); foreach (string[] l in new[] { KosuGucleri.Ad_, KosuGucleri.Not_, UstalikKurali.Ad, NisanKurali.Ad }) foreach (string q in l) Dil.Cevir(q); for (int o = 0; o < 10; o++) Dil.Cevir("%" + o * 10 + "   " + AzKaldi.Yazi(o * 0.1f)); foreach (string q in new[] { "GÜCÜNÜ SEÇ", "HAVADA VURDUN", "ÜÇÜ BİRDEN", "GÜVERTEYİ SÜPÜRDÜN", "DENİZE UÇURDUN", "DALGAYLA BİRLİKTE", "M4: ALTIN USTA", "137 / 250 DÜŞMAN", "3 bölüm kaldı", "ALTIN USTA için 37", "SEKEN MERMİ x2  ·  ZIRH DELEN", "+200 CP kazandın" }) Dil.Cevir(q);
            Assert.AreEqual(0, Dil.Eksik.Count, string.Join(" | ", Dil.Eksik)); Dil.Sec(1, false); Assert.IsFalse(Dil.En);
            SaveData s = new SaveData(); s.dil = 2; MemoryStore m = new MemoryStore(); s.Store(m); Assert.AreEqual(2, SaveData.Load(m, 18).dil); Dil.Yukle(null);
        }

        [Test]
        public void Kalite_ZayifTelefonHafifBaslar_KilitliTelefonBozulmaz()
        {
            Assert.AreEqual(3, KaliteKurali.Baslangic("Adreno (TM) 506", 3700)); Assert.AreEqual(3, KaliteKurali.Baslangic("Mali-G52 MC2", 5600)); Assert.AreEqual(3, KaliteKurali.Baslangic("PowerVR Rogue GE8320", 3800)); Assert.AreEqual(3, KaliteKurali.Baslangic("Adreno (TM) 740", 2800));
            Assert.AreEqual(0, KaliteKurali.Baslangic("Adreno (TM) 740", 11000)); Assert.AreEqual(0, KaliteKurali.Baslangic("Adreno (TM) 618", 5600)); Assert.AreEqual(0, KaliteKurali.Baslangic("Adreno (TM) 540", 3900)); Assert.AreEqual(0, KaliteKurali.Baslangic("Mali-G78", 7600)); Assert.AreEqual(0, KaliteKurali.Baslangic(null, 0));
            KaliteKurali k = new KaliteKurali(); Assert.IsFalse(k.Olc(58f)); Assert.AreEqual(0, k.kademe, "akici telefon dokunulmaz");
            // Cozunurlugun ise yaramadigi telefon yine de hafif golgelendiriciye ulasir (eski surum burada pes ediyordu)
            Assert.IsTrue(k.Olc(20f)); Assert.IsTrue(k.Olc(20f)); Assert.AreEqual(2, k.kademe); Assert.IsTrue(k.Hafif); Assert.IsTrue(k.Olc(33f)); Assert.IsTrue(k.Olc(33.5f)); Assert.IsTrue(k.kilit); Assert.IsTrue(k.otuz); Assert.IsTrue(k.Hafif); Assert.IsFalse(k.Olc(10f));
            // Dusuk guc modu: ekran 30'a kilitli, hafifletmek bosuna
            k = new KaliteKurali(); k.Olc(30f); k.Olc(30f); Assert.IsTrue(k.Olc(29.9f)); Assert.AreEqual(0, k.kademe); Assert.IsTrue(k.kilit); Assert.IsFalse(k.otuz);
            // En zayif telefon: sona iner, duzenli 30
            k = new KaliteKurali { kademe = 3 }; Assert.IsTrue(k.Olc(24f)); Assert.AreEqual(4, k.kademe); Assert.IsTrue(k.Olc(31.5f)); Assert.IsTrue(k.otuz); Assert.AreEqual(4, k.kademe);
        }

        [Test]
        public void Yenilik_UzaktanKapanir_BosListeHepsiniAcar()
        {
            foreach (Yeni y in System.Enum.GetValues(typeof(Yeni))) Assert.IsTrue(Yenilik.Acik(y)); Yenilik.Kapat("akinkarti, MermiIzi,yok"); Assert.IsFalse(Yenilik.Acik(Yeni.AkinKarti)); Assert.IsFalse(Yenilik.Acik(Yeni.MermiIzi)); Assert.IsTrue(Yenilik.Acik(Yeni.Huner)); Yenilik.Kapat(""); Assert.IsTrue(Yenilik.Acik(Yeni.AkinKarti));
        }

        [Test]
        public void KosuGucu_UcFarkliKart_IkiKezdenFazlaAlinmaz_ZamaniDogru()
        {
            Assert.AreEqual(KosuGucleri.Adet, KosuGucleri.Ad_.Length); Assert.AreEqual(KosuGucleri.Adet, KosuGucleri.Not_.Length); Assert.AreEqual(KosuGucleri.Adet, KosuGucleri.Foto.Length); KosuGucleri k = new KosuGucleri(); System.Random r = new System.Random(4); int tur = 0;
            while (true) { KosuGucu[] c = k.Kartlar(r); if (c.Length == 0) break; for (int i = 0; i < c.Length; i++) for (int j = i + 1; j < c.Length; j++) Assert.AreNotEqual(c[i], c[j]); k.Al(c[r.Next(c.Length)]); Assert.Less(++tur, 40); }
            Assert.AreEqual(KosuGucleri.Adet * 2 - 1, k.Secilen); Assert.AreEqual(1, k[KosuGucu.SonNefes]); Assert.AreEqual(1.4f, k.Hasar, 0.001f); Assert.AreEqual(2, k.PatlamaHer); k.Reset(); Assert.AreEqual(0, k.Secilen); Assert.AreEqual(1f, k.Kayma); Assert.AreEqual(0, k.PatlamaHer);
            Assert.IsTrue(KosuGucleri.Zamani(true, 99, 1)); Assert.IsFalse(KosuGucleri.Zamani(true, 99, 2)); Assert.IsTrue(KosuGucleri.Zamani(true, 99, 3)); Assert.IsFalse(KosuGucleri.Zamani(false, 2, 1), "ilk uc bolum sade"); Assert.IsTrue(KosuGucleri.Zamani(false, 3, 1)); Assert.IsFalse(KosuGucleri.Zamani(false, 3, 2));
        }

        [Test]
        public void KartSecilirken_YeniAkinGelmez()
        {
            GameConfig c = ScriptableObject.CreateInstance<GameConfig>(); WaveDirector d = new WaveDirector(c.levels[4], 12); bool kapali = true; int soru = -1; d.Beklet = w => { soru = w; return kapali; };
            for (int i = 0; i < 4000 && d.WaveIndex == 0; i++) { d.Tick(0.1f, k => true); while (d.Alive > 0) d.OnDead(); if (soru >= 0) break; } Assert.AreEqual(1, soru); for (int i = 0; i < 50; i++) d.Tick(0.1f, k => true); Assert.AreEqual(0, d.WaveIndex); kapali = false; d.Tick(0.1f, k => true); Assert.AreEqual(1, d.WaveIndex);
        }

        [Test]
        public void Ustalik_SilahBasina_HakEdilmeyenKaplamaTakilmaz()
        {
            Assert.AreEqual(0, UstalikKurali.Kademe(59)); Assert.AreEqual(1, UstalikKurali.Kademe(60)); Assert.AreEqual(2, UstalikKurali.Kademe(250)); Assert.AreEqual(3, UstalikKurali.Kademe(800)); Assert.AreEqual(1f, UstalikKurali.Yol(9999)); Assert.AreEqual(0.5f, UstalikKurali.Yol(30), 0.001f); Assert.AreEqual(UstalikKurali.Altin, Cephane.Giysiler[UstalikKurali.Altin].no); Assert.AreEqual(UstalikKurali.Elmas, Cephane.Giysiler[UstalikKurali.Elmas].no);
            SaveData s = new SaveData(); s.iler.silahOlum[2] = 260; s.UstalikKontrol(); Assert.IsTrue(s.env.giysi[UstalikKurali.Altin]); Assert.IsFalse(s.env.giysi[UstalikKurali.Elmas]); s.env.kaplama[2] = UstalikKurali.Altin; s.env.kaplama[1] = UstalikKurali.Altin; s.UstalikKontrol(); Assert.AreEqual(UstalikKurali.Altin, s.env.kaplama[2]); Assert.AreNotEqual(UstalikKurali.Altin, s.env.kaplama[1]);
            MemoryStore m = new MemoryStore(); s.nisanY = 2; s.akilli = false; s.sertlik = 3; s.Store(m); SaveData o = SaveData.Load(m, 18); Assert.AreEqual(2, o.nisanY); Assert.IsFalse(o.akilli); Assert.AreEqual(3, o.sertlik); Assert.AreEqual(UstalikKurali.Altin, o.env.kaplama[2]);
        }

        [Test]
        public void AkilliZorluk_KazananSertlesir_KaybedenHizlaRahatlar()
        {
            int k = 0; for (int i = 0; i < 10; i++) k = AkilliZorluk.Kazandi(k, 0.1f, true); Assert.AreEqual(AkilliZorluk.EnCok, k); Assert.AreEqual(k, AkilliZorluk.Kazandi(k, 0.1f, false)); Assert.AreEqual(AkilliZorluk.EnCok - 2, AkilliZorluk.Kaybetti(k)); Assert.AreEqual(0, AkilliZorluk.Kaybetti(1)); Assert.AreEqual(2, AkilliZorluk.Kazandi(2, 0.6f, true)); Assert.AreEqual(1, AkilliZorluk.Kazandi(2, 1.4f, true), "zor kazanan rahatlar");
            Assert.AreEqual(1f, AkilliZorluk.Hasar(0)); Assert.Less(AkilliZorluk.Hasar(AkilliZorluk.EnCok), UstaKurali.Hasar); Assert.Greater(AkilliZorluk.Uyari(AkilliZorluk.EnCok), UstaKurali.Uyari); Assert.AreEqual(0f, NisanKurali.Aci(0, 3f, 60f, 5f)); Assert.Greater(NisanKurali.Aci(2, 3f, 60f, 5f), NisanKurali.Aci(1, 3f, 60f, 5f)); Assert.Less(NisanKurali.Surtunme(2), NisanKurali.Surtunme(1));
        }

        [Test]
        public void Huner_TekEgimdeUcVeBes_CpSiniri()
        {
            Huner h = new Huner(); int p; Assert.IsNull(h.Dustu(1, true, false, false, false, out p)); Assert.IsNull(h.Dustu(1, true, false, false, false, out p)); Assert.AreEqual("ÜÇÜ BİRDEN", h.Dustu(1, true, false, false, false, out p)); Assert.AreEqual(300, p); h.Dustu(1, true, false, false, false, out p); Assert.AreEqual("GÜVERTEYİ SÜPÜRDÜN", h.Dustu(1, true, false, false, false, out p));
            Assert.IsNull(h.Dustu(2, true, false, false, false, out p), "yeni egimde bastan"); Assert.AreEqual("HAVADA VURDUN", h.Dustu(3, false, false, false, true, out p)); Assert.AreEqual("DENİZE UÇURDUN", h.Dustu(3, false, false, true, false, out p)); for (int i = 0; i < 30; i++) h.Dustu(9 + i, true, true, false, false, out p); Assert.AreEqual(Huner.CpEnCok, h.Cp);
        }

        [Test]
        public void OtoNisan_IsabetsizdeGuclenir_IyideCekilir_KapaliyaDokunmaz()
        {
            float p = 0.5f; for (int i = 0; i < 900; i++) p = OtoNisan.Guncelle(p, false, 0.1f); Assert.Less(p, OtoNisan.Kotu); Assert.AreEqual(1f, OtoNisan.Ek(p)); Assert.AreEqual(0.7f, OtoNisan.Hasar(p), 0.001f); Assert.AreEqual(1.25f, OtoNisan.Uyari(p), 0.001f); Assert.AreEqual(3f * 1.9f, OtoNisan.Aci(3f, 1, p), 0.001f); Assert.AreEqual(3f, OtoNisan.Aci(3f, 0, p)); Assert.AreEqual(0.6f, OtoNisan.Surtunme(0.85f, 1, p), 0.001f); Assert.AreEqual(1f, OtoNisan.Surtunme(1f, 0, p));
            for (int i = 0; i < 900; i++) p = OtoNisan.Guncelle(p, true, 0.1f); Assert.AreEqual(0f, OtoNisan.Ek(p)); Assert.AreEqual(3f, OtoNisan.Aci(3f, 1, p));
        }

        [Test]
        public void EgmeOrnegi_UcKezYatar_DusmanYigilmadanYatmaz()
        {
            Assert.IsFalse(EgmeOrnegi.Gerek(1, false)); Assert.IsTrue(EgmeOrnegi.Gerek(2, false)); Assert.IsTrue(EgmeOrnegi.Gerek(0, true)); EgmeOrnegi o = new EgmeOrnegi(); o.Reset(); bool b; float en = 0f; for (int i = 0; i < 600; i++) Assert.AreEqual(0f, o.Tick(0.1f, 0, out b)); Assert.AreEqual(0, o.Sayi);
            for (int i = 0; i < 3000; i++) { float a = o.Tick(0.1f, -1, out b); Assert.IsTrue(a <= 0f); en = Mathf.Min(en, a); } Assert.AreEqual(EgmeOrnegi.EnCok, o.Sayi); Assert.AreEqual(-EgmeOrnegi.Aci, en, 0.01f); Assert.IsFalse(o.Yatiyor);
        }

        [Test]
        public void Efsane_AltiUstaBolumuyleAcilir_KendiYildiziVar_Kaydolur()
        {
            SaveData s = SaveData.Load(new MemoryStore(), 18); s.ZorlukDegis(); Assert.IsTrue(s.usta); Assert.IsFalse(s.efsane); s.ZorlukDegis(); Assert.IsFalse(s.usta, "kilitliyken normale doner"); s.usta = true; for (int i = 0; i < EfsaneKurali.Gerek; i++) s.YildizVer(i, 2); Assert.IsTrue(s.EfsaneAcik); s.ZorlukDegis(); Assert.IsTrue(s.efsane && s.usta); Assert.AreEqual(0, s.YildizAl(0)); s.YildizVer(0, 3); s.egmesiz = 4; s.nisanPay = 0.33f;
            MemoryStore m = new MemoryStore(); s.Store(m); SaveData o = SaveData.Load(m, 18); Assert.IsTrue(o.efsane && o.usta); Assert.AreEqual(3, o.YildizAl(0)); Assert.AreEqual(4, o.egmesiz); Assert.AreEqual(0.33f, o.nisanPay, 0.006f); o.ZorlukDegis(); Assert.IsFalse(o.usta || o.efsane); Assert.Greater(EfsaneKurali.Hasar, UstaKurali.Hasar);
        }

        [Test]
        public void ReklamKurali_IlkUcBolumdeYok_SikGosterilmez()
        {
ReklamKurali r = new ReklamKurali(); r.Kazandi(); r.Kazandi(); Assert.IsFalse(r.Goster(3, false, 999f)); Assert.IsFalse(r.Goster(5, true, 999f), "reklamsiz alan gormez"); Assert.IsTrue(r.Goster(5, false, 999f)); r.Kazandi(); Assert.IsFalse(r.Goster(5, false, 9999f), "tek kazanma yetmez"); r.Kazandi(); Assert.IsFalse(r.Goster(5, false, 1100f), "3 dakika dolmadi"); Assert.IsTrue(r.Goster(5, false, 1180f));
        }

        [Test]
        public void Telsiz_HerOyuncuda_GundeBir_SaatUygun_Tekrarsiz_IngilizcesiTam()
        {
            string yol = "Assets/Resources/Dil/en.txt"; if (!System.IO.File.Exists(yol)) yol = "../../" + yol; Yenilik.HepsiAcik(); System.Random z = new System.Random(5); System.DateTime simdi = new System.DateTime(2027, 1, 6, 22, 40, 0);
            Dil.Yukle(System.IO.File.ReadAllText(yol)); Dil.Sec(2, false); Dil.Eksik.Clear();
            for (int k = 0; k < 3000; k++)
            {
                SaveData s = SaveData.Load(new MemoryStore(), 18); int bugun = 300 + z.Next(60); s.iler.Hazirla(bugun); s.unlocked = z.Next(1, 19); if (s.unlocked == 18 && z.Next(2) == 0) s.yildiz[17] = 2; s.env.cp = z.Next(9000); s.enIyiAkin = z.Next(3) == 0 ? 0 : z.Next(40);
                for (int i = 0; i < s.iler.silahOlum.Length; i++) s.iler.silahOlum[i] = z.Next(3) == 0 ? z.Next(900) : 0; for (int i = 4; i < 7; i++) s.env.silah[i] = z.Next(2) == 0; s.iler.Ekle((Sayac)z.Next(10), z.Next(400));
                if (z.Next(2) == 0) s.telsiz.Kaybetti(z.Next(18), (float)z.NextDouble()); for (int i = z.Next(12); i > 0; i--) s.telsiz.Oynadi(z.Next(24)); s.telsiz.sessiz = z.Next(8);
                BildirimPlani.Mesaj[] m = BildirimPlani.Kur(s, simdi, bugun, 18); Assert.AreEqual(s.telsiz.sessiz >= 4 ? 4 : 12, m.Length); System.Collections.Generic.HashSet<string> gorulen = new System.Collections.Generic.HashSet<string>(); System.DateTime once = simdi.Date;
                foreach (BildirimPlani.Mesaj x in m)
                {
                    Assert.IsTrue(x.zaman.Date > once, "gunde bir"); once = x.zaman.Date; Assert.IsTrue(x.zaman.Hour >= 10 && x.zaman.Hour <= 20, "gece mesaji " + x.zaman); Assert.IsTrue(gorulen.Add(x.metin), "tekrar: " + x.metin);
                    Assert.IsTrue(x.metin.Length <= 90 && x.baslik.Length <= 24, x.baslik + " / " + x.metin); Assert.IsFalse(x.kod.IndexOf(';') >= 0 || x.kod.IndexOf('|') >= 0); Dil.Cevir(x.baslik); Dil.Cevir(x.metin);
                }
            }
            Assert.AreEqual(0, Dil.Eksik.Count, string.Join(" | ", Dil.Eksik)); Dil.Sec(1, false); Dil.Yukle(null);
        }

        [Test]
        public void Telsiz_DurumaGoreSecer_SessizdeSeyrelir_KayitTutar_KapatilincaEskiPlan()
        {
            Yenilik.HepsiAcik(); System.DateTime simdi = new System.DateTime(2027, 1, 6, 12, 0, 0); SaveData s = SaveData.Load(new MemoryStore(), 18); s.iler.Hazirla(370); s.unlocked = 8; s.telsiz.Kaybetti(7, 0.86f); s.env.cp = 2380; s.iler.silahOlum[2] = 241;
            System.Func<string> hepsi = () => string.Join("\n", System.Array.ConvertAll(BildirimPlani.Kur(s, simdi, 370, 18), x => x.metin)); string t = hepsi(); Assert.IsTrue(t.Contains("8. bölümde %86 tamamdı"), t); Assert.IsTrue(t.Contains("GÖLGE için 120 CP kaldı"), t); Assert.IsTrue(t.Contains("TÜFEK ile 9 düşman daha: ALTIN USTA"), t); Assert.AreEqual(1, BildirimPlani.Kur(s, simdi, 370, 18)[0].zaman.Subtract(simdi.Date).Days);
            s.telsiz.Kazandi(7); Assert.IsFalse(hepsi().Contains("%86"), "gecilen bolum hatirlatilmaz"); s.telsiz.Kaybetti(2, 0.9f); Assert.IsFalse(hepsi().Contains("%90"), "bitmis bolumun tekrari hatirlatilmaz");
            TelsizKayit k = s.telsiz; Assert.AreEqual(19, k.Saat()); for (int i = 0; i < 6; i++) { k.Oynadi(13); k.Oynadi(14); } Assert.AreEqual(13, k.Saat()); TelsizKayit gece = new TelsizKayit(); for (int i = 0; i < 6; i++) { gece.Oynadi(23); gece.Oynadi(22); } Assert.AreEqual(20, gece.Saat());
            Assert.AreEqual(0, k.Geldi(100, false, 0)); Assert.AreEqual(0, BildirimPlani.Giden(k, 100, 23)); Assert.AreEqual(4, BildirimPlani.Giden(k, 104, 15)); Assert.AreEqual(3, BildirimPlani.Giden(k, 104, 9)); Assert.AreEqual(0, k.Geldi(104, false, 4)); Assert.AreEqual(4, k.sessiz); Assert.AreEqual(BildirimPlani.Seyrek, BildirimPlani.Takvim(k));
            k.acan = "silah.7.104"; MemoryStore m = new MemoryStore(); s.Store(m); TelsizKayit o = SaveData.Load(m, 18).telsiz; Assert.AreEqual(4, o.sessiz); Assert.AreEqual(13, o.Saat()); Assert.AreEqual(104, o.son); Assert.AreEqual(2, o.kayipBolum); Assert.AreEqual("silah.7.104", o.acan);
            Assert.AreEqual(TelsizKayit.DonusCp, k.Geldi(118, true, 2)); Assert.AreEqual(0, k.sessiz); Assert.AreEqual(BildirimPlani.Gunler, BildirimPlani.Takvim(k)); Assert.AreEqual(0, k.Geldi(118, false, 0), "odul bir kez"); Assert.AreEqual(0, k.Geldi(90, false, 0), "saat geri alinirsa odul yok");
            SaveData eski = SaveData.Parse("unlocked=5", 18); Assert.AreEqual(-1, eski.telsiz.son); Yenilik.Ayarla(Yeni.Telsiz, false); Assert.AreEqual(6, BildirimPlani.Kur(s, simdi, 370, 18).Length); Yenilik.HepsiAcik();
        }

        [Test]
        public void Telsiz_OdulMesaji_GonderildigiGunDeDogru()
        {
            Yenilik.HepsiAcik(); int bugun = 370; SaveData s = SaveData.Load(new MemoryStore(), 18); s.iler.Hazirla(bugun); for (int i = 0; i < 3; i++) { s.iler.gunSay[i] = 99999; } Assert.IsTrue(s.iler.BekleyenGorev > 0);
            foreach (BildirimPlani.Mesaj x in BildirimPlani.Kur(s, new System.DateTime(2027, 1, 6), bugun, 18)) Assert.IsFalse(x.metin.Contains("ödül almanı"), "gunluk odul ertesi gun silinir, soz verilmez");
            s.iler.haftaSay[0] = 99999; int hafta = s.iler.hafta; foreach (BildirimPlani.Mesaj x in BildirimPlani.Kur(s, new System.DateTime(2027, 1, 6), bugun, 18)) if (x.metin.Contains("ödül almanı")) { int d = int.Parse(x.kod.Split('.')[1]); Assert.AreEqual(hafta, (int)Mathf.Floor((bugun + d + 3) / 7f)); }
        }

        [Test]
        public void Ultra_DolarBirKezAcilir_SureBiter_PatronuBitirmez()
        {
            UltraModel m = new UltraModel(); m.Reset(UltraKurali.Baslangic); Assert.IsFalse(m.Ac()); int n = 0; while (!m.Hazir) { m.Ekle(UltraKurali.Dolum(EnemyKind.Asker, false)); n++; } Assert.IsTrue(n >= 6 && n <= 12, "dolum icin dusman: " + n); Assert.IsTrue(m.Doldu); Assert.IsTrue(m.Ac()); Assert.IsTrue(m.Acik); Assert.AreEqual(1f, m.Oran, 0.001f); Assert.IsFalse(m.Ac());
            m.Ekle(1f); Assert.AreEqual(UltraKurali.AcikPay, m.Sarj, 0.001f, "elde iken yavas dolar"); bool bitti = false; for (int i = 0; i < 90; i++) { m.Tick(0.1f); bitti |= m.Bitti; } Assert.IsTrue(bitti); Assert.IsFalse(m.Acik); Assert.IsFalse(m.Hazir); Assert.Greater(UltraKurali.Dolum(EnemyKind.Asker, true), UltraKurali.Dolum(EnemyKind.Asker, false)); Assert.AreEqual(220f, UltraKurali.KaptanHasar(4000f, 1000f), 0.01f); Assert.AreEqual(50f, UltraKurali.KaptanHasar(50f, 1000f), 0.01f);
            Assert.Greater(UltraKurali.SuYonu(Vector3.forward, 2f, 5f, 19f).x, 1f); Assert.Less(UltraKurali.SuYonu(Vector3.forward, -2f, 5f, 19f).x, -1f); Assert.Greater(UltraKurali.CekisYonu(1f).x, 5f);
        }

        [Test]
        public void Ultra_KayitVeUrunler_PoseidonHerkeste_PaketUcunuVerir()
        {
            Envanter e = new Envanter(); Assert.IsTrue(e.silah[Cephane.Poseidon]); Assert.AreEqual(Cephane.Poseidon, e.secili[4]); Envanter eski = Envanter.Oku("100|111100000000|0000000000|1|0,1,2,3|-1|19|0,6,11,15|0|"); Assert.AreEqual(100, eski.cp); Assert.IsTrue(eski.silah[Cephane.Poseidon], "eski kayit"); Assert.AreEqual(Cephane.Poseidon, eski.secili[4]);
            e.cp = 8999; Assert.IsFalse(e.SilahAl(Cephane.Kasirga)); e.cp = 9000; Assert.IsTrue(e.SilahAl(Cephane.Kasirga)); Assert.AreEqual(Cephane.Kasirga, e.secili[4]); Assert.AreEqual(2, e.secili[2], "ana silah degismez"); Envanter y = Envanter.Oku(e.Yaz()); Assert.AreEqual(Cephane.Kasirga, y.secili[4]); Assert.IsFalse(y.silah[Cephane.Capa]);
            Envanter p = new Envanter(); Assert.IsTrue(p.UrunVer("ultra_paket", "x")); Assert.IsTrue(p.silah[Cephane.Kasirga] && p.silah[Cephane.Capa] && p.silah[Cephane.Simsek]); Assert.IsFalse(p.UrunVer("ultra_paket", "y")); for (int s = 12; s < 16; s++) for (int t = 0; t < 5; t++) Assert.IsFalse(Cephane.Uyar(s, (EklentiTur)t));
            Assert.IsFalse(Donanim.Hesapla(5, new int[Techizat.GucSayisi], true).ultra); Assert.IsTrue(Donanim.Hesapla(6, new int[Techizat.GucSayisi], true).ultra); SaveData d = new SaveData(); d.ultraTanit = true; MemoryStore ms = new MemoryStore(); d.Store(ms); Assert.IsTrue(SaveData.Load(ms, 18).ultraTanit); float tek = Cephane.UrunBul("silah_capa").dolar * 3f; Assert.Less(Cephane.UrunBul("ultra_paket").dolar, tek);
        }

        [Test]
        public void PuanKurali_YalnizIkiBolumdeUcYildizlaSorar()
        {
            Assert.IsTrue(PuanKurali.Sor(false, false, false, 4, 3)); Assert.IsTrue(PuanKurali.Sor(false, false, false, 11, 3));
            Assert.IsFalse(PuanKurali.Sor(true, false, false, 4, 3), "bot"); Assert.IsFalse(PuanKurali.Sor(false, true, false, 4, 3), "test surumu"); Assert.IsFalse(PuanKurali.Sor(false, false, true, 4, 3), "yan mod"); Assert.IsFalse(PuanKurali.Sor(false, false, false, 4, 2)); Assert.IsFalse(PuanKurali.Sor(false, false, false, 0, 3));
        }

        [Test]
        public void DugmeDuzeni_UltraBuyurkenKomsularaDegmez()
        {
            for (int i = 3; i < 9; i++) if (DugmeDuzeni.Boy(i).x == DugmeDuzeni.Boy(i).y) Assert.IsTrue((DugmeDuzeni.Asil(9) - DugmeDuzeni.Asil(i)).magnitude > DugmeDuzeni.Boy(9).x * 0.5f * 1.07f + DugmeDuzeni.Boy(i).x * 0.5f, DugmeDuzeni.Ad[i]);
        }
}
}
