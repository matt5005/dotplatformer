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

    private void Start()
    {
        base.Initialize();

        Transform(InitialPlayerType);
    }

    private void Update()
    {
        base.MobilityUpdate();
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
                return new PassiveAttributesModifiers(-.25f, -.1f, 1f, 1, 0f);
            case PlayerType.Green:
                return new PassiveAttributesModifiers(.2f, -.8f, .9f, 0, 0f);
            case PlayerType.Grey:
                return new PassiveAttributesModifiers(.3f, .3f, 1f, -1, .1f);
            case PlayerType.Blue:
                return new PassiveAttributesModifiers(-.5f, -1f, 1f, 1, 0f);
        }
        throw new System.ArgumentException($"Unsupported player type: {nameof(type)}");
    }

    public void Transform(PlayerType type)
    {
        var animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = GetAnimatorController(type);

        var modifiers = GetModifiers(type);
        UpdateStats(modifiers);
    }

    private void UpdateStats(PassiveAttributesModifiers modifiers)
    {
        this.RunSpeedBoost = modifiers.Speed;
        this.JumpPowerBoost = modifiers.JumpPower;
        this.ClimbSpeedVerticalBoost = modifiers.ClimbSpeed;
        this.GravityScaleModifier = modifiers.GravityScale;

        //TODO: consider health modification
    }

    protected override void UseSkill()
    {
        throw new System.NotImplementedException();
    }
}