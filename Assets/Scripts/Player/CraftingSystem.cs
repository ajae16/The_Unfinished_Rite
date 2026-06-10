using UnityEngine;

public class CraftingSystem : MonoBehaviour {
    public InventorySystem inventory;

    public void CraftBandage() {
        if (inventory.HasItem("Cloth", 2) && inventory.HasItem("Alcohol", 1)) {
            inventory.RemoveItem("Cloth", 2);
            inventory.RemoveItem("Alcohol", 1);
            inventory.AddItem("Bandage");
            Debug.Log("Crafted Bandage!");
        }
    }

    public void CraftFuelBottle() {
        if (inventory.HasItem("Bottle", 1) && inventory.HasItem("Fuel", 1)) {
            inventory.RemoveItem("Bottle", 1);
            inventory.RemoveItem("Fuel", 1);
            inventory.AddItem("FuelBottle");
            Debug.Log("Crafted Fuel Bottle!");
        }
    }
}