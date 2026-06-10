using UnityEngine;

public class SaveTrigger : MonoBehaviour, IInteractable {
    public float enemyCheckRadius = 5f;
    public LayerMask enemyLayer;

    // This is called by InteractionModule when player presses E or clicks
    public void Interact(GameObject player) {
        // Check for nearby enemies
        Collider2D enemy = Physics2D.OverlapCircle(transform.position, enemyCheckRadius, enemyLayer);
        if (enemy != null) {
            Debug.Log("Cannot save: enemy nearby!");
            return;
        }

        // Freeze player & enemies
        Time.timeScale = 0f;

        // Show save UI via SaveManager
        if (SaveManager.Instance != null) {
            SaveManager.Instance.OpenSaveUI();
        } else {
            Debug.LogError("[SaveTrigger] SaveManager Instance not found!");
        }

        Debug.Log("Save interaction triggered.");
    }

    public void CloseSaveUI() {
        if (SaveManager.Instance != null) {
            SaveManager.Instance.CloseSaveUI();
        } else {
            Debug.LogError("[SaveTrigger] SaveManager Instance not found!");
        }
    }
}
