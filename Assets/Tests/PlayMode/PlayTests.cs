using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Alabora.Tests
{
    class ScriptedInput : IGameInput
    {
        public Vector2 move, drag;
        public bool tilt;
        public Vector2 Move { get { return move; } }
        public Vector2 ConsumeLook() { return Vector2.zero; }
        public bool TiltHeld { get { return tilt; } }
        public bool sensor; public Vector3 yer = Vector3.down;
        public bool UseSensor { get { return sensor; } }
        public Vector3 DeviceGravity { get { return yer; } }
        public Vector2 TiltDrag { get { return drag; } }
        public bool swap; public bool ConsumeSwap() { bool z = swap; swap = false; return z; }
        public bool fire, aim;
        public bool Fire { get { return fire; } }
        public bool Aim { get { return aim; } }
        public bool jump, crouch;
        public bool ConsumeJump() { bool j = jump; jump = false; return j; }
        public bool Crouch { get { return crouch; } }
        public bool ultra; public bool ConsumeUltra() { bool u = ultra; ultra = false; return u; } public bool dron; public bool ConsumeDron() { bool d = dron; dron = false; return d; }
        public bool bomba, bombaIptal; public bool BombaTut { get { return bomba; } } public bool BombaIptal { get { return bombaIptal; } }
    }

    class SahteReklam : Reklam.ISaglayici
    {
        public int odullu, gecis; public YasGrubu yas; public bool OdulluHazir { get { return true; } } public bool GecisHazir { get { return true; } } public void Basla(YasGrubu y) { yas = y; }
        public void Odullu(System.Action<bool> b) { odullu++; b(true); } public void Gecis(System.Action b) { gecis++; b(); } public bool izinVar; public int izin; public bool IzinAyari { get { return izinVar; } } public void IzinAc() { izin++; }
    }
    class SahteMagaza : Magaza.ISaglayici
    {
        public string Fiyat(string kod) { Cephane.Urun u = Cephane.UrunBul(kod); return "₺" + Mathf.RoundToInt(u.dolar * 45f - 0.01f) + ",99"; } public void Al(string kod, System.Action<AlimSonuc> b) { GameRoot.I.gelir.Alindi(kod, "test-" + kod); b(AlimSonuc.Tamam); } public void GeriYukle(System.Action<bool> b) { b(true); }
    }
    class SahteBildirim : Bildirim.ISaglayici { public int mesaj; public BildirimPlani.Mesaj[] son; public string acan; public void Kur(BildirimPlani.Mesaj[] m) { mesaj = m.Length; son = m; } public void Izin(System.Action<bool> b) { b(true); } public string Acan { get { return acan; } } }

    /// <summary>Gercek Unity fizigi, NavMesh ve arayuz uzerinde calisan testler.</summary>
    public class PlayTests
    {
        const string OutDir = "TestSonuclari";
        GameRoot g;
        MemoryStore store;

        [Test]
        public void DugmeDuzeni_UltraBuyurkenKomsularaDegmez()
        {
            for (int i = 3; i < 9; i++) if (DugmeDuzeni.Boy(i).x == DugmeDuzeni.Boy(i).y) Assert.IsTrue((DugmeDuzeni.Asil(9) - DugmeDuzeni.Asil(i)).magnitude > DugmeDuzeni.Boy(9).x * 0.5f * 1.07f + DugmeDuzeni.Boy(i).x * 0.5f, DugmeDuzeni.Ad[i]);
        }

        [UnityTest, Timeout(240000)]
        public IEnumerator G_GizlilikDugmesi_IzinIstenenUlkedeSecimSorar()
        {
            yield return Boot(false, 1f); SahteReklam r = new SahteReklam { izinVar = true }; Reklam.P = r; g.ToMenu(); g.OpenSettings(); yield return null; Bul("GİZLİLİK").onClick.Invoke(); yield return null;
            Assert.IsTrue(g.ui.SoruAcik, "secim sorulmadi"); yield return Capture("soru_gizlilik.png", Sizes[0], null); g.ui.SoruCevap(true); yield return null; Assert.AreEqual(1, r.izin); Assert.IsFalse(g.ui.SoruAcik); Reklam.P = null;
        }

        IEnumerator Boot(bool bot, float speed)
        {
            if (GameRoot.I != null) Object.Destroy(GameRoot.I.gameObject);
            yield return null;
            GameRoot.BotMode = bot;
            GameRoot.SpeedMul = speed; GameRoot.AcilisKapali = true; GameRoot.KartKapali = !bot; Yenilik.HepsiAcik(); Gelir.GercekSatis = true; if (GameRoot.DilTest == 0) GameRoot.DilTest = 1;
            store = new MemoryStore();
            GameRoot.StoreOverride = store;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;   // yazilimla cizen sunucuda cok yavas
            g = new GameObject("GameRoot").AddComponent<GameRoot>();
            g.cam.allowMSAA = false;
            yield return null;
            if (!Directory.Exists(OutDir)) Directory.CreateDirectory(OutDir);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (g != null) Object.Destroy(g.gameObject);
            Time.captureFramerate = 0; UltraSilah.BotKapali = false; Gelir.GercekSatis = false; GameRoot.DilTest = 0; GameRoot.BotMode = false; GameRoot.SpeedMul = 1f; BotInput.Kisi = BotKisi.Olagan; GameRoot.StoreOverride = null; GameRoot.BotSilah = -1; Reklam.P = null; Magaza.P = null; Bildirim.P = null; Gelir.SurumZorla = null;
            yield return null;
        }

        IEnumerator WaitReal(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        // ---------- Bot: her bolum 3 kez ----------

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_HerBolumuOynar_Takilmaz()
        {
            yield return Boot(true, 4f);
            g.cam.enabled = false;   // sunucuda ekran karti yok: bot oynarken 3B cizim kapali
            StringBuilder sb = new StringBuilder("bolum;tur;sonuc;oyun_suresi_sn;denize_dusen;kalan_can\n");
            int n = g.cfg.levels.Length;
            for (int lv = 0; lv < n; lv++)
            {
                for (int run = 0; run < 3; run++)
                {
                    g.Play(lv);
                    int fell0 = g.fellCount;
                    Assert.AreEqual(ScreenId.Game, g.flow.Current);
                    float t0 = Time.realtimeSinceStartup;
                    while (g.flow.Current == ScreenId.Game)
                    {
                        if (g.levelTime > 900f || Time.realtimeSinceStartup - t0 > 400f)
                            Assert.Fail("Takildi: bolum " + (lv + 1) + " tur " + (run + 1) + " sure " + g.levelTime);
                        yield return null;
                    }
                    bool win = g.flow.Current == ScreenId.Win;
                    Assert.IsTrue(win || g.flow.Current == ScreenId.Lose);
                    sb.Append(lv + 1).Append(';').Append(run + 1).Append(';').Append(win ? "kazandi" : "kaybetti")
                      .Append(';').Append(g.levelTime.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture))
                      .Append(';').Append(g.fellCount - fell0).Append(';').Append(Mathf.CeilToInt(g.player.health.Hp)).Append('\n');
                    g.ToMenu();
                    yield return null;
                }
            }
            File.WriteAllText(Path.Combine(OutDir, "bot.csv"), sb.ToString());
            Assert.AreEqual(n * 3, g.wins + g.losses);
        }

        // ---------- Oyuncu tipleri: her tip her bolumu 4 kez ----------

        [UnityTest, Timeout(7200000)]
        public IEnumerator Bot_OyuncuTipleri_HicbiriTakilmaz()
        {
            StringBuilder sb = new StringBuilder("tip;bolum;tur;sonuc;sure;denize;toplam;can;alinan_hasar;yildiz\n"), ak = new StringBuilder("tip;bolum;saniye;can;canli_dusman;oldurulen;denize;egim;dalga_no\n");
            foreach (BotKisi k in BotKisi.Hepsi)
            {
                BotInput.Kisi = k;
                yield return Boot(true, 5f);
                g.cam.enabled = false;
                for (int lv = 0; lv < 12; lv++)   // KUZEY: Bot_KuzeyTipleri
                    for (int run = 0; run < 1; run++)
                    {
                        g.Play(lv); int fell0 = g.fellCount; float t0 = Time.realtimeSinceStartup, sonraki = 0f;
                        while (g.flow.Current == ScreenId.Game)
                        {
                            if (run == 0 && g.levelTime >= sonraki)
                            {
                                sonraki += 2f; ak.Append(k.ad).Append(';').Append(lv + 1).Append(';').Append(Mathf.RoundToInt(g.levelTime)).Append(';').Append(Mathf.CeilToInt(g.player.health.Hp)).Append(';').Append(g.enemies.Count).Append(';')
                                  .Append(g.director.Killed).Append(';').Append(g.fellCount - fell0).Append(';').Append(Mathf.RoundToInt(g.world.tilt.Angle)).Append(';').Append(g.director.WaveIndex + 1).Append('\n');
                            }
                            if (!k.ates && g.levelTime > 240f) { g.PauseGame(); break; }   // ates etmeden ilerleyemiyor: kayip sayilir
                            if (g.levelTime > 700f || Time.realtimeSinceStartup - t0 > 300f) Assert.Fail("Takildi: " + k.ad + " bolum " + (lv + 1) + " kalan " + g.director.Remaining + " " + Durum());
                            yield return null;
                        }
                        sb.Append(k.ad).Append(';').Append(lv + 1).Append(';').Append(run + 1).Append(';').Append(g.flow.Current == ScreenId.Win ? 1 : 0)
                          .Append(';').Append(Mathf.RoundToInt(g.levelTime)).Append(';').Append(g.fellCount - fell0).Append(';').Append(g.director != null ? g.director.Killed : 0)
                          .Append(';').Append(Mathf.CeilToInt(g.player.health.Hp)).Append(';').Append(Mathf.RoundToInt(g.player.health.Toplam)).Append(';').Append(g.flow.Current == ScreenId.Win ? g.sonYildiz : 0).Append('\n');
                        g.ToMenu(); yield return null;
                    }
                File.WriteAllText(Path.Combine(OutDir, "tipler.csv"), sb.ToString()); File.WriteAllText(Path.Combine(OutDir, "akis.csv"), ak.ToString());
                Object.Destroy(g.gameObject); g = null; yield return null;
            }
            foreach (int kk in new[] { 0, 2, 3 })   // sonsuz mod: kac dalga dayanir
            {
                BotInput.Kisi = BotKisi.Hepsi[kk]; yield return Boot(true, 5f); g.cam.enabled = false; g.SonsuzOyna(); float t0 = Time.realtimeSinceStartup;
                while (g.flow.Current == ScreenId.Game && Time.realtimeSinceStartup - t0 < 240f) yield return null;
                sb.Append("SONSUZ ").Append(BotInput.Kisi.ad).Append(";13;1;").Append(g.flow.Current == ScreenId.Lose ? 0 : 1).Append(';').Append(Mathf.RoundToInt(g.levelTime)).Append(';').Append(g.bolumDenize).Append(';').Append(g.director != null ? g.director.Killed : 0).Append(';').Append(g.director != null ? g.director.WaveIndex + 1 : 0).Append(';').Append(g.puan.Toplam).Append(";0\n");
                File.WriteAllText(Path.Combine(OutDir, "tipler.csv"), sb.ToString()); Object.Destroy(g.gameObject); g = null; yield return null;
            }
            foreach (int kk in new[] { 2, 3 })   // 16 yas hizli ve Usta tipi, USTA zorlugunda
            {
                BotInput.Kisi = BotKisi.Hepsi[kk]; yield return Boot(true, 5f); g.cam.enabled = false; g.save.usta = true;
                foreach (int lv in new[] { 2, 5, 7, 9, 11 })
                    for (int run = 0; run < 3; run++)
                    {
                        g.Play(lv); float t0 = Time.realtimeSinceStartup;
                        while (g.flow.Current == ScreenId.Game) { if (Time.realtimeSinceStartup - t0 > 300f) Assert.Fail("Takildi: usta " + lv); yield return null; }
                        sb.Append("USTA zorluk ").Append(BotInput.Kisi.ad).Append(';').Append(lv + 1).Append(';').Append(run + 1).Append(';').Append(g.flow.Current == ScreenId.Win ? 1 : 0).Append(';').Append(Mathf.RoundToInt(g.levelTime)).Append(";0;0;")
                          .Append(Mathf.CeilToInt(g.player.health.Hp)).Append(';').Append(Mathf.RoundToInt(g.player.health.Toplam)).Append(';').Append(g.flow.Current == ScreenId.Win ? g.sonYildiz : 0).Append('\n'); g.ToMenu(); yield return null;
                    }
                File.WriteAllText(Path.Combine(OutDir, "tipler.csv"), sb.ToString()); Object.Destroy(g.gameObject); g = null; yield return null;
            }
            BotInput.Kisi = BotKisi.Olagan;
        }

        /// <summary>KUZEY bolumleri: her oyuncu tipi iki kez. Kazanma orani ve alinan hasar yazilir.</summary>
        [UnityTest, Timeout(5400000)]
        public IEnumerator Bot_KuzeyTipleri()
        {
            StringBuilder sb = new StringBuilder("tip;bolum;tur;sonuc;sure;denize;toplam;can;alinan_hasar;yildiz\n");
            foreach (BotKisi k in BotKisi.Hepsi)
            {
                BotInput.Kisi = k; yield return Boot(true, 5f); g.cam.enabled = false;
                for (int lv = 12; lv < 18; lv++) for (int run = 0; run < 2; run++)
                    {
                        g.Play(lv); int fell0 = g.fellCount; float t0 = Time.realtimeSinceStartup;
                        while (g.flow.Current == ScreenId.Game) { if (!k.ates && g.levelTime > 240f) { g.PauseGame(); break; } if (g.levelTime > 700f || Time.realtimeSinceStartup - t0 > 300f) Assert.Fail("Takildi: " + k.ad + " bolum " + (lv + 1) + " " + Durum()); yield return null; }
                        bool w = g.flow.Current == ScreenId.Win; sb.Append(k.ad).Append(';').Append(lv + 1).Append(';').Append(run + 1).Append(';').Append(w ? 1 : 0).Append(';').Append(Mathf.RoundToInt(g.levelTime)).Append(';').Append(g.fellCount - fell0).Append(';').Append(g.director != null ? g.director.Killed : 0).Append(';').Append(Mathf.CeilToInt(g.player.health.Hp)).Append(';').Append(Mathf.RoundToInt(g.player.health.Toplam)).Append(';').Append(w ? g.sonYildiz : 0).Append('\n'); g.ToMenu(); yield return null;
                    }
                File.WriteAllText(Path.Combine(OutDir, "kuzey_tipler.csv"), sb.ToString()); Object.Destroy(g.gameObject); g = null; yield return null;
            }
            BotInput.Kisi = BotKisi.Olagan;
        }

        /// <summary>Bir bolum uzarsa neyin takildigini yazar.</summary>
        string Durum() { return SmokeRunner.Durum(g); }

        /// <summary>Kenarin disinda bir yere takilan asker vurulamiyordu ve hic olmuyordu: bolum sonsuza kadar bitmezdi.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator A_KenardaTakilan_BolumuKilitlemez()
        {
            for (int tur = 0; tur < 2; tur++)
            {
                yield return Boot(false, 1f); g.cam.enabled = false; g.Play(1); float t0 = Time.realtimeSinceStartup; Enemy e = null;
                while (e == null && Time.realtimeSinceStartup - t0 < 60f) { foreach (Enemy q in g.enemies) if (q.Alive && !q.cfg.yuvada && !q.Tirmaniyor && q.cfg.footHitsNeeded == 0) e = q; yield return null; }
                Assert.IsNotNull(e, "asker gelmedi"); e.Savrul(Vector3.zero, 0f, Kaynak.Silah); Assert.IsTrue(e.Sliding, "kaymaya gecmedi");
                Rigidbody rb = e.GetComponent<Rigidbody>(); Vector3 yer = tur == 0 ? new Vector3(g.level.halfW + 1.2f, 0.3f, 0f) : new Vector3(0f, 0.3f, g.level.halfL + 1.2f);
                rb.position = yer; e.transform.position = yer; rb.linearVelocity = Vector3.zero; rb.constraints = RigidbodyConstraints.FreezeAll;
                float l0 = g.levelTime; while (e.Alive && g.levelTime - l0 < 8f && Time.realtimeSinceStartup - t0 < 120f) { g.player.health.Reset(); yield return null; }
                Assert.IsFalse(e.Alive, "kenarda takilan asker " + (g.levelTime - l0) + " sn sonra hala sag"); Assert.Greater(g.levelTime - l0, 1f, "takilmadan sayilmamali");
            }
        }

        /// <summary>18. bolum (Amiral) sanal telefonda bir kez bitmedi: bot arka arkaya oynar, uzayan bolumde neyin takildigi yazilir.</summary>
        [UnityTest, Explicit, Timeout(1700000)]
        public IEnumerator B_Amiral_Takilmaz()
        {
            yield return Boot(true, 5f); g.cam.enabled = false; StringBuilder sb = new StringBuilder(); float bas = Time.realtimeSinceStartup; int takilan = 0;
            for (int i = 0; i < 40 && Time.realtimeSinceStartup - bas < 900f; i++)
            {
                g.Play(17); float son = 200f;
                while (g.flow.Current == ScreenId.Game && g.levelTime < 420f) { if (g.levelTime > son) { son += 20f; sb.Append(i).Append(" sn ").Append(Mathf.RoundToInt(g.levelTime)).Append(' ').Append(Durum()).Append('\n'); } yield return null; }
                if (g.flow.Current == ScreenId.Game) { takilan++; g.cam.enabled = true; yield return null; yield return Capture("amiral_takildi_" + i + ".png", Sizes[0], null); g.cam.enabled = false; g.PauseGame(); }
                sb.Append(i).Append(' ').Append(g.flow.Current).Append(' ').Append(Mathf.RoundToInt(g.levelTime)).Append('\n'); g.ToMenu(); yield return null; File.WriteAllText(Path.Combine(OutDir, "amiral.txt"), sb.ToString());
            }
            Assert.AreEqual(0, takilan, sb.ToString());
        }

        [UnityTest, Explicit, Timeout(1200000)]
        public IEnumerator Tani_AcemiBolum8()
        {
            BotInput.Kisi = BotKisi.Hepsi[0]; yield return Boot(true, 5f); g.cam.enabled = false; StringBuilder sb = new StringBuilder(); float bas = Time.realtimeSinceStartup;
            for (int i = 0; i < 40 && Time.realtimeSinceStartup - bas < 600f; i++)
            {
                g.Play(7); float son = 130f; int y = 0;
                while (g.flow.Current == ScreenId.Game && y < 4) { if (g.levelTime > son) { son += 15f; y++; sb.Append(i).Append(" sn ").Append(Mathf.RoundToInt(g.levelTime)).Append(' ').Append(Durum()).Append('\n'); } yield return null; }
                sb.Append(i).Append(' ').Append(g.flow.Current).Append(' ').Append(Mathf.RoundToInt(g.levelTime)).Append('\n'); if (g.flow.Current == ScreenId.Game) g.PauseGame(); g.ToMenu(); yield return null; File.WriteAllText(Path.Combine(OutDir, "tani.txt"), sb.ToString());
            }
            BotInput.Kisi = BotKisi.Olagan;
        }

        // ---------- Ingilizce: ayni ekran ve oynanis testleri ikinci dilde; cevrilmemis metin kalmamali ----------

        IEnumerator EnDene(IEnumerator t)
        {
            GameRoot.DilTest = 2; Dil.Eksik.Clear(); yield return t; Assert.IsTrue(Dil.En, "oyun Ingilizce degil"); Dil.Eksik.Remove("ipucu"); Dil.Eksik.Remove("DALGA 3");   // yalniz testin uydurdugu metinler
            File.AppendAllText(Path.Combine(OutDir, "en_eksik.txt"), string.Join("\n", Dil.Eksik) + "\n"); Assert.AreEqual(0, Dil.Eksik.Count, "cevrilmemis: " + string.Join(" | ", Dil.Eksik));
        }
        [UnityTest, Timeout(900000)] public IEnumerator En_Ekranlar() { yield return EnDene(A_Ekranlar_TasmaVeUstUsteBinmeYok_GoruntuAlinir()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_YeniEkranlar() { yield return EnDene(B_YeniEkranlar_AkisVeGoruntu()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_Kariyer() { yield return EnDene(A_Kariyer_RekorKaybolmaz_KomutanDronKart()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_OzelOyun() { yield return EnDene(B_OzelOyun_ModlarVeEkran()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_OzelOyun2() { yield return EnDene(B_OzelOyun_BatanFitilBorda()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_Kuzey() { yield return EnDene(A_KuzeyHikaye()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_Oynanis() { yield return EnDene(B_YeniOynanis_KancaBotBombaOmuzDron()); }
        /// <summary>Mesajlar gercek oyun akisinda oyuncuya gore yenilenir; geri donen odulunu bir kez alir.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator Telsiz_KayipMesajiYazar_DonenOyuncuyaOdul()
        {
            SahteBildirim bl = new SahteBildirim(); Bildirim.P = bl; yield return Boot(false, 1f); Assert.AreEqual(0, bl.mesaj, "izin yokken mesaj kurulmaz"); Assert.AreEqual(GameRoot.Bugun, g.save.telsiz.son);
            g.save.bildirim = true; g.gelir.BildirimKur(); Assert.AreEqual(12, bl.mesaj);
            g.Play(0); yield return WaitReal(1f); g.ForceLose(); yield return null; Assert.AreEqual(0, g.save.telsiz.kayipBolum); g.save.telsiz.Kaybetti(0, 0.8f); g.gelir.BildirimKur(); Assert.IsTrue(bl.son[0].metin.Contains("%80"), bl.son[0].metin);
            int cp = g.save.env.cp; g.save.telsiz.son = GameRoot.Bugun - 15; g.save.telsiz.sessiz = 5; bl.acan = "donus.14.1"; g.gelir.Geldi(); yield return null;
            Assert.AreEqual(cp + TelsizKayit.DonusCp, g.save.env.cp); Assert.AreEqual(0, g.save.telsiz.sessiz); Assert.AreEqual(12, bl.mesaj); g.gelir.Geldi(); Assert.AreEqual(cp + TelsizKayit.DonusCp, g.save.env.cp, "odul bir kez"); Assert.AreEqual(1, Olcum.Gorulen.FindAll(x => x == "comeback").Count);
            SaveData d = SaveData.Load(store, g.cfg.levels.Length); Assert.AreEqual(GameRoot.Bugun, d.telsiz.son); Assert.AreEqual(cp + TelsizKayit.DonusCp, d.env.cp); yield return WaitReal(0.3f); yield return Capture("telsiz_donus.png", Sizes[0], null);
        }

        [UnityTest, Timeout(900000)] public IEnumerator En_GeriBildirim() { yield return EnDene(B_GeriBildirim_092()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_Duyuru() { yield return EnDene(A_Duyuru()); }

        // ---------- Magaza gorselleri: ayni sahneler 3 kat cozunurlukte, iki dilde ----------

        int kat = 2;
        static readonly string[] MagazaKareleri = { "oyun_b7_egim2.png", "duyuru_12_0_tehlike.png", "amiral_1.png", "cep_tam.png", "dron_b_termal.png", "ozel_batan_3_icinde.png", "heli_3_indi.png" };
        IEnumerator MagazaCek(int dil)
        {
            System.Func<IEnumerator>[] t = { A_Goruntu_OyunAnlari, A_Duyuru, A_KuzeyHikaye, B_YeniEkranlar_AkisVeGoruntu, A_Kariyer_RekorKaybolmaz_KomutanDronKart, B_YeniOynanis_KancaBotBombaOmuzDron, B_OzelOyun_BatanFitilBorda, A_Goruntu_Helikopter };
            foreach (System.Func<IEnumerator> f in t) { kat = 3; GameRoot.DilTest = dil; yield return f(); yield return TearDown(); }
            kat = 2; foreach (string m in MagazaKareleri) Assert.IsTrue(File.Exists(Path.Combine(OutDir, "m3_" + (dil == 2 ? "en_" : "") + m)), m);
        }
        /// <summary>Zayif telefonun hafif golgelendiricisi: uc mekanda da cizilir, tam gorunumle yan yana karsilastirilir.</summary>
        [UnityTest, Timeout(3000000)]
        public IEnumerator Hafif_UcMekandaCizilir()
        {
            yield return Boot(false, 1f); g.save.unlocked = 18; int[] b = { 2, 7, 13 };
            for (int i = 0; i < b.Length; i++)
            {
                g.Play(b[i]); yield return Bekle(() => g.enemies.Count > 1, 60f); g.player.health.Reset(); yield return WaitReal(1.5f); g.player.health.Reset(); Time.timeScale = 0f;
                for (int h = 0; h < 2; h++) { Assert.AreEqual(i, GercekDunya.I.MekanNo); Kalite.HafifYap(h == 1); Assert.AreEqual(h == 1, Kalite.Hafif); foreach (SkinnedMeshRenderer r in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Assert.AreEqual(Kalite.Deri, r.quality); yield return null; yield return Capture("hafif_" + b[i] + (h == 1 ? "_hafif" : "_tam") + ".png", Sizes[0], null); }
                Kalite.HafifYap(false); Time.timeScale = 1f; g.PauseGame(); g.ToMenu(); yield return null; Assert.AreNotEqual(ScreenId.Game, g.flow.Current);
            }
        }

        /// <summary>Yeniliklerin kariyer dengesine etkisi: ayni acemi, her kosulda sekiz kosu.</summary>
        [UnityTest, Explicit, Timeout(3600000)]
        public IEnumerator Olcum_KariyerDenge()
        {
            StringBuilder sb = new StringBuilder("kosul;tur;akin;sure;hasar\n"); string[] ad = { "hepsi", "sandiksiz", "kartsiz", "ikisi_de_yok" };
            for (int k = 0; k < 4; k++)
            {
                BotInput.Kisi = BotKisi.Hepsi[0]; yield return Boot(true, 5f); g.cam.enabled = false; g.save.unlocked = 13; Yenilik.Ayarla(Yeni.KirikSandik, k == 0 || k == 2); Yenilik.Ayarla(Yeni.AkinKarti, k < 2);
                for (int t = 0; t < 8; t++) { g.Play(GameConfig.SonsuzNo); float s0 = Time.realtimeSinceStartup; while (g.flow.Current == ScreenId.Game && Time.realtimeSinceStartup - s0 < 90f) yield return null; sb.Append(ad[k]).Append(';').Append(t).Append(';').Append(g.Akin + 1).Append(';').Append(Mathf.RoundToInt(g.levelTime)).Append(';').Append(Mathf.RoundToInt(g.player.health.Toplam)).Append('\n'); if (g.flow.Current == ScreenId.Game) g.PauseGame(); g.ToMenu(); yield return null; File.WriteAllText(Path.Combine(OutDir, "kariyer_denge.csv"), sb.ToString()); }
            }
            sb = new StringBuilder("tip;bolum;kazanma;hasar\n");
            for (int p = 0; p < 3; p++) foreach (int b in new[] { 8, 14 })
            {
                BotInput.Kisi = BotKisi.Hepsi[p]; yield return Boot(true, 5f); g.cam.enabled = false; g.save.akilli = false; int w = 0; float h = 0f; for (int t = 0; t < 6; t++) { g.save.unlocked = 18; g.yardim.Kazandi(); g.Play(b); float s0 = Time.realtimeSinceStartup; while (g.flow.Current == ScreenId.Game && Time.realtimeSinceStartup - s0 < 90f) yield return null; if (g.flow.Current == ScreenId.Win) w++; h += g.player.health.Toplam; if (g.flow.Current == ScreenId.Game) g.PauseGame(); g.ToMenu(); yield return null; }
                sb.Append(BotInput.Kisi.ad).Append(';').Append(b + 1).Append(';').Append(w).Append("/6;").Append(Mathf.RoundToInt(h / 6f)).Append('\n'); File.WriteAllText(Path.Combine(OutDir, "zor_bolumler.csv"), sb.ToString());
            }
            BotInput.Kisi = BotKisi.Olagan;
        }

        /// <summary>Zayif tipler (bolum basina en cok uc deneme) ve ustalar uc zorlukta.</summary>
        [UnityTest, Explicit, Timeout(5400000)]
        public IEnumerator Olcum_ZayifVeUsta()
        {
            StringBuilder sb = new StringBuilder("tip;kosul;ilk_deneme;uc_denemede;bolum;nisan_payi;ornek\n");
            foreach (int kk in new[] { 6, 6, 5, 0 }) for (int acik = 0; acik < 2; acik++)
            {
                BotInput.Kisi = BotKisi.Hepsi[kk]; yield return Boot(true, 5f); g.cam.enabled = false; Yenilik.Ayarla(Yeni.OtoNisan, acik == 1); Yenilik.Ayarla(Yeni.EgmeOrnegi, acik == 1); int ilk = 0, uc = 0, orn = 0;
                for (int lv = 0; lv < 12; lv++) for (int t = 0; t < 3; t++) { g.save.unlocked = 13; g.Play(lv); yield return Oyna1(); orn += g.OrnekSayi; bool w = g.flow.Current == ScreenId.Win; Birak(); yield return null; if (w) { uc++; if (t == 0) ilk++; break; } }
                sb.Append(BotInput.Kisi.ad).Append(acik == 1 ? ";yeni;" : ";eski;").Append(ilk).Append(';').Append(uc).Append(";12;").Append(g.save.nisanPay.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(';').Append(orn).Append('\n'); File.WriteAllText(Path.Combine(OutDir, "zayif_usta.csv"), sb.ToString());
            }
            sb.Append("tip;zorluk;galibiyet;bolum;ort_hasar;ort_sure\n");
            foreach (int kk in new[] { 3, 2 }) for (int z = 1; z < 3; z++)
            {
                BotInput.Kisi = BotKisi.Hepsi[kk]; yield return Boot(true, 5f); g.cam.enabled = false; g.save.usta = true; g.save.efsane = z == 2; int w = 0; float h = 0f, sure = 0f; int[] bl = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
                foreach (int lv in bl) { g.save.unlocked = 18; g.Play(lv); yield return Oyna1(); if (g.flow.Current == ScreenId.Win) w++; h += g.player.health.Toplam; sure += g.levelTime; Birak(); yield return null; }
                sb.Append(BotInput.Kisi.ad).Append(z == 2 ? ";EFSANE;" : ";USTA;").Append(w).Append(';').Append(bl.Length).Append(';').Append(Mathf.RoundToInt(h / bl.Length)).Append(';').Append(Mathf.RoundToInt(sure / bl.Length)).Append('\n'); File.WriteAllText(Path.Combine(OutDir, "zayif_usta.csv"), sb.ToString());
            }
            BotInput.Kisi = BotKisi.Olagan;
        }
        IEnumerator Oyna1() { float s0 = Time.realtimeSinceStartup; while (g.flow.Current == ScreenId.Game && Time.realtimeSinceStartup - s0 < 90f) yield return null; }
        void Birak() { if (g.flow.Current == ScreenId.Game) g.PauseGame(); g.ToMenu(); }

        /// <summary>Hic egmeyen oyuncuya gemi kendisi yatip gosterir; oyuncu egince susar.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Y_EgmeOrnegi_GosterirSonraSusar()
        {
            yield return Boot(false, 1f); ScriptedInput f = new ScriptedInput(); g.input = f; g.save.unlocked = 18; g.save.egmesiz = 3; g.Play(4); yield return Bekle(() => !g.Isiniyor, 60f); g.player.Place(new Vector3(0f, 0.05f, -9f), 0f, g.level.halfW, g.level.halfL, true); Time.timeScale = 1f;
            yield return Bekle(() => { g.player.health.Reset(); return g.OrnekSayi == 1; }, 90f); Assert.AreEqual(1, g.OrnekSayi, "gemi ornek olarak yatmadi"); yield return Dayan(1.2f); Assert.Greater(Mathf.Abs(g.world.zorla), 12f); yield return Capture("yeni_ornek.png", Sizes[0], null); Assert.AreEqual(0, g.egmeSayisi); yield return Dayan(2.2f); Assert.AreEqual(0f, g.world.zorla, 0.01f);
            f.tilt = true; f.drag = new Vector2(12f, 0f); yield return Dayan(1f); f.tilt = false; Assert.Greater(g.egmeSayisi, 0); int n = g.OrnekSayi; yield return Dayan(24f); Assert.AreEqual(n, g.OrnekSayi, "egen oyuncuya bir daha gosterilmez");
            g.PauseGame(); g.ToMenu(); yield return null; g.save.usta = true; for (int i = 0; i < 6; i++) g.save.YildizVer(i, 2); g.ZorlukDegis(); g.OpenOyna(); g.OpenLevelSelect(); yield return null; yield return Capture("yeni_efsane.png", Sizes[0], () => CheckLayout(ScreenId.LevelSelect)); g.Play(3); yield return null; Assert.IsTrue(g.Efsane); Assert.AreEqual(EfsaneKurali.Hasar * g.level.cfg.hasarK, g.HasarK, 0.001f);
        }

        // ---------- 0.9.8 yenilikleri ----------

        void HepsiniDusur() { foreach (Enemy e in g.enemies.ToArray()) if (e.Alive) for (int i = 0; i < 40 && e.Alive; i++) e.TakeHit(e.Center + Vector3.up * 0.5f, -e.transform.forward * -1f, 900f, 1000 + i, 1f); }

        /// <summary>Akin bitince oyun durur, uc kart gelir; secince guc islenir ve yeni akin baslar.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Y_AkinKarti_DurdururSecinceSurer()
        {
            yield return Boot(false, 1f); GameRoot.KartKapali = false; g.save.unlocked = 18; g.Play(4); yield return Bekle(() => !g.Isiniyor, 60f); float son = Time.realtimeSinceStartup + 120f;
            while (!g.GucAcik && Time.realtimeSinceStartup < son) { g.player.health.Reset(); HepsiniDusur(); yield return null; }
            Assert.IsTrue(g.GucAcik, "kart gelmedi"); Assert.AreEqual(0, g.director.WaveIndex); yield return null; Assert.AreEqual(0f, Time.timeScale); yield return WaitReal(1.6f); yield return Capture("yeni_kart.png", Sizes[0], null); float hp = g.player.health.Hp;
            g.PauseGame(); yield return null; Assert.AreEqual(ScreenId.Pause, g.flow.Current); g.Resume(); yield return null; Assert.IsTrue(g.GucAcik); Assert.IsTrue(g.ui.GucGorunur, "duraklatip donunce kart yerinde");
            g.ui.GucBas(1); yield return WaitReal(0.45f); yield return Capture("yeni_kart_secim.png", Sizes[0], null); yield return Bekle(() => !g.GucAcik, 10f); Assert.IsFalse(g.GucAcik); Assert.AreEqual(1, g.guc.Secilen); Assert.AreEqual(hp, g.player.health.Hp, 0.01f); yield return Bekle(() => g.director.WaveIndex == 1, 20f); Assert.AreEqual(1, g.director.WaveIndex); Assert.Greater(Time.timeScale, 0.2f);
            foreach (KosuGucu k in System.Enum.GetValues(typeof(KosuGucu))) { g.guc.Al(k); g.player.GucAl(k); } yield return Bekle(() => { g.player.health.Reset(); return g.enemies.Count > 2; }, 60f); HepsiniDusur(); yield return null; yield return null;
            g.player.health.Reset(); g.sonNefesBitti = false; g.player.Damage(9999f); Assert.IsFalse(g.player.health.Dead, "son nefes"); g.player.Damage(9999f); Assert.IsTrue(g.player.health.Dead, "ikinci kez kalkmaz");
        }

        /// <summary>Son dusman agir cekimde duser, o sirada oyuncu vurulmaz; zafer ekrani sirayla acilir. Kaybedince ne kadar kaldigi yazar.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Y_SonDusman_ZaferSirasi_AzKaldi()
        {
            yield return Boot(false, 1f); g.save.unlocked = 5; g.save.iler.silahOlum[2] = 248; g.Play(4); yield return Bekle(() => !g.Isiniyor, 60f); float son = Time.realtimeSinceStartup + 240f; bool cekim = false;
            while (g.flow.Current == ScreenId.Game && Time.realtimeSinceStartup < son) { if (g.SonCekimde) { if (!cekim) { cekim = true; float h = g.player.health.Hp; g.player.Damage(50f); Assert.AreEqual(h, g.player.health.Hp); yield return null; Assert.Less(Time.timeScale, 0.35f); yield return Capture("yeni_son_dusman.png", Sizes[0], null); } } else { g.player.health.Reset(); HepsiniDusur(); } yield return null; }
            Assert.IsTrue(cekim, "agir cekim olmadi"); Assert.AreEqual(ScreenId.Win, g.flow.Current); Assert.IsTrue(g.save.env.giysi[UstalikKurali.Altin], "ustalik kaplamasi acilmadi"); yield return WaitReal(0.8f); yield return Capture("yeni_zafer_ara.png", Sizes[0], null); g.ui.KartlariBitir(); yield return null; yield return Capture("yeni_zafer.png", Sizes[0], null);
            g.Play(6); yield return Bekle(() => !g.Isiniyor && g.enemies.Count > 0, 60f); HepsiniDusur(); yield return WaitReal(0.5f); g.ForceLose(); yield return WaitReal(1.3f); yield return Capture("yeni_kayip.png", Sizes[0], null); g.ToMenu(); yield return null; g.OpenSettings(); yield return null; yield return Capture("yeni_ayarlar.png", Sizes[0], null); g.Back(); yield return null;
            g.save.iler.silahOlum[2] = 900; g.save.UstalikKontrol(); g.save.env.kaplama[2] = UstalikKurali.Altin; g.OpenCephanelik(); yield return null; g.ui.KaplamaBak(UstalikKurali.Altin); yield return WaitReal(0.4f); yield return Capture("yeni_altin.png", Sizes[0], null); g.ui.KaplamaBak(UstalikKurali.Elmas); yield return WaitReal(0.4f); yield return Capture("yeni_elmas.png", Sizes[0], null);
        }

        /// <summary>Kirilan sandik, duvardaki mermi izi ve denize dusenin su sutunu.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Y_Sandik_MermiIzi_Sicrama()
        {
            yield return Boot(false, 1f); ScriptedInput f = new ScriptedInput(); g.input = f; g.save.unlocked = 18; g.Play(7); yield return Bekle(() => !g.Isiniyor, 60f); g.director.EnCokCanli = 0; foreach (Enemy e in g.enemies.ToArray()) e.gameObject.SetActive(false);
            Barrel s = null; foreach (Barrel b in g.level.barrels) if (b.sandik) s = b; Assert.IsNotNull(s, "sandik yok"); Vector3 p = g.player.transform.position + new Vector3(0.7f, 0f, 2.6f); s.transform.position = new Vector3(p.x, 0.43f, p.z); s.GetComponent<Rigidbody>().position = s.transform.position; g.player.yaw = 14f; g.player.pitch = 14f; yield return WaitReal(0.3f); yield return Capture("yeni_sandik.png", Sizes[0], null);
            int bomba = g.player.bomba; float hp = g.player.health.Hp = 40f; s.Vur(20f); Assert.IsTrue(s.gameObject.activeSelf); s.Vur(60f); Assert.IsFalse(s.gameObject.activeSelf); Assert.IsTrue(g.player.bomba > bomba || g.player.health.Hp > hp, "sandik odul vermedi"); yield return WaitReal(0.12f); Time.timeScale = 0f; yield return Capture("yeni_sandik_kirik.png", Sizes[0], null); Time.timeScale = 1f;
            RaycastHit h; int iz = 0; for (int i = -2; i <= 2; i++) for (int j = 0; j < 2; j++) if (Physics.Raycast(g.player.EyePos, Quaternion.Euler(16f + j * 5f, i * 4f, 0f) * Vector3.forward, out h, 60f, Layers.LevelMask)) { g.fx.MermiIzi(h.point, h.normal, 2); iz++; } Assert.Greater(iz, 3); g.player.yaw = 0f; g.player.pitch = 16f; yield return WaitReal(0.5f); yield return Capture("yeni_iz.png", Sizes[0], null); g.player.yaw = 28f; g.player.pitch = 4f; yield return null; yield return null; for (int i = 0; i < 9; i++) if (Physics.Raycast(g.player.EyePos, Quaternion.Euler(1f + i / 3 * 4f, 20f + i % 3 * 6f, 0f) * Vector3.forward, out h, 60f, Layers.LevelMask)) g.fx.MermiIzi(h.point, h.normal, i % 2 == 0 ? 2 : 1); yield return WaitReal(0.5f); yield return Capture("yeni_iz_duvar.png", Sizes[0], null);
            g.player.Place(new Vector3(g.level.halfW - 1.6f, 0.05f, 0f), 72f, g.level.halfW, g.level.halfL, true); g.player.pitch = 26f; yield return WaitReal(0.3f); g.OnSplash(new Vector3(g.level.halfW + 9f, g.cfg.feel.seaLevel, 3f)); yield return WaitReal(0.6f); Time.timeScale = 0f; yield return Capture("yeni_sicrama.png", Sizes[0], null); Time.timeScale = 1f;
        }

        /// <summary>Patlamanin dort ani ve uc mesafede goruntusu.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator Y_Patlama_Goruntusu()
        {
            yield return Boot(false, 1f); g.input = new ScriptedInput(); g.save.unlocked = 18; g.Play(7); yield return Bekle(() => !g.Isiniyor, 60f); g.director.EnCokCanli = 0; foreach (Enemy e in g.enemies.ToArray()) e.gameObject.SetActive(false); g.player.yaw = 0f; g.player.pitch = 4f; yield return null; yield return null; Vector3 p = g.player.transform.position + new Vector3(0.5f, 0.2f, 9f);
            g.fx.Patla(p); float t = 0f; int k = 0; float[] an = { 0.10f, 0.28f, 0.6f, 1.2f }; Time.timeScale = 0.12f; while (k < an.Length) { yield return null; t += Time.deltaTime; if (t >= an[k]) { Time.timeScale = 0f; yield return Capture("yeni_patlama_" + k + ".png", Sizes[0], null); Time.timeScale = 0.12f; k++; } } Time.timeScale = 1f;
        }

        /// <summary>Guvertenin altina kacan oyuncu bulundugu yere geri konur; varil ve sandik ustune binse de bolum kilitlenmez.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator Y_GuverteAltinaDusen_GeriDoner()
        {
            yield return Boot(false, 1f); ScriptedInput f = new ScriptedInput(); g.input = f; g.save.unlocked = 18; g.Play(17); yield return Bekle(() => !g.Isiniyor, 60f); g.director.EnCokCanli = 0;
            CharacterController c = g.player.GetComponent<CharacterController>(); foreach (float y in new[] { -0.6f, -4f, -900f }) { c.enabled = false; g.player.transform.position = new Vector3(-4.3f, y, -0.8f); c.enabled = true; yield return WaitReal(0.4f); Assert.Greater(g.player.transform.position.y, -0.2f); Assert.Less(g.player.transform.position.y, 0.6f); Assert.Less(Mathf.Abs(g.player.transform.position.x + 4.3f), 3.2f); }
            int n = 0; float dip = 0f; foreach (Barrel b in g.level.barrels) for (int i = 0; i < 6; i++) { Rigidbody r = b.GetComponent<Rigidbody>(); r.position = g.player.transform.position + Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0f, i % 2 == 0 ? 1.4f : 0.6f, 0.35f); r.linearVelocity = Vector3.down * 9f; f.crouch = i % 2 == 1; for (int k = 0; k < 6; k++) { yield return null; dip = Mathf.Min(dip, g.player.transform.position.y); } n++; } Debug.Log("[OLCUM] bastirma " + n + " en alcak " + dip);
            yield return WaitReal(0.5f); Assert.Greater(g.player.transform.position.y, -0.2f);
        }

        /// <summary>Uc mekanin acilis ucusu: kamera duvarin icinden gecmesin, yazi okunsun.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator Y_BolumAcilisi_UcMekan()
        {
            yield return Boot(false, 1f); g.save.unlocked = 18; int[] b = { 1, 6, 12 };
            for (int i = 0; i < b.Length; i++)
            {
                GameRoot.AcilisKapali = false; g.Play(b[i]); yield return Bekle(() => !g.Isiniyor, 90f); Assert.IsTrue(g.Acilis); float[] an = { 0.12f, 0.40f, 0.62f, 0.85f };
                for (int k = 0; k < an.Length; k++) { g.AcilisAn(an[k]); yield return null; g.AcilisAn(an[k]); yield return null; yield return Capture("yeni_acilis_" + b[i] + "_" + k + ".png", Sizes[0], null); } g.AcilisAn(0.999f); yield return Bekle(() => !g.Acilis, 30f); Assert.Less(g.cam.transform.position.y, 3f); GameRoot.AcilisKapali = true; g.PauseGame(); g.ToMenu(); yield return null;
            }
        }
        [UnityTest, Timeout(900000)] public IEnumerator En_Yenilikler() { yield return EnDene(Y_AkinKarti_DurdururSecinceSurer()); }
        [UnityTest, Timeout(900000)] public IEnumerator En_Yenilikler2() { yield return EnDene(Y_SonDusman_ZaferSirasi_AzKaldi()); }

        [UnityTest, Explicit, Timeout(3000000)] public IEnumerator M_Magaza_Tr() { yield return MagazaCek(1); }
        [UnityTest, Explicit, Timeout(3000000)] public IEnumerator M_Magaza_En() { yield return MagazaCek(2); }

        // ---------- Egim ve kayma (gercek fizik) ----------

        IEnumerator FirstEnemy()
        {
            float end = Time.realtimeSinceStartup + 15f;
            while (g.enemies.Count == 0 && Time.realtimeSinceStartup < end) yield return null;
            Assert.Greater(g.enemies.Count, 0, "dusman dogmadi");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Egim_KosucuKayarDenizeDuser_OyuncuVeGeometriSabit()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput();
            g.input = inp;
            g.Play(0);
            yield return FirstEnemy();
            Enemy e = g.enemies[0];
            Vector3 playerBefore = g.player.transform.position;
            inp.tilt = true; inp.drag = new Vector2(18f, 0f);
            yield return WaitReal(1f);
            Assert.AreEqual(g.cfg.tilt.timeScale, Time.timeScale, 0.01f, "EG basiliyken zaman hafif agir");
            Assert.AreEqual(18f, Vector3.Angle(Vector3.down, Physics.gravity), 0.5f, "yercekimi 18 derece yatmali");
            Assert.AreEqual(Quaternion.identity, g.level.root.transform.rotation, "geometri donmemeli");
            Assert.IsTrue(e.Sliding || !e.Alive, "kosucu 8 derecede kaymali");
            float end = Time.realtimeSinceStartup + 9f;
            while (g.director.Killed == 0 && Time.realtimeSinceStartup < end) yield return null;
            Assert.Greater(g.director.Killed, 0, "kosucu denize dusmeli");
            Vector3 d = g.player.transform.position - playerBefore; d.y = 0f;
            Assert.Less(d.magnitude, 0.05f, "oyuncu kaymaz");
            inp.tilt = false;
            yield return WaitReal(0.8f);
            Assert.AreEqual(1f, Time.timeScale, 0.01f);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.down, Physics.gravity), 0.5f);
        }

        /// <summary>Comelme siperde korur, ziplama yukseltir, tavan yoksa kalkar; silahlar sirayla gecer.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator Oyuncu_ComelirZiplarSilahDegistirir()
        {
            yield return Boot(false, 1f); ScriptedInput inp = new ScriptedInput(); g.input = inp; g.Play(6); yield return WaitReal(1f); Vector2 pt = Sizes[0];
            float y0 = g.player.EyePos.y, enUst = 0f, end = Time.realtimeSinceStartup + 1.4f; inp.jump = true;
            while (Time.realtimeSinceStartup < end) { enUst = Mathf.Max(enUst, g.player.EyePos.y - y0); yield return null; }
            Assert.IsTrue(enUst > 0.6f && enUst < 1.3f, "ziplama " + enUst); Assert.Less(Mathf.Abs(g.player.EyePos.y - y0), 0.08f, "geri inmeli");
            inp.crouch = true; yield return WaitReal(0.5f); Assert.Less(g.player.EyePos.y, 1.05f); Assert.IsTrue(g.player.Comelik);
            g.player.Place(new Vector3(3.4f, 0.05f, -8.5f), 0f, g.level.halfW, g.level.halfL, true); yield return WaitReal(0.5f);   // kum torbasi z = -7,6
            Assert.IsTrue(Physics.Linecast(new Vector3(3.4f, 1.3f, -4f), g.player.AimPoint, Layers.LevelMask), "comelince siper korur"); yield return Capture("oyuncu_comelik.png", pt, null);
            inp.crouch = false; yield return WaitReal(0.5f); Assert.IsFalse(Physics.Linecast(new Vector3(3.4f, 1.3f, -4f), g.player.AimPoint, Layers.LevelMask), "ayakta gorunur");
            Assert.AreEqual(4, g.player.donanim.Adet, "adada dort silah"); g.player.Place(new Vector3(0f, 0.05f, -8f), 0f, g.level.halfW, g.level.halfL, true);
            string[] ad = { "tabanca", "pompali", "tufek", "hafif" };
            for (int i = 0; i < 4; i++)
            {
                inp.swap = true; yield return WaitReal(0.6f); int c = g.player.current; yield return Capture("silah_" + ad[c] + ".png", pt, null);
                if (c != 1) { inp.aim = true; yield return WaitReal(0.5f); yield return Capture("silah_" + ad[c] + "_nisan.png", pt, null); inp.aim = false; }
                int m = g.player.Weapon.Ammo; inp.fire = true; yield return WaitReal(0.3f); inp.fire = false; Assert.Less(g.player.Weapon.Ammo, m, ad[c]); yield return WaitReal(0.3f);
            }
        }

        /// <summary>Son bolum: helikopter iner, oyuncu biner, kacis sahnesi oynar. Goruntuler gozle kontrol icin.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator A_Goruntu_Helikopter()
        {
            yield return Boot(false, 1f);
            Vector2 pt = Sizes[0]; ScriptedInput inp = new ScriptedInput(); g.input = inp; g.Play(5); yield return null;
            float end = Time.realtimeSinceStartup + 240f; GameRoot.SpeedMul = 4f;
            while (!g.Escaping && Time.realtimeSinceStartup < end)
            {
                g.player.health.Reset();
                for (int i = g.enemies.Count - 1; i >= 0; i--) if (i < g.enemies.Count) { Enemy e = g.enemies[i]; e.TakeHit(e.Center, e.transform.forward, 9999f, 1); }
                yield return null;
            }
            GameRoot.SpeedMul = 1f; Assert.IsTrue(g.Escaping, "helikopter cagrilmali");
            g.player.Place(new Vector3(-0.5f, 0.05f, 2f), 0f, g.level.halfW, g.level.halfL, true); g.player.pitch = -4f;
            yield return WaitReal(2.6f); yield return Capture("heli_1_gelis.png", pt, null);
            yield return WaitReal(1.6f); yield return Capture("heli_2_fren.png", pt, null);
            Helicopter h = g.level.root.GetComponentInChildren<Helicopter>(); end = Time.realtimeSinceStartup + 40f;
            while (!h.Landed && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsTrue(h.Landed); yield return Capture("heli_3_indi.png", pt, null);
            g.player.Place(new Vector3(0f, 0.05f, 9.6f), 0f, g.level.halfW, g.level.halfL, true); yield return null; yield return null;
            Assert.IsTrue(g.Cutscene, "kapiya varinca binmeli");
            float[] an = { 0.7f, 1.7f, 2.5f, 3.4f, 4.6f, 6.6f, 8.4f, 9.6f, 10.8f }; float t0 = Time.time;
            for (int i = 0; i < an.Length; i++) { while (Time.time - t0 < an[i]) yield return null; yield return Capture("heli_" + (4 + i) + "_kacis.png", pt, null); }
            end = Time.realtimeSinceStartup + 30f; while (g.flow.Current == ScreenId.Game && Time.realtimeSinceStartup < end) yield return null;
            Assert.AreEqual(ScreenId.Win, g.flow.Current);
        }

        /// <summary>OYNA dugmesi: once YUKLENIYOR, sonra oyun; ust uste basmak ikinci yukleme baslatmaz.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator Oyna_Dugmesi_YukleniyorSonraOyun()
        {
            yield return Boot(false, 1f);
            Bul("OYNA").onClick.Invoke(); yield return null; Assert.AreEqual(ScreenId.Oyna, g.flow.Current);
            UnityEngine.UI.Button oyna = Bul("DEVAM ET"); oyna.onClick.Invoke(); oyna.onClick.Invoke();
            yield return Bekle(() => g.flow.Current == ScreenId.Game && !g.Isiniyor, 60f);
            Assert.AreEqual(ScreenId.Game, g.flow.Current); Assert.IsFalse(g.Isiniyor);
        }

        /// <summary>Hareketsiz test oyuncusu beklerken olmesin.</summary>
        IEnumerator Dayan(float sn) { float end = Time.realtimeSinceStartup + sn; while (Time.realtimeSinceStartup < end) { g.player.health.Reset(); yield return null; } }

/// <summary>Acik ekrandaki dugmeler, yerlerine gore suzulur (soldan saga).</summary>
        List<UnityEngine.UI.Button> Dugmeler(System.Func<Vector2, bool> ok) { List<UnityEngine.UI.Button> l = new List<UnityEngine.UI.Button>(); foreach (UnityEngine.UI.Button b in g.ui.panels[g.flow.Current].GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (ok(((RectTransform)b.transform).anchoredPosition)) l.Add(b); return l; }
        UnityEngine.UI.Button Bul(string yazi)
        {
            foreach (UnityEngine.UI.Button b in g.ui.canvas.GetComponentsInChildren<UnityEngine.UI.Button>(false)) { UnityEngine.UI.Text t = b.GetComponentInChildren<UnityEngine.UI.Text>(); if (t != null && DilMetin.HamMetin(t) == yazi) return b; }
            Assert.Fail(yazi + " dugmesi gorunmeli"); return null;
        }

        /// <summary>Kariyer: olmeden birakinca rekor ve rutbe kalir; komutan odul verir; dron ve kart goruntuleri.</summary>
        [UnityTest, Timeout(600000)]
        public IEnumerator A_Kariyer_RekorKaybolmaz_KomutanDronKart()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); g.save.unlocked = 7; ScriptedInput inp = new ScriptedInput(); g.input = inp;
            g.SonsuzOyna(); yield return null; Assert.IsTrue(g.Sonsuz); g.puan.Toplam = 12500; g.PauseGame(); yield return null;
            SaveData k = SaveData.Load(store, 18); Assert.AreEqual(12500, k.rekor[GameConfig.SonsuzNo], "duraklatinca kaydedilir"); Assert.AreEqual(12500, k.kariyer);
            yield return Shot(ScreenId.Pause, "_kariyer"); g.Resume(); g.puan.Toplam = 14000; g.PauseGame(); g.ToMenu(); yield return null;
            k = SaveData.Load(store, 12); Assert.AreEqual(14000, k.rekor[GameConfig.SonsuzNo], "ana menu rekoru silmez"); Assert.AreEqual(14000, k.kariyer, "ayni puan iki kez sayilmaz"); Assert.AreEqual(1, k.Rutbe);
            g.OpenOyna(); yield return Shot(ScreenId.Oyna, "_kariyer"); g.SonsuzOyna(); yield return null;

            GameRoot.SpeedMul = 4f; yield return Bekle(() => { g.player.health.Reset(); if (g.komutan == null) Temizle(); return g.komutan != null; }, 200f); GameRoot.SpeedMul = 1f; Enemy ko = g.komutan; Assert.IsTrue(ko != null, "komutan gelmeli"); Assert.AreEqual(2, g.Akin % KariyerKurali.Boy);
            yield return Bekle(() => { g.player.health.Reset(); return (ko.Center - g.player.EyePos).magnitude < 12f; }, 20f);
            Vector3 v = ko.Center - g.player.EyePos; g.player.yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg + 5f; g.player.pitch = 1f; yield return null; yield return Capture("kariyer_1_komutan.png", pt, null);
            inp.dron = true; yield return Bekle(() => g.dron.Acik, 3f); Assert.IsTrue(g.dron.Acik); yield return Dayan(0.6f); yield return Capture("dron_1.png", pt, null); Assert.Greater(g.cam.transform.position.y, 15f, "kamera tepede");
            yield return Bekle(() => { g.player.health.Reset(); return !g.dron.Acik; }, 12f); Assert.IsFalse(g.dron.Hazir, "sarj olmali"); yield return null; Assert.Less(g.cam.transform.position.y, 4f, "kamera geri iner");
            float h0 = g.player.kosuHasar; int p0 = g.puan.Toplam; for (int i = 0; i < 40 && ko.Alive; i++) ko.TakeHit(ko.Center, -ko.transform.forward, 40f, 900 + i);
            Assert.IsFalse(ko.Alive); Assert.Greater(g.player.kosuHasar, h0, "ilk komutan hasar verir"); Assert.IsTrue(g.puan.Toplam - p0 >= 1500); yield return Dayan(1.2f); yield return Capture("kariyer_2_odul.png", pt, null);

            GameRoot.SpeedMul = 4f; yield return Bekle(() => { g.player.health.Reset(); if (g.boss == null) Temizle(); return g.boss != null; }, 200f); GameRoot.SpeedMul = 1f; Assert.IsTrue(g.boss != null); yield return Capture("kariyer_3_boss.png", pt, null);
            GameRoot.SpeedMul = 4f; yield return Bekle(() => { g.player.health.Reset(); Temizle(); return g.Akin >= 6; }, 300f); GameRoot.SpeedMul = 1f; Assert.AreEqual(1, g.Kademe); Assert.IsTrue(GercekDunya.I.Yagiyor, "normal kademede firtina"); yield return Dayan(1.5f); yield return Capture("kariyer_4_normal.png", pt, null);
            g.PauseGame(); g.KariyerBitir(); yield return null; g.ui.KartlariBitir(); yield return Shot(ScreenId.Lose, "_kariyer"); g.ToMenu(); yield return null;

            g.OpenGelistir(); yield return WaitReal(0.38f); yield return Capture("kart_1_acilis.png", pt, null); g.ui.KartlariBitir(); int b0 = Techizat.Bekleyen(g.save);
            foreach (UnityEngine.UI.Button b in g.ui.panels[ScreenId.Gelistir].GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (b.name == "Dugme ") { b.onClick.Invoke(); break; }
            yield return WaitReal(1.45f); yield return Capture("kart_2_secim.png", pt, null); yield return Bekle(() => Techizat.Bekleyen(g.save) < b0, 6f); Assert.AreEqual(b0 - 1, Techizat.Bekleyen(g.save), "kart bir kez islenir");
            g.Back(); yield return null; g.save.enIyiAkin = 11; g.save.basKademe = 1; g.OpenOyna(); yield return Shot(ScreenId.Oyna, "_kademe"); Bul("BAŞLANGIÇ: NORMAL").onClick.Invoke(); yield return null; Bul("BAŞLANGIÇ: ZOR"); g.SonsuzOyna(); yield return null; Assert.AreEqual(10, g.Akin, "secilen kademeden baslar"); Assert.AreEqual(2, g.Kademe); Assert.Greater(g.player.kosuHasar, 1f, "atlanan komutanlarin odulu verilir"); YerlesimBitti();
        }

        /// <summary>Halatla tirmanan asker: yolda vurulursa denize duser, vurulmazsa guverteye cikip yurur. Acilista kamera tepeden iner.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator A_Tirmanma_VeKusbakisiAcilis()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); GameRoot.AcilisKapali = false; g.save.unlocked = 7; g.Play(6); yield return Bekle(() => !g.Isiniyor, 60f);
            Assert.IsTrue(g.Acilis); yield return WaitReal(0.3f); yield return Capture("acilis_1.png", pt, null); yield return Bekle(() => !g.Acilis, 60f); Assert.IsFalse(g.Acilis); GameRoot.AcilisKapali = true;
            Assert.IsTrue(g.ui.hud.gameObject.activeSelf); Assert.Less(g.cam.transform.position.y, 3f); Assert.Greater(g.player.transform.position.z, -g.level.halfL + 5f, "arkada bosluk");
            Assert.IsTrue(g.level.kenarlar.Count >= 4, "yanlarda tirmanma yeri"); Vector3 ic = g.level.kenarlar[0]; Vector3 d = new Vector3(Mathf.Sign(ic.x), 0f, 0f); Enemy[] e = new Enemy[2];
            for (int i = 0; i < 2; i++) { Vector3 y = g.level.kenarlar[i]; e[i] = Enemy.Create(g, EnemyKind.Asker, g.transform); g.enemies.Add(e[i]); g.director.Alive++; e[i].Spawn(y, g.player.transform.position); e[i].Tirman(y, d); }
            g.player.Place(new Vector3(-ic.x * 0.4f, 0.05f, ic.z), 0f, g.level.halfW, g.level.halfL, true); g.player.yaw = d.x * 90f; g.player.pitch = 6f;
            yield return Bekle(() => e[0].transform.position.y > -0.9f, 8f); Assert.IsTrue(e[0].Tirmaniyor); yield return Capture("tirmanma_1.png", pt, null);
            int d0 = g.bolumDenize; e[1].TakeHit(e[1].Center, d, 5f, 77); yield return Bekle(() => !e[1].Alive, 8f); Assert.IsFalse(e[1].Alive, "tirmanirken vurulan duser"); Assert.Greater(g.bolumDenize, d0);
            yield return Bekle(() => { g.player.health.Reset(); return !e[0].Tirmaniyor; }, 8f); Assert.IsTrue(e[0].Alive && !e[0].Sliding, "guverteye cikar"); Assert.Less(Mathf.Abs(e[0].transform.position.x), g.level.halfW - 0.3f);
        }

        IEnumerator Bekle(System.Func<bool> ok, float sn, System.Action her) { yield return Bekle(() => { her(); return ok(); }, sn); }
        IEnumerator Bekle(System.Func<bool> ok, float sn) { float end = Time.realtimeSinceStartup + sn; while (!ok() && Time.realtimeSinceStartup < end) { if (g != null && g.player != null && g.player.health != null && !g.player.health.Dead) g.player.health.Reset(); yield return null; } }

        void Temizle()
        {
            for (int i = g.enemies.Count - 1; i >= 0; i--) if (i < g.enemies.Count) { Enemy e = g.enemies[i]; e.TakeHit(e.Center, e.transform.forward, 9999f, 1); }
        }

        /// <summary>Ada: nisanci lazeri ve kuleden dususu, varil patlamasi, buyuk dalga, kaptan, iskele. Goruntuler gozle kontrol icin.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator A_Ada_NisanciVarilDalgaKaptanIskele()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); ScriptedInput inp = new ScriptedInput(); g.input = inp;
            g.Play(6); yield return null; Assert.IsTrue(GercekDunya.I.AdaDa, "ada sahnesi acilmali");
            yield return WaitReal(0.6f); yield return Capture("ada_1_varis.png", pt, null);
            foreach (float[] k in new[] { new[] { -38f, -2f }, new[] { 42f, -2f }, new[] { 180f, -3f } })
            { g.player.yaw = k[0]; g.player.pitch = k[1]; yield return null; yield return Capture("ada_2_bakis" + (int)Mathf.Abs(k[0]) + ".png", pt, null); }

            // Varil: ikinci isabette patlar, yanindaki iki dusman savrulur
            Barrel v = null; foreach (Barrel b in g.level.barrels) if (b.patlar) v = b; Assert.IsTrue(v != null);
            Enemy[] ik = new Enemy[2];
            for (int i = 0; i < 2; i++) { ik[i] = Enemy.Create(g, EnemyKind.Kosucu, g.transform); g.enemies.Add(ik[i]); g.director.Alive++; ik[i].Spawn(v.transform.position + new Vector3(i == 0 ? 1.4f : -1.4f, -0.6f, 0.4f), g.player.transform.position); }
            yield return null; Vector3 vp = v.transform.position; g.player.Place(new Vector3(0f, 0.05f, vp.z - 7f), Mathf.Atan2(vp.x, 7f) * Mathf.Rad2Deg, g.level.halfW, g.level.halfL, true);
            v.Vur(); v.Vur(); yield return null; yield return Capture("ada_3_patlama.png", pt, null);
            Assert.IsFalse(v.gameObject.activeSelf); yield return WaitReal(2f); Assert.IsTrue(!ik[0].Alive || ik[0].hp < 5f, "patlama agir hasar verir");

            // Buyuk dalga: oyuncu hic egmeden gemi yatar, dusman kayar
            g.PauseGame(); g.ToMenu(); yield return null; g.Play(6); bool kaydi = false; float enCok = 0f, son = Time.realtimeSinceStartup + 60f; bool resim = false;
            while (Time.realtimeSinceStartup < son && !(kaydi && resim))
            {
                g.player.health.Reset(); enCok = Mathf.Max(enCok, g.world.tilt.Angle); foreach (Enemy e in g.enemies) kaydi |= e.Sliding;
                if (!resim && g.world.dalga.Vuruyor && g.world.tilt.Angle > 9f) { resim = true; yield return Capture("ada_4_dalga.png", pt, null); }
                yield return null;
            }
            Assert.IsTrue(kaydi, "dalga dusmani kaydirmali"); Assert.IsTrue(enCok > 9f && enCok < 13f, "dalga acisi " + enCok); Assert.AreEqual(0, g.egmeSayisi);

            // Nisanci: lazer cizer, yatinca tutunur, tek isabetle denize duser
            g.PauseGame(); g.ToMenu(); yield return null; g.Play(7); Enemy n = null;
            yield return Bekle(() => { foreach (Enemy e in g.enemies) if (e.cfg.yuvada) n = e; return n != null; }, 20f); Assert.IsTrue(n != null, "nisanci dogmali");
            Vector3 yon = n.Center - g.player.EyePos; g.player.yaw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg + 7f; g.player.pitch = -6f;
            yield return WaitReal(1.9f); g.player.health.Reset(); yield return Capture("ada_5_nisanci.png", pt, null);
            float can = g.player.health.Hp; g.player.Place(new Vector3(0f, 0.05f, -4f), g.player.yaw, g.level.halfW, g.level.halfL, true); yield return Bekle(() => { if (g.player.health.Toplam > 20f) return true; for (int i = g.enemies.Count - 1; i >= 0; i--) if (i < g.enemies.Count && !g.enemies[i].cfg.yuvada) g.enemies[i].TakeHit(g.enemies[i].Center, Vector3.forward, 9999f, 1); return false; }, 12f);
            Assert.Greater(g.player.health.Toplam, 20f, "duran oyuncu vurulmali");
            inp.tilt = true; inp.drag = new Vector2(18f, 0f); yield return Bekle(() => n.Tutunuyor, 4f); Assert.IsTrue(n.Tutunuyor); yield return Capture("ada_6_tutunma.png", pt, null);
            int d0 = g.bolumDenize; n.TakeHit(n.Center, Vector3.forward, 1f, 5); yield return Bekle(() => !n.Alive, 8f); Assert.IsFalse(n.Alive, "kuleden dusmeli"); Assert.Greater(g.bolumDenize, d0); inp.tilt = false;

            // Kaptan: tutunur, bes ayak isabetinden sonra egimle denize gider; sonra iskele ve orman
            g.PauseGame(); g.ToMenu(); yield return null; g.Play(11); GameRoot.SpeedMul = 4f;
            yield return Bekle(() => { g.player.health.Reset(); if (g.boss == null) Temizle(); return g.boss != null; }, 200f); GameRoot.SpeedMul = 1f; Enemy kp = g.boss; Assert.IsTrue(kp != null, "kaptan gelmeli");
            yield return Bekle(() => { g.player.health.Reset(); return (kp.transform.position - g.player.transform.position).magnitude < 13f; }, 15f);
            yon = kp.Center - g.player.EyePos; g.player.yaw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg + 5f; g.player.pitch = 1f; yield return null; yield return Capture("ada_7_kaptan.png", pt, null);
            inp.tilt = true; yield return Bekle(() => g.world.tilt.Angle > 15f, 3f); yield return WaitReal(0.4f); Assert.IsFalse(kp.Sliding, "kaptan once tutunur"); inp.tilt = false; yield return WaitReal(0.5f);
            float h0 = kp.hp; for (int i = 0; i < 5; i++) kp.TakeHit(kp.Feet, -kp.transform.forward, 5f, 100 + i);
            Assert.IsTrue(kp.hp < h0 - 80f && kp.footHits == 0, "yari candan once sendeler, birakmaz"); for (int i = 0; i < 60 && kp.hp > kp.hpMax * 0.5f; i++) kp.TakeHit(kp.Center, -kp.transform.forward, 20f, 200 + i);
            Assert.IsTrue(kp.Alive); g.player.health.Reset(); for (int i = 0; i < 5; i++) kp.TakeHit(kp.Feet, -kp.transform.forward, 5f, 300 + i);
            g.world.energy.Reset(); inp.tilt = true; yield return Bekle(() => { g.player.health.Reset(); return !kp.Alive; }, 12f); inp.tilt = false; Assert.IsFalse(kp.Alive, "kaptan denize dusmeli " + kp.transform.position);
            GameRoot.SpeedMul = 4f; yield return Bekle(() => { g.player.health.Reset(); Temizle(); return g.Escaping; }, 120f); GameRoot.SpeedMul = 1f; Assert.IsTrue(g.Escaping);
            g.player.Place(new Vector3(0.6f, 0.05f, 5f), 0f, g.level.halfW, g.level.halfL, true); Iskele sk = g.level.root.GetComponentInChildren<Iskele>(); yield return Bekle(() => sk.Indi, 20f); Assert.IsTrue(sk.Indi); yield return WaitReal(0.3f); yield return Capture("ada_8_iskele.png", pt, null);
            g.player.Place(new Vector3(0f, 0.05f, 15f), 0f, g.level.halfW, g.level.halfL, true); yield return null; yield return null; Assert.IsTrue(g.Cutscene, "iskeleye varinca gecis");
            float t0 = Time.time; float[] an = { 2.4f, 4.6f, 6.4f }; for (int i = 0; i < 3; i++) { while (Time.time - t0 < an[i]) yield return null; yield return Capture("ada_9_orman" + i + ".png", pt, null); }
            yield return Bekle(() => g.flow.Current != ScreenId.Game, 30f); Assert.AreEqual(ScreenId.Win, g.flow.Current); Assert.IsTrue(g.save.YildizAl(11) >= 1);
        }

        /// <summary>Titreyen elde, durbun acikken EG: ekran tek yone yatar, sallanmaz; durbun iner.</summary>
        [UnityTest, Timeout(120000)]
        public IEnumerator Egim_TitrekElde_EkranSallanmaz()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput(); inp.sensor = true; inp.yer = new Vector3(0f, -0.8f, -0.6f); g.input = inp; g.Play(1);
            yield return WaitReal(1.5f);
            System.Random r = new System.Random(3); inp.aim = true; yield return WaitReal(0.4f); Assert.Less(g.cam.fieldOfView, 35f, "durbun acik");
            inp.tilt = true; float once = 0f, d0 = 0f; int ters = 0; float end = Time.realtimeSinceStartup + 2.5f;
            while (Time.realtimeSinceStartup < end)
            {
                float a = (3f + (float)(r.NextDouble() * 6.0 - 3.0)) * Mathf.Deg2Rad;   // 0-6 derece arasi titreyen telefon
                inp.yer = new Vector3(0.8f * Mathf.Sin(a), -0.8f * Mathf.Cos(a), -0.6f + (float)(r.NextDouble() * 0.06 - 0.03));
                yield return null;
                float x = g.world.tilt.Current.x, d = x - once; once = x;
                if (Mathf.Abs(d) > 0.3f) { if (d * d0 < 0f) ters++; d0 = d; }
            }
            Assert.IsTrue(ters <= 1, "ekran " + ters + " kez yon degistirdi"); Assert.Greater(g.world.tilt.Angle, 9f);
            Assert.Less(g.cam.fieldOfView, 40f, "yatarken durbun acik kalir, yalniz nisan salinir");
        }

        /// <summary>Sandiga dayanan dusman takilip kalmaz; kenardan sarkan geri cekilmez.</summary>
        [UnityTest, Timeout(180000)]
        public IEnumerator Egim_SandikVeKenar_DusmanGeriGelmez()
        {
            foreach (EnemyKind k in new[] { EnemyKind.Asker, EnemyKind.Kalkanli })
            {
                yield return Boot(false, 1f);
                ScriptedInput inp = new ScriptedInput(); g.input = inp; g.Play(2); yield return null;
                Enemy e = Enemy.Create(g, k, g.transform); g.enemies.Add(e); g.director.Alive++;
                e.Spawn(new Vector3(1.7f, 0f, 8.6f), g.player.transform.position); yield return null;   // sandik (2.9, 8.6) hemen saginda
                inp.tilt = true; inp.drag = new Vector2(18f, 0f);
                float end = Time.realtimeSinceStartup + 7f;
                while (e.Alive && Time.realtimeSinceStartup < end) yield return null;
                Assert.IsFalse(e.Alive, k + " sandiga takilip kaldi: " + e.transform.position);
                inp.tilt = false; yield return null;

                e = Enemy.Create(g, k, g.transform); g.enemies.Add(e); g.director.Alive++;
                e.Spawn(new Vector3(4.6f, 0f, -2f), g.player.transform.position); yield return null;
                g.world.energy.Reset(); inp.tilt = true; end = Time.realtimeSinceStartup + 3f;
                while (e.Alive && e.transform.position.x < 5.4f && Time.realtimeSinceStartup < end) yield return null;
                inp.tilt = false; end = Time.realtimeSinceStartup + 6f;   // tam kenarda egim biter
                while (e.Alive && Time.realtimeSinceStartup < end) yield return null;
                Assert.IsFalse(e.Alive, k + " kenardan geri geldi: " + e.transform.position);
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Egim_TelefonDuzkenDeBasinca_PlatformYatar()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput(); g.input = inp; g.Play(0);
            yield return FirstEnemy(); Enemy e = g.enemies[0];
            inp.tilt = true;   // surukleme yok, telefon yatmiyor
            yield return WaitReal(0.8f);
            Assert.Greater(g.world.tilt.Angle, 10f, "bos basis enerji yakmamali, platform yatmali");
            Assert.IsTrue(e.Sliding || !e.Alive, "dusman kaymali");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Egim_BitinceDusmanNavMesheDoner()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput();
            g.input = inp;
            g.Play(0);
            yield return FirstEnemy();
            Enemy e = g.enemies[0];
            inp.tilt = true; inp.drag = new Vector2(0f, -18f);   // guverte boyunca: dusmez
            yield return WaitReal(0.9f);
            Assert.IsTrue(e.Sliding, "kayma baslamali");
            inp.tilt = false;
            float end = Time.realtimeSinceStartup + 5f;
            while (e.Alive && e.Sliding && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsTrue(e.Alive, "guvertede kaldi, olmemeli");
            Assert.IsFalse(e.Sliding, "egim bitince NavMesh'e donmeli");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Enerji_4SaniyedeBiter_EgimKendiligindenBiter()
        {
            yield return Boot(false, 1f);
            ScriptedInput inp = new ScriptedInput();
            g.input = inp;
            g.Play(0);
            yield return null;
            inp.tilt = true; inp.drag = new Vector2(0f, 18f);
            yield return WaitReal(3.5f);
            Assert.IsTrue(g.world.tilt.Active);
            yield return WaitReal(1.2f);
            Assert.IsFalse(g.world.tilt.Active, "4 sn sonra enerji biter");
            Assert.Less(g.world.tilt.Angle, 1f);
        }

        // ---------- Gecisler, duraklatma, kayit ----------

        [UnityTest, Timeout(120000)]
        public IEnumerator Gecisler_Duraklatma_Kayit()
        {
            yield return Boot(false, 1f);
            Assert.AreEqual(ScreenId.MainMenu, g.flow.Current);
            g.OpenLevelSelect(); yield return null;
            Assert.AreEqual(ScreenId.LevelSelect, g.flow.Current);
            g.Play(0); yield return null;
            Assert.AreEqual(ScreenId.Game, g.flow.Current);
            Assert.Greater(Time.timeScale, 0f);

            g.SendMessage("OnApplicationPause", true);        // arama gelince
            yield return null;
            Assert.AreEqual(ScreenId.Pause, g.flow.Current);
            Assert.AreEqual(0f, Time.timeScale, 1e-4f);
            g.OpenSettings(); yield return null;
            Assert.AreEqual(ScreenId.Settings, g.flow.Current);
            g.Back(); yield return null;
            Assert.AreEqual(ScreenId.Pause, g.flow.Current);
            g.Resume(); yield return null;
            Assert.AreEqual(ScreenId.Game, g.flow.Current);

            g.player.Damage(1000f); yield return null; yield return null;
            Assert.AreEqual(ScreenId.Lose, g.flow.Current);
            g.Restart(); yield return null;                   // olunce bolum bastan
            Assert.AreEqual(ScreenId.Game, g.flow.Current);
            Assert.AreEqual(100f, g.player.health.Hp, 0.01f);
            Assert.AreEqual(0, g.director.Killed);

            g.ForceWin(); yield return null;
            Assert.AreEqual(ScreenId.Win, g.flow.Current);
            Assert.AreEqual(2, SaveData.Load(store, g.cfg.levels.Length).unlocked, "ilerleme saklanmali");
            g.NextLevel(); yield return null;
            Assert.AreEqual(ScreenId.Gelistir, g.flow.Current, "odul once secilir"); g.KartSec(1); yield return null; Assert.AreEqual(ScreenId.Win, g.flow.Current); Assert.AreEqual(0, Techizat.Bekleyen(g.save));
            g.NextLevel(); yield return null;
            Assert.AreEqual(ScreenId.Game, g.flow.Current);
            Assert.AreEqual(1, g.levelIndex);
            g.PauseGame(); g.ToMenu(); yield return null;
            Assert.AreEqual(ScreenId.MainMenu, g.flow.Current);
            Assert.AreEqual(0, g.enemies.Count);
        }

        // ---------- Ekranlar: tasma, ust uste binme, 44 pt, goruntu ----------

        [UnityTest, Timeout(120000)]
        public IEnumerator A_Ekranlar_TasmaVeUstUsteBinmeYok_GoruntuAlinir()
        {
            yield return Boot(false, 1f);
            yield return Shot(ScreenId.MainMenu);
            g.OpenOyna(); yield return Shot(ScreenId.Oyna); g.OpenLevelSelect(); yield return Shot(ScreenId.LevelSelect);
            g.ToMenu(); g.OpenSettings(); yield return Shot(ScreenId.Settings);
            g.Back(); g.Play(3); yield return Shot(ScreenId.Game);
            g.PauseGame(); yield return Shot(ScreenId.Pause);
            g.Resume(); g.ForceWin(); yield return null; g.ui.KartlariBitir(); yield return Shot(ScreenId.Win);
            g.Restart(); g.ForceLose(); yield return Shot(ScreenId.Lose); g.ToMenu(); g.save.unlocked = 7; g.OpenGelistir(); yield return null; g.ui.KartlariBitir(); yield return Shot(ScreenId.Gelistir); g.Back(); yield return Shot(ScreenId.MainMenu, "_ileri"); YerlesimBitti();
        }

        // Hedef olculer: iPhone 12, iPhone SE, uzun Android (pt; goruntu 2 kat)
        static readonly Vector2[] Sizes = { new Vector2(844f, 390f), new Vector2(667f, 375f), new Vector2(915f, 412f) };

/// <summary>0.8.0 ekranlari: gorev, cephanelik, magaza, profil, yas, dugme duzeni, soru ve guncelleme.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator B_YeniEkranlar_AkisVeGoruntu()
        {
            SahteReklam rk = new SahteReklam(); SahteBildirim bl = new SahteBildirim(); Reklam.P = rk; Magaza.P = new SahteMagaza(); Bildirim.P = bl; yield return Boot(false, 1f); Vector2 pt = Sizes[0]; Envanter e = g.save.env; int cp0 = e.cp;
            g.flow.Go(ScreenId.Yas); yield return Shot(ScreenId.Yas); Bul("-10").onClick.Invoke(); Bul("-10").onClick.Invoke(); Bul("DEVAM").onClick.Invoke(); yield return null; Assert.AreEqual(ScreenId.MainMenu, g.flow.Current); Assert.AreEqual(YasGrubu.Yetiskin, rk.yas);
            GorevTanim t = Gorevler.Gunluk[g.save.iler.gunNo[0]]; g.save.iler.Ekle(t.tur, t.hedef); g.OpenGorev(); yield return Shot(ScreenId.Gorev); Bul("AL " + t.cp + " CP").onClick.Invoke(); Assert.AreEqual(cp0 + t.cp, e.cp, "gorev odulu bir kez"); Bul("BİR GÖREVİ DEĞİŞTİR (REKLAM)").onClick.Invoke(); Assert.IsTrue(g.save.iler.degisti); Bul("BAŞARILAR").onClick.Invoke(); yield return Shot(ScreenId.Gorev, "_basari"); g.ToMenu();
            e.cp = 20000; g.save.unlocked = 12; g.OpenCephanelik(); for (int i = 0; i < 12; i++) { g.ui.SilahaBak(i); yield return null; yield return Capture("cep_silah_" + i + ".png", pt, () => CheckLayout(ScreenId.Cephanelik)); }
            g.ui.SilahaBak(4); yield return Shot(ScreenId.Cephanelik); Bul("2.500 CP").onClick.Invoke(); Assert.IsTrue(e.silah[4]); Assert.AreEqual(4, e.secili[2], "alinan silah ele gelir");
            for (int q = 0; q < 5; q++)
            {
                List<UnityEngine.UI.Button> l = Dugmeler(p => Mathf.Abs(p.y + 104f) < 1f && p.x > -200f); if (!l[q].interactable) continue; l[q].onClick.Invoke(); yield return null; l = Dugmeler(p => p.x == 222f && p.y > -150f); l[q % l.Count].onClick.Invoke(); yield return null; yield return Capture("cep_ek_" + q + ".png", pt, () => CheckLayout(ScreenId.Cephanelik));
                Dugmeler(p => p.x == 222f && p.y < -150f)[0].onClick.Invoke(); yield return null; l = Dugmeler(p => Mathf.Abs(p.y + 104f) < 1f && p.x > -200f); l[q].onClick.Invoke(); yield return null;
            }
            int tk = 0; for (int i = 0; i < 5; i++) if (e.Takili(4, (EklentiTur)i) >= 0) tk++; Assert.Greater(tk, 2, "eklentiler takilmali"); yield return Capture("cep_tam.png", pt, null);
            Bul("GİYİM").onClick.Invoke(); foreach (string gy in new[] { "KAMUFLAJ", "KASK", "YELEK", "ELDİVEN", "KAPLAMA" })
            {
                Bul(gy).onClick.Invoke(); yield return null; List<UnityEngine.UI.Button> l = new List<UnityEngine.UI.Button>(); foreach (UnityEngine.UI.Button b in g.ui.panels[ScreenId.Cephanelik].GetComponentsInChildren<UnityEngine.UI.Button>(false)) if (((RectTransform)b.transform).anchoredPosition.x == 222f && ((RectTransform)b.transform).anchoredPosition.y > -150f) l.Add(b);
                for (int i = 1; i < l.Count; i++) { l[i].onClick.Invoke(); yield return WaitReal(0.15f); yield return Capture("cep_giysi_" + gy + "_" + i + ".png", pt, () => CheckLayout(ScreenId.Cephanelik)); }
            }
            Bul("MAĞAZA").onClick.Invoke(); yield return Shot(ScreenId.Cephanelik, "_magaza"); g.gelir.SatinAl("silah_firtina", null); Assert.IsTrue(e.silah[9]); g.gelir.Alindi("cp_1000", "ayni"); int c1 = e.cp; g.gelir.Alindi("cp_1000", "ayni"); Assert.AreEqual(c1, e.cp, "ayni islem iki kez verilmez"); g.gelir.SatinAl("set_komando", null); g.ToMenu();
            g.save.isim = "YAĞMUR"; g.save.kariyer = 90000; g.OpenProfil(); yield return WaitReal(0.3f); yield return Shot(ScreenId.Profil); g.ToMenu(); yield return Shot(ScreenId.MainMenu, "_yeni"); g.OpenSettings(); g.OpenDugmeler(); yield return Shot(ScreenId.Dugmeler); g.ui.DugmeTasi(5, new Vector2(-40f, 30f)); yield return Capture("dugme_tasi.png", pt, null); Bul("KAYDET").onClick.Invoke(); Assert.IsTrue(g.save.dugmeler.Length > 0); g.Back(); Assert.AreEqual(ScreenId.MainMenu, g.flow.Current);
            g.Play(4); yield return null; int tr = g.save.Rutbe; g.puan.Toplam = 60000; g.ForceWin(); yield return null; g.ui.KartlariBitir(); yield return Capture("kazan_terfi.png", pt, null); int k = e.cp, bc = g.bolumCp; Assert.Greater(bc, 0); g.CpKatla(); Assert.AreEqual(k + bc, e.cp); int od = rk.odullu; g.CpKatla(); Assert.AreEqual(od, rk.odullu, "x2 bir kez");
            Bul("ÖDÜLÜNÜ SEÇ").onClick.Invoke(); yield return null; if (g.ui.SoruAcik) { yield return Capture("soru_telsiz.png", pt, null); g.ui.SoruCevap(true); yield return null; Assert.IsTrue(g.save.bildirim); Assert.Greater(bl.mesaj, 0); Assert.IsTrue(bl.mesaj <= 12); }
            if (g.flow.Current == ScreenId.Gelistir) g.Back(); g.ToMenu(); g.Play(3); yield return null; Assert.AreEqual(3, g.levelIndex); g.ForceLose(); yield return null; yield return Capture("kaybet_reklam.png", pt, null); Assert.IsTrue(g.CanlanVar); g.Canlan(); yield return null; Assert.AreEqual(ScreenId.Game, g.flow.Current); Assert.IsFalse(g.player.health.Dead); g.ForceLose(); Assert.IsFalse(g.CanlanVar, "bolumde bir kez"); g.ToMenu();
            Gelir.SurumZorla = "0.7.0"; g.gelir.UzakGeldi(new Dictionary<string, string> { { "min_supported_version", "0.8.0" } }); yield return Capture("guncelleme.png", pt, null); Assert.IsTrue(g.gelir.GuncellemeSart); Gelir.SurumZorla = "0.8.0"; g.ui.Guncelle(); Assert.IsFalse(g.gelir.GuncellemeSart); YerlesimBitti();
        }

        /// <summary>Ozel oyun: her moddan alti bolum, uc tur. Hicbiri takilmaz; kazanma orani yazilir.</summary>
        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_OzelOyun_HicbirBolumTakilmaz()
        {
            yield return Boot(true, 4f); g.cam.enabled = false; StringBuilder sb = new StringBuilder("mod;bolum;gorev;tur;sonuc;sure;indirilen;denize;hasar\n");
            for (int m = 0; m < OzelKurali.Adet; m++) foreach (int n in new[] { 1, 2, 3, 5, 7, 14, 25, 42 }) for (int r = 0; r < 2; r++)
                    {
                        g.Play(OzelKurali.No(m, n)); Assert.AreEqual(ScreenId.Game, g.flow.Current); float t0 = Time.realtimeSinceStartup; int f0 = g.fellCount;
                        while (g.flow.Current == ScreenId.Game) { if (g.levelTime > 600f || Time.realtimeSinceStartup - t0 > 300f) Assert.Fail("Takildi: " + OzelKurali.Ad[m] + " " + n + " " + g.HedefYazi()); yield return null; }
                        sb.Append(OzelKurali.Ad[m] + ";" + n + ";" + OzelKurali.HedefAd(g.level.cfg) + ";" + (r + 1) + ";" + g.flow.Current + ";" + Mathf.RoundToInt(g.levelTime) + ";" + g.director.Killed + ";" + (g.fellCount - f0) + ";" + Mathf.RoundToInt(g.player.health.Toplam) + "\n"); g.ToMenu(); yield return null;
                    }
            File.WriteAllText(Path.Combine(OutDir, "ozel_oyun_bot.csv"), sb.ToString()); Assert.AreEqual(1, g.save.unlocked, "ozel oyun hikayeyi ilerletmez");
        }

        /// <summary>Ozel oyun ekrani, dort modun kurali ve goruntusu, sonuc ekrani, kayit.</summary>
        [UnityTest, Timeout(1200000)]
        public IEnumerator B_OzelOyun_ModlarVeEkran()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); ScriptedInput inp = new ScriptedInput(); g.input = inp; g.OpenOyna(); yield return Shot(ScreenId.Oyna, "_kapali"); g.OpenOzel(); yield return Shot(ScreenId.Ozel, "_kilitli"); g.OzelOyna(0, 1); Assert.AreEqual(ScreenId.Ozel, g.flow.Current, "kilitli mod acilmaz"); g.OpenOyna();
            g.save.unlocked = 8; g.ui.Yenile(); yield return Shot(ScreenId.Oyna, "_ozel"); Bul("ÖZEL OYUN").onClick.Invoke(); yield return null; Assert.AreEqual(ScreenId.Ozel, g.flow.Current); yield return Shot(ScreenId.Ozel); g.OzelOyna(0, 2); Assert.AreEqual(ScreenId.Ozel, g.flow.Current, "sirasi gelmeyen bolum acilmaz");

            // Isyan: Kaptan yatirir, tutunmayan kayar, tutunan kaymaz, dumen alinir
            g.OzelOyna(0, 1); yield return null; Assert.IsNotNull(g.ozel); OzelMotor o = g.ozel; g.player.Place(new Vector3(0f, 0.05f, -9f), 0f, g.level.halfW, g.level.halfL, true); yield return Dayan(1.2f); yield return Capture("ozel_isyan_1.png", pt, null);
            yield return Bekle(() => o.isyan.Uyariyor, 20f); yield return Dayan(0.5f); yield return Capture("ozel_isyan_2_siren.png", pt, null); inp.tilt = true; float x0 = g.player.transform.position.x; yield return Bekle(() => o.isyan.Yatiyor, 4f); yield return Dayan(0.9f); Assert.IsTrue(o.Tutunuyor); Assert.AreEqual(x0, g.player.transform.position.x, 0.05f, "tutunan kaymaz"); Assert.IsFalse(g.world.tilt.Active, "EG gemiyi yatirmaz"); yield return Capture("ozel_isyan_3_tutun.png", pt, null);
            inp.tilt = false; yield return Bekle(() => !o.isyan.Yatiyor, 6f); x0 = g.player.transform.position.x; yield return Bekle(() => o.isyan.Yatiyor, 20f); yield return Dayan(1.2f); Assert.Greater(Mathf.Abs(g.player.transform.position.x - x0), 0.8f, "tutunmayan kayar"); yield return Capture("ozel_isyan_4_kay.png", pt, null);
            yield return Bekle(() => !o.isyan.Yatiyor, 6f); Vector3 dy = o.dumenYer; g.player.Place(dy + new Vector3(0f, 0.05f, -1.6f), 0f, g.level.halfW, g.level.halfL, true); g.player.pitch = 20f; yield return Dayan(0.8f); yield return Capture("ozel_isyan_5_dumen.png", pt, null); for (int i = 0; i < 12 && o.isyan.Sende <= 0f; i++) { g.player.transform.position = dy + new Vector3(0f, 0.05f, -1.6f); yield return Dayan(0.5f); } Assert.Greater(o.isyan.Sende, 0f, "dumen alinir"); g.player.pitch = 0f; inp.tilt = true; inp.drag = new Vector2(16f, 0f); yield return Dayan(0.8f); Assert.IsTrue(g.world.tilt.Active, "dumen sendeyken EG calisir"); yield return Capture("ozel_isyan_6_sende.png", pt, null); inp.tilt = false; inp.drag = Vector2.zero;
            g.ForceWin(); yield return null; g.ui.KartlariBitir(); yield return Capture("ozel_kazan.png", pt, () => CheckLayout(ScreenId.Win)); Assert.AreEqual(1, g.save.ozel[0]); Assert.AreEqual(8, g.save.unlocked); int cp = g.save.env.cp; Bul("BÖLÜM 2").onClick.Invoke(); yield return null; if (g.ui.SoruAcik) { g.ui.SoruCevap(false); yield return null; } Assert.AreEqual(2, g.OzelNo); g.ForceLose(); yield return null; yield return Capture("ozel_kaybet.png", pt, () => CheckLayout(ScreenId.Lose)); Bul("ÖZEL OYUN").onClick.Invoke(); yield return null; Assert.AreEqual(ScreenId.Ozel, g.flow.Current); yield return Shot(ScreenId.Ozel, "_ilerledi"); Assert.IsNull(g.ozel);

            // Tek mermi: vuran mermisini geri alir, iskalayan doldurur
            g.OzelOyna(1, 1); yield return null; yield return Bekle(() => g.enemies.Count >= 2 && Yakin() < 15f, 30f); Assert.AreEqual(1, g.player.Weapon.cfg.magazine); Assert.IsFalse(g.player.hasShotgun); Enemy h = EnYakin(); Face(h); yield return null; yield return Capture("ozel_tek_1.png", pt, null); int k0 = g.director.Killed; float ts = Time.realtimeSinceStartup + 25f; int atis = 0; for (; Time.realtimeSinceStartup < ts && g.director.Killed == k0;)
            {
                g.player.health.Reset(); Enemy z = null; foreach (Enemy q in g.enemies) if (q.Alive && !Physics.Linecast(g.player.EyePos, q.Center, Layers.LevelMask) && (z == null || (q.Center - g.player.EyePos).sqrMagnitude < (z.Center - g.player.EyePos).sqrMagnitude)) z = q;   // siper ya da sandik arkasindakine atip iskalama
                if (z != null) { Nisanla(z); if (g.player.Weapon.Ammo > 0) atis++; } inp.fire = z != null; yield return null; yield return null;
            }
            inp.fire = false; Assert.Greater(g.director.Killed, k0, "tek mermi oldurur, atis " + atis); Assert.AreEqual(1, g.player.Weapon.Ammo, "mermi geri gelir"); yield return Capture("ozel_tek_2.png", pt, null);
            g.player.pitch = -60f; yield return null; inp.fire = true; yield return null; yield return null; inp.fire = false; yield return null; Assert.AreEqual(0, g.player.Weapon.Ammo); Assert.IsTrue(g.player.Weapon.Reloading, "iskalayan doldurur"); g.PauseGame(); g.OzeleDon();

            // Merdiven: uc dusmanda silah degisir, agir hasarda duser
            g.OzelOyna(2, 1); yield return null; int s0 = g.player.SilahNo; yield return Bekle(() => g.enemies.Count >= 2, 30f); yield return Capture("ozel_merdiven_1.png", pt, null); for (int i = 0; i < 3; i++) { yield return Bekle(() => g.enemies.Count >= 1, 20f); Enemy z = EnYakin(); z.TakeHit(z.Center, Vector3.forward, 999f, 90000 + i, 1f); yield return null; } Assert.AreEqual(1, g.ozel.merdiven.Basamak); Assert.AreNotEqual(s0, g.player.SilahNo); yield return Dayan(0.6f); yield return Capture("ozel_merdiven_2.png", pt, null); g.player.Damage(46f); Assert.AreEqual(0, g.ozel.merdiven.Basamak); Assert.AreEqual(s0, g.player.SilahNo); g.PauseGame(); g.OzeleDon();

            // Karartma: durbun isi gosterir, pili biter
            g.OzelOyna(3, 1); yield return null; yield return Bekle(() => g.enemies.Count >= 3 && Yakin() < 17f, 30f); Face(EnYakin()); yield return Dayan(0.2f); yield return Capture("ozel_karartma_1.png", pt, null); Assert.Greater(GercekDunya.I.Karanlik, 0.8f); inp.aim = true; yield return Dayan(0.6f); if (EnYakin() != null) Face(EnYakin()); yield return null; yield return Capture("ozel_karartma_2_isi.png", pt, null); Assert.Greater(Shader.GetGlobalVector("_AlTermal").x, 0.9f); Assert.Less(g.ozel.pil.Deger, 0.97f); yield return Bekle(() => g.ozel.pil.Bos, 20f); yield return Dayan(0.4f); Assert.Less(Shader.GetGlobalVector("_AlTermal").x, 0.1f); yield return Capture("ozel_karartma_3_pil.png", pt, null); g.PauseGame(); g.OzeleDon(); Assert.AreEqual(0f, Shader.GetGlobalVector("_AlTermal").x);
            YerlesimBitti();
        }
        /// <summary>Batan gemi, fitil, borda: kural ve goruntu.</summary>
        [UnityTest, Timeout(1200000)]
        public IEnumerator B_OzelOyun_BatanFitilBorda()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); ScriptedInput inp = new ScriptedInput(); g.input = inp; g.save.unlocked = 12; g.OpenOyna(); g.OpenOzel(); for (int m = 0; m < 8; m++) { g.ui.ModSec(m); yield return null; if (m == 0 || m > 3) yield return Shot(ScreenId.Ozel, "_mod" + m); }

            // Batan: su ilerler, sudaki oyuncu hasar alir, pompa suyu ceker
            g.OzelOyna((int)OzelMod.Batan, 1); yield return null; OzelMotor o = g.ozel; Assert.IsNotNull(o.batan); float su0 = o.batan.Su; yield return Dayan(1.5f); Assert.Greater(o.batan.Su, su0, "su ilerler"); yield return Capture("ozel_batan_1.png", pt, null); o.batan.Su = -6f; yield return Dayan(1.6f); g.player.Place(new Vector3(0f, 0.05f, -2f), 180f, g.level.halfW, g.level.halfL, true); g.player.pitch = 8f; yield return Dayan(0.4f); yield return Capture("ozel_batan_2_su.png", pt, null);
            g.player.Place(new Vector3(2f, 0.05f, -11.5f), 0f, g.level.halfW, g.level.halfL, true); Assert.Less(g.world.HeightAboveSea(g.player.transform.position), -0.2f, "arka taraf suda"); float t0 = g.player.health.Toplam, so = Time.realtimeSinceStartup; while (g.player.health.Toplam <= t0 && Time.realtimeSinceStartup - so < 15f) yield return null; Assert.Greater(g.player.health.Toplam, t0, "suda hasar"); Assert.Less(o.SuHiz, 0.9f); yield return Capture("ozel_batan_3_icinde.png", pt, null);
            Vector3 py = o.pompa[1]; g.player.Place(py + new Vector3(0f, 0.05f, -1.6f), 0f, g.level.halfW, g.level.halfL, true); g.player.pitch = 14f; yield return Dayan(0.7f); yield return Capture("ozel_batan_4_pompa.png", pt, null); su0 = o.batan.Su; for (int i = 0; i < 16 && o.batan.PompaAcik(1); i++) { g.player.transform.position = py + new Vector3(0f, 0.05f, -1.6f); yield return Dayan(0.4f); } Assert.IsFalse(o.batan.PompaAcik(1), "pompa calisir"); yield return Dayan(1.5f); Assert.Less(o.batan.Su, su0, "su cekilir"); g.PauseGame(); g.OzeleDon(); Assert.AreEqual(0f, g.world.zorlaZ);

            // Fitil: yaninda durunca soner; suresi bitince gemi hasar alir; ucuncude kaybedilir
            g.OzelOyna((int)OzelMod.Fitil, 1); yield return null; o = g.ozel; yield return Bekle(() => FitilVar() != null, 25f); Barrel b = FitilVar(); Assert.IsNotNull(b); yield return Dayan(2.2f); g.player.Place(b.transform.position + new Vector3(0f, 0f, -3.4f), 0f, g.level.halfW, g.level.halfL, true); g.player.pitch = 8f; yield return Dayan(0.3f); yield return Capture("ozel_fitil_1.png", pt, null); int sn = o.sonen; for (int i = 0; i < 16 && o.sonen == sn; i++) { g.player.transform.position = new Vector3(b.transform.position.x, 0.05f, b.transform.position.z - 1.4f); yield return Dayan(0.35f); if (i == 1) yield return Capture("ozel_fitil_2_sondur.png", pt, null); } Assert.AreEqual(sn + 1, o.sonen, "fitil soner"); Assert.IsFalse(b.gorev);
            for (int k = 0; k < 3; k++) { yield return Bekle(() => FitilVar() != null, 25f); Barrel q = FitilVar(); if (q == null) break; q.sayac = 0.05f; if (k == 0) { yield return Dayan(0.15f); yield return Capture("ozel_fitil_3_patla.png", pt, null); } yield return Bekle(() => g.flow.Current != ScreenId.Game || !q.gameObject.activeSelf, 6f); yield return null; } Assert.AreEqual(ScreenId.Lose, g.flow.Current, "uc patlamada gemi kaybedilir"); yield return Capture("ozel_fitil_4_kayip.png", pt, () => CheckLayout(ScreenId.Lose)); g.OzeleDon();

            // Borda: bot yanasir, asker cikarir, yakiti vurulunca batar
            g.OzelOyna((int)OzelMod.Borda, 1); yield return null; o = g.ozel; yield return Bekle(() => o.borda.hal == BordaModel.Hal.Yanasiyor && o.borda.Yakin > 0.6f, 25f); g.player.Place(new Vector3(-o.borda.Yan * 2.5f, 0.05f, BotGemi.YanZ(o.borda.Yan) - 5f), o.borda.Yan * 60f, g.level.halfW, g.level.halfL, true); BotaBak(o); yield return Dayan(0.2f); yield return Capture("ozel_borda_1.png", pt, null); yield return Bekle(() => o.borda.hal == BordaModel.Hal.Bordada && o.borda.Adam > 0, 20f); Assert.Greater(o.borda.Adam, 0, "bottan asker cikar"); BotaBak(o); yield return Dayan(1.2f); BotaBak(o); yield return null; yield return Capture("ozel_borda_2.png", pt, null); g.player.pitch -= 12f; g.player.yaw += 30f; yield return Dayan(0.1f); yield return Capture("ozel_borda_3.png", pt, null);
            float can = o.borda.Can; g.player.Place(new Vector3(-o.borda.Yan * 1f, 0.05f, BotGemi.YanZ(o.borda.Yan) - 3f), 0f, g.level.halfW, g.level.halfL, true); for (int i = 0; i < 90 && o.borda.Can >= can; i++) { BotaBak(o); inp.fire = true; yield return null; } inp.fire = false; Assert.Less(o.borda.Can, can, "mermi bota isler"); o.BotHasar(9999f); Assert.AreEqual(1, o.borda.Batan); yield return Dayan(0.9f); BotaBak(o); yield return null; yield return Capture("ozel_borda_4_batan.png", pt, null); yield return null; yield return Bekle(() => g.flow.Current == ScreenId.Win, 10f); Assert.AreEqual(ScreenId.Win, g.flow.Current, "bir bot hedefi tamam"); YerlesimBitti();
        }
        Barrel FitilVar() { foreach (Barrel b in g.level.barrels) if (b.gorev && b.gameObject.activeSelf) return b; return null; }
        void BotaBak(OzelMotor o) { Vector3 d = Quaternion.Inverse(g.world.Rotation) * (o.BotYakit - g.player.EyePos); g.player.yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; g.player.pitch = -Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg; }
        /// <summary>KUZEY: buz tutmus guverte. Dusman erken kayar; egen oyuncu da kayar, comelince tutunur.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator A_Kuzey_BuzdaKayma()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); g.save.unlocked = 12; g.save.ozel[1] = 20; ScriptedInput inp = new ScriptedInput(); g.input = inp; g.OpenOyna(); g.OpenOzel(); g.OzelOyna(1, 6); yield return null; yield return null; Assert.IsTrue(g.Buzda); Assert.IsTrue(GercekDunya.I.Buzda); Assert.Greater(g.level.nests.Count, 1);
            yield return Dayan(1.2f); g.ui.hud.gameObject.SetActive(false); foreach (float[] k in new[] { new[] { 0f, 2f }, new[] { 70f, 3f }, new[] { 180f, -4f }, new[] { -75f, 3f }, new[] { 0f, -28f } }) { g.player.yaw = k[0]; g.player.pitch = k[1]; yield return null; yield return Capture("kuzey_" + (int)Mathf.Abs(k[0]) + (k[1] < -9f ? "_gok" : "") + ".png", pt, null); }
            yield return Bekle(() => g.enemies.Count >= 3 && Yakin() < 13f, 30f); Face(EnYakin()); yield return null; yield return Capture("kuzey_dusman.png", pt, null); g.ui.hud.gameObject.SetActive(true);
            g.player.Place(new Vector3(-1f, 0.05f, 1f), 0f, g.level.halfW, g.level.halfL, true); g.player.pitch = 0f; yield return Dayan(0.2f); float x0 = g.player.transform.position.x; inp.tilt = true; inp.drag = new Vector2(18f, 0f); yield return Bekle(() => g.world.tilt.Angle > 14f, 4f); yield return Dayan(1.2f); Assert.Greater(Mathf.Abs(g.player.transform.position.x - x0), 0.5f, "buzda ayakta duran kayar"); yield return Capture("kuzey_egim.png", pt, null); inp.tilt = false; yield return Bekle(() => g.world.energy.Value > 0.9f && !g.world.tilt.Active, 14f);
            g.player.Place(new Vector3(-1f, 0.05f, 1f), 0f, g.level.halfW, g.level.halfL, true); inp.crouch = true; yield return Dayan(0.6f); x0 = g.player.transform.position.x; inp.tilt = true; yield return Bekle(() => g.world.tilt.Angle > 14f, 4f); yield return Dayan(0.8f); Assert.AreEqual(x0, g.player.transform.position.x, 0.08f, "comelen kaymaz"); inp.tilt = false; inp.crouch = false; g.PauseGame(); g.OzeleDon(); yield return Shot(ScreenId.Ozel, "_kuzey");
            g.OzelOyna((int)OzelMod.Karartma, 6); if (g.flow.Current != ScreenId.Game) { g.save.ozel[3] = 9; g.OzelOyna((int)OzelMod.Karartma, 6); } yield return Dayan(1.5f); yield return Capture("kuzey_karartma.png", pt, null);
        }
/// <summary>0.9.3 KUZEY hikayesi: bolum secimi, zipkin, tipi, Amiral, final; bolum fotograflari.</summary>
        [UnityTest, Timeout(1200000)]
        public IEnumerator A_KuzeyHikaye()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); g.save.unlocked = 18; for (int i = 0; i < 17; i++) g.save.YildizVer(i, 1 + i % 3); ScriptedInput inp = new ScriptedInput(); g.input = inp; g.OpenOyna(); yield return Shot(ScreenId.Oyna, "_kuzey"); g.OpenLevelSelect(); yield return null; for (int k = 2; k >= 0; k--) { g.ui.KisimSec(k); yield return null; yield return Shot(ScreenId.LevelSelect, "_" + k); }
            for (int b = 12; b < 18; b++)
            {
                if (g.flow.Current == ScreenId.Game) g.PauseGame(); g.ToMenu(); g.Play(b); yield return null; yield return null; Assert.AreEqual(b, g.levelIndex); Assert.IsTrue(g.Buzda); yield return Bekle(() => g.enemies.Count >= 3 && Yakin() < 14f, 40f); if (EnYakin() != null) Face(EnYakin()); yield return null;
                yield return Capture("kz_" + (b + 1) + "_hud.png", pt, () => CheckLayout(ScreenId.Game)); g.ui.hud.gameObject.SetActive(false); g.player.Goster(false); yield return null; yield return Capture("kz_" + (b + 1) + "_foto.png", pt, null); g.ui.hud.gameObject.SetActive(true); g.player.Goster(true);
            }

            // Zipkin: takilir, ceker, vurunca kopar; atan denize duserse oyuncuyu savurur
            g.PauseGame(); g.ToMenu(); g.Play(13); yield return null; g.world.dalga = null; yield return Bekle(() => ZipkinciBul() != null, 60f); Enemy z = ZipkinciBul(); Assert.IsNotNull(z); g.player.Place(new Vector3(0f, 0.05f, 0f), 0f, g.level.halfW, g.level.halfL, true); yield return Bekle(() => { if (!z.Alive) z = ZipkinciBul() ?? z; Nisanla(z); return (z.Center - g.player.EyePos).magnitude < 13f; }, 30f); yield return Capture("zip_1_asker.png", pt, null);
            if (!g.zipkin.Takili) g.zipkin.Tak(z); z = g.zipkin.Atan; float d0 = (z.transform.position - g.player.transform.position).magnitude; yield return Dayan(0.8f); Nisanla(z); yield return null; yield return Capture("zip_2_cekiyor.png", pt, null); g.ui.hud.gameObject.SetActive(false); g.player.Goster(false); yield return null; yield return Capture("zip_foto.png", pt, null); g.ui.hud.gameObject.SetActive(true); g.player.Goster(true); float d1 = (z.transform.position - g.player.transform.position).magnitude; Assert.Less(d1, d0 - 0.5f, "cekmeli"); if (g.zipkin.Takili) { z.TakeHit(z.Center, Vector3.forward, 1f, 999001, 1f); Assert.IsFalse(g.zipkin.Takili, "vurunca kopar"); }
            if (z.Alive) { float x0 = g.player.transform.position.z; Vector3 p0 = g.player.transform.position; g.zipkin.Tak(z); z.Bogul(); yield return Dayan(0.6f); Assert.Greater((g.player.transform.position - p0).magnitude, 0.6f, "dusen atan savurur"); }

            // Amiral
            g.PauseGame(); g.ToMenu(); g.Play(17); yield return null; GameRoot.SpeedMul = 4f; yield return Bekle(() => { g.player.health.Reset(); if (g.boss == null) Temizle(); return g.boss != null; }, 200f); GameRoot.SpeedMul = 1f; Enemy am = g.boss; Assert.IsNotNull(am); Assert.AreEqual("AMİRAL", g.BossAd); yield return Bekle(() => { g.player.health.Reset(); return (am.Center - g.player.EyePos).magnitude < 11f; }, 30f); Nisanla(am); yield return null; yield return Capture("amiral_1.png", pt, () => CheckLayout(ScreenId.Game)); g.ui.hud.gameObject.SetActive(false); g.player.Goster(false); g.zipkin.Bitir(); g.world.dalga = null; Temizle_(am); Vector3 av = am.transform.position; g.player.Place(new Vector3(Mathf.Clamp(av.x, -3f, 3f), 0.05f, av.z - 3.4f), 0f, g.level.halfW, g.level.halfL, true); yield return Dayan(0.4f); Nisanla(am); g.player.Goster(false); yield return null; yield return Capture("amiral_foto.png", pt, null); g.ui.hud.gameObject.SetActive(true); g.player.Goster(true);
            yield return Bekle(() => { g.player.health.Reset(); return g.BuzVurus.Uyariyor; }, 30f); yield return Dayan(0.4f); Nisanla(am); yield return null; yield return Capture("amiral_2_siren.png", pt, null); yield return Bekle(() => { g.player.health.Reset(); return g.BuzVurus.Yatiyor && g.world.tilt.Angle > 11f; }, 8f); Assert.Greater(g.world.tilt.Angle, 9f, "gemi yatmali"); Nisanla(am); yield return null; yield return Capture("amiral_3_vurus.png", pt, null);
            yield return Bekle(() => { g.player.health.Reset(); if (am.Alive) am.TakeHit(am.Center, Vector3.forward, 400f, Random.Range(1, 999999), 1f); Temizle(); return g.Escaping; }, 60f); Assert.IsTrue(g.Escaping, "helikopter gelir"); yield return Dayan(4f); yield return Capture("amiral_4_heli.png", pt, null);
            yield return Bekle(() => { if (g.Cutscene) return true; g.player.health.Reset(); g.player.Place(g.level.heliPad + new Vector3(0f, 0.05f, -2f), 0f, g.level.halfW, g.level.halfL, true); return g.Cutscene; }, 30f); Assert.IsTrue(g.Cutscene); for (int i = 0; i < 9; i++) { yield return WaitReal(1.5f); if (g.Cutscene && g.flow.Current == ScreenId.Game) yield return Capture("amiral_5_kacis_" + i + ".png", pt, null); } yield return Bekle(() => g.flow.Current == ScreenId.Win, 40f); g.ui.KartlariBitir(); yield return Shot(ScreenId.Win, "_amiral"); Assert.IsTrue(g.save.env.giysi[24]); YerlesimBitti();
        }
        void Temizle_(Enemy kalsin) { for (int i = g.enemies.Count - 1; i >= 0; i--) if (i < g.enemies.Count && g.enemies[i] != kalsin && g.enemies[i].Alive) g.enemies[i].TakeHit(g.enemies[i].Center, Vector3.forward, 9999f, -1, 1f); }
        /// <summary>Oyun ici yazilar: her tur kendi levhasinda, hicbir ekran boyunda baska yaziya ya da dugmeye binmez. Kar, gunduz ve gece uzerinde.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator A_Duyuru()
        {
            yield return Boot(false, 1f); g.save.unlocked = 18; ScriptedInput inp = new ScriptedInput(); g.input = inp; yield return null; Hud h = g.ui.hud; int say = 0;
            foreach (int b in new[] { 12, 7, 4 })
            {
                if (g.flow.Current == ScreenId.Game) { g.PauseGame(); g.ToMenu(); yield return null; } g.Play(b); yield return Bekle(() => !g.Isiniyor, 60f); g.world.dalga = null; yield return Dayan(1f); Face(EnYakin());
                for (int k = 0; k < (b == 12 ? Sizes.Length : 1); k++)
                {
                    Vector2 pt = Sizes[k]; string on = "duyuru_" + b + "_" + k + "_";
                    h.Duyurular.Temizle(); h.Tehlike("BUZA VURUYOR, ÇÖMEL!", 9f); h.PuanGoster(300, 1); h.Basari("DENİZE x3"); yield return WaitReal(0.3f); yield return Capture(on + "tehlike.png", pt, () => CheckLayout(ScreenId.Game)); say++;
                    h.Duyurular.Temizle(); h.Buyuk("KOMUTAN GELDİ", 9f); h.Message("Altın ışıklı komutanı indir: ödül onda", 9f); h.PuanGoster(150, 1); h.Basari("KAFADAN"); yield return WaitReal(0.05f); h.PuanGoster(100, 1); h.Basari("BOMBAYLA"); yield return WaitReal(0.3f); yield return Capture(on + "haber.png", pt, () => CheckLayout(ScreenId.Game));
                    h.Duyurular.Temizle(); h.Message("Mıknatıslı eğimde kaymaz! Önce ayağındaki mavi ışığı vur", 9f); yield return WaitReal(0.3f); yield return Capture(on + "ipucu.png", pt, () => CheckLayout(ScreenId.Game));
                }
                // Sira: tehlike haberi, haber ipucunu bekletir; kimse kimsenin ustune yazmaz
                GameRoot.SpeedMul = 0f; h.Duyurular.Temizle(); h.Message("ipucu", 5f); h.Tehlike("SAĞINDA!", 0.6f); Assert.AreEqual("SAĞINDA!  >>>", h.Duyurular.Yazi); h.Buyuk("DALGA 3", 0.5f); Assert.AreEqual("SAĞINDA!  >>>", h.Duyurular.Yazi, "haber tehlikeyi silmez"); yield return Dayan(0.8f); Assert.AreEqual("DALGA 3", h.Duyurular.Yazi); yield return Dayan(1.1f); Assert.AreEqual("ipucu", h.Duyurular.Yazi);
                h.Duyurular.Kal(DuyuruTur.Tehlike, "TUTUN", "Kaptan gemiyi yatırıyor"); Assert.AreEqual("TUTUN", h.Duyurular.Yazi); yield return Dayan(0.4f); Assert.AreEqual("ipucu", h.Duyurular.Yazi, "durum bitince alttaki geri gelir"); h.Duyurular.Temizle(); Assert.AreEqual("", h.Duyurular.Yazi); GameRoot.SpeedMul = 1f;
            }
            Assert.Greater(say, 2); YerlesimBitti();
        }

        /// <summary>Mekan degisince eskisi bellekten atilir; geri donunce ayni goruntuyle yeniden kurulur. Uc turda bellek buyumez.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator A_Mekan_BellektenAtilir()
        {
            Vector2 pt = Sizes[0]; GercekDunya.Tut = false; yield return Boot(false, 1f); g.save.unlocked = 18; ScriptedInput inp = new ScriptedInput(); g.input = inp; yield return null; yield return null; for (int i = 0; i < 3; i++) if (!GercekDunya.I.Hazir(i)) GercekDunya.VarlikAt(i); Assert.IsTrue(GercekDunya.I.Hazir(2) || GercekDunya.I.Hazir(0)); long ilk = 0, son = 0; StringBuilder sb = new StringBuilder();
            for (int tur = 0; tur < 3; tur++) foreach (int b in new[] { 0, 6, 12 })
            {
                if (g.flow.Current == ScreenId.Game) { g.PauseGame(); g.ToMenu(); yield return null; } int oncekiM = GercekDunya.I.MekanNo; g.Play(b); yield return Bekle(() => !g.Isiniyor, 60f); g.world.dalga = null; yield return Dayan(0.5f); int m = b / 6; Assert.AreEqual(m, GercekDunya.I.MekanNo);
                for (int i = 0; i < 3; i++) Assert.AreEqual(i == m, GercekDunya.I.Hazir(i), "mekan " + i + " (icinde: " + m + ")"); int n = 0; foreach (Texture2D t in Resources.FindObjectsOfTypeAll<Texture2D>()) if (t.name.EndsWith("sabit_renk") && !t.name.StartsWith("silah")) n++; Assert.AreEqual(1, n, "yalniz bir mekanin dokusu");
                long bel = 0; foreach (Texture t in Resources.FindObjectsOfTypeAll<Texture>()) bel += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t); foreach (Mesh t in Resources.FindObjectsOfTypeAll<Mesh>()) bel += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t); sb.Append("tur ").Append(tur).Append(" mekan ").Append(m).Append(" doku+ag MB ").Append(bel / 1048576).Append('\n'); if (m == 2) { if (tur == 0) ilk = bel; son = bel; }
                yield return Capture("bellek_" + tur + "_" + m + ".png", pt, null); g.PauseGame(); g.ToMenu(); yield return null; yield return null; Assert.AreEqual(m, GercekDunya.I.MekanNo, "menu son mekani gosterir, yeniden yuklemez"); if (tur == 0) yield return Capture("bellek_menu_" + m + ".png", pt, null);
            }
            File.WriteAllText(Path.Combine(OutDir, "bellek.txt"), sb.ToString()); Assert.IsTrue(son < ilk * 1.08f, "bellek buyuyor:\n" + sb);
        }

        /// <summary>Vitrindeki asker 360 derece donerken hicbir silah cerceve kenarinda kesilmez: ana ekran, profil, cephanelik.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator A_Vitrin_360_SilahKesilmez()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); g.save.unlocked = 13; Envanter e = g.save.env; for (int i = 0; i < e.silah.Length; i++) e.silah[i] = true; e.giysi[16] = true; e.Giy(16); StringBuilder sb = new StringBuilder(); int hata = 0;
            for (int no = 0; no < Cephane.Silahlar.Length; no++)
            {
                if (Cephane.Silahlar[no].yuva != 2) continue; e.Kullan(no); foreach (EklentiTanim q in Cephane.Eklentiler) if (q.tur == EklentiTur.Namlu && Cephane.Uyar(no, EklentiTur.Namlu)) { e.eklenti[q.no] = true; if (e.Takili(no, q.tur) < 0) e.Tak(no, q.no); }
                for (int ek = 0; ek < 3; ek++)
                {
                    if (g.flow.Current != ScreenId.MainMenu) g.ToMenu(); if (ek == 1) g.OpenProfil(); else if (ek == 2) { g.OpenCephanelik(); g.ui.SekmeAc(1); } else { g.OpenSettings(); g.Back(); } yield return null; yield return null; Vitrin v = ek == 0 ? g.ui.VitrinMenu : ek == 1 ? g.ui.VitrinProfil : g.ui.VitrinCep;
                    for (int a = 0; a < 8; a++) { v.Cevir(90f); yield return null; yield return null; int k = v.KenarDolu(); if (k > 0) { hata++; sb.Append(new[] { "menu", "profil", "cep" }[ek]).Append(' ').Append(Cephane.Silahlar[no].ad).Append(" aci ").Append(a * 45).Append(" piksel ").Append(k).Append('\n'); } if (no == 7 && a % 2 == 0 || k > 0) yield return Capture("vitrin_" + ek + "_" + no + "_" + a * 45 + ".png", pt, null); }
                }
            }
            File.WriteAllText(Path.Combine(OutDir, "vitrin.txt"), sb.ToString()); Debug.Log("VITRIN " + sb); Assert.AreEqual(0, hata, sb.ToString());
        }

        /// <summary>Kariyer kosu ortasinda adadan KUZEY'e, sonra adaya gecer; can, mermi ve puan korunur, dusmanlar gelmeye devam eder.</summary>
        [UnityTest, Timeout(1200000)]
        public IEnumerator A_Kariyer_KuzeyeGecer()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); g.save.unlocked = 12; g.save.enIyiAkin = 8; g.save.basKademe = 1; ScriptedInput inp = new ScriptedInput(); g.input = inp; g.SonsuzOyna(); yield return null; Assert.AreEqual(5, g.Akin); Assert.AreEqual(1, g.level.cfg.mekan);
            GameRoot.SpeedMul = 4f; yield return Bekle(() => { g.player.health.Reset(); Temizle(); return g.Akin >= 9; }, 300f); int bomba = g.player.bomba, puan = g.puan.Toplam; yield return Bekle(() => { g.player.health.Reset(); Temizle(); return g.Akin >= 10; }, 300f); GameRoot.SpeedMul = 1f; yield return null; yield return null;
            Assert.IsTrue(g.Buzda, "10. akindan sonra KUZEY"); Assert.IsTrue(GercekDunya.I.Buzda); Assert.IsFalse(g.player.health.Dead); Assert.IsTrue(g.puan.Toplam >= puan); Assert.IsTrue(g.player.bomba >= Mathf.Min(bomba, 1)); yield return Bekle(() => !g.Isiniyor, 60f); yield return Capture("kariyer_kuzey_1.png", pt, () => CheckLayout(ScreenId.Game));
            yield return Bekle(() => { g.player.health.Reset(); return g.enemies.Count >= 3 && Yakin() < 13f; }, 40f); Assert.IsTrue(g.enemies.Count >= 3, "yeni mekanda dusman gelir"); Face(EnYakin()); yield return null; yield return Capture("kariyer_kuzey_2.png", pt, null);
            GameRoot.SpeedMul = 4f; yield return Bekle(() => { g.player.health.Reset(); Temizle(); return g.Akin >= 15; }, 400f); GameRoot.SpeedMul = 1f; yield return null; yield return null; Assert.IsFalse(g.Buzda, "15. akinda ada"); Assert.IsTrue(GercekDunya.I.AdaDa); yield return Bekle(() => { g.player.health.Reset(); return g.enemies.Count >= 2; }, 40f); yield return Capture("kariyer_ada.png", pt, null); int rk = g.puan.Toplam; g.PauseGame(); Assert.AreEqual(rk, g.save.rekor[GameConfig.SonsuzNo]); YerlesimBitti();
        }
        Enemy ZipkinciBul() { foreach (Enemy e in g.enemies) if (e.Alive && e.Zipkinci && e.kind == EnemyKind.Asker && !e.Kayiyor && !e.Tirmaniyor) return e; return null; }
        void Nisanla(Enemy e) { Vector3 d = e.Center - g.player.EyePos; g.player.yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; g.player.pitch = -Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg; }
        Enemy EnYakin() { Enemy r = null; float d = 1e9f; foreach (Enemy e in g.enemies) { if (!e.Alive || e.cfg.yuvada) continue; float u = (e.transform.position - g.player.transform.position).sqrMagnitude; if (u < d) { d = u; r = e; } } return r; }
        float Yakin() { Enemy e = EnYakin(); return e == null ? 999f : (e.transform.position - g.player.transform.position).magnitude; }

        /// <summary>Kanca, botlar, bomba, omuz kamerasi, dron: davranis ve goruntu.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator B_YeniOynanis_KancaBotBombaOmuzDron()
        {
            Vector2 pt = Sizes[0]; yield return Boot(false, 1f); g.save.unlocked = 7; ScriptedInput inp = new ScriptedInput(); g.input = inp; g.Play(3); yield return Bekle(() => g.enemies.Count >= 3, 30f); yield return Dayan(1f);
            Enemy a = null, b = null; foreach (Enemy e in g.enemies) if (e.Alive && e.kind == EnemyKind.Asker) { if (a == null) a = e; else if (b == null) b = e; } if (a == null) a = g.enemies[0]; a.KancaVer(true); if (b != null) b.KancaVer(false); g.player.Place(a.transform.position + new Vector3(a.transform.position.x > 0f ? -1.6f : 1.6f, 0f, -4.2f), 0f, g.level.halfW, g.level.halfL, true);
            Face(a); yield return null; yield return Capture("kanca_1_belde.png", pt, null); Vector3 y0 = b != null ? b.transform.position : Vector3.zero; inp.tilt = true; inp.drag = new Vector2(18f, 0f); yield return Dayan(0.9f); Face(a); yield return null; yield return Capture("kanca_2_ip.png", pt, null); g.player.pitch = 22f; yield return null; yield return Capture("kanca_2b_ip.png", pt, null);
            if (a.Alive) Assert.IsTrue(a.Asili, "kancali asker ipe tutunmali"); if (b != null && b.Alive) Assert.Greater((b.transform.position - y0).magnitude, 0.3f, "kancasiz asker kaymali"); yield return Dayan(2.6f); if (a.Alive) Assert.IsFalse(a.Asili, "2 saniye egince ip birakir"); yield return Capture("kanca_3_birakti.png", pt, null); inp.tilt = false; yield return Dayan(1.2f);

            g.PauseGame(); g.ToMenu(); g.Play(6); yield return null; Assert.AreEqual(6, g.levelIndex); yield return Bekle(() => g.enemies.Count >= 2, 30f); g.player.bomba = 2; g.player.pitch = 0f; g.player.yaw = 0f; inp.bomba = true; yield return Dayan(0.5f); yield return Capture("bomba_1_yay.png", pt, null); inp.bomba = false; yield return Dayan(0.7f); Assert.AreEqual(1, g.player.bomba); yield return Capture("bomba_2_havada.png", pt, null); yield return Bekle(() => { g.player.health.Reset(); return Object.FindFirstObjectByType<ElBombasi>() == null; }, 5f); yield return null; yield return Capture("bomba_3_patlama.png", pt, null);
            inp.bomba = true; yield return Dayan(0.3f); inp.bombaIptal = true; yield return null; yield return null; inp.bomba = false; yield return null; inp.bombaIptal = false; Assert.AreEqual(1, g.player.bomba, "vazgecince bomba harcanmaz");

            g.save.env.secili[2] = 2; g.OmuzDegis(); yield return Dayan(0.6f); Assert.IsTrue(g.player.Omuzda); yield return Capture("omuz_1_dur.png", pt, null); inp.move = new Vector2(0f, 1f); yield return Dayan(0.5f); yield return Capture("omuz_2_kos.png", pt, null); inp.move = Vector2.zero; inp.crouch = true; yield return Dayan(0.6f); yield return Capture("omuz_3_comel.png", pt, null); inp.crouch = false; inp.tilt = true; inp.drag = new Vector2(18f, 0f); yield return Dayan(0.5f); yield return Capture("omuz_4_egim.png", pt, null); inp.tilt = false; inp.aim = true; yield return Dayan(0.6f); Assert.IsFalse(g.player.Omuzda, "durbun goz kamerasina gecer"); inp.aim = false; yield return Dayan(0.4f);
            g.player.Place(new Vector3(0f, 0.05f, -g.level.halfL + 0.6f), 0f, g.level.halfW, g.level.halfL, true); yield return Dayan(0.5f); yield return Capture("omuz_5_duvar.png", pt, null); g.OmuzDegis();

            inp.dron = true; yield return Bekle(() => g.dron.Acik, 3f); yield return Dayan(1f); yield return Capture("dron_0_karanlik.png", pt, null); g.dron.Kapat(); g.PauseGame(); g.ToMenu(); g.Play(1); yield return null; Assert.AreEqual(1, g.levelIndex); yield return Bekle(() => g.enemies.Count >= 2, 30f); yield return Dayan(1f);
            inp.dron = true; yield return Bekle(() => g.dron.Acik, 3f); yield return Dayan(0.9f); yield return Capture("dron_a_normal.png", pt, null); g.dronGorus.Termal = true; g.dronGorus.Yaklas(2.2f); yield return Dayan(0.4f); yield return Capture("dron_b_termal.png", pt, null); if (g.dronGorus.BombaVar) { Assert.IsTrue(g.dronGorus.Birak(g)); yield return Dayan(1.1f); yield return Capture("dron_c_bomba.png", pt, null); Assert.IsFalse(g.dronGorus.Birak(g), "ucusta tek bomba"); }
            yield return Bekle(() => { g.player.health.Reset(); return !g.dron.Acik; }, 14f); yield return Dayan(0.3f); yield return Capture("dron_d_isaret.png", pt, null);
        }

        /// <summary>0.9.2 geri bildirimleri: durus, eldiven, kilit yazisi, ad penceresi, rozet, kamera dugmesi, soru X, bomba isabeti.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator B_GeriBildirim_092()
        {
            Magaza.P = new SahteMagaza(); yield return Boot(false, 1f); Vector2 pt = Sizes[0]; Envanter e = g.save.env; for (int i = 0; i < 24 && i < e.giysi.Length; i++) if (Cephane.Giysiler[i].yol == Edinme.Cp) e.giysi[i] = true; e.Giy(16); e.Giy(12); g.save.isim = "LUCİ"; g.ToMenu();
            g.OpenProfil(); for (int k = 0; k < 4; k++) { g.ui.VitrinProfil.Cevir(k == 0 ? 0f : 180f); yield return WaitReal(0.2f); yield return Capture("gb_profil_" + k + ".png", pt, () => CheckLayout(ScreenId.Profil)); }
            g.ui.IsimYaz(); yield return null; Assert.IsTrue(g.ui.IsimAcik); Assert.AreEqual("LUCİ", g.ui.IsimTaslak); g.ui.IsimHarf("Yağmur 7"); yield return Capture("gb_isim.png", pt, null); g.ui.IsimVazgec(); Assert.AreEqual("LUCİ", g.save.isim, "vazgecince ad degismez"); g.ui.IsimYaz(); g.ui.IsimHarf(""); g.ui.IsimKaydet(); Assert.AreEqual("LUCİ", g.save.isim, "bos ad eski adi silmez"); yield return Capture("gb_isim_bos.png", pt, null); g.ui.IsimHarf("deniz"); g.ui.IsimKaydet(); Assert.AreEqual(Dil.En ? "DENIZ" : "DENİZ", g.save.isim); Assert.IsFalse(g.ui.IsimAcik); g.ToMenu(); yield return null;
            for (int k = 0; k < 4; k++) { foreach (Vitrin v in new[] { g.ui.VitrinMenu }) v.Cevir(k == 0 ? 0f : 180f); yield return WaitReal(0.2f); yield return Capture("gb_menu_" + k + ".png", pt, null); }
            g.OpenCephanelik(); g.ui.SekmeAc(1); yield return null; foreach (string gy in new[] { "KAMUFLAJ", "KASK", "YELEK", "ELDİVEN" })
            {
                Bul(gy).onClick.Invoke(); yield return null; List<UnityEngine.UI.Button> l = Dugmeler(p => p.x == 222f && p.y > -150f); for (int i = 0; i < l.Count; i++) { l[i].onClick.Invoke(); yield return WaitReal(0.5f); foreach (Vector2 b in gy == "KAMUFLAJ" ? Sizes : new[] { pt }) yield return Capture("gb_giy_" + gy + "_" + i + "_" + (int)b.x + ".png", b, () => CheckLayout(ScreenId.Cephanelik)); }
            }
            g.ToMenu(); g.save.iler.Hazirla(GameRoot.Bugun); GorevTanim t = Gorevler.Gunluk[g.save.iler.gunNo[0]]; g.save.iler.Ekle(t.tur, t.hedef); g.save.iler.Ekle(Sayac.Deniz, 500); g.OpenGorev(); Assert.Greater(g.save.iler.BekleyenBasari, 0); yield return Shot(ScreenId.Gorev, "_rozet"); g.ToMenu();
            g.ui.Soru("KAPTAN GÜVERTEDE", "Kısa bir reklam izlersen bu bölüme 1 el bombası ve 20 can fazlasıyla başlarsın.", "REKLAM İZLE", "BÖYLE GİR", () => Assert.Fail("evet"), () => Assert.Fail("hayir")); yield return Capture("gb_soru.png", pt, null); g.ui.SoruKapat(); Assert.IsFalse(g.ui.SoruAcik); Assert.AreEqual(ScreenId.MainMenu, g.flow.Current); g.OpenSettings(); yield return Shot(ScreenId.Settings); g.Back();

            // Bomba: cizilen daire ile gercek patlama yeri ayni mi
            ScriptedInput inp = new ScriptedInput(); g.input = inp; g.save.unlocked = 12; g.Play(6); yield return Bekle(() => g.enemies.Count >= 2, 30f); int n = 0; float enKotu = 0f; foreach (float pc in new[] { 22f, 12f, 6f, 1f, -6f })
            {
                g.player.health.Reset(); g.player.bomba = 2; g.player.Place(new Vector3(0f, 0.05f, -g.level.halfL + 2.5f), n * 7f - 14f, g.level.halfW, g.level.halfL, true); g.player.pitch = pc; yield return Dayan(0.5f); inp.bomba = true; yield return Dayan(0.25f); yield return Capture("gb_bomba_" + n + ".png", pt, null); Assert.IsTrue(g.yay.Indi, "daire gorunmeli"); Vector3 yer = g.yay.Yer; inp.bomba = false; yield return null; yield return null;
                ElBombasi eb = Object.FindFirstObjectByType<ElBombasi>(); Assert.IsNotNull(eb); Vector3 son = eb.transform.position; float sn = 0f; while (eb != null && sn < 5f) { son = eb.transform.position; sn += Time.deltaTime; g.player.health.Reset(); yield return null; } float hata = new Vector2(son.x - yer.x, son.z - yer.z).magnitude; enKotu = Mathf.Max(enKotu, hata); Debug.Log("BOMBA pitch " + pc + " uzaklik " + (yer - g.player.transform.position).magnitude.ToString("0.0") + " m, sapma " + hata.ToString("0.00") + " m"); n++; yield return Dayan(0.6f);
            }
            Assert.Less(enKotu, 1.2f, "bomba dairenin icine dusmeli"); foreach (Vector2 b in Sizes) yield return Capture("gb_oyun_" + (int)b.x + ".png", b, () => CheckLayout(ScreenId.Game)); g.OmuzDegis(); yield return Dayan(0.6f); yield return Capture("gb_oyun_3sahis.png", pt, () => CheckLayout(ScreenId.Game)); YerlesimBitti();
        }

        /// <summary>Her silahla ayni bolumler: satilan silah gercekten vaat ettigi kadar guclu mu.</summary>
        [UnityTest, Timeout(3600000)]
        public IEnumerator Olcum_Silahlar()
        {
            bool istendi = false; foreach (string ar in System.Environment.GetCommandLineArgs()) if (ar.Contains("Olcum_Silahlar")) istendi = true; if (!istendi) yield break;   // 25 dk surer: yalniz adiyla cagrilinca
            // Bolum suresi dalga araligina bagli oldugundan silahi ayirt etmez: kariyerde 10. akindan, hic egmeden, yalniz bu silahla dayanilan yer olculur
            StringBuilder sb = new StringBuilder("silah;tur;oldurulen;hasar;saniye;ultra;ultra_indirme;ultra_sn\n"); BotKisi kisi = new BotKisi("Silah olcumu", 0.3f, 170f, 1.1f, 0f, 0f, 0.7f);
            bool yalnizUltra = false; foreach (string ar in System.Environment.GetCommandLineArgs()) if (ar.Contains("Olcum_SilahlarUltra")) yalnizUltra = true;
            for (int no = 0; no < Cephane.Silahlar.Length; no++)
            {
                if (yalnizUltra && no != 2 && no < 12) continue; GameRoot.BotSilah = no; UltraSilah.BotKapali = no < 12; BotInput.Kisi = kisi; yield return Boot(true, 5f); GameRoot.BotSilah = no; g.cam.enabled = false; g.save.unlocked = 12; g.save.enIyiAkin = 11; g.save.basKademe = 2;
                for (int run = 0; run < 5; run++)
                {
                    // Olumsuz oyuncuyla sabit 150 sn: olum anindaki sans olcumu bozmasin
                    g.SonsuzOyna(); yield return null; float hasar = 0f, son = g.player.health.Hp, uSn = 0f; int uSay = 0, uBas = 0, uOl = 0; bool uAcik = false; while (g.flow.Current == ScreenId.Game && g.levelTime < 150f) { float h = g.player.health.Hp; bool ua = g.player.ultra.Acik; if (ua != uAcik) { if (ua) { uSay++; uBas = g.director.Killed; } else uOl += g.director.Killed - uBas; uAcik = ua; } if (ua) uSn += Time.deltaTime; if (h < son) hasar += son - h; if (h < 60f) g.player.health.Reset(); son = g.player.health.Hp; yield return null; }
                    sb.Append(Cephane.Silahlar[no].kod).Append(';').Append(run + 1).Append(';').Append(g.director != null ? g.director.Killed : 0).Append(';').Append(Mathf.RoundToInt(hasar)).Append(';').Append(Mathf.RoundToInt(g.levelTime)).Append(';').Append(uSay).Append(';').Append(uOl).Append(';').Append(Mathf.RoundToInt(uSn)).Append('\n'); if (g.flow.Current == ScreenId.Game) g.PauseGame(); g.ToMenu(); yield return null;
                }
                File.WriteAllText(Path.Combine(OutDir, "silahlar.csv"), sb.ToString()); Object.Destroy(g.gameObject); g = null; yield return null;
            }
        }

        /// <summary>Denize dok gorevi: hepsi silahla vurulursa takviye gelir, sonunda bolum yine de biter.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator Gorev_DenizeDok_SayiDolmadanBitmez_AmaTakilmaz()
        {
            yield return Boot(false, 3f); g.save.unlocked = 5; g.save.ultraTanit = true; ScriptedInput inp = new ScriptedInput(); g.input = inp; g.Play(1); yield return null; float son = Time.realtimeSinceStartup + 400f;
            while (g.flow.Current == ScreenId.Game && Time.realtimeSinceStartup < son) { g.player.health.Reset(); Temizle(); yield return null; }
            Assert.AreEqual(ScreenId.Win, g.flow.Current, "bolum bitmeli"); Assert.IsTrue(g.DenizTur > 0 || g.bolumDenize >= g.level.cfg.hedefSayi, "sayi dolmadan takviyesiz bitti");
        }

        // ---------- ULTRA silahlar ----------

        Enemy YakinDusman(float en = 45f) { Enemy e = null; foreach (Enemy q in g.enemies) { if (!q.Alive || q.cfg.yuvada || q.transform.position.y < -0.5f) continue; float d = (q.transform.position - g.player.transform.position).magnitude; if (Physics.Linecast(g.player.EyePos, q.Center, Layers.LevelMask)) d += 15f; if (d < en && d > 1.5f) { en = d; e = q; } } return e; }
        /// <summary>Oyuncu ortaya, dusmanlar onune: olcum ve gosteri her seferinde ayni sartta.</summary>
        void Diz(bool sira)
        {
            float z = -g.level.halfL + 5f; g.player.Tasi(new Vector3(0f, 0.05f, z)); int n = 0; foreach (Barrel b in g.level.barrels) if (b.gameObject.activeSelf && Mathf.Abs(b.transform.position.x) < 2.6f && b.transform.position.z > z && b.transform.position.z < z + 16f) b.gameObject.SetActive(false);
            foreach (Enemy e in g.enemies.ToArray()) { if (!e.Alive || e.cfg.yuvada || e.Sliding) continue; UnityEngine.AI.NavMeshAgent a = e.GetComponent<UnityEngine.AI.NavMeshAgent>(); if (a == null || !a.enabled) continue; Vector3 h = sira ? new Vector3(0.12f * (n % 2 * 2 - 1), 0f, z + 6f + n * 2f) : new Vector3((n % 3 - 1) * 2f, 0f, z + 7f + n / 3 * 3f + n % 3); UnityEngine.AI.NavMeshHit k; if (UnityEngine.AI.NavMesh.SamplePosition(h, out k, 1.5f, UnityEngine.AI.NavMesh.AllAreas)) { a.Warp(k.position); n++; } }
        }
        void Nisanla(Enemy e, float hiz) { if (e == null) return; Vector3 d = Quaternion.Inverse(g.world.Rotation) * (e.Center - g.player.EyePos); d.Normalize(); float y = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, pt = -Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) * Mathf.Rad2Deg, k = 1f - Mathf.Exp(-hiz * Time.deltaTime); g.player.yaw += Mathf.DeltaAngle(g.player.yaw, y) * k; g.player.pitch += (pt - g.player.pitch) * k; }
        /// <summary>Dort ultra da gercek bolumde ates eder: dusman gercekten eksilir, sure biter, asil silah geri gelir. Magazadaki gosteri kareleri de burada cekilir.</summary>
        [UnityTest, Timeout(3600000)]
        public IEnumerator U_UltraSilahlar_AtesEderVeBiter()
        {
            StringBuilder sb = new StringBuilder("silah;indirilen;denize\n"); int[] bolum = { 0, 6, 1, 13 }; Vector2 pt = Sizes[0];
            for (int q = 0; q < 4; q++)
            {
                int no = 12 + q; yield return Boot(false, 1f); ScriptedInput inp = new ScriptedInput(); g.input = inp; g.save.unlocked = 18; g.save.ultraTanit = true; for (int i = 12; i < 16; i++) g.save.env.silah[i] = true; g.save.env.secili[4] = no; g.Play(bolum[q]); yield return Bekle(() => g.enemies.Count >= 6 && YakinDusman() != null, 45f, () => { g.player.health.Reset(); Nisanla(YakinDusman(), 6f); });
                g.player.health.Reset(); Assert.IsTrue(g.player.ultra.Var); Assert.AreEqual(no, g.player.ultra.No); g.player.ultra.m.Sarj = 1f; if (q == 0) foreach (Vector2 b in Sizes) yield return Capture("ultra_hazir_" + (int)b.x + ".png", b, () => CheckLayout(ScreenId.Game)); Diz(q == 3); yield return Dayan(0.35f); int o0 = g.director.Killed, d0 = g.bolumDenize; Time.captureFramerate = 30; inp.ultra = true; yield return null; yield return null; Assert.IsTrue(g.player.ultra.Acik); Assert.AreEqual(4, g.player.current);
                int gen = 480, yuk = 225, kare = 0, foto = 0; Texture2D atlas = new Texture2D(gen * UIManager.GosteriSutun, yuk * UIManager.GosteriKare / UIManager.GosteriSutun, TextureFormat.RGB24, false); RenderTexture rt = new RenderTexture(gen * 2, yuk * 2, 24), kucuk = new RenderTexture(gen, yuk, 0); float t0 = g.levelTime, sonra = 0.08f; inp.fire = true;
                while (g.player.ultra.Acik && g.flow.Current == ScreenId.Game)
                {
                    g.player.health.Reset(); Nisanla(YakinDusman(), 7f); float t = g.levelTime - t0; if (kare < UIManager.GosteriKare && t >= sonra)
                    {
                        sonra += 1f / UIManager.GosteriHiz; float fv = g.cam.fieldOfView; g.cam.targetTexture = rt; g.cam.Render(); Graphics.Blit(rt, kucuk); RenderTexture eski = RenderTexture.active; RenderTexture.active = kucuk; int x = kare % UIManager.GosteriSutun, y = kare / UIManager.GosteriSutun; atlas.ReadPixels(new Rect(0f, 0f, gen, yuk), x * gen, atlas.height - (y + 1) * yuk); RenderTexture.active = eski; g.cam.targetTexture = null; kare++;
                    }
                    if (foto < 3 && t > 1.1f + foto * 1.6f) { yield return Capture("ultra_" + no + "_" + foto + ".png", pt, null); foto++; }
                    yield return null;
                }
                Time.captureFramerate = 0; atlas.Apply(); File.WriteAllBytes(Path.Combine(OutDir, "gosteri_" + no + ".png"), atlas.EncodeToPNG()); inp.fire = false; int ol = g.director.Killed - o0, dn = g.bolumDenize - d0; sb.Append(Cephane.Silahlar[no].kod + ";" + ol + ";" + dn + "\n"); File.WriteAllText(Path.Combine(OutDir, "ultra.csv"), sb.ToString()); yield return null;
                if (g.flow.Current == ScreenId.Game) { Assert.IsFalse(g.player.ultra.Acik); Assert.AreNotEqual(4, g.player.current); Assert.Less(g.player.ultra.m.Sarj, 1f); } Assert.Greater(ol, 1, Cephane.Silahlar[no].ad + " dusman indirmeli"); Object.Destroy(g.gameObject); g = null; yield return null;
            }
        }
        /// <summary>Cephanelikteki ULTRA sekmesi ve yeni magaza: her urun, dort ekran boyu, tasma yok.</summary>
        [UnityTest, Timeout(1800000)]
        public IEnumerator U_UltraCephanelikVeMagaza()
        {
            Reklam.P = new SahteReklam(); Magaza.P = new SahteMagaza(); yield return Boot(false, 1f); Vector2 pt = Sizes[0]; g.save.unlocked = 5; g.save.env.cp = 3000; g.ToMenu(); g.OpenCephanelik(); yield return null; Bul("ULTRA").onClick.Invoke(); yield return WaitReal(0.3f); yield return Shot(ScreenId.Cephanelik, "_ultra");
            for (int i = 13; i < 16; i++) { g.ui.SilahaBak(i); yield return WaitReal(0.2f); yield return Capture("ultra_cep_" + i + ".png", pt, () => CheckLayout(ScreenId.Cephanelik)); }
            foreach (string kod in new[] { "ultra_paket", "silah_kasirga", "silah_capa", "silah_simsek", "silah_kraken", "silah_firtina", "silah_akrep", "silah_mizrak", "silah_lodos", "set_komando" }) { g.ui.VitrinSec(kod); yield return WaitReal(0.2f); yield return Capture("magaza_" + kod + ".png", pt, () => CheckLayout(ScreenId.Cephanelik)); }
            g.ui.VitrinSec("silah_kasirga"); yield return Shot(ScreenId.Cephanelik, "_magaza2"); g.save.env.cp = 9000; Assert.IsTrue(g.save.env.SilahAl(13)); Assert.IsTrue(g.gelir.Sahip(Cephane.UrunBul("silah_kasirga"))); Assert.IsFalse(g.gelir.Goster(Cephane.UrunBul("ultra_paket")), "tek silahi olana pahali paket satilmaz"); g.gelir.SatinAl("silah_capa", null); Assert.IsTrue(g.save.env.silah[14]); Assert.AreEqual(14, g.save.env.secili[4]);
            g.ui.VitrinSec("ultra_paket"); yield return Capture("magaza_paket_sahip.png", pt, null); g.ToMenu(); g.Play(0); yield return null; Assert.IsTrue(g.player.ultra.Var); Assert.AreEqual(14, g.player.ultra.No); Assert.IsTrue(g.player.ultra.m.Hazir, "ilk kez dolu gelir"); yield return WaitReal(0.5f); YerlesimBitti();
        }
        [UnityTest, Timeout(1800000)] public IEnumerator En_Ultra() { yield return EnDene(U_UltraCephanelikVeMagaza()); }

        [UnityTest, Timeout(3600000)] public IEnumerator Olcum_SilahlarUltra() { yield return Olcum_Silahlar(); }

        IEnumerator Shot(ScreenId id, string ek = "")
        {
            for (int i = 0; i < Sizes.Length; i++)
            {
                yield return null;
                Assert.AreEqual(id, g.flow.Current);
                yield return Capture("ekran_" + id + ek + "_" + (int)Sizes[i].x + ".png", Sizes[i], () => CheckLayout(id));
            }
        }

        /// <summary>Batch modda ekran yoktur: kamera ve arayuz bir dokuya cizilip PNG yazilir.</summary>
        IEnumerator Capture(string file, Vector2 pt, System.Action check)
        {
            while (g.Isiniyor) yield return null;
            if (kat != 2 && System.Array.IndexOf(MagazaKareleri, file) < 0) yield break;
            int w = (int)pt.x * kat, h = (int)pt.y * kat;
            RenderTexture rt = new RenderTexture(w, h, 24);
            Canvas cv = g.ui.canvas;
            g.cam.targetTexture = rt;
            cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = g.cam; cv.planeDistance = 0.06f;
            yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            if (check != null) check();
            g.cam.Render();
            RenderTexture old = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0f, 0f, w, h), 0, 0); tex.Apply();
            RenderTexture.active = old;
            string path = Path.Combine(OutDir, (kat != 2 ? "m3_" : "") + (Dil.En ? "en_" : "") + file);
            File.WriteAllBytes(path, ImageConversion.EncodeToPNG(tex));
            Color32[] px = tex.GetPixels32();
            bool flat = true;
            for (int i = 1; i < px.Length && flat; i += 97) if (px[i].r != px[0].r || px[i].g != px[0].g || px[i].b != px[0].b) flat = false;
            g.cam.targetTexture = null;
            cv.renderMode = RenderMode.ScreenSpaceOverlay;
            Object.Destroy(tex); Object.Destroy(rt);
            Assert.IsFalse(flat, "bos goruntu: " + file);
            yield return null;
        }

        // ---------- Oyun ici goruntuler (gozle kontrol icin) ----------

        [UnityTest, Timeout(600000)]
        public IEnumerator A_Goruntu_OyunAnlari()
        {
            yield return Boot(false, 1f);
            Vector2 pt = Sizes[0];
            int[] levels = { 0, 1, 2, 3, 4, 5, 6, 8, 9, 10 }; bool ders = false;
            for (int k = 0; k < levels.Length; k++)
            {
                ScriptedInput inp = new ScriptedInput();
                g.input = inp;
                g.Play(levels[k]);
                float end = g.levelTime + 60f;
                Enemy near = null;
                while ((near == null || (k == 0 && !ders)) && g.levelTime < end && g.flow.Current == ScreenId.Game)
                {
                    for (int i = 0; i < g.enemies.Count; i++)
                        if ((g.enemies[i].transform.position - g.player.transform.position).magnitude < 12f) near = g.enemies[i];
                    Face(near != null ? near : (g.enemies.Count > 0 ? g.enemies[0] : null));
                    if (g.Ders)
                    {
                        ders = true; yield return WaitReal(0.5f); yield return Capture("oyun_ders.png", pt, null);
                        inp.tilt = true; yield return WaitReal(0.3f); yield return Capture("oyun_ders2.png", pt, null);
                        Assert.IsFalse(g.Ders, "egince ders biter"); inp.tilt = false; yield return WaitReal(0.6f);
                    }
                    yield return null;
                }
                if (g.flow.Current != ScreenId.Game) { g.ToMenu(); yield return null; continue; }
                yield return Capture("oyun_b" + (levels[k] + 1) + "_yakin.png", pt, null);
                int m0 = g.player.Weapon.Ammo; inp.aim = true; yield return WaitReal(0.4f); inp.fire = true; yield return WaitReal(0.25f); yield return Bekle(() => g.player.Weapon.Ammo < m0, 2f);
                Assert.Less(g.player.Weapon.Ammo, m0, "ATES dugmesi hedefsiz de ateslemeli"); inp.fire = false;
                if (k < 2) yield return Capture("oyun_b" + (levels[k] + 1) + "_durbun.png", pt, null);
                inp.aim = false;
                inp.tilt = true; inp.drag = new Vector2(18f, 0f);
                yield return WaitReal(0.7f);
                yield return Capture("oyun_b" + (levels[k] + 1) + "_egim.png", pt, null);
                yield return WaitReal(0.8f);
                yield return Capture("oyun_b" + (levels[k] + 1) + "_egim2.png", pt, null);
                inp.tilt = false;
                if (g.flow.Current == ScreenId.Game) g.PauseGame();
                g.ToMenu(); yield return null;
            }
            Assert.IsTrue(ders, "1. bolumde egme dersi cikmali");
        }

        void Face(Enemy e)
        {
            if (e == null) return;
            Vector3 d = e.Center - g.player.EyePos;
            g.player.yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + 5f;   // nisan yardiminin disinda: ates etmesin
            g.player.pitch = 4f;
        }

        Rect LocalRect(RectTransform r)
        {
            Vector3[] c = new Vector3[4];
            r.GetWorldCorners(c);
            Vector3 a = g.ui.canvas.transform.InverseTransformPoint(c[0]), b = g.ui.canvas.transform.InverseTransformPoint(c[2]);
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        readonly List<string> yerlesim = new List<string>();
        /// <summary>Yerlesim hatalari toplanir, test sonunda hepsi birden yazilir.</summary>
        void Yer(bool ok, string m) { if (!ok && yerlesim.Count < 60 && !yerlesim.Contains(m)) yerlesim.Add(m); }
        void YerlesimBitti() { string m = string.Join("\n", yerlesim); yerlesim.Clear(); Assert.IsTrue(m.Length == 0, m); }
        void CheckLayout(ScreenId id)
        {
            GameObject panel = g.ui.panels[id];
            Rect cr = ((RectTransform)g.ui.canvas.transform).rect;
            Rect screen = new Rect(cr.x - 1f, cr.y - 1f, cr.width + 2f, cr.height + 2f);
            List<RectTransform> touch = new List<RectTransform>();
            foreach (Button b in panel.GetComponentsInChildren<Button>(false)) touch.Add((RectTransform)b.transform);
            if (id == ScreenId.Game) foreach (RectTransform h in g.ui.hud.HamDugmeler) if (h.gameObject.activeInHierarchy) touch.Add(h);
            foreach (Slider s in panel.GetComponentsInChildren<Slider>(false)) touch.Add((RectTransform)s.transform);
            Assert.Greater(touch.Count, 0);
            List<Rect> all = new List<Rect>(); List<string> names = new List<string>();
            for (int i = 0; i < touch.Count; i++)
            {
                Rect a = LocalRect(touch[i]);
                Yer(a.width >= 43.5f && a.height >= 43.5f, "44 pt'den kucuk: " + id + "/" + touch[i].name);
                Text yz = touch[i].GetComponentInChildren<Text>(); all.Add(a); names.Add(touch[i].name + (yz != null ? "'" + yz.text + "'" : ""));
            }
            foreach (Text t in panel.GetComponentsInChildren<Text>(false))
            {
                if (t.text.Length == 0 || t.GetComponentInParent<Button>() != null || System.Array.IndexOf(g.ui.hud.HamDugmeler, t.transform.parent as RectTransform) >= 0) continue;
                all.Add(LocalRect(t.rectTransform)); names.Add("yazi '" + t.text + "'");
            }
            for (int i = 0; i < all.Count; i++)
            {
                Rect a = all[i];
                Yer(a.xMin >= screen.xMin && a.yMin >= screen.yMin && a.xMax <= screen.xMax && a.yMax <= screen.yMax, "ekrandan tasiyor: " + (int)cr.width + " " + id + "/" + names[i]);
                for (int k = i + 1; k < all.Count; k++) Yer(!a.Overlaps(all[k]), "ust uste: " + (int)cr.width + " " + id + "/" + names[i] + " / " + names[k]);
            }
        }
    }
}
