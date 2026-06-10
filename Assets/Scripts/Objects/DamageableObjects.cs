using UnityEngine;

public class ObjectHealth : MonoBehaviour, IDamageable {
    [Header("Health Settings")]
    public int maxHealth = 50;
    private int currentHealth;
    public LootDrop lootDrop;

    void Start() {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount, Vector2 knockback = default) {
        currentHealth -= amount;
        Debug.Log(gameObject.name + " took damage. Current health: " + currentHealth);

        if (currentHealth <= 0) {
            Die();
        }
    }

    private void Die() {
        Debug.Log(gameObject.name + " destroyed!");
        if (lootDrop != null) {
            lootDrop.DropLoot();
        }
        Destroy(gameObject);
    }
}