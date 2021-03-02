using Common;
using Entities.Player;
using System;
using UnityEngine;

public class Lamp : MonoBehaviour
{
    public DateTime? ActivationTime { get; private set; } = null;

    [SerializeField]
    private GameObject lights;

    private CircleCollider2D _radarCollider;

    private void Start()
    {
        _radarCollider = GetComponent<CircleCollider2D>();
    }

    public void Deactivate()
    {
        lights.SetActive(false);
        ActivationTime = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var isPlayerInRange = _radarCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Player));
        if (!isPlayerInRange)
        {
            return;
        }

        if (!FindObjectOfType<Player>().IsAlive)
        {
            return;
        }

        lights.SetActive(true);
        ActivationTime = DateTime.Now;
    }
}