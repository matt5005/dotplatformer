using Assets.Scripts.Common;
using UnityEngine;

namespace Assets.Scripts
{
    public abstract class GameEntity : MonoBehaviour
    {
        #region SFX

        [Header("SFX")]
        [SerializeField]
        protected AudioClip[] DeathExplosionSFX;

        [Range(0.01f, 1f)]
        [SerializeField]
        protected float DeathExplosionVolume;

        [SerializeField]
        protected AudioClip ProjectileShootSFX;

        [Range(0.01f, 1f)]
        [SerializeField]
        protected float ProjectileShootVolume;

        #endregion SFX

        #region VFX

        [Header("VFX")]
        [SerializeField]
        protected float DeathExplosionMaxDuration = 1f;

        [SerializeField]
        protected GameObject DeathExplosionVFX;

        #endregion VFX

        #region Attributes

        [Header("Attributes")]
        [SerializeField]
        protected float Health;

        [Range(1f, 20f)]
        [SerializeField]
        protected float Speed = 10f;

        #endregion Attributes

        #region Projectiles

        [Header("Projectile")]
        [SerializeField]
        protected GameObject ProjectilePrefab;

        [Range(1f, 100f)]
        [SerializeField]
        protected float ProjectileSpeed;

        #endregion Projectiles

        public GameEntity(float defaultDeathExplosionVolume, float defaultShootVolume, float projectileSpeed, float health, float speed)
        {
            DeathExplosionVolume = defaultDeathExplosionVolume;
            ProjectileShootVolume = defaultShootVolume;
        }

        protected void ProcessHit(DamageDealer damageDealer)
        {
            Health -= damageDealer.GetDamage();

            var vfx = damageDealer.GetExplosionVFX();
            if (vfx != null)
            {
                var explosion = Instantiate(vfx, transform.position, transform.rotation);
                Destroy(explosion, damageDealer.GetExplosionDuration());
            }

            damageDealer.SelfDestroy();

            if (Health <= 0)
            {
                ProcessDeath();
            }
        }

        protected void Shoot(bool flipProjectileVertically = false)
        {
            var projectile = Instantiate(ProjectilePrefab, transform.position, transform.rotation);
            var projectileBody = projectile.GetComponent<Rigidbody2D>();

            if (flipProjectileVertically)
            {
                projectile.transform.rotation *= Quaternion.Euler(0, 0, 180f);
            }

            projectileBody.velocity =
                MathHelper.Rotate(new Vector2(0, ProjectileSpeed), projectile.transform.rotation.eulerAngles.z * Mathf.Deg2Rad);

            if (ProjectileShootSFX != null)
            {
                AudioSource.PlayClipAtPoint(ProjectileShootSFX, Camera.main.transform.position, ProjectileShootVolume);
            }
        }

        protected abstract void Move();

        private void PlayDeathSFX()
        {
            if (DeathExplosionSFX == null || DeathExplosionSFX.Length == 0)
            {
                return;
            }

            var randomSoundIndex = Random.Range(0, DeathExplosionSFX.Length - 1);
            AudioSource.PlayClipAtPoint(DeathExplosionSFX[randomSoundIndex], Camera.main.transform.position, DeathExplosionVolume);
        }

        protected virtual void ProcessDeath()
        {
            Destroy(gameObject);

            if (DeathExplosionVFX != null)
            {
                var explosion = Instantiate(DeathExplosionVFX, transform.position, transform.rotation);
                Destroy(explosion, DeathExplosionMaxDuration);
            }

            PlayDeathSFX();
        }

        public float GetHealthPoints()
        {
            return Health;
        }

        #region Events

        private void OnTriggerEnter2D(Collider2D other)
        {
            var damageDealer = other.gameObject.GetComponent<DamageDealer>();
            if (damageDealer == null)
            {
                return;
            }

            ProcessHit(damageDealer);
        }

        #endregion Events
    }
}