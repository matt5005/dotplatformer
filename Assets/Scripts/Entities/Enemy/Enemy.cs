using Assets.Scripts;
using Assets.Scripts.Entities;
using Assets.Scripts.Levels.Serialization;
using System;
using UnityEngine;

namespace Entities.Enemy
{
    public abstract class Enemy : Entity
    {
        [SerializeField]
        private StunCountdownPopup _stunPopup = null;

        public DifficultyLevelType DifficultyLevel { get; private set; } = DifficultyLevelType.Easy;

        protected const float StunTimeInSeconds = 2f;

        protected CapsuleCollider2D BodyCollider;

        private static readonly int DieAction = Animator.StringToHash("Die");
        private static readonly int RunAction = Animator.StringToHash("Run");
        private static readonly int IdleAction = Animator.StringToHash("Idle");
        private static readonly int StunnedAction = Animator.StringToHash("Stunned");

        protected float timeStunned = 0f;
        private bool _isStunned = false;

        public bool IsStunnedState
        {
            get => _isStunned;
            protected set
            {
                _isStunned = value;
                gameObject.layer = LayerMask.NameToLayer(value ? Names.Layers.StunnedEnemy : Names.Layers.Enemy);
            }
        }

        public void SetSpeed(float speedValue)
        {
            speed = speedValue;
        }

        public void SetJumpPower(float jumpValue)
        {
            jumpPower = jumpValue;
        }

        public void SetDifficultyLevel(DifficultyLevelType difficultyLevel)
        {
            DifficultyLevel = difficultyLevel;
        }

        public virtual void Stun(GameObject stunEffect = null)
        {
            IsStunnedState = true;
            timeStunned = 0f;
            Rigidbody.velocity = Vector2.zero;

            if (stunEffect != null)
            {
                var stunEffectInstance = Instantiate(stunEffect, transform.position, Quaternion.identity, transform);
                Destroy(stunEffectInstance, StunTimeInSeconds);
            }

            if (_stunPopup != null)
            {
                var popupPosition = transform.position + new Vector3(0, 0.14f, 0);
                var stunCountdownPopupInstance = Instantiate(_stunPopup, popupPosition, Quaternion.identity, this.transform);
                var stunCountdownPopup = stunCountdownPopupInstance.GetComponent<StunCountdownPopup>();
                stunCountdownPopup.Setup(TimeSpan.FromSeconds(StunTimeInSeconds));
            }

            StartCoroutine(GameSession.ScreenShake(1.25f, 5f, .2f));
        }

        protected virtual void Unstun()
        {
            IsStunnedState = false;
            timeStunned = 0f;
        }

        public abstract void UpdateSkin();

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

            if (IsStunnedState)
            {
                Animator.SetTrigger(StunnedAction);
                return;
            }

            if (Mathf.Abs(Rigidbody.velocity.x) > 0)
            {
                Animator.SetTrigger(RunAction);
                return;
            }

            Animator.SetTrigger(IdleAction);
        }

        protected bool IsStunned()
        {
            if (IsStunnedState)
            {
                timeStunned += Time.deltaTime;
                if (timeStunned >= StunTimeInSeconds)
                {
                    Unstun();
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