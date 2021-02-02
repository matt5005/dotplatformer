using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : Entity
{
    protected CapsuleCollider2D _bodyCollider = null;

    protected override void Die()
    {
        IsAlixe = false;
    }

    protected void Initialize()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        _bodyCollider = GetComponent<CapsuleCollider2D>();
    }

    protected override void Flip()
    {
        transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
    }

    protected virtual void UpdateAnimationStatus()
    {
        if (!IsAlixe || Durability <= 0)
        {
            Die();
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
