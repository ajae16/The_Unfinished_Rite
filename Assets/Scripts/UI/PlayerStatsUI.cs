using TMPro;
using UnityEngine;

public class PlayerStatsUI : MonoBehaviour {
    [Header("Health & Gas")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI gasText;

    [Header("Coins")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI silverText;
    public TextMeshProUGUI copperText;

    [Header("Movement")]
    public TextMeshProUGUI moveSpeedText;
    public TextMeshProUGUI jumpForceText;
    public TextMeshProUGUI climbSpeedText;

    [Header("Combat")]
    public TextMeshProUGUI attackDamageText;

    [Header("Character-Specific UI")]
    public GameObject maleUIElements;
    public GameObject femaleUIElements;

    private string currentCharacterName = "";
    private PlayerUiController uiController;

    void OnEnable() {
        uiController = FindObjectOfType<PlayerUiController>();
        if (uiController != null) {
            uiController.OnStatsPanelToggled += HandleStatsPanelOpened;
        }
    }

    void OnDisable() {
        if (uiController != null) {
            uiController.OnStatsPanelToggled -= HandleStatsPanelOpened;
        }
    }

    private void HandleStatsPanelOpened() {
    }

    void Update() {
        RefreshTexts();
    }

    public void RefreshTexts() {
        PlayerRuntimeStats stats = PlayerUiController.GetActivePlayer();
        if (stats == null) return;

        if (healthText != null)
            healthText.text = $"{stats.currentHealth} / {stats.maxHealth}";

        if (gasText != null)
            gasText.text = $"{Mathf.RoundToInt(stats.currentGas)} / {Mathf.RoundToInt(stats.maxGas)}";

        if (goldText != null)
            goldText.text = $"{stats.goldCoins}";

        if (silverText != null)
            silverText.text = $"{stats.silverCoins}";

        if (copperText != null)
            copperText.text = $"{stats.copperCoins}";

        if (moveSpeedText != null)
            moveSpeedText.text = $"{stats.moveSpeed:F1}";

        if (jumpForceText != null)
            jumpForceText.text = $"Jump: {stats.jumpForce:F1}";

        if (climbSpeedText != null)
            climbSpeedText.text = $"Climb: {stats.climbSpeed:F1}";

        if (attackDamageText != null)
            attackDamageText.text = $"{stats.attackDamage}";

        UpdateCharacterUI(stats);
    }

    private void UpdateCharacterUI(PlayerRuntimeStats stats) {
        if (stats == null) return;
        string charName = stats.gameObject.name;
        if (charName == currentCharacterName) return;
        currentCharacterName = charName;
        if (charName == "AdventurerMale") {
            if (maleUIElements != null) maleUIElements.SetActive(true);
            if (femaleUIElements != null) femaleUIElements.SetActive(false);
        } else if (charName == "AdventurerFemale") {
            if (maleUIElements != null) maleUIElements.SetActive(false);
            if (femaleUIElements != null) femaleUIElements.SetActive(true);
        }
    }
}
