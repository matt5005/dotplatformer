using Assets.Scripts;
using System.Collections;
using UnityEngine;

public class Player : GameEntity
{
    private const string ActionButtonShoot = "Fire1";
    private const string AxisHorizontal = "Horizontal";
    private const string AxisVertical = "Vertical";

    private Coroutine _rapidFireCoroutine;

    private float _xMaxPosition;
    private float _xMinPosition;
    private float _yMaxPosition;
    private float _yMinPosition;

    [Header("Projectile additional data")]
    [Range(0.01f, 2f)]
    [SerializeField]
    protected float ProjectileDelayPeriodInSeconds = 1f;

    [Header("Arena Padding")]
    [SerializeField]
    private float PaddingHorizontal = 1f;

    [SerializeField]
    private float PaddingVertical = 1f;

    public Player() : base(0.5f, 0.1f, 20f, 200f, 20f)
    {
    }

    private IEnumerator FireContinuously()
    {
        while (true)
        {
            Shoot();

            yield return new WaitForSeconds(ProjectileDelayPeriodInSeconds);
        }
    }

    protected override void Move()
    {
        var deltaX = Input.GetAxis(AxisHorizontal) * Time.deltaTime * Speed;
        var deltaY = Input.GetAxis(AxisVertical) * Time.deltaTime * Speed;

        var nextXPosition = Mathf.Clamp(transform.position.x + deltaX, _xMinPosition, _xMaxPosition);
        var nextYPosition = Mathf.Clamp(transform.position.y + deltaY, _yMinPosition, _yMaxPosition);

        transform.position = new Vector2(nextXPosition, nextYPosition);
    }

    protected override void ProcessDeath()
    {
        base.ProcessDeath();

        FindObjectOfType<SceneLoader>().LoadGameOver();
    }

    private void CheckForShooting()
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

    #region Events

    private void Start()
    {
        Camera gameCamera = Camera.main;

        _xMinPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + PaddingHorizontal;
        _xMaxPosition = gameCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - PaddingHorizontal;
        _yMinPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y + PaddingVertical;
        _yMaxPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 1, 0)).y - PaddingVertical;
    }

    private void Update()
    {
        Move();
        CheckForShooting();
    }

    #endregion Events
}