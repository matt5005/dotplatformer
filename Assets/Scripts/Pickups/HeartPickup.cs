using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartPickup : Pickup
{
    [SerializeField]
    private int LifesGranted = 1;

    private CircleCollider2D _collider = null;

    private void Start()
    {
        _collider = GetComponent<CircleCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var isTouchingPlayer = _collider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Player));
        if (!isTouchingPlayer)
        {
            return;
        }

        var gameSession = FindObjectOfType<GameSession>();
        gameSession.GainLife(LifesGranted);
        base.Pick();
    }
}
