using System;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MenuKit
{
    public enum Difficulty { Easy, Normal, Hard }

    /// <summary>Gameplay tuning per difficulty. Read these from gameplay code (damage, enemy health, etc.).</summary>
    public static class DifficultyRules
    {
        public static float DamageTakenMultiplier(Difficulty d) => d switch { Difficulty.Easy => 0.6f, Difficulty.Hard => 1.5f, _ => 1f };
        public static float EnemyHealthMultiplier(Difficulty d) => d switch { Difficulty.Easy => 0.75f, Difficulty.Hard => 1.35f, _ => 1f };
        public static float HealingMultiplier(Difficulty d) => d switch { Difficulty.Easy => 1.4f, Difficulty.Hard => 0.8f, _ => 1f };

        public static string Label(Difficulty d) => Loc.T(d switch
        {
            Difficulty.Easy => "Лёгкая",
            Difficulty.Hard => "Сложная",
            _ => "Обычная",
        });

        public static string Describe(Difficulty d) => Loc.T(d switch
        {
            Difficulty.Easy => "Враги слабее, а вы получаете меньше урона.",
            Difficulty.Hard => "Враги крепче, а каждая рана глубже.",
            _ => "Обычная сложность по умолчанию.",
        });
    }

    /// <summary>One save file. Stored as JSON in persistentDataPath/Saves/slot_0N.json.</summary>
    [Serializable]
    public class SaveRecord
    {
        public int version = 2;
        public int slot;
        [Tooltip("Slot title. Empty = \"Save N\". / Название слота. Пусто = «Сохранение N».")]
        public string title = "";
        [Tooltip("Short progress text shown at the top right of the slot, e.g. \"Level 3\", \"Chapter 2\", \"45%\". / Короткий прогресс справа сверху.")]
        public string progress = "";
        [Tooltip("Any extra line shown in the third row, e.g. a location. / Любая строка в третьей строке, например локация.")]
        public string details = "";
        public string scene = "MainMenu";
        public float playSeconds;
        public long savedAtTicks;
        public Difficulty difficulty = Difficulty.Normal;

        public string SavedAtText => savedAtTicks <= 0 ? "—"
            : new DateTime(savedAtTicks).ToString(Loc.Current == Language.English ? "MM/dd/yyyy  HH:mm:ss" : "dd.MM.yyyy  HH:mm:ss", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Three save slots on disk plus the record of the session that is being played.
    /// New Game: <see cref="BeginNew"/> → play → <see cref="SaveTo"/>.
    /// Load Game: <see cref="BeginLoaded"/> → play → <see cref="SaveTo"/>.
    /// </summary>
    public static class SaveSystem
    {
        public const int SlotCount = 3;
        const string LastDifficultyKey = "menukit.lastDifficulty";

        /// <summary>The record of the game currently being played (null in the main menu before a game starts).</summary>
        public static SaveRecord Current { get; private set; }
        /// <summary>True when the current game came from Load Game rather than New Game.</summary>
        public static bool ContinuedSession { get; private set; }

        public static Difficulty CurrentDifficulty => Current != null ? Current.difficulty : LastDifficulty;

        public static Difficulty LastDifficulty
        {
            get => (Difficulty)Mathf.Clamp(PlayerPrefs.GetInt(LastDifficultyKey, (int)Difficulty.Normal), 0, 2);
            set { PlayerPrefs.SetInt(LastDifficultyKey, (int)value); PlayerPrefs.Save(); }
        }

        static string Folder => Path.Combine(Application.persistentDataPath, "Saves");
        static string PathFor(int slot) => Path.Combine(Folder, $"slot_{slot + 1:00}.json");

        public static SaveRecord Read(int slot)
        {
            if (slot < 0 || slot >= SlotCount) return null;
            string path = PathFor(slot);
            if (!File.Exists(path)) return null;
            try
            {
                var r = JsonUtility.FromJson<SaveRecord>(File.ReadAllText(path));
                if (r != null) r.slot = slot;
                return r;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[MenuKit] Save slot {slot + 1} could not be read: {e.Message}");
                return null;
            }
        }

        public static bool HasAnySave()
        {
            for (int i = 0; i < SlotCount; i++) if (Read(i) != null) return true;   // a corrupted file does not count
            return false;
        }

        public static void Write(SaveRecord record)
        {
            Directory.CreateDirectory(Folder);
            record.savedAtTicks = DateTime.Now.Ticks;
            string path = PathFor(record.slot);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(record, true));   // write to a temp file first so a crash never corrupts a slot
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        public static void Delete(int slot)
        {
            string path = PathFor(slot);
            if (File.Exists(path)) File.Delete(path);
        }

        public static void DeleteAll()
        {
            for (int i = 0; i < SlotCount; i++) Delete(i);
        }

        /// <summary>Starts a new game in <paramref name="slot"/> and writes its first record immediately.</summary>
        public static SaveRecord BeginNew(int slot, Difficulty difficulty, string scene)
        {
            Current = new SaveRecord { slot = slot, difficulty = difficulty, scene = scene };
            SlotChosen = true;
            ContinuedSession = false;
            LastDifficulty = difficulty;
            Write(Current);
            return Current;
        }

        /// <summary>Makes the record in <paramref name="slot"/> the current game. Returns null if the slot is empty.</summary>
        public static SaveRecord BeginLoaded(int slot)
        {
            var r = Read(slot);
            if (r == null) return null;
            Current = r;
            SlotChosen = true;
            ContinuedSession = true;
            return r;
        }

        /// <summary>Accumulates play time for the current game (call every frame from gameplay).</summary>
        public static void Tick(float deltaSeconds)
        {
            if (Current != null) Current.playSeconds += deltaSeconds;
        }

        /// <summary>Writes the current game into <paramref name="slot"/> (a save point / "record in the journal").</summary>
        /// <summary>The game fills the record (progress, scene...) right before it is written.</summary>
        public static Action BeforeWrite;

        /// <summary>True when the slot of the current game was chosen by the player (New Game / Load Game) or saved to explicitly.</summary>
        public static bool SlotChosen { get; private set; }

        /// <summary>For a game started without the menu (a scene opened directly): takes the first empty slot, or the oldest one if all are full.</summary>
        public static int AssignFreeSlot()
        {
            if (Current == null) Current = new SaveRecord { difficulty = LastDifficulty };
            int pick = 0; long oldest = long.MaxValue;
            for (int i = 0; i < SlotCount; i++)
            {
                var r = Read(i);
                if (r == null) { pick = i; break; }
                if (r.savedAtTicks < oldest) { oldest = r.savedAtTicks; pick = i; }
            }
            Current.slot = pick;
            SlotChosen = true;
            return pick;
        }

        public static void SaveTo(int slot)
        {
            if (Current == null) Current = new SaveRecord { difficulty = LastDifficulty };
            Current.slot = slot;
            SlotChosen = true;
            BeforeWrite?.Invoke();
            Current.scene = SceneManager.GetActiveScene().name;   // Load Game returns to the scene where the game was saved
            Write(Current);
        }

        /// <summary>Used by scenes opened directly in the editor so they still have a game to save.</summary>
        public static void EnsureSession(string scene)
        {
            if (Current == null) { Current = new SaveRecord { scene = scene, difficulty = LastDifficulty }; SlotChosen = false; }
        }

        public static string FormatTime(float seconds)
        {
            var t = TimeSpan.FromSeconds(seconds);
            return $"{(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}";
        }
    }
}
