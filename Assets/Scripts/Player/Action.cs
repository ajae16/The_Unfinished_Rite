using UnityEngine;

public class Action : MonoBehaviour {
    private PlayerHealth playerHealth;
    private LampGas lampGas;
    private InventorySystem inventory;

    [Header("Item IDs")]
    public string healItemID = "Potion";   // item Id for bandage
    public string refillItemID = "Oil";   // item Id for fuel

    [Header("Amounts")]
    public int healAmount = 20;            // how much health to restore
    public float refillAmount = 10f;       // how much gas to restore

    void Awake() {
        playerHealth = GetComponent<PlayerHealth>();
        lampGas = GetComponent<LampGas>();
        inventory = GetComponent<InventorySystem>();
    }

    // Input-driven heal action
    public void PerformHeal() {
        if (playerHealth != null && inventory != null) {
            if (inventory.HasItem(healItemID, 1)) {
                inventory.RemoveItem(healItemID, 1); // consume item
                playerHealth.Heal(healAmount);
                Debug.Log($"Action: Heal performed using {healItemID}.");
            } else {
                Debug.Log("Action: No bandage available to heal!");
            }
        }
    }

    // Input-driven refill action
    public void PerformRefill() {
        if (lampGas != null && inventory != null) {
            if (inventory.HasItem(refillItemID, 1)) {
                inventory.RemoveItem(refillItemID, 1); // consume item
                lampGas.RefillGas(refillAmount);
                Debug.Log($"Action: Refill performed using {refillItemID}.");
            } else {
                Debug.Log("Action: No gas available to refill lamp!");
            }
        }
    }
}
