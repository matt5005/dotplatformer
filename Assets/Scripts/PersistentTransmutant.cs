using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistentTransmutant : MonoBehaviour, ITransmutant
{
    [SerializeField]
    private PlayerType TransformationTargetType = PlayerType.Red;

    public void Transform(IMutableEntity player)
    {
        player.Transform(TransformationTargetType);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<IMutableEntity>();
        Transform(player);
    }
}
