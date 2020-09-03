using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float Speed = 10f;

    [SerializeField]
    private float Damage = 25f;

    void Update()
    {
        transform.Translate(Vector2.up * Time.deltaTime * Speed);
    }

    public float GetDamage()
    {
        return Damage;
    }
}
