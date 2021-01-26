using System;
using System.Collections;
using UnityEngine;

public class Player : Entity
{
    private const int EnemyDamageSustained = 60;
    private const int HazardsDamageSustained = 200;
    private const float DeathDelay = 0.75f;

    [Header("Input controls")]
    [SerializeField]
    public InputMaster Controls;

    private CapsuleCollider2D _playerBodyCollider = null;
    private BoxCollider2D _playerFeetCollider = null;
    private Vector2 _movementDirection = Vector2.zero;

    private bool _isAnimatingDamage = false;

    protected override void Die()
    {
        Animator.SetTrigger("Die");
        ProcessDeath();
    }

    private void Hurt()
    {
        Animator.SetTrigger("Hurt");
        Rigidbody.velocity = new Vector2(Mathf.Sign(Rigidbody.velocity.x) * -3f, 10f);

        if (TotalDurability <= 0)
        {
            ProcessDeath();
        }
    }

    private void ProcessDeath()
    {
        IsAlixe = false;

        var gameSession = FindObjectOfType<GameSession>();
        StartCoroutine(gameSession.ProcessPlayerInjury(DeathDelay));
    }

    private void Awake()
    {
        Controls = new InputMaster();
        Controls.Player.Jump.performed += _ => Jump();
        Controls.Player.Move.performed += ctx =>
        {
            _movementDirection = ctx.ReadValue<Vector2>();
        };
        Controls.Player.Move.canceled += _ =>
        {
            _movementDirection = Vector2.zero;
        };
    }

    private void Move(Vector2 direction)
    {
        if (direction == Vector2.zero)
        {
            return;
        }

        Rigidbody.velocity = new Vector2(Speed * Mathf.Sign(direction.x), Rigidbody.velocity.y);
    }

    private void OnEnable()
    {
        Controls.Enable();
    }

    private void OnDisable()
    {
        Controls.Disable();
    }

    private void Start()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();

        _playerBodyCollider = GetComponent<CapsuleCollider2D>();
        _playerFeetCollider = GetComponent<BoxCollider2D>();

        IsAlixe = true;
    }

    private void Update()
    {
        if (!IsAlixe)
        {
            return;
        }

        Move(_movementDirection);
        Flip();
        UpdateState();
        CollisionWithEnemyHandler();
    }

    private void UpdateState()
    {
        if (Rigidbody.velocity == Vector2.zero)
        {
            Animator.SetTrigger("Idle");
        }
        else
        {
            Animator.SetTrigger("Run");
        }
    }

    private void Jump()
    {
        var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Ground));
        if (!IsAlixe || !isTouchingGround)
        {
            return;
        }

        var speedHorizontalFraction = Rigidbody.velocity.x * 0.33f;
        Rigidbody.velocity += new Vector2(-speedHorizontalFraction, JumpPower);
    }

    private void CollisionWithEnemyHandler()
    {
        if (!IsAlixe || _isAnimatingDamage)
        {
            return;
        }

        var isCollidingWithHazard = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Hazards));
        if (isCollidingWithHazard)
        {
            var dissolve = GetComponent<Dissolve>();
            if (dissolve != null)
            {
                GetDamage(HazardsDamageSustained);
                Hurt();
            }

            return;
        }

        var isCollidingWithEnemy = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Enemy));
        if (!isCollidingWithEnemy)
        {
            return;
        }

        GetDamage(EnemyDamageSustained);

        if (!IsAlixe)
        {
            return;
        }

        Hurt();
        _isAnimatingDamage = true;
        StartCoroutine(ExecuteAfterTime(1, () => { _isAnimatingDamage = false; }));
    }

    private IEnumerator ExecuteAfterTime(float timeInSeconds, Action callback)
    {
        yield return new WaitForSeconds(timeInSeconds);
        callback();
    }
}