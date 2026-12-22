using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Alabora.EditorTools
{
    /// <summary>
    /// Sahne, ayar varligi, malzemeler, URP ve oyuncu ayarlari kodla uretilir; elle baglanti yoktur.
    /// Proje ilk acildiginda kendiliginden calisir. Menu: Alabora.
    /// Komut satiri: -executeMethod Alabora.EditorTools.ProjectSetup.Setup; derleme icin BuildScript
    /// </summary>
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/Scenes/Alabora.unity";
        public const string ConfigPath = "Assets/Resources/GameConfig.asset";

        [InitializeOnLoadMethod]
        static void AutoSetup()
        {
            if (File.Exists(ScenePath)) return;
            EditorApplication.delayCall += () => { if (!File.Exists(ScenePath) && !EditorApplication.isPlayingOrWillChangePlaymode) Setup(); };
        }

        [MenuItem("Alabora/1 - Projeyi Kur (sahne, ayarlar, varliklar)")]
        public static void Setup()
        {
            foreach (string d in new[] { "Assets/Scenes", "Assets/Resources", "Assets/Resources/Mat", "Assets/Settings" })
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            AssetDatabase.Refresh();

            SetupUrp();
            CreateConfig();
            CreateMaterial("Assets/Resources/Mat/Lit.mat", "Universal Render Pipeline/Lit", "Standard");
            CreateMaterial("Assets/Resources/Mat/Unlit.mat", "Universal Render Pipeline/Unlit", "Unlit/Color");
            CreateScene();
            SetupPlayer();
            AssetDatabase.SaveAssets();
            Debug.Log("[Alabora] Kurulum tamam: " + ScenePath);
        }

        static void CreateConfig()
        {
            if (AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath) != null) return;
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<GameConfig>(), ConfigPath);
        }

        static void CreateMaterial(string path, string shader, string fallback)
        {
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
            Shader s = Shader.Find(shader);
            if (s == null) s = Shader.Find(fallback);
            if (s == null) { Debug.LogWarning("[Alabora] Shader bulunamadi: " + shader); return; }
            AssetDatabase.CreateAsset(new Material(s), path);
        }

        static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("GameRoot").AddComponent<GameRoot>();
            // Sis sahnede acik olmali ki derlemede sis shader varyantlari atilmasin
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Pal.Sky;
            RenderSettings.fogDensity = 0.014f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.48f, 0.55f);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static void SetupPlayer() { BuildScript.Configure(); }

        /// <summary>Golge ve kenar yumusatma: tek kademe, 1024 golge haritasi, 40 m, 4x MSAA.</summary>
        static void TuneUrp(RenderPipelineAsset asset)
        {
            SerializedObject so = new SerializedObject(asset);
            SerializedProperty p = so.FindProperty("m_ShadowDistance"); if (p != null) p.floatValue = 40f;
            p = so.FindProperty("m_ShadowCascadeCount"); if (p != null) p.intValue = 1;
            p = so.FindProperty("m_MainLightShadowmapResolution"); if (p != null) p.intValue = 1024;
            p = so.FindProperty("m_MSAA"); if (p != null) p.intValue = 4;
            so.ApplyModifiedProperties();
        }

        /// <summary>URP varligini uretir ve atar. Paket API'sine derleme bagimliligi olmasin diye yansima kullanilir.</summary>
        static void SetupUrp()
        {
            const string assetPath = "Assets/Settings/URP.asset", rendererPath = "Assets/Settings/URP_Renderer.asset";
            try
            {
                RenderPipelineAsset existing = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(assetPath);
                if (existing == null)
                {
                    Type urpT = Type.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime");
                    Type dataT = Type.GetType("UnityEngine.Rendering.Universal.UniversalRendererData, Unity.RenderPipelines.Universal.Runtime");
                    if (urpT == null || dataT == null) { Debug.LogWarning("[Alabora] URP paketi bulunamadi."); return; }
                    ScriptableObject data = ScriptableObject.CreateInstance(dataT);
                    AssetDatabase.CreateAsset(data, rendererPath);
                    Type reloader = Type.GetType("UnityEngine.Rendering.ResourceReloader, Unity.RenderPipelines.Core.Runtime");
                    if (reloader != null)
                    {
                        MethodInfo m = reloader.GetMethod("ReloadAllNullIn", BindingFlags.Public | BindingFlags.Static);
                        if (m != null) m.Invoke(null, new object[] { data, "Packages/com.unity.render-pipelines.universal" });
                    }
                    MethodInfo create = null;
                    foreach (MethodInfo mi in urpT.GetMethods(BindingFlags.Public | BindingFlags.Static))
                        if (mi.Name == "Create" && mi.GetParameters().Length == 1) { create = mi; break; }
                    if (create == null) { Debug.LogWarning("[Alabora] URP varligi uretilemedi (Create yok)."); return; }
                    existing = create.Invoke(null, new object[] { data }) as RenderPipelineAsset;
                    if (existing == null) return;
                    AssetDatabase.CreateAsset(existing, assetPath);
                    EditorUtility.SetDirty(data);
                }
                TuneUrp(existing);
                GraphicsSettings.defaultRenderPipeline = existing;
                int current = QualitySettings.GetQualityLevel();
                for (int i = 0; i < QualitySettings.names.Length; i++)
                {
                    QualitySettings.SetQualityLevel(i, false);
                    QualitySettings.renderPipeline = existing;
                }
                QualitySettings.SetQualityLevel(current, false);
            }
            catch (Exception e) { Debug.LogWarning("[Alabora] URP kurulumu basarisiz: " + e); }
        }
    }
}
