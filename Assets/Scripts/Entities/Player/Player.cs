using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    [Header("Input controls")]
    [SerializeField]
    public InputMaster Controls;

    private CapsuleCollider2D _playerCollider = null;
    private BoxCollider2D _playerFeetCollider = null;
    private Vector2 _movementDirection = Vector2.zero;

    protected override void Flip()
    {
        bool hasHorizontalSpeed = Mathf.Abs(Rigidbody.velocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed)
        {
            var directionSign = Mathf.Sign(Rigidbody.velocity.x);
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x) * directionSign, transform.localScale.y);
        }
    }

    protected override void Die()
    {
        throw new System.NotImplementedException();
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

        _playerCollider = GetComponent<CapsuleCollider2D>();
        _playerFeetCollider = GetComponent<BoxCollider2D>();

        IsAlixe = true;
    }

    private void Update()
    {
        Move(_movementDirection);
        Flip();
        UpdateState();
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

        Rigidbody.velocity += new Vector2(0f, JumpPower);
    }

    private void CollisionWithEnemyHandler()
    {
        var isCollidingWithEnemy = _playerCollider.IsTouchingLayers(LayerMask.GetMask(NameConsts.Layers.Enemy, NameConsts.Layers.Hazards));
        if (!isCollidingWithEnemy)
        {
            return;
        }

        Die();
    }
}
