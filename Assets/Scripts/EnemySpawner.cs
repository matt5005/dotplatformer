using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private List<WaveConfiguration> WaveConfigurations;

    [SerializeField]
    private bool IsLooping = false;

    private IEnumerator SpawnAllEnemiesInWave(WaveConfiguration waveConfiguration)
    {
        for (var enemyIndex = 0; enemyIndex < waveConfiguration.GetEnemyCount(); enemyIndex++)
        {
            var enemy = Instantiate(waveConfiguration.GetEnemyPrefab(),
                waveConfiguration.GetWaypoints()[0].transform.position,
                Quaternion.identity);

            enemy.GetComponent<Enemy>()?.SetWaveConfiguration(waveConfiguration);
            yield return new WaitForSeconds(waveConfiguration.GetSpawnDelay());
        }
    }

    private IEnumerator SpawnAllWaves()
    {
        foreach (var wave in WaveConfigurations)
        {
            yield return SpawnAllEnemiesInWave(wave);
        }
    }

    private IEnumerator Start()
    {
        do
        {
            yield return StartCoroutine(SpawnAllWaves());
        }
        while (IsLooping);
    }

    private void Update()
    {
    }
}