using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptedRunnerEntity : Entity, IMutableEntity
{
    private const string TagJump = "Jump";
    private const float WaypointDistanceTolerance = 0.1f;

    [SerializeField]
    private GameObject[] Waypoints = null;

    private BoxCollider2D _playerFeetCollider;
    private CapsuleCollider2D _playerCollider;
    private int _currentWaypointIndex = 0;

    #region Overrides

    protected override void Flip()
    {
        bool hasHorizontalSpeed = Mathf.Abs(Rigidbody.velocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed)
        {
            var directionSign = Mathf.Sign(Rigidbody.velocity.x);
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x) * directionSign, transform.localScale.y);
        }
    }

    protected override void Move()
    {
        if (_currentWaypointIndex >= Waypoints.Length)
        {
            _currentWaypointIndex = 0;
        }

        var target = Waypoints[_currentWaypointIndex];
        var distanceX = target.transform.position.x - transform.position.x;

        if (Mathf.Abs(distanceX) > WaypointDistanceTolerance)
        {
            if (Mathf.Sign(distanceX) > 0)
            {
                Run(Direction.Right);
            }
            else
            {
                Run(Direction.Left);
            }
        }
        else
        {
            if (target.tag == TagJump)
            {
                Jump();
            }
            _currentWaypointIndex++;
        }
    }

    #endregion

    #region Engine

    private void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        IsAlixe = true;

        _playerFeetCollider = GetComponent<BoxCollider2D>();
        _playerCollider = GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {
        Move();
        Flip();
        AnimationManager.AnimatePlayerCharacter(Animator, Rigidbody, _playerCollider, _playerFeetCollider);
    }

    #endregion

    private void Run(Direction runDirection)
    {
        if (runDirection == Direction.Up || runDirection == Direction.Down)
        {
            throw new ArgumentException(nameof(runDirection));
        }

        var directionSign = runDirection == Direction.Right ? 1 : -1;
        Rigidbody.velocity = new Vector2(directionSign * RunSpeedTotal, Rigidbody.velocity.y);
    }

    private void Jump()
    {
        Rigidbody.velocity += new Vector2(0, JumpPowerBoostTotal);
    }

    private bool IsOnGround()
    {
        var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
        return isTouchingGround;
    }

    #region PLARYER hack - ugly and hacky but live with it!

    [Header("Player skin animators")]
    [SerializeField]
    private RuntimeAnimatorController Red = null;
    [SerializeField]
    private RuntimeAnimatorController Green = null;
    [SerializeField]
    private RuntimeAnimatorController Grey = null;
    [SerializeField]
    private RuntimeAnimatorController Blue = null;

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
        return null;
    }

    public void Transform(PlayerType type)
    {
        var animator = GetComponent<Animator>();
        animator.runtimeAnimatorController = GetAnimatorController(type);
    }

    protected override void Die()
    {
        //The runner never dies
    }

    #endregion
}
