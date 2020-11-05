using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public class TransformingPlayer : Player, IMutableEntity
{
    private PlayerType _currentPlayerType;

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

    [SerializeField]
    private float SpeedBoostModifier = 30f;

    [SerializeField]
    private GameObject ThunderBoostEffect = null;

    [SerializeField]
    private float ThunderBoostEffectTimeInSeconds = 0.2f;

    [SerializeField]
    private GameObject InvisibilityActivateEffect = null;

    [SerializeField]
    private float InvisibilityEffectTimeInSeconds = 0.1f;

    [SerializeField]
    private float InvisibilityTimeInSeconds = 5f;

    private readonly Stopwatch _invisibleStopwatch = new Stopwatch();
    private readonly Stopwatch _zapStopwatch = new Stopwatch();

    private int _initialLayer = 0;

    #region Engine

    private void Start()
    {
        base.Initialize();

        Transform(InitialPlayerType);
        _currentPlayerType = InitialPlayerType;
        _initialLayer = gameObject.layer;
    }

    private void Update()
    {
        base.MobilityUpdate();
        UpdateZapping();
    }

    #endregion Engine

    #region Transform

    public void Transform(PlayerType type)
    {
        _currentPlayerType = type;

        var animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = GetAnimatorController(_currentPlayerType);

        var modifiers = GetModifiers(_currentPlayerType);
        UpdateStats(modifiers);

        UnityEngine.Debug.Log($"Player transformed into: {_currentPlayerType.ToString()}. S:{TotalStrength}, D:{TotalDurability}");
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

    #endregion Transform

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
                    MakeInvisible();
                    break;
                }
            case PlayerType.Grey:
                {
                    Zap();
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

    #region Invisibility

    private void MakeInvisible()
    {
        SpawnInvisibilityEffect();
        StartCoroutine(StartInvisibility(0.1f));
        StartCoroutine(EndInvisibility());
    }

    private IEnumerator StartInvisibility(float delayInSeconds)
    {
        yield return new WaitForSecondsRealtime(delayInSeconds);

        var spriteRenderer = GetComponent<SpriteRenderer>();
        var currentColor = spriteRenderer.color;
        spriteRenderer.color = new Color(currentColor.r, currentColor.g, currentColor.b, 0.2f);

        _initialLayer = gameObject.layer;
        gameObject.layer = 0;
    }

    private IEnumerator EndInvisibility()
    {
        yield return new WaitForSecondsRealtime(InvisibilityTimeInSeconds);

        var spriteRenderer = GetComponent<SpriteRenderer>();
        var currentColor = spriteRenderer.color;
        spriteRenderer.color = new Color(currentColor.r, currentColor.g, currentColor.b, 1f);

        gameObject.layer = _initialLayer;
    }

    private void SpawnInvisibilityEffect()
    {
        var vfx = Instantiate(InvisibilityActivateEffect, gameObject.transform.position, InvisibilityActivateEffect.transform.rotation);
        Destroy(vfx, InvisibilityEffectTimeInSeconds);
    }

    #endregion

    #region Zap

    private void Zap()
    {
        SpawnZap(1.5f);
        RunSpeedBoost += SpeedBoostModifier;
        _zapStopwatch.Start();
    }

    private void SpawnZap(float scale = 0.45f)
    {
        var vfx = Instantiate(ThunderBoostEffect, gameObject.transform.position, ThunderBoostEffect.transform.rotation);
        vfx.transform.localScale = new Vector3(scale, scale, scale);
        Destroy(vfx, 2f);
    }

    private void UpdateZapping()
    {
        if (!_zapStopwatch.IsRunning)
        {
            return;
        }

        if (_zapStopwatch.ElapsedMilliseconds > (ThunderBoostEffectTimeInSeconds * 1000f))
        {
            _zapStopwatch.Stop();
            _zapStopwatch.Reset();
            RunSpeedBoost -= SpeedBoostModifier;
        }

        SpawnZap();
    }

    #endregion

    #endregion Skill

    private List<EnemyWalker> GetEnemiesInRange(float range)
    {
        return FindObjectsOfType<EnemyWalker>()
            .Where(x => Vector2.Distance(gameObject.transform.position, x.transform.position) <= range)
            .ToList();
    }
}