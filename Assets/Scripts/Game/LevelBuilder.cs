using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Alabora
{
    public class LevelRuntime
    {
        public LevelCfg cfg;
        public GameObject root;
        public NavMeshDataInstance nav;
        public bool hasNav;
        public float halfW, halfL;
        public readonly List<Vector3> spawns = new List<Vector3>();
        public readonly List<Vector3> backSpawns = new List<Vector3>();
        public readonly List<Vector3> kenarlar = new List<Vector3>();   // yan kupestelerde tirmanma yerleri (ic nokta)
        public readonly List<Barrel> barrels = new List<Barrel>();
        public readonly List<LooseProp> props = new List<LooseProp>();
        public Vector3 playerStart;
        public Vector3 heliPad;
        public readonly List<Vector3> nests = new List<Vector3>();   // nisanci kuleleri

        public void Dispose()
        {
            if (hasNav) { nav.Remove(); hasNav = false; }
            if (root != null) { root.SetActive(false); Object.Destroy(root); }
            root = null;
        }
    }

    /// <summary>Bolum geometrisi ve NavMesh kodla uretilir. Geometri asla dondurulmez.</summary>
    public static class LevelBuilder
    {
        public const float CrateSize = 1.3f;
        /// <summary>Oyuncunun arkasinda kalan guverte: geri cekilip sagi solu kontrol edebilsin.</summary>
        public const float BaslangicPayi = 6f;

        public static LevelRuntime Build(GameConfig cfg, LevelCfg lv)
        {
            LevelRuntime rt = new LevelRuntime();
            rt.cfg = lv;
            rt.halfW = lv.width * 0.5f;
            rt.halfL = lv.length * 0.5f;
            rt.root = new GameObject("Bolum");
            Transform root = rt.root.transform;
            System.Random rng = new System.Random(lv.seed);
            List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();

            if (Gercek.Var) { BuildReal(rt, root, rng, sources); return Finish(rt, sources); }

            // Guverte: ust yuzey y = 0
            GameObject deck = Prims.Make(PrimitiveType.Cube, "Guverte", root, new Vector3(0f, -0.5f, 0f),
                                         new Vector3(lv.width, 1f, lv.length), Pal.Platform, true);
            sources.Add(BoxSource(deck.transform, Vector3.one, 0));
            deck.GetComponent<MeshRenderer>().sharedMaterial = Prims.Mat(Pal.Platform, false, true);   // islak zemin
            Prims.Shadows(deck, true, true);

            // Kenar seritleri (yalnizca gorsel) ve ayaklar
            float seaDepth = -cfg.feel.seaLevel + 3f;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                Prims.Make(PrimitiveType.Cube, "Serit", root, new Vector3(sx * (rt.halfW - 0.15f), 0.01f, 0f),
                           new Vector3(0.3f, 0.02f, lv.length), Pal.PlatformDark);
                for (int sz = -1; sz <= 1; sz += 2)
                    Prims.Make(PrimitiveType.Cylinder, "Ayak", root,
                               new Vector3(sx * (rt.halfW - 1f), -1f - seaDepth * 0.5f, sz * (rt.halfL - 2f)),
                               new Vector3(0.9f, seaDepth * 0.5f, 0.9f), Pal.Metal);
            }
            for (int sz = -1; sz <= 1; sz += 2)
                Prims.Make(PrimitiveType.Cube, "Serit", root, new Vector3(0f, 0.01f, sz * (rt.halfL - 0.15f)),
                           new Vector3(lv.width, 0.02f, 0.3f), Pal.PlatformDark);

            rt.playerStart = new Vector3(0f, 0.05f, -rt.halfL + BaslangicPayi);
            rt.heliPad = new Vector3(0f, 0f, rt.halfL - 5f);

            // Sandiklar: siper. Orta seridi ve baslangici bos birak.
            List<Vector3> placed = new List<Vector3>();
            for (int i = 0; i < lv.crates; i++)
            {
                for (int attempt = 0; attempt < 20; attempt++)
                {
                    float x = Range(rng, -rt.halfW + 1.2f, rt.halfW - 1.2f);
                    float z = Range(rng, -rt.halfL + 7f, rt.halfL - 8f);
                    if (Mathf.Abs(x) < 1.4f) continue;
                    Vector3 p = new Vector3(x, CrateSize * 0.5f, z);
                    if (TooClose(placed, p, 3f)) continue;
                    placed.Add(p);
                    GameObject crate = Prims.Make(PrimitiveType.Cube, "Sandik", root, p, Vector3.one * CrateSize, Pal.Crate, true);
                    for (int k = -1; k <= 1; k += 2)   // tahta citalar
                        Prims.Make(PrimitiveType.Cube, "Cita", crate.transform, new Vector3(0f, k * 0.42f, 0f), new Vector3(1.04f, 0.12f, 1.04f), Pal.Rope);
                    Prims.Shadows(crate, true, true);
                    sources.Add(BoxSource(crate.transform, Vector3.one, 1));   // 1 = Not Walkable
                    break;
                }
            }

            // Kayan variller
            for (int i = 0; i < lv.barrels; i++)
            {
                for (int attempt = 0; attempt < 20; attempt++)
                {
                    float x = Range(rng, -rt.halfW + 1.5f, rt.halfW - 1.5f);
                    float z = Range(rng, -rt.halfL + 8f, rt.halfL - 6f);
                    Vector3 p = new Vector3(x, 0.6f, z);
                    if (TooClose(placed, p, 2f)) continue;
                    placed.Add(p);
                    rt.barrels.Add(Barrel.Create(root, p));
                    break;
                }
            }

            // Dogma noktalari: uzak uc boyunca
            int cols = Mathf.Max(2, Mathf.FloorToInt(lv.width / 3f));
            for (int i = 0; i < cols; i++)
            {
                float x = Mathf.Lerp(-rt.halfW + 1.2f, rt.halfW - 1.2f, cols == 1 ? 0.5f : (float)i / (cols - 1));
                rt.spawns.Add(new Vector3(x, 0f, rt.halfL - 1.5f));
                if (lv.length >= 34f) rt.spawns.Add(new Vector3(x, 0f, rt.halfL - 4.5f));
                rt.backSpawns.Add(new Vector3(x, 0f, -rt.halfL + 0.9f));   // oyuncu uzak uca yerlesirse kullanilir
            }

            Decor.Build(cfg, rt, new System.Random(lv.seed + 500));
            return Finish(rt, sources);
        }

        /// <summary>Gercekci sahne: goruntu hazir gelir, burada yalniz carpisma kutulari, variller ve dogma noktalari kurulur.</summary>
        static void BuildReal(LevelRuntime rt, Transform root, System.Random rng, List<NavMeshBuildSource> sources)
        {
            sources.Add(BoxSource(Collide(root, "Guverte", new Vector3(0f, -0.5f, 0f), new Vector3(rt.halfW * 2f, 1f, rt.halfL * 2f)), Vector3.one, 0));
            List<Vector3> placed = new List<Vector3>();
            bool ada = rt.cfg.mekan == 1 && GercekDunya.AdaVar; string dosya = rt.cfg.mekan == 2 && GercekDunya.BuzVar ? "buz_sahne" : ada ? "ada_sahne" : "sahne";
            foreach (float[] k in Gercek.Satirlar("yuva", dosya)) rt.nests.Add(new Vector3(k[0], k[1], k[2]));
            foreach (float[] k in Gercek.Satirlar("kutu", dosya))
            {
                Vector3 p = new Vector3(k[0], k[1], k[2]);
                sources.Add(BoxSource(Collide(root, "Siper", p, new Vector3(k[3], k[4], k[5])), Vector3.one, 1));
                placed.Add(p);
            }
            rt.playerStart = new Vector3(0f, 0.05f, -rt.halfL + BaslangicPayi);
            rt.heliPad = new Vector3(0f, 0f, rt.halfL - 5f);
            for (int i = 0; i < rt.cfg.barrels; i++)
                for (int attempt = 0; attempt < 30; attempt++)
                {
                    Vector3 p = new Vector3(Range(rng, -rt.halfW + 1.3f, rt.halfW - 1.3f), 0.6f, Range(rng, -rt.halfL + 9f, rt.halfL - 6f));
                    if (TooClose(placed, p, 1.9f)) continue;
                    placed.Add(p); rt.barrels.Add(Barrel.Create(root, p, ada && i % 3 != 2)); break;
                }
            for (int i = 0; i < 4; i++)
            {
                float x = Mathf.Lerp(-rt.halfW + 1.2f, rt.halfW - 1.2f, i / 3f);
                rt.spawns.Add(new Vector3(x, 0f, rt.halfL - 1.5f)); rt.spawns.Add(new Vector3(x, 0f, rt.halfL - 4.5f));
                rt.backSpawns.Add(new Vector3(x, 0f, -rt.halfL + 0.9f));
            }
            // Kirilan sandiklar: biri bomba, biri can. Ilk bolum yalniz temel kurallari ogretir.
            if (Yenilik.Acik(Yeni.KirikSandik) && rt.cfg.barrels > 0)
                for (int i = 0; i < 2; i++)
                    for (int d = 0; d < 30; d++)
                    {
                        Vector3 p = new Vector3(Range(rng, -rt.halfW + 1.6f, rt.halfW - 1.6f), 0.43f, Range(rng, -rt.halfL + 7f, rt.halfL - 7f)); if (TooClose(placed, p, 2.1f)) continue;
                        placed.Add(p); rt.barrels.Add(Barrel.Sandik(root, p, i == 0)); break;
                    }
        }

        static Transform Collide(Transform root, string name, Vector3 p, Vector3 s)
        {
            GameObject go = new GameObject(name); go.transform.SetParent(root, false);
            go.transform.localPosition = p; go.transform.localScale = s; go.AddComponent<BoxCollider>();
            return go.transform;
        }

        static LevelRuntime Finish(LevelRuntime rt, List<NavMeshBuildSource> sources)
        {
            for (int k = -1; k <= 1; k += 2) for (int i = 0; i < 5; i++) { float z = -rt.halfL + 3.5f + i * (rt.halfL * 2f - 12f) / 4f; Vector3 ic = new Vector3(k * (rt.halfW - 0.9f), 0f, z); bool dolu = false; foreach (NavMeshBuildSource b0 in sources) if (b0.area == 1) { Vector3 m = b0.transform.MultiplyPoint3x4(Vector3.zero), e = b0.transform.lossyScale; if (Mathf.Abs(m.x - ic.x) < e.x * 0.5f + 0.6f && Mathf.Abs(m.z - z) < e.z * 0.5f + 0.6f) dolu = true; } if (!dolu) rt.kenarlar.Add(ic); }
            LevelCfg lv = rt.cfg;
            // NavMesh: calisma aninda, paket gerektirmeden
            NavMeshBuildSettings s = NavMesh.GetSettingsByID(0);
            s.agentRadius = 0.4f;
            s.agentHeight = 2f;
            s.agentClimb = 0.3f;
            Bounds b = new Bounds(new Vector3(0f, 0f, 0f), new Vector3(lv.width + 2f, 6f, lv.length + 2f));
            NavMeshData data = NavMeshBuilder.BuildNavMeshData(s, sources, b, Vector3.zero, Quaternion.identity);
            if (data != null) { rt.nav = NavMesh.AddNavMeshData(data); rt.hasNav = true; }
            return rt;
        }

        static NavMeshBuildSource BoxSource(Transform t, Vector3 size, int area)
        {
            NavMeshBuildSource src = new NavMeshBuildSource();
            src.shape = NavMeshBuildSourceShape.Box;
            src.size = size;
            src.transform = t.localToWorldMatrix;
            src.area = area;
            return src;
        }

        static float Range(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

        static bool TooClose(List<Vector3> list, Vector3 p, float d)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Vector3 v = list[i] - p; v.y = 0f;
                if (v.sqrMagnitude < d * d) return true;
            }
            return false;
        }
    }
}
