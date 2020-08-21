using Assets.Scripts.Common;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float _shotCounter;

    [SerializeField]
    private GameObject DeathExplosionAnimation;

    [SerializeField]
    private float DeathExplosionDuration = 1f;

    [SerializeField]
    private float Health = 100;

    [Range(0.01f, 10f)]
    [SerializeField]
    private float MaxTimeBetweenShots = 2f;

    [Range(0.01f, 10f)]
    [SerializeField]
    private float MinTimeBetweenShots = 0.2f;

    [SerializeField]
    private GameObject ProjectilePrefab = null;

    [Range(1f, 100f)]
    [SerializeField]
    private float ProjectileSpeed = 20f;
    private void CountDownAndShot()
    {
        _shotCounter -= Time.deltaTime;
        if (_shotCounter <= 0f)
        {
            Shoot();
            ResetShotCounter();
        }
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

    private void ProcessDeath()
    {
        Destroy(gameObject);

        if (DeathExplosionAnimation == null)
        {
            return;
        }

        var explosion = Instantiate(DeathExplosionAnimation, transform.position, transform.rotation);
        Destroy(explosion, DeathExplosionDuration);
    }

    private void ProcessHit(DamageDealer damageDealer)
    {
        Health -= damageDealer.GetDamage();
        damageDealer.SelfDestroy();

        if (Health <= 0)
        {
            ProcessDeath();
        }
    }

    private void ResetShotCounter()
    {
        _shotCounter = Random.Range(MinTimeBetweenShots, MaxTimeBetweenShots);
    }

    private void Shoot()
    {
        var projectile = Instantiate(ProjectilePrefab, transform.position, transform.rotation);
        var projectileBody = projectile.GetComponent<Rigidbody2D>();

        projectile.transform.rotation *= Quaternion.Euler(0, 0, 180f);

        projectileBody.velocity =
                MathHelper.Rotate(new Vector2(0, ProjectileSpeed), projectile.transform.rotation.eulerAngles.z * Mathf.Deg2Rad);
    }

    private void Start()
    {
        ResetShotCounter();
    }

    private void Update()
    {
        CountDownAndShot();
    }
}