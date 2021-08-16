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
        private const float ShakeAmplitude = 3f;
        private const float ShakeFrequency = 0.75f;

        public Chunk _entryChunk;

        public Chunk _exitChunk;

        public Chunk _middleChunk;

        public bool LoadNextLevel { get; set; } = true;

        [FormerlySerializedAs("GameSpeed")]
        [Range(0.01f, 3f)]
        [SerializeField]
        public float gameSpeed = 1f;

        private Tile _backgroundTile;

        private Tile _foregroundBackgroundTile;

        private int _gameSessionLevelsCompleted = 0;
        private int _totalLevelsCompleted;

        private int _playerScore;

        private TextMeshProUGUI _textLives;

        private TextMeshProUGUI _textScore;

        [FormerlySerializedAs("PlayerLifes")]
        [Header("Player")]
        [Range(1, 6)]
        [SerializeField]
        private int PlayerLifes = 3;

        public bool IsChunksAndTilesDataSaved => _entryChunk != null && _middleChunk != null && _exitChunk != null && _backgroundTile != null && _foregroundBackgroundTile != null;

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

        public void ClearSavedChunksAndTiles()
        {
            _entryChunk = null;
            _middleChunk = null;
            _exitChunk = null;
            _backgroundTile = null;
            _foregroundBackgroundTile = null;
        }

        public void MarkToLoadNewLevel()
        {
            LoadNextLevel = true;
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

        public void SetLifes(int lifesCount = 1)
        {
            PlayerLifes = lifesCount;
            Debug.Log($"Player lifes set to {lifesCount}");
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

        public int GetLevelsCompleted() => _gameSessionLevelsCompleted;

        public Tile GetSavedBackgroundTile()
        {
            return _backgroundTile;
        }

        public Tile GetSavedForegroundBackgroundTile()
        {
            return _foregroundBackgroundTile;
        }

        public (Chunk, Chunk, Chunk) GetSavedChunks()
        {
            return (_entryChunk, _middleChunk, _exitChunk);
        }

        public int GetScore()
        {
            return _playerScore;
        }

        public int GetLifes()
        {
            return PlayerLifes;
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

        public void SaveBackgroundTile(Tile tile)
        {
            _backgroundTile = tile;
        }

        public void SaveForegroundBackgroundTile(Tile tile)
        {
            _foregroundBackgroundTile = tile;
        }

        public void SaveChunks(Chunk entryChunk, Chunk middleChunk, Chunk exitChunk)
        {
            _entryChunk = entryChunk;
            _middleChunk = middleChunk;
            _exitChunk = exitChunk;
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
        }

        private void Update()
        {
            Time.timeScale = gameSpeed;
        }
    }
}