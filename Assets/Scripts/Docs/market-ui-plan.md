# Plan: Market UI

## Overview
Add a `MarketUI.cs` panel where the player spends coins to upgrade max HP, max gas, attack damage, and gas drain rate. Purchases modify `PlayerRuntimeStats` directly so they persist through the existing save/load system. Market is accessed via left-click on a world `MarketStall` object using the existing `PlayerController.TryAttackOrInteract()` → `InteractionModule.InteractAtMouse()` flow.

---

## Step 1: Move currency logic to `PlayerRuntimeStats` + add purchase tracking
**Files**: `Assets/Scripts/Player/PlayerRuntimeStats.cs`, `Assets/Scripts/Player/PlayerStat.cs`

Move ALL currency methods from `PlayerStat.cs` (the ScriptableObject) onto `PlayerRuntimeStats` (the runtime MonoBehaviour):
- `ToCopperTotal()` — converts G/S/C to a single copper value
- `FromCopperTotal(int totalCopper)` — converts back to G/S/C
- `NormalizeCurrency()` — converts excess copper→silver, excess silver→gold
- `HasEnoughCoins(int c, int s, int g)` — returns bool
- `SpendCoins(int c, int s, int g)` — deducts coins (clamp to 0)
- `AddCopper(int amount)` — adds copper and normalizes
- `AddSilver(int amount)` — adds silver and normalizes
- `AddGold(int amount)` — adds gold

Add purchase tracking:
```csharp
public int maxHealthUpgrades;
public int maxGasUpgrades;
public int attackDamageUpgrades;
public int gasDrainRateUpgrades;
```

**Why**: `PlayerStat` is a static blueprint (ScriptableObject). Runtime coin mutations must live on `PlayerRuntimeStats`, which is what `SaveManager` reads/writes. Normalization also belongs here because it depends on current runtime counts.

After moving, `PlayerStat.cs` currency helpers can be removed (or left commented out as dead code).

---

## Step 2: Update `Coin.cs` to use runtime coin helpers
**File**: `Assets/Scripts/Objects/Coin.cs`

Replace direct field mutation:
```csharp
// OLD:
stats.copperCoins += amount;
stats.silverCoins += amount;
stats.goldCoins += amount;

// NEW:
stats.AddCopper(amount);
stats.AddSilver(amount);
stats.AddGold(amount);
```

This ensures every coin pickup auto-normalizes (e.g., 100 copper becomes 1 silver).

---

## Step 3: Create `UpgradeEntry` data (Option A — hardcoded in `MarketUI`)
**File**: `Assets/Scripts/UI/MarketUI.cs`

```csharp
[System.Serializable]
public class UpgradeEntry {
    public string label;            // "Max HP"
    public int baseCost;            // cost in copper
    public int baseIncrement;       // stat increase per purchase
    public int maxLevel;            // purchase limit (0 = unlimited)
}
```

`MarketUI` holds a `List<UpgradeEntry>`.

---

## Step 4: Implement `MarketUI.cs`
**File**: `Assets/Scripts/UI/MarketUI.cs` (currently empty)

### Serialized Fields
- `PlayerRuntimeStats stats` (auto-detected)
- `GameObject panel` — root market panel (starts inactive)
- `List<UpgradeEntry> upgrades`
- UI per upgrade (serialized arrays or generated dynamically):
  - `TextMeshProUGUI` for label, level, cost
  - `Button` to purchase

### Behavior
- `Start()` / `OnEnable()`: detect player, refresh all upgrade displays
- `RefreshUpgrades()`:
  - For each upgrade, read purchase count from `stats` (e.g. `stats.maxHealthUpgrades`)
  - Calculate current level and next cost
  - Update UI text
  - Disable button if player cannot afford or reached `maxLevel`
- `BuyUpgrade(int index)`:
  1. Check `stats.HasEnoughCoins(costCopper, 0, 0)`
  2. If yes, call `stats.SpendCoins(...)`
  3. Apply the stat bump
  4. Increment the corresponding counter on `stats` (e.g. `stats.maxHealthUpgrades++`)
  5. Refresh UI
  6. Log purchase
- `TogglePanel()` — opens/closes the market panel

### Stat Mapping (4 upgrades)
| Label | Stat to modify | Increment | Base cost | Max level | Counter field on stats |
|---|---|---|---|---|---|
| Max HP | `maxHealth` | +20 HP | 50 copper | 10 | `maxHealthUpgrades` |
| Max Gas | `maxGas` | +20 gas | 75 copper | 10 | `maxGasUpgrades` |
| Attack | `attackDamage` | +5 dmg | 100 copper | 10 | `attackDamageUpgrades` |
| Gas Efficiency | `gasDrainRate` | -0.1/s | 80 copper | 10 | `gasDrainRateUpgrades` |

**Gas drain floor**: clamp to `0.1f` minimum so lamp never lasts forever.

---

## Step 5: Market access — left-click via existing `TryAttackOrInteract()` flow
### How it works
- `PlayerController.TryAttackOrInteract()` calls `interactionModule.InteractAtMouse(gameObject)` first
- `InteractAtMouse` raycasts from mouse position, finds `IInteractable` components within `interactRange`
- If it hits a `MarketStall`, the stall opens the market

### New component: `MarketStall.cs`
**File**: `Assets/Scripts/Objects/MarketStall.cs`

```csharp
public class MarketStall : MonoBehaviour, IInteractable {
    public MarketUI marketUI;

    public void Interact(GameObject player) {
        if (marketUI != null) {
            marketUI.TogglePanel();
        }
    }
}
```

### Layer setup
- Create a new `Market` layer (or reuse `Interactable` if one exists)
- Add `Market` layer to `InteractionModule.interactableLayerMasks` in the Inspector
- Assign `MarketStall` component to the world market object

### No new input bindings
- Left-click on the market stall triggers `InteractAtMouse` → `MarketStall.Interact()` → `MarketUI.TogglePanel()`
- No right-click, no `InputSystem_Actions` changes needed

### Close behavior
- Market panel has a close button that calls `marketUI.TogglePanel()`
- Optional: close when player walks out of `interactRange` (requires `MarketUI` to track distance)

---

## Step 6: Scene / Hierarchy Setup
- World object: `MarketStall` (with Collider2D on Market layer)
  - Attach `MarketStall.cs`
  - Assign `MarketUI` reference
- UI Panel: `MarketPanel` (under Canvas)
  - Contains upgrade rows (label + level + cost + buy button)
  - Close button
  - Attach `MarketUI.cs`
- Panel starts inactive

---

## Step 7: Update `SaveManager` to persist upgrade counts
**File**: `Assets/Scripts/SaveScript/SaveManager.cs`

### In `PlayerSaveData` (Serializable class)
Add:
```csharp
public int maxHealthUpgrades;
public int maxGasUpgrades;
public int attackDamageUpgrades;
public int gasDrainRateUpgrades;
```

### In `SaveGame()` method
Add:
```csharp
data.maxHealthUpgrades = runtimeStats.maxHealthUpgrades;
data.maxGasUpgrades = runtimeStats.maxGasUpgrades;
data.attackDamageUpgrades = runtimeStats.attackDamageUpgrades;
data.gasDrainRateUpgrades = runtimeStats.gasDrainRateUpgrades;
```

### In `ApplyPendingData()` method
Add:
```csharp
runtimeStats.maxHealthUpgrades = pendingData.maxHealthUpgrades;
runtimeStats.maxGasUpgrades = pendingData.maxGasUpgrades;
runtimeStats.attackDamageUpgrades = pendingData.attackDamageUpgrades;
runtimeStats.gasDrainRateUpgrades = pendingData.gasDrainRateUpgrades;
```

---

## Design Decisions

| Decision | Default |
|---|---|
| Upgrade data location | Hardcoded `List<UpgradeEntry>` in `MarketUI` |
| Upgrade cost currency | Copper only (simplifies math) |
| Max level per upgrade | 10 (adjustable per entry) |
| Market access | Left-click on `MarketStall` world object via existing `InteractAtMouse` |
| Purchase tracking | Stored on `PlayerRuntimeStats`, saved/loaded by `SaveManager` |
| Coin normalization | Centralized in `PlayerRuntimeStats` via `AddCopper/AddSilver/AddGold` + `NormalizeCurrency` |
| Panel behavior | Start inactive, toggle open/close, no time pause |
| Full heal on load | Yes (keep existing SaveManager behavior) |

---

## Risks / Verify
1. `InteractAtMouse` raycasts from mouse position — if the market stall is behind another object on a higher-priority layer, it might not register. Ensure market layer order is appropriate.
2. `gasDrainRate` floor of 0.1f prevents infinite lamp
3. `PlayerRuntimeStats` gains 4 new int fields + 8 coin helper methods — straightforward
4. `SaveManager` needs 4 new fields in `PlayerSaveData` + save/load logic
5. `InteractionModule` iterates `interactableLayerMasks` — user must add the market layer to this array in Inspector
6. `Coin.cs` must be updated to call `AddCopper/AddSilver/AddGold` instead of direct field mutation
