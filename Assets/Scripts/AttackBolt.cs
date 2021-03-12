using Common;
using System.Collections;
using UnityEngine;

public class AttackBolt : MonoBehaviour
{
    [SerializeField]
    public float LifetimeInSeconds = 2f;

    [SerializeField]
    private CircleCollider2D circleCollider;

    [SerializeField]
    private GameObject explosionParticleSystem;

    [SerializeField]
    private GameObject boltTrailParticleSystem;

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
        Destroy(gameObject);
        var explosion = Instantiate(explosionParticleSystem, transform.position, Quaternion.identity);
        Destroy(explosion, 1f);
    }

    private void Update()
    {
        if (circleCollider.IsTouchingLayers(LayerMask.GetMask(NameConstants.Layers.Enemy, NameConstants.Layers.Attack)))
        {
            Selfdestruct();
        }

        var trail = Instantiate(boltTrailParticleSystem, transform.position, Quaternion.identity);
        Destroy(trail, 1f);
    }
}