using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "AI/Enemy Stats")]
public class EnemyStats : ScriptableObject {
    [Header("General")]
    public string enemyName;
    public float health = 100f;

    [Header("Damage")]
    public float contactDamage = 10f;
    public float attackDamage = 15f;
    public float rangedDamage = 20f;

    [Header("Knockback")]
    public float knockbackForce = 8f;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float jumpForce = 7f;
    public float jumpInterval = 2f;

    [Header("Ranged Attack")]
    public float projectileSpeed = 10f;
    public float attackCooldown = 2f;

    [Header("Detection")]
    public float detectionRange = 6f;
    public float chaseRange = 10f;
    public float attackRange = 1.5f;
    public float rangedAttackRange = 8f;

    [Header("Behavior")]
    public bool canJump = true;
    public bool canAttack = true;
    public bool canDoRangedAttack = false;
    public bool isAggressive = true;
}
