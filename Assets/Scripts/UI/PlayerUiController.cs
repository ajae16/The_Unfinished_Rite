using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerUiController : MonoBehaviour {
    [Header("References")]
    public PlayerRuntimeStats stats;

    [Header("UI Elements")]
    public Image healthFill;
    public Image gasFill;

    [Header("Stats Panel")]
    public GameObject statsPanel;

    [Header("Animation Settings")]
    public float smoothSpeed = 5f;

    public event System.Action OnStatsPanelToggled;

    private InputSystem_Actions controls;
    private static PlayerRuntimeStats cachedStats;

    void Awake() {
        controls = new InputSystem_Actions();
    }

    void Start() {
        if (stats == null) {
            stats = GetActivePlayer();
        }
    }

    void OnEnable() {
        controls.Player.Enable();
        controls.Player.Pause.performed += ctx => HandlePause();
        controls.Player.StatsPanel.performed += ctx => HandleStatsPanel();
    }

    void OnDisable() {
        controls.Player.Pause.performed -= ctx => HandlePause();
        controls.Player.StatsPanel.performed -= ctx => HandleStatsPanel();
        controls.Player.Disable();
    }

    private void HandlePause() {
        if (PauseManager.Instance != null) {
            PauseManager.Instance.TogglePause();
        }
    }

    private void HandleStatsPanel() {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused) return;
        if (statsPanel == null) return;
        bool isActive = !statsPanel.activeSelf;
        statsPanel.SetActive(isActive);
        if (isActive) {
            OnStatsPanelToggled?.Invoke();
        }
    }

    public static PlayerRuntimeStats GetActivePlayer() {
        if (cachedStats != null) return cachedStats;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) {
            cachedStats = playerObj.GetComponent<PlayerRuntimeStats>();
        }
        return cachedStats;
    }

    void Update() {
        if (stats == null) return;

        if (healthFill != null) {
            float targetHealth = (float)stats.currentHealth / stats.maxHealth;
            healthFill.fillAmount = Mathf.Lerp(healthFill.fillAmount, targetHealth, Time.deltaTime * smoothSpeed);

            if (targetHealth < 0.2f) {
                healthFill.color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time, 1));
            } else {
                healthFill.color = Color.blue;
            }
        }

        if (gasFill != null) {
            float targetGas = stats.currentGas / stats.maxGas;
            gasFill.fillAmount = Mathf.Lerp(gasFill.fillAmount, targetGas, Time.deltaTime * smoothSpeed);

            if (targetGas < 0.2f) {
                gasFill.color = Color.Lerp(Color.yellow, Color.white, Mathf.PingPong(Time.time, 1));
            } else {
                gasFill.color = Color.green;
            }
        }
    }
}
