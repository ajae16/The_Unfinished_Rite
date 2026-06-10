using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable {
    public string itemID;   // e.g. "Cloth", "Alcohol", "Gas"
    public int amount = 1;

    public void Interact(GameObject player) {
        InventorySystem inventory = player.GetComponent<InventorySystem>();
        if (inventory != null) {
            inventory.AddItem(itemID, amount);
            Debug.Log($"Picked up {amount} {itemID}");
            Destroy(gameObject); // remove item from world
        } else {
            Debug.LogWarning("No InventorySystem found on player!");
        }
    }
}