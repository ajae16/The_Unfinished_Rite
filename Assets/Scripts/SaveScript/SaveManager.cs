using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour {
    public static SaveManager Instance;
    
    public GameObject saveUI;
    public GameObject loadUI;
    public GameObject deathUI; // Reference to death UI for hiding after reload
    public PlayerRuntimeStats runtimeStats;
    private Transform player;
    private string savePath;
    public string persistentScene = "Persistent"; 
    public string startMenuScene = "StartMenu";

    private PlayerSaveData pendingData; 
    private int scenesToLoad; // track how many scenes we expect to load

    void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
            return;
        }
        
        savePath = Path.Combine(Application.persistentDataPath, "Saves");
        if (!Directory.Exists(savePath)) {
            Directory.CreateDirectory(savePath);
        }
        Debug.Log("[SaveManager] Save path set to: " + savePath);
    }

    void OnEnable() {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable() {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void DetectActivePlayer() {
        if (player == null || runtimeStats == null) {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) {
                player = playerObj.transform;
                runtimeStats = playerObj.GetComponent<PlayerRuntimeStats>();
                Debug.Log("[SaveManager] Linked to player: " + playerObj.name);
            } else {
                Debug.LogWarning("[SaveManager] Could not find Player prefab!");
            }
        }
    }

    public void SaveGame(int slot, string checkpointName) {
        DetectActivePlayer();
        InventorySystem inventory = player.GetComponent<InventorySystem>();

        if (runtimeStats == null || player == null) {
            Debug.LogError("[SaveManager] Cannot save because player or runtimeStats is missing!");
            return;
        }
        runtimeStats.currentSaveSlot = slot;

        PlayerSaveData data = new PlayerSaveData {
            activePlayerPrefab = player.gameObject.name,
            maxHealth = runtimeStats.maxHealth,
            attackDamage = runtimeStats.attackDamage,
            moveSpeed = runtimeStats.moveSpeed,
            jumpForce = runtimeStats.jumpForce,
            climbSpeed = runtimeStats.climbSpeed,
            maxGas = runtimeStats.maxGas,
            gasDrainRate = runtimeStats.gasDrainRate,
            goldCoins = runtimeStats.goldCoins,
            silverCoins = runtimeStats.silverCoins,
            copperCoins = runtimeStats.copperCoins,
            maxHealthUpgrades = runtimeStats.maxHealthUpgrades,
            maxGasUpgrades = runtimeStats.maxGasUpgrades,
            attackDamageUpgrades = runtimeStats.attackDamageUpgrades,
            gasDrainRateUpgrades = runtimeStats.gasDrainRateUpgrades,
            positionX = player.position.x,
            positionY = player.position.y,
            positionZ = player.position.z,
            saveSlotIndex = slot,
            checkpointName = checkpointName,
            saveScenes = new List<string>()
        };

        if (inventory != null) {
            foreach (var kvp in inventory.GetAllItems()) {
                data.itemIDs.Add(kvp.Key);
                data.itemCounts.Add(kvp.Value);
            }
        }

        for (int i = 0; i < SceneManager.sceneCount; i++) {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.isLoaded && scene.name != persistentScene && scene.name != startMenuScene) {
                data.saveScenes.Add(scene.name);
            }
        }

        CloseSaveUI();
        string json = JsonUtility.ToJson(data, true);
        Debug.Log("[SaveManager] Saving in path: " + savePath);
        File.WriteAllText(Path.Combine(savePath, "slot" + slot + ".json"), json);
        Debug.Log("[SaveManager] Game saved to slot " + slot + " in " + savePath);
    }

    public void LoadGame(int slot) {
        Time.timeScale = 0f;
        string file = Path.Combine(savePath, "slot" + slot + ".json");
        if (!File.Exists(file)) {
            Debug.LogWarning("[SaveManager] No save file in slot " + slot);
            Time.timeScale = 1f;
            return;
        }

        string json = File.ReadAllText(file);
        PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);
        pendingData = data;

        if (pendingData == null) {
            Debug.LogError("[SaveManager] Pending data is null after parsing!");
            Time.timeScale = 1f;
            return;
        }

        Debug.Log("[SaveManager] Starting load for slot " + slot + ", saveScenes count: " + pendingData.saveScenes.Count);

        // If no scenes to load, restore immediately
        if (pendingData.saveScenes.Count == 0) {
            Debug.Log("[SaveManager] No scenes to load, restoring immediately...");
            ApplyPendingData();
            return;
        }

        // Unload all non-persistent scenes
        List<Scene> scenesToUnload = new List<Scene>();
        for (int i = 0; i < SceneManager.sceneCount; i++) {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.isLoaded && scene.name != persistentScene && scene.name != startMenuScene) {
                scenesToUnload.Add(scene);
            }
        }
        
        // Unload scenes that are NOT in the saved scenes list (to avoid redundant loading)
        foreach (Scene scene in scenesToUnload) {
            if (!pendingData.saveScenes.Contains(scene.name)) {
                Debug.Log("[SaveManager] Unloading scene not in save: " + scene.name);
                SceneManager.UnloadSceneAsync(scene);
            }
        }

        // Find scenes that need to be loaded (not already loaded)
        List<string> scenesToLoadList = new List<string>();
        foreach (string sceneName in pendingData.saveScenes) {
            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (string.IsNullOrEmpty(scene.name) || !scene.isLoaded) {
                Debug.Log("[SaveManager] Will load scene: " + sceneName);
                scenesToLoadList.Add(sceneName);
            } else {
                Debug.Log("[SaveManager] Scene already loaded: " + sceneName);
            }
        }

        // If all scenes are already loaded, restore immediately
        if (scenesToLoadList.Count == 0) {
            Debug.Log("[SaveManager] All saved scenes already loaded, restoring immediately...");
            ApplyPendingData();
            return;
        }

        // Track how many scenes we expect to load
        scenesToLoad = scenesToLoadList.Count;

        foreach (string sceneName in scenesToLoadList) {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        Debug.Log("[SaveManager] OnSceneLoaded called - pendingData exists: " + (pendingData != null) + ", scene: " + scene.name);
        if (pendingData == null) return;

        Debug.Log("[SaveManager] Scene loaded: " + scene.name);
        
        // Only count scenes that are in our save list
        if (pendingData.saveScenes.Contains(scene.name)) {
            scenesToLoad--;
            Debug.Log("[SaveManager] Scenes remaining to load: " + scenesToLoad);

            if (scenesToLoad <= 0) {
                Debug.Log("[SaveManager] All scenes loaded, restoring player...");
                StartCoroutine(RestoreAfterFrame());
            }
        } else {
            Debug.Log("[SaveManager] Scene loaded but not in save list, ignoring for counter");
        }
    }

    private IEnumerator RestoreAfterFrame() {
        yield return null; 
        ApplyPendingData();
    }

    private void ApplyPendingData() {
        if (pendingData == null) {
            Debug.LogError("[SaveManager] ApplyPendingData called but pendingData is null!");
            Time.timeScale = 1f;
            return;
        }

        Debug.Log("[SaveManager] Applying pending data... Player prefab: " + pendingData.activePlayerPrefab);
        
        // Find deathUI dynamically if not assigned
        if (deathUI == null) {
            deathUI = GameObject.Find("DeathUI") ?? GameObject.FindWithTag("DeathUI");
        }

        GameObject male = GameObject.Find("AdventurerMale");
        GameObject female = GameObject.Find("AdventurerFemale");
        
        Debug.Log("[SaveManager] Found male: " + (male != null) + ", female: " + (female != null));

        // Try to find player by name first, then fallback to tag
        if (pendingData.activePlayerPrefab == "AdventurerMale" && male != null) {
            male.SetActive(true);
            if (female != null) female.SetActive(false);
            player = male.transform;
            runtimeStats = male.GetComponent<PlayerRuntimeStats>();
        } else if (pendingData.activePlayerPrefab == "AdventurerFemale" && female != null) {
            female.SetActive(true);
            if (male != null) male.SetActive(false);
            player = female.transform;
            runtimeStats = female.GetComponent<PlayerRuntimeStats>();
        } else if (male != null && female != null) {
            // Saved name doesn't match but we have both characters - use which one is active
            if (male.activeSelf) {
                player = male.transform;
                runtimeStats = male.GetComponent<PlayerRuntimeStats>();
            } else if (female.activeSelf) {
                player = female.transform;
                runtimeStats = female.GetComponent<PlayerRuntimeStats>();
            }
        }

        // Fallback: find player by tag if still not found
        if (runtimeStats == null || player == null) {
            Debug.LogWarning("[SaveManager] Player not found by name, trying tag lookup...");
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) {
                player = playerObj.transform;
                runtimeStats = playerObj.GetComponent<PlayerRuntimeStats>();
                Debug.Log("[SaveManager] Found player by tag: " + playerObj.name);
            }
        }

        if (runtimeStats == null || player == null) {
            Debug.LogError("[SaveManager] Cannot restore because player or runtimeStats is missing - unfreezing game");
            Time.timeScale = 1f;
            return;
        }

        runtimeStats.currentHealth = pendingData.maxHealth;
        runtimeStats.attackDamage = pendingData.attackDamage;
        runtimeStats.moveSpeed = pendingData.moveSpeed;
        runtimeStats.jumpForce = pendingData.jumpForce;
        runtimeStats.climbSpeed = pendingData.climbSpeed;
        runtimeStats.maxGas = pendingData.maxGas;
        runtimeStats.gasDrainRate = pendingData.gasDrainRate;
        runtimeStats.goldCoins = pendingData.goldCoins;
        runtimeStats.silverCoins = pendingData.silverCoins;
        runtimeStats.copperCoins = pendingData.copperCoins;
        runtimeStats.maxHealthUpgrades = pendingData.maxHealthUpgrades;
        runtimeStats.maxGasUpgrades = pendingData.maxGasUpgrades;
        runtimeStats.attackDamageUpgrades = pendingData.attackDamageUpgrades;
        runtimeStats.gasDrainRateUpgrades = pendingData.gasDrainRateUpgrades;
        runtimeStats.currentSaveSlot = pendingData.saveSlotIndex;

        player.position = new Vector3(pendingData.positionX, pendingData.positionY, pendingData.positionZ);

        InventorySystem inventory = player.GetComponent<InventorySystem>();
        if (inventory != null) {
            inventory.ClearAllItems();
            for (int i = 0; i < pendingData.itemIDs.Count; i++) {
                inventory.AddItem(pendingData.itemIDs[i], pendingData.itemCounts[i]);
            }
        }

        // After restoring, unload the StartMenu scene if it's loaded
        if (SceneManager.GetSceneByName(startMenuScene).isLoaded) {
            Debug.Log("[SaveManager] Unloading StartMenu scene after restore...");
            SceneManager.UnloadSceneAsync(startMenuScene);
        }

        // Hide death UI after successful restore via DeathController
        if (DeathController.Instance != null) {
            DeathController.Instance.HideDeathUI();
        } else if (deathUI != null) {
            deathUI.SetActive(false);
        }

        CloseLoadUI();
        CloseSaveUI();
        Debug.Log("[SaveManager] Game loaded from slot " + pendingData.saveSlotIndex);

        pendingData = null; 
        Time.timeScale = 1f;
    }

    public void HandlePlayerDeath() {
        Debug.Log("[SaveManager] HandlePlayerDeath called - current slot: " + (runtimeStats != null ? runtimeStats.currentSaveSlot : 1));
        
        // Get fresh player reference in case it changed
        DetectActivePlayer();
        
        // Find deathUI dynamically if not assigned
        if (deathUI == null) {
            deathUI = GameObject.Find("DeathUI") ?? GameObject.FindWithTag("DeathUI");
        }
        
        int slotToLoad = (runtimeStats != null) ? runtimeStats.currentSaveSlot : 1;
        string file = Path.Combine(savePath, "slot" + slotToLoad + ".json");

        if (!File.Exists(file)) {
            Debug.LogWarning("[SaveManager] No save found at: " + file + ". Returning to menu...");
            // Fallback: go to main menu since no save exists
            Time.timeScale = 1f;
            if (DeathController.Instance != null) {
                DeathController.Instance.HideDeathUI();
            } else if (deathUI != null) {
                deathUI.SetActive(false);
            }
            UnityEngine.SceneManagement.SceneManager.LoadScene(startMenuScene);
            return;
        }

        Debug.Log("[SaveManager] Starting death reload from slot " + slotToLoad);
        LoadGame(slotToLoad);
    }

    // UI wrappers
    public void SaveSlot1() { SaveGame(1, "Checkpoint1"); }
    public void SaveSlot2() { SaveGame(2, "Checkpoint2"); }
    public void SaveSlot3() { SaveGame(3, "Checkpoint3"); }
    public void SaveSlot4() { SaveGame(4, "Checkpoint4"); }
    public void SaveSlot5() { SaveGame(5, "Checkpoint5"); }

    public void LoadSlot1() { LoadGame(1); }
    public void LoadSlot2() { LoadGame(2); }
    public void LoadSlot3() { LoadGame(3); }
    public void LoadSlot4() { LoadGame(4); }
    public void LoadSlot5() { LoadGame(5); }

    public void CloseSaveUI() {
        if (saveUI != null) saveUI.SetActive(false);
        Time.timeScale = 1f;
    }

    public void CloseLoadUI() {
        if (loadUI != null) loadUI.SetActive(false);
        Time.timeScale = 1f;
    }
    
    public void OpenSaveUI() {
        if (saveUI != null) saveUI.SetActive(true);
        Time.timeScale = 0f;
    }
    
    public void OpenLoadUI() {
        if (loadUI != null) loadUI.SetActive(true);
        Time.timeScale = 0f;
    }
}
