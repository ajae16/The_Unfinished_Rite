using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour, IDamageable {
    [SerializeField] private EnemyStats stats;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool isGrounded;
    private Color originalColor;
    private bool isBlinking = false;
    private enum State { Patrol, Chase, Attack }
    private State currentState = State.Patrol;

    [Header("Checks")]
    public LayerMask groundLayer;
    public Transform groundCheck;
    public Transform frontCheck;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
    }

    void Update() {
        GroundCheck();

        switch (currentState) {
            case State.Patrol: Patrol(); break;
            case State.Chase: Chase(); break;
            case State.Attack: Attack(); break;
        }

        if (stats.isAggressive) {
            DetectPlayer();
        }
    }

    void GroundCheck() {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    }

    void Patrol() {
        rb.linearVelocity = new Vector2(stats.patrolSpeed, rb.linearVelocity.y);

        if (rb.linearVelocity.x > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (rb.linearVelocity.x < 0) transform.localScale = new Vector3(-1, 1, 1);

        if (!Physics2D.OverlapCircle(frontCheck.position, 0.1f, groundLayer) && isGrounded && stats.canJump) {
            Jump();
        }
    }

    void DetectPlayer() {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= stats.detectionRange) {
            currentState = State.Chase;
        } else if (currentState == State.Chase) {
            currentState = State.Patrol;
        }
    }

    void Chase() {
        float dir = (player.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(Mathf.Sign(dir) * stats.chaseSpeed, rb.linearVelocity.y);

        transform.localScale = new Vector3(Mathf.Sign(dir), 1, 1);

        if ((player.position.y > transform.position.y + 1f && isGrounded && stats.canJump) ||
            (!Physics2D.OverlapCircle(frontCheck.position, 0.1f, groundLayer) && isGrounded && stats.canJump)) {
            Jump();
        }

        if (Vector2.Distance(transform.position, player.position) <= stats.attackRange) {
            currentState = State.Attack;
        }
    }

    void Attack() {
        rb.linearVelocity = Vector2.zero;
        if (stats.canAttack) {
            animator.SetTrigger("Attack");
            Vector2 knockbackDir = (player.position - transform.position).normalized;
            knockbackDir.y = 0.5f;
            Vector2 knockback = knockbackDir * stats.knockbackForce;
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null) {
                playerHealth.TakeDamage(Mathf.RoundToInt(stats.attackDamage), knockback);
            }
        }
    }

    void Jump() {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);
        animator.SetTrigger("Jump");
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
        stats.health -= amount;
        if (stats.health <= 0) {
            Die();
        }
        Debug.Log("Enemy took damage. Current health: " + stats.health);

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

        if (frontCheck != null) {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(frontCheck.position, 0.1f);
        }
    }
}
