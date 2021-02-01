using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWalker : Enemy
{
    private const float OffsetOnChangeDirection = 0.1f;

    private CircleCollider2D _groundScannerCollider = null;
    private BoxCollider2D _feetCollider = null;

    private void Start()
    {
        base.Initialize();
        _groundScannerCollider = GetComponent<CircleCollider2D>();
        _feetCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        Move();
        AdjustDirection();
        UpdateAnimationStatus();
    }

    private void Move()
    {
        Rigidbody.velocity = new Vector2(Speed * Mathf.Sign(transform.localScale.x), Rigidbody.velocity.y);
    }

    private void AdjustDirection()
    {
        var areFeetTouchingGround = _feetCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));
        if (!areFeetTouchingGround)
        {
            return;
        }

        var isWalkingIntoWall = _bodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));
        if (isWalkingIntoWall)
        {
            Flip();
            transform.position = new Vector2(
                transform.position.x + OffsetOnChangeDirection * transform.localScale.x,
                transform.position.y);
            Rigidbody.velocity = -Rigidbody.velocity;
            return;
        }

        var isGroundInFront = _groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));
        if (!isGroundInFront)
        {
            Flip();
            Rigidbody.velocity = -Rigidbody.velocity;
            return;
        }
    }

    protected override void UpdateAnimationStatus()
    {
        if (Durability <= 0)
        {
            Animator.SetTrigger("Die");
            return;
        }

        if (Mathf.Abs(Rigidbody.velocity.x) > 0)
        {
            Animator.SetTrigger("Run");
            return;
        }

        Animator.SetTrigger("Idle");
    }
}
