using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour {
    private Dictionary<string, int> items = new Dictionary<string, int>();

    public void AddItem(string itemID, int amount = 1) {
        if (!items.ContainsKey(itemID)) items[itemID] = 0;
        items[itemID] += amount;
        Debug.Log($"Picked up {amount} {itemID}. Total: {items[itemID]}");
    }

    public bool HasItem(string itemID, int count) {
        return items.ContainsKey(itemID) && items[itemID] >= count;
    }

    public void RemoveItem(string itemID, int count) {
        if (HasItem(itemID, count)) {
            items[itemID] -= count;
            Debug.Log($"Removed {count} {itemID}. Remaining: {items[itemID]}");
        }
    }

    // helpers
    public Dictionary<string, int> GetAllItems() {
    return new Dictionary<string, int>(items);
    }

    public void ClearAllItems() {
        items.Clear();
    }

}