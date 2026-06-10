using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PlayerInventoryUI : MonoBehaviour {
    [Header("References")]
    public InventorySystem inventory;

    [Header("Slot Settings")]
    public GameObject slotPrefab;
    public Transform gridParent;
    public int maxSlots = 12;
    public List<ItemData> itemDatabase;

    private List<GameObject> slots = new List<GameObject>();
    private Dictionary<string, ItemData> lookup;

    void Start() {
        DetectActivePlayer();
        BuildLookup();
        InstantiateSlots();
    }

    void BuildLookup() {
        lookup = new Dictionary<string, ItemData>();
        if (itemDatabase == null) return;
        foreach (var data in itemDatabase) {
            if (data != null && !string.IsNullOrEmpty(data.itemID) && !lookup.ContainsKey(data.itemID)) {
                lookup.Add(data.itemID, data);
            }
        }
    }

    void InstantiateSlots() {
        if (slotPrefab == null || gridParent == null) return;
        for (int i = 0; i < maxSlots; i++) {
            GameObject slot = Instantiate(slotPrefab, gridParent);
            slot.SetActive(true);
            slots.Add(slot);
        }
    }

    void DetectActivePlayer() {
        if (inventory == null) {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) {
                inventory = playerObj.GetComponent<InventorySystem>();
                Debug.Log("PlayerInventoryUI linked to player: " + playerObj.name);
            } else {
                Debug.LogWarning("PlayerInventoryUI could not find Player prefab!");
            }
        }
    }

    void Update() {
        if (inventory == null || slots.Count == 0) return;

        Dictionary<string, int> items = inventory.GetAllItems();
        List<string> keys = new List<string>(items.Keys);

        for (int i = 0; i < slots.Count; i++) {
            if (i < keys.Count) {
                string id = keys[i];
                int count = items[id];

                if (lookup != null && lookup.TryGetValue(id, out ItemData data)) {
                    SetSlot(slots[i], data.icon, count, data.displayName);
                } else {
                    SetSlot(slots[i], null, count, id);
                }
            } else {
                SetSlot(slots[i], null, 0, string.Empty);
            }
        }
    }

    void SetSlot(GameObject slot, Sprite icon, int count, string name) {
        Image img = slot.GetComponent<Image>();
        if (img != null) {
            img.sprite = icon;
            img.color = icon != null ? Color.white : new Color(1f, 1f, 1f, 0.2f);
        }

        TextMeshProUGUI countText = slot.GetComponentInChildren<TextMeshProUGUI>();
        if (countText != null) {
            countText.text = count > 0 ? count.ToString() : string.Empty;
        }

        slot.name = string.IsNullOrEmpty(name) ? "EmptySlot" : $"{name} (x{count})";
    }
}
