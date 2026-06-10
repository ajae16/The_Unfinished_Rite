using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour {
    public static PauseManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject pauseMenuPanel;
    public GameObject optionsPanel;
    public GameObject confirmExitPanel;

    [Header("HUD")]
    public GameObject playerHUD;

    public bool IsPaused { get; private set; }

    private bool isOptionsOpen;
    private bool isConfirmExitOpen;

    private GameSettings gameSettings;

    void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start() {
        gameSettings = GameSettings.Instance;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (confirmExitPanel != null) confirmExitPanel.SetActive(false);
    }

    public void TogglePause() {
        if (IsPaused) {
            ClosePause();
        } else {
            OpenPause();
        }
    }

    private void OpenPause() {
        IsPaused = true;
        Time.timeScale = 0f;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        SetHUDVisible(false);
        SetPlayerInputEnabled(false);
        if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
    }

    public void ClosePause() {
        IsPaused = false;
        CloseOptions();
        CancelExit();
        Time.timeScale = 1f;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        SetHUDVisible(true);
        SetPlayerInputEnabled(true);
        if (Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked;
    }

    public void OpenOptions() {
        if (gameSettings == null) gameSettings = GameSettings.Instance;
        if (optionsPanel != null) optionsPanel.SetActive(true);
        isOptionsOpen = true;
    }

    public void CloseOptions() {
        if (optionsPanel != null) optionsPanel.SetActive(false);
        isOptionsOpen = false;
    }

    public void ExitToMainMenu() {
        if (confirmExitPanel != null) confirmExitPanel.SetActive(true);
        isConfirmExitOpen = true;
    }

    public void CancelExit() {
        if (confirmExitPanel != null) confirmExitPanel.SetActive(false);
        isConfirmExitOpen = false;
    }

    public void ConfirmExit() {
        Time.timeScale = 1f;
        isConfirmExitOpen = false;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (confirmExitPanel != null) confirmExitPanel.SetActive(false);

        SetPlayerInputEnabled(true);
        SetHUDVisible(true);
        IsPaused = false;

        StartCoroutine(ReturnToMainMenuRoutine());
    }

    private System.Collections.IEnumerator ReturnToMainMenuRoutine() {
        yield return null;
        string persistent = "Persistent";
        for (int i = SceneManager.sceneCount - 1; i >= 0; i--) {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.isLoaded && scene.name != persistent) {
                AsyncOperation op = SceneManager.UnloadSceneAsync(scene);
                if (op != null) yield return op;
            }
        }

        AsyncOperation load = SceneManager.LoadSceneAsync("StartMenu", LoadSceneMode.Additive);
        if (load != null) yield return load;

        Scene startMenu = SceneManager.GetSceneByName("StartMenu");
        if (startMenu.IsValid()) SceneManager.SetActiveScene(startMenu);
    }

    private void SetHUDVisible(bool visible) {
        if (playerHUD != null) playerHUD.SetActive(visible);
    }

    private void SetPlayerInputEnabled(bool enabled) {
        PlayerController controller = FindObjectOfType<PlayerController>();
        if (controller != null) {
            controller.enabled = enabled;
        }
    }
}
