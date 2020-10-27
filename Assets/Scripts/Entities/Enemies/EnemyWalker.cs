using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWalker : Entity
{
    private Collider2D _groundScannerCollider;
    private Collider2D _wallScannerCollider;

    #region Engine

    void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        _groundScannerCollider = GetComponent<BoxCollider2D>();
        _wallScannerCollider = GetComponent<CircleCollider2D>();
    }

    void Update()
    {
        if (!IsAlixe)
        {
            return;
        }
        
        Move();
        AdjustDirection();
    }

    #endregion

    #region Entity overrides

    protected override void Flip()
    {
        transform.localScale = new Vector2(-(Mathf.Sign(transform.localScale.x)), 1f);
        Rigidbody.velocity = new Vector2(0f, Rigidbody.velocity.y);
    }

    protected override void Move()
    {
        var directionSign = Mathf.Sign(transform.localScale.x);
        var speed = directionSign * RunSpeedTotal;

        Rigidbody.velocity = new Vector2(speed, Rigidbody.velocity.y);
    }

    #endregion

    private bool IsMovingRight()
    {
        return transform.localScale.x > 0;
    }

    private void AdjustDirection()
    {
        var isWallOrEnemyInFront =
            _wallScannerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground, LayerNames.Enemy, LayerNames.Player));
        var isGroundInFront =
            _groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));

        if (!isGroundInFront || isWallOrEnemyInFront)
        {
            Flip();
        }
    }

    #region Damage handling

    protected override void Die()
    {
        IsAlixe = false;

        //TODO: animate death
    }

    public override void GetDamage(float damage)
    {
        base.GetDamage(damage);

        //TODO: animate damage dealt
    }

    #endregion
}
