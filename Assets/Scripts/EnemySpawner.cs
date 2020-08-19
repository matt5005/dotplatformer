using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private int _startingWave = 0;

    [SerializeField]
    private List<WaveConfig> WaveConfigurations;

    private IEnumerator SpawnAllEnemiesInWave(WaveConfig waveData)
    {
        for (var enemyIndex = 0; enemyIndex < waveData.GetEnemyCount(); enemyIndex++)
        {
            Instantiate(waveData.GetEnemyPrefab(),
                waveData.GetWaypoints()[0].transform.position,
                Quaternion.identity);

            yield return new WaitForSeconds(waveData.GetSpawnDelay());
        }
    }

    // Start is called before the first frame update
    private void Start()
    {
        var currentWave = WaveConfigurations[_startingWave];
        StartCoroutine(SpawnAllEnemiesInWave(currentWave));
    }

    // Update is called once per frame
    private void Update()
    {
    }
}