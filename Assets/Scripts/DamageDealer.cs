using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [Range(1, 200)]
    [SerializeField]
    private int Damage = 100;

    public int GetDamage()
    {
        return Damage;
    }

    public void SelfDestroy()
    {
        Destroy(gameObject);
    }
}
