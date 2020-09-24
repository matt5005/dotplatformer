using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;
public class Player : MonoBehaviour
{
    private const string IsJumpingStateName = "IsJumping";
    private const string IsFallingStateName = "IsFalling";
    private const string IsRunningStateName = "IsRunning";

    [SerializeField]
    private float RunSpeed = 3.2f;

    [SerializeField]
    private float JumpPower = 8.75f;

    private bool IsAlive = true;

    private Rigidbody2D _playerRigidbody;
    private Animator _playerAnimator;
    private Vector2 _movementVelocity = Vector2.zero;
    private MovementState _movementState = MovementState.Idle;

    public void OnMove(InputValue value)
    {
        var velocity = value.Get<Vector2>();
        _movementVelocity = new Vector2(velocity.x, _movementVelocity.y);
    }

    public void OnFire()
    {
        _movementVelocity = new Vector2(_movementVelocity.x, JumpPower);
        _movementState = MovementState.Jumping;
    }

    private void Start()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _playerAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        Move();
        Animate();
        FlipSprite();
    }

    private void FlipSprite()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(_playerRigidbody.velocity.x) > Mathf.Epsilon;
        if (playerHasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(_playerRigidbody.velocity.x), 1f);
        }
    }

    #region Movement

    private void Move()
    {
        if (_movementState != MovementState.Falling)
        {
            Run(_movementVelocity);
        }
        Jump(_movementVelocity);
    }

    private void Animate()
    {
        var SpeedThreshold = 0.025f;
        var velocity = _playerRigidbody.velocity;

        if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            _movementState = MovementState.Idle;
        }
        else if (velocity.y < 0 && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            _movementState = MovementState.Falling;
        }
        else if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.y) < Mathf.Abs(velocity.x))
        {
            _movementState = MovementState.Running;
        }
        else
        {
            _movementState = MovementState.Jumping;
        }

        _playerAnimator.SetBool(IsRunningStateName, _movementState == MovementState.Running);
        _playerAnimator.SetBool(IsJumpingStateName, _movementState == MovementState.Jumping);
        _playerAnimator.SetBool(IsFallingStateName, _movementState == MovementState.Falling);
    }

    private void Run(Vector2 movementVelocity)
    {
        var speed = movementVelocity.x * RunSpeed;
        _playerRigidbody.velocity = new Vector2(speed, _playerRigidbody.velocity.y);
    }

    private void Jump(Vector2 movementVelocity)
    {
        _playerRigidbody.velocity += new Vector2(0, movementVelocity.y);
        _movementVelocity = new Vector2(_movementVelocity.x, 0f);
    }

    #endregion
}