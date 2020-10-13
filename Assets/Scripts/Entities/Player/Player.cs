using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    [Header("Animation parameters")]
    [Range(1f, 20f)]
    [SerializeField]
    private float DeathKickUp = 5f;

    [Range(1f, 10f)]
    [SerializeField]
    private float WinJumpHeight = 5f;

    [Range(1f, 5f)]
    [SerializeField]
    private float DeathDelay = 1f;

    [Header("SFX")]
    [SerializeField]
    private AudioClip[] JumpSoundEffects = null;

    private bool _isFrozen = false;

    #region Player Object Data

    private CapsuleCollider2D _playerCollider;
    private BoxCollider2D _playerFeetCollider;

    #endregion

    private MovementState _movementState = MovementState.Idle;

    private float _movementHorizontal;
    private float _initialGravityScale;

    private bool _isFireTriggered = false;
    private bool _isJumpTriggered = false;

    #region Engine

    private void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        IsAlixe = true;

        _playerCollider = GetComponent<CapsuleCollider2D>();
        _playerFeetCollider = GetComponent<BoxCollider2D>();

        _initialGravityScale = Rigidbody.gravityScale;

        _isFrozen = false;
    }

    private void Update()
    {
        if (!IsAlixe || _isFrozen)
        {
            return;
        }

        AdjustGravity();
        Move();
        Flip();
        Animate();
        Die();
    }

    #endregion

    #region Input Events

    public void OnMove(InputValue value)
    {
        var velocity = value.Get<Vector2>();
        _movementHorizontal = velocity.x;
    }

    public void OnFire()
    {
        _isFireTriggered = !_isFireTriggered;

        if (!_isFireTriggered)
        {
            var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));
            if (isTouchingClimbing)
            {
                Rigidbody.velocity = new Vector2(Rigidbody.velocity.x, 0f);
            }
        }
    }

    #endregion

    #region Entity overrides

    protected override void Flip()
    {
        bool playerHasHorizontalSpeed = Mathf.Abs(Rigidbody.velocity.x) > Mathf.Epsilon;

        if (playerHasHorizontalSpeed)
        {
            bool isGoingLeft = Mathf.Sign(Rigidbody.velocity.x) < 0f;

            transform.localScale = isGoingLeft ?
                                    new Vector2(Mathf.Abs(transform.localScale.x) * -1, transform.localScale.y) :
                                    new Vector2(Mathf.Abs(transform.localScale.x), transform.localScale.y);
        }
    }

    #region Movement

    protected override void Move()
    {
        Run();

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

    private void Run()
    {
        float speed;
        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));

        if (isTouchingClimbing)
        {
            speed = _movementHorizontal * ClimbSpeedHorizontal;
        }
        else
        {
            speed = _movementHorizontal * RunSpeed;
        }

        Rigidbody.velocity = new Vector2(speed, Rigidbody.velocity.y);
    }

    private void Climb()
    {
        Rigidbody.velocity = new Vector2(Rigidbody.velocity.x, ClimbSpeedVertical);
    }

    private void Jump()
    {
        if (_isJumpTriggered)
        {
            return;
        }

        var gameSession = FindObjectOfType<GameSession>();
        var isMute = gameSession?.AreSoundEffectsMute ?? false;

        if (!isMute && JumpSoundEffects != null && JumpSoundEffects.Length > 0)
        {
            var clip = JumpSoundEffects[Random.Range(0, JumpSoundEffects.Length)];
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }

        Rigidbody.velocity += new Vector2(0, JumpPower);
        _isJumpTriggered = true;
    }

    #endregion

    #endregion

    internal void Win()
    {
        _isFrozen = true;
        Rigidbody.velocity = new Vector2(0f, WinJumpHeight);
        Animator.SetTrigger("Winning");
    }

    private void Die()
    {
        var isCollidingWithEnemy = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Enemy, LayerNames.Hazards));
        if (isCollidingWithEnemy)
        {
            Animator.SetTrigger("Dying");
            Rigidbody.velocity = new Vector2(0f, DeathKickUp);

            var randomDeathRotation = Random.Range(-90f, 90f);
            Rigidbody.SetRotation(randomDeathRotation);

            IsAlixe = false;

            var gameSession = FindObjectOfType<GameSession>();
            StartCoroutine(gameSession.ProcessPlayerInjury(DeathDelay));
        }
    }

    private void AdjustGravity()
    {
        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));

        Rigidbody.gravityScale = isTouchingClimbing ?
                                            GravityOnLadderScale :
                                            _initialGravityScale;
    }

    private void Animate()
    {
        var SpeedThreshold = 0.025f;
        var velocity = Rigidbody.velocity;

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

        Animator.SetBool(PlayerStateNames.Running, _movementState == MovementState.Running);
        Animator.SetBool(PlayerStateNames.Jumping, _movementState == MovementState.Jumping);
        Animator.SetBool(PlayerStateNames.Falling, _movementState == MovementState.Falling);
        Animator.SetBool(PlayerStateNames.Climbing, _movementState == MovementState.Climbing);
    }
}