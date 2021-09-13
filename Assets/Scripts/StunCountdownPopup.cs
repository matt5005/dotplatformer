using System;
using TMPro;
using UnityEngine;

public class StunCountdownPopup : MonoBehaviour
{
    private TextMeshProUGUI _countdownTextMesh;
    private TimeSpan _stunTimeLeft;

    public void Setup(TimeSpan timeLeft)
    {
        _stunTimeLeft = timeLeft;
        _countdownTextMesh.SetText(Mathf.RoundToInt((float)_stunTimeLeft.TotalSeconds).ToString());
        _countdownTextMesh.ForceMeshUpdate();
    }

    private void Awake()
    {
        _countdownTextMesh = transform.GetComponentInChildren<TextMeshProUGUI>();

        var canvas = GetComponent<Canvas>();
        canvas.worldCamera = Camera.main;
    }

    private void Update()
    {
        _stunTimeLeft -= TimeSpan.FromSeconds(Time.deltaTime);
        _countdownTextMesh.SetText(Mathf.RoundToInt((float)_stunTimeLeft.TotalSeconds).ToString());

        if(_stunTimeLeft.TotalSeconds <= 0)
        {
            Destroy(gameObject);
        }
    }
}