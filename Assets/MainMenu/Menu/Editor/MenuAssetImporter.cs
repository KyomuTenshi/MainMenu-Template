using UnityEditor;

namespace MenuKit.EditorTools
{
    /// <summary>
    /// A new picture put into the Art folder is imported as a Sprite right away,
    /// so it can be dragged into the menu without any setup.
    /// </summary>
    public class MenuAssetImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/MainMenu/Art/") || !assetImporter.importSettingsMissing) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 4096;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;   // no visible compression artifacts
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("/MainMenu/Audio/") || !System.IO.Path.GetFileName(assetPath).StartsWith("Music", System.StringComparison.OrdinalIgnoreCase) || !assetImporter.importSettingsMissing) return;   // Music*.wav/.mp3/.ogg: streaming
            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;
            settings.loadType = UnityEngine.AudioClipLoadType.Streaming;
            importer.defaultSampleSettings = settings;
        }
    }
}
