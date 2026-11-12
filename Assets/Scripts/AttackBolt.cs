using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Audio;
using Entities.Enemy;
using UnityEngine;
using UnityEngine.Serialization;

public class AttackBolt : MonoBehaviour
{
    [FormerlySerializedAs("LifetimeInSeconds")] [SerializeField]
    public float lifetimeInSeconds = 2f;

    [FormerlySerializedAs("SplashDamageRange")] [SerializeField]
    private float splashDamageRange = 1f;

    [SerializeField]
    private CircleCollider2D circleCollider;

    [SerializeField]
    private GameObject explosionParticleSystem;

    [SerializeField]
    private GameObject boltTrailParticleSystem;

    [SerializeField]
    private GameObject stunEffectOverEnemy;

    public void Propel(Vector2 direction)
    {
        var rigidbodyComponent = GetComponent<Rigidbody2D>();
        rigidbodyComponent.linearVelocity += direction;
    }

    private void Awake()
    {
        StartCoroutine(SelfdestructOnLifetimeEnd());
    }

    private IEnumerator SelfdestructOnLifetimeEnd()
    {
        yield return new WaitForSeconds(lifetimeInSeconds);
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
        return FindObjectsByType<Enemy>()
            .Where(x => Vector2.Distance(gameObject.transform.position, x.transform.position) <= splashDamageRange)
            .ToList();
    }
}
