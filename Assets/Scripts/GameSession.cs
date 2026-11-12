using System;
using System.Collections;
using System.Linq;
using Audio;

using Level_Design.Levels;
using Level_Design.Levels.Serialization;
using RemoteConfigs;
using TMPro;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

public class GameSession : MonoBehaviour
{
    public const float ShakeAmplitude = 2f;
    public const float ShakeFrequency = 0.55f;
    private const int DefaultGameTimePerRoundSeconds = 40;
    private const int DefaultGameMinTimeSetOnDeathSeconds = 25;

    [FormerlySerializedAs("GameSpeed")]
    [Range(0.01f, 3f)]
    [SerializeField]
    public float gameSpeed = 1f;

    [FormerlySerializedAs("PlayerLifes")]
    [Header("Player")]
    [Range(1, 6)]
    [SerializeField]
    private int playerLifes = 3;

    private Tile _backgroundTile;

    private Chunk _entryChunk;
    private Chunk _exitChunk;
    private Tile _foregroundBackgroundTile;

    private TimeSpan _gameMinTimeSetOnDeath;

    private int _gameSessionLevelsCompleted;
    private Chunk _middleChunk;
    private int _playerScore;
    private DeathCause _lastDeathCause;
    private TextMeshProUGUI _textLives;
    private TextMeshProUGUI _textScore;
    private TimeSpan _timeRemaining;
    private bool _timerStarted;
    private int _totalLevelsCompleted;
    private int _consecutiveDeaths;
    private int _remoteGameTimeOverrideSeconds;
    private int _remoteDeathResetOverrideSeconds;
    private int _generationSeed;
    private int _currentLevelSeed;
    private bool _currentLevelSeedInitialized;
    private Vector3 _lastCheckpointPosition;
    private bool _hasCheckpoint;
    private readonly GameplayAttemptRecorder _attemptRecorder = new();
    private readonly DifficultyDirector _difficultyDirector = new();

    private TimeSpan _gameTimePerRound;

    public TimeSpan GameTimePerRound => _gameTimePerRound;

    public TimeSpan GameTimeRemaining => _timeRemaining;
    public GameplayDifficultyProfile CurrentDifficultyProfile { get; private set; }
    public DeathCause LastDeathCause => _lastDeathCause;
    public int CurrentLevelSeed => _currentLevelSeed;
    public bool HasCheckpoint => _hasCheckpoint;
    public int ConsecutiveDeaths => _consecutiveDeaths;
    public bool IsRetryAssistanceActive => _consecutiveDeaths >= 2 && GetDifficultyProfile().TutorialPromptsEnabled;
    public bool IsChunksAndTilesDataSaved => _entryChunk != null && _middleChunk != null && _exitChunk != null && _backgroundTile != null && _foregroundBackgroundTile != null;
    public bool LoadNextLevel { get; set; } = true;
    public DateTime SessionCreatedTime { get; } = DateTime.Now;

    private TextMeshProUGUI TextLives
    {
        get
        {
            if (_textLives == null)
            {
                _textLives = FindObjectsByType<TextMeshProUGUI>().FirstOrDefault(t => t.CompareTag("Lives"));
            }
            return _textLives;
        }
    }

    private TextMeshProUGUI TextScore
    {
        get
        {
            if (_textScore == null)
            {
                _textScore = FindObjectsByType<TextMeshProUGUI>().FirstOrDefault(t => t.CompareTag("Score"));
            }
            return _textScore;
        }
    }

    private void Awake()
    {
        Input.backButtonLeavesApp = true;

        // TimeSpan is not serialized by Unity. Initialize a valid timer before the
        // asynchronous Remote Config request so a missing/offline config can never
        // start a round with a zero-second countdown.
        RefreshDifficultyProfile();
        ApplyDefaultTimerConfiguration();

        var gameSessions = FindObjectsByType<GameSession>();
        if (gameSessions.Length > 1)
        {
            var minDate = gameSessions.Min(x => x.SessionCreatedTime);
            foreach (var session in gameSessions)
            {
                if (session.SessionCreatedTime != minDate)
                {
                    Destroy(gameObject);
                }
            }

            if (SessionCreatedTime != minDate)
            {
                return;
            }
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }

        if (TextLives != null)
        {
            TextLives.text = playerLifes.ToString();
        }
        if (TextScore != null)
        {
            TextScore.text = _playerScore.ToString();
        }

        var settings = FindAnyObjectByType<GameSettings>();
        var storedData = settings?.GetStoredData();
        if (storedData != null)
        {
            _totalLevelsCompleted = Mathf.Max(0, storedData.TotalLevelsCompleted);
            _generationSeed = storedData.GenerationSeed;
            if (_generationSeed == 0)
            {
                _generationSeed = CreateGenerationSeed();
                storedData.GenerationSeed = _generationSeed;
                settings.StoreUserData();
            }
            RefreshDifficultyProfile();
            ApplyDefaultTimerConfiguration();
        }
        else
        {
            _generationSeed = CreateGenerationSeed();
        }

        RemoteConfigService.Instance.FetchCompleted += ConfigManagerFetchCompleted;
        RemoteConfigService.Instance.FetchConfigs(
            new Attributes.User(),
            new Attributes.Application());
    }

    private void Update()
    {
        Time.timeScale = gameSpeed;

        if (_timerStarted)
        {
            var timeRemaining = _timeRemaining.TotalMilliseconds - Time.deltaTime * 1000;
            _timeRemaining = TimeSpan.FromMilliseconds(timeRemaining);
        }
    }

    public static IEnumerator ScreenShake(float amplitudeGain, float frequencyGain, float durationInSeconds)
    {
        float amplitude = 0f, frequency = 0f;
        Unity.Cinemachine.CinemachineBasicMultiChannelPerlin noise = null;
        var vcam = FindAnyObjectByType<Unity.Cinemachine.CinemachineVirtualCameraBase>();
        if (vcam != null)
        {
            noise = vcam.GetCinemachineComponent(Unity.Cinemachine.CinemachineCore.Stage.Noise) as Unity.Cinemachine.CinemachineBasicMultiChannelPerlin;
            if (noise != null)
            {
                amplitude = noise.AmplitudeGain;
                frequency = noise.FrequencyGain;

                noise.AmplitudeGain = amplitudeGain;
                noise.FrequencyGain = frequencyGain;
            }
        }

        yield return new WaitForSecondsRealtime(durationInSeconds);

        if (vcam != null && noise != null)
        {
            noise.AmplitudeGain = amplitude;
            noise.FrequencyGain = frequency;
        }
    }

    public void ClearSavedChunksAndTiles()
    {
        _entryChunk = null;
        _middleChunk = null;
        _exitChunk = null;
        _backgroundTile = null;
        _foregroundBackgroundTile = null;
    }

    public void RegisterCheckpoint(Vector3 position)
    {
        _lastCheckpointPosition = position;
        _hasCheckpoint = true;
        Debug.Log($"Checkpoint activated at {_lastCheckpointPosition}");
    }

    public void ClearCheckpoint()
    {
        _lastCheckpointPosition = Vector3.zero;
        _hasCheckpoint = false;
    }

    public bool TryGetLastCheckpoint(out Vector3 position)
    {
        position = _lastCheckpointPosition;
        return _hasCheckpoint;
    }

    public void ClearScore()
    {
        _playerScore = 0;
        Debug.Log("Score cleared");
        if (TextScore != null)
        {
            TextScore.text = _playerScore.ToString();
        }
    }

    public void RecordDeathCause(DeathCause cause)
    {
        _lastDeathCause = cause;
        Debug.Log($"Death cause recorded: {cause}");
    }

    public int PrepareLevelSeed()
    {
        if (!_currentLevelSeedInitialized || LoadNextLevel)
        {
            _currentLevelSeed = MixSeed(_generationSeed, GetTotalLevelsCompleted());
            _currentLevelSeedInitialized = true;
        }

        return _currentLevelSeed;
    }

    public void BeginLevelAttempt(Chunk entry, Chunk middle, Chunk exit)
    {
        var chunks = new[] { entry, middle, exit };
        _attemptRecorder.StartAttempt(
            GetDifficultyProfile().Id,
            GetTotalLevelsCompleted(),
            CurrentLevelSeed,
            entry?.Id ?? -1,
            middle?.Id ?? -1,
            exit?.Id ?? -1,
            (float)GameTimeRemaining.TotalSeconds,
            CountEnemies(chunks),
            CountTiles(chunks, TileType.Spikes),
            CountTiles(chunks, TileType.Heart));
        Debug.Log($"Gameplay attempt started: run={_attemptRecorder.RunId}, seed={CurrentLevelSeed}, chunks={entry?.Id}/{middle?.Id}/{exit?.Id}");
    }

    public void RecordAttemptDeath(Vector3 position)
    {
        _consecutiveDeaths++;
        _attemptRecorder.RecordDeath(
            _lastDeathCause == DeathCause.None ? DeathCause.Unknown : _lastDeathCause,
            position,
            (float)GameTimeRemaining.TotalSeconds);
    }

    public void RecordAttemptCompletion()
    {
        var completionTime = Mathf.Max(0f, (float)(GameTimePerRound - GameTimeRemaining).TotalSeconds);
        _attemptRecorder.RecordCompletion(completionTime);
        _consecutiveDeaths = 0;
    }

    public string GetLastDeathCauseMessage()
    {
        switch (_lastDeathCause)
        {
            case DeathCause.Hazard:
                return "You hit a hazard. Jump earlier and use the extra time pickups.";
            case DeathCause.Enemy:
                return "An enemy caught you. Keep moving, jump over it, or attack when ready.";
            case DeathCause.Timeout:
                return "The timer ran out. Take the safer route and collect blue time pickups.";
            case DeathCause.Fall:
                return "You fell. Watch the next platform gap and use your jump buffer.";
            default:
                return "Try again—the next run will use the same forgiving controls.";
        }
    }

    public void GainLife(int lifesGained = 1)
    {
        playerLifes += lifesGained;
        Debug.Log($"Player life(s) gained ({lifesGained}), total lifes: {playerLifes}");
        if (TextLives != null)
        {
            TextLives.text = playerLifes.ToString();
        }
    }

    public void GainScore(int score)
    {
        _playerScore += score;
        Debug.Log($"Score gained ({score}), total score: {_playerScore}");
        if (TextScore != null)
        {
            TextScore.text = _playerScore.ToString();
        }
    }

    public bool GameTimerIsActive() => _timerStarted;

    public void GameTimerOnDeathReset()
    {
        _timeRemaining = _timeRemaining < _gameMinTimeSetOnDeath ? _gameMinTimeSetOnDeath : _timeRemaining;
    }

    public void GameTimerReset()
    {
        _timeRemaining = GameTimePerRound;
    }

    public void GameTimerStart()
    {
        _timerStarted = true;
    }

    public void AddTime(int seconds)
    {
        if (seconds <= 0)
        {
            return;
        }

        _timeRemaining += TimeSpan.FromSeconds(seconds);
        Debug.Log($"Time gained ({seconds}s), remaining: {_timeRemaining.TotalSeconds:0}s");
    }

    public TimeSpan GetRoundDuration() => GameTimePerRound;

    public TimeSpan GetMinimumDeathResetTime() => _gameMinTimeSetOnDeath;

    public void GameTimerStop()
    {
        _timerStarted = false;
    }

    public int GetLevelsCompleted() => _gameSessionLevelsCompleted;

    public int GetTotalLevelsCompleted() => _totalLevelsCompleted + _gameSessionLevelsCompleted;

    public int GetLifes()
    {
        return playerLifes;
    }

    public Tile GetSavedBackgroundTile()
    {
        return _backgroundTile;
    }

    public (Chunk, Chunk, Chunk) GetSavedChunks()
    {
        return (_entryChunk, _middleChunk, _exitChunk);
    }

    public Tile GetSavedForegroundBackgroundTile()
    {
        return _foregroundBackgroundTile;
    }

    public int GetScore()
    {
        return _playerScore;
    }

    public void LevelCompletedCountIncrease()
    {
        _gameSessionLevelsCompleted++;
        RefreshDifficultyProfile();
        ApplyDefaultTimerConfiguration();
        var settings = FindAnyObjectByType<GameSettings>();
        if (settings == null || settings.StoredData == null)
        {
            return;
        }

        settings.StoredData.TotalLevelsCompleted = _totalLevelsCompleted + _gameSessionLevelsCompleted;
        settings.StoreUserData();
    }

    public void MarkToLoadNewLevel()
    {
        LoadNextLevel = true;
    }

    public IEnumerator ProcessPlayerInjury(float delay)
    {
        StartCoroutine(ScreenShake(ShakeAmplitude, ShakeFrequency, 1));

        yield return new WaitForSecondsRealtime(delay);

        var player = FindAnyObjectByType<Entities.Player.Player>();
        RecordAttemptDeath(player != null ? player.transform.position : Vector3.zero);

        if (playerLifes > 1)
        {
            PlayerLoseLife();
        }
        else
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.EnemyHitMusic);
            PlayerLoseLife();
            LoseMenu();
        }

        if (TextLives != null)
        {
            TextLives.text = playerLifes.ToString();
        }
    }

    public void SaveBackgroundTile(Tile tile)
    {
        _backgroundTile = tile;
    }

    public void SaveChunks(Chunk entryChunk, Chunk middleChunk, Chunk exitChunk)
    {
        _entryChunk = entryChunk;
        _middleChunk = middleChunk;
        _exitChunk = exitChunk;
    }

    public void SaveForegroundBackgroundTile(Tile tile)
    {
        _foregroundBackgroundTile = tile;
    }

    public void SetLifes(int lifesCount = 1)
    {
        playerLifes = lifesCount;
        Debug.Log($"Player lifes set to {lifesCount}");
        if (TextLives != null)
        {
            TextLives.text = playerLifes.ToString();
        }
    }

    public void SpendScore(int score)
    {
        _playerScore -= score;
        Debug.Log($"Score spent ({score}), total score: {_playerScore}");
        if (TextScore != null)
        {
            TextScore.text = _playerScore.ToString();
        }
    }

    private void ConfigManagerFetchCompleted(ConfigResponse obj)
    {
        _remoteGameTimeOverrideSeconds = RemoteConfigService.Instance.appConfig.GetInt(
            "GameTimePerRoundInSeconds", 0);
        _remoteDeathResetOverrideSeconds = RemoteConfigService.Instance.appConfig.GetInt(
            "GameMinTimeSetOnDeathInSeconds", 0);
        ApplyDefaultTimerConfiguration();
        _timeRemaining = GameTimePerRound;
    }

    private void ApplyDefaultTimerConfiguration()
    {
        var profile = GetDifficultyProfile();
        var profileRoundTime = profile.RoundTimeSeconds > 0 ?
            profile.RoundTimeSeconds : DefaultGameTimePerRoundSeconds;
        var profileDeathResetTime = profile.MinimumTimeAfterDeathSeconds > 0 ?
            profile.MinimumTimeAfterDeathSeconds : DefaultGameMinTimeSetOnDeathSeconds;
        _gameTimePerRound = TimeSpan.FromSeconds(Math.Max(profileRoundTime, _remoteGameTimeOverrideSeconds));
        _gameMinTimeSetOnDeath = TimeSpan.FromSeconds(Math.Max(profileDeathResetTime, _remoteDeathResetOverrideSeconds));
        _timeRemaining = GameTimePerRound;
    }

    public GameplayDifficultyProfile GetDifficultyProfile()
    {
        if (CurrentDifficultyProfile == null)
        {
            RefreshDifficultyProfile();
        }

        return CurrentDifficultyProfile;
    }

    private void RefreshDifficultyProfile()
    {
        CurrentDifficultyProfile = _difficultyDirector.ResolveProfile(GetTotalLevelsCompleted());
        Debug.Log($"Gameplay profile selected: {CurrentDifficultyProfile.Id} (total completed levels: {GetTotalLevelsCompleted()}, session: {_gameSessionLevelsCompleted})");
    }

    private static int CountEnemies(Chunk[] chunks)
    {
        return chunks.Where(chunk => chunk?.Enemies != null).Sum(chunk => chunk.Enemies.Count);
    }

    private static int CountTiles(Chunk[] chunks, TileType tileType)
    {
        return chunks.Where(chunk => chunk?.Tiles != null)
            .Sum(chunk => chunk.Tiles.Count(tile => tile == tileType));
    }

    private static int CreateGenerationSeed()
    {
        unchecked
        {
            var ticks = DateTime.UtcNow.Ticks;
            return (int)(ticks ^ (ticks >> 32)) | 1;
        }
    }

    private static int MixSeed(int baseSeed, int completedLevels)
    {
        unchecked
        {
            var seed = baseSeed ^ (completedLevels + unchecked((int)0x9E3779B9));
            seed ^= seed >> 16;
            seed *= unchecked((int)0x85EBCA6B);
            seed ^= seed >> 13;
            seed *= unchecked((int)0xC2B2AE35);
            seed ^= seed >> 16;
            return seed == 0 ? 1 : seed;
        }
    }

    private void LoseMenu()
    {
        AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.Lose);
    }

    private void PlayerLoseLife()
    {
        playerLifes--;
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        AnimatedSceneLoader.Instance.LoadAnimatedScene(currentSceneIndex);
        GameTimerStop();
        GameTimerOnDeathReset();
    }
}
