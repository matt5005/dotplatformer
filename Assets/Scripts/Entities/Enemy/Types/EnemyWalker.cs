using Menus;
using UnityEngine;

namespace Entities.Enemy.Types
{
    public class EnemyWalker : Enemy
    {
        private const float OffsetOnChangeDirection = 0.1f;

        private BoxCollider2D _feetCollider;

        [SerializeField]
        private CircleCollider2D groundScannerCollider;

        public override void UpdateSkin()
        {
            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.EnemyWalkerSkinKey);
            if (Animator != null && animatorControllers?.Length >= (skinIndex + 1))
            {
                Animator.runtimeAnimatorController = animatorControllers[skinIndex];
            }
        }

        private void AdjustDirection()
        {
            var areFeetTouchingGround = _feetCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground));
            if (!areFeetTouchingGround)
            {
                return;
            }

            var isWalkingIntoWall = BodyCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground));
            if (isWalkingIntoWall)
            {
                Flip();
                var enemyTransform = transform;
                var transformPosition = enemyTransform.position;
                transformPosition = new Vector2(
                    transformPosition.x + OffsetOnChangeDirection * enemyTransform.localScale.x,
                    transformPosition.y);
                enemyTransform.position = transformPosition;
                Rigidbody.linearVelocity = -Rigidbody.linearVelocity;
                return;
            }

            var isGroundInFront = groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground));
            if (isGroundInFront)
            {
                return;
            }
            Flip();
            Rigidbody.linearVelocity = -Rigidbody.linearVelocity;
        }

        private void Move()
        {
            Rigidbody.linearVelocity = new Vector2(speed * Mathf.Sign(transform.localScale.x), Rigidbody.linearVelocity.y);
        }

        private void Start()
        {
            Initialize();
            _feetCollider = GetComponent<BoxCollider2D>();

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.EnemyWalkerSkinKey);
            Animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }

        private void Update()
        {
            if (!IsStunned())
            {
                Move();
                AdjustDirection();
            }

            UpdateAnimationStatus();
        }
    }
}