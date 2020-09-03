using UnityEngine;

namespace Assets.Scripts
{
    public class AliveEntity : MonoBehaviour
    {
        [SerializeField]
        public float Health = 100f;

        protected void GetHit(float damage)
        {
            Health -= damage;

            if(Health < 0)
            {
                ProcessDeath();
            }
        }

        protected virtual void ProcessDeath()
        {
            Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var projectile = collision.gameObject.GetComponent<Projectile>();

            if (projectile != null)
            {
                GetHit(projectile.GetDamage());
                Destroy(projectile);
            }
        }
    }
}