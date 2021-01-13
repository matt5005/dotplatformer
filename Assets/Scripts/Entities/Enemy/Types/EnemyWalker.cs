using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWalker : Enemy
{
    private const float OffsetOnChangeDirection = 0.1f;

    private CircleCollider2D _groundScannerCollider = null;

    private void Start()
    {
        base.Initialize();
        _groundScannerCollider = GetComponent<CircleCollider2D>();
    }

    private void Update()
    {
        Move();
        AdjustDirection();
    }

    private void Move()
    {
        Rigidbody.velocity = new Vector2(Speed * Mathf.Sign(transform.localScale.x), Rigidbody.velocity.y);
    }

    private void AdjustDirection()
    {
        var isWalkingIntoWall = _bodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));

        if (isWalkingIntoWall)
        {
            Flip();
            transform.position = new Vector2(
                transform.position.x + OffsetOnChangeDirection * transform.localScale.x,
                transform.position.y);
            return;
        }

        var isGroundInFront = _groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));

        if (!isGroundInFront)
        {
            Flip();
            return;
        }
    }
}
