using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Wave Configuration")]
public class WaveConfig : ScriptableObject
{
    [Range(1, 20)]
    [SerializeField]
    private int EnemyCount = 5;

    [SerializeField]
    private GameObject EnemyPrefab;

    [Range(0.5f, 15f)]
    [SerializeField]
    private float MovementSpeed = 2f;

    [SerializeField]
    private GameObject PathPrefab;

    [Range(0.1f, 10f)]
    [SerializeField]
    private float SpawnDelay = 0.5f;

    [SerializeField]
    private float SpawnRandomFactor = 0.3f;

    public int GetEnemyCount()
    {
        return EnemyCount;
    }

    public GameObject GetEnemyPrefab()
    {
        return EnemyPrefab;
    }

    public float GetMovementSpeed()
    {
        return MovementSpeed;
    }

    public float GetSpawnDelay()
    {
        return SpawnDelay;
    }

    public float GetSpawnRandomFactor()
    {
        return SpawnRandomFactor;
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