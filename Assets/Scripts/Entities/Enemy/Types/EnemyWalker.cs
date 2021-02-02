using Common;
using UnityEngine;

namespace Entities.Enemy.Types
{
    public class EnemyWalker : Enemy
    {
        private const float OffsetOnChangeDirection = 0.1f;

        private CircleCollider2D _groundScannerCollider;
        private BoxCollider2D _feetCollider;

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
            Rigidbody.velocity = new Vector2(speed * Mathf.Sign(transform.localScale.x), Rigidbody.velocity.y);
        }

        private void AdjustDirection()
        {
            var areFeetTouchingGround = _feetCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));
            if (!areFeetTouchingGround)
            {
                return;
            }

            var isWalkingIntoWall = BodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));
            if (isWalkingIntoWall)
            {
                Flip();
                var transformPosition = transform.position;
                transformPosition = new Vector2(
                    transformPosition.x + OffsetOnChangeDirection * transform.localScale.x,
                    transformPosition.y);
                transform.position = transformPosition;
                Rigidbody.velocity = -Rigidbody.velocity;
                return;
            }

            var isGroundInFront = _groundScannerCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));
            if (isGroundInFront)
            {
                return;
            }
            Flip();
            Rigidbody.velocity = -Rigidbody.velocity;
            return;
        }
    }
}
