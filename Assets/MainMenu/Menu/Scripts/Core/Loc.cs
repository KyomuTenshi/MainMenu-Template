using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MenuKit
{
    public enum Language { Russian, English }

    /// <summary>
    /// UI translation. The Russian string is the key; the English one is looked up by it.
    /// Translations live in Resources/Translations.txt.
    /// </summary>
    public static class Loc
    {
        public static event Action Changed;

        static Dictionary<string, string> ruToEn;
        static Dictionary<string, string> enToRu;

        public static Language Current => (Language)GameSettings.Current.language;

        public static string LanguageName(int index) => index == (int)Language.English ? "English" : "Русский";

        /// <summary>The string in the current language. The key is the Russian text; unknown strings are returned as is.</summary>
        public static string T(string russian)
        {
            if (string.IsNullOrEmpty(russian) || Current == Language.Russian) return russian;
            Build();
            return Lookup(ruToEn, russian) ?? russian;
        }

        /// <summary>Translates text already on screen (in either language) into the current language.</summary>
        public static string Translate(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            Build();
            return Current == Language.Russian ? Lookup(enToRu, text) ?? text : Lookup(ruToEn, text) ?? text;
        }

        public static void NotifyChanged() => Changed?.Invoke();

        static string Lookup(Dictionary<string, string> map, string text)
        {
            if (map.TryGetValue(text, out string v)) return v;
            // Letter-spaced ("T I T L E") and upper-case variants
            if (IsSpaced(text))
            {
                string plain = Unspace(text);
                if (map.TryGetValue(plain, out v)) return Space(v);
            }
            return null;
        }

        static bool IsSpaced(string s)
        {
            if (s.Length < 3) return false;
            for (int i = 1; i < s.Length; i += 2) if (s[i] != ' ') return false;
            return true;
        }

        static string Unspace(string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i += 2)
            {
                sb.Append(s[i]);
                // a wider gap between words ("A   B") is a spaced-out space
            }
            return sb.ToString();
        }

        static string Space(string s) => string.Join(" ", s.ToCharArray());

        static void Build()
        {
            if (ruToEn != null) return;
            ruToEn = new Dictionary<string, string>();
            enToRu = new Dictionary<string, string>();
            var file = Resources.Load<TextAsset>("Translations");
            if (file == null) { Debug.LogWarning("[Menu] Resources/Translations.txt not found"); return; }
            foreach (string line in file.text.Split('\n'))
            {
                if (line.StartsWith("#")) continue;
                string[] cells = line.TrimEnd('\r').Split('\t');
                if (cells.Length < 2) continue;
                string ru = cells[0].Replace("\\n", "\n"), en = cells[1].Replace("\\n", "\n");
                Add(ru, en);
                Add(ru.ToUpperInvariant(), en.ToUpperInvariant());
            }
        }

        static void Add(string ru, string en)
        {
            if (!ruToEn.ContainsKey(ru)) ruToEn[ru] = en;
            if (!enToRu.ContainsKey(en)) enToRu[en] = ru;
        }
    }
}
