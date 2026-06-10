using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class StartMenu : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject characterSelectionUI; // Reference to the Character Selection UI panel

    [Header("Scenes to Load for New Game")]
    [SerializeField] private List<string> newGameScenes = new List<string>();

    [Header("Options")]
    [SerializeField] private float unloadDelay = 1f; // seconds to wait before unloading

    [SerializeField] private string menuSceneName = "StartMenu"; // name of the menu scene
     private string selectedCharacter = "AdventurerMale";

    public void SelectMale() {
        selectedCharacter = "AdventurerMale";
        Debug.Log("Male character selected.");
        CloseCharacterSelectionUI();
       NewGame();
    }

    public void SelectFemale() {
        selectedCharacter = "AdventurerFemale";
        Debug.Log("Female character selected.");
        CloseCharacterSelectionUI();
        NewGame();
    }

    public void OpenCharacterSelection() {
            if (characterSelectionUI != null) characterSelectionUI.SetActive(true);
        }
    public void NewGame()
    {
        Debug.Log("New Game clicked - Attempting to load scenes: " + string.Join(", ", newGameScenes));

        if (newGameScenes.Count == 0)
        {
            Debug.LogWarning("No scenes assigned for New Game!");
            return;
        }

        PlayerPrefs.SetString("SelectedCharacter", selectedCharacter);
        Debug.Log("New Game started with " + selectedCharacter);
        StartCoroutine(LoadScenesRoutine());
    }

    private IEnumerator LoadScenesRoutine()
    {
        // Destroy all root objects in the menu scene
        Scene menuScene = SceneManager.GetSceneByName(menuSceneName);
        if (menuScene.isLoaded)
        {
            foreach (GameObject rootObj in menuScene.GetRootGameObjects())
            {
                Destroy(rootObj);
            }
            Debug.Log("Destroyed all objects in " + menuSceneName);
        }

        // Load all target scenes additively
        List<AsyncOperation> loadOps = new List<AsyncOperation>();
        foreach (string sceneName in newGameScenes)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            op.allowSceneActivation = true;
            loadOps.Add(op);
        }

        // Wait until all scenes are loaded
        foreach (AsyncOperation op in loadOps)
        {
            while (!op.isDone)
            {
                yield return null;
            }
        }

        // Set the first loaded scene as active
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(newGameScenes[0]));
        Debug.Log("Active scene set to " + newGameScenes[0]);

        // Wait before unloading menu
        yield return new WaitForSeconds(unloadDelay);

        if (menuScene.isLoaded)
        {
            SceneManager.UnloadSceneAsync(menuScene);
            Debug.Log("Menu scene unloaded successfully.");
        }
    }

    public void LoadGame()
    {
        // Open load UI via SaveManager
        if (SaveManager.Instance != null) {
            SaveManager.Instance.OpenLoadUI();
        } else {
            Debug.LogError("[StartMenu] SaveManager Instance not found!");
        }
        Debug.Log("Load Game clicked");
    }

    public void ExitGame()
    {
        Debug.Log("Exit clicked");
        Application.Quit();
    }

    public void CloseLoadUI() {
        // Close load UI via SaveManager
        if (SaveManager.Instance != null) {
            SaveManager.Instance.CloseLoadUI();
        } else {
            Debug.LogError("[StartMenu] SaveManager Instance not found!");
        }
    }

    public void CloseCharacterSelectionUI() {
        if (characterSelectionUI != null) characterSelectionUI.SetActive(false);
    }

/*
    public void SelectFemale() {
        selectedCharacter = "AdventurerFemale";
        Debug.Log("Female character selected.");
        CloseCharacterSelectionUI();
        NewGame();
    }

    public void OpenCharacterSelection() {
            if (characterSelectionUI != null) characterSelectionUI.SetActive(true);
        }
    public void NewGame()
    {
        Debug.Log("New Game clicked - Attempting to load scenes: " + string.Join(", ", newGameScenes));

        if (newGameScenes.Count == 0)
        {
            Debug.LogWarning("No scenes assigned for New Game!");
            return;
        }

        PlayerPrefs.SetString("SelectedCharacter", selectedCharacter);
        Debug.Log("New Game started with " + selectedCharacter);
        StartCoroutine(LoadScenesRoutine());

    }

    private IEnumerator LoadScenesRoutine()
    {
        // Destroy all root objects in the menu scene
        Scene menuScene = SceneManager.GetSceneByName(menuSceneName);
        if (menuScene.isLoaded)
        {
            foreach (GameObject rootObj in menuScene.GetRootGameObjects())
            {
                Destroy(rootObj);
            }
            Debug.Log("Destroyed all objects in " + menuSceneName);
        }

        // Load all target scenes additively
        List<AsyncOperation> loadOps = new List<AsyncOperation>();
        foreach (string sceneName in newGameScenes)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            op.allowSceneActivation = true;
            loadOps.Add(op);
        }

        // Wait until all scenes are loaded
        foreach (AsyncOperation op in loadOps)
        {
            while (!op.isDone)
            {
                yield return null;
            }
        }

        // Set the first loaded scene as active
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(newGameScenes[0]));
        Debug.Log("Active scene set to " + newGameScenes[0]);

        // Wait before unloading menu
        yield return new WaitForSeconds(unloadDelay);

        if (menuScene.isLoaded)
        {
            SceneManager.UnloadSceneAsync(menuScene);
            Debug.Log("Menu scene unloaded successfully.");
        }
    }

    public void LoadGame()
    {
        if (loadUI != null) loadUI.SetActive(true);
        Debug.Log("Load Game clicked");
    }

    public void ExitGame()
    {
        Debug.Log("Exit clicked");
        Application.Quit();
    }

    public void CloseLoadUI() {
        if (loadUI != null) loadUI.SetActive(false);
    }

    public void CloseCharacterSelectionUI() {
        if (characterSelectionUI != null) characterSelectionUI.SetActive(false);
    }*/
}
