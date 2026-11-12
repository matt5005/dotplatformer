using System;
using Level_Design.Levels.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Enemy
{
    public abstract class Enemy : Entity
    {
        [FormerlySerializedAs("_stunPopup")] [SerializeField]
        private StunCountdownPopup stunPopup;

        public DifficultyLevelType DifficultyLevel { get; private set; } = DifficultyLevelType.Easy;

        private const float StunTimeInSeconds = 2f;

        protected CapsuleCollider2D BodyCollider;

        private static readonly int DieAction = Animator.StringToHash("Die");
        private static readonly int RunAction = Animator.StringToHash("Run");
        private static readonly int IdleAction = Animator.StringToHash("Idle");
        private static readonly int StunnedAction = Animator.StringToHash("Stunned");

        private float _timeStunned;
        private bool _isStunned;

        private bool IsStunnedState
        {
            get => _isStunned;
            set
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
            _timeStunned = 0f;
            Rigidbody.linearVelocity = Vector2.zero;
            
            var enemyTransform = transform;

            if (stunEffect != null)
            {
                var stunEffectInstance = Instantiate(stunEffect, enemyTransform.position, Quaternion.identity, enemyTransform);
                Destroy(stunEffectInstance, StunTimeInSeconds);
            }

            if (stunPopup != null)
            {
                var popupPosition = transform.position + new Vector3(0, 0.14f, 0);
                var stunCountdownPopupInstance = Instantiate(stunPopup, popupPosition, Quaternion.identity, enemyTransform);
                var stunCountdownPopup = stunCountdownPopupInstance.GetComponent<StunCountdownPopup>();
                stunCountdownPopup.Setup(TimeSpan.FromSeconds(StunTimeInSeconds));
            }

            StartCoroutine(GameSession.ScreenShake(1.25f, 5f, .2f));
        }

        protected virtual void UnStun()
        {
            IsStunnedState = false;
            _timeStunned = 0f;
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
            var enemyTransform = transform;
            var localScale = enemyTransform.localScale;
            localScale = new Vector2(-localScale.x, localScale.y);
            enemyTransform.localScale = localScale;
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

            if (Mathf.Abs(Rigidbody.linearVelocity.x) > 0)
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
                _timeStunned += Time.deltaTime;
                if (_timeStunned >= StunTimeInSeconds)
                {
                    UnStun();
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