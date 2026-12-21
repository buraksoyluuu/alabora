using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Alabora.EditorTools
{
    /// <summary>
    /// Sahne, ayar varligi, malzemeler, URP ve oyuncu ayarlari kodla uretilir; elle baglanti yoktur.
    /// Proje ilk acildiginda kendiliginden calisir. Menu: Alabora.
    /// Komut satiri: -executeMethod Alabora.EditorTools.ProjectSetup.Setup / .BuildIOS
    /// </summary>
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/Scenes/Alabora.unity";
        public const string ConfigPath = "Assets/Resources/GameConfig.asset";
        public const string BundleId = "com.alabora.oyun";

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

        static void SetupPlayer()
        {
            PlayerSettings.companyName = "Alabora";
            PlayerSettings.productName = "ALABORA";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            // Yalnizca yatay
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.accelerometerFrequency = 60;
            PlayerSettings.iOS.targetOSVersionString = "16.0";
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.requiresFullScreen = true;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;

            // Eski Input Manager (kod Input.touches kullanir)
            try
            {
                UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (assets != null && assets.Length > 0)
                {
                    SerializedObject so = new SerializedObject(assets[0]);
                    SerializedProperty p = so.FindProperty("activeInputHandler");
                    if (p != null && p.intValue == 1) { p.intValue = 2; so.ApplyModifiedProperties(); }   // 2 = ikisi de
                }
            }
            catch (Exception e) { Debug.LogWarning("[Alabora] Girdi ayari degistirilemedi: " + e.Message); }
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

        [MenuItem("Alabora/2 - iOS Xcode Projesi Uret (Build/iOS)")]
        public static void BuildIOS()
        {
            if (!File.Exists(ScenePath)) Setup();
            BuildPlayerOptions o = new BuildPlayerOptions();
            o.scenes = new[] { ScenePath };
            o.locationPathName = "Build/iOS";
            o.target = BuildTarget.iOS;
            o.options = BuildOptions.None;
            BuildReport report = BuildPipeline.BuildPlayer(o);
            bool ok = report.summary.result == BuildResult.Succeeded;
            Debug.Log("[Alabora] iOS derleme: " + report.summary.result + ", hata: " + report.summary.totalErrors);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
