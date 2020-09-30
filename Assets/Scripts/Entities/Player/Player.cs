using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;
public partial class Player : MonoBehaviour
{
    private const string DyingTrigger = "Dying";
    private const string WinningTrigger = "Winning";

    [SerializeField]
    private float RunSpeed = 3.2f;

    [SerializeField]
    private float JumpPower = 12f;

    [SerializeField]
    private float JumpCooldown = 0.1f;

    [Range(1f, 20f)]
    [SerializeField]
    private float DeathKickUp = 5f;

    [Range(1f, 10f)]
    [SerializeField]
    private float WinJumpHeight = 5f;

    [Range(1f, 5f)]
    [SerializeField]
    private float DeathDelay = 1f;

    private bool _isAlixe = true;
    private bool _isFrozen = false;

    #region Player Object Data

    private Rigidbody2D _playerRigidbody;
    private Animator _playerAnimator;
    private CapsuleCollider2D _playerCollider;
    private BoxCollider2D _playerFeetCollider;

    #endregion

    private Vector2 _movementVelocity = Vector2.zero;
    private MovementState _movementState = MovementState.Idle;

    private float _jumpCooldownLeft = 0f;
    private bool _isJumpTriggered = false;
    private float _gravityScale;
    private float _gravityOnLadderScale = 0.1f;

    private void Start()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _playerAnimator = GetComponent<Animator>();
        _playerCollider = GetComponent<CapsuleCollider2D>();
        _playerFeetCollider = GetComponent<BoxCollider2D>();

        _gravityScale = _playerRigidbody.gravityScale;
        _isFrozen = false;
        _isAlixe = true;
    }

    private void Update()
    {
        if (!_isAlixe || _isFrozen)
        {
            return;
        }

        Move();
        Animate();
        FlipSprite();
        Die();
    }

    internal void Win()
    {
        _isFrozen = true;
        _playerRigidbody.velocity = new Vector2(0f, WinJumpHeight);
        _playerAnimator.SetTrigger(WinningTrigger);
    }

    #region Input Events

    public void OnMove(InputValue value)
    {
        var velocity = value.Get<Vector2>();
        _movementVelocity = new Vector2(velocity.x, velocity.y);
    }

    public void OnFire()
    {
        if (_jumpCooldownLeft > 0f)
        {
            return;
        }

        _isJumpTriggered = true;
    }

    #endregion

    #region Movement

    private void Move()
    {
        Run(_movementVelocity.x);
        Climb(_movementVelocity.y);
        Jump();
    }

    private void Climb(float movement)
    {
        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));
        if (!isTouchingClimbing)
        {
            _playerRigidbody.gravityScale = _gravityScale;
            return;
        }
        _playerRigidbody.gravityScale = _gravityOnLadderScale;

        var speed = movement * RunSpeed;
        _playerRigidbody.velocity = new Vector2(_playerRigidbody.velocity.x, speed);
    }

    private void Run(float movement)
    {
        var speed = movement * RunSpeed;
        _playerRigidbody.velocity = new Vector2(speed, _playerRigidbody.velocity.y);
    }

    private void Jump()
    {
        _jumpCooldownLeft -= Time.deltaTime;

        if (!_isJumpTriggered)
        {
            return;
        }

        var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
        if (!isTouchingGround)
        {
            return;
        }

        _playerRigidbody.velocity += new Vector2(0, JumpPower);
        _jumpCooldownLeft = JumpCooldown;
        _isJumpTriggered = false;
    }

    #endregion

    private void Die()
    {
        var isCollidingWithEnemy = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Enemy, LayerNames.Hazards));
        if (isCollidingWithEnemy)
        {
            _playerAnimator.SetTrigger(DyingTrigger);
            _playerRigidbody.velocity = new Vector2(0f, DeathKickUp);

            var randomDeathRotation = Random.Range(-90f, 90f);
            _playerRigidbody.SetRotation(randomDeathRotation);

            _isAlixe = false;

            var gameSession = FindObjectOfType<GameSession>();
            StartCoroutine(gameSession.ProcessPlayerInjury(DeathDelay));
        }
    }

    private void FlipSprite()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(_playerRigidbody.velocity.x) > Mathf.Epsilon;

        if (playerHasHorizontalSpeed)
        {
            bool isGoingLeft = Mathf.Sign(_playerRigidbody.velocity.x) < 0f;

            transform.localScale = isGoingLeft ?
                                    new Vector2(Mathf.Abs(transform.localScale.x) * -1, transform.localScale.y) :
                                    new Vector2(Mathf.Abs(transform.localScale.x), transform.localScale.y);
        }
    }

    private void Animate()
    {
        var SpeedThreshold = 0.025f;
        var velocity = _playerRigidbody.velocity;

        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));
        var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));

        if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            _movementState = isTouchingClimbing && !isTouchingGround ? MovementState.Climbing : MovementState.Idle;
        }
        else if (velocity.y < 0 && Mathf.Abs(velocity.x) < SpeedThreshold)
        {
            _movementState = isTouchingClimbing ?
                                MovementState.Climbing :
                                isTouchingGround ?
                                    MovementState.Running :
                                    MovementState.Falling;
        }
        else if (Mathf.Abs(velocity.y) < SpeedThreshold && Mathf.Abs(velocity.y) < Mathf.Abs(velocity.x))
        {
            _movementState = isTouchingClimbing ? MovementState.Climbing : MovementState.Running;
        }
        else
        {
            _movementState = isTouchingClimbing ? MovementState.Climbing : MovementState.Jumping;
        }

        _playerAnimator.SetBool(PlayerStateNames.Running, _movementState == MovementState.Running);
        _playerAnimator.SetBool(PlayerStateNames.Jumping, _movementState == MovementState.Jumping);
        _playerAnimator.SetBool(PlayerStateNames.Falling, _movementState == MovementState.Falling);
        _playerAnimator.SetBool(PlayerStateNames.Climbing, _movementState == MovementState.Climbing);
    }
}