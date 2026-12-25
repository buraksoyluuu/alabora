using UnityEngine;
using UnityEngine.Rendering;

namespace Alabora
{
    /// <summary>
    /// Egim teknigi: bolum geometrisi donmez. Yercekimi yonu degisir;
    /// deniz, gokyuzu, yagmur ve isik ayni donusle yatirilir, kamera da buna uyar.
    /// </summary>
    public class WorldTilt : MonoBehaviour
    {
        public TiltModel tilt;
        public EnergyModel energy;
        public Transform pivot;
        public Quaternion Rotation = Quaternion.identity;
        readonly DogalDurus durus = new DogalDurus(); readonly EgimKarari karar = new EgimKarari(); float basT;
        public Vector3 GravityDir = Vector3.down;

        GameConfig cfg;
        Transform sea, rain;
        SeaSurface surface;
        Light sun;
        float flashT = 99f, nextFlash = 8f, thunderIn = -1f;
        /// <summary>Kacis sahnesinde deniz yukselir, platform batar gorunur.</summary>
        public float SeaRise;
        float seaY, rainScroll, bob;
        const float RainBox = 16f;

        readonly System.Collections.Generic.List<GameObject> sade = new System.Collections.Generic.List<GameObject>();
        GercekDunya gercek;

        public void Init(GameConfig config)
        {
            cfg = config;
            tilt = new TiltModel(cfg.tilt);
            energy = new EnergyModel(cfg.tilt);
            seaY = cfg.feel.seaLevel;

            pivot = new GameObject("DunyaEgimi").transform;
            pivot.SetParent(transform, false);

            sea = new GameObject("Deniz").transform;
            sea.SetParent(pivot, false); sea.localPosition = new Vector3(0f, seaY, 0f);
            Prims.Make(PrimitiveType.Plane, "Uzak", sea, new Vector3(0f, -1.2f, 0f), new Vector3(80f, 1f, 80f), Pal.Sea);
            surface = sea.gameObject.AddComponent<SeaSurface>();
            surface.Init();

            // Gokyuzu: sis rengi zemin + egimle birlikte donen bulut katmani
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 2f / 8f;
                sade.Add(Prims.Make(PrimitiveType.Cube, "Bulut", pivot,
                           new Vector3(Mathf.Cos(a) * 55f, 34f + (i % 3) * 5f, Mathf.Sin(a) * 55f),
                           new Vector3(46f, 3f, 30f), Pal.Cloud, false, true));
            }
            GameObject lightGo = new GameObject("Gunes");
            lightGo.transform.SetParent(pivot, false);
            lightGo.transform.localRotation = Quaternion.Euler(52f, -35f, 0f);
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(0.9f, 0.93f, 1f);
            l.intensity = 0.75f;
            l.shadows = LightShadows.Hard;
            l.shadowStrength = 0.65f;
            sun = l;

            BuildRain();
            sade.Add(sea.gameObject); sade.Add(rain.gameObject); sade.Add(lightGo);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Pal.Sky;
            RenderSettings.fogDensity = cfg.feel.fogDensity;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.39f, 0.46f);
        }

        /// <summary>Gercekci sahneyi acar ya da kapatir; varliklari yoksa sade gorunum kalir.</summary>
        public void Gercekci(bool v)
        {
            if (!Gercek.Var) return;
            if (gercek == null) { gercek = GercekDunya.Kur(transform, this); for (int i = 0; i < sade.Count; i++) sade[i].SetActive(false); RenderSettings.fog = false; }
            GameRoot.I.cam.farClipPlane = 2200f;
            gercek.Goster(v);
        }

        void BuildRain()
        {
            int n = cfg.feel.rainStreaks;
            System.Random r = new System.Random(7);
            Vector3[] v = new Vector3[n * 8];
            int[] tri = new int[n * 24];
            for (int i = 0; i < n; i++)
            {
                Vector3 p = new Vector3((float)r.NextDouble() * 30f - 15f, (float)r.NextDouble() * RainBox, (float)r.NextDouble() * 30f - 15f);
                if (Mathf.Abs(p.x) < 2f && Mathf.Abs(p.z) < 2f) p.x += p.x < 0f ? -2f : 2f;   // kameraya yapisik kalin cizgi olmasin
                const float w = 0.012f, h = 0.45f;
                int b = i * 8;
                v[b + 0] = p + new Vector3(-w, 0, 0); v[b + 1] = p + new Vector3(w, 0, 0);
                v[b + 2] = p + new Vector3(w, h, 0); v[b + 3] = p + new Vector3(-w, h, 0);
                v[b + 4] = p + new Vector3(0, 0, -w); v[b + 5] = p + new Vector3(0, 0, w);
                v[b + 6] = p + new Vector3(0, h, w); v[b + 7] = p + new Vector3(0, h, -w);
                int t = i * 24;
                for (int q = 0; q < 2; q++)
                {
                    int o = b + q * 4, k = t + q * 12;
                    tri[k + 0] = o; tri[k + 1] = o + 2; tri[k + 2] = o + 1; tri[k + 3] = o; tri[k + 4] = o + 3; tri[k + 5] = o + 2;
                    tri[k + 6] = o; tri[k + 7] = o + 1; tri[k + 8] = o + 2; tri[k + 9] = o; tri[k + 10] = o + 2; tri[k + 11] = o + 3;
                }
            }
            Mesh mesh = new Mesh();
            mesh.name = "Yagmur";
            mesh.vertices = v;
            mesh.triangles = tri;
            mesh.bounds = new Bounds(new Vector3(0f, RainBox, 0f), new Vector3(40f, RainBox * 3f, 40f));

            rain = new GameObject("Yagmur").transform;
            rain.SetParent(pivot, false);
            for (int i = 0; i < 2; i++)
            {
                GameObject go = new GameObject("Katman" + i);
                go.transform.SetParent(rain, false);
                go.transform.localPosition = new Vector3(0f, i * RainBox, 0f);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                MeshRenderer mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = Prims.Mat(Pal.Rain, true);
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        public void ResetState()
        {
            SeaRise = 0f; zorla = zorlaZ = 0f;
            tilt.Reset();
            energy.Reset();
            Apply(Vector3.right, Vector3.forward);
        }

        /// <summary>dt gercek zamandir: enerji ve egim yavas cekimden etkilenmez.</summary>
        public void Tick(IGameInput input, float yaw, Vector3 focus, float unscaledDt)
        {
            bool want = input != null && input.TiltHeld && !GameRoot.I.EgKilitli && !(GameRoot.I.ozel != null && GameRoot.I.ozel.EgKapali);
            bool was = tilt.Active;
            // Kisa dokunus da tam bir egim yapar; art arda basista platform salincak gibi gidip gelmez
            basT += unscaledDt; if (was && !want && basT < 0.9f && !GameRoot.BotMode && input != null) want = true;
            bool active = energy.Tick(unscaledDt, want);
            if (input != null && !active) durus.Tick(input.DeviceGravity, unscaledDt);
            if (active && !was) { tilt.Begin(durus.Yon.sqrMagnitude > 0.01f ? durus.Yon : input.DeviceGravity); karar.Basla(); basT = 0f; }
            if (!active && was) tilt.End();

            Vector2 raw = Vector2.zero;
            if (active)
            {
                Vector2 surukle = input.TiltDrag;
                if (!input.UseSensor && (surukle.magnitude >= cfg.tilt.deadZone || GameRoot.BotMode)) raw = surukle;
                else
                {
                    Vector2 ham = input.UseSensor ? TiltModel.FromGravity(tilt.RefGravity, input.DeviceGravity) * cfg.tilt.sensorGain : Vector2.zero;
                    raw = karar.Tick(ham, () => { Vector3 l = Quaternion.Euler(0f, -yaw, 0f) * KenarYonu(focus); Vector2 k = new Vector2(l.x, l.z); if (cfg.tilt.invertRoll) k.x = -k.x; if (cfg.tilt.invertPitch) k.y = -k.y; return k; }, cfg.tilt, unscaledDt);
                }
            }
            // Buyuk dalga: gemi kendiliginden yatar; oyun durunca o da durur
            bool uyari; float da = input != null && dalga != null ? dalga.Tick(Time.deltaTime, out uyari) : DalgaYok(out uyari);
            if (uyari) { GameRoot.I.audioHub.Play(Sfx.Dalga, 1f); }
            Vector3 dl = Quaternion.Euler(0f, -yaw, 0f) * new Vector3(da + zorla, 0f, zorlaZ);
            tilt.Update(raw, unscaledDt, new Vector2(dl.x, dl.z));

            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            Apply(q * Vector3.right, q * Vector3.forward);

            // Deniz hafifce calkalanir, yagmur gercek "asagi" yonunde akar ve oyuncuyu izler
            bob += unscaledDt;
            sea.localPosition = new Vector3(0f, seaY + SeaRise, 0f);
            if (gercek == null) surface.Tick(bob);
            Weather(Time.deltaTime);
            rainScroll = Mathf.Repeat(rainScroll + cfg.feel.rainSpeed * Time.deltaTime, RainBox);
            Vector3 local = pivot.InverseTransformPoint(focus);
            rain.localPosition = new Vector3(local.x, local.y - 4f - rainScroll, local.z);
        }

        /// <summary>Gelistirme: EG suresi uzar.</summary>
        public void EgimSuresi(float ek) { TiltCfg t = cfg.tilt.Kopya(); t.useSeconds += ek; t.refillSeconds = EgKurali.Dolum(GameRoot.I.EgNo); energy = new EnergyModel(t); }
        /// <summary>Bolumun deniz dalgasi (yoksa null).</summary>
        public DalgaModel dalga;
        /// <summary>Isyan: Kaptan'in gemiyi yatirisi, saga (+x) derece.</summary>
        public float zorla;
        /// <summary>Batan gemi: surekli kica yatma (-z), derece.</summary>
        public float zorlaZ;
        static float DalgaYok(out bool uyari) { uyari = false; return 0f; }

        static Vector3 KenarYonu(Vector3 oyuncu)
        {
            GameRoot g = GameRoot.I; Enemy en = null; float d = float.MaxValue;
            for (int i = 0; i < g.enemies.Count; i++)
            {
                Enemy e = g.enemies[i]; if (!e.Alive) continue;
                float u = (e.transform.position - oyuncu).sqrMagnitude; if (u < d) { d = u; en = e; }
            }
            return en != null && en.transform.position.x < 0f ? Vector3.left : Vector3.right;
        }

        void Weather(float dt)
        {
            GameRoot g = GameRoot.I;
            flashT += dt; if (gercek != null && !gercek.Yagiyor) { gercek.simsek = 0f; return; }
            nextFlash -= dt;
            if (nextFlash <= 0f)
            {
                nextFlash = Random.Range(cfg.feel.lightningMin, cfg.feel.lightningMax);
                thunderIn = Random.Range(0.7f, 2f);
                flashT = g.save.shake ? 0f : 99f;   // sarsinti kapaliysa parlama da yok, yalniz gok gurultusu
            }
            if (thunderIn > 0f) { thunderIn -= dt; if (thunderIn <= 0f) g.audioHub.Play(Sfx.Thunder, 0.32f); }
            float k = Lightning.Curve(flashT) * cfg.feel.lightningStrength;
            if (gercek != null) { gercek.simsek = k; return; }
            sun.intensity = 0.75f + k * 0.9f;
            Color sky = new Color(Pal.Sky.r + k * 0.35f, Pal.Sky.g + k * 0.35f, Pal.Sky.b + k * 0.38f);
            RenderSettings.fogColor = sky;
            g.cam.backgroundColor = sky;
        }

        void Apply(Vector3 right, Vector3 forward)
        {
            GravityDir = tilt.GravityDir(right, forward);
            Rotation = Quaternion.FromToRotation(Vector3.down, GravityDir);
            Physics.gravity = GravityDir * 9.81f;
            if (pivot != null) pivot.rotation = Rotation;
        }

        /// <summary>Noktanin (yatmis) deniz yuzeyinden yuksekligi. Negatifse suda.</summary>
        public float HeightAboveSea(Vector3 worldPos)
        {
            return Vector3.Dot(worldPos - pivot.position, -GravityDir) - seaY - SeaRise;
        }

        /// <summary>Guverte duzleminde kayma yonu ve siddeti (0..1).</summary>
        public Vector3 SlideVector()
        {
            Vector3 g = GravityDir;
            return new Vector3(g.x, 0f, g.z);
        }
    }
}
