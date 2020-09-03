using System.Collections;
using System.Linq;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    private bool _isShooting = true;

    [SerializeField]
    private GameObject Gun = null;

    [SerializeField]
    private Projectile Projectile = null;

    [SerializeField]
    private float ShootingDelay = 2f;

    public IEnumerator Fire()
    {
        while (_isShooting && Gun != null)
        {
            yield return new WaitForSeconds(ShootingDelay);
            Instantiate(Projectile, Gun.transform.position, Projectile.transform.rotation);
        }
    }

    #region Events

    private void Start()
    {
        StartCoroutine(Fire());
    }

    private void Update()
    {
    }

    #endregion Events
}