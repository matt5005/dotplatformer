using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Player : Entity
{
    [Header("Animation parameters")]
    [Range(1f, 10f)]
    [SerializeField]
    private float WinJumpHeight = 5f;

    [Range(1f, 5f)]
    [SerializeField]
    private float DeathDelay = 1f;

    [Header("VFX")]
    [SerializeField]
    private GameObject JumpDustParticles = null;

    [Header("SFX")]
    [SerializeField]
    private AudioClip[] JumpSoundEffects = null;

    public float GravityScale => (_initialGravityScale * GravityScaleModifier);
    public float GravityScaleModifier = 1f;

    private float _movementHorizontal;
    private float _initialGravityScale;
    private bool _isFireTriggered = false;
    private bool _isFrozen = false;

    #region Player Object Data

    private CapsuleCollider2D _playerCollider;
    private BoxCollider2D _playerFeetCollider;

    #endregion

    #region Engine

    protected void Initialize()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        IsAlixe = true;

        _playerCollider = GetComponent<CapsuleCollider2D>();
        _playerFeetCollider = GetComponent<BoxCollider2D>();

        _initialGravityScale = Rigidbody.gravityScale;

        _isFrozen = false;
    }

    protected void MobilityUpdate()
    {
        if (!IsAlixe || _isFrozen)
        {
            return;
        }

        AdjustGravity();
        Move();
        Flip();
        CollisionWithEnemyHandler();

        AnimationManager.AnimatePlayerCharacter(Animator, Rigidbody, _playerCollider, _playerFeetCollider);
    }

    #endregion

    #region Input Events

    public void OnMove(InputValue value)
    {
        var velocity = value.Get<Vector2>();
        _movementHorizontal = velocity.x;
    }

    public void OnJump()
    {
        _isFireTriggered = !_isFireTriggered;

        var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Ground));
        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));

        if (_isFireTriggered && !isTouchingClimbing)
        {
            if (isTouchingGround)
            {
                Jump();
            }
        }
        else if (isTouchingClimbing)
        {
            Rigidbody.velocity = new Vector2(Rigidbody.velocity.x, 0f);
        }
    }

    public void OnFire()
    {
        UseSkill();
    }

    #endregion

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

    #region Movement

    protected override void Move()
    {
        if (_isFireTriggered)
        {
            var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));
            if (isTouchingClimbing)
            {
                Climb();
            }
        }

        Run();
    }

    private void Run()
    {
        float speed;
        var isTouchingClimbing = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Climbing));

        if (isTouchingClimbing)
        {
            speed = _movementHorizontal * ClimbSpeedHorizontalTotal;
        }
        else
        {
            speed = _movementHorizontal * RunSpeedTotal;
        }

        Rigidbody.velocity = new Vector2(speed, Rigidbody.velocity.y);
    }

    private void Climb()
    {
        Rigidbody.velocity = new Vector2(Rigidbody.velocity.x, ClimbSpeedVerticalTotal);
    }

    private void Jump()
    {
        var gameSession = FindObjectOfType<GameSession>();
        var isMute = gameSession?.AreSoundEffectsMute ?? false;

        if (!isMute && JumpSoundEffects != null && JumpSoundEffects.Length > 0)
        {
            var clip = JumpSoundEffects[Random.Range(0, JumpSoundEffects.Length)];
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }

        Rigidbody.velocity += new Vector2(0f, JumpPowerBoostTotal);

        if (JumpDustParticles != null)
        {
            SpawnDustAtFeet();
        }
    }

    private void SpawnDustAtFeet()
    {
        var directionSign = Mathf.Sign(transform.localScale.x);
        var dust = Instantiate(JumpDustParticles,
                                new Vector3(transform.position.x, transform.position.y - 0.25f, transform.position.z),
                                Quaternion.Euler(0f, directionSign * -90f, 0f));
        Destroy(dust, 2f);
    }

    #endregion

    #endregion

    protected abstract void UseSkill();

    internal void Win()
    {
        _isFrozen = true;
        Rigidbody.velocity = new Vector2(0f, WinJumpHeight);
        Animator.SetTrigger("Winning");
    }

    private void CollisionWithEnemyHandler()
    {
        var isCollidingWithEnemy = _playerCollider.IsTouchingLayers(LayerMask.GetMask(LayerNames.Enemy, LayerNames.Hazards));
        if (!isCollidingWithEnemy)
        {
            return;
        }

        Die();
    }

    protected override void Die()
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
                                            GravityScale;
    }
}