using UnityEngine;
using System.Collections;

public class LoopingPrefab : MonoBehaviour {
    [Header("Movement Settings")]
    public float speed = 2f;          // travel speed
    public float distance = 5f;       // travel distance
    public float delayTime = 1f;      // pause at ends

    public enum MovementType { Horizontal, Vertical, ReverseHorizontal, ReverseVertical }
    public MovementType movementType = MovementType.Horizontal;

    [Header("Activation Settings")]  // only move when player steps on
    public bool requirePlayerStep = false;
    private bool playerOnPlatform = false;

    [Header("Reset Settings")]
    public bool resetWhenInactive = true;
    public float resetDelay = 3f;     // seconds before reset
    public float resetSpeed = 2f;     // speed of smooth reset

    private Vector3 startPos;
    private bool movingPositive = true;
    private bool isDelaying = false;
    private float traveled = 0f;      // track distance moved
    private Coroutine resetRoutine;

    void Start() {
        startPos = transform.position;
    }

    void Update() {
        // If platform requires player step and player is not on it
        if (requirePlayerStep && !playerOnPlatform) {
            if (resetWhenInactive && resetRoutine == null) {
                resetRoutine = StartCoroutine(ResetPlatformAfterDelay());
            }
            return; // stop moving until player steps on
        }

        // Cancel reset if player is back
        if (resetRoutine != null) {
            StopCoroutine(resetRoutine);
            resetRoutine = null;
        }

        if (!isDelaying) {
            float step = speed * Time.deltaTime;
            Vector3 direction = GetDirection();

            if (movingPositive) {
                transform.position += direction * step;
                traveled += step;
                if (traveled >= distance) {
                    StartCoroutine(SwitchDirection(false));
                }
            } else {
                transform.position -= direction * step;
                traveled += step;
                if (traveled >= distance) {
                    StartCoroutine(SwitchDirection(true));
                }
            }
        }
    }

    private Vector3 GetDirection() {
        switch (movementType) {
            case MovementType.Vertical: return Vector3.up;
            case MovementType.ReverseVertical: return Vector3.down;
            case MovementType.ReverseHorizontal: return Vector3.left;
            default: return Vector3.right; // Horizontal
        }
    }

    private IEnumerator SwitchDirection(bool newDirection) {
        isDelaying = true;
        yield return new WaitForSeconds(delayTime);
        movingPositive = newDirection;
        traveled = 0f; // reset distance tracker
        isDelaying = false;
    }

    private IEnumerator ResetPlatformAfterDelay() {
        yield return new WaitForSeconds(resetDelay);

        // Smoothly move back to start position
        while (Vector3.Distance(transform.position, startPos) > 0.01f) {
            transform.position = Vector3.Lerp(transform.position, startPos, Time.deltaTime * resetSpeed);
            yield return null;
        }

        transform.position = startPos;
        movingPositive = true;
        traveled = 0f;
        Debug.Log("Platform smoothly reset to default position.");
    }

    // Detect player stepping on platform
    private void OnTriggerEnter2D(Collider2D other) {
        if (requirePlayerStep && other.CompareTag("Player")) {
            playerOnPlatform = true;
        }
        Debug.Log("Player stepped on platform");
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (requirePlayerStep && other.CompareTag("Player")) {
            playerOnPlatform = false;
        }
    }

    // Carry player along with platform
    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.collider.CompareTag("Player")) {
            collision.collider.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision) {
        if (collision.collider.CompareTag("Player")) {
            collision.collider.transform.SetParent(null);
        }
    }

    //  Gizmo Preview in Scene View
    void OnDrawGizmosSelected() {
        Gizmos.color = Color.cyan;

        // Always use the stored start position 
        Vector3 origin = Application.isPlaying ? startPos : transform.position;
        Vector3 direction = GetDirection();

        // Draw line showing travel path
        Gizmos.DrawLine(origin, origin + direction * distance);

        // Draw collider shape at start and end positions
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) {
            DrawColliderGizmo(col, origin);
            DrawColliderGizmo(col, origin + direction * distance);
        }
    }

    private void DrawColliderGizmo(Collider2D col, Vector3 position) {
        if (col is BoxCollider2D box) {
            Vector3 size = new Vector3(box.size.x, box.size.y, 0);
            Vector3 offset = box.offset;
            Gizmos.DrawWireCube(position + (Vector3)offset, size);
        } else if (col is CircleCollider2D circle) {
            Gizmos.DrawWireSphere(position + (Vector3)circle.offset, circle.radius);
        } else if (col is CapsuleCollider2D capsule) {
            Vector3 size = new Vector3(capsule.size.x, capsule.size.y, 0);
            Vector3 offset = capsule.offset;
            Gizmos.DrawWireCube(position + (Vector3)offset, size); 
        }
    }
}
