using System.Collections.Generic;
using UnityEngine;

public class EnemyPathing : MonoBehaviour
{
    private int _waypointIndex = 0;

    [Range(1f, 10f)]
    [SerializeField]
    private float MovementSpeed = 2f;

    [SerializeField]
    private WaveConfig WaveConfiguration;

    private List<Transform> _waypoints;

    private void Move()
    {
        if (_waypointIndex <= _waypoints.Count - 1)
        {
            var targetPosition = _waypoints[_waypointIndex].transform.position;
            var movementThisFrame = MovementSpeed * Time.deltaTime;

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
        _waypoints = WaveConfiguration?.GetWaypoints() ?? new List<Transform>();
        transform.position = _waypoints[_waypointIndex].transform.position;
    }

    private void Update()
    {
        Move();
    }
}