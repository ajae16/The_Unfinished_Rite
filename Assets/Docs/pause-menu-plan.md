# Plan: In-Game Pause Menu (ESC Trigger)

## Context
- Input system: Unity Input System with generated class at `Assets/Scripts/InputSystem_Actions.cs`.
- `PlayerController` lives at `Assets/Scripts/Player/PlayerController.cs` and enables the `Player` action map on `OnEnable`.
- `SaveManager` (`Assets/Scripts/SaveScript/SaveManager.cs`) already manages `saveUI` / `loadUI` and `Time.timeScale` for its panels.
- `PlayerHealth` (`Assets/Scripts/Player/PlayerHealth.cs`) has its own death flow.
- `AudioManager` (`Assets/Scripts/Audio/AudioManager.cs`) handles `musicVolume` and `sfxVolume` internally.
- UI prefabs are in `Assets/Scenes/` (e.g., `SaveUI.prefab`, `LoadUI.prefab`).
- No pause menu or ESC binding currently exists.
- User confirmed: no other UI states (market, chest, etc.) besides save/load and death.

## Behavior
Pressing `Esc` opens a Pause Menu only while normal gameplay is active. The menu shows:
- **Resume**
- **Options**
- **Exit to Main Menu**

Opening the menu pauses the game (`Time.timeScale = 0`), locks cursor and input, and hides the in-game HUD. Closing it restores everything.

Other modals (save/load, death) block the pause toggle while visible.

Settings changes in **Options** are saved to PlayerPrefs automatically on any slider change.

## Plan

### 1. Input Binding (Manual)
You will manually add the binding in **Input System actions**:
- Open `Assets/InputSystem_Actions.inputactions`.
- Add a new `Pause` action to the **Player** map.
- Bind it to `Keyboard/Escape`.
- Regenerate the C# wrapper (`InputSystem_Actions.cs`) so `controls.Player.Pause` is available.

### 2. Expose Audio Volumes in `AudioManager`
File: `Assets/Scripts/Audio/AudioManager.cs`
- Add public getter/setter for `musicVolume` and `sfxVolume` (or expose as properties).
- Load saved values from `PlayerPrefs` in `Awake` (key names: e.g., `BGMVolume`, `SFXVolume`, `MasterVolume`).
- Apply saved values immediately on load so settings persist across sessions.
- Provide a method `RefreshVolumes()` for live preview while dragging sliders.

### 3. Create `Assets/Scripts/UI/GameSettings.cs`
New standalone settings manager (separate from `StartMenu`).
Singleton, `DontDestroyOnLoad`.
Responsibilities:
- Load/save settings to `PlayerPrefs` (Master volume, BGM volume, SFX volume).
- Expose `AudioManager` reference to apply changes live.
- `ApplySettings(float master, float bgm, float sfx)` updates `AudioManager` volumes and saves to PlayerPrefs.
- `LoadSettings()` reads from PlayerPrefs and applies.
- Settings keys: `MasterVolume` (0-1), `BGMVolume` (0-1), `SFXVolume` (0-1).
- **Auto-save**: any change from sliders calls `ApplySettings()` immediately.

### 4. Update `Assets/Scripts/UI/PauseManager.cs`
Singleton, `DontDestroyOnLoad`.
Subscribes to `controls.Player.Pause.performed`.
Fields:
- `pauseMenuPanel`
- `optionsPanel` (child)
- `confirmExitPanel` (child dialog)
- Reference to `GameSettings`

Methods:
- `TogglePause()`:
  - On open: set `pauseMenuPanel` active, `Time.timeScale = 0`, hide HUD/player input.
  - On close: reverse, set `Time.timeScale = 1`, show HUD/player input.
  - Ignore toggle if any other modal is open (save/load UI, death UI, options).
- `OpenOptions()`: show `optionsPanel`, bind sliders to current `GameSettings` values.
- `CloseOptions()`: hide `optionsPanel`.
- `ExitToMainMenu()`: show `confirmExitPanel` with **Confirm** and **Cancel**.
- `ConfirmExit()`:
  - `Time.timeScale = 1`
  - Unload all non-persistent scenes (gameplay scenes) via `SceneManager.UnloadSceneAsync` or additive unload loop.
  - Load `StartMenu` additively.
  - Set `StartMenu` as active scene.
  - Hide pause menu.
- `CancelExit()`: hide `confirmExitPanel`.

### 5. Create Pause UI Prefabs in `Assets/Scenes/`
- `PauseMenuPanel.prefab`
  - Full-screen semi-transparent background.
  - Buttons: **Resume** -> `PauseManager.Instance.TogglePause()`, **Options** -> `OpenOptions()`, **Exit to Main Menu** -> `ExitToMainMenu()`.
  - Hidden by default.
- `OptionsPanel.prefab` (child of PauseMenu)
  - Title "Options"
  - Three sliders: **Master Volume**, **Background Volume**, **Sound Effects Volume**
  - Back button -> `PauseManager.Instance.CloseOptions()`
  - Sliders call `GameSettings.Instance.ApplySettings()` on value change (live preview + auto-save to PlayerPrefs).
- `ConfirmExitDialog.prefab` (child of PauseMenu)
  - Semi-transparent box with text "Exit to Main Menu? Unsaved progress will be lost."
  - **Confirm** button -> `PauseManager.Instance.ConfirmExit()`
  - **Cancel** button -> `PauseManager.Instance.CancelExit()`

Style mirrors `SaveUI.prefab` / `LoadUI.prefab` for consistency.

### 6. Scene Integration
- Add `PauseManager` to the Persistent scene.
- Assign prefab references in the inspector.
- `PauseManager` enables input subscription on start; unsubscribes on destroy.

## Files Changed
- Edit: `Assets/Scripts/Audio/AudioManager.cs` (expose volumes + PlayerPrefs load/save)
- New: `Assets/Scripts/UI/GameSettings.cs`
- New: `Assets/Scripts/UI/PauseManager.cs`
- New: `Assets/Scenes/PauseMenuPanel.prefab`
- New: `Assets/Scenes/OptionsPanel.prefab`
- New: `Assets/Scenes/ConfirmExitDialog.prefab`

## Design Decisions
- Master volume scales both BGM and SFX internally (multiplier applied before per-type volume).
- Settings persist via `PlayerPrefs` (consistent with `SelectedCharacter` already in use).
- Exit confirmation prevents accidental main menu return.
- Persistent scene is never unloaded; only gameplay scenes are unloaded before loading StartMenu.
- Options panel auto-saves on every slider change via `GameSettings.ApplySettings()`.
- Options panel is reusable by `StartMenu` later if desired (shared `GameSettings` manager).