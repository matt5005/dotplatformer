using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [Range(1, 200)]
    [SerializeField]
    private int Damage = 100;

    [SerializeField]
    private GameObject ExplosionVFX;

    [SerializeField]
    private int ExplosionDuration = 1;

    public int GetDamage()
    {
        return Damage;
    }

    public void SelfDestroy()
    {
        Destroy(gameObject);
    }

    public GameObject GetExplosionVFX()
    {
        return ExplosionVFX;
    }

    public int GetExplosionDuration()
    {
        return ExplosionDuration;
    }
}