using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour {
    public PlayerRuntimeStats stats;
    private SaveManager saveManager;
    public GameObject deathUI;
    public Animator animator;
    public string startMenuScene = "StartMenu";
    [SerializeField] private AudioClip deathSoundClip;
    [SerializeField] private float knockbackForce = 10f;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Color originalColor;
    private bool isBlinking = false;

    void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<PlayerRuntimeStats>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
    }

    void Start() {
        saveManager = FindObjectOfType<SaveManager>() ?? GameObject.Find("SaveManager")?.GetComponent<SaveManager>();
    }

    public void TakeDamage(int amount, Vector2 knockback = default) {
        stats.currentHealth -= amount;
        stats.currentHealth = Mathf.Clamp(stats.currentHealth, 0, stats.maxHealth);
        Debug.Log("Player took damage Current health: " + stats.currentHealth);

        if (knockback != default) {
            rb.AddForce(knockback, ForceMode2D.Impulse);
        }

        StartCoroutine(HitEffect());

        if (stats.currentHealth <= 0) {
            Die();
        }
    }

    public void Heal(int amount) {
        stats.currentHealth = Mathf.Clamp(stats.currentHealth + amount, 0, stats.maxHealth);
        Debug.Log("Player healed Current health: " + stats.currentHealth);
    }

    private IEnumerator HitEffect() {
        if (spriteRenderer == null || isBlinking) yield break;
        isBlinking = true;

        for (int i = 0; i < 5; i++) {
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.3f);
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.1f);
        }

        spriteRenderer.color = originalColor;
        isBlinking = false;
    }

    public void Die() {
        Debug.Log("Player has died.");
        if (deathSoundClip != null && AudioManager.Instance != null) {
            AudioManager.Instance.PlaySFX(deathSoundClip);
        }
        if (animator != null) animator.SetTrigger("Die");
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence() {

        yield return new WaitForSecondsRealtime(2f);
        

        if (DeathController.Instance != null) {
            DeathController.Instance.ShowDeathUI();
        } else {
            // Fallback: try to find and activate manually
            FindDeathUI();
            if (deathUI != null) {
                Canvas canvas = deathUI.GetComponent<Canvas>();
                if (canvas != null) canvas.enabled = true;
                CanvasGroup cg = deathUI.GetComponent<CanvasGroup>();
                if (cg != null) {
                    cg.alpha = 1f;
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                }
                deathUI.SetActive(true);
            } else {
                Debug.LogWarning("[PlayerHealth] deathUI not found! Neither DeathController nor deathUI field available.");
            }
        }
        Time.timeScale = 0f;
    }

    private void FindDeathUI() {

        if (deathUI != null) return;
        
        deathUI = GameObject.Find("DeathUI") ?? GameObject.FindWithTag("DeathUI");
        if (deathUI != null) {
            Debug.Log("[PlayerHealth] Found deathUI via Find/FindWithTag");
            return;
        }

        if (SaveManager.Instance != null) {
            deathUI = SaveManager.Instance.deathUI;
            if (deathUI != null) {
                Debug.Log("[PlayerHealth] Found deathUI via SaveManager");
                return;
            }
        }
        

        for (int i = 0; i < SceneManager.sceneCount; i++) {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;
            
            GameObject[] rootObjects = scene.GetRootGameObjects();
            foreach (GameObject root in rootObjects) {
                Transform[] children = root.GetComponentsInChildren<Transform>(true);
                foreach (Transform t in children) {
                    if (t.name == "DeathUI" || t.CompareTag("DeathUI")) {
                        deathUI = t.gameObject;
                        Debug.Log("[PlayerHealth] Found deathUI in scene " + scene.name);
                        return;
                    }
                }
            }
        }
    }

    public void ContinueGame() {
        Debug.Log("[PlayerHealth] ContinueGame called - starting death reload.");
        if (saveManager != null) {
            saveManager.HandlePlayerDeath();
        } else {
            Debug.LogError("[PlayerHealth] SaveManager is null! Cannot continue game.");
            Time.timeScale = 1f;
        }
  
    }

    public void ExitToMenu() {
        Time.timeScale = 1f;
        if (DeathController.Instance != null) {
            DeathController.Instance.HideDeathUI();
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(startMenuScene);
    }
}