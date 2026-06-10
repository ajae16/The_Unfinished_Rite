using UnityEngine;

public class EnemyProjectile : MonoBehaviour {
    [SerializeField] private float speed = 10f;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private float damage = 20f;
    [SerializeField] private LayerMask targetLayer;

    private Vector2 startPosition;
    private Vector2 direction;
    private bool hasHit;

    void Start() {
        startPosition = transform.position;
        direction = transform.right;
    }

    public void SetSpeed(float newSpeed) {
        speed = newSpeed;
    }

    public void SetDamage(float newDamage) {
        damage = newDamage;
    }

    void Update() {
        float distanceTraveled = Vector2.Distance(startPosition, transform.position);
        if (distanceTraveled >= maxDistance) {
            Destroy(gameObject);
        }
    }

    void FixedUpdate() {
        transform.Translate(direction * speed * Time.fixedDeltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (hasHit) return;
        if (((1 << other.gameObject.layer) & targetLayer) != 0) {
            hasHit = true;
            IDamageable damageable = other.GetComponent<IDamageable>();
            if (damageable != null) {
                damageable.TakeDamage(Mathf.RoundToInt(damage));
            }
            Destroy(gameObject);
        }
    }
}
