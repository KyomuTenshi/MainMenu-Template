# MainMenu-Template — EIDOLON: The Godless

A complete, working game main menu for Unity 6 (URP, Input System). The structure and flow follow the
SpeedTutor "Main Menu in Unity" video; the layout follows the Drakengard 3 title screen: a white page,
a large logo in the centre (title lettering over a logo artwork), a centred small-caps menu framed by
diamond markers, a big grey ornament in the lower-left corner and a grey prompt band along the bottom.
The corner ornament shows the nine choirs of angels: a six-winged seraph with eyes on its wings around a
haloed eye, inside the nine celestial spheres marked I–IX. On the loading screen a four-frame walking silhouette of the
heroine crosses the progress line.

The logo, book background, prologue note and heroine silhouette are by the author; the rest of the art and
the UI sounds in `Assets/_Project` were made for this project (no game assets are used).

## Opening the project

1. Open the project in Unity **6000.3.8f1** or newer.
2. On first import the editor builds `Assets/_Project/Scenes/MainMenu.unity` and `Prologue.unity`
   and puts them first in Build Settings. To rebuild later: **Tools ▸ Ashen Menu ▸ Rebuild Scenes**
   (the previous scenes are copied to `Scenes/Backup` first).
3. Open `MainMenu` and press Play.

## Menu flow

| Screen | Contents |
| --- | --- |
| Title | Emblem, logotype, *Press Any Button* |
| Main | New Game · Load Game · Settings · Exit |
| New Game | Difficulty page (Easy · Normal · Hard) → save-file page: pick a file for the new game (a filled file asks before it is overwritten) → loading → `Prologue` |
| Load Game | Save-file page with the three files (name, level, date, total play time, location, difficulty); empty files can't be loaded → loading → the scene stored in the file |
| Settings | Graphics · Sound · Gameplay · Return |
| Graphics | Brightness (Enter opens the calibration chart), resolution, screen mode, quality, V-Sync |
| Sound | Master, music and effects volume |
| Gameplay | Controller sensitivity, vertical orientation, Controls screen (keyboard and mouse diagram) |
| Every page | Apply Changes (red 記録 seal), Restore Default Settings, Return (asks to apply unsaved changes) |
| Exit | Fade to black and quit |

Controls: arrows / WASD / D-pad to move, ← → to adjust, Enter / Space / A to confirm, Esc / Backspace / B
or right mouse button to go back. The mouse works everywhere (hover, click, click arrows and gauge segments).
Keyboard and gamepad input is ignored while the window is not focused.

## Save files and difficulty

- Three save files are written as JSON to `Application.persistentDataPath/Saves/slot_01.json … slot_03.json`
  (on macOS: `~/Library/Application Support/<company>/<product>/Saves`). Writes go through a temp file, so a crash
  can't corrupt a file.
- The difficulty and save-file pages use the NieR-style journal (book background, prompt tab, taped note, taped
  cards with 01–03 stamps, brush highlight, check mark by the current difficulty).
- In the game scene (`Prologue`) **Record in the Journal** opens the same save-file page in Save mode; the red
  記録 seal marks the file that was written. Play time keeps counting while a game is running.
- Gameplay code:
  - `SaveSystem.Current` — the record being played (`difficulty`, `level`, `location`, `chapter`, `playSeconds`…);
    change fields and call `SaveSystem.SaveTo(slot)` at a save point.
  - `SaveSystem.CurrentDifficulty` and `DifficultyRules.DamageTakenMultiplier / EnemyHealthMultiplier / HealingMultiplier`.
  - `SaveSystem.Tick(deltaTime)` each frame to count play time (the Prologue controller shows how).

Settings are stored in `PlayerPrefs` (`ashen.settings.*`).
**Tools ▸ Ashen Menu ▸ Delete Save Files and Settings** removes the save files and resets the settings.

## Project layout

```
Assets/_Project/
  Art/UI              paper, brush, ornaments, emblem, gauge parts, seal, controls diagram, loading frames
  Audio               piano UI sounds and a fallback title loop
  Art/UI/Journal      book background (by the author), save-file cards, stamps, check mark, prompt tab
  Scripts/MainMenu    MenuController (flow), Core (input, settings, SaveSystem, audio, brightness), UI components
  Editor/MainMenu     scene builder and import settings
  Scenes              MainMenu, Prologue (placeholder first scene)
Assets/_ThirdParty         not in the repository (see below)
```

## Third-party assets

`Assets/_ThirdParty` is not tracked by Git. Put these into it before opening the project:

- `Fonts/` – Cinzel, EB Garamond, IM Fell English, Shippori Mincho (Google Fonts, SIL Open Font License)
- `Game Piano Music/` – the title ambience is `ogg/Piano 4.ogg` (AlkaKrab, see the licence in the pack)

Without the piano pack the menu falls back to `Audio/Music/Music_Title_Loop.ogg`.

## Customising

- **Logo artwork**: select *Menu Canvas ▸ Game Logo ▸ Logo Art (replace with your image)* and drop your sprite
  into *Source Image* (Preserve Aspect is on). Import the picture as a Sprite with a transparent background.

- **First level**: set `New Game Scene` on *Menu Systems ▸ MenuController* and add the scene to Build Settings.
- **Texts**: menu labels are on the items in *Menu Canvas*; descriptions are set in `MenuController`.
- **Title**: the *Game Title* and *Title Screen* objects.
- **Brightness** uses a URP Volume (Color Adjustments ▸ Post Exposure) and affects the whole frame, UI included.
- Gameplay code can read `GameSettings.Current.sensitivity` and `GameSettings.Current.invertY`.
