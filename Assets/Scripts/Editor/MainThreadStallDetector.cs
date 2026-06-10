// Save this file as Assets/Editor/MainThreadStallDetector.cs
// It will run automatically in the Unity Editor.

//using UnityEditor;
//using UnityEngine;
//using System.Diagnostics;
/*
[InitializeOnLoad]
public static class MainThreadStallDetector
{
    private static Stopwatch stopwatch;
    private static double lastTime;
    private const double StallThresholdMs = 200; // Adjust threshold as needed

    static MainThreadStallDetector()
    {
        stopwatch = new Stopwatch();
        stopwatch.Start();
        lastTime = EditorApplication.timeSinceStartup;

        // Subscribe to the editor update loop
        EditorApplication.update += CheckForStall;
        UnityEngine.Debug.Log("[StallDetector] Main Thread Stall Detector initialized.");
    }

    private static void CheckForStall()
    {
        double currentTime = EditorApplication.timeSinceStartup;
        double deltaMs = (currentTime - lastTime) * 1000.0;
        lastTime = currentTime;

        if (deltaMs > StallThresholdMs)
        {
            UnityEngine.Debug.LogWarning(
                $"[StallDetector] Main thread stall detected: {deltaMs:F1} ms\n" +
                $"Stack Trace:\n{new System.Diagnostics.StackTrace(true)}"
            );
        }
    }
}*/
