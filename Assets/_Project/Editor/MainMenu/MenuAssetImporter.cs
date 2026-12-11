using UnityEditor;

namespace AshenMenu.EditorTools
{
    /// <summary>
    /// Новая картинка, положенная в папку UI/Art, сразу импортируется как Sprite,
    /// поэтому её можно перетаскивать в меню без настройки.
    /// </summary>
    public class MenuAssetImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/UI/Art/") || !assetImporter.importSettingsMissing) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 4096;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;   // без заметных артефактов сжатия
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("/UI/Audio/Music/") || !assetImporter.importSettingsMissing) return;
            var importer = (AudioImporter)assetImporter;
            var settings = importer.defaultSampleSettings;
            settings.loadType = UnityEngine.AudioClipLoadType.Streaming;
            importer.defaultSampleSettings = settings;
        }
    }
}
