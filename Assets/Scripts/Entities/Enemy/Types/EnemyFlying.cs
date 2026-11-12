using Menus;
using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Enemy.Types
{
    public class EnemyFlying : Enemy
    {
        [FormerlySerializedAs("DistanceToFlyHorizontally")]
        [SerializeField]
        public float distanceToFlyHorizontally = 1f;

        [FormerlySerializedAs("DistanceToFlyVertically")]
        [SerializeField]
        public float distanceToFlyVertically = 0.5f;

        private int _horizontalMovementSign = 1;

        private Vector3 _initialPosition;

        private int _verticalMovementSign = 1;

        [FormerlySerializedAs("FumesParticleSystem")]
        [SerializeField]
        private GameObject fumesParticleSystem;

        [FormerlySerializedAs("MoveHorizontally")]
        [SerializeField]
        private bool moveHorizontally;

        [FormerlySerializedAs("MoveVertically")]
        [SerializeField]
        private bool moveVertically;

        [FormerlySerializedAs("TiltAngleOnMove")]
        [SerializeField]
        private int tiltAngleOnMove = 5;

        [SerializeField]
        private CircleCollider2D bodyCollider;

        private Color _defaultBodyColor;

        public override void UpdateSkin()
        {
            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.EnemyFlySkinKey);

            if (Animator != null)
            {
                Animator.runtimeAnimatorController = animatorControllers[skinIndex];
            }
        }

        public override void Stun(GameObject stunEffect = null)
        {
            bodyCollider.enabled = false;

            var spriteRenderer = GetComponent<SpriteRenderer>();
            _defaultBodyColor = spriteRenderer.color;
            spriteRenderer.color = new Color(_defaultBodyColor.r, _defaultBodyColor.g, _defaultBodyColor.b, 0.75f);

            base.Stun(stunEffect);
        }

        protected override void UnStun()
        {
            bodyCollider.enabled = true;

            var spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.color = new Color(_defaultBodyColor.r, _defaultBodyColor.g, _defaultBodyColor.b, 1f);

            base.UnStun();
        }

        private void CleanupAfterDeath()
        {
            if (IsAlive)
            {
                return;
            }

            Destroy(fumesParticleSystem);
        }

        private void Move(int horizontalMovementSign, int verticalMovementSign)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, horizontalMovementSign * -tiltAngleOnMove);
            var horizontalMovement = horizontalMovementSign * speed;
            var verticalMovement = verticalMovementSign * jumpPower;

            Rigidbody.linearVelocity = new Vector2(horizontalMovement, verticalMovement);
        }

        private void Start()
        {
            Initialize();
            _initialPosition = transform.position;

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.EnemyFlySkinKey);
            Animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }

        private void Update()
        {
            if (!IsStunned())
            {
                if (Mathf.Abs((_initialPosition - transform.position).x) > distanceToFlyHorizontally)
                {
                    var position = transform.position;
                    var distance = Mathf.Abs((_initialPosition - position).x) - distanceToFlyHorizontally;
                    position -= new Vector3(_horizontalMovementSign * distance, 0f, 0f);
                    transform.position = position;
                    _horizontalMovementSign = -_horizontalMovementSign;
                }

                if (Mathf.Abs((_initialPosition - transform.position).y) > distanceToFlyVertically)
                {
                    var position = transform.position;
                    var distance = Mathf.Abs((_initialPosition - position).y) - distanceToFlyVertically;
                    position -= new Vector3(0f, _verticalMovementSign * distance, 0f);
                    transform.position = position;
                    _verticalMovementSign = -_verticalMovementSign;
                }

                Move(moveHorizontally ? _horizontalMovementSign : 0, moveVertically ? _verticalMovementSign : 0);

                CleanupAfterDeath();
            }

            UpdateAnimationStatus();
        }
    }
}