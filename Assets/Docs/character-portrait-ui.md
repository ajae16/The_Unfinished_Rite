# Plan: Per-Character UI Variations in PlayerStatsUI

## Goal
Make the stats panel visually distinct per character by activating the appropriate UI section (or changing colors/backgrounds) based on which character (`AdventurerMale` or `AdventurerFemale`) is currently active in the scene. No portrait sprites required.

## Current Situation
- `SaveManager.cs` toggles characters by GameObject name: `AdventurerMale` / `AdventurerFemale` (line 174-183)
- `PlayerStatsUI.cs` already detects the active player but shows only generic text
- The user does not have portrait sprites and wants separate UI for each character

## Approach

### 1. Extend `PlayerStatsUI.cs` with per-character UI references
Add serialized fields to swap entire UI sections or modify visuals:

```csharp
[Header("Character-Specific UI")]
public GameObject maleUIElements;
public GameObject femaleUIElements;
// OR use color tinting:
public Color maleAccentColor = Color.blue;
public Color femaleAccentColor = Color.magenta;
public Image backgroundAccent;
```

### 2. Detect character and apply variation
In `Update()` (after the `stats` null-check), compare the current player's name:

```csharp
string charName = stats.gameObject.name;
if (charName != currentCharacterName) {
    currentCharacterName = charName;
    if (charName == "AdventurerMale") {
        if (maleUIElements != null) maleUIElements.SetActive(true);
        if (femaleUIElements != null) femaleUIElements.SetActive(false);
        // optional: tint backgroundAccent with maleAccentColor
    } else if (charName == "AdventurerFemale") {
        if (maleUIElements != null) maleUIElements.SetActive(false);
        if (femaleUIElements != null) femaleUIElements.SetActive(true);
        // optional: tint backgroundAccent with femaleAccentColor
    }
}
```

### 3. Hierarchy / Inspector setup
Two options:

**Option A: Entire UI sections swapped**
- Under `PlayerStatsPanel`, create two child panels: `MaleStatsArea` and `FemaleStatsArea`
- Each contains its own layout + text labels + inventory grid
- Assign both to `PlayerStatsUI` and let the script toggle them

**Option B: Shared layout with accent tinting**
- Keep one set of text fields
- Add a border/background `Image` (`backgroundAccent`)
- Script changes its `color` per character

The user should pick Option A for fully distinct UIs or Option B for a simpler color swap.

### 4. No new assets or ScriptableObjects needed
- Uses existing `GameObject` references and `Color` values
- No sprite imports required

## Alternatives Considered
- **Add portrait later**: The system can be extended later without refactoring — just add `portraitImage` fields and enable them alongside the UI sections
- **ScriptableObject per character**: Still overkill for 2 characters; direct references are simpler
- **Event-based from SaveManager**: Would require more coupling; polling in `Update()` is consistent with current `PlayerStatsUI` style

## Risks / Verify
1. Confirm both player prefabs are named exactly `AdventurerMale` / `AdventurerFemale` (confirmed in SaveManager.cs)
2. If using Option A, ensure both UI sections have identical `LayoutElement` constraints so swapping doesn't cause resize jitter
3. If character changes mid-frame (e.g. during load), the detection runs next `Update()` automatically
