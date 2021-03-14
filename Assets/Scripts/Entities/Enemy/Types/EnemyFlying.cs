using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Enemy.Types
{
    public class EnemyFlying : Enemy
    {
        [FormerlySerializedAs("DistanceToFlyHorizontally")]
        [SerializeField]
        public float DistanceToFlyHorizontally = 1f;

        [FormerlySerializedAs("DistanceToFlyVertically")]
        [SerializeField]
        public float DistanceToFlyVertically = 0.5f;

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

        public override void UpdateSkin()
        {
            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.EnemyFlySkinKey);
            Animator.runtimeAnimatorController = animatorControllers[skinIndex];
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

            Rigidbody.velocity = new Vector2(horizontalMovement, verticalMovement);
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
                if (Mathf.Abs((_initialPosition - transform.position).x) > DistanceToFlyHorizontally)
                {
                    var position = transform.position;
                    var distance = Mathf.Abs((_initialPosition - position).x) - DistanceToFlyHorizontally;
                    position -= new Vector3(_horizontalMovementSign * distance, 0f, 0f);
                    transform.position = position;
                    _horizontalMovementSign = -_horizontalMovementSign;
                }

                if (Mathf.Abs((_initialPosition - transform.position).y) > DistanceToFlyVertically)
                {
                    var position = transform.position;
                    var distance = Mathf.Abs((_initialPosition - position).y) - DistanceToFlyVertically;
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