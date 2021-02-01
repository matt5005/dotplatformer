using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFlying : Enemy
{
    [SerializeField]
    private GameObject FumesParticleSystem = null;

    protected override void UpdateAnimationStatus()
    {
        throw new System.NotImplementedException();
    }
}
