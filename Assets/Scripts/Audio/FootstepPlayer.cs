using UnityEngine;
using System.Collections.Generic;

public class FootstepPlayer : MonoBehaviour {
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Footstep Settings")]
    [SerializeField] private float minStepInterval = 0.25f;
    [SerializeField] private float defaultFootstepVolume = 1f;
    [SerializeField] private AudioClip defaultFootstepClip;

    [System.Serializable]
    public class SurfaceAudioEntry {
        public string surfaceTag;
        public AudioClip[] clips;
    }

    [SerializeField] private List<SurfaceAudioEntry> surfaceAudioList;

    private float stepTimer = 0f;
    private Rigidbody2D rb;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        if (groundCheck == null || AudioManager.Instance == null) return;

        bool isMoving = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        bool isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isMoving && isGrounded) {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f) {
                stepTimer = minStepInterval;
                PlayFootstep();
            }
        }
    }

    private void PlayFootstep() {
        Collider2D hit = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (hit == null) return;

        AudioClip clip = defaultFootstepClip;
        string tag = hit.tag;

        foreach (SurfaceAudioEntry entry in surfaceAudioList) {
            if (entry.surfaceTag == tag && entry.clips != null && entry.clips.Length > 0) {
                clip = entry.clips[Random.Range(0, entry.clips.Length)];
                break;
            }
        }

        if (clip != null) {
            AudioManager.Instance.PlaySFX(clip, defaultFootstepVolume);
        }
    }
}
