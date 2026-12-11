using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AshenMenu
{
    public enum Language { Russian, English }

    /// <summary>
    /// Перевод интерфейса. Русская строка служит ключом, по ней ищется английская.
    /// Сами переводы лежат в Resources/Translations.txt.
    /// </summary>
    public static class Loc
    {
        public static event Action Changed;

        static Dictionary<string, string> ruToEn;
        static Dictionary<string, string> enToRu;

        public static Language Current => (Language)GameSettings.Current.language;

        public static string LanguageName(int index) => index == (int)Language.English ? "English" : "Русский";

        /// <summary>Строка на текущем языке. Ключ — русский текст; неизвестная строка возвращается как есть.</summary>
        public static string T(string russian)
        {
            if (string.IsNullOrEmpty(russian) || Current == Language.Russian) return russian;
            Build();
            return Lookup(ruToEn, russian) ?? russian;
        }

        /// <summary>Перевод уже показанного текста (на любом из языков) на текущий язык.</summary>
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
            // Надписи с разрядкой («К О Н Е Ц») и заглавные варианты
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
                // двойной пробел между словами («A   B») — это пробел-буква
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
