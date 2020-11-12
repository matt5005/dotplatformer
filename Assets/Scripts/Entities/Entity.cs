using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    #region Serialized

    [SerializeField]
    protected EmojiPlayer EmojiManager = null;

    [Range(1f, 20f)]
    [SerializeField]
    protected float DeathKickUp = 5f;

    [Header("Movement attributes")]
    [SerializeField]
    protected float RunSpeed = 3.2f;

    public float RunSpeedBoost = 0f;

    public float RunSpeedTotal => (RunSpeed + RunSpeedBoost);

    [SerializeField]
    protected float JumpPower = 12f;

    public float JumpPowerBoost = 0f;

    public float JumpPowerBoostTotal => (JumpPower + JumpPowerBoost);

    [SerializeField]
    protected float ClimbSpeedVertical = 1f;

    public float ClimbSpeedVerticalBoost = 0f;

    public float ClimbSpeedVerticalTotal => (ClimbSpeedVertical + ClimbSpeedVerticalBoost);

    [SerializeField]
    protected float ClimbSpeedHorizontal = 1f;

    public float ClimbSpeedHorizontalBoost = 0f;

    public float ClimbSpeedHorizontalTotal => (ClimbSpeedHorizontal + ClimbSpeedHorizontalBoost);

    [Header("Physics interactions")]
    [Range(0f, 1f)]
    [SerializeField]
    protected float GravityOnLadderScale = 0.005f;

    [Header("Fighting attributes")]
    [SerializeField]
    protected float Durability = 100f;
    protected float DurabilityBoost = 0f;
    protected float DamageSustained = 0f;
    protected float TotalDurability => Durability + DurabilityBoost - DamageSustained;

    [SerializeField]
    protected float Strength = 80f;
    protected float StrengthBoost = 0f;
    protected float TotalStrength => Strength + StrengthBoost;

    #endregion

    protected Animator Animator;
    protected Rigidbody2D Rigidbody;

    protected bool IsAlixe = true;
    protected bool IsDisplayingEmoji = false;

    protected List<IEffect> Effects = new List<IEffect>();

    protected abstract void Flip();

    protected abstract void Move();

    protected abstract void Die();

    protected void UpdateEffects()
    {
        Effects.Where(e => !e.IsValid())
            .ToList()
            .ForEach(x => x.CleanUp(this));

        Effects.RemoveAll(e => !e.IsValid());
    }

    public virtual void GetDamage(float damage)
    {
        DamageSustained += damage;
        if (TotalDurability <= 0)
        {
            Die();
        }
    }

    public void ApplyEffect(IEffect effect, bool stackEffects = false)
    {
        if (!stackEffects && !IsEffectUnique(effect))
        {
            return;
        }

        Effects.Add(effect);
        effect.Affect(this);
        effect.Decorate(this);
    }

    private bool IsEffectUnique(IEffect effect)
    {
        return Effects.All(x => x.GetType() != effect.GetType());
    }
}