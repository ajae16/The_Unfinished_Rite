using UnityEngine;
using System.Collections.Generic;

public class SuccessTrigger : MonoBehaviour {
    [SerializeField] private SceneTransitionManager manager;

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            manager.StartUnload();
            Debug.Log("Stage entry confirmed. unload timer started.");
           /* GetComponent<Collider2D>().enabled = false;*/
        }
    }
}
