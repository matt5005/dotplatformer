using UnityEditor.Animations;
using UnityEngine;

public class TransformingPlayer : Player, IMutableEntity
{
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
                return new PassiveAttributesModifiers(-.4f, -.2f, 0f, 1);
            case PlayerType.Green:
                return new PassiveAttributesModifiers(.3f, -.1f, .95f, 0);
            case PlayerType.Grey:
                return new PassiveAttributesModifiers(.4f, .3f, 1f, -1);
            case PlayerType.Blue:
                return new PassiveAttributesModifiers(-.5f, -1f, 1f, 1);
        }
        throw new System.ArgumentException($"Unsupported player type: {nameof(type)}");
    }

    public void Transform(PlayerType type)
    {
        var animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = GetAnimatorController(type);
    }
}