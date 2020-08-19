using System.Collections.Generic;
using UnityEngine;

public class EnemyPathing : MonoBehaviour
{
    private WaveConfig _waveConfiguration;
    private int _waypointIndex = 0;
    private List<Transform> _waypoints;

    public void SetWaveConfiguration(WaveConfig waveConfiguration)
    {
        _waveConfiguration = waveConfiguration;
    }

    private void Move()
    {
        if (_waypointIndex <= _waypoints.Count - 1)
        {
            var targetPosition = _waypoints[_waypointIndex].transform.position;
            var movementThisFrame = _waveConfiguration.GetMovementSpeed() * Time.deltaTime;

            transform.position = Vector2.MoveTowards(transform.position, targetPosition, movementThisFrame);

            if (transform.position == targetPosition)
            {
                _waypointIndex++;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _waypoints = _waveConfiguration?.GetWaypoints() ?? new List<Transform>();
        transform.position = _waypoints[_waypointIndex].transform.position;
    }

    private void Update()
    {
        Move();
    }
}