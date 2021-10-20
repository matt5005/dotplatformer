using System;
using UnityEngine;

public class ScreenCaptureAgent : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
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
