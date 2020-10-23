using System;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class TransformationPickup : Pickup, ITransmutant
{
    [SerializeField]
    private PlayerType TransformationTargetType = PlayerType.Red;

    [SerializeField]
    private GameObject PickupVFX = null;

    [Range(0.05f, 2f)]
    [SerializeField]
    private float PickupDecayVFX = 0.25f;

    [Range(0.5f, 20f)]
    [SerializeField]
    private float PickupScaleVFX = 10f;

    [SerializeField]
    private GameObject DecorationVFX = null;

    [Header("Sprites for skin types")]
    [SerializeField]
    private Sprite IntoRed = null;

    [SerializeField]
    private Sprite IntoGreen = null;

    [SerializeField]
    private Sprite IntoGrey = null;

    [SerializeField]
    private Sprite IntoBlue = null;

    private void Start()
    {
        var system = DecorationVFX.GetComponent<ParticleSystem>();
        var mainModule = system.main;
        mainModule.startColor = GetColorByType(TransformationTargetType);

        var spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = GetSpriteByType(TransformationTargetType);
    }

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

        PickupVFX.transform.localScale = new Vector3(PickupScaleVFX, PickupScaleVFX, PickupScaleVFX);

        var system = PickupVFX.GetComponent<ParticleSystem>();
        var mainModule = system.main;
        mainModule.startColor = GetColorByType(TransformationTargetType);

        var renderer = PickupVFX.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerName = "Foreground";

        var effect = Instantiate(PickupVFX, transform.position, Quaternion.identity);
        Destroy(effect, PickupDecayVFX);
    }

    private MinMaxGradient GetColorByType(PlayerType type)
    {
        Color latterColor;

        switch (type)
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
            default:
                throw new System.ArgumentException($"Unsupported player type: {nameof(type)}");
        }

        var gradient = new MinMaxGradient(Color.white, latterColor);
        return gradient;
    }

    private Sprite GetSpriteByType(PlayerType type)
    {
        switch (type)
        {
            case PlayerType.Red:
                return IntoRed;
            case PlayerType.Green:
                return IntoGreen;
            case PlayerType.Grey:
                return IntoGrey;
            case PlayerType.Blue:
                return IntoBlue;
        }

        throw new System.ArgumentException($"Unsupported player type: {nameof(type)}");
    }
}