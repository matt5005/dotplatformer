using Assets.Scripts.Audio;
using Entities.Enemy;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts
{
    public class AttackBolt : MonoBehaviour
    {
        [SerializeField]
        public float LifetimeInSeconds = 2f;

        [SerializeField]
        private float SplashDamageRange = 1f;

        [SerializeField]
        private CircleCollider2D circleCollider = null;

        [SerializeField]
        private GameObject explosionParticleSystem = null;

        [SerializeField]
        private GameObject boltTrailParticleSystem = null;

        [SerializeField]
        private GameObject stunEffectOverEnemy = null;

        public void Propel(Vector2 direction)
        {
            var rigidbody = GetComponent<Rigidbody2D>();
            rigidbody.velocity += direction;
        }

        private void Awake()
        {
            StartCoroutine(SelfdestructOnLifetimeEnd());
        }

        private IEnumerator SelfdestructOnLifetimeEnd()
        {
            yield return new WaitForSeconds(LifetimeInSeconds);
            Selfdestruct();
        }

        private void Selfdestruct()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.AttackExplode);

            Destroy(gameObject);
            var explosion = Instantiate(explosionParticleSystem, transform.position, Quaternion.identity);
            Destroy(explosion, 1f);

            var enemies = GetEnemiesInRange();
            if (enemies?.Any() ?? false)
            {
                foreach (var enemy in enemies)
                {
                    enemy.Stun(stunEffectOverEnemy);
                }
            }
        }

        private void Update()
        {
            if (circleCollider.IsTouchingLayers(LayerMask.GetMask(Names.Layers.Enemy, Names.Layers.Attack)))
            {
                Selfdestruct();
            }

            var trail = Instantiate(boltTrailParticleSystem, transform.position, Quaternion.identity);
            Destroy(trail, 1f);
        }

        private List<Enemy> GetEnemiesInRange()
        {
            return FindObjectsOfType<Enemy>()
                .Where(x => Vector2.Distance(gameObject.transform.position, x.transform.position) <= SplashDamageRange)
                .ToList();
        }
    }
}