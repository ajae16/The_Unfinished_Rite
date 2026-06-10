using UnityEngine;
using UnityEngine.Rendering.Universal; // for Light2D

public class DayNightCycle : MonoBehaviour {
    [Header("Global Light Settings")]
    public Light2D globalLight;       // assign your SunLight here
    public Gradient lightColors;      // color over time
    public AnimationCurve lightIntensity; // intensity curve over time
    public float cycleDuration = 60f; // seconds for full day-night cycle

    private float timer;

    void Update() {
        timer += Time.deltaTime;
        float t = (timer % cycleDuration) / cycleDuration; // normalized 0–1

        if (globalLight != null) {
            globalLight.color = lightColors.Evaluate(t);
            globalLight.intensity = lightIntensity.Evaluate(t);
        }
    }
}