using UnityEngine;
using UnityEngine.InputSystem;
public partial class Player : MonoBehaviour
{
    private const string DyingTrigger = "Dying";
    private const string WinningTrigger = "Winning";

    [SerializeField]
    private float RunSpeed = 3.2f;

    [SerializeField]
    private float ClimbSpeed = 0.2f;

    [SerializeField]
    private float JumpPower = 12f;

    [Range(1f, 20f)]
    [SerializeField]
    private float DeathKickUp = 5f;

    [Range(1f, 10f)]
    [SerializeField]
    private float WinJumpHeight = 5f;

    [Range(1f, 5f)]
    [SerializeField]
    private float DeathDelay = 1f;

    [Range(0.01f, 1f)]
    [SerializeField]
    private float GravityOnLadderScale = 0.1f;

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

    private bool _isFireTriggered = false;
    private bool _isJumpTriggered = false;
    private float _gravityScale;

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

        AdjustGravity();
        Move();
        FlipSprite();
        Animate();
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
        _isFireTriggered = !_isFireTriggered;
    }

    #endregion

    private void AdjustGravity()
    {
        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));

        _playerRigidbody.gravityScale = isTouchingClimbing ?
                                            GravityOnLadderScale :
                                            _gravityScale;
    }

    #region Movement

    private void Move()
    {
        Run(_movementVelocity.x);

        if (_isFireTriggered)
        {
            var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));
            if (isTouchingClimbing)
            {
                Climb();
            }
            else
            {
                var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
                if (isTouchingGround)
                {
                    Jump();
                }
            }
        }
        else
        {
            _isJumpTriggered = false;
        }
    }

    private void Run(float movement)
    {
        var speed = movement * RunSpeed;
        _playerRigidbody.velocity = new Vector2(speed, _playerRigidbody.velocity.y);
    }

    private void Climb()
    {
        _playerRigidbody.velocity = new Vector2(_playerRigidbody.velocity.x, ClimbSpeed);
    }

    private void Jump()
    {
        if (_isJumpTriggered)
        {
            return;
        }

        _playerRigidbody.velocity += new Vector2(0, JumpPower);
        _isJumpTriggered = true;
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