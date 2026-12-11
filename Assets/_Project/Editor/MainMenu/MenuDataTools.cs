using UnityEditor;
using UnityEngine;

namespace AshenMenu.EditorTools
{
    /// <summary>
    /// Пункт «Меню ▸ Очистить сохранения и настройки».
    /// Сохранения и настройки лежат не в проекте, а в профиле пользователя
    /// (Application Support/&lt;Company&gt;/&lt;Product&gt;), поэтому они переживают пересоздание проекта.
    /// </summary>
    static class MenuDataTools
    {
        const string Prefix = "ashen.settings.";
        static readonly string[] SettingKeys =
        {
            "brightness", "resolution", "fullscreen", "quality", "vsync", "master", "music", "effects",
            "sensitivity", "invertY", "shadows", "aa", "renderScale", "textures", "fps", "grass", "language",
        };

        [UnityEditor.MenuItem("Меню/Очистить сохранения и настройки", priority = 40)]
        static void ClearAll()
        {
            if (!EditorUtility.DisplayDialog("Очистить сохранения и настройки",
                    "Будут удалены все три файла сохранений и настройки меню (графика, звук, язык) для этого проекта.\n\nОтменить это нельзя.",
                    "Удалить", "Отмена")) return;

            SaveSystem.DeleteAll();
            foreach (string key in SettingKeys) PlayerPrefs.DeleteKey(Prefix + key);
            PlayerPrefs.DeleteKey("ashen.lastDifficulty");
            PlayerPrefs.Save();
            Debug.Log("[Меню] Сохранения и настройки удалены. Папка сохранений: " + Application.persistentDataPath + "/Saves");
        }
    }
}
