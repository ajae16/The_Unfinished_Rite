using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class SceneTransitionManager : MonoBehaviour
{
    [Header("Scenes to Load")]
    [SerializeField] private List<string> scenesToLoad = new List<string>();

    [Header("Scenes to Unload")]
    [SerializeField] private List<string> scenesToUnload = new List<string>();

    [Header("Options")]
    [SerializeField] private float unloadDelay = 2f;
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private GameObject loadingScreen;

    [Header("Colliders to Control")]
    [SerializeField] private List<Collider2D> collidersToControl = new List<Collider2D>();

    [Header("Success Trigger Collider")]
    [SerializeField] private Collider2D successTriggerCollider;

    private bool isTransitioning = false;

    private void Awake()
    {
        // Ensure success trigger starts disabled
        if (successTriggerCollider != null)
            successTriggerCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isTransitioning && other.CompareTag("Player"))
        {
            StartCoroutine(SceneTransitionRoutine());

            // Disable all colliders in the list
            foreach (var col in collidersToControl)
            {
                if (col != null) col.enabled = false;
            }

            if (successTriggerCollider != null)
                successTriggerCollider.enabled = true;

        }
    }

    private IEnumerator SceneTransitionRoutine()
    {
        isTransitioning = true;

        if (loadingScreen != null) loadingScreen.SetActive(true);

        // Load all target scenes asynchronously
        List<AsyncOperation> loadOps = new List<AsyncOperation>();
        foreach (string sceneName in scenesToLoad)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            asyncLoad.allowSceneActivation = false;
            loadOps.Add(asyncLoad);
        }

        // Wait until all scenes are ready
        bool allReady = false;
        while (!allReady)
        {
            allReady = true;
            foreach (var op in loadOps)
            {
                if (op.progress < 0.9f)
                {
                    allReady = false;
                    break;
                }
            }
            yield return null;
        }

        // Play door animation if assigned
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger("Open");
        }

        // Activate all loaded scenes
        foreach (var op in loadOps)
        {
            op.allowSceneActivation = true;
        }

        if (loadingScreen != null) loadingScreen.SetActive(false);


        isTransitioning = false;
    }

    // Called by SuccessTrigger
    public void StartUnload()
    {
        StartCoroutine(UnloadRoutine());
    }

    private IEnumerator UnloadRoutine()
    {
        yield return new WaitForSeconds(unloadDelay);

        foreach (string sceneName in scenesToUnload)
        {
            if (SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                SceneManager.UnloadSceneAsync(sceneName);
            }
        }
    }

    // Abort Routine
    public void AbortRoutine()
    {
        // Immediately unload any scenes that were loaded
        foreach (string sceneName in scenesToLoad)
        {
            if (SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                SceneManager.UnloadSceneAsync(sceneName);
            }
        }

        // Re-enable colliders
        foreach (var col in collidersToControl)
        {
            if (col != null) col.enabled = true;
        }

        // Keep success trigger disabled avoiding accidental activation
        if (successTriggerCollider != null)
            successTriggerCollider.enabled = false;

        if (loadingScreen != null) loadingScreen.SetActive(false);
        isTransitioning = false;
    }
}
