using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private bool _spawn = true;

    [SerializeField]
    private float MinSpawnDelay = -1f;

    [SerializeField]
    private float MaxSpawnDelay = -1f;

    [SerializeField]
    private Attacker AttackerPrefab = null;

    private void SpawnAttacker()
    {
        Instantiate(AttackerPrefab, transform.position, AttackerPrefab.transform.rotation);
    }

    #region Events

    private IEnumerator Start()
    {
        if (AttackerPrefab == null)
        {
            throw new System.ArgumentNullException(nameof(AttackerPrefab));
        }

        if (MinSpawnDelay < 0f || MaxSpawnDelay < 0f || MinSpawnDelay > MaxSpawnDelay)
        {
            throw new System.ArgumentOutOfRangeException($"SpawnDelay parameters have invalid values! Min:{MinSpawnDelay}; Max:{MaxSpawnDelay}");
        }

        while (_spawn)
        {
            yield return new WaitForSeconds(Random.Range(MinSpawnDelay, MaxSpawnDelay));
            SpawnAttacker();
        }
    }

    private void Update()
    {
    }

    #endregion Events
}