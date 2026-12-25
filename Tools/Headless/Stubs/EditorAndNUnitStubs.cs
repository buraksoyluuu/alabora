// UnityEditor ve NUnit taklidi: yalnizca Unity'siz derleme denetimi icin. Oyuna dahil DEGILDIR.
using System;
using UnityEngine;

namespace UnityEditor
{
    [AttributeUsage(AttributeTargets.Method)] public class MenuItem : Attribute { public MenuItem(string path) { } }
    [AttributeUsage(AttributeTargets.Method)] public class InitializeOnLoadMethodAttribute : Attribute { }

    public static class EditorApplication
    {
        public delegate void CallbackFunction();
        public static CallbackFunction delayCall;
        public static bool isPlayingOrWillChangePlaymode { get; }
        public static void Exit(int code) { }
    }

    public class AssetImporter : UnityEngine.Object { public static AssetImporter GetAtPath(string p) { return null; } public void SaveAndReimport() { } }
    public class AssetPostprocessor { public virtual uint GetVersion() { return 0; } public string assetPath { get { return null; } } public AssetImporter assetImporter { get { return null; } } }
    public enum TextureImporterType { Default } public enum TextureImporterNPOTScale { None } public enum TextureImporterCompression { CompressedHQ, Uncompressed }
    public enum TextureImporterFormat { ASTC_4x4, ASTC_5x5, ASTC_6x6, RGBA32 }
    public class TextureImporterPlatformSettings { public string name { get; set; } public bool overridden { get; set; } public int maxTextureSize { get; set; } public TextureImporterFormat format { get; set; } public int compressionQuality { get; set; } }
    public class TextureImporter : AssetImporter
    {
        public bool isReadable { get; set; } public TextureImporterType textureType { get; set; } public bool sRGBTexture { get; set; } public bool alphaIsTransparency { get; set; } public bool mipmapEnabled { get; set; }
        public int maxTextureSize { get; set; } public TextureImporterNPOTScale npotScale { get; set; } public UnityEngine.TextureWrapMode wrapMode { get; set; } public UnityEngine.TextureWrapMode wrapModeU { get; set; } public UnityEngine.TextureWrapMode wrapModeV { get; set; }
        public UnityEngine.FilterMode filterMode { get; set; } public int anisoLevel { get; set; } public TextureImporterCompression textureCompression { get; set; }
        public void SetPlatformTextureSettings(TextureImporterPlatformSettings s) { }
    }
    public static class AssetDatabase
    { public static void ImportAsset(string p) { }
        public static void Refresh() { }
        public static void SaveAssets() { }
        public static T LoadAssetAtPath<T>(string path) where T : UnityEngine.Object { return null; }
        public static UnityEngine.Object[] LoadAllAssetsAtPath(string path) { return null; }
        public static void CreateAsset(UnityEngine.Object asset, string path) { }
    }

    public static class EditorUtility { public static void SetDirty(UnityEngine.Object o) { } }

    public class EditorBuildSettingsScene { public EditorBuildSettingsScene(string path, bool enabled) { } }
    public static class EditorBuildSettings { public static EditorBuildSettingsScene[] scenes { get; set; } }

    public sealed class SerializedProperty { public int intValue { get; set; } public float floatValue { get; set; } }
    public sealed class SerializedObject
    {
        public SerializedObject(UnityEngine.Object o) { }
        public SerializedProperty FindProperty(string name) { return null; }
        public bool ApplyModifiedProperties() { return true; }
    }

    public enum UIOrientation { Portrait, PortraitUpsideDown, LandscapeRight, LandscapeLeft, AutoRotation }
    public enum iOSTargetDevice { iPhoneOnly, iPadOnly, iPhoneAndiPad }

    public static class PlayerSettings
    {
        public static string companyName { get; set; } public static string productName { get; set; }
        public static UIOrientation defaultInterfaceOrientation { get; set; }
        public static bool allowedAutorotateToPortrait { get; set; } public static bool allowedAutorotateToPortraitUpsideDown { get; set; }
        public static bool allowedAutorotateToLandscapeLeft { get; set; } public static bool allowedAutorotateToLandscapeRight { get; set; }
        public static bool stripEngineCode { get; set; }
        public static int accelerometerFrequency { get; set; }
        public static void SetIcons(Build.NamedBuildTarget t, Texture2D[] icons, IconKind k) { }
        public static string bundleVersion { get; set; } public static bool statusBarHidden { get; set; }
        public static void SetScriptingBackend(Build.NamedBuildTarget t, ScriptingImplementation s) { }
        public static class SplashScreen { public static bool show { get; set; } }
        public static class Android
        {
            public static int bundleVersionCode { get; set; } public static AndroidArchitecture targetArchitectures { get; set; }
            public static AndroidSdkVersions minSdkVersion { get; set; } public static AndroidSdkVersions targetSdkVersion { get; set; }
            public static bool useCustomKeystore { get; set; } public static string keystoreName { get; set; } public static string keystorePass { get; set; }
            public static string keyaliasName { get; set; } public static string keyaliasPass { get; set; }
        }
        public static void SetApplicationIdentifier(Build.NamedBuildTarget t, string id) { }
        public static class iOS
        {
            public static string targetOSVersionString { get; set; } public static iOSTargetDevice targetDevice { get; set; }
            public static bool requiresFullScreen { get; set; } public static bool appleEnableAutomaticSigning { get; set; }
            public static string buildNumber { get; set; } public static string appleDeveloperTeamID { get; set; }
        }
    }

    public enum IconKind { Any = -1 }
    public enum ScriptingImplementation { Mono2x, IL2CPP }
    [Flags] public enum AndroidArchitecture : uint { None = 0, ARMv7 = 1, ARM64 = 2, X86_64 = 8 }
    public enum AndroidSdkVersions { AndroidApiLevelAuto = 0, AndroidApiLevel24 = 24 }
    public static class EditorUserBuildSettings { public static bool buildAppBundle { get; set; } }
    public enum BuildTarget { iOS = 9, StandaloneLinux64 = 24, Android = 13 }
    [Flags] public enum BuildOptions { None = 0 }
    public struct BuildPlayerOptions
    {
        public string[] scenes { get; set; } public string locationPathName { get; set; } public BuildTarget target { get; set; } public BuildOptions options { get; set; }
    }
    public static class BuildPipeline { public static Build.Reporting.BuildReport BuildPlayer(BuildPlayerOptions o) { return null; } }
}

namespace UnityEditor.Build
{
    public struct NamedBuildTarget { public static readonly NamedBuildTarget Standalone = new NamedBuildTarget(); public static readonly NamedBuildTarget Unknown = new NamedBuildTarget(); public static readonly NamedBuildTarget iOS = new NamedBuildTarget(); public static readonly NamedBuildTarget Android = new NamedBuildTarget(); }
}

namespace UnityEditor.Build.Reporting
{
    public enum BuildResult { Unknown, Succeeded, Failed, Cancelled }
    public struct BuildSummary { public BuildResult result { get; } public int totalErrors { get; } }
    public sealed class BuildReport : UnityEngine.Object { public BuildSummary summary { get; } }
}

namespace UnityEditor.SceneManagement
{
    public enum NewSceneSetup { EmptyScene, DefaultGameObjects }
    public enum NewSceneMode { Single, Additive }
    public static class EditorSceneManager
    {
        public static UnityEngine.SceneManagement.Scene NewScene(NewSceneSetup s, NewSceneMode m) { return default(UnityEngine.SceneManagement.Scene); }
        public static bool SaveScene(UnityEngine.SceneManagement.Scene s, string path) { return true; }
    }
}

namespace NUnit.Framework
{
    [AttributeUsage(AttributeTargets.Method)] public class ExplicitAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public class TestAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method)] public class TimeoutAttribute : Attribute { public TimeoutAttribute(int ms) { } }
    public class AssertionException : Exception { public AssertionException(string m) : base(m) { } }

    public static class Assert
    {
        static void F(string what, string msg) { throw new AssertionException(what + (msg != null ? " | " + msg : "")); }
        public static void Fail(string msg) { F("Fail", msg); }
        public static void IsTrue(bool c, string msg = null) { if (!c) F("IsTrue", msg); }
        public static void IsFalse(bool c, string msg = null) { if (c) F("IsFalse", msg); }
        public static void AreEqual(int e, int a, string msg = null) { if (e != a) F("beklenen " + e + ", gelen " + a, msg); }
        public static void AreEqual(float e, float a, float delta, string msg = null) { if (Math.Abs(e - a) > delta || float.IsNaN(a)) F("beklenen " + e + " ±" + delta + ", gelen " + a, msg); }
        public static void AreEqual(object e, object a, string msg = null) { if (!Equals(e, a)) F("beklenen " + e + ", gelen " + a, msg); }
        public static void IsNull(object o, string msg = null) { if (o != null) F("null degil", msg); }
        public static void IsNotNull(object o, string msg = null) { if (o == null) F("null", msg); }
        public static void AreNotEqual(object e, object a, string msg = null) { if (Equals(e, a)) F("ayni " + a, msg); }
        public static void Greater(float a, float b, string msg = null) { if (!(a > b)) F(a + " > " + b + " degil", msg); }
        public static void Greater(int a, int b, string msg = null) { if (!(a > b)) F(a + " > " + b + " degil", msg); }
        public static void Less(float a, float b, string msg = null) { if (!(a < b)) F(a + " < " + b + " degil", msg); }
    }
}
