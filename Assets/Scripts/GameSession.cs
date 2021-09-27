using Assets.Scripts.Audio;
using Assets.Scripts.Levels.Serialization;
using Cinemachine;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using Unity.RemoteConfig;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace Assets.Scripts
{
    public class GameSession : MonoBehaviour
    {
        public const float ShakeAmplitude = 3f;
        public const float ShakeFrequency = 0.75f;

        public Chunk _entryChunk;

        public Chunk _exitChunk;

        public Chunk _middleChunk;

        [SerializeField]
        public TimeSpan GameMinTimeSetOnDeath;

        [FormerlySerializedAs("GameSpeed")]
        [Range(0.01f, 3f)]
        [SerializeField]
        public float gameSpeed = 1f;

        [SerializeField]
        public TimeSpan GameTimePerRound;

        private Tile _backgroundTile;
        private Tile _foregroundBackgroundTile;
        private int _gameSessionLevelsCompleted = 0;
        private int _playerScore;
        private TextMeshProUGUI _textLives;
        private TextMeshProUGUI _textScore;
        private TimeSpan _timeRemaining;
        private bool _timerStarted = false;
        private int _totalLevelsCompleted;

        [FormerlySerializedAs("PlayerLifes")]
        [Header("Player")]
        [Range(1, 6)]
        [SerializeField]
        private int PlayerLifes = 3;

        public TimeSpan GameTimeRemaining => _timeRemaining;
        public bool IsChunksAndTilesDataSaved => _entryChunk != null && _middleChunk != null && _exitChunk != null && _backgroundTile != null && _foregroundBackgroundTile != null;
        public bool LoadNextLevel { get; set; } = true;
        public DateTime SessionCreatedTime { get; } = DateTime.Now;

        private TextMeshProUGUI TextLives
        {
            get
            {
                if (_textLives == null)
                {
                    _textLives = FindObjectsOfType<TextMeshProUGUI>().FirstOrDefault(t => t.CompareTag("Lives"));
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
                    _textScore = FindObjectsOfType<TextMeshProUGUI>().FirstOrDefault(t => t.CompareTag("Score"));
                }
                return _textScore;
            }
        }

        public static IEnumerator ScreenShake(float amplitudeGain, float frequencyGain, float durationInSeconds)
        {
            float amplitude = 0f, frequency = 0f;
            CinemachineBasicMultiChannelPerlin noise = null;
            var vcam = FindObjectOfType<CinemachineVirtualCamera>();
            if (vcam != null)
            {
                noise = vcam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
                if (noise != null)
                {
                    amplitude = noise.m_AmplitudeGain;
                    frequency = noise.m_FrequencyGain;

                    noise.m_AmplitudeGain = amplitudeGain;
                    noise.m_FrequencyGain = frequencyGain;
                }
            }

            yield return new WaitForSecondsRealtime(durationInSeconds);

            if (vcam != null && noise != null)
            {
                noise.m_AmplitudeGain = amplitude;
                noise.m_FrequencyGain = frequency;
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

        public void ClearScore()
        {
            _playerScore = 0;
            Debug.Log($"Score cleared");
            if (TextScore != null)
            {
                TextScore.text = _playerScore.ToString();
            }
        }

        public void GainLife(int lifesGained = 1)
        {
            PlayerLifes += lifesGained;
            Debug.Log($"Player life(s) gained ({lifesGained}), total lifes: {PlayerLifes}");
            if (TextLives != null)
            {
                TextLives.text = PlayerLifes.ToString();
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
            _timeRemaining = _timeRemaining < GameMinTimeSetOnDeath ? GameMinTimeSetOnDeath : _timeRemaining;
        }

        public void GameTimerReset()
        {
            _timeRemaining = GameTimePerRound;
        }

        public void GameTimerStart()
        {
            _timerStarted = true;
        }

        public void GameTimerStop()
        {
            _timerStarted = false;
        }

        public int GetLevelsCompleted() => _gameSessionLevelsCompleted;

        public int GetLifes()
        {
            return PlayerLifes;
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
            var settings = FindObjectOfType<GameSettings>();
            if (settings?.StoredData == null)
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

            if (PlayerLifes > 1)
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
                TextLives.text = PlayerLifes.ToString();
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
            PlayerLifes = lifesCount;
            Debug.Log($"Player lifes set to {lifesCount}");
            if (TextLives != null)
            {
                TextLives.text = PlayerLifes.ToString();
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

        private void Awake()
        {
            Input.backButtonLeavesApp = true;

            var gameSessions = FindObjectsOfType<GameSession>();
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
                TextLives.text = PlayerLifes.ToString();
            }
            if (TextScore != null)
            {
                TextScore.text = _playerScore.ToString();
            }

            var settings = FindObjectOfType<GameSettings>();
            if (settings?.StoredData != null)
            {
                _totalLevelsCompleted = settings.StoredData.TotalLevelsCompleted;
            }

            _timeRemaining = GameTimePerRound;

            ConfigManager.FetchCompleted += ConfigManagerFetchCompleted;
            ConfigManager.FetchConfigs(
                new RemoteConfigs.Attributes.User(),
                new RemoteConfigs.Attributes.Application());
        }

        private void ConfigManagerFetchCompleted(ConfigResponse obj)
        {
            var gameTimePerRound = ConfigManager.appConfig.GetInt("GameTimePerRoundInSeconds");
            GameTimePerRound = TimeSpan.FromSeconds(gameTimePerRound);

            var gameMinTimeSetOnDeath = ConfigManager.appConfig.GetInt("GameMinTimeSetOnDeathInSeconds");
            GameMinTimeSetOnDeath = TimeSpan.FromSeconds(gameMinTimeSetOnDeath);
        }

        private void LoseMenu()
        {
            AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.Lose);
        }

        private void PlayerLoseLife()
        {
            PlayerLifes--;
            var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            AnimatedSceneLoader.Instance.LoadAnimatedScene(currentSceneIndex);
            GameTimerStop();
            GameTimerOnDeathReset();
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
    }
}