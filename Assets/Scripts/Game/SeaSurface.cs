using UnityEngine;

namespace Alabora
{
    /// <summary>Koseli (low-poly) dalga yuzeyi. Diziler bir kez ayrilir, her kare yeniden doldurulur.</summary>
    public class SeaSurface : MonoBehaviour
    {
        const int N = 32;
        const float Cell = 6f;
        readonly float[] h = new float[(N + 1) * (N + 1)];
        readonly Vector3[] v = new Vector3[N * N * 6], nrm = new Vector3[N * N * 6];
        Transform[] crests;
        Mesh mesh;

        public void Init()
        {
            int[] tri = new int[v.Length];
            for (int i = 0; i < tri.Length; i++) tri[i] = i;
            mesh = new Mesh(); mesh.name = "Deniz"; mesh.MarkDynamic();
            Fill(0f);
            mesh.vertices = v; mesh.normals = nrm; mesh.triangles = tri;
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(N * Cell, 4f, N * Cell));
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer r = gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial = Prims.Mat(Pal.Sea, false, true);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            // Dalgayla inip cikan kopuk cizgileri
            crests = new Transform[26];
            System.Random q = new System.Random(5);
            for (int i = 0; i < crests.Length; i++)
            {
                float a = (float)q.NextDouble() * 6.28f, d = 16f + (float)q.NextDouble() * 45f;
                crests[i] = Prims.Make(PrimitiveType.Cube, "Kopuk", transform, new Vector3(Mathf.Cos(a) * d, 0f, Mathf.Sin(a) * d),
                                       new Vector3(1.4f + (float)q.NextDouble() * 2.4f, 0.05f, 0.22f), Pal.Foam).transform;
                crests[i].localRotation = Quaternion.Euler(0f, -20f + (float)q.NextDouble() * 40f, 0f);
            }
        }

        public void Tick(float t)
        {
            Fill(t);
            mesh.vertices = v; mesh.normals = nrm;
            for (int i = 0; i < crests.Length; i++)
            {
                Vector3 p = crests[i].localPosition;
                p.y = Waves.Height(p.x, p.z, t) - 0.12f + Mathf.Sin(t * 0.7f + i) * 0.16f;   // ara ara batip cikar
                crests[i].localPosition = p;
            }
        }

        void Fill(float t)
        {
            const float o = -N * Cell * 0.5f;
            for (int z = 0, i = 0; z <= N; z++) for (int x = 0; x <= N; x++, i++) h[i] = Waves.Height(o + x * Cell, o + z * Cell, t);
            int k = 0;
            for (int z = 0; z < N; z++)
                for (int x = 0; x < N; x++)
                {
                    int i = z * (N + 1) + x;
                    float x0 = o + x * Cell, z0 = o + z * Cell, x1 = x0 + Cell, z1 = z0 + Cell;
                    Tri(k, new Vector3(x0, h[i], z0), new Vector3(x0, h[i + N + 1], z1), new Vector3(x1, h[i + N + 2], z1));
                    Tri(k + 3, new Vector3(x0, h[i], z0), new Vector3(x1, h[i + N + 2], z1), new Vector3(x1, h[i + 1], z0));
                    k += 6;
                }
        }

        void Tri(int k, Vector3 a, Vector3 b, Vector3 c)
        {
            v[k] = a; v[k + 1] = b; v[k + 2] = c;
            nrm[k] = nrm[k + 1] = nrm[k + 2] = Vector3.Cross(b - a, c - a).normalized;
        }

        void OnDestroy() { if (mesh != null) Destroy(mesh); }
    }
}
