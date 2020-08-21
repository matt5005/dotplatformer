using Assets.Scripts;
using UnityEngine;

public class Enemy : GameEntity
{
    private float _shotCounter;

    [Header("Agro Data")]
    [Range(0.01f, 10f)]
    [SerializeField]
    private float MaxTimeBetweenShots = 2f;

    [Range(0.01f, 10f)]
    [SerializeField]
    private float MinTimeBetweenShots = 0.2f;

    public Enemy() : base(0.75f, 0.2f, 10f, 120f, 15f)
    {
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
        ResetShotCounter();
    }

    private void Update()
    {
        CountDownAndShot();
    }

    #endregion Events
}