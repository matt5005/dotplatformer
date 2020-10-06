using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWalker : Entity
{
    private BoxCollider2D _groundScannerCollider;

    #region Engine

    void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        _groundScannerCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        Move();
        AdjustDirection();
    }

    #endregion

    #region Entity overrides

    protected override void Flip()
    {
        transform.localScale = new Vector2(-(Mathf.Sign(Rigidbody.velocity.x)), 1f);
    }

    protected override void Move()
    {
        var isMovingRight = IsMovingRight();
        Rigidbody.velocity = new Vector2(isMovingRight ? RunSpeed : -RunSpeed, Rigidbody.velocity.y);
    }

    #endregion

    private void OnTriggerEnter2D(Collider2D other)
    {
        Flip();
    }

    private bool IsMovingRight()
    {
        return transform.localScale.x > 0;
    }

    private void AdjustDirection()
    {
        var isGroundInFront = _groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
        if (!isGroundInFront)
        {
            Flip();
        }
    }
}
