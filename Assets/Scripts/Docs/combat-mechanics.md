# Combat Mechanics Implementation

## Overview
This document describes the sword combat mechanics and enemy AI knockback system implemented in The Unfinished Rite.

## Sword Mechanics (Player/SwordMechanics.cs)

### Features
- **Hitbox Activation**: Collider enabled for 0.2 seconds during attack window
- **Knockback**: Enemies receive knockback force when hit by sword
- **Destructible Objects**: Sword can destroy objects implementing `IDestructible`

### Configuration
- `knockbackForce` (float, default: 8f): Force applied to enemies when hit

## Enemy AI Attack (EnemyScript/GroundEnemyMovement.cs, EnemyScript/SlimeEnemyMovement.cs)

### Features
- **Melee Attack**: Enemies deal damage when entering attack range
- **Contact Damage**: Enemies deal damage on collision with player
- **Knockback**: Player receives knockback force when hit by enemy
- **Hit Blink Effect**: Enemies blink semi-transparent when damaged (2 seconds total)

### Knockback Direction
- Horizontal: Away from attacker
- Vertical: Upward (y: 0.5f) for a slight lift

## Player Health (Player/PlayerHealth.cs)

### Features
- **Knockback Reception**: Receives knockback force from enemy attacks
- **Hit Blink Effect**: Player sprite blinks semi-transparent (alpha: 0.3f) for 2 seconds when hit
  - 10 cycles of 0.1s transparent / 0.1s opaque

### Configuration
- `knockbackForce` (float, default: 10f): Multiplier for knockback received

## Enemy Stats (EnemyScript/EnemyStat.cs)

### Knockback Field
```csharp
[Header("Knockback")]
public float knockbackForce = 8f;
```
Configure per enemy type via ScriptableObject asset.

## IDamageable Interface (Interfaces/IDamageable.cs)

```csharp
public interface IDamageable {
    void TakeDamage(int amount, Vector2 knockback = default);
}
```

All damageable entities must implement this interface with the optional knockback parameter.

## Usage Notes

1. Add `SwordMechanics` component to sword GameObject with a Collider2D set as trigger
2. Enemy prefabs should have `EnemyStats` asset assigned
3. Enemy prefabs need SpriteRenderer for hit effect to work
4. Player prefab needs SpriteRenderer and Rigidbody2D for full functionality