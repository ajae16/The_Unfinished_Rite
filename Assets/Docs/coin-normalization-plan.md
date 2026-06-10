# Plan: Centralize Coin Logic in PlayerRuntimeStats + Add Coin Float Animation

## Overview
Move all currency methods from `PlayerStat.cs` (ScriptableObject blueprint) into `PlayerRuntimeStats` (runtime MonoBehaviour), update `Coin.cs` to use the new centralized helpers, and add a subtle floating/bobbing animation to coin pickups.

---

## Step 1: Add currency methods to `PlayerRuntimeStats`
**File**: `Assets/Scripts/Player/PlayerRuntimeStats.cs`

Add these methods (copy from `PlayerStat.cs`):
```csharp
private int ToCopperTotal() { ... }
private void FromCopperTotal(int totalCopper) { ... }
public bool HasEnoughCoins(int c, int s, int g) { ... }
public void SpendCoins(int c, int s, int g) { ... }
public void AddCopper(int amount) { ... }
public void AddSilver(int amount) { ... }
public void AddGold(int amount) { ... }
private void NormalizeCurrency() { ... }
```

`AddCopper/AddSilver/AddGold` must call `NormalizeCurrency()` after adding so excess copper rolls into silver, excess silver rolls into gold.

---

## Step 2: Update `Coin.cs` to use runtime helpers
**File**: `Assets/Scripts/Objects/Coin.cs`

Replace direct field mutations:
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

This guarantees every pickup auto-normalizes.

---

## Step 3: Add float animation to `Coin.cs`
**File**: `Assets/Scripts/Objects/Coin.cs`

Add a gentle floating/bobbing effect so coins feel lively in the world:

```csharp
[Header("Float Animation")]
public float floatAmplitude = 0.2f;   // how high/low it moves
public float floatFrequency = 2f;     // how fast it bobs
private Vector3 startPos;

void Start() {
    startPos = transform.position;
}

void Update() {
    if (startPos != Vector3.zero) {
        float y = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = startPos + new Vector3(0, y, 0);
    }
}
```

Optional: add a slow rotation (`transform.Rotate(0, 0, 90 * Time.deltaTime)`) for extra polish.

---

## Step 4: Clean up `PlayerStat.cs`
**File**: `Assets/Scripts/Player/PlayerStat.cs`

After verifying `PlayerRuntimeStats` has all currency methods, remove the duplicate currency helpers from `PlayerStat.cs` (or comment them out). `PlayerStat` is a static blueprint — it should not contain runtime mutation logic.

---

## Design Decisions
| Decision | Default |
|---|---|
| Currency owner | `PlayerRuntimeStats` (runtime), not `PlayerStat` (SO) |
| Normalization | Automatic via `AddCopper/AddSilver/AddGold` → `NormalizeCurrency` |
| Direct field access | Disallowed for coins — all mutations go through methods |
| Float animation | Sine-wave bob on Y axis, adjustable amplitude/frequency in Inspector |
| Rotation | Optional slow Z-rotation for visual flair |

---

## Risks / Verify
1. Ensure no other scripts directly write `stats.copperCoins += ...` outside of `Coin.cs` — search for `copperCoins +=` or `silverCoins +=` or `goldCoins +=`
2. `PlayerRuntimeStats.Awake()` still initializes coins from `baseStats` — that is fine, those are starting values only
3. `SaveManager` already reads/writes coin fields directly — that is fine because it serializes the final values, not the mutation logic
4. Float animation uses `startPos` captured on `Start()` — ensure the coin is not moving via other scripts (e.g. physics) or the bob will offset incorrectly
