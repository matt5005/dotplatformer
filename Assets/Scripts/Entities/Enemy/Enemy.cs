using UnityEngine;

namespace Entities.Enemy
{
    public abstract class Enemy : Entity
    {
        protected CapsuleCollider2D BodyCollider = null;

        protected override void Die()
        {
            IsAlive = false;
        }

        protected void Initialize()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Animator = GetComponent<Animator>();

            BodyCollider = GetComponent<CapsuleCollider2D>();
        }

        protected override void Flip()
        {
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
        }

        protected virtual void UpdateAnimationStatus()
        {
            if (!IsAlive || durability <= 0)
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
}
