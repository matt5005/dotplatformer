using System;
using UnityEngine;

public class ScreenCaptureAgent : MonoBehaviour
{
    public InputMaster _controls;

    void Awake()
    {
        _controls = new InputMaster();
        _controls.MediaControl.ScreenCapture.performed += _ => CaptureScreenshot();
    }

    private void CaptureScreenshot()
    {
        if (!Debug.isDebugBuild)
        {
            return;
        }

        var screenshotFileName = $"Retros_{DateTime.Now:yyyy-dd-M--HH-mm-ss}.png";
        Debug.Log($"Screenshot captured: {screenshotFileName}");
        ScreenCapture.CaptureScreenshot(screenshotFileName);
    }

    private void OnEnable()
    {
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }
}
