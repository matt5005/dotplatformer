using Assets.Scripts.Audio;
using Assets.Scripts.Menus;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Entities.Player
{
    public class Player : Entity
    {
        private const float DeathDelay = 0.75f;
        private const float DeathKickUp = 12f;
        private const int EnemyDamageSustained = 100;
        private const int HazardsDamageSustained = 200;
        private const float MovementMagnitudeThreshold = 0.1f;

        private static readonly int Hurt = Animator.StringToHash("Hurt");

        private Button _attackButton;

        private bool _canMove = true;

        [Header("Input controls")]
        private InputMaster _controls;

        private GameSession _gameSession;
        private Vector2 _movementDirection = Vector2.zero;
        private CapsuleCollider2D _playerBodyCollider;
        private BoxCollider2D _playerFeetCollider;
        private bool _wasPreviouslyMovingRight;

        [SerializeField]
        private int attackCost = 75;

        [SerializeField]
        private AttackBolt bolt;

        [SerializeField]
        private float boltPropelPower = 10f;

        [SerializeField]
        private bool restrictAttackWhenStanding = false;

        [SerializeField]
        public ParticleSystem FireParticles;

        public bool CanMove
        {
            get { return IsAlive && _canMove; }
            set
            {
                _canMove = value;
            }
        }

        public bool IsImmune { get; set; } = false;

        public void Attack()
        {
            if (!CanMove)
            {
                return;
            }

            var enoughMoney = _gameSession.GetScore();
            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground));
            if (enoughMoney < attackCost || restrictAttackWhenStanding && isTouchingGround && _movementDirection.magnitude <= MovementMagnitudeThreshold)
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.AttackShot);

            var attackReady = Instantiate(bolt,
                transform.position,
                Quaternion.identity);

            attackReady.Propel(new Vector2(boltPropelPower * (_wasPreviouslyMovingRight ? 1 : -1), 0f));

            _gameSession.SpendScore(attackCost);
        }

        public void Jump()
        {
            if (!CanMove)
            {
                return;
            }

            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground, Names.Layers.StunnedEnemy));
            if (!CanMove || !isTouchingGround)
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.PlayerJump);

            var velocity = Rigidbody.velocity;
            var speedHorizontalFraction = velocity.x * Time.deltaTime;
            velocity += new Vector2(-speedHorizontalFraction, jumpPower);
            Rigidbody.velocity = velocity;
        }

        public void KillPlayer()
        {
            IsAlive = false;
            Die();
        }

        public void Move(Vector2 direction)
        {
            if (!CanMove)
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

        public void UpdateSkin()
        {
            var animator = GetComponent<Animator>();

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.PlayerSkinKey);
            animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }

        protected override void Die()
        {
            Animator.SetTrigger(Hurt);
            Rigidbody.velocity = new Vector2(-Rigidbody.velocity.x, DeathKickUp);
            ProcessDeath();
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
            _controls.Player.Pause.performed += _ => Pause();

            IsAlive = true;
            _movementDirection = Vector2.zero;
        }

        private void CollisionWithEnemyHandler()
        {
            if (!CanMove)
            {
                return;
            }

            var isCollidingWithHazard = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Hazards));
            if (isCollidingWithHazard)
            {
                AudioManager.Instance.PlaySoundEffect(Names.Sounds.EnemyHit);
                GetDamage(HazardsDamageSustained);
                return;
            }

            var isCollidingWithEnemy = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Enemy));
            if (!isCollidingWithEnemy)
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.EnemyHit);
            GetDamage(EnemyDamageSustained);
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

        private void OnDisable()
        {
            if (_controls == null)
            {
                return;
            }

            _controls.Disable();
        }

        private void OnEnable()
        {
            if (_controls == null)
            {
                return;
            }

            _controls.Enable();
        }

        private void Pause()
        {
            var assistant = FindObjectOfType<PauseAssistant>();
            if (assistant == null)
            {
                return;
            }

            assistant.PauseGame();
        }

        private void ProcessDeath()
        {
            IsAlive = false;
            StartCoroutine(_gameSession.ProcessPlayerInjury(DeathDelay));
        }

        private void SlowDownJump()
        {
            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground));
            if (!isTouchingGround)
            {
                var velocity = new Vector2(Rigidbody.velocity.x * 0.98f, Rigidbody.velocity.y);
                Rigidbody.velocity = velocity;
            }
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

            _gameSession = FindObjectsOfType<GameSession>()?.Aggregate((s1, s2) => s1.SessionCreatedTime < s2.SessionCreatedTime ? s1 : s2);

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.PlayerSkinKey);
            Animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }

        private void Update()
        {
            if (!CanMove)
            {
                return;
            }

            Move(_movementDirection);

            var shallAllowAttack = true;
            if (restrictAttackWhenStanding)
            {
                var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground));
                shallAllowAttack = !isTouchingGround || _movementDirection.magnitude > MovementMagnitudeThreshold;
            }

            var enoughMoney = _gameSession.GetScore();

            if (_attackButton != null)
            {
                _attackButton.interactable = enoughMoney >= attackCost && shallAllowAttack;
            }

            Flip();
            UpdateState();
            if (!IsImmune)
            {
                CollisionWithEnemyHandler();
            }
            SlowDownJump();
        }

        private void UpdateState()
        {
            Animator.SetTrigger(Rigidbody.velocity == Vector2.zero ? "Idle" : "Run");
        }
    }
}