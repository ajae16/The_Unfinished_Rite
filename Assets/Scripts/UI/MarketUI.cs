using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class MarketUI : MonoBehaviour {
    [Header("References")]
    public PlayerRuntimeStats stats;
    public GameObject panel;

    [Header("Upgrades")]
    public List<UpgradeEntry> upgrades;

    [Header("UI Roots")]
    public Transform upgradesContainer;

    private List<GameObject> upgradeRows = new List<GameObject>();

    void Start() {
        DetectActivePlayer();
        BuildRows();
        RefreshUpgrades();
    }

    void DetectActivePlayer() {
        if (stats == null) {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) {
                stats = playerObj.GetComponent<PlayerRuntimeStats>();
            }
        }
    }

    void BuildRows() {
        if (upgradesContainer == null || upgrades.Count == 0) return;

        foreach (var entry in upgrades) {
            GameObject row = new GameObject(entry.label + "Row");
            row.transform.SetParent(upgradesContainer, false);

            HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childForceExpandWidth = false;
            layout.childAlignment = TextAnchor.MiddleLeft;

            TextMeshProUGUI label = CreateText(row, entry.label, 100);
            TextMeshProUGUI levelText = CreateText(row, "", 60);
            TextMeshProUGUI costText = CreateText(row, "", 80);
            Button buyButton = CreateButton(row, "Buy");

            int index = upgrades.IndexOf(entry);
            buyButton.onClick.AddListener(() => BuyUpgrade(index));

            upgradeRows.Add(row);
        }
    }

    TextMeshProUGUI CreateText(GameObject parent, string text, int width) {
        GameObject go = new GameObject(text + "Text");
        go.transform.SetParent(parent.transform, false);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 18;
        tmp.color = Color.white;

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minWidth = width;
        le.preferredWidth = width;

        return tmp;
    }

    Button CreateButton(GameObject parent, string label) {
        GameObject go = new GameObject(label + "Btn");
        go.transform.SetParent(parent.transform, false);

        Button btn = go.AddComponent<Button>();
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 16;
        tmp.color = Color.white;

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minWidth = 80;
        le.preferredWidth = 80;

        return btn;
    }

    public void TogglePanel() {
        if (panel != null) {
            bool isActive = !panel.activeSelf;
            panel.SetActive(isActive);
            if (isActive) RefreshUpgrades();
        }
    }

    public void RefreshUpgrades() {
        if (stats == null || upgrades == null || upgradeRows.Count != upgrades.Count) return;

        for (int i = 0; i < upgrades.Count; i++) {
            UpgradeEntry entry = upgrades[i];
            int purchased = GetUpgradeCount(entry);
            int cost = GetUpgradeCost(entry, purchased);
            bool atMax = entry.maxLevel > 0 && purchased >= entry.maxLevel;
            bool canAfford = stats.HasEnoughCoins(cost, 0, 0);

            Transform row = upgradeRows[i].transform;
            TextMeshProUGUI levelText = row.GetChild(1).GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI costText = row.GetChild(2).GetComponent<TextMeshProUGUI>();
            Button buyButton = row.GetChild(3).GetComponent<Button>();

            levelText.text = $"Lv {purchased}" + (atMax ? " (MAX)" : "");
            costText.text = atMax ? "—" : $"{cost} c";
            buyButton.interactable = !atMax && canAfford;
        }
    }

    int GetUpgradeCount(UpgradeEntry entry) {
        if (entry.label.Contains("HP") || entry.label.Contains("Health")) return stats.maxHealthUpgrades;
        if (entry.label.Contains("Gas")) return stats.maxGasUpgrades;
        if (entry.label.Contains("Attack")) return stats.attackDamageUpgrades;
        if (entry.label.Contains("Efficiency") || entry.label.Contains("Drain")) return stats.gasDrainRateUpgrades;
        return 0;
    }

    void SetUpgradeCount(UpgradeEntry entry, int value) {
        if (entry.label.Contains("HP") || entry.label.Contains("Health")) stats.maxHealthUpgrades = value;
        if (entry.label.Contains("Gas") && !entry.label.Contains("Drain")) stats.maxGasUpgrades = value;
        if (entry.label.Contains("Attack")) stats.attackDamageUpgrades = value;
        if (entry.label.Contains("Efficiency") || entry.label.Contains("Drain")) stats.gasDrainRateUpgrades = value;
    }

    int GetUpgradeCost(UpgradeEntry entry, int purchased) {
        return entry.baseCost + (purchased * entry.baseIncrement);
    }

    public void BuyUpgrade(int index) {
        if (stats == null || index < 0 || index >= upgrades.Count) return;

        UpgradeEntry entry = upgrades[index];
        int purchased = GetUpgradeCount(entry);
        if (entry.maxLevel > 0 && purchased >= entry.maxLevel) return;

        int cost = GetUpgradeCost(entry, purchased);
        if (!stats.HasEnoughCoins(cost, 0, 0)) return;

        stats.SpendCoins(cost, 0, 0);
        SetUpgradeCount(entry, purchased + 1);
        ApplyUpgrade(entry);
        RefreshUpgrades();
        Debug.Log($"Purchased {entry.label} (Lv {purchased + 1}) for {cost} copper");
    }

    void ApplyUpgrade(UpgradeEntry entry) {
        if (entry.label.Contains("HP") || entry.label.Contains("Health")) {
            stats.maxHealth += entry.baseIncrement;
            if (stats.currentHealth > stats.maxHealth) stats.currentHealth = stats.maxHealth;
        }
        if (entry.label.Contains("Gas") && !entry.label.Contains("Drain")) {
            stats.maxGas += entry.baseIncrement;
            if (stats.currentGas > stats.maxGas) stats.currentGas = stats.maxGas;
        }
        if (entry.label.Contains("Attack")) {
            stats.attackDamage += entry.baseIncrement;
        }
        if (entry.label.Contains("Efficiency") || entry.label.Contains("Drain")) {
            stats.gasDrainRate = Mathf.Max(0.1f, stats.gasDrainRate - entry.baseIncrement);
        }
    }
}

[System.Serializable]
public class UpgradeEntry {
    public string label;
    public int baseCost;
    public int baseIncrement;
    public int maxLevel;
}
