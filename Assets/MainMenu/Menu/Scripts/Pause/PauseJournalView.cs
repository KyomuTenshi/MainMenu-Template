using System;
using UnityEngine;
using UnityEngine.UI;

namespace MenuKit
{
    /// <summary>
    /// Journal-style pause page: continue, save, settings (volume, brightness, screen mode, language), main menu, quit.
    /// The layout is the prefab Prefabs/Pause/Pause Book. <see cref="JournalPause"/> opens it and feeds it input through Tick().
    /// </summary>
    public sealed class PauseJournalView : MonoBehaviour
    {
        public JournalPage journal;
        public MenuList list;
        public Text info;
        public GameObject pausePage;
        public GameObject settingsPage;
        public MenuList settingsList;

        public Action onResume, onSave, onSettings, onMenu, onQuit;

        const string Instruction = "Игра на паузе.";
        const string SettingsInstruction = "↑ и ↓ — выбор пункта, ← и → — изменение значения.";
        MenuItem confirmItem;
        bool inSettings;
        GameSettings working;     // the copy that is edited; it is written only by "Apply Changes", like in the main menu
        GameSettings baseline;    // the settings as they were when the page was opened / last applied
        bool confirmingExit;

        void OnEnable() => Loc.Changed += OnLanguageChanged;
        void OnDisable() => Loc.Changed -= OnLanguageChanged;

        void OnLanguageChanged()
        {
            if (inSettings) Refresh();
            if (journal != null && journal.IsOpen) journal.SetInstruction(Loc.T(inSettings ? SettingsInstruction : Instruction));
        }

        void Awake()
        {
            if (list == null) return;
            Wire("resume", () => { MenuAudio.Play(Sfx.Confirm, 0.7f); onResume?.Invoke(); });
            Wire("save", () => onSave?.Invoke());
            Wire("settings", () => onSettings?.Invoke());
            Wire("menu", () => ConfirmThen("menu", "Выйти в главное меню?", () => onMenu?.Invoke()));
            Wire("quit", () => ConfirmThen("quit", "Выйти из игры?", () => onQuit?.Invoke()));
#if UNITY_WEBGL && !UNITY_EDITOR
            // A browser game cannot quit itself: hide "Quit".
            var quitItem = list.Find("quit");
            if (quitItem != null) quitItem.gameObject.SetActive(false);
#endif
            list.onCancel = () => { MenuAudio.Play(Sfx.Back); onResume?.Invoke(); };
            list.SelectionChanged += _ => ResetConfirm();

            if (settingsList != null)
            {
                foreach (MenuItem item in settingsList.items)
                {
                    if (item == null) continue;
                    string id = item.id;
                    if (id == "back") item.onSubmit = () => { MenuAudio.Play(Sfx.Back); TryCloseSettings(); };
                    else if (id == "apply") item.onSubmit = ApplyChanges;
                    else item.onAdjust = step => Adjust(id, step);
                }
                settingsList.onCancel = () => { MenuAudio.Play(Sfx.Back); TryCloseSettings(); };
            }
        }

        /// <summary>Opens the settings page. Changes are previewed and saved only by Apply Changes, like in the main menu.</summary>
        public void OpenSettings()
        {
            if (settingsList == null || settingsPage == null) return;
            inSettings = true;
            working = GameSettings.Current.Clone();
            baseline = GameSettings.Current.Clone();
            confirmingExit = false;
            if (pausePage != null) pausePage.SetActive(false);
            settingsPage.SetActive(true);
            Refresh();
            list.Deactivate();
            settingsList.Activate(0);
            settingsList.Intro(0f);
            if (journal != null) journal.SetInstruction(Loc.T(SettingsInstruction));
        }

        // Same rules as in the main menu: changes are only previewed until "Apply Changes"; leaving with changes asks what to do.
        void TryCloseSettings()
        {
            if (working == null || baseline == null || working.SameAs(baseline)) { CloseSettings(); return; }
            confirmingExit = true;
            if (journal != null)
                journal.SetInstruction(Loc.T("Применить внесённые изменения?") + "   Enter: " + Loc.T("Применить") + "   Esc: " + Loc.T("Отменить"));
        }

        void ApplyChanges()
        {
            GameSettings.Commit(working);
            working = GameSettings.Current.Clone();
            baseline = GameSettings.Current.Clone();
            Refresh();
            MenuAudio.Play(Sfx.Stamp);
            if (journal != null) journal.SetInstruction(Loc.T("Изменения применены."));
        }

        void DiscardChanges()
        {
            if (baseline != null) { working = baseline.Clone(); GameSettings.Preview(baseline); }
        }

        void CloseSettings()
        {
            confirmingExit = false;
            inSettings = false;
            settingsList.Deactivate();
            settingsPage.SetActive(false);
            if (pausePage != null) pausePage.SetActive(true);
            if (journal != null) journal.SetInstruction(Loc.T(Instruction));
            list.Activate(2);
        }

        void Adjust(string id, int step)
        {
            GameSettings s = working ?? (working = GameSettings.Current.Clone());
            switch (id)
            {
                case "master": s.masterVolume = Step01(s.masterVolume, step); break;
                case "music": s.musicVolume = Step01(s.musicVolume, step); break;
                case "effects": s.effectsVolume = Step01(s.effectsVolume, step); break;
                case "brightness": s.brightness = Mathf.Clamp(Mathf.Round((s.brightness + step * 0.1f) * 10f) / 10f, 0.5f, 1.5f); break;
                case "fullscreen": s.fullscreen = !s.fullscreen; break;
                case "language": s.language = (s.language + 2 + step) % 2; break;
            }
            GameSettings.Preview(s);   // audio, brightness and language show at once; the rest waits for Apply
            Refresh();
        }

        static float Step01(float v, int step) => Mathf.Clamp01(Mathf.Round((v + step * 0.1f) * 10f) / 10f);

        void Refresh()
        {
            GameSettings s = working ?? GameSettings.Current;
            Set("master", Mathf.RoundToInt(s.masterVolume * 100f) + "%");
            Set("music", Mathf.RoundToInt(s.musicVolume * 100f) + "%");
            Set("effects", Mathf.RoundToInt(s.effectsVolume * 100f) + "%");
            Set("brightness", s.brightness.ToString("0.0"));   // same look as in the main menu
            Set("fullscreen", Loc.T(s.fullscreen ? "Полный экран" : "В окне"));
            Set("language", Loc.LanguageName(s.language));
        }

        void Set(string id, string text)
        {
            MenuItem item = settingsList != null ? settingsList.Find(id) : null;
            Transform value = item != null ? item.transform.Find("Value") : null;
            if (value != null && value.TryGetComponent(out Text label)) label.text = "<  " + text + "  >";
        }

        void Wire(string id, Action action)
        {
            MenuItem item = list.Find(id);
            if (item != null) item.onSubmit = action;
        }

        void ConfirmThen(string id, string question, Action action)
        {
            MenuItem item = list.Find(id);
            if (item != null && confirmItem == item) { action(); return; }
            confirmItem = item;
            MenuAudio.Play(Sfx.Tick);
            if (journal != null) journal.SetInstruction(Loc.T(question) + " " + Loc.T("Нажмите Enter ещё раз."));
        }

        void ResetConfirm()
        {
            if (confirmItem == null) return;
            confirmItem = null;
            if (journal != null) journal.SetInstruction(Loc.T(Instruction));
        }

        public void SetInfo(string text)
        {
            if (info != null) info.text = Loc.Translate(text);
        }

        public void Open()
        {
            confirmItem = null;
            inSettings = false;
            gameObject.SetActive(true);
            if (settingsPage != null) settingsPage.SetActive(false);
            if (pausePage != null) pausePage.SetActive(true);
            if (journal != null) journal.Open(Loc.T(Instruction));
            if (list != null)
            {
                list.Activate(0);
                list.Intro(0.1f);
            }
        }

        public void Close()
        {
            if (inSettings) DiscardChanges();      // unsaved changes are dropped when the pause closes
            if (list != null) list.Deactivate();
            if (settingsList != null) settingsList.Deactivate();
            inSettings = false;
            if (journal != null) journal.Close();
        }

        /// <summary>Called every frame while paused: keyboard, gamepad and mouse input.</summary>
        public void Tick()
        {
            MenuInput.Tick();
            if (inSettings && confirmingExit)
            {
                if (MenuInput.Submit) { MenuAudio.Play(Sfx.Stamp); GameSettings.Commit(working); CloseSettings(); MenuInput.Consume(); }
                else if (MenuInput.Cancel) { MenuAudio.Play(Sfx.Back); DiscardChanges(); CloseSettings(); MenuInput.Consume(); }
                return;
            }
            if (inSettings) { if (settingsList != null) settingsList.HandleInput(); }
            else if (list != null) list.HandleInput();
        }
    }
}
