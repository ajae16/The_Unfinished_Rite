using UnityEngine;
using System.Collections;

public class TutorialSign : MonoBehaviour {
    public GameObject tutorialUI;
    [SerializeField] private float hideDelay = 3f; // Default sec before hiding

    private Coroutine hideCoroutine;

    void Start() {
        tutorialUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            tutorialUI.SetActive(true);
            if (hideCoroutine != null) StopCoroutine(hideCoroutine);
        }
    }

    void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {
            hideCoroutine = StartCoroutine(HideAfterDelay());
        }
    }

    private IEnumerator HideAfterDelay() {
        yield return new WaitForSeconds(hideDelay);
        tutorialUI.SetActive(false);
    }
}
