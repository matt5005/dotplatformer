using System;
using TMPro;
using UnityEngine;

public class StunCountdownPopup : MonoBehaviour
{
    private TextMeshPro _countdownTextMesh;
    private TimeSpan _stunTimeLeft;

    public void Setup(TimeSpan timeLeft)
    {
        _stunTimeLeft = timeLeft;
        _countdownTextMesh.SetText(_stunTimeLeft.ToString("ss"));
        _countdownTextMesh.ForceMeshUpdate();
    }

    private void Awake()
    {
        _countdownTextMesh = transform.GetComponent<TextMeshPro>();
    }

    private void Update()
    {
        var previousTime = _stunTimeLeft;
        _stunTimeLeft -= TimeSpan.FromSeconds(Time.deltaTime);

        _countdownTextMesh.SetText(_stunTimeLeft.ToString("ss"));

        if (Mathf.RoundToInt((float)previousTime.TotalSeconds) != Mathf.RoundToInt((float)_stunTimeLeft.TotalSeconds))
        {
            _countdownTextMesh.color =
            new Color(_countdownTextMesh.color.r,
            _countdownTextMesh.color.g,
            _countdownTextMesh.color.b,
            1);
        }

        const float messageSpeedCoefficient = 1.6f;
        _countdownTextMesh.color =
            new Color(_countdownTextMesh.color.r,
            _countdownTextMesh.color.g,
            _countdownTextMesh.color.b,
            _countdownTextMesh.color.a - (Time.deltaTime * messageSpeedCoefficient));
        _countdownTextMesh.ForceMeshUpdate();
    }
}