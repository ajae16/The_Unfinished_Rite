# Chest Loot & Audio System Refactor Plan

## 1. ChestLoot.cs - Open Animation & Per-Item Drop Count

### Changes:
- Add `openAnimationTrigger` string field and trigger animator on open
- Add `openChestClip` AudioClip for chest opening sound
- Modify `LootEntry` to include `minDropCount` and `maxDropCount` instead of global `maxDropCount`
- In `OpenChest()`, trigger animation/sound before dropping loot

### Implementation Details:
```csharp
[Header("Animation & Audio")]
[SerializeField] private string openAnimationTrigger = "Open";
[SerializeField] private AudioClip openChestClip;
[SerializeField] private float openVolume = 1f;

[System.Serializable]
public class LootEntry {
    public GameObject itemPrefab;
    public ItemRarity rarity;
    public float weight = 1f;
    [Range(1, 10)] public int minDropCount = 1;
    [Range(1, 10)] public int maxDropCount = 1;
}
```

## 2. Audio System Refactor - SFX ScriptableObject

### Create: Audio/SFXDefinition.cs
- ScriptableObject with `[CreateAssetMenu(fileName = "SFX", menuName = "Characters/SFX")]`
- Contains `List<AudioClip>` for multiple clips per category
- Optional `randomPitchRange` for variety
- Static `GetRandomClip()` method to pick random clip from list

### Create: Audio/CharacterAudioProfile.cs
- ScriptableObject with audio categories (walk, attack, hurt, death, jump, etc.)
- Each category references an SFXDefinition
- Shared by Player and Enemies for consistent audio management

### Modify AudioManager:
- Add `PlaySFX(AudioClip[] clips, float volume = 1f)` overload for array support

## 3. Enemy Audio Integration

**GroundEnemyMovement.cs:**
- Add `CharacterAudioProfile` reference
- Integrate into `Attack()` method for attack sounds
- Integrate into `TakeDamage()` method for hurt sounds
- Integrate into `Die()` method for death sounds

**LongRangeGroundEnemy.cs:**
- Add `CharacterAudioProfile` reference
- Integrate into `Patrol()`, `Chase()` for walk/run sounds
- Integrate into `RangedAttack()` for attack sounds
- Integrate into `TakeDamage()` for hurt sounds
- Integrate into `Die()` for death sounds

**SlimeEnemyMovement.cs:**
- Add `CharacterAudioProfile` reference
- Integrate into `JumpPatrol()`, `JumpTowardPlayer()` for jump sounds
- Integrate into `TakeDamage()` for hurt sounds
- Integrate into `Die()` for death sounds

## 4. Player Audio Integration

**PlayerController.cs:**
- Replace single `attackBarkClip` with `SFXDefinition attackClips` reference
- Use `SFXDefinition.GetRandomClip()` for randomization

**PlayerHealth.cs:**
- Replace single `deathSoundClip` with `SFXDefinition deathClips` reference
- Add hurt sound in `TakeDamage()` method using `SFXDefinition hurtClips`

## 5. Files Summary

**Modify:**
- Objects/ChestLoot.cs
- Audio/AudioManager.cs
- Player/PlayerController.cs
- Player/PlayerHealth.cs
- EnemyScript/GroundEnemyMovement.cs
- EnemyScript/LongRangeGroundEnemy.cs
- EnemyScript/SlimeEnemyMovement.cs

**Create:**
- Audio/SFXDefinition.cs
- Audio/CharacterAudioProfile.cs
