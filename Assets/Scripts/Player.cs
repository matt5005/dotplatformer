using Assets.Scripts.Common;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    private const string ActionButtonShoot = "Fire1";
    private const string AxisHorizontal = "Horizontal";
    private const string AxisVertical = "Vertical";

    private Coroutine _rapidFireCoroutine
        ;

    private float _xMaxPosition;
    private float _xMinPosition;
    private float _yMaxPosition;
    private float _yMinPosition;

    [Header("SFX")]
    [SerializeField]
    private AudioClip[] DeathExplosionSFX;

    [Range(0.01f, 1f)]
    [SerializeField]
    private float DeathExplosionVolume = 0.75f;

    [Header("VFX")]
    [SerializeField]
    private GameObject DeathExplosionVFX;

    [SerializeField]
    private float DeathExplosionDuration = 3f;

    [Header("Arena Padding")]
    [SerializeField]
    private float PaddingHorizontal = 1f;

    [SerializeField]
    private float PaddingVertical = 1f;

    [Header("Player")]
    [Range(1f, 20f)]
    [SerializeField]
    private float PlayerSpeed = 10f;

    [SerializeField]
    private float Health = 200f;

    [Header("Projectile")]
    [Range(0.01f, 2f)]
    [SerializeField]
    private float ProjectileDelayPeriodInSeconds = 1f;

    [SerializeField]
    private GameObject ProjectilePrefab = null;

    [Range(1f, 100f)]
    [SerializeField]
    private float ProjectileSpeed = 20f;

    [SerializeField]
    private AudioClip ProjectileShootSFX;

    [Range(0.01f, 1f)]
    [SerializeField]
    private float ProjectileShootVolume = 0.1f;

    #region Init

    private void SetUpMoveBoundaries()
    {
        Camera gameCamera = Camera.main;
        _xMinPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + PaddingHorizontal;
        _xMaxPosition = gameCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - PaddingHorizontal;
        _yMinPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y + PaddingVertical;
        _yMaxPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 1, 0)).y - PaddingVertical;
    }

    #endregion Init

    #region Player Actions

    private IEnumerator FireContinuously()
    {
        while (true)
        {
            var projectile = Instantiate(ProjectilePrefab, transform.position, transform.rotation);
            var projectileBody = projectile.GetComponent<Rigidbody2D>();

            projectileBody.velocity =
                MathHelper.Rotate(new Vector2(0, ProjectileSpeed), projectile.transform.rotation.eulerAngles.z * Mathf.Deg2Rad);

            if (ProjectileShootSFX != null)
            {
                AudioSource.PlayClipAtPoint(ProjectileShootSFX, Camera.main.transform.position, ProjectileShootVolume);
            }

            yield return new WaitForSeconds(ProjectileDelayPeriodInSeconds);
        }
    }

    private void Move()
    {
        var deltaX = Input.GetAxis(AxisHorizontal) * Time.deltaTime * PlayerSpeed;
        var deltaY = Input.GetAxis(AxisVertical) * Time.deltaTime * PlayerSpeed;

        var nextXPosition = Mathf.Clamp(transform.position.x + deltaX, _xMinPosition, _xMaxPosition);
        var nextYPosition = Mathf.Clamp(transform.position.y + deltaY, _yMinPosition, _yMaxPosition);

        transform.position = new Vector2(nextXPosition, nextYPosition);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var damageDealer = other.gameObject.GetComponent<DamageDealer>();
        if (damageDealer == null)
        {
            return;
        }

        ProcessHit(damageDealer);
    }

    private void PlayDeathSFX()
    {
        if (DeathExplosionSFX == null || DeathExplosionSFX.Length == 0)
        {
            return;
        }

        var randomSoundIndex = Random.Range(0, DeathExplosionSFX.Length - 1);
        AudioSource.PlayClipAtPoint(DeathExplosionSFX[randomSoundIndex], Camera.main.transform.position, DeathExplosionVolume);
    }

    private void ProcessHit(DamageDealer damageDealer)
    {
        Health -= damageDealer.GetDamage();
        damageDealer.SelfDestroy();

        if (Health <= 0)
        {
            Destroy(gameObject);

            if (DeathExplosionVFX != null)
            {
                var explosion = Instantiate(DeathExplosionVFX, transform.position, transform.rotation);
                Destroy(explosion, DeathExplosionDuration);
            }

            PlayDeathSFX();
        }
    }

    private void Shoot()
    {
        if (Input.GetButtonDown(ActionButtonShoot))
        {
            _rapidFireCoroutine = StartCoroutine(FireContinuously());
        }
        if (Input.GetButtonUp(ActionButtonShoot) && _rapidFireCoroutine != null)
        {
            StopCoroutine(_rapidFireCoroutine);
        }
    }

    #endregion Player Actions

    // Start is called before the first frame update
    private void Start()
    {
        SetUpMoveBoundaries();
    }

    // Update is called once per frame
    private void Update()
    {
        Move();
        Shoot();
    }
}