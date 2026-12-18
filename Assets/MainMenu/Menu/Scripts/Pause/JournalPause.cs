using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MenuKit
{
    /// <summary>
    /// Journal-style pause menu for a game scene. Put the <c>Pause</c> prefab (Prefabs/Pause) into your scene (together with an EventSystem).
    /// Esc / Start opens the journal: Continue, Save, Settings, Main Menu, Quit. While it is open Time.timeScale is 0.
    /// Save writes into the file that was chosen in New Game / Load Game (see <see cref="SaveSystem"/>).
    /// </summary>
    public class JournalPause : MonoBehaviour
    {
        public static bool Paused { get; private set; }
        /// <summary>Raised when the journal opens / closes (stop your own input, music, etc.).</summary>
        public static event Action Opened, Closed;
        /// <summary>Return true to forbid opening the pause right now (for example a dialog already used Esc).</summary>
        public static Func<bool> Blocked;

        [Tooltip("The book prefab (Prefabs/Pause/Pause Book). / Префаб книги паузы.")]
        public PauseJournalView journalPrefab;
        [Tooltip("Scene loaded by \"Main Menu\". It must be in Build Settings. / Сцена для пункта «Главное меню», она должна быть в Build Settings.")]
        public string mainMenuScene = "MainMenu";
        [Tooltip("Adds a Volume that applies the brightness setting. The camera needs Post Processing. / Добавляет Volume для настройки яркости.")]
        public bool applyBrightness = true;
        [Tooltip("Add play time to the save file while the game runs. / Считать время игры для файла сохранения.")]
        public bool trackPlayTime = true;
        [Tooltip("Scripts that are switched off while the pause is open (your player controls, enemies, etc.). / Скрипты, которые выключаются на паузе.")]
        public Behaviour[] disableWhilePaused;

        readonly List<Behaviour> frozen = new List<Behaviour>();
        PauseJournalView view;
        BrightnessController brightness;
        CursorLockMode lockBefore;
        bool visibleBefore;
        int closedFrame = -1;

        void OnDestroy()
        {
            if (!Paused) return;
            Paused = false;
            Time.timeScale = 1f;
        }

        void Update()
        {
            if (applyBrightness && brightness == null) SpawnBrightness();
            if (trackPlayTime && !Paused) SaveSystem.Tick(Time.unscaledDeltaTime);
            if (Paused && view != null) view.Tick();
        }

        void LateUpdate()
        {
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            bool pressed = (k != null && k.escapeKey.wasPressedThisFrame) || (g != null && g.startButton.wasPressedThisFrame);
            if (!pressed) return;
            if (Paused) { if (view == null) Close(true); return; }   // inside the journal Esc is handled by the journal
            if (closedFrame == Time.frameCount) return;              // Esc has just closed the pause
            if (Blocked != null && Blocked()) return;
            Open();
        }

        public void Open()
        {
            if (Paused || journalPrefab == null) return;
            Paused = true;
            lockBefore = Cursor.lockState;
            visibleBefore = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;

            frozen.Clear();
            if (disableWhilePaused != null)
                foreach (Behaviour b in disableWhilePaused)
                    if (b != null && b.enabled) { b.enabled = false; frozen.Add(b); }

            EnsureEventSystem();
            if (view == null)
            {
                view = Instantiate(journalPrefab, transform, false);
                view.name = "Pause Journal";
                view.onResume = () => Close(true);
                view.onSave = Save;
                view.onSettings = () => { MenuAudio.Play(Sfx.PageTurn); view.OpenSettings(); };
                view.onMenu = ToMainMenu;
                view.onQuit = Quit;
            }
            MenuAudio.Play(Sfx.PageTurn);
            view.SetInfo(Loc.T("Прогресс записывается в текущий файл сохранения.\nЗагрузить его можно в главном меню."));
            view.Open();
            Opened?.Invoke();
        }

        public void Close(bool restoreCursor)
        {
            closedFrame = Time.frameCount;
            if (view != null) view.Close();
            foreach (Behaviour b in frozen) if (b != null) b.enabled = true;
            frozen.Clear();
            bool wasPaused = Paused;
            Paused = false;
            Time.timeScale = 1f;
            if (restoreCursor)
            {
                Cursor.lockState = lockBefore;
                Cursor.visible = visibleBefore;
            }
            if (wasPaused) Closed?.Invoke();
        }

        void Save()
        {
            try
            {
                SaveSystem.EnsureSession(SceneManager.GetActiveScene().name);
                if (!SaveSystem.SlotChosen) SaveSystem.AssignFreeSlot();
                int slot = Mathf.Clamp(SaveSystem.Current.slot, 0, SaveSystem.SlotCount - 1);
                SaveSystem.SaveTo(slot);
                MenuAudio.Play(Sfx.Stamp);
                view.SetInfo(string.Format(Loc.T("Сохранено в файл {0}."), slot + 1));
            }
            catch (Exception e)
            {
                Debug.LogError("[JournalPause] Save failed: " + e.Message);
                MenuAudio.Play(Sfx.Back);
                view.SetInfo(Loc.T("Не удалось сохранить игру."));
            }
        }

        void ToMainMenu()
        {
            Close(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(mainMenuScene);
        }

        void Quit()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void SpawnBrightness()
        {
            var go = new GameObject("Brightness (settings)");
            go.SetActive(false);                       // BrightnessController needs its Volume before Awake
            go.transform.SetParent(transform, false);
            go.AddComponent<UnityEngine.Rendering.Volume>();
            brightness = go.AddComponent<BrightnessController>();
            brightness.disableTonemapping = false;
            go.SetActive(true);
        }

        // The mouse works through an EventSystem. Add one if the scene has none.
        void EnsureEventSystem()
        {
            if (UnityEngine.EventSystems.EventSystem.current != null) return;
            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;
            var go = new GameObject("EventSystem (pause)");
            go.transform.SetParent(transform, false);
            go.AddComponent<UnityEngine.EventSystems.EventSystem>();
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }
    }
}
