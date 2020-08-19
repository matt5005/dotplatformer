using Assets.Scripts.Common;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    private const string ActionButtonShoot = "Fire1";
    private const string AxisHorizontal = "Horizontal";
    private const string AxisVertical = "Vertical";

    private float _xMaxPosition;

    private float _xMinPosition;

    private float _yMaxPosition;

    private float _yMinPosition;

    [SerializeField]
    private float Health = 200f;

    [Header("Arena Padding")]
    [SerializeField]
    private float PaddingHorizontal = 1f;

    [SerializeField]
    private float PaddingVertical = 1f;

    [Header("Player")]
    [Range(1f, 20f)]
    [SerializeField]
    private float PlayerSpeed = 10f;

    [Header("Projectile")]
    [Range(0.01f, 2f)]
    [SerializeField]
    private float ProjectileDelayPeriodInSeconds = 1f;

    [SerializeField]
    private GameObject ProjectilePrefab = null;

    [Range(1f, 100f)]
    [SerializeField]
    private float ProjectileSpeed = 20f;

    private Coroutine RapidFireCoroutine;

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

    private void ProcessHit(DamageDealer damageDealer)
    {
        Health -= damageDealer.GetDamage();
        damageDealer.SelfDestroy();

        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void Shoot()
    {
        if (Input.GetButtonDown(ActionButtonShoot))
        {
            RapidFireCoroutine = StartCoroutine(FireContinuously());
        }
        if (Input.GetButtonUp(ActionButtonShoot) && RapidFireCoroutine != null)
        {
            StopCoroutine(RapidFireCoroutine);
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