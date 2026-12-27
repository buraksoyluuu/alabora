using UnityEditor;
using UnityEngine;

namespace Alabora.EditorTools
{
    /// <summary>Resources/Gercek dokularinin ice alma ayarlari: hepsi dogrusal, mobilde ASTC, isik haritasi daha az sikistirilir.</summary>
    public class GercekDokular : AssetPostprocessor
    {
        public override uint GetVersion() { return 4; }

        /// <summary>Arayuz: celik ve damla haritalari dogrusal ve doseli, fotograflar sRGB.</summary>
        void Arayuz()
        {
            TextureImporter t = (TextureImporter)assetImporter; string ad = System.IO.Path.GetFileNameWithoutExtension(assetPath); bool harita = ad == "celik" || ad == "damla";
            t.textureType = TextureImporterType.Default; t.sRGBTexture = !harita; t.alphaIsTransparency = !harita; t.mipmapEnabled = true; t.npotScale = TextureImporterNPOTScale.None; t.maxTextureSize = 1024;
            t.wrapMode = harita ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; t.filterMode = FilterMode.Trilinear; t.anisoLevel = 1; t.textureCompression = TextureImporterCompression.CompressedHQ;
            foreach (string p in new[] { "Standalone", "iPhone", "Android" })
            {
                TextureImporterPlatformSettings s = new TextureImporterPlatformSettings(); s.name = p; s.overridden = true; s.maxTextureSize = 1024; s.compressionQuality = 50;
                s.format = p == "Standalone" ? TextureImporterFormat.RGBA32 : (harita || ad == "ikon" ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_5x5); t.SetPlatformTextureSettings(s);
            }
        }

        void OnPreprocessTexture()
        {
            if (assetPath.Contains("Resources/Arayuz/")) { Arayuz(); return; }
            if (!assetPath.Contains("Resources/Gercek/")) return;
            TextureImporter t = (TextureImporter)assetImporter;
            string ad = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            bool tekrar = ad.StartsWith("desen") || ad == "dalga" || ad == "kopuk" || ad == "su_huzme" || ad == "su_sis" || ad == "ip" || ad == "isin", isik = ad.EndsWith("_isik"), pano = ad == "ortam" || ad == "gok" || ad == "ada_ortam" || ad == "ada_gok" || ad == "buz_ortam" || ad == "buz_gok";
            t.textureType = TextureImporterType.Default; t.sRGBTexture = false; t.alphaIsTransparency = false;
            t.mipmapEnabled = true; t.maxTextureSize = 4096; t.npotScale = TextureImporterNPOTScale.None;
            t.wrapMode = tekrar ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            if (pano) { t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp; }
            t.filterMode = FilterMode.Trilinear; t.anisoLevel = ad.StartsWith("guverte") || ad.StartsWith("ada_guverte") || ad.StartsWith("buz_guverte") || ad == "buz_kiyi_renk" || ad == "ada_kiyi_renk" || ad == "desen" ? 8 : (ad.StartsWith("sabit") || ad.StartsWith("ada_sabit") || ad.StartsWith("buz_sabit") ? 4 : 1);
            t.textureCompression = TextureImporterCompression.CompressedHQ;
            TextureImporterFormat f = isik || pano || ad == "desen" || ad == "dalga" ? TextureImporterFormat.ASTC_4x4 : (ad == "sabit_renk" || ad == "ada_sabit_renk" || ad == "buz_sabit_renk" ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_5x5);
            // Masaustu yalniz test icindir: yazilimla cizen sunucuda sikistirilmis doku cok yavas
            TextureImporterPlatformSettings m = new TextureImporterPlatformSettings();
            m.name = "Standalone"; m.overridden = true; m.maxTextureSize = 2048; m.format = TextureImporterFormat.RGBA32; t.SetPlatformTextureSettings(m);
            foreach (string p in new[] { "iPhone", "Android" })
            {
                TextureImporterPlatformSettings s = new TextureImporterPlatformSettings();
                s.name = p; s.overridden = true; s.maxTextureSize = 4096; s.format = f; s.compressionQuality = 50;
                t.SetPlatformTextureSettings(s);
            }
        }
    }
}
