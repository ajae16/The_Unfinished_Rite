using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {
    public PlayerRuntimeStats stats;   // stats reference
    public Action actionModule; // action script

    private InputSystem_Actions controls;
    private Vector2 moveInput;
    private InteractionModule interactionModule;
    private SpriteRenderer spriteRenderer;
    private CapsuleCollider2D capsuleCollider;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded;
    private bool inSteppingObject; 
    private bool inPlatform;
    private bool facingRight = true;
    private bool isClimbing = false;
    private bool isAttacking = false;
    private float attackTimer = 0f;
    private LampGas lampGas;
    public SwordMechanics sword;

    [Header("Audio")]
    [SerializeField] private AudioClip attackBarkClip;

    [Header("Ground Check")]
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    [Header("Ladder Settings")]
    public LayerMask oneWayPlatformLayer;
    public float dropThroughDuration = 0.3f;

    // --- Collider Settings ---
    // Capsule stand
    private Vector2 standSize;
    private Vector2 standOffset;
    // Capsule crouch
    private Vector2 crouchSize   = new Vector2(2.0f, 2.0f);
    private Vector2 crouchOffset = new Vector2(0f, 0f);

    void Awake() {
        controls = new InputSystem_Actions();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        interactionModule = GetComponent<InteractionModule>();
        lampGas = GetComponent<LampGas>();

        actionModule = GetComponent<Action>();

        // Save default collider values
        standSize = capsuleCollider.size;
        standOffset = capsuleCollider.offset;

        rb.freezeRotation = true;
    }

    void OnEnable() {
        controls.Player.Enable();
        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;
        controls.Player.Jump.performed += ctx => Jump();
        controls.Player.Attack.performed += ctx => TryAttackOrInteract(); // Left click Attack/Interact hybrid
        controls.Player.Crouch.performed += ctx => Crouch(true);
        controls.Player.Crouch.canceled += ctx => Crouch(false);
        controls.Player.Lamp.performed += ctx => ToggleLamp();
        controls.Player.Heal.performed += ctx => actionModule.PerformHeal();
        controls.Player.Refill.performed += ctx => actionModule.PerformRefill();
    }

    void OnDisable() {
        controls.Player.Disable();
    }

    void FixedUpdate() {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        inSteppingObject = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, LayerMask.GetMask("Destructible"));
        inPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, oneWayPlatformLayer);

        // Prevent movement while attacking
        if (isAttacking) {
            attackTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = Vector2.zero; // keep stopped
            if (attackTimer <= 0f) isAttacking = false; // unlock movement
            return; // skip rest of movement logic
        }

        if (isClimbing) {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(moveInput.x * stats.moveSpeed, moveInput.y * stats.climbSpeed);
        } else {
            rb.gravityScale = 3f;
            bool isCrouching = animator.GetBool("Crouch");

            if (isCrouching && moveInput.x != 0) {
                // Use crouchSpeed instead of moveSpeed
                rb.linearVelocity = new Vector2(moveInput.x * stats.crouchSpeed, rb.linearVelocity.y);
                animator.SetBool("CrouchWalk", true);
            } else {
                rb.linearVelocity = new Vector2(moveInput.x * stats.moveSpeed, rb.linearVelocity.y);
                animator.SetBool("CrouchWalk", false);
            }
        }

        if (!isClimbing) {
            if (moveInput.x > 0 && !facingRight) Flip();
            else if (moveInput.x < 0 && facingRight) Flip();
        }

        animator.SetBool("Run", moveInput.x != 0 && (isGrounded || inPlatform || inSteppingObject) && !isClimbing && !animator.GetBool("Crouch"));
        animator.SetBool("ClimbLadder", isClimbing && moveInput.y != 0);

        if (moveInput.y < -0.5f && inPlatform) {
            Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, oneWayPlatformLayer);
            if (platform != null) StartCoroutine(DropThrough(platform));
        }
    }

    private void Jump() {
        if ((isGrounded || inSteppingObject || inPlatform) && !isClimbing) {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);
            animator.SetTrigger("Jump");
        }
    }

    private void TryAttackOrInteract() {
        // First try mouse pointer interaction
        if (interactionModule.InteractAtMouse(gameObject)) return;
        Attack();
    }

    private void Attack() {
        bool isCrouching = animator.GetBool("Crouch");
        // Prevent attack if crouching or climbing
        if (isCrouching || isClimbing || !isGrounded) return;

        // Trigger attack
        isAttacking = true;
        attackTimer = stats.attackLockTime; // how long player is locked during attack

        rb.linearVelocity = Vector2.zero; // full stop
        animator.SetTrigger("Attack");

        // Tell sword to activate hitbox
        if (sword != null) sword.Attack(stats.attackDamage);
        if (attackBarkClip != null && AudioManager.Instance != null) AudioManager.Instance.PlaySFX(attackBarkClip);
    }

    private void Crouch(bool isCrouching) {
        animator.SetBool("Crouch", isCrouching);
        capsuleCollider.size = isCrouching ? crouchSize : standSize;
        capsuleCollider.offset = isCrouching ? crouchOffset : standOffset;
    }

    private void Flip() {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    void OnTriggerStay2D(Collider2D collision) {
        if (collision.CompareTag("Ladder") && moveInput.y > 0) {
            isClimbing = true;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Ladder")) isClimbing = false;
    }

    private System.Collections.IEnumerator DropThrough(Collider2D platform) {
        Physics2D.IgnoreCollision(capsuleCollider, platform, true);
        yield return new WaitForSeconds(dropThroughDuration);
        Physics2D.IgnoreCollision(capsuleCollider, platform, false);
    }

    private void ToggleLamp() {
        if (lampGas != null) {
            bool newState = !lampGas.lampActive; 
            lampGas.ToggleLamp(newState);
            animator.SetBool("LampOn", newState); 
        }
    }
}
