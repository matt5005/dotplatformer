using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptedRunnerEntity : Entity
{
    private const string TagJump = "Jump";
    private const float WaypointDistanceTolerance = 0.1f;

    [SerializeField]
    private GameObject[] Waypoints = null;

    private BoxCollider2D _playerFeetCollider;
    private CapsuleCollider2D _playerCollider;
    private int _currentWaypointIndex = 0;

    #region Override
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
        Animate();
    }

    #endregion

    private void Run(Direction runDirection)
    {
        if (runDirection == Direction.Up || runDirection == Direction.Down)
        {
            throw new ArgumentException(nameof(runDirection));
        }

        var directionSign = runDirection == Direction.Right ? 1 : -1;
        Rigidbody.velocity = new Vector2(directionSign * RunSpeed, Rigidbody.velocity.y);
    }

    private void Jump()
    {
        Rigidbody.velocity += new Vector2(0, JumpPower);
    }

    private bool IsOnGround()
    {
        var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
        return isTouchingGround;
    }

    private void Animate()
    {
        var SpeedThreshold = 0.025f;
        var velocity = Rigidbody.velocity;

        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));
        var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));

        var movementState = MovementState.Idle;

        if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            movementState = isTouchingClimbing && !isTouchingGround ? MovementState.Climbing : MovementState.Idle;
        }
        else if (velocity.y < 0 && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            movementState = isTouchingClimbing ?
                                MovementState.Climbing :
                                isTouchingGround ?
                                    MovementState.Running :
                                    MovementState.Falling;
        }
        else if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.y) < Mathf.Abs(velocity.x))
        {
            movementState = isTouchingClimbing ? MovementState.Climbing : MovementState.Running;
        }
        else
        {
            movementState = isTouchingClimbing ? MovementState.Climbing : MovementState.Jumping;
        }

        Animator.SetBool(PlayerStateNames.Running, movementState == MovementState.Running);
        Animator.SetBool(PlayerStateNames.Jumping, movementState == MovementState.Jumping);
        Animator.SetBool(PlayerStateNames.Falling, movementState == MovementState.Falling);
        Animator.SetBool(PlayerStateNames.Climbing, movementState == MovementState.Climbing);
    }
}
