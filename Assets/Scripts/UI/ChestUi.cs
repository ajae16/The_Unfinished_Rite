/*using UnityEngine;

public class ChestUI : MonoBehaviour {
    public GameObject chestPanel; // assign a UI panel prefab
    private ChestLoot currentChest;
    private GameObject currentPlayer;

    public void ShowContents(ChestLoot chest, GameObject player) {
        currentChest = chest;
        currentPlayer = player;

        chestPanel.SetActive(true);

        // TODO: populate UI with chest.itemIDs + chest.itemAmounts
        // Example: loop through and create UI text/buttons
    }

    public void OnTakeAll() {
        if (currentChest != null && currentPlayer != null) {
            currentChest.TransferLoot(currentPlayer); 
            chestPanel.SetActive(false);
        }
    }

    public void OnClose() {
        chestPanel.SetActive(false);
    }
}*/