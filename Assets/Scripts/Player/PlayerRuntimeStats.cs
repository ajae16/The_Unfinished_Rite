using UnityEngine;

public class PlayerRuntimeStats : MonoBehaviour {
    [Header("Reference to base stats")]
    public PlayerStats baseStats;

    public int maxHealth;
    public int currentHealth;

    public float moveSpeed;
    public float crouchSpeed;
    public float jumpForce;
    public float climbSpeed;

    public int attackDamage;
    public float attackLockTime;

    public float maxGas;
    public float currentGas;
    public float gasDrainRate;

    public int copperCoins;
    public int silverCoins;
    public int goldCoins;

    public int currentSaveSlot = 1;

    [Header("Upgrade Counters")]
    public int maxHealthUpgrades;
    public int maxGasUpgrades;
    public int attackDamageUpgrades;
    public int gasDrainRateUpgrades;

    void Awake() {
        maxHealth = baseStats.maxHealth;
        currentHealth = baseStats.maxHealth;

        moveSpeed = baseStats.moveSpeed;
        crouchSpeed = baseStats.crouchSpeed;
        jumpForce = baseStats.jumpForce;
        climbSpeed = baseStats.climbSpeed;

        attackDamage = baseStats.attackDamage;
        attackLockTime = baseStats.attackLockTime;

        maxGas = baseStats.maxGas;
        currentGas = baseStats.maxGas;
        gasDrainRate = baseStats.gasDrainRate;

        copperCoins = baseStats.copperCoins;
        silverCoins = baseStats.silverCoins;
        goldCoins = baseStats.goldCoins;
    }

    public void AddCopper(int amount) {
        copperCoins += amount;
        NormalizeCurrency();
    }

    public void AddSilver(int amount) {
        silverCoins += amount;
        NormalizeCurrency();
    }

    public void AddGold(int amount) {
        goldCoins += amount;
    }

    private void NormalizeCurrency() {
        if (copperCoins >= 100) {
            silverCoins += copperCoins / 100;
            copperCoins %= 100;
        }
        if (silverCoins >= 100) {
            goldCoins += silverCoins / 100;
            silverCoins %= 100;
        }
    }

    private int ToCopperTotal() {
        return copperCoins + silverCoins * 100 + goldCoins * 10000;
    }

    private void FromCopperTotal(int totalCopper) {
        goldCoins = totalCopper / 10000;
        silverCoins = (totalCopper % 10000) / 100;
        copperCoins = totalCopper % 100;
    }

    public bool HasEnoughCoins(int c, int s, int g) {
        int costCopper = c + s * 100 + g * 10000;
        return ToCopperTotal() >= costCopper;
    }

    public void SpendCoins(int c, int s, int g) {
        int costCopper = c + s * 100 + g * 10000;
        int totalCopper = ToCopperTotal();
        totalCopper -= costCopper;
        if (totalCopper < 0) totalCopper = 0;
        FromCopperTotal(totalCopper);
    }
}
