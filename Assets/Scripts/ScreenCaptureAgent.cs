using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScreenCaptureAgent : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            CaptureScreenshot();
        }
    }

    private static void CaptureScreenshot()
    {
        if (!Debug.isDebugBuild)
        {
            return;
        }

        var screenshotFileName = $"Retros_{DateTime.Now:yyyy-dd-M--HH-mm-ss}.png";
        Debug.Log($"Screenshot captured: {screenshotFileName}");
        ScreenCapture.CaptureScreenshot(screenshotFileName);
    }
}
