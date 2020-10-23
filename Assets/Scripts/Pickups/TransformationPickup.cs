using System;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class TransformationPickup : Pickup, ITransmutant
{
    [SerializeField]
    private PlayerType TransformationTargetType;

    [SerializeField]
    private GameObject PickupVFX = null;

    public void Transform(IMutableEntity player)
    {
        SpawnVFX();
        player.Transform(TransformationTargetType);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        base.Pick();

        var player = other.GetComponent<IMutableEntity>();
        Transform(player);
    }

    private void SpawnVFX()
    {
        if (PickupVFX == null)
        {
            return;
        }

        PickupVFX.transform.localScale = new Vector3(10, 10, 10);

        var system = PickupVFX.GetComponent<ParticleSystem>();
        var mainModule = system.main;
        mainModule.startColor = GetColorVFX();

        var renderer = PickupVFX.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerName = "Foreground";

        var effect = Instantiate(PickupVFX, transform.position, Quaternion.identity);
        Destroy(effect, .5f);
    }

    private MinMaxGradient GetColorVFX()
    {
        Color latterColor = Color.black;
        switch (TransformationTargetType)
        {
            case PlayerType.Red:
                {
                    latterColor = Color.red;
                    break;
                }
            case PlayerType.Green:
                {
                    latterColor = Color.green;
                    break;
                }
            case PlayerType.Grey:
                {
                    latterColor = Color.yellow;
                    break;
                }
            case PlayerType.Blue:
                {
                    latterColor = Color.blue;
                    break;
                }
        }

        var gradient = new MinMaxGradient(Color.white, latterColor);
        return gradient;
    }
}