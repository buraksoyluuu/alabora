using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Alabora
{
    /// <summary>Oyunun tek giris noktasi. Sahnedeki tek nesne budur; geri kalan her sey kodla kurulur.</summary>
    public class GameRoot : MonoBehaviour
    {
        public static GameRoot I;
        public static bool BotMode;                 // testlerde otomatik oyuncu
        public static int DilTest;                   // testlerde dil: 1 Turkce, 2 Ingilizce
        /// <summary>Ayarlar: Turkce ile Ingilizce arasinda gecer, acik ekran hemen yenilenir.</summary>
        public void DilDegis() { save.dil = Dil.En ? 1 : 2; Dil.Sec(save.dil, true); SaveSettings(); DilMetin.HepsiniYenile(ui.transform); ui.RefreshSettings(); gelir.BildirimKur(); }
        public static float SpeedMul = 1f;          // testlerde zaman hizlandirma
        public static int BotSilah = -1;            // olcum: bot bu silahla oynar
        public static bool CizimKapali;             // paket denemesi: 3B cizim parca parca acilir
        public static ISaveStore StoreOverride;     // testlerde cihaz kaydina dokunmamak icin

        public GameConfig cfg;
        public SaveData save;
        public ScreenFlow flow;
        public Camera cam;
        public WorldTilt world;
        public PlayerController player;
        public AudioHub audioHub;
        public Fx fx;
        public UIManager ui;
        public TouchInput touch;
        public IGameInput input;

        public readonly List<Enemy> enemies = new List<Enemy>();
        public LevelRuntime level;
        public int levelIndex;
        public WaveDirector director;
        public float levelTime;
        public bool Escaping;
        public int wins, losses, fellCount;

        readonly Dictionary<EnemyKind, Stack<Enemy>> pool = new Dictionary<EnemyKind, Stack<Enemy>>();
        Transform enemyRoot;
        Helicopter heli; Iskele iskele; float introT;
        BotInput bot;
        ISaveStore store;
        float hitStop, cutT;
        readonly List<Enemy> dying = new List<Enemy>();
        public readonly Yardim yardim = new Yardim();
        /// <summary>Kancali asker sirasi; her bolumde bastan sayilir.</summary>
        public int askerSira; public BombaYay yay; public Gelir gelir; public int ekBomba, bolumCp, bolumXp; public bool canlandi, cpKatlandi;
        /// <summary>Bu bolumde kac kez egildi: hic egmeyene ogretici ipucu gosterilir.</summary>
        public int egmeSayisi, bolumDenize;
        public bool Usta { get { return Sonsuz ? Kademe >= KariyerKurali.SonKademe : save.usta; } }
        public int Akin { get { return director != null ? Mathf.Max(0, director.WaveIndex) : 0; } }
        /// <summary>Kariyerde o anki zorluk kademesi (0 kolay .. 3 usta).</summary>
        public int Kademe { get { return KariyerKurali.Kademe(Akin); } }
        // ---------- Kosu gucleri, hunerler, son dusman, akilli zorluk ----------

        /// <summary>Testlerde kart ekrani acilmasin diye.</summary>
        public static bool KartKapali; public readonly KosuGucleri guc = new KosuGucleri(); public readonly Huner huner = new Huner(); public bool sonNefesBitti, GucAcik; int gucAkin, ilkAkinNo, barutSay; KosuGucu[] gucKart; readonly System.Random gucR = new System.Random();
        readonly List<Vector3> barut = new List<Vector3>();
        /// <summary>Akin arasinda uc karttan biri secilir; secilene kadar oyun durur ve yeni akin gelmez.</summary>
        bool KartBeklet(int siradaki)
        {
            if (GucAcik) return true; int biten = siradaki - ilkAkinNo; if (KartKapali || !Yenilik.Acik(Yeni.AkinKarti) || Ozel || gucAkin == siradaki || player.health.Dead || !KosuGucleri.Zamani(Sonsuz, levelIndex, biten)) return false; if (!BotMode && Time.unscaledTime - sonOlum < 0.8f) return true;   // son dusman gorulsun, kart sonra gelsin
            gucAkin = siradaki; gucKart = guc.Kartlar(gucR); if (gucKart.Length == 0) return false;
            if (BotMode) { GucSec(gucR.Next(gucKart.Length)); return false; }
            if (dron.Acik || dronGorus.Acik) { dron.Kapat(); dronGorus.Kapat(this); touch.DronModu = false; player.Goster(true); } yay.Kapat(); GucAcik = true; touch.ResetTouches(); ui.GucAc(gucKart); audioHub.Play(Sfx.Kart, 0.8f); return true;
        }
        public void GucSec(int i)
        {
            if (gucKart == null || i >= gucKart.Length) return; KosuGucu k = gucKart[i]; gucKart = null; guc.Al(k); player.GucAl(k); Olcum.Olay("perk_pick", ("name", k.ToString()), ("wave", gucAkin)); if (BotMode) return;
            audioHub.Play(Sfx.Odul, 0.8f); Haptic(1);
        }
        public void GucBitti() { GucAcik = false; touch.ResetTouches(); ApplyTime(); }
        /// <summary>Barutlu uc: patlama dusman listesi dolasilirken degil, kare sonunda olur.</summary>
        void BarutTick() { for (int i = barut.Count - 1; i >= 0; i--) { Vector3 p = barut[i]; barut.RemoveAt(i); Patlama.Yap(this, p, 3.2f, 85f, 8f, Kaynak.Dron); } }

        /// <summary>Son dusman agir cekimde duser; o sirada oyuncu vurulmaz, sonra bolum biter.</summary>
        public bool SonCekimde { get { return sonT > 0f; } } float sonT, sonOlum; bool sonGosterildi; const float SonSure = 1.15f;
        bool SonCekim()
        {
            if (sonT > 0f) return true; if (sonGosterildi || BotMode || SpeedMul > 1.01f || !Yenilik.Acik(Yeni.SonDusman) || Time.unscaledTime - sonOlum > 0.5f) return false;
            sonGosterildi = true; sonT = SonSure; agirT = 0f; audioHub.Play(Sfx.SonVurus, 1f); Haptic(2); ui.hud.Buyuk("GÜVERTE TEMİZ", 1.0f); return true;
        }

        /// <summary>Akilli zorlugun o anki sertligi; usta zorlukta ve kariyerde kendi kurallari gecerli.</summary>
        public int Sertlik { get { return Yenilik.Acik(Yeni.AkilliZorluk) && save.akilli && !Usta && !Sonsuz ? save.sertlik : 0; } }
        void SertlikAyarla(bool kazandi) { if (Usta || Sonsuz || !save.akilli) return; save.sertlik = kazandi ? AkilliZorluk.Kazandi(save.sertlik, player.health.Toplam / Mathf.Max(1f, player.health.EnCok), yardim.Seri == 0) : AkilliZorluk.Kaybetti(save.sertlik); }

        /// <summary>Kaybedilen bolum ne kadar ilerlemisti (0..1). Kariyerde rekora gore; bilinmiyorsa -1.</summary>
        public float Ilerleme
        {
            get
            {
                if (level == null || director == null) return -1f; LevelCfg c = level.cfg; float h = Mathf.Max(1, c.hedefSayi); if (Sonsuz) return -1f;
                switch (c.hedef)
                {
                    case Hedef.HayattaKal: return Mathf.Clamp01(levelTime / h); case Hedef.DenizeDok: return Mathf.Clamp01(bolumDenize / h); case Hedef.NisanciAvi: return Mathf.Clamp01(avlanan / h);
                    case Hedef.Indir: case Hedef.Temizle: return Mathf.Clamp01(director.Killed / (c.hedef == Hedef.Indir ? h : (float)Mathf.Max(1, director.Total)));
                    case Hedef.KaptanAvi: return boss != null ? Mathf.Clamp01(1f - boss.CanOrani) : 0f; case Hedef.Fitil: return ozel != null ? Mathf.Clamp01(ozel.sonen / h) : -1f; case Hedef.Borda: return ozel != null && ozel.borda != null ? Mathf.Clamp01(ozel.borda.Batan / h) : -1f; case Hedef.Merdiven: return ozel != null && ozel.merdiven != null ? Mathf.Clamp01(ozel.merdiven.Basamak / h) : -1f; default: return -1f;
                }
            }
        }

        // ---------- Ozel oyun ----------
        /// <summary>Ozel bolum oynaniyorsa isleyisi, yoksa null.</summary>
        public OzelMotor ozel; public bool Ozel { get { return OzelKurali.Mu(levelIndex); } } public int OzelNo { get { return OzelKurali.BolumNo(levelIndex); } } public int OzelModNo { get { return OzelKurali.ModNo(levelIndex); } } public bool ozelIlk;
        /// <summary>Dusman kurallarinin baktigi bolum: ozel bolumler 3. bolum zorlugundan baslar.</summary>
        public int ZorNo { get { return Ozel ? Mathf.Min(11, 2 + OzelNo / 2) : Sonsuz ? 12 : levelIndex; } }
        /// <summary>EG kurallari icin bolum sirasi: ozel oyunun ilk uc bolumu ogretir.</summary>
        public int EgNo { get { return Ozel ? (OzelNo <= 3 ? 0 : 6) : Sonsuz ? 5 : levelIndex; } }
        float egKilitT; int egAkin; bool silahDendi; public bool EgKilitli { get { return egKilitT > 0f; } } public int EgKilitSn { get { return Mathf.CeilToInt(egKilitT); } }
        void EgKilitTick(float dt)
        {
            if (director == null) return; if (director.WaveIndex != egAkin) { egAkin = director.WaveIndex; if (EgKurali.Kilit(level.cfg.egKilit, egAkin)) { egKilitT = EgKurali.KilitSn; ui.hud.Tehlike("DÜMEN KİLİTLENDİ", 3f); ui.hud.Message("15 saniye silahla ve bombayla dayan", 3f); audioHub.Play(Sfx.Block, 0.9f); audioHub.Play(Sfx.Creak, 0.6f); } }
            if (egKilitT > 0f) { egKilitT -= dt; if (egKilitT <= 0f) { ui.hud.Buyuk("DÜMEN AÇILDI", 1.2f); audioHub.Play(Sfx.Kart, 0.8f); world.energy.Ekle(0.5f); } }
        }
        /// <summary>18. bolum: Kaptan'in yerinde Amiral var.</summary>
        public bool Amiral { get { return level != null && level.cfg.amiral; } } public string BossAd { get { return Amiral ? "AMİRAL" : "KAPTAN"; } }
        public Zipkin zipkin; public int zipkinSira; BuzVurusu buzVurusu; public BuzVurusu BuzVurus { get { return buzVurusu; } }
        public void OpenOzel() { if (flow.Go(ScreenId.Ozel)) Olcum.Olay("screen", ("name", "special")); }
        public void OzelOyna(int mod, int n) { if (!BotMode && (!OzelKurali.Acik(save, mod) || n > save.OzelSira(mod))) return; save.ozelMod = mod; Play(OzelKurali.No(mod, n)); }
        /// <summary>Sonuc ve duraklat ekranindan mod listesine.</summary>
        public void OzeleDon() { if (!flow.CanGo(ScreenId.Ozel)) return; UnloadLevel(); acilisBolum = -1; flow.Go(ScreenId.Ozel); }

        /// <summary>KUZEY'de guverte buz tutmus: dusman 5,5 derecede kayar; ayakta duran oyuncu da kayar, comelen tutunur.</summary>
        public float BuzEk { get { return Buzda ? level.cfg.buzEk : 0f; } } public bool Buzda { get { return level != null && level.cfg.mekan == 2; } } bool buzDendi;
        public Vector3 BuzKayis { get { if (!Buzda || player.Comelik || world.tilt.Angle < (player.donanim.krampon ? 16f : 8f) || ozel != null && ozel.isyan != null) return Vector3.zero; Vector3 v = world.SlideVector(); if (v.sqrMagnitude < 1e-5f) return Vector3.zero; if (!buzDendi) { buzDendi = true; ui.hud.Message("Buz üstündesin: ÇÖMEL, yoksa sen de kayarsın", 3.5f); } return v.normalized * Mathf.Lerp(0.8f, 3.4f, Mathf.InverseLerp(8f, 18f, world.tilt.Angle)); } }
        public bool Sonsuz { get { return levelIndex == GameConfig.SonsuzNo; } }
        public readonly Puan puan = new Puan(); public int EgimNo, avlanan, sonToplam; public bool rekorOldu; bool kancaDendi; int sonDalga;
        public void KancaSoyle() { if (kancaDendi) return; kancaDendi = true; ui.hud.Message("Kancalı asker! İpi vur ya da EĞ'i 2 saniye bırakma", 4f); }

        // ---------- Sayac, gorev, olcum ----------

        /// <summary>Profil ve gorev sayaci; biten gorev oyun durmadan bildirilir.</summary>
        public void Say(Sayac t, int n = 1)
        {
            if (BotMode) return; string b = save.iler.Ekle(t, n); if (b == null) return; Kaydet(); ui.hud.OdulKarti("GÖREV TAMAM", Metin.Buyuk(b), "Ödülünü GÖREVLER ekranından al"); audioHub.Play(Sfx.Odul, 0.7f); Olcum.Olay("mission_done", ("name", b));
        }
        public void Kaydet() { save.Store(store); }
        int atis, bombaAtis, dronAcis; public void OlayAtis() { atis++; } public void OlayBomba() { bombaAtis++; }
        void BolumOlay(string ad) { Olcum.Olay(ad, ("chapter", Sonsuz || Ozel ? 0 : levelIndex + 1), ("mode", Ozel ? OzelModNo + 1 : 0), ("stage", Ozel ? OzelNo : 0), ("career", Sonsuz), ("hard", save.usta), ("sec", Mathf.RoundToInt(levelTime)), ("hp", Mathf.CeilToInt(Mathf.Max(0f, player.health.Hp))), ("tilts", egmeSayisi), ("sea", bolumDenize), ("kills", director != null ? director.Killed : 0), ("shots", atis), ("grenades", bombaAtis), ("drone", dronAcis), ("wave", Akin + 1), ("weapon", player.durumlar[Gercek.Var ? 2 : 0].tanim.kod), ("shoulder", save.omuz)); }
        void CpVer(int n) { if (BotMode || n <= 0) return; save.env.cp += n; bolumCp += n; }
        void XpVer(int n) { if (BotMode || n <= 0) return; save.XpEkle(n); bolumXp += n; }
        /// <summary>Odullu reklam: bolum sonunda CP iki katina cikar.</summary>
        public void CpKatla() { if (cpKatlandi) return; gelir.Odullu("cp_x2", () => { cpKatlandi = true; save.env.cp += bolumCp; bolumCp *= 2; Kaydet(); ui.Yenile(); }); }
        /// <summary>Odullu reklam: bolumde bir kez, kaldigi yerden yarim canla.</summary>
        public bool CanlanVar { get { return !Sonsuz && !canlandi && level != null && !HasarAsti && !(ozel != null && ozel.Kayip) && gelir.OdulluVar && flow.Current == ScreenId.Lose; } }
        public void Canlan() { if (CanlanVar) gelir.Odullu("revive", CanlanSimdi); }
        public void CanlanSimdi()
        {
            if (canlandi || level == null || flow.Current != ScreenId.Lose) return; canlandi = true; losses--; yardim.Geri(); player.health.Canlan(0.6f); foreach (Enemy e in enemies.ToArray()) if (e.Alive && !e.cfg.yuvada && (e.transform.position - player.transform.position).sqrMagnitude < 36f) e.Savrul((e.transform.position - player.transform.position).normalized * 6f + Vector3.up * 2f, 0f, Kaynak.Silah);
            flow.Go(ScreenId.Game); ui.hud.Tehlike("AYAĞA KALK!", 1.4f);
        }
        /// <summary>Odullu reklam: kaptan bolumunden once bir bomba ve dolu dron.</summary>
        public bool TakviyeVar { get { return gelir.OdulluVar && ekBomba == 0; } } public void Takviye() { gelir.Odullu("captain_boost", () => { ekBomba = 1; PlayLatest(); }); }
        public void SilahDene(int no) { gelir.Odullu("try_weapon", () => { player.denemeSilah = no; Olcum.Olay("weapon_try", ("weapon", Cephane.Silahlar[no].kod)); ui.Bilgi(Cephane.Silahlar[no].ad + " sıradaki bölümde sende"); ui.Yenile(); }); }
        public void SonsuzOyna() { if (save.unlocked > 6 || BotMode) Play(GameConfig.SonsuzNo); }

        /// <summary>Gorev tamam mi.</summary>
        bool HedefTamam()
        {
            LevelCfg c = level.cfg;
            switch (c.hedef)
            {
                case Hedef.HayattaKal: return levelTime >= c.hedefSayi;
                case Hedef.DenizeDok: return bolumDenize >= c.hedefSayi;
                case Hedef.NisanciAvi: return avlanan >= c.hedefSayi;
                case Hedef.Indir: return director.Killed >= c.hedefSayi;
                case Hedef.KaptanAvi: return kaptanGitti;
                case Hedef.Fitil: return ozel != null && ozel.sonen >= c.hedefSayi;
                case Hedef.Borda: return ozel != null && ozel.borda != null && ozel.borda.Batan >= c.hedefSayi && (ozel.borda.hal != BordaModel.Hal.Batiyor || ozel.borda.t < 1.6f);
                case Hedef.Merdiven: return ozel != null && ozel.merdiven != null && ozel.merdiven.Bitti;
                default: return false;
            }
        }
        const int DenizTurEnCok = 4; int denizTur; public int DenizTur { get { return denizTur; } }
        bool kaptanGitti; /// <summary>Hasar sinirli bolumde sinir asildi.</summary>
        public bool HasarAsti { get { return level != null && level.cfg.hasarSinir > 0 && player.health.Toplam > level.cfg.hasarSinir; } }
        public string HedefYazi()
        {
            LevelCfg c = level.cfg;
            switch (c.hedef)
            {
                case Hedef.HayattaKal: int k = Mathf.Max(0, Mathf.CeilToInt(c.hedefSayi - levelTime)); return "HAYATTA KAL  " + k / 60 + ":" + (k % 60).ToString("00");
                case Hedef.DenizeDok: return "DENİZE DÖK  " + Mathf.Min(bolumDenize, c.hedefSayi) + "/" + c.hedefSayi;
                case Hedef.NisanciAvi: return "NİŞANCI AVI  " + Mathf.Min(avlanan, c.hedefSayi) + "/" + c.hedefSayi;
                case Hedef.Indir: return "İNDİR  " + Mathf.Min(director.Killed, c.hedefSayi) + "/" + c.hedefSayi;
                case Hedef.KaptanAvi: return boss != null ? "KAPTAN'I YEN" : kaptanGitti ? "" : "KAPTAN GELİYOR";
                case Hedef.Fitil: return "SÖNDÜR  " + Mathf.Min(ozel.sonen, c.hedefSayi) + "/" + c.hedefSayi;
                case Hedef.Borda: return "BATIR  " + Mathf.Min(ozel.borda.Batan, c.hedefSayi) + "/" + c.hedefSayi;
                case Hedef.Merdiven: return "MERDİVEN  " + Mathf.Min(ozel.merdiven.Basamak + 1, c.hedefSayi) + "/" + c.hedefSayi;
                default: return Sonsuz ? "AKIN " + (director.WaveIndex + 1) + "  " + KariyerKurali.KademeAd[Kademe] : "Akın " + Mathf.Min(director.WaveIndex + 1, director.WaveCount) + "/" + director.WaveCount + "  Düşman: " + director.Remaining;
            }
        }

        // ---------- Kariyer ----------

        int yazilan, komutanSayisi, kademeSon; public int rutbeOnce; public bool KariyerBitti; public Enemy komutan;
        /// <summary>Komutan ayaktayken cevresindeki askerler hizlanir.</summary>
        public bool KomutaVar(Enemy e) { return komutan != null && komutan.Alive && e != komutan && e.kind != EnemyKind.Kaptan; }

        /// <summary>Puan her akinda, duraklatinca ve cikarken kaydedilir: olmeden birakan da rekorunu ve rutbesini korur.</summary>
        void KariyerKaydet()
        {
            if (!Sonsuz || director == null || level == null) return;
            save.XpEkle(puan.Toplam - yazilan); bolumXp += Mathf.Max(0, puan.Toplam - yazilan); yazilan = puan.Toplam;
            save.enIyiAkin = Mathf.Max(save.enIyiAkin, Akin + 1); if (puan.Toplam > 0) rekorOldu |= save.RekorMu(levelIndex, puan.Toplam);
            save.Store(store);
        }

        /// <summary>Duraklat ekranindan: kosuyu bitirir, sonucu gosterir.</summary>
        public void KariyerBitir()
        {
            if (!Sonsuz || !flow.CanGo(ScreenId.Lose)) return;
            KariyerKaydet(); KariyerBitti = true; BolumOlay("career_end"); audioHub.Play(rekorOldu ? Sfx.Odul : Sfx.Win, 0.9f); flow.Go(ScreenId.Lose);
        }

        public static int Bugun { get { return (System.DateTime.Now.Date - new System.DateTime(2026, 1, 1)).Days; } }
        /// <summary>Kariyerin baslayacagi kademe: ulasilmis kademeler arasinda doner.</summary>
        public void KademeSec() { save.basKademe = (Mathf.Min(save.basKademe, KariyerKurali.AcikKademe(save.enIyiAkin)) + 1) % (KariyerKurali.AcikKademe(save.enIyiAkin) + 1); save.Store(store); ui.Show(flow.Current); }

        void KademeKur(bool ilk)
        {
            int a = Akin, k = Kademe; if (world.dalga != null) world.dalga.Sikligi(KariyerKurali.DalgaAralik(a));
            if (GercekDunya.Acik) { bool k0 = GercekDunya.I.karart > 0.5f, k1 = KariyerKurali.Karanlik(a); GercekDunya.I.Gecis(KariyerKurali.Hava(a), KariyerKurali.Yagmur(a), k1); if (k1 && !k0) { audioHub.Play(Sfx.Block, 0.8f); ui.hud.Message("Işıklar kesildi", 2.5f); } }
            if (ilk) { kademeSon = k; return; }
            if (k != kademeSon) { kademeSon = k; ui.hud.Buyuk(KariyerKurali.KademeAd[k] + " KADEME", 2.4f); ui.hud.Message(KariyerKurali.KademeNot[k], 5f); audioHub.Play(Sfx.Odul, 0.7f); }
            else ui.hud.Buyuk("AKIN " + (a + 1), 1.2f);
        }

        /// <summary>Kaptan yari canda destek cagirir.</summary>
        public void Destek() { int n = Sonsuz ? Mathf.Min(4, KariyerKurali.BossSeviye(Akin)) : 2; director.Takviye(EnemyKind.Asker, n); ui.hud.Message((Amiral ? "Amiral" : "Kaptan") + " destek çağırdı!", 3f); }

        void KomutanDustu()
        {
            KomutanOdulu o = KariyerKurali.Odul(komutanSayisi++); player.KomutanOduluAl(o);
            ui.hud.OdulKarti("KOMUTAN ÖDÜLÜ", KariyerKurali.OdulAd(o), KariyerKurali.OdulNot(o)); audioHub.Play(Sfx.Odul, 0.8f); Haptic(1); CpVer(CpKurali.Komutan);
        }

        /// <summary>Kariyerde kosu surerken yer degisir: can, mermi, puan ve oduller aynen kalir. Yalniz akin arasinda, guverte bosken.</summary>
        void MekanTasi()
        {
            if (dron != null) dron.Kapat(); dronGorus.Kapat(this); touch.DronModu = false; yay.Kapat(); zipkin.Bitir();
            for (int i = dying.Count - 1; i >= 0; i--) { dying[i].Despawn(); pool[dying[i].kind].Push(dying[i]); } dying.Clear(); fx.Clear();
            KariyerKurali.MekanKur(cfg.sonsuz, sonDalga); level.Dispose(); MenuMekan(cfg.sonsuz.mekan); if (GercekDunya.Acik) GercekDunya.I.Hava(levelIndex); level = LevelBuilder.Build(cfg, cfg.sonsuz); player.Tasi(level.playerStart); buzDendi = false; Isit();
        }

        /// <summary>Kariyerde her akinda kayit ve kademe; iki akinda bir yeni patlayan variller.</summary>
        void SonsuzTick()
        {
            if (director.WaveIndex == sonDalga) return; if (guc[KosuGucu.BombaKemeri] > 0) player.bomba += guc[KosuGucu.BombaKemeri]; if (!Sonsuz) { sonDalga = director.WaveIndex; return; }
            sonDalga = director.WaveIndex; Say(Sayac.Akin); CpVer(CpKurali.Akin); player.bomba = Mathf.Min(player.BombaHak + 1, player.bomba + 1); director.EnCokCanli = Mathf.Min(14, cfg.feel.maxAliveEnemies + sonDalga / 2); KariyerKaydet(); bool tasindi = KariyerKurali.Mekan(sonDalga) != level.cfg.mekan; if (tasindi) MekanTasi(); KademeKur(false); if (tasindi) { ui.hud.Buyuk(level.cfg.mekan == 2 ? "KUZEY'E GEÇTİN" : "ADAYA DÖNDÜN", 2.4f); return; } if (sonDalga % 2 == 1) return;
            int acik = 0; for (int i = 0; i < level.barrels.Count; i++) if (level.barrels[i].gameObject.activeSelf) acik++;
            for (int i = acik; i < 5; i++)
                for (int d = 0; d < 12; d++)
                {
                    Vector3 p = new Vector3(Random.Range(-level.halfW + 1.3f, level.halfW - 1.3f), 0.6f, Random.Range(-level.halfL + 6f, level.halfL - 6f)); NavMeshHit h;
                    if ((p - player.transform.position).sqrMagnitude < 16f || !NavMesh.SamplePosition(new Vector3(p.x, 0f, p.z), out h, 0.2f, NavMesh.AllAreas)) continue;
                    level.barrels.Add(i == acik && Yenilik.Acik(Yeni.KirikSandik) ? Barrel.Sandik(level.root.transform, new Vector3(p.x, 0.43f, p.z), sonDalga % 4 == 0) : Barrel.Create(level.root.transform, p, true)); break;
                }
        }

        public float HasarK { get { return Sonsuz ? KariyerKurali.Hasar(Akin) : (Usta ? (Efsane ? EfsaneKurali.Hasar : UstaKurali.Hasar) : yardim.Hasar * AkilliZorluk.Hasar(Sertlik) * (NisanDestek ? OtoNisan.Hasar(save.nisanPay) : 1f)) * (level != null ? level.cfg.hasarK : 1f); } }
        /// <summary>Kariyerde dusman giderek dayaniklilasir; Kaptan her gelisinde bir seviye atlar.</summary>
        public float CanKat(EnemyKind k)
        {
            if (k == EnemyKind.Kaptan) return Sonsuz ? KariyerKurali.BossCan(Akin) : 1.4f * yardim.Hasar * level.cfg.kaptanK;
            return Sonsuz ? KariyerKurali.Can(Akin) : level.cfg.canK * (Usta ? (Efsane ? EfsaneKurali.Can : UstaKurali.Can) : AkilliZorluk.Can(Sertlik));
        }
        public float UyariK { get { return Sonsuz ? KariyerKurali.Uyari(Akin) : (Usta ? (Efsane ? EfsaneKurali.Uyari : UstaKurali.Uyari) : yardim.Uyari * AkilliZorluk.Uyari(Sertlik) * (NisanDestek ? OtoNisan.Uyari(save.nisanPay) : 1f)) * (level != null ? level.cfg.uyariK : 1f); } }
        bool NisanDestek { get { return save.akilli && Yenilik.Acik(Yeni.OtoNisan); } }
        public bool Efsane { get { return !Sonsuz && save.usta && save.efsane && Yenilik.Acik(Yeni.Efsane); } }
        public void ZorlukDegis() { save.ZorlukDegis(); save.Store(store); ui.Show(flow.Current); }
        public readonly Zincir zincir = new Zincir();
        /// <summary>Egme dersi: 1. bolumde dusman yaklasinca zaman agirlasir ve oyuncu ilk kez eger.</summary>
        public bool Ders { get { return dersT > 0f; } }
        float dersT, agirT, miknatisT; bool dersOldu, miknatisDendi;
        public bool Cutscene; public bool kartGecildi; KacisSahnesi kacis; bool karartildi; float karartT;
        Vector3 cutFrom; Quaternion cutRot;

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            cfg = Resources.Load<GameConfig>("GameConfig");
            if (cfg == null) cfg = ScriptableObject.CreateInstance<GameConfig>();
            store = StoreOverride != null ? StoreOverride : new PlayerPrefsStore();
            save = SaveData.Load(store, cfg.levels.Length);
            if (!Dil.Yuklu) { TextAsset dl = Resources.Load<TextAsset>("Dil/en"); if (dl != null) Dil.Yukle(dl.text); }
            Dil.Sec(DilTest > 0 ? DilTest : save.dil, Application.systemLanguage == SystemLanguage.Turkish);
            flow = new ScreenFlow();
            flow.Changed += OnScreen;

            GameObject camGo = new GameObject("Kamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(transform, false);
            cam = camGo.AddComponent<Camera>();
            cam.enabled = !CizimKapali;
            camGo.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Pal.Sky;
            cam.fieldOfView = cfg.feel.cameraFov;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 250f;
            camGo.transform.SetPositionAndRotation(new Vector3(0f, 6f, -20f), Quaternion.Euler(10f, 0f, 0f));

            world = Child("Dunya").AddComponent<WorldTilt>();
            world.Init(cfg);
            fx = Child("Efektler").AddComponent<Fx>();
            fx.Init();
            audioHub = Child("Ses").AddComponent<AudioHub>();
            audioHub.Init();
            enemyRoot = Child("Dusmanlar").transform;
            for (int k = 0; k < cfg.enemies.Length; k++) pool[(EnemyKind)k] = new Stack<Enemy>();

            touch = gameObject.AddComponent<TouchInput>();
            touch.save = save; touch.cfg = cfg;

            gelir = new Gelir(this); yay = new BombaYay(transform);
            player = Child("Oyuncu").AddComponent<PlayerController>();
            player.Init(this, cam.transform);
            player.Goster(false);
            player.gameObject.SetActive(false);

            ui = gameObject.AddComponent<UIManager>();
            ui.Build(this);

            gameObject.AddComponent<Kalite>();
            if (BotMode) { bot = new BotInput(this); input = bot; } else input = touch;
            ApplySettings();
            save.iler.Hazirla(Bugun); if (!BotMode && StoreOverride == null && save.dogum == 0) flow.Go(ScreenId.Yas); else ui.Show(flow.Current);
            ApplyTime(); if (!BotMode) gelir.Basla();
        }

        GameObject Child(string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            return go;
        }

        // ---------- Ekran gecisleri ----------

        public int SonBolum { get { return Mathf.Clamp(save.unlocked, 1, cfg.levels.Length) - 1; } }
        public void PlayLatest() { Play(SonBolum); }
        /// <summary>Bu bolumun bolgesi (platform, ada) ilk kez mi acilacak.</summary>
        public bool IlkAcilis(int index) { return index >= 0 && Gercek.Var && !BotMode && (isitAda != cfg.Bolum(index).mekan || GercekDunya.Acik && !GercekDunya.I.Hazir(isitAda)); }

        public void Play(int index)
        {
            if (index < 0 || index > GameConfig.SonsuzNo && !OzelKurali.Mu(index)) return;
            if (!flow.CanGo(ScreenId.Game)) return;
            LoadLevel(index);
            flow.Go(ScreenId.Game);
        }

        public void Restart() { Play(levelIndex); }
        public void NextLevel() { if (Ozel) { int o = Mathf.Min(OzelKurali.EnCok, OzelNo + 1), m = OzelModNo; if (BotMode) OzelOyna(m, o); else gelir.BolumArasi("next_stage", () => OzelOyna(m, o)); return; } if (!BotMode && Techizat.Bekleyen(save) > 0 && (!kartGecildi || levelIndex >= cfg.levels.Length - 1)) { kartGecildi = true; OpenGelistir(); return; } int s = Mathf.Min(levelIndex + 1, cfg.levels.Length - 1); if (BotMode) Play(s); else gelir.BolumArasi("next_chapter", () => Play(s)); }
        public void Resume() { if (flow.Current == ScreenId.Pause) flow.Go(ScreenId.Game); }
        public void PauseGame() { if (flow.Current == ScreenId.Game) flow.Go(ScreenId.Pause); }
        public void OpenOyna() { flow.Go(ScreenId.Oyna); }
        public void OpenLevelSelect() { flow.Go(ScreenId.LevelSelect); }
        public void OpenSettings() { flow.Go(ScreenId.Settings); }
        public void OpenGelistir() { flow.Go(ScreenId.Gelistir); }
        ScreenId cepDon = ScreenId.MainMenu; public void OpenCephanelik() { cepDon = flow.Current; if (flow.Go(ScreenId.Cephanelik)) Olcum.Olay("screen", ("name", "armory")); } public void CephaneliktenDon() { if (!flow.Go(cepDon)) flow.Go(ScreenId.MainMenu); }
        public void OpenGorev() { save.iler.Hazirla(Bugun); ui.GorevSekmeSec(); if (flow.Go(ScreenId.Gorev)) Olcum.Olay("screen", ("name", "missions")); } public void OpenProfil() { if (flow.Go(ScreenId.Profil)) Olcum.Olay("screen", ("name", "profile")); } public void OpenDugmeler() { flow.Go(ScreenId.Dugmeler); }
        public void OmuzDegis() { save.omuz = !save.omuz; Kaydet(); if (ui.hud != null && flow.Current == ScreenId.Game) ui.hud.Buyuk(save.omuz ? "3. ŞAHIS KAMERA" : "1. ŞAHIS KAMERA", 0.8f, true); Olcum.Olay("camera", ("shoulder", save.omuz)); }
        public void KartSec(int i)
        {
            Guc[] k = Techizat.Kartlar(save); if (i >= k.Length || !Techizat.Sec(save, k[i])) return;
            save.Store(store); audioHub.Play(Sfx.Odul, 0.8f); Haptic(1); if (Techizat.Bekleyen(save) > 0) ui.Show(ScreenId.Gelistir); else flow.Back();
        }
        public void Back() { flow.Back(); }

        public void ToMenu()
        {
            if (flow.Current == ScreenId.MainMenu) return;
            if (!flow.CanGo(ScreenId.MainMenu)) return;
            if (level != null && flow.Current == ScreenId.Pause && !BotMode) BolumOlay("chapter_quit"); UnloadLevel(); acilisBolum = -1;
            flow.Go(ScreenId.MainMenu);
        }

        void OnScreen(ScreenId id)
        {
            if (id == ScreenId.Pause) KariyerKaydet();
            ui.Show(id); if (id == ScreenId.Game && Acilis) ui.hud.gameObject.SetActive(false);
            touch.ResetTouches();
            if (id != ScreenId.Game) { audioHub.Loop(Sfx.Creak, 0f); audioHub.Loop(Sfx.Heli, 0f); }
            ApplyTime();
        }

        public void SaveSettings() { save.Store(store); ApplySettings(); }

        public void ApplySettings() { AudioListener.volume = save.volume; }

        // ---------- Bolum ----------

        void LoadLevel(int index)
        {
            dronGorus.Kapat(this); touch.DronModu = false; yay.Kapat(); UnloadLevel(); yazilan = komutanSayisi = 0; KariyerBitti = false; rutbeOnce = save.Rutbe; askerSira = 0; bolumCp = bolumXp = atis = bombaAtis = dronAcis = 0; canlandi = cpKatlandi = false; kancaDendi = false;
            levelIndex = index; yardim.Basla(index); if (Sonsuz) KariyerKurali.MekanKur(cfg.sonsuz, Mathf.Min(save.basKademe, KariyerKurali.AcikKademe(save.enIyiAkin)) * KariyerKurali.Boy);
            MenuMekan(cfg.Bolum(index).mekan); world.Gercekci(true); if (GercekDunya.Acik) GercekDunya.I.Hava(index);
            world.dalga = new DalgaModel(cfg.Bolum(index).dalgaAralik, cfg.Bolum(index).seed + yardim.Seri); introT = 0f;
            level = LevelBuilder.Build(cfg, cfg.Bolum(index));
            int ilkKademe = Sonsuz ? Mathf.Min(save.basKademe, KariyerKurali.AcikKademe(save.enIyiAkin)) : 0, ilkAkin = ilkKademe * KariyerKurali.Boy;
            director = new WaveDirector(level.cfg, Usta ? cfg.feel.maxAliveEnemies + level.cfg.canliEk + (Efsane ? EfsaneKurali.CanliEk : 0) : Mathf.Max(3, cfg.feel.maxAliveEnemies + level.cfg.canliEk - yardim.Seri * 2) + AkilliZorluk.Canli(Sertlik), Usta ? (Efsane ? EfsaneKurali.Aralik : UstaKurali.Aralik) : AkilliZorluk.Aralik(Sertlik), ilkAkin); director.Beklet = KartBeklet; guc.Reset(); huner.Reset(); barut.Clear(); barutSay = 0; gucAkin = -1; ilkAkinNo = ilkAkin; sonNefesBitti = sonGosterildi = GucAcik = false; sonT = 0f; sonOlum = -9f; ui.GucKapat(); if (ilkAkin > 0) director.EnCokCanli = Mathf.Min(14, cfg.feel.maxAliveEnemies + ilkAkin / 2);
            player.gameObject.SetActive(true); if (!cfg.Bolum(index).KaptanVar || Sonsuz) ekBomba = 0; if (zipkin == null) zipkin = new Zipkin(this); zipkinSira = 0; buzVurusu = level.cfg.amiral ? new BuzVurusu() : null;
            kartGecildi = false; karartildi = false; karartT = 0f; Isit();
            player.Place(level.playerStart, 0f, level.halfW, level.halfL, level.cfg.shotgun);
            if (OzelKurali.Mu(index)) { ozel = new OzelMotor(this, index); ozel.SilahKur(); } kaptanGitti = buzDendi = false;
            egKilitT = 0f; egAkin = director.WaveIndex; world.EgimSuresi(player.donanim.egimSure); world.ResetState();
            bool egmedi = yardim.Seri > 0 && egmeSayisi == 0; if (egmeBolum) { save.egmesiz = egmeSayisi > 0 ? 0 : Mathf.Min(9, save.egmesiz + 1); egmeBolum = false; } denizTur = 0; ornek.Reset(); ornekGerek = Yenilik.Acik(Yeni.EgmeOrnegi) && !Sonsuz && ozel == null && buzVurusu == null && EgmeOrnegi.Gerek(save.egmesiz, egmedi); if (save.egmesiz >= 2) egmedi = true; levelTime = 0f; egmeSayisi = 0; bolumDenize = 0; Escaping = false; hitStop = 0f; zincir.Reset(); dersT = agirT = 0f; dersOldu = index != 0 && !egmedi || ozel != null;   // hic egmeden kaybedene ders yeniden verilir
            miknatisDendi = false; miknatisT = 0f;
            string msg = (index + 1) + ". Bölüm: " + level.cfg.title;
            if (index == 0) msg = "Sol parmak yürür, sağ parmak bakar. ATEŞ'e basılı tut, DÜRBÜN yakınlaştırır";
            string yeni = ozel != null ? OzelNotu() : BolumNotu(index); if (yeni != null) msg = yeni;
            ui.hud.Message(msg, index == 0 ? 5.5f : (yeni != null ? 5f : 3f));
            if (index == 6) { AdaGirisi(); player.SilahAl(3); }
            puan.Reset(); EgimNo = 0; avlanan = 0; sonDalga = ilkAkin; rekorOldu = false; if (Sonsuz) KademeKur(true);
            for (int i = 0; i < ilkKademe; i++) player.KomutanOduluAl(KariyerKurali.Odul(komutanSayisi++));   // atlanan kademelerin komutan odulleri elinde baslar
            dron = new DronModel(player.donanim.dron + (ozel != null && ozel.pil != null ? 2f : 0f)); tirmanDendi = false; ekBomba = 0; AcilisBasla(index); if (!BotMode) BolumOlay("chapter_start");
        }

        string OzelNotu()
        {
            string gorev = "Görev: " + OzelKurali.HedefAd(level.cfg); if (OzelNo == 1) return OzelKurali.Not[OzelModNo]; if (OzelKurali.YeniKural(OzelNo)) return "Yeni kural: " + OzelKurali.KuralAd(OzelNo) + ". " + gorev; return OzelNo + ". Bölüm. " + gorev;
        }

        /// <summary>Adada her bolum yeni bir seyi tek satirla tanitir.</summary>
        static string BolumNotu(int i)
        {
            switch (i)
            {
                case 1: return "Yeni: EL BOMBASI, basılı tut ve bırak. Görev: 8 düşmanı DENİZE DÖK";
                case 2: return "Yeni: DRON, düşmanı yukarıdan gör. Kalkan mermi geçirmez, EĞ ile devir";
                case 3: return "Pompalı sende! Görev: karanlıkta 45 saniye HAYATTA KAL";
                case 5: return "Keskin tabanca sende: kafadan tek kurşun";
                case 6: return "Hafif makineli sende! Kırmızı varile ateş et, patlasın";
                case 7: return "Görev: 4 NİŞANCI. Lazerden kaç, EĞ: tutunurken tek kurşun";
                case 8: return "Görev: 60 saniye HAYATTA KAL. İki uçtan geliyorlar";
                case 9: return "Görev: 14 düşmanı DENİZE DÖK. Dalgayla aynı yöne EĞ";
                case 10: return "Gece baskını: iki uçtan geliyorlar";
                case 12: return "Güverte buz: düşman daha erken kayar. Gemi yatınca sen de kayarsın, ÇÖMEL"; case 13: return "Yeni: turuncu ZIPKINCI. Görev: 15 düşmanı DENİZE DÖK"; case 14: return "Kar fırtınası! 70 saniye HAYATTA KAL. DRON'un termali tipiyi deler";
                case 15: return "Görev: 5 NİŞANCI, zifiri karanlıkta. Lazerleri seni ele verir, seninki onları"; case 16: return "Son hat: iki uçtan geliyorlar ve kramponlular, daha zor kayarlar"; case 17: return "AMİRAL burada. Siren çalınca ÇÖMEL: gemiyi buza vuracak";
                case GameConfig.SonsuzNo: return "KARİYER: " + KariyerKurali.KademeNot[0];
                case 11: return "Kaptan burada. Ayaklarını vur, sonra denize dök";
                default: return null;
            }
        }

        /// <summary>Adaya ilk varis: birakan helikopter tepeden gecip uzaklasir.</summary>
        void AdaGirisi()
        {
            if (BotMode || !Gercek.Var) return;
            Helicopter h = Helicopter.Create(level.root.transform, new Vector3(1.5f, 5f, -6f), 1f, false); h.Leave(); introT = 7f;
        }

        void UnloadLevel()
        {
            GucAcik = false; if (ui != null) ui.GucKapat(); KariyerKaydet(); if (zipkin != null) zipkin.Bitir(); world.zorla = 0f; if (ozel != null) { ozel.Bitir(); ozel = null; }
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Despawn();
                pool[enemies[i].kind].Push(enemies[i]);
            }
            enemies.Clear(); boss = komutan = null;
            for (int i = dying.Count - 1; i >= 0; i--) { dying[i].Despawn(); pool[dying[i].kind].Push(dying[i]); }
            dying.Clear();
            fx.Clear();
            Cutscene = false;
            if (level != null) { level.Dispose(); level = null; }
            kacis = null; heli = null; iskele = null; director = null; Escaping = false;
            world.ResetState();
            if (player != null) { player.gameObject.SetActive(false); player.Goster(false); }
        }

        bool TrySpawn(EnemyKind kind)
        {
            Vector3 pp = player.transform.position;
            Vector3 pos; bool tirman = false;
            if (cfg.Enemy(kind).yuvada) { if (!YuvaSec(out pos)) return false; }
            else
            {
                bool arka = (level.cfg.pusu || (Sonsuz && Kademe >= 3)) && director.Spawned % 2 == 1; int sik = Tirmanis.Siklik(ZorNo);
                bool yan = !arka && sik > 0 && (kind == EnemyKind.Kosucu || kind == EnemyKind.Asker) && director.Spawned % sik == sik - 1;
                if (arka && PickSpawn(director.Spawned % 4 == 1 ? level.backSpawns : level.kenarlar, pp, out pos) || yan && PickSpawn(level.kenarlar, pp, out pos)) tirman = true;
                else if (!PickSpawn(level.spawns, pp, out pos)) { if (!PickSpawn(level.backSpawns, pp, out pos)) return false; tirman = true; }
            }
            Enemy e = pool[kind].Count > 0 ? pool[kind].Pop() : Enemy.Create(this, kind, enemyRoot);
            e.Spawn(pos, pp);
            enemies.Add(e); if (tirman) Tirmandir(e, pos);
            if (kind == EnemyKind.Kaptan) { ui.hud.Buyuk(Sonsuz ? "KAPTAN  SEVİYE " + KariyerKurali.BossSeviye(Akin) : BossAd + " GELDİ", 2f); audioHub.Play(Sfx.Thunder, 0.6f); boss = e; }
            if (kind == EnemyKind.Komutan) { ui.hud.Buyuk("KOMUTAN GELDİ", 2f); ui.hud.Message("Altın ışıklı komutanı indir: ödül onda", 4f); audioHub.Play(Sfx.Warn, 0.9f); komutan = e; }
            if (kind == EnemyKind.Nisanci) ui.hud.Buyuk("NİŞANCI KULEDE", 1.4f);
            if (kind == EnemyKind.Miknatisli && !miknatisDendi) { miknatisDendi = true; ui.hud.Message("Mıknatıslı eğimde kaymaz! Önce ayağındaki mavi ışığı vur", 6f); }
            return true;
        }

        /// <summary>Borda: bottan bir asker kupesteye tirmanir.</summary>
        public bool BotAskeri(float yan, bool kosucu)
        {
            if (enemies.Count >= Mathf.Min(14, cfg.feel.maxAliveEnemies + 2 + level.cfg.canliEk)) return false; EnemyKind k = kosucu ? EnemyKind.Kosucu : EnemyKind.Asker; Vector3 en = Vector3.zero; int n = 0;
            for (int i = 0; i < level.kenarlar.Count; i++) { Vector3 s = level.kenarlar[i]; if (Mathf.Sign(s.x) != yan || Mathf.Abs(s.z - BotGemi.YanZ(yan)) > 8f || (s - player.transform.position).sqrMagnitude < 9f) continue; n++; if (Random.Range(0, n) == 0) en = s; } if (n == 0) return false;
            Enemy e = pool[k].Count > 0 ? pool[k].Pop() : Enemy.Create(this, k, enemyRoot); e.Spawn(en, player.transform.position); enemies.Add(e); director.Ekle(); Tirmandir(e, en); return true;
        }

        bool tirmanDendi;
        /// <summary>En yakin kupesteye halat atar; yonu oyuncuya bildirilir.</summary>
        void Tirmandir(Enemy e, Vector3 ic)
        {
            float x = level.halfW - Mathf.Abs(ic.x), z = level.halfL - Mathf.Abs(ic.z); Vector3 d = x < z ? new Vector3(Mathf.Sign(ic.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(ic.z));
            e.Tirman(ic, d); Vector3 v = ic - player.transform.position; float a = Mathf.DeltaAngle(player.yaw, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg), m = Mathf.Abs(a);
            if (!tirmanDendi) { tirmanDendi = true; ui.hud.Message("Halatla tırmanıyorlar, vur düşsün", 2.8f); }
            else if (m > 40f) ui.hud.Tehlike(m > 135f ? "ARKANDA!" : (a > 0f ? "SAĞINDA!" : "SOLUNDA!"), 0.9f, true);
        }

        // ---------- Dron ve acilis ----------

        public DronModel dron = new DronModel(0f); public readonly DronGorus dronGorus = new DronGorus(); public static bool AcilisKapali; int acilisBolum = -1; float acilisT; const float AcilisSure = 2.8f;
        public bool Acilis { get { return acilisT > 0f; } }
        /// <summary>Bolum basi: gemi ustten gorunur, kamera oyuncunun omzuna iner. Dokununca gecilir.</summary>
        void AcilisTick(float udt)
        {
            acilisT -= Mathf.Min(udt, 0.1f); bool gec = Input.GetMouseButtonDown(0); for (int i = 0; i < Input.touchCount; i++) gec |= Input.GetTouch(i).phase == TouchPhase.Began; if (gec) acilisT = 0f;
            Vector3 goz = player.EyePos; Quaternion son = Quaternion.Euler(0f, player.yaw, 0f); bool film = Yenilik.Acik(Yeni.BolumAcilisi);
            if (acilisT <= 0f) { acilisT = 0f; ui.AcilisYazi(null, null, 0f); ui.hud.gameObject.SetActive(true); player.Goster(true); touch.ResetTouches(); cam.transform.SetPositionAndRotation(goz, son); return; }
            float u = 1f - acilisT / (film ? FilmSure : AcilisSure), gorus = player.gun.Fov > 0f ? player.gun.Fov : cfg.feel.cameraFov;
            if (film)
            {
                // Once mekani tanitan alcak ucus, sonra tepeden guverte, sonra oyuncunun gozu
                Vector3 a = AcilisYer(level.cfg.mekan, 0), b = AcilisYer(level.cfg.mekan, 1), t = new Vector3(0f, 0.5f, 2f), ust1 = new Vector3(1.2f, 27f, -5f); const float K1 = 0.46f; float k1 = Mathf.Clamp01(u / K1), k2 = Mathf.Clamp01((u - K1) / (1f - K1)); k1 = 1f - (1f - k1) * (1f - k1); k2 = k2 * k2 * (3f - 2f * k2);
                Vector3 p1 = Vector3.Lerp(a, b, k1), p2 = (1f - k2) * (1f - k2) * p1 + 2f * k2 * (1f - k2) * ust1 + k2 * k2 * goz; Quaternion q1 = Quaternion.LookRotation(t - p1);
                cam.transform.SetPositionAndRotation(p2, Quaternion.Slerp(q1, son, Mathf.Clamp01((k2 - 0.25f) / 0.75f))); cam.fieldOfView = Mathf.Lerp(48f, gorus, k2);
                ui.AcilisYazi(Ozel ? OzelKurali.Ad[OzelModNo] : Sonsuz ? "KARİYER" : (levelIndex + 1) + ". BÖLÜM", Ozel ? OzelNo + ". BÖLÜM" : Sonsuz ? "" : Metin.Buyuk(level.cfg.title), Mathf.Clamp01(u / 0.10f) * Mathf.Clamp01((0.80f - u) / 0.12f)); return;
            }
            float k = Mathf.Clamp01((u - 0.35f) / 0.65f); k = k * k * (3f - 2f * k);
            Vector3 ust = new Vector3(Mathf.Lerp(2.5f, 0f, u), 32f, -3f + 3f * u);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(ust, goz, k) + new Vector3(0f, 0f, -6f * Mathf.Sin(k * Mathf.PI)), Quaternion.Slerp(Quaternion.Euler(86f, 0f, 0f), son, Mathf.Clamp01(k * 1.08f)));
            cam.fieldOfView = Mathf.Lerp(62f, gorus, k);
        }
        /// <summary>Test: acilisin istenen anina atlar.</summary>
        public void AcilisAn(float u) { acilisT = Mathf.Max(0.001f, (1f - u) * FilmSure); }
        const float FilmSure = 3.4f;
        /// <summary>Acilis kamerasinin baslangic ve bitis yeri: PLATFORM denizden alcak yaklasma, ADA kiyidan, KUZEY buzun ustunden.</summary>
        Vector3 AcilisYer(int mekan, int i)
        {
            float w = level.halfW, l = level.halfL; if (mekan == 1) return i == 0 ? new Vector3(w + 13f, 7.5f, l * 0.55f) : new Vector3(w + 9f, 6.2f, -l * 0.25f);
            if (mekan == 2) return i == 0 ? new Vector3(-w - 15f, 4.2f, -l * 0.9f) : new Vector3(-w - 10f, 6.0f, -l * 0.25f); return i == 0 ? new Vector3(w + 17f, 2.4f, -l * 1.05f) : new Vector3(w + 11f, 5.2f, -l * 0.45f);
        }
        void AcilisBasla(int index)
        {
            acilisT = 0f; if (BotMode || AcilisKapali || !Gercek.Var || acilisBolum == index) { acilisBolum = index; return; }
            acilisBolum = index; acilisT = Yenilik.Acik(Yeni.BolumAcilisi) ? FilmSure : AcilisSure; player.Goster(false);
        }
        float sayacT;
        void DronTick(float udt)
        {
            bool bas = input.ConsumeDron(); bool dolu = dron.Hazir;
            if (bas && dron.Acik) { dron.Kapat(); audioHub.Play(Sfx.Click, 0.6f); }
            else if (bas && dron.Ac()) { audioHub.Play(Sfx.Dron, 0.8f); dronGorus.Ac(this, dolu); player.Goster(false); touch.ResetTouches(); touch.DronModu = true; dronAcis++; Olcum.Olay("drone_open", ("chapter", levelIndex + 1)); }
            bool once = dronGorus.Acik; dron.Tick(udt); if (once) { Vector2 gz = touch.ConsumeGez(); float ya = touch.ConsumeYaklas(); if (gz != Vector2.zero) dronGorus.Gez(this, gz); if (ya != 1f) dronGorus.Yaklas(ya); dronGorus.Ciz(this, udt); }
            if (once && !dron.Acik) { dronGorus.Kapat(this); touch.DronModu = false; touch.ResetTouches(); player.Goster(true); }
        }

        public Enemy boss;
        /// <summary>Bos kule: olu ya da baska nisanci yoksa.</summary>
        bool YuvaSec(out Vector3 pos)
        {
            pos = Vector3.zero; int n = level.nests.Count; if (n == 0) { pos = new Vector3(level.halfW - 0.8f, 0f, level.halfL - 2f); return true; }
            int b = Random.Range(0, n);
            for (int k = 0; k < n; k++)
            {
                Vector3 y = level.nests[(b + k) % n]; bool dolu = false;
                for (int i = 0; i < enemies.Count; i++) if (enemies[i].Alive && enemies[i].cfg.yuvada && (enemies[i].transform.position - y).sqrMagnitude < 4f) dolu = true;
                if (!dolu) { pos = y; return true; }
            }
            return false;
        }

        bool PickSpawn(List<Vector3> list, Vector3 playerPos, out Vector3 pos)
        {
            pos = Vector3.zero;
            int n = list.Count;
            if (n == 0) return false;
            int start = Random.Range(0, n);
            float min = cfg.feel.spawnMinDistance;
            for (int k = 0; k < n; k++)
            {
                Vector3 s = list[(start + k) % n];
                if ((s - playerPos).sqrMagnitude < min * min || ozel != null && ozel.batan != null && world.HeightAboveSea(s) < 0.7f) continue;
                NavMeshHit hit;
                if (!NavMesh.SamplePosition(s, out hit, 2f, NavMesh.AllAreas)) continue;
                pos = hit.position;
                return true;
            }
            return false;
        }

        /// <summary>Silahla indirilen sayilir; kademe atlayinca kaplama acilir ve oyun durmadan bildirilir.</summary>
        public void UstalikSay(int no)
        {
            int n = ++save.iler.silahOlum[no]; if (!Yenilik.Acik(Yeni.Ustalik) || UstalikKurali.Kademe(n) == UstalikKurali.Kademe(n - 1)) return; int k = UstalikKurali.Kademe(n); save.UstalikKontrol(); if (k == 1) CpVer(UstalikKurali.Cp); Kaydet();
            ui.hud.OdulKarti("SİLAH USTALIĞI", Cephane.Silahlar[no].ad + ": " + UstalikKurali.Ad[k], k == 1 ? "+" + UstalikKurali.Cp + " CP kazandın" : "Yeni kaplaman CEPHANELİK'te", k == 1 ? "odul_mermi" : "odul_gelistirme"); audioHub.Play(Sfx.Odul, 0.8f); Haptic(1); Olcum.Olay("mastery", ("weapon", Cephane.Silahlar[no].kod), ("tier", k));
        }

        public void OnEnemyDead(Enemy e, bool fell, bool corpse, Vector3 pos)
        {
            player.ultra.Oldu(e, fell);
            enemies.Remove(e); if (e.kind == EnemyKind.Kaptan) kaptanGitti = true; if (e == boss) { boss = null; ui.hud.Buyuk(BossAd + (fell ? " DENİZDE!" : " DÜŞTÜ"), 2.4f); if (SpeedMul <= 1.01f) agirT = 1.2f; }
            if (e == komutan) { komutan = null; KomutanDustu(); Say(Sayac.Komutan); }
            if (e.kind == EnemyKind.Kaptan) { Say(Sayac.Kaptan); Say(Sayac.KaptanSeviye, Sonsuz ? KariyerKurali.BossSeviye(Akin) : 1); CpVer(Sonsuz ? CpKurali.Kaptan / 3 * Mathf.Min(6, KariyerKurali.BossSeviye(Akin)) : 0); }
            Say(Sayac.Indir); if (fell) Say(Sayac.Deniz); else if (e.SonKafa) Say(Sayac.Kafa); if (e.kaynak == Kaynak.Varil || e.kaynak == Kaynak.Bomba) Say(Sayac.Varil); if (e.kaynak == Kaynak.Bomba) Say(Sayac.Bomba); if (e.kaynak == Kaynak.Silah && !BotMode) UstalikSay(player.Durum.tanim.no); sonOlum = Time.unscaledTime;
            if (corpse) dying.Add(e); else pool[e.kind].Push(e);
            if (director != null) director.OnDead(); if (ozel != null) ozel.Dustu(e, fell);
            if (e.kind == EnemyKind.Nisanci) avlanan++;
            ui.hud.PuanGoster(puan.Ekle(Puan.Taban(e.kind, fell, !fell && e.SonKafa, e.varildan) * (Sonsuz && e.kind == EnemyKind.Kaptan ? 1 + KariyerKurali.BossSeviye(Akin) : 1)), puan.Carpan);
            if (fell)
            {
                fellCount++; bolumDenize++; OnSplash(pos);
                // Denize dokmek odullu: EG enerjisi ve az can gelir (sarjor dolmaz); zincir kisa agir cekim yapar
                int z = zincir.Dustu(); player.health.Heal(3f); world.energy.Ekle((0.08f + player.donanim.enerjiIade + (z > 1 ? 0.15f : 0f)) * EgKurali.DenizK(EgNo) * Zincir.IadeK(z) * level.cfg.iadeK);
                if (e.kind != EnemyKind.Kaptan) ui.hud.Basari(z > 1 ? "DENİZE x" + z : "DENİZE");
                if (z > 1 && SpeedMul <= 1.01f) agirT = 0.4f;
                if (guc.DenizCan > 0f) player.health.Heal(guc.DenizCan);
                if (Yenilik.Acik(Yeni.Huner))
                {
                    int hp; bool yatik = world.tilt.Active || world.tilt.Angle > 6f; string hn = huner.Dustu(EgimNo, yatik, world.dalga != null && world.dalga.Vuruyor, e.kaynak == Kaynak.Bomba || e.kaynak == Kaynak.Varil, e.HavadaVuruldu, out hp);
                    if (hn != null) { puan.Toplam += hp; if (huner.buEgim >= 3 && hp >= 300) { ui.hud.Buyuk(hn, 1.1f); audioHub.PlayPerde(Sfx.Can, 0.7f, hp > 500 ? 1.35f : 1.1f); } else ui.hud.Basari(hn); }
                }
            }
            else
            {
                if (e.kind != EnemyKind.Kaptan) ui.hud.Basari(e.kaynak == Kaynak.Bomba ? "BOMBAYLA" : e.kaynak == Kaynak.Varil ? "VARİLLE" : e.SonKafa ? "KAFADAN" : "İNDİRDİN"); fx.Burst(pos + Vector3.up, Pal.Enemy, 8, 4f); float eg = EgKurali.Silah(e.kind, e.SonKafa, e.kaynak != Kaynak.Silah); if (world.energy.Value < 0.99f && !(ozel != null && ozel.EgKapali)) ui.hud.EgDoldu(); world.energy.Ekle(eg);
                if (e.SonKafa && e.kaynak == Kaynak.Silah && guc.KafaCan > 0f) player.health.Heal(guc.KafaCan); if (guc.PatlamaHer > 0 && e.kaynak == Kaynak.Silah && ++barutSay % guc.PatlamaHer == 0) barut.Add(pos + Vector3.up * 0.7f);
                if (!silahDendi && !Ozel && levelIndex >= 3 && !BotMode && world.energy.Value < 0.9f) { silahDendi = true; ui.hud.Message("Silahla ve bombayla indirdikçe EĞ dolar", 4f); }
            }
        }

        /// <summary>Yere yigilan dusmanin animasyonu bitti: havuza doner.</summary>
        public void Recycle(Enemy e)
        {
            if (!dying.Remove(e)) return;
            e.Despawn();
            pool[e.kind].Push(e);
        }

        /// <summary>Denize dusme: su sicramasi, ses ve titresim.</summary>
        public void OnSplash(Vector3 pos)
        {
            fx.Splash(pos, -world.GravityDir);
            audioHub.Play(Sfx.Splash, 0.85f);
            Haptic(0);
        }

        public void AgirCekim(float sn) { if (SpeedMul <= 1.01f) agirT = Mathf.Max(agirT, sn); }
        /// <summary>Ilk ultra: dolu gelir, ne oldugu bir kez yazar.</summary>
        public void UltraTanit(int no) { ultraTanitT = 3.2f; ultraTanitNo = no; } float ultraTanitT; int ultraTanitNo;
        void UltraTanitTick(float dt) { if (ultraTanitT <= 0f || flow.Current != ScreenId.Game) return; ultraTanitT -= dt; if (ultraTanitT > 0f) return; SilahTanim t = Cephane.Silahlar[ultraTanitNo]; ui.hud.OdulKarti("ULTRA SİLAH", t.ad, "Dolunca ULTRA düğmesine bas", "silah_" + t.no); ui.hud.Message("ULTRA'ya bas: " + t.not, 5f); }
        public void HitStop(float k = 1f)
        {
            if (SpeedMul <= 1.01f) hitStop = cfg.feel.hitStopSeconds * k;
        }

        public void Haptic(int guc)
        {
            if (save == null || !save.haptics || BotMode) return;
            Titresim.Ver(guc);
        }

        void ApplyTime()
        {
            bool inGame = flow.Current == ScreenId.Game;
            float s = TimeRule.Scale(!inGame, hitStop > 0f, world.tilt.Active, cfg.tilt.timeScale) * SpeedMul;
            if (inGame && GucAcik) s = 0f; else if (inGame && sonT > 0f) s = 0.28f; else if (inGame && Ders && !world.tilt.Active) s *= 0.08f; else if (inGame && dron.Acik) s *= 0.3f; else if (inGame && player.BombaNisan) s *= 0.6f; else if (inGame && agirT > 0f) s *= 0.4f;
            Time.timeScale = s;
            Time.fixedDeltaTime = 0.02f * Mathf.Clamp(s, 0.25f, 1f);
        }

        void Update()
        {
            IsitTick();
            float udt = Time.unscaledDeltaTime;
            if (hitStop > 0f) hitStop -= udt;
            if (agirT > 0f) agirT -= udt; UltraTanitTick(udt);
            ApplyTime();
            bool inGame = flow.Current == ScreenId.Game;
            if (!inGame && player != null && player.ultra != null && player.ultra.Acik) player.ultra.Durdu();
            bool yag = !GercekDunya.Acik || GercekDunya.I.Yagiyor, adada = GercekDunya.Acik && GercekDunya.I.AdaDa;
            audioHub.Loop(Sfx.Rain, Buzda ? 0.05f : !yag ? 0f : (inGame ? 0.24f : 0.12f)); audioHub.Loop(Sfx.Sea, (inGame ? 0.5f : 0.35f) * (adada ? 0.6f : 1f)); audioHub.Loop(Sfx.Orman, adada ? (yag ? 0.15f : 0.42f) : 0f);
            if (!inGame && level == null && Gercek.Var) MenuManzara(udt);
            if (!inGame || level == null) return;

            float dt = Time.deltaTime; if (GucAcik) return; if (sonT > 0f) sonT -= udt;
            if (Cutscene) { EscapeScene(dt, udt); return; }
            if (bot != null) bot.Tick(dt);
            if (Acilis) { world.Tick(null, 0f, cam.transform.position, udt); AcilisTick(udt); return; }
            bool egik = world.tilt.Active;
            Karart(dt);
            if (ozel != null) ozel.Tick(input, dt);
            world.Tick(input, player.yaw, player.transform.position, udt);
            if (world.tilt.Active && !egik) { egmeSayisi++; EgimNo++; }
            puan.Tick(udt); SonsuzTick();
            zincir.Tick(udt); DersTick(udt);
            player.Tick(input, dt); DronTick(udt); if (ozel != null) ozel.Durbun(udt);
            // Guvence: sayac listeyle uyusmazsa yeni akin gelmez; uc saniye suren fark duzeltilir
            sayacT = director.Alive > enemies.Count ? sayacT + dt : 0f; if (sayacT > 3f) { sayacT = 0f; director.Alive = enemies.Count; Debug.LogWarning("[Alabora] Dusman sayaci duzeltildi"); }
            zipkin.Tick(dt); AmiralTick(dt); EgKilitTick(dt); director.Tick(dt, TrySpawn);
            levelTime += dt;
            for (int i = enemies.Count - 1; i >= 0; i--)
                if (i < enemies.Count) enemies[i].Tick(dt);
            if (barut.Count > 0) BarutTick();

            audioHub.Loop(Sfx.Creak, world.tilt.Angle / cfg.tilt.maxAngle * 0.6f);
            if (introT > 0f) introT -= dt;
            audioHub.Loop(Sfx.Heli, Escaping && heli != null ? 0.6f : Mathf.Clamp01(introT / 5f) * 0.6f);

            if (player.health.Dead || HasarAsti || ozel != null && ozel.Kayip) { ui.hud.Refresh(); Lose(); return; }
            if (level.cfg.hedef != Hedef.Temizle && HedefTamam()) { ui.hud.Refresh(); if (!SonCekim()) Win(); return; }
            if (director.Cleared && level.cfg.hedef != Hedef.Fitil && level.cfg.hedef != Hedef.Borda)
            {
                // Denize dokme gorevi sayi dolmadan bitmez: az sayida taze asker gelir. Hic egmeyen oyuncu takilmasin diye dort turla sinirli
                if (level.cfg.hedef == Hedef.DenizeDok && !Sonsuz && denizTur < DenizTurEnCok && bolumDenize < level.cfg.hedefSayi) { denizTur++; int ek = Mathf.Clamp(level.cfg.hedefSayi - bolumDenize, 2, 4); director.Takviye(EnemyKind.Asker, ek); ui.hud.Message("Görev bitmedi: " + (level.cfg.hedefSayi - bolumDenize) + " düşmanı daha denize dök", 3.5f); ui.hud.Refresh(); return; }
                if (SonCekim()) { ui.hud.Refresh(); return; }
                if (level.cfg.iskele)
                {
                    if (!Escaping) { Escaping = true; iskele = Iskele.Create(level.root.transform, level.halfL); level.heliPad = iskele.yer; ui.hud.Message("İskele indi: karaya koş!", 999f); }
                    else if (iskele != null && iskele.Indi)
                    {
                        Vector3 d = player.transform.position - iskele.yer; d.y = 0f;
                        if (d.magnitude <= 2.2f) { BeginEscape(); return; }
                    }
                    ui.hud.Refresh(); return;
                }
                if (Sonsuz) { KariyerBitir(); return; }
                if (!level.cfg.helicopter) { Win(); return; }
                if (!Escaping)
                {
                    Escaping = true;
                    heli = Helicopter.Create(level.root.transform, level.heliPad, cfg.feel.heliDescendSeconds);
                    ui.hud.Message("Helikoptere koş!", 999f);
                }
                else if (heli != null && heli.Landed)
                {
                    Vector3 d = player.transform.position - level.heliPad; d.y = 0f;
                    if (d.magnitude <= cfg.feel.heliBoardRadius) { BeginEscape(); return; }
                }
            }
            ui.hud.Refresh();
        }

        /// <summary>Amiral guvertedeyken gemiyi araliklarla buza vurur: siren, sonra sert yatis. Comelen tutunur, ayaktaki kayar.</summary>
        void AmiralTick(float dt)
        {
            if (buzVurusu == null) return; if (boss == null || !boss.Alive) { world.zorla = Mathf.MoveTowards(world.zorla, 0f, dt * 12f); return; }
            bool uy, vur; world.zorla = buzVurusu.Tick(dt, boss.CanOrani, out uy, out vur);
            if (uy) { audioHub.Play(Sfx.Warn, 1f); audioHub.Play(Sfx.Dalga, 0.8f); Haptic(0); ui.hud.Tehlike("BUZA VURUYOR, ÇÖMEL!", 1.9f); }
            if (vur) { audioHub.Play(Sfx.Patlama, 0.9f); audioHub.Play(Sfx.Creak, 1f); player.Sars(1.5f); Haptic(2); fx.Splash(new Vector3(buzVurusu.Yon * level.halfW, 0.4f, player.transform.position.z + 6f), Vector3.up, 1.6f); }
        }

        /// <summary>Tutunan miknatisliyi egmeye calisana nedenini soyler.</summary>
        void MiknatisUyar(float udt)
        {
            if (miknatisT > 0f) { miknatisT -= udt; return; }
            if (!world.tilt.Active || world.tilt.Angle < 10f) return;
            for (int i = 0; i < enemies.Count; i++)
                if (enemies[i].Alive && enemies[i].cfg.footHitsNeeded > enemies[i].footHits && (enemies[i].transform.position - player.transform.position).sqrMagnitude < 300f)
                { miknatisT = 12f; ui.hud.Message(enemies[i].cfg.name + " tutunuyor: ayağına ateş et", 2.5f); return; }
        }

        // ---------- Egmeyi ornekle ogretme ----------

        readonly EgmeOrnegi ornek = new EgmeOrnegi(); bool ornekGerek, egmeBolum; public int OrnekSayi { get { return ornek.Sayi; } }
        /// <summary>Hic egmeyen oyuncuya: dusman bir kenara yigilinca gemi kendisi yatar, EG dugmesi parlar, ne oldugu yazar.</summary>
        void OrnekTick(float dt)
        {
            if (!ornekGerek) return; if (egmeSayisi > 0) { ornekGerek = false; world.zorla = 0f; return; }
            int sol = 0, sag = 0; for (int i = 0; i < enemies.Count; i++) { Enemy e = enemies[i]; if (!e.Alive || e.cfg.footHitsNeeded > e.footHits) continue; float x = e.transform.position.x; if (x < -0.3f) sol++; else if (x > 0.3f) sag++; }
            int taraf = Mathf.Max(sol, sag) < 2 ? 0 : sag > sol ? 1 : -1; bool basladi; world.zorla = ornek.Tick(dt, taraf, out basladi); if (basladi) { audioHub.Play(Sfx.Creak, 0.9f); Haptic(1); }
            if (ornek.Yatiyor) ui.hud.EgmeGoster();
        }

        void DersTick(float udt)
        {
            MiknatisUyar(udt);
            OrnekTick(Time.deltaTime);
            if (egmeSayisi > 0) { dersT = 0f; dersOldu = true; return; }
            if (dersT > 0f) { dersT -= udt; return; }
            if (dersOldu || BotMode || (director.Killed == 0 && levelTime < 9f)) return;
            for (int i = 0; i < enemies.Count; i++)
            {
                Vector3 v = enemies[i].transform.position - player.transform.position; v.y = 0f;
                if (!enemies[i].Alive || v.magnitude > 15f || Vector3.Angle(Quaternion.Euler(0f, player.yaw, 0f) * Vector3.forward, v) > 30f) continue;
                dersOldu = true; dersT = 9f; return;
            }
        }

        float menuT; int menuBolum = -1;
        /// <summary>Menunun arkasindaki mekan: acilista en ileri gidilen, sonra son oynanan (donuste yeniden yukleme olmaz).</summary>
        public int MenuBolum { get { if (menuBolum < 0) menuBolum = save.unlocked > 12 ? 12 : save.unlocked > 6 ? 6 : 0; return menuBolum; } }
        void MenuMekan(int m) { menuBolum = m == 2 ? 12 : m == 1 ? 6 : 0; }
        /// <summary>Menulerin arkasinda canli sahne: yavasca salinan kamera, hafifce yatan ufuk.</summary>
        void MenuManzara(float udt)
        {
            if (!GercekDunya.Acik) world.Gercekci(true);
            GercekDunya.I.Hava(MenuBolum);
            menuT += udt;
            world.pivot.rotation = Quaternion.Euler(Mathf.Sin(menuT * 0.31f) * 2f, 0f, Mathf.Sin(menuT * 0.23f) * 6f);
            cam.fieldOfView = 44f;
            cam.transform.SetPositionAndRotation(new Vector3(-2.6f + Mathf.Sin(menuT * 0.11f) * 0.7f, 2.1f, -13.5f), world.pivot.rotation * Quaternion.Euler(1.5f, 9f + Mathf.Sin(menuT * 0.13f) * 5f, 0f));
        }

        /// <summary>Karartma: ikinci dalga baslarken isiklar kesilir, yalniz fener kalir.</summary>
        void Karart(float dt)
        {
            if (!GercekDunya.Acik) return; if (level.cfg.gece) { GercekDunya.I.karart = 1f; return; } if (!level.cfg.karartma) return;
            if (!karartildi && levelTime > 9f) { karartildi = true; karartT = 99f; GercekDunya.I.karart = 1f; ui.hud.Tehlike("IŞIKLAR KESİLDİ", 1.8f); audioHub.Play(Sfx.Block, 0.8f); audioHub.Play(Sfx.Dalga, 0.5f); }
            if (karartT > 0f) { karartT -= dt; if (karartT <= 0f) GercekDunya.I.karart = 0f; }
        }

        // ---------- Isitma: ilk kez cizilen her sey bolum acilirken, karartma altinda cizilir; oyun ortasinda takilma olmaz ----------

        int isitAda = -1, isitKare; GameObject isit;
        void Isit()
        {
            foreach (KeyValuePair<EnemyKind, Stack<Enemy>> k in pool)
            {
                int n = 0; foreach (WaveCfg w in level.cfg.waves) n += k.Key == EnemyKind.Komutan ? w.komutan : k.Key == EnemyKind.Kosucu ? w.runners : k.Key == EnemyKind.Kalkanli ? w.shields : k.Key == EnemyKind.Miknatisli ? w.magnets : k.Key == EnemyKind.Asker ? w.soldiers : k.Key == EnemyKind.Nisanci ? w.nisanci : w.kaptan;
                for (n = Mathf.Min(n, k.Key == EnemyKind.Kosucu || k.Key == EnemyKind.Asker ? 5 : 3); k.Value.Count < n;) k.Value.Push(Enemy.Create(this, k.Key, enemyRoot));
            }
            bool yeni = GercekDunya.Acik && GercekDunya.I.YeniYuklendi; if (GercekDunya.Acik) GercekDunya.I.YeniYuklendi = false; if (!Gercek.Var || BotMode || isitAda == level.cfg.mekan && !yeni) return;
            isitAda = level.cfg.mekan; isitKare = 4; isit = new GameObject("Isitma"); isit.transform.SetParent(cam.transform, false); isit.transform.localPosition = new Vector3(0f, -1f, 9f);
            foreach (EnemyKind k in System.Enum.GetValues(typeof(EnemyKind))) { GameObject g = new GameObject("Dusman"); g.transform.SetParent(isit.transform, false); new AskerRig(k, cfg.Enemy(k), g.transform); }
            Gercek.Koy("varil", isit.transform, Gercek.Malzeme("varil", "Canli", "_Renk", "varil_renk", "_Normal", "duz_normal", "_Puruz", "varil_puruz"));
            foreach (string d in new[] { "isilti", "leke", "cizgi", "alev", "disk", "pist", "ada" }) { Gercek.Dortgen("D", isit.transform, d, true, Color.white); Gercek.Dortgen("D", isit.transform, d, false, Color.white); }
            if (level.cfg.mekan == 0 || level.cfg.helicopter) { Helicopter h = Helicopter.Create(isit.transform, Vector3.zero, 1f, false); h.enabled = false; }
            ui.Ortu(true);
        }
        public bool Isiniyor { get { return isitKare > 0; } }
        void IsitTick()
        {
            if (isitKare <= 0) return;
            TufekView v = player.gun as TufekView; if (v != null) v.HepsiniGoster(isitKare > 1);
            if (--isitKare == 0) { Destroy(isit); isit = null; ui.Ortu(false); }
        }

        void BeginEscape()
        {
            Cutscene = true; cutT = 0f; dron.Kapat(); dronGorus.Kapat(this); touch.DronModu = false; yay.Kapat();
            cutFrom = cam.transform.position; cutRot = cam.transform.rotation;
            player.Goster(false);
            ui.hud.OnShown(false); ui.hud.gameObject.SetActive(false);
            if (iskele != null) return;
            if (level.cfg.mekan == 0) Helicopter.AdaGoster(level.root.transform, level.heliPad, cfg.feel.seaLevel);
            kacis = KacisSahnesi.Kur(level.root.transform, heli); player.gameObject.SetActive(false);
        }

        /// <summary>Kisa kacis: kamera geri cekilir, helikopter uzaklasir, deniz platformu yutar.</summary>
        void EscapeScene(float dt, float udt)
        {
            if (iskele != null) { OrmanaGecis(dt, udt); return; }
            if (ui.hud.gameObject.activeSelf) ui.hud.gameObject.SetActive(false);
            world.Tick(null, 0f, cam.transform.position, udt);
            float dz; bool bitti = kacis.Ilerle(dt, cam, level.root.transform, out dz); world.SeaRise = dz * (-cfg.feel.seaLevel + 1.5f);
            audioHub.Loop(Sfx.Heli, 0.62f); audioHub.Loop(Sfx.Creak, 0.5f * dz);
            if (bitti) Win();
        }

        /// <summary>Ada sonu: kamera iskeleden gecer, on parcanin ustunden ormana yukselir.</summary>
        void OrmanaGecis(float dt, float udt)
        {
            cutT += dt; if (ui.hud.gameObject.activeSelf) ui.hud.gameObject.SetActive(false);
            world.Tick(null, 0f, cam.transform.position, udt); const float Sure = 7f;
            Vector3[] y = { cutFrom, new Vector3(0f, 1.8f, 17.5f), new Vector3(0.8f, 6.2f, 20.5f), new Vector3(2.5f, 11f, 29f), new Vector3(0f, 17f, 42f) };
            float k = Mathf.Clamp01(cutT / Sure); k = k * k * (3f - 2f * k); float u = k * (y.Length - 1); int i = Mathf.Min((int)u, y.Length - 2); u -= i;
            Vector3 a = y[Mathf.Max(0, i - 1)], b = y[i], c = y[i + 1], d = y[Mathf.Min(y.Length - 1, i + 2)];
            cam.transform.position = 0.5f * (2f * b + (c - a) * u + (2f * a - 5f * b + 4f * c - d) * (u * u) + (3f * b - a - 3f * c + d) * (u * u * u));
            cam.transform.rotation = Quaternion.Slerp(cutRot, Quaternion.Euler(Mathf.Lerp(0f, 7f, k), Mathf.Lerp(0f, 14f, k), 0f), Mathf.Clamp01(cutT / 1.4f));
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 62f, Mathf.Clamp01(dt * 2f));
            if (cutT >= Sure) Win();
        }

        public bool levelCfgHeli { get { return cfg.Bolum(levelIndex).helicopter; } }
        /// <summary>Bolumde gecerli donanim. Bot, hak ettigi kartlari sirayla secmis sayilir.</summary>
        public Donanim Donanimim(bool pompaliVer)
        {
            int biten = Ozel ? (BotMode ? Mathf.Clamp(5 + OzelNo / 2, 0, Techizat.Tablo.Length) : Techizat.Biten(save)) : Sonsuz && !BotMode ? Techizat.Biten(save) : Mathf.Max(Techizat.Biten(save), levelIndex); Donanim d = Donanim.Hesapla(biten, BotMode ? Donanim.SirayaGore(Techizat.KartHakki(biten)) : save.guc, Gercek.Var); if (pompaliVer) d.silah[1] = true; return d;
        }

        public int sonYildiz, kazanilan = -1;
        void Win()
        {
            if (Ozel) { OzelKazan(); return; }
            wins++; SertlikAyarla(true); yardim.Kazandi(); egmeBolum = !Sonsuz && !Ozel; BolumOlay("chapter_win"); save.telsiz.Kazandi(levelIndex); int eskiY = save.YildizAl(levelIndex); bool ilkKaptan = level.cfg.KaptanVar && levelIndex >= Techizat.Biten(save); kazanilan = !Sonsuz && levelIndex >= Techizat.Biten(save) ? levelIndex : -1;
            save.CompleteLevel(levelIndex, cfg.levels.Length);
            sonToplam = Mathf.Max(1, director.Killed); sonYildiz = Yildiz.Hesap(player.health.Toplam, bolumDenize, sonToplam); puan.Toplam += sonYildiz * 500; rekorOldu = save.RekorMu(levelIndex, puan.Toplam); save.YildizVer(levelIndex, sonYildiz);
            CpVer(CpKurali.Bolum(eskiY, sonYildiz) + (ilkKaptan ? CpKurali.Kaptan * 2 : 0) + huner.Cp); XpVer(puan.Toplam); Say(Sayac.Bolum); Say(Sayac.Yildiz, Mathf.Max(0, sonYildiz - eskiY)); Gorevler.GiysiKontrol(save); player.denemeSilah = -1; if (!BotMode) { gelir.kural.Kazandi(); gelir.BildirimKur(); }
            save.Store(store);
            audioHub.Play(kazanilan >= 0 ? Sfx.Odul : Sfx.Win, 0.9f);
            flow.Go(ScreenId.Win);
        }

        /// <summary>Ozel bolum gecildi: yildiz ve hikaye ilerlemesi degismez, sonraki bolum acilir.</summary>
        void OzelKazan()
        {
            wins++; SertlikAyarla(true); yardim.Kazandi(); BolumOlay("stage_win"); kazanilan = -1; rekorOldu = false; int mod = OzelModNo, n = OzelNo; bool kap = level.cfg.hedef == Hedef.KaptanAvi; ozelIlk = BotMode || save.OzelGec(mod, n);
            sonToplam = Mathf.Max(1, director.Killed); sonYildiz = Yildiz.Hesap(player.health.Toplam, bolumDenize, sonToplam); CpVer(OzelKurali.Cp(n, ozelIlk, kap)); XpVer(ozelIlk ? puan.Toplam : puan.Toplam / 2); Say(Sayac.Bolum); player.denemeSilah = -1;
            if (!BotMode) { gelir.kural.Kazandi(); gelir.BildirimKur(); save.Store(store); } audioHub.Play(ozelIlk ? Sfx.Odul : Sfx.Win, 0.9f); flow.Go(ScreenId.Win);
        }

        void Lose()
        {
            losses++; if (!canlandi) player.denemeSilah = -1; egmeBolum = !Sonsuz && !Ozel; BolumOlay("chapter_lose"); if (Sonsuz) KariyerKaydet(); else { SertlikAyarla(false); yardim.Kaybetti(); if (!Ozel && !BotMode) { save.telsiz.Kaybetti(levelIndex, Mathf.Max(0f, Ilerleme)); gelir.BildirimKur(); save.Store(store); } }
            audioHub.Play(Sfx.Lose, 0.9f);
            Haptic(2);
            flow.Go(ScreenId.Lose);
        }

        /// <summary>Yalnizca testler icin.</summary>
        public void ForceWin() { if (flow.Current == ScreenId.Game) Win(); }
        public void ForceLose() { if (flow.Current == ScreenId.Game) Lose(); }

        // Arama gelince / uygulama arka plana gecince oyun duraklar
        void OnApplicationPause(bool paused) { if (BotMode || gelir == null) return; if (paused) { PauseGame(); arkada = true; } else if (arkada) { arkada = false; gelir.Geldi(); } }
        bool arkada;
        void OnApplicationFocus(bool focus) { if (!focus && !BotMode && !Application.isEditor) PauseGame(); }

        void OnDestroy()
        {
            if (I != this) return;
            if (level != null) { level.Dispose(); level = null; }
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
            Physics.gravity = new Vector3(0f, -9.81f, 0f);
            I = null;
        }
    }
}
