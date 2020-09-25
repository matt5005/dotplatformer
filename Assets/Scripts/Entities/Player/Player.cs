using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;
public partial class Player : MonoBehaviour
{
    [SerializeField]
    private float RunSpeed = 3.2f;

    [SerializeField]
    private float JumpPower = 12f;
    [SerializeField]
    private float JumpCooldown = 0.1f;

    private bool IsAlive = true;

    #region Player Object Data

    private Rigidbody2D _playerRigidbody;
    private Animator _playerAnimator;
    private Collider2D _playerCollider;

    #endregion

    private Vector2 _movementVelocity = Vector2.zero;
    private MovementState _movementState = MovementState.Idle;
    private float _jumpCooldownLeft = 0f;

    private void Start()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _playerAnimator = GetComponent<Animator>();
        _playerCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        Move();
        Animate();
        FlipSprite();
    }

    #region Input Events

    public void OnMove(InputValue value)
    {
        var velocity = value.Get<Vector2>();
        _movementVelocity = new Vector2(velocity.x, _movementVelocity.y);
    }

    public void OnFire()
    {
        if (_jumpCooldownLeft > 0f)
        {
            return;
        }

        _movementVelocity = new Vector2(_movementVelocity.x, JumpPower);
    }

    #endregion

    #region Movement

    private void Move()
    {
        if (_movementState != MovementState.Falling)
        {
            Run(_movementVelocity);
        }
        Jump(_movementVelocity);
    }

    private void Run(Vector2 movementVelocity)
    {
        var speed = movementVelocity.x * RunSpeed;
        _playerRigidbody.velocity = new Vector2(speed, _playerRigidbody.velocity.y);
    }

    private void Jump(Vector2 movementVelocity)
    {
        _jumpCooldownLeft -= Time.deltaTime;

        if ((int)movementVelocity.y == 0)
        {
            return;
        }

        var isTouchingGround = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
        if (!isTouchingGround)
        {
            return;
        }

        _playerRigidbody.velocity += new Vector2(0, movementVelocity.y);
        _movementVelocity = new Vector2(_movementVelocity.x, 0f);
        _jumpCooldownLeft = JumpCooldown;
    }

    #endregion

    private void FlipSprite()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(_playerRigidbody.velocity.x) > Mathf.Epsilon;
        if (playerHasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(_playerRigidbody.velocity.x), 1f);
        }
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

        _playerAnimator.SetBool(PlayerStateNames.Running, _movementState == MovementState.Running);
        _playerAnimator.SetBool(PlayerStateNames.Jumping, _movementState == MovementState.Jumping);
        _playerAnimator.SetBool(PlayerStateNames.Falling, _movementState == MovementState.Falling);
    }
}