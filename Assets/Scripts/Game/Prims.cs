using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Alabora
{
    public interface IGameInput
    {
        Vector2 Move { get; }
        /// <summary>x = saga donus, y = asagi bakis (derece). Okununca sifirlanir.</summary>
        Vector2 ConsumeLook();
        bool TiltHeld { get; }
        bool UseSensor { get; }
        Vector3 DeviceGravity { get; }
        /// <summary>Sensor yokken surukleme ile istenen egim (derece).</summary>
        Vector2 TiltDrag { get; }
        bool ConsumeSwap();
        bool Fire { get; }   // ates dugmesi basili
        bool Aim { get; }    // durbun acik
        bool ConsumeJump();
        bool Crouch { get; } // comelme acik
        bool ConsumeDron(); bool ConsumeUltra();
        bool BombaTut { get; }     // el bombasi dugmesi basili: yay gorunur, birakinca atilir
        bool BombaIptal { get; }
    }

    public static class Layers
    {
        public const int Level = 0;        // Default
        public const int Loose = 1;        // TransparentFX: yalniz guverteyle carpisan sus esyasi
        public const int Player = 2;       // Ignore Raycast
        public const int Enemy = 4;        // Water (hazir katman, proje ayari gerektirmez)
        public const int UI = 5;
        public const int LevelMask = 1 << Level;
        public const int ShotMask = (1 << Level) | (1 << Enemy);
    }

    public static class Pal
    {
        public static readonly Color Sea = new Color(0.05f, 0.09f, 0.25f);
        public static readonly Color Sky = new Color(0.33f, 0.40f, 0.48f);
        public static readonly Color Cloud = new Color(0.22f, 0.26f, 0.32f);
        public static readonly Color Platform = new Color(0.95f, 0.50f, 0.10f);
        public static readonly Color PlatformDark = new Color(0.70f, 0.33f, 0.06f);
        public static readonly Color Crate = new Color(0.55f, 0.30f, 0.12f);
        public static readonly Color Barrel = new Color(0.85f, 0.75f, 0.15f);
        public static readonly Color Enemy = new Color(0.85f, 0.10f, 0.10f);
        public static readonly Color EnemyDark = new Color(0.50f, 0.05f, 0.08f);
        public static readonly Color Metal = new Color(0.45f, 0.47f, 0.50f);
        public static readonly Color Warn = new Color(1f, 0.95f, 0.2f);
        public static readonly Color Rain = new Color(0.70f, 0.78f, 0.88f);
        public static readonly Color Foam = new Color(0.85f, 0.92f, 1f);
        public static readonly Color Rust = new Color(0.55f, 0.24f, 0.08f);
        public static readonly Color Wet = new Color(0.62f, 0.34f, 0.12f);
        public static readonly Color Rope = new Color(0.72f, 0.62f, 0.42f);
        public static readonly Color Lamp = new Color(1f, 0.85f, 0.45f);
        public static readonly Color Glove = new Color(0.22f, 0.24f, 0.30f);
        public static readonly Color Gun = new Color(0.15f, 0.16f, 0.18f);
        public static readonly Color Heli = new Color(0.20f, 0.45f, 0.25f);
        public static readonly Color UiPanel = new Color(0.012f, 0.016f, 0.020f, 0.92f);
        public static readonly Color UiButton = new Color(0.64f, 0.265f, 0.10f, 1f);
        public static readonly Color UiDim = new Color(0.20f, 0.235f, 0.26f, 1f);
        public static readonly Color UiKan = new Color(0.42f, 0.095f, 0.07f, 1f), UiYazi = new Color(0.915f, 0.895f, 0.845f), UiVurgu = new Color(0.89f, 0.60f, 0.30f), UiSoluk = new Color(0.66f, 0.70f, 0.73f);
    }

    /// <summary>Butun modeller Unity temel sekillerinden kodla uretilir.</summary>
    public static class Prims
    {
        static Material baseLit, baseUnlit;
        static readonly Dictionary<int, Material> cache = new Dictionary<int, Material>();

        static Material Base(bool unlit)
        {
            if (unlit)
            {
                if (baseUnlit == null) baseUnlit = Resources.Load<Material>("Mat/Unlit");
                if (baseUnlit == null) baseUnlit = new Material(FindShader("Universal Render Pipeline/Unlit", "Unlit/Color"));
                return baseUnlit;
            }
            if (baseLit == null) baseLit = Resources.Load<Material>("Mat/Lit");
            if (baseLit == null) baseLit = new Material(FindShader("Universal Render Pipeline/Lit", "Standard"));
            return baseLit;
        }

        static Shader FindShader(string a, string b)
        {
            Shader s = Shader.Find(a);
            if (s == null) s = Shader.Find(b);
            if (s == null) s = Shader.Find("Sprites/Default");
            return s;
        }

        public static Material Mat(Color c, bool unlit = false, bool wet = false)
        {
            if (!unlit && Gercek.Var) return Gercek.Duz(c, wet);   // gercekci sahnede ayni isik
            Color32 c32 = c;
            int key = (c32.r << 24) | (c32.g << 16) | (c32.b << 8) | (unlit ? 1 : 0) | (wet ? 2 : 0);
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(Base(unlit));
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", wet ? 0.6f : 0.08f);
            cache[key] = m;
            return m;
        }

        public static GameObject Make(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Color color,
                                      bool keepCollider = false, bool unlit = false)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            // Paketlenmis oyunda motor ayiklamasi kullanilmayan carpistirici siniflarini atabilir; tur acikca anilir ve eksikse eklenir
            if (keepCollider && go.GetComponent<Collider>() == null)
            {
                if (type == PrimitiveType.Cube) go.AddComponent<BoxCollider>();
                else if (type == PrimitiveType.Sphere) go.AddComponent<SphereCollider>();
                else go.AddComponent<CapsuleCollider>();
            }
            if (!keepCollider)
            {
                Collider col = go.GetComponent<Collider>();
                if (col != null) { col.enabled = false; Object.Destroy(col); }
            }
            MeshRenderer r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = Mat(color, unlit);
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        /// <summary>Alt nesnelerle birlikte golge ayari.</summary>
        public static void Shadows(GameObject go, bool cast, bool receive)
        {
            MeshRenderer[] rs = go.GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < rs.Length; i++)
            {
                rs[i].shadowCastingMode = cast ? ShadowCastingMode.On : ShadowCastingMode.Off;
                rs[i].receiveShadows = receive;
            }
        }

        public static void SetLayer(GameObject go, int layer)
        {
            go.layer = layer;
            Transform t = go.transform;
            for (int i = 0; i < t.childCount; i++) SetLayer(t.GetChild(i).gameObject, layer);
        }
    }
}
