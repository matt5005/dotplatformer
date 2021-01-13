using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    [Header("Basic attributes")]
    [SerializeField]
    protected float Speed = 3.2f;
    [SerializeField]
    protected float JumpPower = 12f;
    [SerializeField]
    protected float Durability = 100f;

    protected Animator Animator;
    protected Rigidbody2D Rigidbody;

    protected bool IsAlixe = true;

    private float _damageSustained;
    private float TotalDurability => Durability - _damageSustained;

    protected virtual void Flip()
    {
        bool hasHorizontalSpeed = Mathf.Abs(Rigidbody.velocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed)
        {
            var directionSign = Mathf.Sign(Rigidbody.velocity.x);
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x) * directionSign, transform.localScale.y);
        }
    }

    protected abstract void Die();

    public virtual void GetDamage(float damage)
    {
        _damageSustained += damage;
        if (TotalDurability <= 0)
        {
            Die();
        }
    }
}
