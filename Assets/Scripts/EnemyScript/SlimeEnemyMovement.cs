using UnityEngine;
using System.Collections;

public class SlimeAI : MonoBehaviour, IDamageable {
    [SerializeField] private EnemyStats stats;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private bool isGrounded;
    private float jumpTimer;
    public float maxHealth;
    public float currentHealth;
    private Color originalColor;
    private bool isBlinking = false;

    private float chaseTimer;
    public LootDrop lootDrop;

    [Header("Checks")]
    public LayerMask groundLayer;
    public Transform groundCheck;

    private enum State { Patrol, Chase }
    private State currentState = State.Patrol;

    public EnemyHealthUI healthUI;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        jumpTimer = stats.jumpInterval;
        maxHealth = stats.health;
        currentHealth = stats.health;
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
    }

    void Update() {
        GroundCheck();

        if (stats.isAggressive) DetectPlayer();

        if (currentState == State.Chase) {
            chaseTimer -= Time.deltaTime;
            if (chaseTimer <= 0f) {
                currentState = State.Patrol;
            }
        }

        jumpTimer -= Time.deltaTime;
        if (jumpTimer <= 0f && isGrounded) {
            if (currentState == State.Patrol) JumpPatrol();
            else if (currentState == State.Chase) JumpTowardPlayer();
            jumpTimer = stats.jumpInterval;
        }
    }

    void GroundCheck() {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }

    void DetectPlayer() {
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= stats.detectionRange) {
            currentState = State.Chase;
            chaseTimer = 3f;
        }
    }

    void JumpPatrol() {
        float dir = Random.value > 0.5f ? 1f : -1f;
        rb.linearVelocity = new Vector2(dir * stats.patrolSpeed, stats.jumpForce);

        if (animator != null) animator.SetTrigger("Jump");
    }

    void JumpTowardPlayer() {
        if (player == null) return;
        float dir = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = new Vector2(dir * stats.chaseSpeed, stats.jumpForce);

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;
        transform.localScale = scale;

        if (animator != null) animator.SetTrigger("Jump");
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null) {
                Vector2 knockbackDir = (collision.transform.position - transform.position).normalized;
                knockbackDir.y = 0.5f;
                Vector2 knockback = knockbackDir * stats.knockbackForce;
                playerHealth.TakeDamage(Mathf.RoundToInt(stats.contactDamage), knockback);
            }
        }
    }

    public void TakeDamage(int amount, Vector2 knockback) {
        currentHealth -= amount;
        if (currentHealth <= 0) {
            Die();
        }
        Debug.Log("Slime took damage. Current health: " + currentHealth);

        if (knockback != default) {
            rb.AddForce(knockback, ForceMode2D.Impulse);
        }

        StartCoroutine(HitEffect());
    }

    private IEnumerator HitEffect() {
        if (spriteRenderer == null || isBlinking) yield break;
        isBlinking = true;

        for (int i = 0; i < 10; i++) {
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.3f);
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.1f);
        }

        spriteRenderer.color = originalColor;
        isBlinking = false;
    }

    void Die() {
        if (lootDrop != null) {
            lootDrop.DropLoot();
        }
        if (animator != null) animator.SetTrigger("Die");

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D col in colliders) {
            col.enabled = false;
        }

        StartCoroutine(DeathFade());
    }

    private IEnumerator DeathFade() {
        float fadeDuration = 1f;
        float elapsed = 0f;
        Color fadeColor = originalColor;

        while (elapsed < fadeDuration) {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            spriteRenderer.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha);
            yield return null;
        }

        spriteRenderer.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stats.detectionRange);

        if (groundCheck != null) {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, 0.1f);
        }
    }
}