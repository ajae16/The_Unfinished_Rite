using UnityEngine;
using System.Collections.Generic;

public class EntranceTrigger : MonoBehaviour {
    [SerializeField] private List<Collider2D> collidersToDisable = new List<Collider2D>();

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            foreach (var col in collidersToDisable) {
                if (col != null) col.enabled = false;
            }
        }
    }
}
