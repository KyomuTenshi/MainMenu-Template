# MainMenu-Template

**English** | [Русский](README.ru.md)

A main menu and pause menu template for Unity: title screen, graphics, sound and gameplay settings, difficulty selection, three save slots and a loading screen. Everything works with keyboard, mouse and gamepad, and the interface is translated into Russian and English.

> **Ready to use.** Hand-drawn menu art by [@dennybellys](https://www.instagram.com/dennybellys/) (Instagram), the Cinzel and EB Garamond fonts (OFL), placeholder sounds and a logo placeholder. No music. A step-by-step guide is in [`Assets/MainMenu/README.md`](Assets/MainMenu/README.md).

## Screenshots

| Main menu | Settings |
|---|---|
| ![Main menu](Docs/Media/01_main_menu.gif) | ![Settings](Docs/Media/02_settings.gif) |
| **Controls** | **New game and save name** |
| ![Controls](Docs/Media/03_controls.gif) | ![New game](Docs/Media/04_new_game.gif) |
| **Loading screen** | **Journal pause** |
| ![Loading](Docs/Media/05_loading.gif) | ![Pause](Docs/Media/06_pause.gif) |

## Features

- **Title screen and main menu:** "Press Any Button", then New Game, Load Game, Settings, Exit. A hint bar shows the selected item and the controls; button icons follow the keyboard or gamepad.
- **Graphics settings:** brightness (with a calibration chart), resolution, screen mode, quality, vertical sync, frame rate limit, shadows, anti-aliasing, render scale, textures, grass distance.
- **Sound settings:** master, music and effects volume. Leaving with unapplied changes asks to **Apply** or **Cancel**.
- **Gameplay settings:** sensitivity, Y-axis invert, language (switches instantly), controls.
- **New game:** three difficulty levels with descriptions, one of three save slots, then the player names the save (empty name = "Save N"). A slot shows the name, progress, date, play time and one line of details.
- **Loading screen:** an animated figure and rotating phrases, set in the editor.
- **Pause:** the `Pause` prefab, an open book: Continue, Save, Settings with Apply Changes, Main Menu, Quit. The game stops (`Time.timeScale = 0`).
- **Saves:** three files with the scene, difficulty, play time and your own data (`SaveSystem.Current`).
- **Sounds:** seven placeholder effects on every action; music slot is empty.
- **Test scene:** `PauseTest` to try the pause, saving and loading right away.

## Requirements

- **Unity 6000.3.8f1** (Unity 6)
- **Universal Render Pipeline** 17.3
- **Input System** 1.18

## Quick start

1. Clone the repository and open the folder in Unity Hub.
2. In Unity choose **Main Menu ▸ Open main menu scene** and press **Play**.
3. Open **Main Menu ▸ What can be changed** to replace pictures, texts, sounds and the font.
4. To connect the menu to your game, follow [section 3 of the guide](Assets/MainMenu/README.md#3-connect-it-to-your-game).

The editor tools speak English and Russian: switch the language at the top of the "What can be changed" window or in **Main Menu ▸ Editor language**.

## Project structure

```
Assets/MainMenu/
├── Art/        menu art, logo placeholder, gamepad icons
├── Audio/      placeholder sounds
├── Fonts/      Cinzel, EB Garamond (OFL)
├── Menu/       scene, Prefabs/, Scripts/, Resources/ (Translations.txt), Editor/, Test/
└── README.md, README.ru.md, LICENSE.txt
```

Guides: [English](Assets/MainMenu/README.md), [Русский](Assets/MainMenu/README.ru.md). License: [`Assets/MainMenu/LICENSE.txt`](Assets/MainMenu/LICENSE.txt).
