using UnityEngine;
using System.Collections.Generic;

public class LootDrop : MonoBehaviour {
    [Header("Loot Settings")]
    public List<LootEntry> possibleItems;   // items with rarity
    public int maxDropCount = 3;            // max items per drop
    public Vector2 dropOffsetRange = new Vector2(0.5f, 0.5f);
    public float dropZPosition = -1f;

    public enum ItemRarity {
        Common,
        Uncommon,
        Rare
    }

    [System.Serializable]
    public class LootEntry {
        public GameObject itemPrefab;   // prefab to spawn
        public ItemRarity rarity;       // rarity tier
        public float weight = 1f;       // relative chance within rarity
    }

    public void DropLoot() {
        int dropCount = Random.Range(1, maxDropCount + 1);

        for (int i = 0; i < dropCount; i++) {
            GameObject prefab = RollItemByRarity();
            if (prefab != null) {
                Vector3 dropPos = transform.position + new Vector3(
                    Random.Range(-dropOffsetRange.x, dropOffsetRange.x),
                    Random.Range(0f, dropOffsetRange.y),
                    0f
                );
                dropPos.z = dropZPosition;
                Instantiate(prefab, dropPos, Quaternion.identity);
            }
        }
    }

    private GameObject RollItemByRarity() {
        float roll = Random.value;
        ItemRarity chosenRarity;

        if (roll < 0.6f) chosenRarity = ItemRarity.Common;       // 60%
        else if (roll < 0.9f) chosenRarity = ItemRarity.Uncommon; // 30%
        else chosenRarity = ItemRarity.Rare;                      // 10%

        List<LootEntry> candidates = possibleItems.FindAll(e => e.rarity == chosenRarity);
        if (candidates.Count == 0) return null;

        float totalWeight = 0f;
        foreach (var entry in candidates) totalWeight += entry.weight;

        float pick = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var entry in candidates) {
            cumulative += entry.weight;
            if (pick <= cumulative) return entry.itemPrefab;
        }

        return candidates[0].itemPrefab; // fallback
    }
}