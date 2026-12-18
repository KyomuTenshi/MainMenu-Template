using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace MenuKit.EditorTools
{
    /// <summary>
    /// Editor language: English or Русский. The choice is stored per user (EditorPrefs),
    /// by default it follows the language of the system.
    /// Switch it in "Main Menu ▸ Editor language" or at the top of the "What can be changed" window.
    /// </summary>
    public static class EditorLoc
    {
        // Unity menu names are fixed text, so every item carries both languages.
        // Unity menu item names cannot change at runtime, so each one holds both languages.
        public const string MenuRoot = "Main Menu/";
        public const string MenuWindow = MenuRoot + "What can be changed  |  Что можно изменить";
        public const string MenuOpenScene = MenuRoot + "Open main menu scene  |  Открыть сцену главного меню";
        public const string MenuClearData = MenuRoot + "Clear saves and settings  |  Очистить сохранения и настройки";
        public const string MenuLangEnglish = MenuRoot + "Editor language/English";
        public const string MenuLangRussian = MenuRoot + "Editor language/Русский";

        const string PrefKey = "MenuKit.EditorLanguage";

        public static event Action Changed;

        public static bool Russian
        {
            get => EditorPrefs.GetString(PrefKey, DefaultLanguage()) == "ru";
            set
            {
                if (value == Russian) return;
                EditorPrefs.SetString(PrefKey, value ? "ru" : "en");
                Changed?.Invoke();
            }
        }

        static string DefaultLanguage() => Application.systemLanguage == SystemLanguage.Russian ? "ru" : "en";

        /// <summary>The text in the current editor language.</summary>
        public static string T(string english, string russian) => Russian ? russian : english;

        /// <summary>
        /// Titles and hints of the ChangeHere marks are stored in the prefabs in Russian.
        /// In English mode they are translated here; unknown text (your own marks) is shown as is.
        /// </summary>
        public static string Mark(string text)
        {
            if (Russian || string.IsNullOrEmpty(text)) return text;
            return MarkTexts.TryGetValue(Collapse(text), out string english) ? english : text;
        }

        /// <summary>English / Русский switch for editor windows.</summary>
        public static void DrawSwitch()
        {
            int current = Russian ? 1 : 0;
            int picked = GUILayout.Toolbar(current, new[] { "English", "Русский" });
            if (picked != current) Russian = picked == 1;
        }

        static string Collapse(string s) => Regex.Replace(s, @"\s+", " ").Trim();

        static readonly Dictionary<string, string> MarkTexts = Build(new[]
        {
            // Menu.prefab
            "Музыка и звуки", "Music and sounds",
            "Перетащи свой трек в Music. Music Base Volume — его громкость.",
            "Drag your own track into Music. Music Base Volume is its volume.",
            "Куда ведёт «Новая игра»", "Where \"New Game\" leads",
            "New Game Scene — имя сцены с игрой. Сцена должна быть в Build Settings. Show Press Any Button — титульный экран перед меню.",
            "New Game Scene is the name of your game's scene. It must be added to Build Settings. Show Press Any Button turns on the title screen before the menu.",

            // Background.prefab
            "Узор в углу", "Corner ornament",
            "Перетащи картинку в поле Sprite. Чтобы цвета картинки не искажались, поставь Color белым. Не нужен — выключи объект галочкой.",
            "Drag an image into the Sprite field. Set Color to white so the image colors are not tinted. Don't need it? Turn the object off with its checkbox.",
            "Фон меню", "Menu background",

            // Controls Screen.prefab
            "Схема клавиатуры и мыши", "Keyboard and mouse diagram",
            "Картинка со схемой управления твоей игры.", "An image with the control scheme of your game.",
            "Фон экрана «Управление»", "Controls screen background",

            // Game Logo.prefab
            "Картинка логотипа", "Logo image",
            "Название игры", "Game title",
            "Напиши своё название в поле Text.", "Type your title into the Text field.",
            "Подзаголовок", "Subtitle",
            "Напиши свой подзаголовок или выключи объект.", "Type your subtitle, or turn the object off.",

            // Journal.prefab
            "Фон журнала сохранений", "Save journal background",
            "Лист диалога в журнале", "Dialog sheet in the journal",
            "Фон окошка «Перезаписать сохранение?». Перетащи картинку в поле Sprite.",
            "Background of the \"Overwrite the save?\" dialog. Drag an image into the Sprite field.",

            // Loading Screen.prefab
            "Фон загрузки", "Loading screen background",
            "Экран загрузки", "Loading screen",
            "Quotes — фразы во время загрузки. Walk Frames — кадры идущей фигурки.",
            "Quotes are the phrases shown while loading. Walk Frames are the frames of the walking figure.",

            // Main Layer.prefab
            "Кнопки меню", "Menu buttons",
            "Раскрой этот объект. Надпись кнопки — в дочернем Text, описание внизу экрана — поле Description у самой кнопки. Новый текст добавь в Resources/Translations.txt для английского.",
            "Expand this object. The button label is in the child Text; the description at the bottom of the screen is the button's Description field. Add the new text to Resources/Translations.txt for the English version.",

            // Title Screen.prefab
            "Копирайт", "Copyright",
            "Название студии и год.", "Studio name and year.",
        });

        // The same hint is used by several marks, so it is added once.
        // Several marks share this hint, so it is listed once.
        static Dictionary<string, string> Build(string[] pairs)
        {
            var map = new Dictionary<string, string>();
            for (int i = 0; i + 1 < pairs.Length; i += 2) map[Collapse(pairs[i])] = pairs[i + 1];
            const string drag = "Перетащи картинку в поле Sprite. Чтобы цвета картинки не искажались, поставь Color белым.";
            map[Collapse(drag)] = "Drag an image into the Sprite field. Set Color to white so the image colors are not tinted.";
            return map;
        }
    }
}
