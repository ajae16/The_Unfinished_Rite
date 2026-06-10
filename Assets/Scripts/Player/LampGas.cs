using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LampGas : MonoBehaviour {
    public PlayerRuntimeStats stats;
    public bool lampActive = false;

    [Header("Lamp Light Settings")]
    public Light2D freeformLight;
    public Light2D pointLight;

    public float normalRange = 5f;
    public float reducedRange = 3f;
    public float criticalRange = 1f;

    public float normalIntensity = 1f;
    public float reducedIntensity = 0.5f;
    public float criticalIntensity = 0.2f;

    public float transitionSpeed = 5f;

    void Start() {
        if (freeformLight != null) {
            freeformLight.intensity = normalIntensity;
            freeformLight.enabled = lampActive;
        }
        if (pointLight != null) {
            pointLight.pointLightOuterRadius = normalRange;
            pointLight.intensity = normalIntensity;
            pointLight.enabled = lampActive;
        }
    }

    void Update() {
        if (lampActive) {
            stats.currentGas -= stats.gasDrainRate * Time.deltaTime;
            stats.currentGas = Mathf.Clamp(stats.currentGas, 0, stats.maxGas);

            float gasPercent = (stats.currentGas / stats.maxGas) * 100f;

            float targetRange = normalRange;
            float targetIntensity = normalIntensity;

            if (gasPercent <= 10f) {
                targetRange = criticalRange;
                targetIntensity = criticalIntensity;
            }
            else if (gasPercent <= 30f) {
                targetRange = reducedRange;
                targetIntensity = reducedIntensity;
            }

            if (pointLight != null) {
                pointLight.pointLightOuterRadius = Mathf.Lerp(
                    pointLight.pointLightOuterRadius,
                    targetRange,
                    Time.deltaTime * transitionSpeed
                );
                pointLight.intensity = Mathf.Lerp(
                    pointLight.intensity,
                    targetIntensity,
                    Time.deltaTime * transitionSpeed
                );
            }

            if (freeformLight != null) {
                freeformLight.intensity = Mathf.Lerp(
                    freeformLight.intensity,
                    targetIntensity,
                    Time.deltaTime * transitionSpeed
                );
            }

            if (stats.currentGas <= 0) {
                lampActive = false;
                if (freeformLight != null) freeformLight.enabled = false;
                if (pointLight != null) pointLight.enabled = false;
                Debug.Log("Lamp gas depleted!");
            }
        }
    }

    public void ToggleLamp(bool active) {
        lampActive = active;
        if (freeformLight != null) freeformLight.enabled = lampActive;
        if (pointLight != null) pointLight.enabled = lampActive;
        Debug.Log("Lamp toggled: " + lampActive);
    }

    public void RefillGas(float amount) {
        stats.currentGas = Mathf.Clamp(stats.currentGas + amount, 0, stats.maxGas);
        Debug.Log("Lamp gas refilled. Current gas: " + stats.currentGas);
    }
}
