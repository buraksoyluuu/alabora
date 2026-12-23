using UnityEditor;
using UnityEngine;

namespace Alabora.EditorTools
{
    /// <summary>Resources/Gercek dokularinin ice alma ayarlari: hepsi dogrusal, mobilde ASTC, isik haritasi daha az sikistirilir.</summary>
    public class GercekDokular : AssetPostprocessor
    {
        public override uint GetVersion() { return 3; }

        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("Resources/Gercek/")) return;
            TextureImporter t = (TextureImporter)assetImporter;
            string ad = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            bool tekrar = ad == "desen" || ad == "dalga" || ad == "kopuk", isik = ad.EndsWith("_isik"), pano = ad == "ortam" || ad == "gok" || ad == "ada_ortam" || ad == "ada_gok";
            t.textureType = TextureImporterType.Default; t.sRGBTexture = false; t.alphaIsTransparency = false;
            t.mipmapEnabled = true; t.maxTextureSize = 4096; t.npotScale = TextureImporterNPOTScale.None;
            t.wrapMode = tekrar ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            if (pano) { t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp; }
            t.filterMode = FilterMode.Trilinear; t.anisoLevel = ad.StartsWith("guverte") || ad.StartsWith("ada_guverte") || ad == "ada_kiyi_renk" || ad == "desen" ? 8 : (ad.StartsWith("sabit") || ad.StartsWith("ada_sabit") ? 4 : 1);
            t.textureCompression = TextureImporterCompression.CompressedHQ;
            TextureImporterFormat f = isik || pano || ad == "desen" || ad == "dalga" ? TextureImporterFormat.ASTC_4x4 : (ad == "sabit_renk" || ad == "ada_sabit_renk" ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_5x5);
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
