using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : Entity
{
    protected CapsuleCollider2D _bodyCollider = null;
    protected BoxCollider2D _feetCollider = null;

    protected override void Die()
    {
        throw new System.NotImplementedException();
    }

    protected void Initialize()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        _bodyCollider = GetComponent<CapsuleCollider2D>();
        _feetCollider = GetComponent<BoxCollider2D>();
    }

    protected override void Flip()
    {
        transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
    }

    protected abstract void UpdateAnimationStatus();
}
