using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.Scripts.Entities
{
    public abstract class Entity : MonoBehaviour
    {
        [Header("Skins")]
        [SerializeField]
        protected RuntimeAnimatorController[] animatorControllers;

        [FormerlySerializedAs("Speed")]
        [Header("Basic attributes")]
        [SerializeField]
        protected float speed = 3.2f;

        [FormerlySerializedAs("JumpPower")]
        [SerializeField]
        protected float jumpPower = 12f;

        [FormerlySerializedAs("Durability")]
        [SerializeField]
        protected float durability = 100f;

        protected Animator Animator;
        protected Rigidbody2D Rigidbody;

        public bool IsAlive { get; protected set; } = true;

        private float _damageSustained;
        private float TotalDurability => durability - _damageSustained;

        protected virtual void Flip()
        {
            var hasHorizontalSpeed = Mathf.Abs(Rigidbody.velocity.x) > Mathf.Epsilon;
            if (!hasHorizontalSpeed)
            {
                return;
            }

            var directionSign = Mathf.Sign(Rigidbody.velocity.x);
            var localScale = transform.localScale;
            localScale = new Vector2(Mathf.Abs(localScale.x) * directionSign, localScale.y);
            transform.localScale = localScale;
        }

        protected abstract void Die();

        protected virtual void GetDamage(float damage)
        {
            _damageSustained += damage;
            if (TotalDurability <= 0)
            {
                Die();
            }
        }
    }
}