using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenMenu
{
    // Режим паузы (галочка Pause Mode). Тот же интерфейс, что и в главном меню,
    // поэтому настройки и файлы сохранения не дублируются.
    public partial class MenuController
    {
        bool cursorWasVisible;
        CursorLockMode cursorWasLocked;

        void StartClosed()
        {
            if (fadeOverlay != null) { fadeOverlay.alpha = 0f; fadeOverlay.blocksRaycasts = false; }
            canvas.enabled = false;
            state = State.Closed;
        }

        void BindPauseList()
        {
            Bind(mainList, "new", ClosePause);      // в паузе этот пункт называется «Продолжить»
            Bind(mainList, "save", OnSaveGame);
            Bind(mainList, "load", OnLoadGame);
            Bind(mainList, "exit", AskMainMenu);
            mainList.onCancel = () => { MenuAudio.Play(Sfx.Back); ClosePause(); };
        }

        void UpdateClosed()
        {
            SaveSystem.Tick(Time.deltaTime);        // время игры для файла сохранения
            if (!MenuInput.PausePressed) return;
            MenuInput.Consume();
            OpenPause();
        }

        public void OpenPause()
        {
            if (state != State.Closed) return;
            cursorWasVisible = Cursor.visible;
            cursorWasLocked = Cursor.lockState;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
            canvas.enabled = true;
            MenuAudio.Play(Sfx.PageTurn);
            Show(logoPanel);
            menuStrip.Show();
            Show(titleBlock);
            hintBarPanel.Show();
            hintBar.SetPrompts(HintBar.PromptSet.Navigate);
            SetCaption(null);
            mainList.Intro(0f);
            mainList.Activate(0);
            hintBar.SetDescription(mainList.Current != null ? mainList.Current.description : null, true);
            state = State.Main;
        }

        public void ClosePause()
        {
            mainList.Deactivate();
            mainList.ClearSelection();
            mainList.SetVisibleInstant(false);
            if (logoPanel != null) logoPanel.Hide(true);
            menuStrip.Hide(true);
            if (titleBlock != null) titleBlock.Hide(true);
            hintBarPanel.Hide(true);
            canvas.enabled = false;
            Time.timeScale = 1f;
            Cursor.visible = cursorWasVisible;
            Cursor.lockState = cursorWasLocked;
            state = State.Closed;
        }

        void OnSaveGame()
        {
            SaveSystem.EnsureSession(SceneManager.GetActiveScene().name);
            mainList.Deactivate();
            StartCoroutine(OpenJournal(() =>
            {
                state = State.Slots;
                slotSelect.Open(SlotMode.Save, SaveSystem.CurrentDifficulty, slot =>
                {
                    SaveSystem.SaveTo(slot);
                    slotSelect.ShowSaved(slot);
                }, () => StartCoroutine(CloseJournal()));
            }));
        }

        void AskMainMenu()
        {
            mainList.Deactivate();
            dimmer.Show();
            dialog.Open("Выйти в главное меню?", new[] { "Да", "Нет" }, choice =>
            {
                if (choice == 0) StartCoroutine(BeginLoad(mainMenuScene));
                else ReturnFromDialog(mainList);
            }, 1);
        }
    }
}
