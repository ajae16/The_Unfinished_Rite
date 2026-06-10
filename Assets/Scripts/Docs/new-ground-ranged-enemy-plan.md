# Plan: New Ground Long-Range Enemy + Shared Improvements

## Overview
Create a new ground-based long-range enemy by copying `GroundEnemyMovement.cs`, add a projectile attack system, implement death transparency fade-out in all enemy scripts.

---

## 1. New Script: `LongRangeGroundEnemy.cs`
- Copy from `GroundEnemyMovement.cs` as the base
- Movement: identical ground patrol/chase behavior from `GroundEnemyMovement`
- **New State additions**: RangedAttack state with cooldown
- **Detection range**: 15 (override in ScriptableObject)
- **Chase range**: 20 (override in ScriptableObject)
- **Attack behavior**: Spawns a straight-line projectile toward the player
- **Attack cooldown**: Read from `stats` (to be added to `EnemyStat.cs`), default 2s
- **Projectile**: Create companion `EnemyProjectile.cs` that:
  - Moves in a straight line at `stats.projectileSpeed` (from `EnemyStat.cs`)
  - Tracks total distance traveled, destroys when > 20 units
  - Deals `rangedDamage` on collision with Player (via `IDamageable`)
- **Range check**: Use `stats.rangedAttackRange` to trigger RangedAttack state
- **Flip behavior**: Face player when attacking (same as `GroundEnemyMovement`)

### Suggested file locations:
- `EnemyScript/LongRangeGroundEnemy.cs`
- `EnemyScript/EnemyProjectile.cs`

---

## 2. EnemyProjectile.cs (new file)
- `MonoBehaviour` with Rigidbody2D (or manual movement via `Translate`)
- Serialized fields: `float speed` (set from enemy on spawn), `float maxDistance = 20f`, `float damage`, `LayerMask targetLayer`
- On spawn, calculate direction toward player (or use enemy's facing direction)
- In `Update()`: move forward, accumulate distance, destroy when `distanceTraveled >= maxDistance`
- On trigger collision with Player: call `player.TakeDamage()`, then destroy self
- Optional: small particle or trail effect on destroy

---

## 3. Death Transparency Fade (modify both existing enemy scripts)

### Files to modify:
- `EnemyScript/SlimeEnemyMovement.cs`
- `EnemyScript/GroundEnemyMovement.cs`

### Changes:
- Replace the current `Die()` method
- New `Die()` behavior:
  1. Set `rb.linearVelocity = Vector2.zero` and `rb.bodyType = RigidbodyType2D.Kinematic`
  2. Disable colliders
  3. Start coroutine `DeathFade()` that lerps `spriteRenderer.color.a` from 1 → 0 over ~1 second
  4. Call `Destroy(gameObject)` when fully transparent
- Keep loot drop and death animation trigger behavior intact

---

## 4. Knockback — Use EnemyStats Only

### Current state:
- `SlimeEnemyMovement.cs` uses `stats.knockbackForce` (ScriptableObject, already inspector-editable)
- `GroundEnemyMovement.cs` uses `stats.knockbackForce` for contact damage, but has a separate `[SerializeField] private float knockbackMultiplier = 1f` for its attack knockback

### Change:
- Remove the manual `knockbackMultiplier` from `GroundEnemyMovement.cs`
- Use `stats.knockbackForce` directly for both contact and attack knockback in `GroundEnemyMovement.cs`
- Both enemies now use the same `knockbackForce` from `EnemyStats` ScriptableObject for all knockback

---

## 5. EnemyStats.cs — Add New Fields

### File to modify:
- `EnemyScript/EnemyStat.cs`

### Add:
- `float projectileSpeed = 10f` — speed of ranged attack projectiles
- `float attackCooldown = 2f` — cooldown between ranged attacks
- `float rangedAttackRange = 8f` already exists — used as trigger distance for RangedAttack state

---

## Implementation Order

1. Modify `EnemyStat.cs` — add `projectileSpeed` and `attackCooldown`
2. Create `EnemyProjectile.cs`
3. Create `LongRangeGroundEnemy.cs` (copy from `GroundEnemyMovement.cs`, add ranged attack using new stats)
4. Modify `GroundEnemyMovement.cs` — remove `knockbackMultiplier`, use `stats.knockbackForce` for attack knockback
5. Modify `SlimeEnemyMovement.cs` — replace `Die()` with fade-out coroutine
6. Modify `GroundEnemyMovement.cs` — replace `Die()` with fade-out coroutine
