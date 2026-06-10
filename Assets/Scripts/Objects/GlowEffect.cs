using UnityEngine;

public class GlowEffect : MonoBehaviour {
    private SpriteRenderer sr;
    public Material normalMaterial;
    public Material glowMaterial;

    void Awake() {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetGlow(bool active) {
        if (sr != null) {
            sr.material = active ? glowMaterial : normalMaterial;
        }
    }

    void OnDisable() {
        // Reset to normal when object is disabled/destroyed
        if (sr != null) sr.material = normalMaterial;
    }
}