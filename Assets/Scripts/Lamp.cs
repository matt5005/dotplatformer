using System;
using Entities.Player;
using Menus;
using UnityEngine;

public class Lamp : MonoBehaviour
{
    public DateTime? ActivationTime { get; private set; }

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
        var isPlayerInRange = _radarCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Player));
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

        var gameSession = FindObjectOfType<GameSession>();
        gameSession?.RegisterCheckpoint(transform.position);
        FindObjectOfType<HeadUpDisplay>()?.ShowCheckpointReached();
    }
}
