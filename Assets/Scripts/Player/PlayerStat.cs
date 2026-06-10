using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Player/Stats")]
public class PlayerStats : ScriptableObject {
    [Header("Health")]
    public int maxHealth = 100;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float crouchSpeed = 0.8f;
    public float jumpForce = 10f;
    public float climbSpeed = 4f;

    [Header("Combat")]
    public int attackDamage = 20;
    public float attackLockTime = 0.5f;

    [Header("Lamp")]
    public float maxGas = 100f;
    public float gasDrainRate = 1f;

    [Header("Currency")]
    public int copperCoins = 0;
    public int silverCoins = 0;
    public int goldCoins = 0;

}