using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace AshenMenu
{
    /// <summary>
    /// Главный скрипт меню: ссылки на экраны, запуск и обработка ввода.
    /// Остальное разложено по файлам MenuController.*.cs (титул, новая игра, настройки, пауза).
    /// </summary>
    public partial class MenuController : MonoBehaviour
    {
        enum State { Intro, Title, Main, Options, Settings, Controls, Calibration, Difficulty, Slots, Busy, Closed }

        [Header("Flow")]
        public bool showPressAnyButton = true;
        public string newGameScene = "MainMenu";

        [Header("Pause menu")]
        [Tooltip("Включено = это меню паузы: открывается по Esc / Start поверх игры.")]
        public bool pauseMode;
        [Tooltip("Куда ведёт пункт «Главное меню» в паузе.")]
        public string mainMenuScene = "MainMenu";
        public Canvas canvas;

        [Header("Title screen")]
        public ScreenPanel titleScreen;
        public Text pressAnyButton;

        [Header("Main layer")]
        [Tooltip("Game logo (title text + logo art). Visible on the title and main screens.")]
        public ScreenPanel logoPanel;
        public ScreenPanel menuStrip;
        public ScreenPanel titleBlock;
        public ScreenPanel hintBarPanel;
        public HintBar hintBar;
        public MenuList mainList;
        public MenuList optionsList;
        public Text listCaption;

        [Header("Overlays")]
        public ScreenPanel dimmer;
        public DialogBox dialog;
        public CanvasGroup fadeOverlay;

        [Header("Settings")]
        public SettingsSheet graphicsSheet;
        public SettingsSheet soundSheet;
        public SettingsSheet gameplaySheet;
        public ScreenPanel descriptionPanel;
        public DescriptionNote descriptionNote;

        [Header("Sub screens")]
        public ScreenPanel controlsScreen;
        public MenuList controlsList;
        public ScreenPanel calibrationScreen;
        public SettingValueView calibrationGauge;

        [Header("Journal (difficulty & save files)")]
        public JournalPage journal;
        public DifficultySelect difficultySelect;
        public SaveSlotSelect slotSelect;

        [Header("Loading")]
        public LoadingScreen loading;

        State state = State.Intro;
        SettingsSheet activeSheet;
        GameSettings working;
        float titleTime;

        static void Show(ScreenPanel p, float delay = 0f) { if (p != null) { if (delay > 0f) p.ShowDelayed(delay); else p.Show(); } }
        static void Hide(ScreenPanel p) { if (p != null) p.Hide(); }

        // ------------------------------------------------------------------ setup
        void Start()
        {
            GameSettings.Load();
            GameSettings.ApplyDisplay(GameSettings.Current);
            GameSettings.Preview(GameSettings.Current);
            working = GameSettings.Current.Clone();
            if (canvas != null && canvas.worldCamera == null) canvas.worldCamera = Camera.main;

            BindMainList();
            BindOptionsList();
            BindGraphics();
            BindSound();
            BindGameplay();
            BindSubScreens();

            mainList.SetVisibleInstant(false);
            optionsList.SetVisibleInstant(false);
            if (pauseMode) StartClosed();
            else StartCoroutine(Boot());
        }

        IEnumerator Boot()
        {
            if (fadeOverlay != null)
            {
                fadeOverlay.alpha = 1f;
                fadeOverlay.blocksRaycasts = true;
                yield return Tween.Wait(0.25f);
                StartCoroutine(Tween.Run(2.2f, k => fadeOverlay.alpha = 1f - k, Tween.EaseInOutSine));
                fadeOverlay.blocksRaycasts = false;
            }
            if (showPressAnyButton)
            {
                Show(logoPanel, 0.6f);
                titleScreen.ShowDelayed(1.4f);
                hintBar.SetPrompts(HintBar.PromptSet.AnyButton);
                yield return Tween.Wait(1.6f);
                state = State.Title;
            }
            else
            {
                Show(logoPanel, 0.3f);
                yield return Tween.Wait(0.6f);
                yield return EnterMain();
            }
        }

        void BindMainList()
        {
            if (pauseMode) BindPauseList();
            else
            {
                Bind(mainList, "new", OnNewGame);
                Bind(mainList, "load", OnLoadGame);
                Bind(mainList, "exit", () => StartCoroutine(ExitGame()));
                mainList.onCancel = () => { if (showPressAnyButton) StartCoroutine(BackToTitle()); };
            }
            Bind(mainList, "options", () => StartCoroutine(SwapLists(mainList, optionsList, State.Options, "Settings")));
            mainList.SelectionChanged += item => hintBar.SetDescription(item != null ? item.description : null);
        }

        void BindOptionsList()
        {
            Bind(optionsList, "graphics", () => OpenSettings(graphicsSheet));
            Bind(optionsList, "sound", () => OpenSettings(soundSheet));
            Bind(optionsList, "gameplay", () => OpenSettings(gameplaySheet));
            Bind(optionsList, "return", () => StartCoroutine(SwapLists(optionsList, mainList, State.Main, null)));
            optionsList.SelectionChanged += item => hintBar.SetDescription(item != null ? item.description : null);
            optionsList.onCancel = () => { MenuAudio.Play(Sfx.Back); StartCoroutine(SwapLists(optionsList, mainList, State.Main, null)); };
        }

        // Тексты описаний задаются в Inspector, в поле Description у самого пункта меню
        static void Bind(MenuList list, string id, System.Action submit)
        {
            var item = list.Find(id);
            if (item == null) { Debug.LogWarning($"[AshenMenu] Menu item '{id}' not found in {list.name}"); return; }
            item.onSubmit = () => { MenuAudio.Play(Sfx.Confirm, 0.7f); submit(); };
        }

        // ------------------------------------------------------------------ update loop
        void Update()
        {
            MenuInput.Tick();
            if (state == State.Closed) { UpdateClosed(); return; }
            titleTime += Time.unscaledDeltaTime;
            if (pressAnyButton != null)
            {
                var c = pressAnyButton.color;
                c.a = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(titleTime * 2.2f));
                pressAnyButton.color = c;
            }

            if (state == State.Busy || state == State.Intro) return;
            if (dialog.IsOpen) { dialog.HandleInput(); return; }

            switch (state)
            {
                case State.Title:
                    if (MenuInput.AnyButton) { MenuInput.Consume(); MenuAudio.Play(Sfx.Confirm); StartCoroutine(EnterMain()); }
                    break;
                case State.Main: mainList.HandleInput(); break;
                case State.Options: optionsList.HandleInput(); break;
                case State.Settings: if (activeSheet != null) activeSheet.list.HandleInput(); break;
                case State.Controls:
                    controlsList.HandleInput();
                    break;
                case State.Calibration: HandleCalibration(); break;
                case State.Difficulty: difficultySelect.HandleInput(); break;
                case State.Slots: slotSelect.HandleInput(); break;
            }
        }
    }
}
