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

    protected abstract void Flip();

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
