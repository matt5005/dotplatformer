using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;

public class TransformingPlayer : Player, IMutableEntity
{
    [SerializeField]
    private PlayerType InitialPlayerType = PlayerType.Red;

    [Header("Player skin animators")]
    [SerializeField]
    private RuntimeAnimatorController Red = null;
    [SerializeField]
    private RuntimeAnimatorController Green = null;
    [SerializeField]
    private RuntimeAnimatorController Grey = null;
    [SerializeField]
    private RuntimeAnimatorController Blue = null;

    [Header("Skill")]
    [Range(0.5f, 3f)]
    [SerializeField]
    private float SkillDistance = 1f;
    [SerializeField]
    private GameObject FireAttackEffect = null;
    [SerializeField]
    private GameObject FrostAttackEffect = null;

    private PlayerType _currentPlayerType;

    #region Engine

    private void Start()
    {
        base.Initialize();

        Transform(InitialPlayerType);
        _currentPlayerType = InitialPlayerType;
    }

    private void Update()
    {
        base.MobilityUpdate();
    }

    #endregion

    #region Transform

    public void Transform(PlayerType type)
    {
        _currentPlayerType = type;

        var animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = GetAnimatorController(_currentPlayerType);

        var modifiers = GetModifiers(_currentPlayerType);
        UpdateStats(modifiers);

        Debug.Log($"Player transformed into: {_currentPlayerType.ToString()}. S:{TotalStrength}, D:{TotalDurability}");
    }

    public RuntimeAnimatorController GetAnimatorController(PlayerType type)
    {
        switch (type)
        {
            case PlayerType.Red:
                return Red;
            case PlayerType.Green:
                return Green;
            case PlayerType.Grey:
                return Grey;
            case PlayerType.Blue:
                return Blue;
        }
        throw new System.ArgumentException($"Unsupported player type: {nameof(type)}");
    }

    public PassiveAttributesModifiers GetModifiers(PlayerType type)
    {
        switch (type)
        {
            case PlayerType.Red:
                return new PassiveAttributesModifiers(-.25f, 0f, -.1f, 1f, 10f, 20f);
            case PlayerType.Green:
                return new PassiveAttributesModifiers(.2f, 0f, -.8f, .9f, 0f, 0f);
            case PlayerType.Grey:
                return new PassiveAttributesModifiers(.3f, .1f, .3f, 1f, -20f, 0f);
            case PlayerType.Blue:
                return new PassiveAttributesModifiers(-.5f, 0f, -1f, 1f, 20f, 10f);
        }
        throw new System.ArgumentException($"Unsupported player type: {nameof(type)}");
    }

    private void UpdateStats(PassiveAttributesModifiers modifiers)
    {
        this.RunSpeedBoost = modifiers.Speed;
        this.JumpPowerBoost = modifiers.JumpPower;
        this.ClimbSpeedVerticalBoost = modifiers.ClimbSpeed;
        this.GravityScaleModifier = modifiers.GravityScale;
        this.DurabilityBoost += modifiers.Durability;
        this.StrengthBoost += modifiers.Strength;

        //TODO: consider health modification
    }

    #endregion

    #region Skill

    protected override void UseSkill()
    {
        switch (_currentPlayerType)
        {
            case PlayerType.Red:
                {
                    Attack();
                    break;
                }
            case PlayerType.Green:
                {
                    //TODO: Invisible
                    break;
                }
            case PlayerType.Grey:
                {
                    //TODO: Zap into direction of movement
                    break;
                }
            case PlayerType.Blue:
                {
                    Freeze();
                    break;
                }
        }
    }

    private void Attack()
    {
        foreach (var enemy in GetEnemiesInRange(SkillDistance))
        {
            enemy.GetComponent<Entity>()?.GetDamage(TotalStrength);
        }

        Animator.SetTrigger("Cast");
        var vfx = Instantiate(FireAttackEffect, gameObject.transform.position, FireAttackEffect.transform.rotation);
        Destroy(vfx, 2f);
    }

    private void Freeze()
    {
        foreach (var enemy in GetEnemiesInRange(SkillDistance))
        {
            enemy.GetComponent<Entity>()?.ApplyEffect(new FrostEffect());
        }

        Animator.SetTrigger("Cast");
        var vfx = Instantiate(FrostAttackEffect, gameObject.transform.position, FrostAttackEffect.transform.rotation);
        Destroy(vfx, 2f);
    }

    private void MakeInvisible()
    {

    }

    private void StartTeleport()
    {

    }

    #endregion

    private List<EnemyWalker> GetEnemiesInRange(float range)
    {
        return FindObjectsOfType<EnemyWalker>()
            .Where(x => Vector2.Distance(gameObject.transform.position, x.transform.position) <= range)
            .ToList();
    }
}