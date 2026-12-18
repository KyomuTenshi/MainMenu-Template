# Main menu and pause menu

*[Русская версия](README.ru.md)*

A ready main menu and pause menu: title screen, graphics / sound / gameplay settings, difficulty, three save slots, loading screen. Keyboard, mouse and gamepad. The interface is in **Russian and English** and switches instantly.

> **Ready to use, easy to restyle.** The menu comes with hand-drawn art by [@dennybellys](https://www.instagram.com/dennybellys/) (Instagram), the Cinzel and EB Garamond fonts and a placeholder logo. Music is not included. This guide shows how to make the menu look like *your* game.

## 1. First look
1. Open the scene: Unity menu **Main Menu ▸ Open main menu scene**.
2. Press Play.
3. Everything you usually change is in **Main Menu ▸ What can be changed**. The window language (English / Русский) is switched at its top or in **Main Menu ▸ Editor language**.
4. To forget old saves and settings: **Main Menu ▸ Clear saves and settings**.

In the Hierarchy, places you can change carry an orange **✎** badge (visible when the `Menu` prefab or a screen prefab is open: double-click it).

## 2. Make it yours (step by step)

**Pictures.** All pictures are in `Assets/MainMenu/Art/`. `Logo_Art` is a placeholder for your logo. Two ways to replace a picture:
- *Easiest:* in Finder / Explorer **overwrite the file with your own picture of the same name**. Keep the `.meta` file next to it: it keeps every link in the menu.
- Or open "What can be changed" and **drag your picture into the Sprite field**.

New pictures put into `Assets/MainMenu/Art/` are imported as Sprites automatically.

| File | What it is in the menu |
|---|---|
| `Logo_Art` | the big game logo on the title screen |
| `Journal_Background` | the page background of every screen |
| `Sheet_Dialog`, `Note_Description`, `Slot_Card`, `Prompt_Tab` | paper sheets, notes, save-slot cards, the hint strip |
| `Stamp_01…03`, `Seal_Recorded`, `Check_Mark`, `Key_Arrows`, `Key_Enter`, `Key_Esc` | slot numbers, the "saved" stamp, key caps in the hint strip |
| `Dot_*`, `Seg_*`, `Brush_Highlight`, `Divider`, `Ink_Straight_Line` | slider parts, highlight, dividers |
| `Ornament_Large` (placeholder), `Filigree_Large`, `Fleuron_Icon`, `Marker_Diamond`, `Arrow_Right` | decoration |
| `Crest_Light`, `Crest_Dark` | brightness calibration chart (the dark one must stay almost black) |
| `Gamepad_*`, `Keyboard_Mouse_Dark` | keyboard and gamepad diagrams on the Controls page |
| `xbox_*`, `playstation_*`, `switch_*` | button icons in the hint bar: **real icons**, the free Kenney Input Prompts pack (CC0, license next to them) |
| `Grain`, `Soft_Dot`, `Ash_Flake`, `White` | film grain, ash particles, soft dot, plain white |

**Walking figure on the loading screen.** A neutral figure is set (`Art/Loading/`). Open "What can be changed" → "Loading screen", put your sprites into **Walk Frames** (they switch at *Frames Per Second*). With an empty list the figure is hidden.

**Texts.** Title, subtitle and copyright: "What can be changed" → Text field. The loading phrases: "Loading screen" → Quotes.

**Font.** The menu uses Cinzel (titles) and EB Garamond (text), both under the free SIL Open Font License (`Assets/MainMenu/Fonts/`). To use yours: put the font into your project, open "What can be changed" and in the box **Font for the whole menu** pick it and press **Apply**. The font must contain the letters of every language you offer (for Russian: Cyrillic). Cinzel has no Cyrillic: it is used for the Latin game title; if your title is in Russian, give the title another font.

**Music and sounds.** Seven tiny placeholder sounds live in `Assets/MainMenu/Audio/` (move, confirm, back, page turn, tick, stamp, transition). Music is empty. In "What can be changed" → "Music and sounds" drag in your own clips. Name a music file `Music_…` and put it into `Assets/MainMenu/Audio/`: it is imported as streaming automatically.

**Button labels and descriptions.** Button object → child Text; hint at the bottom → the button's Description field.

**Languages.** The Russian text is the key and the English text is its translation, both in `Resources/Translations.txt` (one line: `Russian<TAB>English`). When you add a new text to the menu, add a line there. The player's language is chosen in Settings.

**Edit prefabs, not copies in the scene.** Then the change shows in every scene that uses them.

## 3. Connect it to your game
1. **First scene.** "What can be changed" → "Where New Game leads" → type the name of your scene.
2. **Build Settings** (File ▸ Build Profiles): add the `MainMenu` scene and your own.
3. **Pause.** Drag `Prefabs/Pause/Pause` into your game scene (an open book: Continue, Save, Settings, Main Menu, Quit; Save writes into the file chosen in New Game / Load Game; Settings has Language and Apply Changes, like the main menu). The scene also needs the `EventSystem` prefab. Set `Disable While Paused` on `Pause` to your player scripts, and fill `SaveSystem.Current` (or set `SaveSystem.BeforeWrite`) so the file contains your progress. Esc / Start opens the pause. The camera must have **Post Processing** ticked (for the brightness setting).
4. While the pause menu is open, `Time.timeScale = 0`. If your camera and character controls do not depend on time, turn them off yourself.
5. **Test it.** `Menu/Test/PauseTest.unity` is a tiny scene (a cube you move with WASD) with the journal pause and the save code. In `MainMenu`, **New Game** opens it. Press Esc, then Save, Main Menu, then Load Game in the menu. Delete the `Test` folder when you do not need it (and set **New Game Scene** on the `Menu` prefab to your first scene).

## 4. Saves and settings (for programmers)
- `SaveSystem.Current`: the current game. `title` is the name the player typed in New Game (empty = "Save N"; you may set it yourself). Fill `progress` (top right of the slot, e.g. "Level 3") and `details` (third row, e.g. a location) before `SaveTo`.
- `SaveSystem.SaveTo(slot)`: write it. The three files live in `Application.persistentDataPath/Saves`.
- Continue loads the scene from the file, but your game saves the character position and progress itself.
- `GameSettings.Current.sensitivity`, `.invertY`: read them from your camera script.
- `DifficultyRules`: multipliers for damage, enemy health and healing.

## Folders

    Assets/MainMenu/
        Art/                            menu art, logo placeholder, gamepad icons, Loading/ (walking figure)
        Audio/                          placeholder sounds; put your music here as Music_….wav
        Fonts/                          Cinzel and EB Garamond (SIL Open Font License inside)
        Menu/                           everything else:
            MainMenu.unity              the menu scene
            MenuKit.asmdef              own assembly (namespace MenuKit), does not slow your project down
            Prefabs/                    Menu (the whole menu), EventSystem, Screens/, Pause/ (Pause, Pause Book)
            Scripts/                    Menu/ (MenuController), Pause/ (journal pause), UI/ (elements), Core/ (input, sound, settings, saves)
            Input/                      MenuKit_UIActions (UI input for the EventSystem, keep it)
            Resources/                  Translations.txt: Russian ↔ English
            Editor/                     the "What can be changed" window, editor language, picture import
            Test/                       PauseTest scene to try the pause and saves (can be deleted)
        README.md, README.ru.md, LICENSE.txt
