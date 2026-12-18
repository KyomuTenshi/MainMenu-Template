using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MenuKit
{
    // Controls page and brightness calibration.
    public partial class MenuController
    {
        // ------------------------------------------------------------------ controls & calibration
        void BindSubScreens()
        {
            if (controlsList != null)
            {
                var back = controlsList.Find("back");
                if (back != null) back.onSubmit = CloseControls;
                controlsList.onCancel = CloseControls;
            }
            if (calibrationGauge != null)
            {
                calibrationGauge.onSegmentClicked = i => { working.brightness = 0.5f + (i + 1) * 0.1f; GameSettings.Preview(working); RefreshCalibration(); };
                calibrationGauge.onArrowClicked = d =>
                {
                    working.brightness = Mathf.Clamp(Mathf.Round((working.brightness + d * 0.1f) * 10f) / 10f, 0.5f, 1.5f);
                    GameSettings.Preview(working); RefreshCalibration();
                };
            }
        }

        void OpenControls()
        {
            state = State.Busy;
            activeSheet.list.Deactivate();
            activeSheet.panel.Hide();
            Hide(descriptionPanel);
            controlsScreen.Show();
            hintBar.SetPrompts(HintBar.PromptSet.Back);
            hintBar.SetDescription("Управление");
            controlsList.Activate(0);
            MenuAudio.Play(Sfx.PageTurn);
            state = State.Controls;
        }

        void CloseControls()
        {
            MenuAudio.Play(Sfx.Back);
            controlsList.Deactivate();
            controlsScreen.Hide();
            activeSheet.panel.Show();
            Show(descriptionPanel);
            hintBar.SetPrompts(HintBar.PromptSet.Adjust);
            hintBar.SetDescription(CategoryLabel(activeSheet.category));
            activeSheet.list.Activate();
            descriptionNote.SetText(activeSheet.list.Current != null ? activeSheet.list.Current.description : string.Empty, true);
            state = State.Settings;
        }

        void OpenCalibration()
        {
            state = State.Busy;
            activeSheet.list.Deactivate();
            activeSheet.panel.Hide();
            Hide(descriptionPanel);
            calibrationScreen.Show();
            hintBar.SetPrompts(HintBar.PromptSet.Adjust);
            hintBar.SetDescription("Яркость");
            RefreshCalibration();
            if (calibrationGauge != null) calibrationGauge.SetSelected(true);
            state = State.Calibration;
        }

        void HandleCalibration()
        {
            int dx = MenuInput.Navigate.x;
            if (dx != 0)
            {
                working.brightness = Mathf.Clamp(Mathf.Round((working.brightness + dx * 0.1f) * 10f) / 10f, 0.5f, 1.5f);
                GameSettings.Preview(working);
                RefreshCalibration();
                MenuAudio.Play(Sfx.Tick);
            }
            if (MenuInput.Submit || MenuInput.Cancel)
            {
                MenuInput.Consume();
                MenuAudio.Play(Sfx.Back);
                calibrationScreen.Hide();
                activeSheet.panel.Show();
                Show(descriptionPanel);
                RefreshAll(activeSheet);
                hintBar.SetPrompts(HintBar.PromptSet.Adjust);
                hintBar.SetDescription(CategoryLabel(activeSheet.category));
                activeSheet.list.Activate();
                descriptionNote.SetText(activeSheet.list.Current != null ? activeSheet.list.Current.description : string.Empty, true);
                state = State.Settings;
            }
        }

        void RefreshCalibration()
        {
            if (calibrationGauge != null)
                calibrationGauge.SetGauge(Mathf.RoundToInt((working.brightness - 0.5f) * 10f), working.brightness.ToString("0.0"));
            var row = graphicsSheet.list.Find("brightness");
            if (row != null) RefreshRow(row);
        }
    
        static string CategoryLabel(SettingsCategory category)
        {
            switch (category)
            {
                case SettingsCategory.Graphics: return "Настройки графики";
                case SettingsCategory.Sound: return "Настройки звука";
                default: return "Настройки игры";
            }
        }
    }
}
