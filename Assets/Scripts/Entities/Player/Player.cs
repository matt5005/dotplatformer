using System.Collections;
using System.Linq;
using Audio;
using Menus;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Entities.Player
{
    public class Player : Entity
    {
        [FormerlySerializedAs("FireParticles")] [SerializeField]
        public ParticleSystem fireParticles;

        private const float DeathDelay = 0.75f;
        private const float DeathKickUp = 12f;
        private const int EnemyDamageSustained = 100;
        private const int HazardsDamageSustained = 200;
        private const float MovementMagnitudeThreshold = 0.1f;

        private static readonly int Hurt = Animator.StringToHash("Hurt");

        private Button _attackButton;

        private bool _canMove = true;

        private GameSession _gameSession;
        private float _jumpPressedRemember;
        private Vector2 _movementDirection = Vector2.zero;
        private CapsuleCollider2D _playerBodyCollider;
        private BoxCollider2D _playerFeetCollider;
        private float _damageInvulnerabilityRemaining;
        private float _touchingGroundRemember;
        private bool _wasPreviouslyMovingRight;

        [SerializeField]
        private int attackCost = 75;

        [SerializeField]
        private AttackBolt bolt;

        [SerializeField]
        private float boltPropelPower = 10f;

        [SerializeField]
        private bool restrictAttackWhenStanding;

        [FormerlySerializedAs("TimeToJumpAfterPressingJumpInSeconds")]
        [SerializeField]
        [Range(0.01f, 0.3f)]
        private float timeToJumpAfterPressingJumpInSeconds = 0.12f;

        [FormerlySerializedAs("TimeToJumpAfterTouchingGroundInSeconds")]
        [SerializeField]
        [Range(0.01f, 0.5f)]
        private float timeToJumpAfterTouchingGroundInSeconds = 0.2f;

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
            _jumpPressedRemember = timeToJumpAfterPressingJumpInSeconds;
        }

        public void KillPlayer(DeathCause cause = DeathCause.Unknown)
        {
            IsAlive = false;
            _gameSession?.RecordDeathCause(cause);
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

            Rigidbody.linearVelocity = new Vector2(speed * Mathf.Sign(direction.x), Rigidbody.linearVelocity.y);

            if (Mathf.Abs(direction.x) > MovementMagnitudeThreshold)
            {
                _wasPreviouslyMovingRight = direction.x > 0;
            }
        }

        public void StopHorizontalMovement()
        {
            var body = Rigidbody != null ? Rigidbody : GetComponent<Rigidbody2D>();
            if (body == null)
            {
                return;
            }

            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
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
            Rigidbody.linearVelocity = new Vector2(-Rigidbody.linearVelocity.x, DeathKickUp);
            ProcessDeath();
        }

        protected override void GetDamage(float damage)
        {
            if (IsImmune || _damageInvulnerabilityRemaining > 0f)
            {
                return;
            }

            base.GetDamage(damage);

            if (IsAlive && _gameSession != null)
            {
                _damageInvulnerabilityRemaining = _gameSession.GetDifficultyProfile().PostHitInvulnerabilitySeconds;
            }
        }

        private void Awake()
        {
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
                _gameSession?.RecordDeathCause(DeathCause.Hazard);
                GetDamage(HazardsDamageSustained);
                return;
            }

            var isCollidingWithEnemy = _playerBodyCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Enemy));
            if (!isCollidingWithEnemy)
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.EnemyHit);
            _gameSession?.RecordDeathCause(DeathCause.Enemy);
            GetDamage(EnemyDamageSustained);
        }

        private IEnumerator InitiationCoroutine()
        {
            yield return new WaitForEndOfFrame();

            if (_gameSession != null && _gameSession.TryGetLastCheckpoint(out var checkpointPosition))
            {
                transform.position = checkpointPosition + new Vector3(0f, .25f, 0f);
                yield break;
            }

            var lamps = FindObjectsByType<Lamp>()?.Where(x => x.ActivationTime.HasValue).ToList();
            if (lamps?.Any() ?? false)
            {
                transform.position = lamps.OrderByDescending(x => x.ActivationTime).First().transform.position + new Vector3(0f, .25f, 0f);
            }
        }

        private void Pause()
        {
            var assistant = FindAnyObjectByType<PauseAssistant>();
            if (assistant == null)
            {
                return;
            }

            assistant.PauseGame();
        }

        private void PerformJump()
        {
            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground, Names.Layers.StunnedEnemy));
            if (_jumpPressedRemember <= 0f || !CanMove || _touchingGroundRemember <= 0f)
            {
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.PlayerJump);

            var velocity = Rigidbody.linearVelocity;
            var speedHorizontalFraction = velocity.x * Time.deltaTime;
            velocity += new Vector2(-speedHorizontalFraction, jumpPower);
            Rigidbody.linearVelocity = velocity;
            _jumpPressedRemember = 0f;
            _touchingGroundRemember = 0f;
        }

        private void ProcessDeath()
        {
            IsAlive = false;
            StartCoroutine(_gameSession.ProcessPlayerInjury(DeathDelay));
        }

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Animator = GetComponent<Animator>();

            _playerBodyCollider = GetComponent<CapsuleCollider2D>();
            _playerFeetCollider = GetComponent<BoxCollider2D>();

            StartCoroutine(InitiationCoroutine());

            var buttons = FindObjectsByType<Button>();
            _attackButton = buttons?.FirstOrDefault(x => x.tag == "Attack");

            _gameSession = FindObjectsByType<GameSession>()?.Aggregate((s1, s2) => s1.SessionCreatedTime < s2.SessionCreatedTime ? s1 : s2);

            if (_gameSession != null)
            {
                var profile = _gameSession.GetDifficultyProfile();
                timeToJumpAfterPressingJumpInSeconds = profile.JumpBufferSeconds;
                timeToJumpAfterTouchingGroundInSeconds = profile.CoyoteTimeSeconds;
            }

            var skinIndex = PlayerPrefs.GetInt(OptionsAssistant.PlayerSkinKey);
            Animator.runtimeAnimatorController = animatorControllers[skinIndex];
        }

        private void Update()
        {
            _damageInvulnerabilityRemaining = Mathf.Max(0f, _damageInvulnerabilityRemaining - Time.deltaTime);

            if (!CanMove)
            {
                return;
            }

            var isTouchingGround = _playerFeetCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Ground, Names.Layers.StunnedEnemy));
            if (isTouchingGround)
            {
                _touchingGroundRemember = timeToJumpAfterTouchingGroundInSeconds;
            }

            Move(_movementDirection);
            PerformJump();

            _jumpPressedRemember -= Time.deltaTime;
            _touchingGroundRemember -= Time.deltaTime;

            var shallAllowAttack = true;
            if (restrictAttackWhenStanding)
            {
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
        }

        private void UpdateState()
        {
            Animator.SetTrigger(Rigidbody.linearVelocity == Vector2.zero ? "Idle" : "Run");
        }
    }
}
