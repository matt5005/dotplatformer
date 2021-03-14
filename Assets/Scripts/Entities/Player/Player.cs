using Common;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Entities.Player
{
    public class Player : Entity
    {
        private const int EnemyDamageSustained = 100;
        private const int HazardsDamageSustained = 200;
        private const float DeathDelay = 0.75f;
        private const float DeathKickUp = 12f;
        private const float MovementMagnitudeThreshold = 0.1f;

        [Header("Input controls")]
        private InputMaster _controls;

        private CapsuleCollider2D _playerBodyCollider;
        private BoxCollider2D _playerFeetCollider;
        private Vector2 _movementDirection = Vector2.zero;
        private GameSession _gameSession;
        private bool _wasPreviouslyMovingRight;

        private Button _attackButton;

        [SerializeField]
        private AttackBolt bolt;

        [SerializeField]
        private float boltPropelPower = 10f;

        [SerializeField]
        private int attackCost = 150;

        [SerializeField]
        private bool restrictAttackWhenStanding = false;

        private static readonly int Hurt = Animator.StringToHash("Hurt");

        public void Move(Vector2 direction)
        {
            if (!IsAlive)
            {
                return;
            }

            if (direction == Vector2.zero)
            {
                return;
            }

            Rigidbody.velocity = new Vector2(speed * Mathf.Sign(direction.x), Rigidbody.velocity.y);

            if (Mathf.Abs(direction.x) > MovementMagnitudeThreshold)
            {
                _wasPreviouslyMovingRight = direction.x > 0;
            }
        }

        public void Jump()
        {
            if (!IsAlive)
            {
                return;
            }

            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Ground, NameConstants.Layers.StunnedEnemy));
            if (!IsAlive || !isTouchingGround)
            {
                return;
            }

            var velocity = Rigidbody.velocity;
            var speedHorizontalFraction = velocity.x * Time.deltaTime;
            velocity += new Vector2(-speedHorizontalFraction, jumpPower);
            Rigidbody.velocity = velocity;
        }

        public void Attack()
        {
            if (!IsAlive)
            {
                return;
            }

            var enoughMoney = _gameSession.GetScore();
            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Ground));
            if (enoughMoney < attackCost || (restrictAttackWhenStanding && isTouchingGround && _movementDirection.magnitude <= MovementMagnitudeThreshold))
            {
                return;
            }

            var attackReady = Instantiate(bolt,
                transform.position,
                Quaternion.identity);

            attackReady.Propel(new Vector2(boltPropelPower * (_wasPreviouslyMovingRight ? 1 : -1), 0f));

            _gameSession.SpendScore(attackCost);
        }

        public void UpdateSkin()
        {
            var animator = GetComponent<Animator>();

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.PlayerSkinKey);
            animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }

        public void ClearMovementData()
        {
            _movementDirection = Vector2.zero;
        }

        protected override void Die()
        {
            Animator.SetTrigger(Hurt);
            Rigidbody.velocity = new Vector2(-Rigidbody.velocity.x, DeathKickUp);
            ProcessDeath();
        }

        private void ProcessDeath()
        {
            IsAlive = false;

            StartCoroutine(_gameSession.ProcessPlayerInjury(DeathDelay));
        }

        private void Awake()
        {
            _controls = new InputMaster();
            _controls.Player.Jump.performed += _ => Jump();
            _controls.Player.Move.performed += ctx =>
            {
                _movementDirection = ctx.ReadValue<Vector2>();
            };
            _controls.Player.Move.canceled += _ =>
            {
                _movementDirection = Vector2.zero;
            };
            _controls.Player.Attack.performed += _ => Attack();

            IsAlive = true;
            _movementDirection = Vector2.zero;
        }

        private void OnEnable()
        {
            _controls.Enable();
        }

        private void OnDisable()
        {
            _controls.Disable();
        }

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Animator = GetComponent<Animator>();

            _playerBodyCollider = GetComponent<CapsuleCollider2D>();
            _playerFeetCollider = GetComponent<BoxCollider2D>();

            StartCoroutine(InitiationCoroutine());

            var buttons = FindObjectsOfType<Button>();
            _attackButton = buttons?.FirstOrDefault(x => x.tag == "Attack");

            _gameSession = FindObjectOfType<GameSession>();

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.PlayerSkinKey);
            Animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }

        private void Update()
        {
            if (!IsAlive)
            {
                return;
            }

            Move(_movementDirection);

            var shallAllowAttack = true;
            if (restrictAttackWhenStanding)
            {
                var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Ground));
                shallAllowAttack = !isTouchingGround || _movementDirection.magnitude > MovementMagnitudeThreshold;
            }

            var enoughMoney = _gameSession.GetScore();
            _attackButton.interactable = enoughMoney >= attackCost && shallAllowAttack;

            Flip();
            UpdateState();
            CollisionWithEnemyHandler();
            SlowDownJump();
        }

        private void SlowDownJump()
        {
            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Ground));
            if (!isTouchingGround)
            {
                var velocity = new Vector2(Rigidbody.velocity.x * 0.98f, Rigidbody.velocity.y);
                Rigidbody.velocity = velocity;
            }
        }

        private IEnumerator InitiationCoroutine()
        {
            yield return new WaitForEndOfFrame();

            var lamps = FindObjectsOfType<Lamp>()?.Where(x => x.ActivationTime.HasValue).ToList();
            if (lamps?.Any() ?? false)
            {
                transform.position = lamps.OrderByDescending(x => x.ActivationTime).First().transform.position + new Vector3(0f, .25f, 0f);
            }
        }

        private void UpdateState()
        {
            Animator.SetTrigger(Rigidbody.velocity == Vector2.zero ? "Idle" : "Run");
        }

        private void CollisionWithEnemyHandler()
        {
            if (!IsAlive)
            {
                return;
            }

            var isCollidingWithHazard = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Hazards));
            if (isCollidingWithHazard)
            {
                GetDamage(HazardsDamageSustained);
                return;
            }

            var isCollidingWithEnemy = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Enemy));
            if (!isCollidingWithEnemy)
            {
                return;
            }

            GetDamage(EnemyDamageSustained);
        }
    }
}