using UnityEditor;
using UnityEngine;

namespace MenuKit.EditorTools
{
    /// <summary>
    /// Menu item "Main Menu ▸ Clear saves and settings".
    /// Saves and settings live in the user profile, not in the project
    /// (Application Support/&lt;Company&gt;/&lt;Product&gt;), so they survive recreating the project.
    /// </summary>
    static class MenuDataTools
    {
        const string Prefix = "menukit.settings.";
        static readonly string[] SettingKeys =
        {
            "brightness", "resolution", "fullscreen", "quality", "vsync", "master", "music", "effects",
            "sensitivity", "invertY", "shadows", "aa", "renderScale", "textures", "fps", "grass", "language",
        };

        [UnityEditor.MenuItem(EditorLoc.MenuClearData, priority = 40)]
        static void ClearAll()
        {
            if (!EditorUtility.DisplayDialog(
                    EditorLoc.T("Clear saves and settings", "Очистить сохранения и настройки"),
                    EditorLoc.T(
                        "All three save files and the menu settings (graphics, sound, language) for this project will be deleted.\n\nThis cannot be undone.",
                        "Будут удалены все три файла сохранений и настройки меню (графика, звук, язык) для этого проекта.\n\nОтменить это нельзя."),
                    EditorLoc.T("Delete", "Удалить"), EditorLoc.T("Cancel", "Отмена"))) return;

            SaveSystem.DeleteAll();
            foreach (string key in SettingKeys) PlayerPrefs.DeleteKey(Prefix + key);
            PlayerPrefs.DeleteKey("menukit.lastDifficulty");
            PlayerPrefs.Save();
            Debug.Log(EditorLoc.T("[Menu] Saves and settings deleted. Saves folder: ", "[Menu] Сохранения и настройки удалены. Папка сохранений: ")
                      + Application.persistentDataPath + "/Saves");
        }
    }
}
