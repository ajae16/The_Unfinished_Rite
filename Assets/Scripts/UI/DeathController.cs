using UnityEngine;
using UnityEngine.UI;

public class DeathController : MonoBehaviour
{
    public static DeathController Instance;
    
    private void Awake() {
        if (Instance == null) {
            Instance = this;

            Debug.Log("[DeathController] Awake - Instance set.");
        } else {
            Destroy(gameObject);
            return;
        }
    }

    private void SetupUI() {
        Canvas canvas = GetComponent<Canvas>();
        CanvasGroup cg = GetComponent<CanvasGroup>();

        if (cg != null) {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }

        if (canvas != null) {
            canvas.enabled = true;
        }

        foreach (Transform child in GetComponentsInChildren<Transform>(true)) {
            if (!child.gameObject.activeSelf) {
                child.gameObject.SetActive(true);
            }
        }
    }

    public void HideDeathUI() {
        if (gameObject != null && gameObject.activeSelf) {
            gameObject.SetActive(false);
            Debug.Log("[DeathController] DeathUI hidden.");
        }
    }

    public void ShowDeathUI() {
        if (gameObject != null && !gameObject.activeSelf) {
            gameObject.SetActive(true);
            SetupUI();
            Debug.Log("[DeathController] DeathUI shown.");
        }
    }


    public void OnContinueButton() {
        Debug.Log("[DeathController] Continue button pressed.");

        Time.timeScale = 1f;
        
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null) {
            playerHealth.ContinueGame();
        } else {
            Debug.LogError("[DeathController] PlayerHealth is null! Attempting direct SaveManager reload...");

            if (SaveManager.Instance != null) {
                SaveManager.Instance.HandlePlayerDeath();
            } else {
                Debug.LogError("[DeathController] SaveManager.Instance is also null!");
                Time.timeScale = 0f;
            }
        }
    }

    public void OnExitToMenuButton() {
        Debug.Log("[DeathController] Exit button pressed.");
        Time.timeScale = 1f;
        
        // Hide death UI
        HideDeathUI();
        
        // Load StartMenu directly
        UnityEngine.SceneManagement.SceneManager.LoadScene("StartMenu");
    }
}