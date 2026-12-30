using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if UNITY_IOS
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
#endif

namespace Alabora.EditorTools
{
    /// <summary>
    /// Oyuncu ayarlari ve iOS/Android derlemeleri. Minik Fabrika'daki derleme hattiyla ayni duzen:
    /// GameCI -buildMethod Alabora.EditorTools.BuildScript.BuildFromCommandLine
    /// </summary>
    public static class BuildScript
    {
        public const string ProductName = "ALABORA";
        public const string Company = "Burak Soylu";
        public const string Version = "0.9.11";

        public static string BundleId { get { return Env("AL_BUNDLE_ID", "app.alabora.game"); } }
        public static string AndroidPackage { get { return Env("AL_ANDROID_PACKAGE", "com.kilimgames.alabora"); } }

        static string Env(string key, string fallback)
        {
            string v = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrEmpty(v)) return v;
            const string f = "ProjectSettings/al_ids.txt";   // CI degiskenleri konteynere buradan gecer
            if (File.Exists(f))
                foreach (string line in File.ReadAllLines(f))
                {
                    int i = line.IndexOf('=');
                    if (i > 0 && line.Substring(0, i).Trim() == key && line.Substring(i + 1).Trim().Length > 0) return line.Substring(i + 1).Trim();
                }
            return fallback;
        }

        [MenuItem("Alabora/Proje ayarlarini uygula")]
        public static void Configure()
        {
            PlayerSettings.companyName = Company;
            PlayerSettings.productName = ProductName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AndroidPackage);
            string version = Environment.GetEnvironmentVariable("AL_VERSION");
            PlayerSettings.bundleVersion = string.IsNullOrEmpty(version) ? Version : version;
            int build;
            if (!int.TryParse(Environment.GetEnvironmentVariable("AL_BUILD"), out build)) build = 1;
            PlayerSettings.Android.bundleVersionCode = build;
            PlayerSettings.iOS.buildNumber = build.ToString();
            PlayerSettings.SplashScreen.show = false;
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/icon_1024.png");
            if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            else Debug.LogError("[Alabora] Simge bulunamadi: Apple simgesiz surumu reddeder");

            // Yalnizca yatay; dikey yon yok
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.statusBarHidden = true;
            PlayerSettings.accelerometerFrequency = 60;
            PlayerSettings.stripEngineCode = false;   // nesneler kodla uretiliyor: ayiklayici hangi motor siniflarinin gerektigini goremiyor

            PlayerSettings.iOS.targetOSVersionString = "16.0";
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;   // ilk surumde iPad testi/ekran goruntusu gerekmesin
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            string team = Environment.GetEnvironmentVariable("APPLE_TEAM_ID");
            if (!string.IsNullOrEmpty(team)) PlayerSettings.iOS.appleDeveloperTeamID = team;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);   // paket denemesi telefonla ayni ayiklamadan gecsin
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;   // Play: hedef API >= 36

            // Kod Input.touches / Input.acceleration kullanir: "ikisi de"
            try
            {
                UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (assets != null && assets.Length > 0)
                {
                    SerializedObject so = new SerializedObject(assets[0]);
                    SerializedProperty p = so.FindProperty("activeInputHandler");
                    if (p != null && p.intValue == 1) { p.intValue = 2; so.ApplyModifiedProperties(); }
                }
            }
            catch (Exception e) { Debug.LogWarning("[Alabora] Girdi ayari degistirilemedi: " + e.Message); }
            ReklamKimligi(); BildirimAyari();
            AssetDatabase.SaveAssets();
        }

        const System.Reflection.BindingFlags Hepsi = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
        static Type Tur(string ad) { foreach (System.Reflection.Assembly a in AppDomain.CurrentDomain.GetAssemblies()) { Type t = a.GetType(ad); if (t != null) return t; } return null; }
        /// <summary>AdMob uygulama kimlikleri Resources/reklam.json'dan eklentinin ayar dosyasina. 1.0'a kadar Google'in deneme kimlikleri.</summary>
        static void ReklamKimligi()
        {
            string json = File.ReadAllText("Assets/Resources/reklam.json"); Func<string, string> al = k => System.Text.RegularExpressions.Regex.Match(json, "\"" + k + "\"\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
            Type t = Tur("GoogleMobileAds.Editor.GoogleMobileAdsSettings"); System.Reflection.MethodInfo m = t == null ? null : t.GetMethod("LoadInstance", Hepsi); object o = m == null ? null : m.Invoke(null, null); if (o == null) { Debug.LogWarning("[Alabora] reklam paketi yok: kimlik yazilmadi"); return; }
            t.GetProperty("GoogleMobileAdsAndroidAppId").SetValue(o, al("android_app")); t.GetProperty("GoogleMobileAdsIOSAppId").SetValue(o, al("ios_app")); EditorUtility.SetDirty((UnityEngine.Object)o); Debug.Log("[Alabora] AdMob kimlikleri yazildi");
        }
        /// <summary>Bildirim izni acilista istenmez, oyun 3. bolumden sonra kendi sorar. Android durum cubugu simgesi beyaz gemi.</summary>
        static void BildirimAyari()
        {
            const System.Reflection.BindingFlags st = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static; Type ios = Tur("Unity.Notifications.NotificationSettings+iOSSettings"); if (ios == null) { Debug.LogWarning("[Alabora] bildirim paketi yok"); return; }
            foreach (string k in new[] { "RequestAuthorizationOnAppLaunch", "AddRemoteNotificationCapability" }) { System.Reflection.PropertyInfo q = ios.GetProperty(k, st); if (q != null) q.SetValue(null, false); }
            try
            {
                const string yol = "Assets/Art/bildirim.png"; AssetDatabase.ImportAsset(yol); TextureImporter t = AssetImporter.GetAtPath(yol) as TextureImporter; if (t != null) { t.isReadable = true; t.alphaIsTransparency = true; t.mipmapEnabled = false; t.textureCompression = TextureImporterCompression.Uncompressed; t.SaveAndReimport(); }
                Type an = Tur("Unity.Notifications.NotificationSettings+AndroidSettings"); System.Reflection.MethodInfo ekle = null; foreach (System.Reflection.MethodInfo m in an.GetMethods(st)) if (m.Name == "AddDrawableResource" && m.GetParameters().Length == 3 && m.GetParameters()[1].ParameterType == typeof(Texture2D)) ekle = m;
                System.Reflection.MethodInfo sil = an.GetMethod("RemoveDrawableResource", new[] { typeof(string) }); if (sil != null) sil.Invoke(null, new object[] { "al_small" }); if (ekle != null) ekle.Invoke(null, new object[] { "al_small", AssetDatabase.LoadAssetAtPath<Texture2D>(yol), Enum.Parse(ekle.GetParameters()[2].ParameterType, "Small") });
            }
            catch (Exception e) { Debug.LogWarning("[Alabora] bildirim simgesi: " + e.Message); }
        }

        [MenuItem("Alabora/2 - iOS Xcode projesi uret (build/iOS)")]
        public static void BuildIOS() { Build(BuildTarget.iOS, "build/iOS/Alabora"); }

        [MenuItem("Alabora/3 - Android APK uret (build/Android)")]
        public static void BuildAndroidApk() { EditorUserBuildSettings.buildAppBundle = false; Build(BuildTarget.Android, "build/Android/Alabora.apk"); }

        /// <summary>GameCI (unity-builder) bu metodu cagirir.</summary>
        public static void BuildFromCommandLine()
        {
            string target = Arg("-buildTarget") ?? Arg("-customBuildTarget") ?? "Android";
            string output = Arg("-customBuildPath");
            if (target.Equals("iOS", StringComparison.OrdinalIgnoreCase)) { Build(BuildTarget.iOS, output ?? "build/iOS/Alabora"); return; }

            if (target.Equals("StandaloneLinux64", StringComparison.OrdinalIgnoreCase)) { Build(BuildTarget.StandaloneLinux64, output ?? "build/StandaloneLinux64/Alabora"); return; }

            bool aab = (Arg("-androidExportType") ?? "").Equals("androidAppBundle", StringComparison.OrdinalIgnoreCase);
            EditorUserBuildSettings.buildAppBundle = aab;
            string ks = Arg("-androidKeystoreName");
            if (!string.IsNullOrEmpty(ks) && File.Exists(ks))
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = Path.GetFullPath(ks);
                PlayerSettings.Android.keystorePass = Arg("-androidKeystorePass");
                PlayerSettings.Android.keyaliasName = Arg("-androidKeyaliasName");
                PlayerSettings.Android.keyaliasPass = Arg("-androidKeyaliasPass");
            }
            else if (aab) throw new Exception("AAB icin imza anahtari gerekli (ANDROID_SIGNING secret'i)");
            Build(BuildTarget.Android, output ?? (aab ? "build/Android/Alabora.aab" : "build/Android/Alabora.apk"));
        }

        static string Arg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        static void Build(BuildTarget target, string path)
        {
            ProjectSetup.Setup();   // sahne, ayar varligi, malzemeler, URP, oyuncu ayarlari
            int vcode;
            if (int.TryParse(Arg("-androidVersionCode"), out vcode) && vcode > 0) PlayerSettings.Android.bundleVersionCode = vcode;
            // Test APK'si emulatorde de calissin
            if (target == BuildTarget.Android && !EditorUserBuildSettings.buildAppBundle)
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            BuildPlayerOptions o = new BuildPlayerOptions();
            o.scenes = new[] { ProjectSetup.ScenePath };
            o.locationPathName = path;
            o.target = target;
            o.options = BuildOptions.None;
            BuildReport report = BuildPipeline.BuildPlayer(o);
            bool ok = report.summary.result == BuildResult.Succeeded;
            Debug.Log("[Alabora] Derleme " + target + ": " + report.summary.result + ", hata: " + report.summary.totalErrors + " -> " + path);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

#if UNITY_IOS
        [PostProcessBuild(100)]
        public static void OnPostprocess(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string plistPath = Path.Combine(path, "Info.plist");
            PlistDocument plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);   // TestFlight sifreleme sorusu cikmasin
            foreach (string k in new[] { "GOOGLE_ANALYTICS_ADID_COLLECTION_ENABLED", "GOOGLE_ANALYTICS_IDFV_COLLECTION_ENABLED", "GOOGLE_ANALYTICS_DEFAULT_ALLOW_AD_PERSONALIZATION_SIGNALS" }) plist.root.SetBoolean(k, false);
            PlistElementArray diller = plist.root.CreateArray("CFBundleLocalizations"); diller.AddString("en"); diller.AddString("tr");   // App Store dil listesinde Turkce de gorunsun
            plist.WriteToFile(plistPath);
        }
#endif
    }
}
