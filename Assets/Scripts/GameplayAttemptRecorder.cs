using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public sealed class GameplayAttemptRecord
{
    public int attemptId;
    public string runId;
    public string profileId;
    public int completedLevels;
    public int seed;
    public int entryChunkId;
    public int middleChunkId;
    public int exitChunkId;
    public float startingTimerSeconds;
    public int enemyCount;
    public int hazardCount;
    public int heartCount;
    public string deathCause;
    public float deathPositionX;
    public float deathPositionY;
    public float remainingTimeOnDeath;
    public bool completed;
    public float completionTimeSeconds;
}

[Serializable]
internal sealed class GameplayAttemptLog
{
    public List<GameplayAttemptRecord> records = new();
}

/// <summary>
/// Bounded local attempt history for balancing and bug reproduction. File output
/// is opt-in at compile time; normal builds keep only the latest records in memory.
/// </summary>
public sealed class GameplayAttemptRecorder
{
    private const int MaximumRecords = 50;
    private const bool EnableFileOutput = false;

    private readonly List<GameplayAttemptRecord> _records = new();
    private GameplayAttemptRecord _activeAttempt;
    private int _nextAttemptId;

    public string RunId { get; } = Guid.NewGuid().ToString("N");

    public void StartAttempt(
        string profileId,
        int completedLevels,
        int seed,
        int entryChunkId,
        int middleChunkId,
        int exitChunkId,
        float startingTimerSeconds,
        int enemyCount,
        int hazardCount,
        int heartCount)
    {
        _activeAttempt = new GameplayAttemptRecord
        {
            attemptId = _nextAttemptId++,
            runId = RunId,
            profileId = profileId,
            completedLevels = completedLevels,
            seed = seed,
            entryChunkId = entryChunkId,
            middleChunkId = middleChunkId,
            exitChunkId = exitChunkId,
            startingTimerSeconds = startingTimerSeconds,
            enemyCount = enemyCount,
            hazardCount = hazardCount,
            heartCount = heartCount,
            deathCause = DeathCause.None.ToString()
        };
    }

    public void RecordDeath(DeathCause cause, Vector3 position, float remainingTimeSeconds)
    {
        if (_activeAttempt == null)
        {
            return;
        }

        _activeAttempt.deathCause = cause.ToString();
        _activeAttempt.deathPositionX = position.x;
        _activeAttempt.deathPositionY = position.y;
        _activeAttempt.remainingTimeOnDeath = remainingTimeSeconds;
        _activeAttempt.completed = false;
        AddCompletedRecord();
    }

    public void RecordCompletion(float completionTimeSeconds)
    {
        if (_activeAttempt == null)
        {
            return;
        }

        _activeAttempt.completed = true;
        _activeAttempt.deathCause = DeathCause.None.ToString();
        _activeAttempt.completionTimeSeconds = completionTimeSeconds;
        AddCompletedRecord();
    }

    private void AddCompletedRecord()
    {
        _records.Add(_activeAttempt);
        while (_records.Count > MaximumRecords)
        {
            _records.RemoveAt(0);
        }

        SaveIfEnabled();
        _activeAttempt = null;
    }

    private void SaveIfEnabled()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (!EnableFileOutput)
        {
            return;
        }

        var path = Path.Combine(Application.persistentDataPath, "gameplay-attempts.json");
        File.WriteAllText(path, JsonUtility.ToJson(new GameplayAttemptLog { records = _records }, true));
#endif
    }
}
