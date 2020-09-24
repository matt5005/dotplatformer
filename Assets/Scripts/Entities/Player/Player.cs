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
    private float RunSpeed = 5f;

    [SerializeField]
    private float JumpPower = 6f;

    private bool IsAlive = true;

    private Rigidbody2D _playerRigidbody;
    private Animator _playerAnimator;
    private Vector2 _movementVelocity = Vector2.zero;
    private bool _isJumping = false;
    private bool _isFalling = false;

    public void OnMove(InputValue value)
    {
        var velocity = value.Get<Vector2>();
        _movementVelocity = new Vector2(velocity.x, _movementVelocity.y);
    }

    public void OnFire()
    {
        _movementVelocity = new Vector2(_movementVelocity.x, JumpPower);
        _isJumping = true;
    }

    private void Start()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _playerAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        Move();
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
        var isJumping = _playerAnimator.GetBool(IsJumpingStateName);
        if (!isJumping && !_isFalling)
        {
            Run(_movementVelocity);
        }

        Jump(_movementVelocity);
    }

    private void Run(Vector2 movementVelocity)
    {
        var speed = movementVelocity.x * RunSpeed;
        var totalVelocity = new Vector2(speed, _playerRigidbody.velocity.y);

        _playerRigidbody.velocity = totalVelocity;

        var isRunning = Mathf.Abs(_playerRigidbody.velocity.x) != 0;
        _playerAnimator.SetBool(IsRunningStateName, isRunning);
    }

    private void Jump(Vector2 movementVelocity)
    {
        _playerRigidbody.velocity += new Vector2(0, movementVelocity.y);
        _movementVelocity = new Vector2(_movementVelocity.x, 0f);

        _isFalling = _playerRigidbody.velocity.x == 0 && _playerRigidbody.velocity.y < 0;

        if (_isFalling || _playerRigidbody.velocity.y == 0)
        {
            _isJumping = false;
        }

        _playerAnimator.SetBool(IsJumpingStateName, _isJumping);
        _playerAnimator.SetBool(IsFallingStateName, _isFalling);

    }

    #endregion
}