using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private int _startingWave = 0;

    [SerializeField]
    private List<WaveConfig> WaveConfigurations;

    [SerializeField]
    private bool IsLooping = false;

    private IEnumerator SpawnAllEnemiesInWave(WaveConfig waveConfiguration)
    {
        for (var enemyIndex = 0; enemyIndex < waveConfiguration.GetEnemyCount(); enemyIndex++)
        {
            var enemy = Instantiate(waveConfiguration.GetEnemyPrefab(),
                waveConfiguration.GetWaypoints()[0].transform.position,
                Quaternion.identity);

            enemy.GetComponent<EnemyPathing>()?.SetWaveConfiguration(waveConfiguration);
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

    // Start is called before the first frame update
    private IEnumerator Start()
    {
        do
        {
            yield return StartCoroutine(SpawnAllWaves());
        }
        while (IsLooping);
    }

    // Update is called once per frame
    private void Update()
    {
    }
}