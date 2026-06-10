using UnityEngine;
using System.Collections.Generic;

public class EnablerTrigger : MonoBehaviour {
    [SerializeField] private List<Collider2D> collidersToEnable = new List<Collider2D>();

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            foreach (var col in collidersToEnable) {
                if (col != null) col.enabled = true;
            }
        }
    }
}
