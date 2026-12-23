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
        public static float SpeedMul = 1f;          // testlerde zaman hizlandirma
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
        /// <summary>Bu bolumde kac kez egildi: hic egmeyene ogretici ipucu gosterilir.</summary>
        public int egmeSayisi, bolumDenize;
        public bool Usta { get { return save.usta; } }
        public bool Sonsuz { get { return levelIndex == GameConfig.SonsuzNo; } }
        public readonly Puan puan = new Puan(); public int EgimNo, avlanan, sonToplam; public bool ArtArdaEgim, rekorOldu; int artArda;
        /// <summary>Ust uste ikinci egiste %60, ucuncude %80.</summary>
        public float TutunmaSansi { get { return artArda >= 2 ? 0.8f : 0.6f; } }
        float sonEgim; bool tutunduDendi; int sonDalga;
        public void TutunduSoyle() { if (tutunduDendi) return; tutunduDendi = true; ui.hud.Message("Tutundular! Vurunca bırakırlar ya da dalgayı bekle", 4f); }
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
                default: return false;
            }
        }
        public string HedefYazi()
        {
            LevelCfg c = level.cfg;
            switch (c.hedef)
            {
                case Hedef.HayattaKal: int k = Mathf.Max(0, Mathf.CeilToInt(c.hedefSayi - levelTime)); return "HAYATTA KAL  " + k / 60 + ":" + (k % 60).ToString("00");
                case Hedef.DenizeDok: return "DENİZE DÖK  " + Mathf.Min(bolumDenize, c.hedefSayi) + "/" + c.hedefSayi;
                case Hedef.NisanciAvi: return "NİŞANCI AVI  " + Mathf.Min(avlanan, c.hedefSayi) + "/" + c.hedefSayi;
                default: return Sonsuz ? "DALGA " + (director.WaveIndex + 1) : "Dalga " + Mathf.Min(director.WaveIndex + 1, director.WaveCount) + "/" + director.WaveCount + "  Düşman: " + director.Remaining;
            }
        }

        /// <summary>Sonsuz modda her iki dalgada bir yeni patlayan varil gelir.</summary>
        void SonsuzTick()
        {
            if (!Sonsuz || director.WaveIndex == sonDalga) return;
            sonDalga = director.WaveIndex; director.EnCokCanli = Mathf.Min(14, cfg.feel.maxAliveEnemies + sonDalga / 2); ui.hud.Buyuk("DALGA " + (sonDalga + 1), 1.2f); if (sonDalga % 2 == 1) return;
            int acik = 0; for (int i = 0; i < level.barrels.Count; i++) if (level.barrels[i].gameObject.activeSelf) acik++;
            for (int i = acik; i < 5; i++)
                for (int d = 0; d < 12; d++)
                {
                    Vector3 p = new Vector3(Random.Range(-level.halfW + 1.3f, level.halfW - 1.3f), 0.6f, Random.Range(-level.halfL + 6f, level.halfL - 6f)); NavMeshHit h;
                    if ((p - player.transform.position).sqrMagnitude < 16f || !NavMesh.SamplePosition(new Vector3(p.x, 0f, p.z), out h, 0.2f, NavMesh.AllAreas)) continue;
                    level.barrels.Add(Barrel.Create(level.root.transform, p, true)); break;
                }
        }

        public float HasarK { get { return (Usta ? UstaKurali.Hasar : yardim.Hasar) * (Sonsuz && director != null ? 1f + 0.12f * director.WaveIndex : 1f); } }
        /// <summary>Sonsuz modda dusman giderek dayaniklilasir.</summary>
        public float CanK { get { return Sonsuz && director != null ? 1f + 0.07f * director.WaveIndex : 1f; } }
        public float UyariK { get { return Usta ? UstaKurali.Uyari : yardim.Uyari; } }
        public void ZorlukDegis() { save.usta = !save.usta; save.Store(store); ui.Show(flow.Current); }
        public readonly Zincir zincir = new Zincir();
        /// <summary>Egme dersi: 1. bolumde dusman yaklasinca zaman agirlasir ve oyuncu ilk kez eger.</summary>
        public bool Ders { get { return dersT > 0f; } }
        float dersT, agirT, miknatisT; bool dersOldu, miknatisDendi;
        public bool Cutscene; bool kartGecildi; KacisSahnesi kacis; bool karartildi; float karartT;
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

            player = Child("Oyuncu").AddComponent<PlayerController>();
            player.Init(this, cam.transform);
            player.gun.SetVisible(false);
            player.gameObject.SetActive(false);

            ui = gameObject.AddComponent<UIManager>();
            ui.Build(this);

            gameObject.AddComponent<Kalite>();
            if (BotMode) { bot = new BotInput(this); input = bot; } else input = touch;
            ApplySettings();
            ui.Show(flow.Current);
            ApplyTime();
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
        public bool IlkAcilis(int index) { return index >= 0 && Gercek.Var && !BotMode && isitAda != cfg.Bolum(index).mekan; }

        public void Play(int index)
        {
            if (index < 0 || index > GameConfig.SonsuzNo) return;
            if (!flow.CanGo(ScreenId.Game)) return;
            LoadLevel(index);
            flow.Go(ScreenId.Game);
        }

        public void Restart() { Play(levelIndex); }
        public void NextLevel() { if (!BotMode && Techizat.Bekleyen(save) > 0 && !kartGecildi) { kartGecildi = true; OpenGelistir(); return; } Play(Mathf.Min(levelIndex + 1, cfg.levels.Length - 1)); }
        public void Resume() { if (flow.Current == ScreenId.Pause) flow.Go(ScreenId.Game); }
        public void PauseGame() { if (flow.Current == ScreenId.Game) flow.Go(ScreenId.Pause); }
        public void OpenLevelSelect() { flow.Go(ScreenId.LevelSelect); }
        public void OpenSettings() { flow.Go(ScreenId.Settings); }
        public void OpenGelistir() { flow.Go(ScreenId.Gelistir); }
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
            UnloadLevel();
            flow.Go(ScreenId.MainMenu);
        }

        void OnScreen(ScreenId id)
        {
            ui.Show(id);
            touch.ResetTouches();
            if (id != ScreenId.Game) { audioHub.Loop(Sfx.Creak, 0f); audioHub.Loop(Sfx.Heli, 0f); }
            ApplyTime();
        }

        public void SaveSettings() { save.Store(store); ApplySettings(); }

        public void ApplySettings() { AudioListener.volume = save.volume; }

        // ---------- Bolum ----------

        void LoadLevel(int index)
        {
            UnloadLevel();
            levelIndex = index; yardim.Basla(index);
            world.Gercekci(true); if (GercekDunya.Acik) GercekDunya.I.Hava(index);
            world.dalga = new DalgaModel(cfg.Bolum(index).dalgaAralik, cfg.Bolum(index).seed + yardim.Seri); introT = 0f;
            level = LevelBuilder.Build(cfg, cfg.Bolum(index));
            director = new WaveDirector(level.cfg, Usta ? cfg.feel.maxAliveEnemies : Mathf.Max(3, cfg.feel.maxAliveEnemies - yardim.Seri * 2), Usta ? UstaKurali.Aralik : 1f);
            player.gameObject.SetActive(true);
            kartGecildi = false; karartildi = false; karartT = 0f; Isit();
            player.Place(level.playerStart, 0f, level.halfW, level.halfL, level.cfg.shotgun);
            world.EgimSuresi(player.donanim.egimSure); world.ResetState();
            bool egmedi = yardim.Seri > 0 && egmeSayisi == 0; levelTime = 0f; egmeSayisi = 0; bolumDenize = 0; Escaping = false; hitStop = 0f; zincir.Reset(); dersT = agirT = 0f; dersOldu = index != 0 && !egmedi;   // hic egmeden kaybedene ders yeniden verilir
            miknatisDendi = false; miknatisT = 0f;
            string msg = (index + 1) + ". Bölüm: " + level.cfg.title;
            if (index == 0) msg = "Sol parmak yürür, sağ parmak bakar. ATEŞ'e basılı tut, DÜRBÜN yakınlaştırır";
            string yeni = BolumNotu(index); if (yeni != null) msg = yeni;
            ui.hud.Message(msg, index == 0 ? 5.5f : (yeni != null ? 5f : 3f));
            if (index == 6) { AdaGirisi(); player.SilahAl(3); }
            puan.Reset(); EgimNo = 0; sonEgim = -99f; ArtArdaEgim = false; tutunduDendi = false; avlanan = 0; sonDalga = 0; rekorOldu = false;
        }

        /// <summary>Adada her bolum yeni bir seyi tek satirla tanitir.</summary>
        static string BolumNotu(int i)
        {
            switch (i)
            {
                case 1: return "Görev: 8 düşmanı DENİZE DÖK. Dalga gelince aynı yöne EĞ";
                case 2: return "Kalkan önden mermi geçirmez: EĞ ile devir. ÇÖMEL ve siper al";
                case 3: return "Pompalı sende! Görev: karanlıkta 45 saniye HAYATTA KAL";
                case 5: return "Keskin tabanca sende: kafadan tek kurşun";
                case 6: return "Hafif makineli sende! Kırmızı varile ateş et, patlasın";
                case 7: return "Görev: 4 NİŞANCI. Lazerden kaç, EĞ: tutunurken tek kurşun";
                case 8: return "Görev: 60 saniye HAYATTA KAL. İki uçtan geliyorlar";
                case 9: return "Görev: 14 düşmanı DENİZE DÖK. Dalgayla aynı yöne EĞ";
                case 10: return "Gece baskını: iki uçtan geliyorlar";
                case 12: return "Sonsuz: dayanabildiğin kadar dayan";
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
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Despawn();
                pool[enemies[i].kind].Push(enemies[i]);
            }
            enemies.Clear(); boss = null;
            for (int i = dying.Count - 1; i >= 0; i--) { dying[i].Despawn(); pool[dying[i].kind].Push(dying[i]); }
            dying.Clear();
            fx.Clear();
            Cutscene = false;
            if (level != null) { level.Dispose(); level = null; }
            kacis = null; heli = null; iskele = null; director = null; Escaping = false;
            world.ResetState();
            if (player != null) { player.gameObject.SetActive(false); player.gun.SetVisible(false); }
        }

        bool TrySpawn(EnemyKind kind)
        {
            Vector3 pp = player.transform.position;
            Vector3 pos;
            if (cfg.Enemy(kind).yuvada) { if (!YuvaSec(out pos)) return false; }
            else
            {
                bool arka = level.cfg.pusu && director.Spawned % 2 == 1;
                if (!PickSpawn(arka ? level.backSpawns : level.spawns, pp, out pos) && !PickSpawn(arka ? level.spawns : level.backSpawns, pp, out pos)) return false;
            }
            Enemy e = pool[kind].Count > 0 ? pool[kind].Pop() : Enemy.Create(this, kind, enemyRoot);
            e.Spawn(pos, pp);
            enemies.Add(e);
            if (kind == EnemyKind.Kaptan) { ui.hud.Buyuk("KAPTAN GELDİ", 2f); audioHub.Play(Sfx.Thunder, 0.6f); boss = e; }
            if (kind == EnemyKind.Nisanci) ui.hud.Buyuk("NİŞANCI KULEDE", 1.4f);
            if (kind == EnemyKind.Miknatisli && !miknatisDendi) { miknatisDendi = true; ui.hud.Message("Mıknatıslı eğimde kaymaz! Önce ayağındaki mavi ışığı vur", 6f); }
            return true;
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
                if ((s - playerPos).sqrMagnitude < min * min) continue;
                NavMeshHit hit;
                if (!NavMesh.SamplePosition(s, out hit, 2f, NavMesh.AllAreas)) continue;
                pos = hit.position;
                return true;
            }
            return false;
        }

        public void OnEnemyDead(Enemy e, bool fell, bool corpse, Vector3 pos)
        {
            enemies.Remove(e); if (e == boss) { boss = null; ui.hud.Buyuk(fell ? "KAPTAN DENİZDE!" : "KAPTAN DÜŞTÜ", 2.4f); if (SpeedMul <= 1.01f) agirT = 1.2f; }
            if (corpse) dying.Add(e); else pool[e.kind].Push(e);
            if (director != null) director.OnDead();
            if (e.kind == EnemyKind.Nisanci) avlanan++;
            ui.hud.PuanGoster(puan.Ekle(Puan.Taban(e.kind, fell, !fell && e.SonKafa, e.varildan)), puan.Carpan);
            if (fell)
            {
                fellCount++; bolumDenize++; OnSplash(pos);
                // Denize dokmek odullu: sarjor dolar, biraz can gelir; zincir kisa agir cekim yapar
                int z = zincir.Dustu(); player.Weapon.Doldur(); player.health.Heal(10f); world.energy.Ekle(player.donanim.enerjiIade + (z > 1 ? 0.15f : 0f));
                if (e.kind != EnemyKind.Kaptan) ui.hud.Buyuk(z > 1 ? "DENİZE x" + z : "DENİZE!", 1.2f);
                if (z > 1 && SpeedMul <= 1.01f) agirT = 0.4f;
            }
            else fx.Burst(pos + Vector3.up, Pal.Enemy, 8, 4f);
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

        public void HitStop()
        {
            if (SpeedMul <= 1.01f) hitStop = cfg.feel.hitStopSeconds;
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
            if (inGame && Ders && !world.tilt.Active) s *= 0.08f; else if (inGame && agirT > 0f) s *= 0.4f;
            Time.timeScale = s;
            Time.fixedDeltaTime = 0.02f * Mathf.Clamp(s, 0.25f, 1f);
        }

        void Update()
        {
            IsitTick();
            float udt = Time.unscaledDeltaTime;
            if (hitStop > 0f) hitStop -= udt;
            if (agirT > 0f) agirT -= udt;
            ApplyTime();
            bool inGame = flow.Current == ScreenId.Game;
            bool yag = !GercekDunya.Acik || GercekDunya.I.Yagiyor, adada = GercekDunya.Acik && GercekDunya.I.AdaDa;
            audioHub.Loop(Sfx.Rain, !yag ? 0f : (inGame ? 0.24f : 0.12f)); audioHub.Loop(Sfx.Sea, (inGame ? 0.5f : 0.35f) * (adada ? 0.6f : 1f)); audioHub.Loop(Sfx.Orman, adada ? (yag ? 0.15f : 0.42f) : 0f);
            if (!inGame && level == null && Gercek.Var) MenuManzara(udt);
            if (!inGame || level == null) return;

            float dt = Time.deltaTime;
            if (Cutscene) { EscapeScene(dt, udt); return; }
            if (bot != null) bot.Tick(dt);
            bool egik = world.tilt.Active;
            Karart(dt);
            world.Tick(input, player.yaw, player.transform.position, udt);
            if (world.tilt.Active && !egik) { egmeSayisi++; EgimNo++; bool ard = levelTime - sonEgim < 9f; artArda = ard ? artArda + 1 : 0; ArtArdaEgim = (levelIndex >= 4 || Usta) && ard; }
            if (world.tilt.Active) sonEgim = levelTime;
            puan.Tick(udt); SonsuzTick();
            zincir.Tick(udt); DersTick(udt);
            player.Tick(input, dt);
            director.Tick(dt, TrySpawn);
            levelTime += dt;
            for (int i = enemies.Count - 1; i >= 0; i--)
                if (i < enemies.Count) enemies[i].Tick(dt);

            audioHub.Loop(Sfx.Creak, world.tilt.Angle / cfg.tilt.maxAngle * 0.6f);
            if (introT > 0f) introT -= dt;
            audioHub.Loop(Sfx.Heli, Escaping && heli != null ? 0.6f : Mathf.Clamp01(introT / 5f) * 0.6f);

            if (player.health.Dead) { Lose(); return; }
            if (level.cfg.hedef != Hedef.Temizle && HedefTamam()) { ui.hud.Refresh(); Win(); return; }
            if (director.Cleared)
            {
                if (level.cfg.iskele)
                {
                    if (!Escaping) { Escaping = true; iskele = Iskele.Create(level.root.transform, level.halfL); level.heliPad = iskele.yer; ui.hud.Message("İskele indi: ormana koş!", 999f); }
                    else if (iskele != null && iskele.Indi)
                    {
                        Vector3 d = player.transform.position - iskele.yer; d.y = 0f;
                        if (d.magnitude <= 2.2f) { BeginEscape(); return; }
                    }
                    ui.hud.Refresh(); return;
                }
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

        /// <summary>Tutunan miknatisliyi egmeye calisana nedenini soyler.</summary>
        void MiknatisUyar(float udt)
        {
            if (miknatisT > 0f) { miknatisT -= udt; return; }
            if (!world.tilt.Active || world.tilt.Angle < 10f) return;
            for (int i = 0; i < enemies.Count; i++)
                if (enemies[i].Alive && enemies[i].cfg.footHitsNeeded > enemies[i].footHits && (enemies[i].transform.position - player.transform.position).sqrMagnitude < 300f)
                { miknatisT = 12f; ui.hud.Message(enemies[i].cfg.name + " tutunuyor: ayağına ateş et", 2.5f); return; }
        }

        void DersTick(float udt)
        {
            MiknatisUyar(udt);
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

        float menuT;
        /// <summary>Menulerin arkasinda canli sahne: yavasca salinan kamera, hafifce yatan ufuk.</summary>
        void MenuManzara(float udt)
        {
            if (!GercekDunya.Acik) world.Gercekci(true);
            GercekDunya.I.Hava(save.unlocked > 6 ? 6 : 0);
            menuT += udt;
            world.pivot.rotation = Quaternion.Euler(Mathf.Sin(menuT * 0.31f) * 2f, 0f, Mathf.Sin(menuT * 0.23f) * 6f);
            cam.fieldOfView = 44f;
            cam.transform.SetPositionAndRotation(new Vector3(-2.6f + Mathf.Sin(menuT * 0.11f) * 0.7f, 2.1f, -13.5f), world.pivot.rotation * Quaternion.Euler(1.5f, 9f + Mathf.Sin(menuT * 0.13f) * 5f, 0f));
        }

        /// <summary>Karartma: ikinci dalga baslarken isiklar kesilir, yalniz fener kalir.</summary>
        void Karart(float dt)
        {
            if (!level.cfg.karartma || !GercekDunya.Acik) return;
            if (!karartildi && levelTime > 9f) { karartildi = true; karartT = 99f; GercekDunya.I.karart = 1f; ui.hud.Buyuk("IŞIKLAR KESİLDİ", 1.8f); audioHub.Play(Sfx.Block, 0.8f); audioHub.Play(Sfx.Dalga, 0.5f); }
            if (karartT > 0f) { karartT -= dt; if (karartT <= 0f) GercekDunya.I.karart = 0f; }
        }

        // ---------- Isitma: ilk kez cizilen her sey bolum acilirken, karartma altinda cizilir; oyun ortasinda takilma olmaz ----------

        int isitAda = -1, isitKare; GameObject isit;
        void Isit()
        {
            foreach (KeyValuePair<EnemyKind, Stack<Enemy>> k in pool)
            {
                int n = 0; foreach (WaveCfg w in level.cfg.waves) n += k.Key == EnemyKind.Kosucu ? w.runners : k.Key == EnemyKind.Kalkanli ? w.shields : k.Key == EnemyKind.Miknatisli ? w.magnets : k.Key == EnemyKind.Asker ? w.soldiers : k.Key == EnemyKind.Nisanci ? w.nisanci : w.kaptan;
                for (n = Mathf.Min(n, k.Key == EnemyKind.Kosucu || k.Key == EnemyKind.Asker ? 5 : 3); k.Value.Count < n;) k.Value.Push(Enemy.Create(this, k.Key, enemyRoot));
            }
            if (!Gercek.Var || BotMode || isitAda == level.cfg.mekan) return;
            isitAda = level.cfg.mekan; isitKare = 4; isit = new GameObject("Isitma"); isit.transform.SetParent(cam.transform, false); isit.transform.localPosition = new Vector3(0f, -1f, 9f);
            foreach (EnemyKind k in System.Enum.GetValues(typeof(EnemyKind))) { GameObject g = new GameObject("Dusman"); g.transform.SetParent(isit.transform, false); new AskerRig(k, cfg.Enemy(k), g.transform); }
            Gercek.Koy("varil", isit.transform, Gercek.Malzeme("varil", "Canli", "_Renk", "varil_renk", "_Normal", "duz_normal", "_Puruz", "varil_puruz"));
            foreach (string d in new[] { "isilti", "leke", "cizgi", "alev", "disk", "pist", "ada" }) { Gercek.Dortgen("D", isit.transform, d, true, Color.white); Gercek.Dortgen("D", isit.transform, d, false, Color.white); }
            if (level.cfg.mekan == 0) { Helicopter h = Helicopter.Create(isit.transform, Vector3.zero, 1f, false); h.enabled = false; }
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
            Cutscene = true; cutT = 0f;
            cutFrom = cam.transform.position; cutRot = cam.transform.rotation;
            player.gun.SetVisible(false);
            ui.hud.OnShown(false); ui.hud.gameObject.SetActive(false);
            if (iskele != null) return;
            Helicopter.AdaGoster(level.root.transform, level.heliPad, cfg.feel.seaLevel);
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
            Vector3[] y = { cutFrom, new Vector3(0f, 1.8f, 17.5f), new Vector3(1.6f, 3.4f, 22.5f), new Vector3(3.5f, 9f, 31f), new Vector3(0f, 17f, 42f) };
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
            int biten = Sonsuz && !BotMode ? Techizat.Biten(save) : Mathf.Max(Techizat.Biten(save), levelIndex); Donanim d = Donanim.Hesapla(biten, BotMode ? Donanim.SirayaGore(Techizat.KartHakki(biten)) : save.guc, Gercek.Var); if (pompaliVer) d.silah[1] = true; return d;
        }

        public int sonYildiz, kazanilan = -1;
        void Win()
        {
            wins++; yardim.Kazandi(); kazanilan = !Sonsuz && levelIndex >= Techizat.Biten(save) ? levelIndex : -1;
            save.CompleteLevel(levelIndex, cfg.levels.Length);
            sonToplam = Mathf.Max(1, director.Killed); sonYildiz = Yildiz.Hesap(player.health.Toplam, bolumDenize, sonToplam); puan.Toplam += sonYildiz * 500; rekorOldu = save.RekorMu(levelIndex, puan.Toplam); save.YildizVer(levelIndex, sonYildiz);
            save.Store(store);
            audioHub.Play(kazanilan >= 0 ? Sfx.Odul : Sfx.Win, 0.9f);
            flow.Go(ScreenId.Win);
        }

        void Lose()
        {
            losses++; if (Sonsuz) { rekorOldu = save.RekorMu(levelIndex, puan.Toplam); save.Store(store); } else yardim.Kaybetti();
            audioHub.Play(Sfx.Lose, 0.9f);
            Haptic(2);
            flow.Go(ScreenId.Lose);
        }

        /// <summary>Yalnizca testler icin.</summary>
        public void ForceWin() { if (flow.Current == ScreenId.Game) Win(); }
        public void ForceLose() { if (flow.Current == ScreenId.Game) Lose(); }

        // Arama gelince / uygulama arka plana gecince oyun duraklar
        void OnApplicationPause(bool paused) { if (paused && !BotMode) PauseGame(); }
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
