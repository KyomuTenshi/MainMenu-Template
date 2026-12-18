using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MenuKit
{
    // Settings pages: graphics, sound, game.
    public partial class MenuController
    {
        // ------------------------------------------------------------------ settings pages
        void OpenSettings(SettingsSheet sheet)
        {
            state = State.Busy;
            activeSheet = sheet;
            working = GameSettings.Current.Clone();
            baseline = GameSettings.Current.Clone();
            RefreshAll(sheet);
            optionsList.Deactivate();
            menuStrip.Hide();
            Hide(logoPanel);
            dimmer.Show();
            sheet.panel.Show();
            Show(descriptionPanel, 0.15f);
            hintBar.SetPrompts(HintBar.PromptSet.Adjust);
            hintBar.SetDescription(CategoryLabel(sheet.category));
            sheet.list.ClearSelection();
            sheet.list.Intro(0.1f);
            sheet.list.Activate(0);
            descriptionNote.SetText(sheet.list.Current != null ? sheet.list.Current.description : string.Empty, true);
            MenuAudio.Play(Sfx.PageTurn);
            state = State.Settings;
        }

        // Settings as last applied. The language previews live, so GameSettings.Current can't be used for the "unsaved changes" check.
        GameSettings baseline = new GameSettings();

        void OnEnable() => Loc.Changed += OnLanguageChanged;
        void OnDisable() => Loc.Changed -= OnLanguageChanged;

        /// <summary>Language switched while a settings page is open: refresh its values and the note.</summary>
        void OnLanguageChanged()
        {
            if (listCaption != null && captionKey != null) listCaption.text = Loc.T(captionKey);
            if (activeSheet == null) return;
            RefreshAll(activeSheet);
            if (descriptionNote != null && activeSheet.list.Current != null) descriptionNote.SetText(activeSheet.list.Current.description, true);
        }

        void CloseSettings()
        {
            if (activeSheet == null) return;
            if (!working.SameAs(baseline))
            {
                activeSheet.list.Deactivate();
                dialog.Open("Применить внесённые изменения?", new[] { "Применить", "Отменить" }, choice =>
                {
                    if (choice == 0) { GameSettings.Commit(working); activeSheet.stamp.Play(); }
                    else { working = baseline.Clone(); GameSettings.Preview(baseline); }
                    StartCoroutine(CloseSettingsRoutine(choice == 0 ? 0.9f : 0f));
                });
                return;
            }
            MenuAudio.Play(Sfx.Back);
            StartCoroutine(CloseSettingsRoutine(0f));
        }

        IEnumerator CloseSettingsRoutine(float delay)
        {
            state = State.Busy;
            var sheet = activeSheet;
            sheet.list.Deactivate();
            if (delay > 0f) yield return Tween.Wait(delay);
            sheet.panel.Hide();
            Hide(descriptionPanel);
            dimmer.Hide();
            yield return Tween.Wait(0.25f);
            Show(logoPanel);
            menuStrip.Show();
            hintBar.SetPrompts(HintBar.PromptSet.Navigate);
            optionsList.Intro(0.1f);
            optionsList.Activate();
            hintBar.SetDescription(optionsList.Current != null ? optionsList.Current.description : null);
            activeSheet = null;
            state = State.Options;
        }

        void WireSheet(SettingsSheet sheet)
        {
            sheet.list.SelectionChanged += item => { if (activeSheet == sheet) descriptionNote.SetText(item != null ? item.description : string.Empty); };
            sheet.list.onCancel = CloseSettings;
            foreach (var item in sheet.list.items)
            {
                if (item == null) continue;
                if (item.valueView != null) item.valueView.item = item;
                switch (item.id)
                {
                    case "apply":
                        item.onSubmit = () =>
                        {
                            GameSettings.Commit(working);
                            working = GameSettings.Current.Clone();
                            baseline = GameSettings.Current.Clone();
                            sheet.stamp.Play();
                        };
                        break;
                    case "defaults":
                        item.onSubmit = () =>
                        {
                            MenuAudio.Play(Sfx.Confirm, 0.6f);
                            sheet.list.Deactivate();
                            dialog.Open("Сбросить настройки этой страницы?", new[] { "Да", "Нет" }, choice =>
                            {
                                if (choice == 0) { RestoreDefaults(sheet.category); RefreshAll(sheet); GameSettings.Preview(working); }
                                sheet.list.Activate();
                            }, 1);
                        };
                        break;
                    case "return":
                        item.onSubmit = CloseSettings;
                        break;
                }
            }
        }

        void RestoreDefaults(SettingsCategory c)
        {
            var d = GameSettings.Defaults();
            switch (c)
            {
                case SettingsCategory.Graphics:
                    working.brightness = d.brightness; working.resolutionIndex = d.resolutionIndex;
                    working.fullscreen = d.fullscreen; working.qualityIndex = d.qualityIndex; working.vSync = d.vSync;
                    working.fpsLimit = d.fpsLimit; working.shadowQuality = d.shadowQuality; working.antiAliasing = d.antiAliasing;
                    working.renderScale = d.renderScale; working.textureQuality = d.textureQuality; working.grassQuality = d.grassQuality;
                    break;
                case SettingsCategory.Sound:
                    working.masterVolume = d.masterVolume; working.musicVolume = d.musicVolume; working.effectsVolume = d.effectsVolume;
                    break;
                case SettingsCategory.Gameplay:
                    working.sensitivity = d.sensitivity; working.invertY = d.invertY;
                    break;
            }
        }

        void Row(SettingsSheet sheet, string id, System.Action<int> adjust, System.Action<int> segmentClick = null, System.Action submit = null)
        {
            var item = sheet.list.Find(id);
            if (item == null) { Debug.LogWarning($"[MenuKit] Row '{id}' not found on {sheet.name}"); return; }
            item.onAdjust = dir => { adjust(dir); GameSettings.Preview(working); RefreshRow(item); };
            if (submit != null) item.onSubmit = () => { MenuAudio.Play(Sfx.Confirm, 0.6f); submit(); };
            if (item.valueView != null && segmentClick != null)
                item.valueView.onSegmentClicked = i => { segmentClick(i); GameSettings.Preview(working); RefreshRow(item); };
        }

        void BindGraphics()
        {
            var s = graphicsSheet;
            Row(s, "brightness",
                d => working.brightness = Mathf.Clamp(Mathf.Round((working.brightness + d * 0.1f) * 10f) / 10f, 0.5f, 1.5f),
                i => working.brightness = 0.5f + (i + 1) * 0.1f,
                OpenCalibration);
            Row(s, "resolution",
                d => working.resolutionIndex = Mathf.Clamp(working.resolutionIndex + d, 0, GameSettings.AvailableResolutions.Count - 1));
            Row(s, "fullscreen", d => working.fullscreen = !working.fullscreen);
            Row(s, "quality",
                d => working.qualityIndex = Mathf.Clamp(working.qualityIndex + d, 0, QualitySettings.names.Length - 1));
            Row(s, "vsync", d => working.vSync = !working.vSync);
            Row(s, "fps",
                d => working.fpsLimit = Mathf.Clamp(working.fpsLimit + d, 0, GraphicsApplier.FpsOptions.Length - 1));
            Row(s, "shadows", d => working.shadowQuality = Mathf.Clamp(working.shadowQuality + d, 0, 3));
            Row(s, "antialiasing", d => working.antiAliasing = Mathf.Clamp(working.antiAliasing + d, 0, 2));
            Row(s, "renderscale",
                d => working.renderScale = Mathf.Clamp(Mathf.Round((working.renderScale + d * 0.1f) * 10f) / 10f, 0.5f, 1f));
            // "Right" means better in the menu, so the texture index (0 = full) goes the other way
            Row(s, "textures", d => working.textureQuality = Mathf.Clamp(working.textureQuality - d, 0, 2));
            Row(s, "grass", d => working.grassQuality = Mathf.Clamp(working.grassQuality + d, 0, 2));
            WireSheet(s);
        }

        void BindSound()
        {
            var s = soundSheet;
            Row(s, "master", d => working.masterVolume = Step01(working.masterVolume, d), i => working.masterVolume = (i + 1) / 10f);
            Row(s, "music", d => working.musicVolume = Step01(working.musicVolume, d), i => working.musicVolume = (i + 1) / 10f);
            Row(s, "effects", d => working.effectsVolume = Step01(working.effectsVolume, d), i => working.effectsVolume = (i + 1) / 10f);
            WireSheet(s);
        }

        void BindGameplay()
        {
            var s = gameplaySheet;
            Row(s, "sensitivity",
                d => working.sensitivity = Mathf.Clamp(working.sensitivity + d, 1, 10), i => working.sensitivity = i + 1);
            Row(s, "invert", d => working.invertY = !working.invertY);
            Row(s, "language", d => working.language = (working.language + 2 + d) % 2);
            var controls = s.list.Find("controls");
            if (controls != null)
            {
                controls.onSubmit = () => { MenuAudio.Play(Sfx.Confirm, 0.6f); OpenControls(); };
            }
            WireSheet(s);
        }

        static float Step01(float v, int d) => Mathf.Clamp01(Mathf.Round((v + d * 0.1f) * 10f) / 10f);

        void RefreshAll(SettingsSheet sheet)
        {
            foreach (var item in sheet.list.items) if (item != null) RefreshRow(item);
        }

        void RefreshRow(MenuItem item)
        {
            var v = item.valueView;
            if (v == null) return;
            switch (item.id)
            {
                case "brightness": v.SetGauge(Mathf.RoundToInt((working.brightness - 0.5f) * 10f), working.brightness.ToString("0.0")); break;
                case "resolution": v.SetText(GameSettings.ResolutionLabel(working.resolutionIndex)); break;
                case "fullscreen": v.SetText(working.fullscreen ? "Полный экран" : "В окне"); break;
                case "quality": v.SetText(GameSettings.QualityLabel(working.qualityIndex)); break;
                case "vsync": v.SetText(working.vSync ? "Вкл" : "Выкл"); break;
                case "master": v.SetGauge(Mathf.RoundToInt(working.masterVolume * 10f), Mathf.RoundToInt(working.masterVolume * 100f) + "%"); break;
                case "music": v.SetGauge(Mathf.RoundToInt(working.musicVolume * 10f), Mathf.RoundToInt(working.musicVolume * 100f) + "%"); break;
                case "effects": v.SetGauge(Mathf.RoundToInt(working.effectsVolume * 10f), Mathf.RoundToInt(working.effectsVolume * 100f) + "%"); break;
                case "sensitivity": v.SetGauge(working.sensitivity, working.sensitivity.ToString()); break;
                case "invert": v.SetText(working.invertY ? "Инвертирована" : "Обычная"); break;
                case "fps": int fps = GraphicsApplier.FpsOptions[working.fpsLimit]; v.SetText(fps < 0 ? "Без ограничений" : fps.ToString()); break;
                case "shadows": v.SetText(new[] { "Выкл", "Низкие", "Средние", "Высокие" }[working.shadowQuality]); break;
                case "antialiasing": v.SetText(new[] { "Выкл", "FXAA", "SMAA" }[working.antiAliasing]); break;
                case "renderscale": v.SetText(Mathf.RoundToInt(working.renderScale * 100f) + "%"); break;
                case "textures": v.SetText(new[] { "Полное", "Половина", "Четверть" }[working.textureQuality]); break;
                case "grass": v.SetText(new[] { "Низкая", "Средняя", "Высокая" }[working.grassQuality]); break;
                case "language": v.SetText(Loc.LanguageName(working.language)); break;
            }
        }
    }
}
