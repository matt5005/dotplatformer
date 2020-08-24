using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Wave Configuration")]
public class WaveConfiguration : ScriptableObject
{
    [Range(1, 20)]
    [SerializeField]
    private int EnemyCount = 5;

    [SerializeField]
    private GameObject EnemyPrefab;

    [SerializeField]
    private GameObject PathPrefab;

    [Range(0.1f, 10f)]
    [SerializeField]
    private float SpawnDelay = 0.5f;

    public int GetEnemyCount()
    {
        return EnemyCount;
    }

    public GameObject GetEnemyPrefab()
    {
        return EnemyPrefab;
    }

    public float GetSpawnDelay()
    {
        return SpawnDelay;
    }

    public List<Transform> GetWaypoints()
    {
        var waypoints = new List<Transform>();
        foreach (Transform child in PathPrefab.transform)
        {
            waypoints.Add(child);
        }
        return waypoints;
    }
}