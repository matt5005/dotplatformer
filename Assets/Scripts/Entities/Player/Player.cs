using System;
using System.Collections;
using UnityEngine;

public class Player : Entity
{
    [Header("Input controls")]
    [SerializeField]
    public InputMaster Controls;

    private CapsuleCollider2D _playerBodyCollider = null;
    private BoxCollider2D _playerFeetCollider = null;
    private Vector2 _movementDirection = Vector2.zero;

    private bool _isAnimatingDamage = false;

    protected override void Die()
    {
        // var dissolve = GetComponent<Dissolve>();
        // if (dissolve != null)
        // {
        //     dissolve.StartToDissolve();
        // }
        
        Animator.SetTrigger("Die");
        IsAlixe = false;
    }

    private void Hurt()
    {
        Animator.SetTrigger("Hurt");
        Rigidbody.velocity = new Vector2(Mathf.Sign(Rigidbody.velocity.x) * -3f, 10f);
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
        SetColorBasedOnDurability();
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
        if (!isTouchingGround)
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

        var isCollidingWithEnemy = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Enemy, NameConsts.Layers.Hazards));
        if (!isCollidingWithEnemy)
        {
            return;
        }

        GetDamage(80);

        if (!IsAlixe)
        {
            return;
        }

        Hurt();
        SetColorBasedOnDurability();
        _isAnimatingDamage = true;
        StartCoroutine(ExecuteAfterTime(1, () =>
        {
            _isAnimatingDamage = false;
        }));
    }

    private void SetColorBasedOnDurability()
    {
        var spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            return;
        }

        var durabilityLeftScaled = TotalDurability / Durability;
        spriteRenderer.color = new Color(1 - durabilityLeftScaled, durabilityLeftScaled, 0);
    }

    private IEnumerator ExecuteAfterTime(float timeInSeconds, Action callback)
    {
        yield return new WaitForSeconds(timeInSeconds);
        callback();
    }
}