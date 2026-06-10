using System.Collections;
using UnityEngine;

public class SwordMechanics : MonoBehaviour {
    private Collider2D swordCollider;
    private int attackPower;
    [SerializeField] private float knockbackForce = 8f;

    void Awake() {
        swordCollider = GetComponent<Collider2D>();
        swordCollider.enabled = false;
    }

    public void Attack(int powerFromStats) {
        attackPower = powerFromStats;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine() {
        swordCollider.enabled = true;
        yield return new WaitForSeconds(0.2f);
        swordCollider.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.TryGetComponent<IDamageable>(out var damageable)) {
            Vector2 knockbackDir = (other.transform.position - transform.position).normalized;
            knockbackDir.y = 0.3f;
            Vector2 knockback = -knockbackDir * knockbackForce;
            damageable.TakeDamage(attackPower, knockback);
        }

        if (other.TryGetComponent<IDestructible>(out var destructible)) {
            destructible.DestroyObject();
        }
    }
}
