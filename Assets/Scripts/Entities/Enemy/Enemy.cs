using UnityEngine;

namespace Entities.Enemy
{
    public abstract class Enemy : Entity
    {
        protected const float StunTimeInSeconds = 2f;

        protected CapsuleCollider2D BodyCollider;

        private static readonly int DieAction = Animator.StringToHash("Die");
        private static readonly int RunAction = Animator.StringToHash("Run");
        private static readonly int IdleAction = Animator.StringToHash("Idle");

        protected float timeStunned = 0f;
        protected bool isStunned = false;

        public void SetSpeed(float speedValue)
        {
            speed = speedValue;
        }

        public void SetJumpPower(float jumpValue)
        {
            jumpPower = jumpValue;
        }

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
            var localScale = transform.localScale;
            localScale = new Vector2(-localScale.x, localScale.y);
            transform.localScale = localScale;
        }

        protected virtual void UpdateAnimationStatus()
        {
            if (!IsAlive || durability <= 0)
            {
                Die();
                Animator.SetTrigger(DieAction);
                return;
            }

            if (Mathf.Abs(Rigidbody.velocity.x) > 0)
            {
                Animator.SetTrigger(RunAction);
                return;
            }

            Animator.SetTrigger(IdleAction);
        }

        public void Stun()
        {
            isStunned = true;
            timeStunned = 0f;
        }

        protected bool IsStunned()
        {
            if (isStunned)
            {
                timeStunned += Time.deltaTime;
                if (timeStunned >= StunTimeInSeconds)
                {
                    isStunned = false;
                    timeStunned = 0f;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }
    }
}