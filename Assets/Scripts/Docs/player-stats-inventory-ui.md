# Plan: Player Stats UI + Inventory UI

## Overview
Build a `PlayerStatsUI.cs` panel that numerically displays selected player stats (health, gas, coins, movement, attack damage), and place an inventory grid below it driven by a separate `PlayerInventoryUI.cs`. Both are independent MonoBehaviours on the same parent panel.

---

## Naming Clarification (important)
| File | Purpose |
|---|---|
| `PlayerStat.cs` | **ScriptableObject** — base stat blueprint (maxHealth, moveSpeed, etc.) |
| `PlayerRuntimeStats.cs` | **MonoBehaviour on player** — live values copied from `PlayerStat` at runtime |
| `PlayerStatsUI.cs` | **NEW UI script** — reads `PlayerRuntimeStats` and displays numbers |
| `PlayerInventoryUI.cs` | **NEW UI script** — reads `InventorySystem` and shows item grid |

`PlayerStatsUI.cs` ≠ `PlayerStat.cs`. Do not confuse them.

---

## What `PlayerStatsUI.cs` Will Display (numerical text)
- **Health**: `currentHealth / maxHealth`
- **Gas**: `currentGas / maxGas`
- **Coins**: `goldCoins / silverCoins / copperCoins`
- **Movement**: `moveSpeed`, `jumpForce`, `climbSpeed`
- **Combat**: `attackDamage` only

Each stat is a `TextMeshProUGUI` element in the panel. No bars here — just clean numerical readout.

---

## Step 1: Build `PlayerStatsUI.cs`
**File**: `Assets/Scripts/UI/PlayerStatsUI.cs` (currently empty)

- Auto-detects player via `GameObject.FindGameObjectWithTag("Player")`
- Caches `PlayerRuntimeStats` reference
- Serialized UI references:
  - `TextMeshProUGUI healthText`
  - `TextMeshProUGUI gasText`
  - `TextMeshProUGUI goldText`, `silverText`, `copperText`
  - `TextMeshProUGUI moveSpeedText`, `jumpForceText`, `climbSpeedText`
  - `TextMeshProUGUI attackDamageText`
- `Update()` sets each text field from `stats` (e.g. `"Health: 80/100"`)

---

## Step 2: Build `PlayerInventoryUI.cs`
**File**: `Assets/Scripts/UI/PlayerInventoryUI.cs` (currently empty)

- Auto-detects `InventorySystem` on player
- Serialized:
  - `GameObject slotPrefab` (Image + TextMeshProUGUI count)
  - `Transform gridParent`
  - `int maxSlots = 12`
- Instantiates slots on `Start()`
- `Update()` reads `inventory.GetAllItems()`, matches IDs to item data (see Step 3), sets icon + count
- Empty slots appear dimmed

---

## Step 3: Item Data System (required for inventory icons)
**File**: `Assets/Scripts/Items/ItemData.cs`

- `ScriptableObject` with fields:
  - `string itemID`
  - `Sprite icon`
  - `string displayName`
- Create assets for: `Cloth0`, `BottleOfGas`, and any other item IDs used in `InventorySystem`
- `PlayerInventoryUI` will hold a `List<ItemData>` and look up icons by ID

---

## Step 4: Scene / Hierarchy Setup
- Parent panel: `PlayerStatsPanel` (under Canvas)
  - `StatsTextArea` — vertical layout of numerical TextMeshPro labels
    - Attach `PlayerStatsUI.cs`
  - `InventoryGridArea` — GridLayoutGroup for item slots
    - Attach `PlayerInventoryUI.cs`
- Panel starts active; optional Tab-toggle later

---

## Step 5: Keep PlayerUIController as Live HUD + Add Input Toggle
**Do NOT remove `PlayerUIController.cs`.** It is the live in-game HUD (health/gas bars).

- Update `PlayerUIController.cs` to respond to a new Input System action (e.g. `StatsPanel` or `Tab`)
- Add a `public GameObject statsPanel` reference pointing to the `PlayerStatsPanel`
- On key press, toggle `statsPanel.SetActive(!statsPanel.activeSelf)`
- The HUD bars stay visible at all times; the full numerical stats + inventory panel opens/closes on demand

### New Input Action
- **Action map**: `Player` (already exists in `InputSystem_Actions.inputactions`)
- **Action name**: `StatsPanel` or `Inventory` (new binding)
- **Binding**: `Tab` key (or `I` key)
- Add to `PlayerController.cs` or handle directly in `PlayerUIController.cs`

### Implementation in PlayerUIController.cs
```csharp
public GameObject statsPanel; // assign in Inspector

void Update() {
    if (stats != null) {
        // existing bar logic...
    }

    // Toggle stats panel with input
    if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame) {
        if (statsPanel != null) statsPanel.SetActive(!statsPanel.SetActive());
    }
}
```

---

## Step 6: Cleanup
- `PlayerHUD.cs` — keep as-is (it shows on-screen hotbar + coins; different from the full stats panel)

---

## Design Decisions

| Decision | Default |
|---|---|
| Stats display format | `"Label: value"` numerical text |
| Inventory slot count | 12 |
| Item lookup | ScriptableObject `List<ItemData>` |
| Layout | Stats text block on top, inventory grid below |
| Separate scripts | `PlayerStatsUI.cs` + `PlayerInventoryUI.cs` (clean separation) |
| Live HUD | `PlayerUIController.cs` kept, bars always visible |
| Toggle key | Tab (or I) to open/close full stats + inventory panel |

---

## Risks / Verify
1. Confirm `PlayerRuntimeStats` fields are `public` and match what `PlayerStatsUI` needs (they are — confirmed)
2. Confirm `InventorySystem.GetAllItems()` returns `Dictionary<string, int>` (it does)
3. Check if any existing item slot prefab exists in `Assets/UI/Player/` before creating one
4. Verify `InputSystem_Actions.inputactions` has a `Player` action map we can extend
