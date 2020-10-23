using System;
using UnityEngine;

public class TransformationPickup : Pickup
{
    [SerializeField]
    private PlayerType TransformationTargetType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        base.Pick();

        Transform();
    }

    private void Transform()
    {
        SpawnVFX();
        
        
    }

    private void SpawnVFX()
    {
        throw new NotImplementedException();
    }
}