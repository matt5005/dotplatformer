using Assets.Scripts;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : GameEntity
{
    private float _shotCounter;

    private WaveConfiguration _waveConfiguration;

    private GameSession _gameSession;

    private int _waypointIndex = 0;

    private List<Transform> _waypoints;

    [Header("Agro Data")]
    [Range(0.01f, 10f)]
    [SerializeField]
    private float MaxTimeBetweenShots = 2f;

    [Range(0.01f, 10f)]
    [SerializeField]
    private float MinTimeBetweenShots = 0.2f;

    [Header("In-Game Data")]
    [SerializeField]
    private int Score = 100;

    public Enemy() : base(0.75f, 0.2f, 10f, 100f, 3f)
    {
    }

    public void SetWaveConfiguration(WaveConfiguration waveConfiguration)
    {
        _waveConfiguration = waveConfiguration;
    }

    protected override void Move()
    {
        if (_waypointIndex <= _waypoints.Count - 1)
        {
            var targetPosition = _waypoints[_waypointIndex].transform.position;
            var movementThisFrame = Speed * Time.deltaTime;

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

    protected override void ProcessDeath()
    {
        base.ProcessDeath();

        _gameSession.AddScore(this.Score);
    }

    private void CountDownAndShot()
    {
        _shotCounter -= Time.deltaTime;
        if (_shotCounter <= 0f)
        {
            Shoot(true);
            ResetShotCounter();
        }
    }

    private void ResetShotCounter()
    {
        _shotCounter = Random.Range(MinTimeBetweenShots, MaxTimeBetweenShots);
    }

    #region Events

    private void Start()
    {
        _waypoints = _waveConfiguration?.GetWaypoints() ?? new List<Transform>();
        transform.position = _waypoints[_waypointIndex].transform.position;

        _gameSession = FindObjectOfType<GameSession>();

        ResetShotCounter();
    }

    private void Update()
    {
        CountDownAndShot();

        Move();
    }

    #endregion Events
}