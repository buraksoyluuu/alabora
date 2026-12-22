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
        public Vector3 GravityDir = Vector3.down;

        GameConfig cfg;
        Transform sea, rain;
        float seaY, rainScroll, bob;
        const float RainBox = 16f;

        public void Init(GameConfig config)
        {
            cfg = config;
            tilt = new TiltModel(cfg.tilt);
            energy = new EnergyModel(cfg.tilt);
            seaY = cfg.feel.seaLevel;

            pivot = new GameObject("DunyaEgimi").transform;
            pivot.SetParent(transform, false);

            sea = Prims.Make(PrimitiveType.Plane, "Deniz", pivot, new Vector3(0f, seaY, 0f), new Vector3(80f, 1f, 80f), Pal.Sea).transform;

            // Gokyuzu: sis rengi zemin + egimle birlikte donen bulut katmani
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 2f / 8f;
                Prims.Make(PrimitiveType.Cube, "Bulut", pivot,
                           new Vector3(Mathf.Cos(a) * 55f, 34f + (i % 3) * 5f, Mathf.Sin(a) * 55f),
                           new Vector3(46f, 3f, 30f), Pal.Cloud, false, true);
            }
            // Ufuk cizgisi: denizle gok arasinda koyu bant, egimi okunur kilar
            for (int i = 0; i < 4; i++)
            {
                Transform band = Prims.Make(PrimitiveType.Cube, "Ufuk", pivot, Vector3.zero, new Vector3(130f, 1.4f, 1f), Pal.Cloud, false, true).transform;
                band.localRotation = Quaternion.Euler(0f, i * 90f, 0f);
                band.localPosition = band.localRotation * new Vector3(0f, seaY + 0.7f, 62f);
            }

            GameObject lightGo = new GameObject("Gunes");
            lightGo.transform.SetParent(pivot, false);
            lightGo.transform.localRotation = Quaternion.Euler(52f, -35f, 0f);
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(0.9f, 0.93f, 1f);
            l.intensity = 0.75f;
            l.shadows = LightShadows.None;

            BuildRain();

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Pal.Sky;
            RenderSettings.fogDensity = cfg.feel.fogDensity;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.39f, 0.46f);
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
            tilt.Reset();
            energy.Reset();
            Apply(Vector3.right, Vector3.forward);
        }

        /// <summary>dt gercek zamandir: enerji ve egim yavas cekimden etkilenmez.</summary>
        public void Tick(IGameInput input, float yaw, Vector3 focus, float unscaledDt)
        {
            bool want = input != null && input.TiltHeld;
            bool was = tilt.Active;
            bool active = energy.Tick(unscaledDt, want);
            if (active && !was) tilt.Begin(input.DeviceGravity);
            if (!active && was) tilt.End();

            Vector2 raw = Vector2.zero;
            if (active) raw = input.UseSensor ? TiltModel.FromGravity(tilt.RefGravity, input.DeviceGravity) : input.TiltDrag;
            tilt.Update(raw, unscaledDt);

            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            Apply(q * Vector3.right, q * Vector3.forward);

            // Deniz hafifce calkalanir, yagmur gercek "asagi" yonunde akar ve oyuncuyu izler
            bob += unscaledDt;
            sea.localPosition = new Vector3(0f, seaY + Mathf.Sin(bob * 0.8f) * 0.12f, 0f);
            rainScroll = Mathf.Repeat(rainScroll + cfg.feel.rainSpeed * Time.deltaTime, RainBox);
            Vector3 local = pivot.InverseTransformPoint(focus);
            rain.localPosition = new Vector3(local.x, local.y - 4f - rainScroll, local.z);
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
            return Vector3.Dot(worldPos - pivot.position, -GravityDir) - seaY;
        }

        /// <summary>Guverte duzleminde kayma yonu ve siddeti (0..1).</summary>
        public Vector3 SlideVector()
        {
            Vector3 g = GravityDir;
            return new Vector3(g.x, 0f, g.z);
        }
    }
}
