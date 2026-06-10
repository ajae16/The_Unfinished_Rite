using UnityEngine;
using System.Collections;

public class SpikeTrap : MonoBehaviour {
    [Header("Trap Settings")]
    public int damagePerTick = 5;       // how much damage per tick
    public float tickInterval = 1f;     // seconds between damage ticks
    private bool playerOnTrap = false;
    private Coroutine damageRoutine;
    private PlayerHealth playerHealth;

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null) {
                playerOnTrap = true;
                damageRoutine = StartCoroutine(DamageOverTime());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            playerOnTrap = false;
            if (damageRoutine != null) {
                StopCoroutine(damageRoutine);
                damageRoutine = null;
            }
        }
    }

    private IEnumerator DamageOverTime() {
        while (playerOnTrap && playerHealth != null) {
            playerHealth.TakeDamage(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }
    }
}
