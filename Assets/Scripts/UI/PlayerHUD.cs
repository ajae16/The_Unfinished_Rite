using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour {
    [Header("References")]
    public InventorySystem inventory;
    public PlayerRuntimeStats stats;

    [Header("UI Elements")]
    public TextMeshProUGUI healItemText;
    public Image healIcon;
    public TextMeshProUGUI gasItemText;
    public Image gasIcon;
    [Header("Coin Display")]
    public TextMeshProUGUI goldCoinText;
    public Image goldCoinIcon;
    public TextMeshProUGUI silverCoinText;
    public Image silverCoinIcon;
    public TextMeshProUGUI copperCoinText;
    public Image copperCoinIcon;
    
    [Header("Item IDs")]
    public string healItemID = "Cloth0"; // match Action script
    public string gasItemID = "BottleOfGas";     // match Action script

    void Start() {
        DetectActivePlayer();
        if (stats == null) {
            Debug.LogWarning("PlayerHUD could not find PlayerRuntimeStats reference!");
        }
    }

    public void DetectActivePlayer() {
        if (stats == null) {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) {
                stats = playerObj.GetComponent<PlayerRuntimeStats>();
                inventory = playerObj.GetComponent<InventorySystem>();
                Debug.Log("PlayerHUD linked to player: " + playerObj.name);
            } else {
                Debug.LogWarning("PlayerHUD could not find Player prefab!");
            }
        }
    }
    void Update() {
        if (inventory != null) {
            int healCount = inventory.HasItem(healItemID, 1) ? inventory.GetAllItems()[healItemID] : 0;
            int gasCount = inventory.HasItem(gasItemID, 1) ? inventory.GetAllItems()[gasItemID] : 0;

            if (healItemText != null) healItemText.text = $": {healCount}";
            if (gasItemText != null) gasItemText.text = $": {gasCount}";
        }

        if (stats != null) {
            if (goldCoinText != null){
                goldCoinText.text = $": {stats.goldCoins}";
            }
            if (silverCoinText != null){
                silverCoinText.text = $": {stats.silverCoins}";
            }
            if (copperCoinText != null){
                copperCoinText.text = $": {stats.copperCoins}";
            }
        }
    }
}
  