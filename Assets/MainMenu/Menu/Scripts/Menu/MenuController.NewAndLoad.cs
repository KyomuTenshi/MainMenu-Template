using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MenuKit
{
    // New game, load game, exit.
    public partial class MenuController
    {
        // ------------------------------------------------------------------ new game / load / exit
        // New Game: difficulty page → save-file page (choose a file for the new game) → loading → first scene.
        // Load Game: save-file page (only filled files can be chosen) → loading → the scene stored in the file.
        void OnNewGame()
        {
            mainList.Deactivate();
            StartCoroutine(OpenJournal(() => OpenDifficulty(SaveSystem.LastDifficulty)));
        }

        void OpenDifficulty(Difficulty current)
        {
            state = State.Difficulty;
            difficultySelect.Open(current, OnDifficultyChosen, () => StartCoroutine(CloseJournal()));
        }

        void OnDifficultyChosen(Difficulty difficulty)
        {
            difficultySelect.Close();
            state = State.Slots;
            slotSelect.Open(SlotMode.NewGame, difficulty, slot =>
            {
                // The player names the save; an empty name keeps the default "Save N".
                string defaultName = Loc.T("Сохранение") + " " + (slot + 1);
                dialog.OpenInput("Как назвать сохранение?", defaultName, name =>
                {
                    if (name == null) { MenuAudio.Play(Sfx.Back); return; }   // cancelled: back to the slots
                    var rec = SaveSystem.BeginNew(slot, difficulty, newGameScene);
                    if (name != defaultName) { rec.title = name; SaveSystem.Write(rec); }
                    StartCoroutine(BeginLoad(newGameScene));
                });
            }, () =>
            {
                slotSelect.Close();
                OpenDifficulty(difficulty);
            });
        }

        void OnLoadGame()
        {
            mainList.Deactivate();
            if (!SaveSystem.HasAnySave())
            {
                dimmer.Show();
                dialog.Open("В журнале не найдено сохранений.", new[] { "Вернуться" }, _ => ReturnFromDialog(mainList));
                return;
            }
            StartCoroutine(OpenJournal(() =>
            {
                state = State.Slots;
                slotSelect.Open(SlotMode.Load, SaveSystem.LastDifficulty, slot =>
                {
                    var record = SaveSystem.BeginLoaded(slot);
                    if (record == null) return;
                    // If the saved scene is not in Build Settings (e.g. an old save), open the New Game scene instead.
                    string sceneToLoad = !string.IsNullOrEmpty(record.scene) && Application.CanStreamedLevelBeLoaded(record.scene) ? record.scene : newGameScene;
                    StartCoroutine(BeginLoad(sceneToLoad));
                }, () => StartCoroutine(CloseJournal()));
            }));
        }

        IEnumerator OpenJournal(System.Action then)
        {
            state = State.Busy;
            Hide(logoPanel);
            menuStrip.Hide();
            Hide(titleBlock);
            hintBarPanel.Hide();
            yield return Tween.Wait(0.2f);
            then();
        }

        IEnumerator CloseJournal()
        {
            state = State.Busy;
            if (difficultySelect != null && difficultySelect.IsOpen) difficultySelect.Close();
            if (slotSelect != null && slotSelect.IsOpen) slotSelect.Close();
            journal.Close();
            yield return Tween.Wait(0.3f);
            Show(logoPanel);
            menuStrip.Show();
            Show(titleBlock);
            hintBarPanel.Show();
            hintBar.SetPrompts(HintBar.PromptSet.Navigate);
            mainList.Activate();
            hintBar.SetDescription(mainList.Current != null ? mainList.Current.description : null);
            state = State.Main;
        }

        void ReturnFromDialog(MenuList list)
        {
            MenuAudio.Play(Sfx.Back, 0.8f);
            dimmer.Hide();
            list.Activate();
        }

        IEnumerator BeginLoad(string scene)
        {
            state = State.Busy;
            mainList.Deactivate();
            MenuAudio.Play(Sfx.Transition, 0.8f);
            if (MenuAudio.Instance != null) MenuAudio.Instance.FadeMusic(0f, 2.5f);
            yield return Tween.Wait(0.4f);
            dimmer.Hide();
            if (slotSelect != null && slotSelect.IsOpen) slotSelect.Close();
            if (journal != null) journal.Close();
            menuStrip.Hide();
            Hide(logoPanel);
            Hide(titleBlock);
            hintBarPanel.Hide();
            yield return Tween.Wait(0.5f);
            loading.Load(scene, () => Time.timeScale = 1f);
        }

        IEnumerator ExitGame()
        {
            state = State.Busy;
            mainList.Deactivate();
            MenuAudio.Play(Sfx.Transition, 0.8f);
            if (MenuAudio.Instance != null) MenuAudio.Instance.FadeMusic(0f, 1.6f);
            if (fadeOverlay != null)
            {
                fadeOverlay.blocksRaycasts = true;
                yield return Tween.Run(1.6f, k => fadeOverlay.alpha = k, Tween.EaseInOutSine);
            }
            yield return Tween.Wait(0.4f);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
