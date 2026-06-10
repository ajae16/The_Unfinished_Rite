using UnityEngine;
using System.Collections;

public class BackgroundTransitionManager : MonoBehaviour {
    [SerializeField] private CanvasGroup fadeCanvas; // UI overlay for fade
    [SerializeField] private float fadeDuration = 1f;

    private GameObject currentBackground;

    public void SwitchBackground(GameObject newBackground) {
        if (currentBackground == newBackground) return;
        StartCoroutine(FadeRoutine(newBackground));
    }

    private IEnumerator FadeRoutine(GameObject newBackground) {
        // Fade out
        float t = 0f;
        while (t < fadeDuration) {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }

        // Disable old background, enable new
        if (currentBackground != null) currentBackground.SetActive(false);
        newBackground.SetActive(true);
        currentBackground = newBackground;

        // Fade in
        t = 0f;
        while (t < fadeDuration) {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }
    }
}
