using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickup : Pickup
{
    [SerializeField]
    private int Amount = 100;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var gameSession = FindObjectOfType<GameSession>();
        gameSession.GainScore(Amount);
        Debug.Log($"Score added: {Amount}");
        base.Pick();
    }
}
