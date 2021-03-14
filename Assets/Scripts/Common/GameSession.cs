using Assets.Scripts.Common.Levels.Serialization;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace Common
{
    public class GameSession : MonoBehaviour
    {
        [FormerlySerializedAs("GameSpeed")]
        [Range(0.01f, 3f)]
        [SerializeField]
        public float gameSpeed = 1f;

        [FormerlySerializedAs("TextScore")]
        [Header("HUB")]
        [SerializeField]
        private TextMeshProUGUI textScore;

        [FormerlySerializedAs("TextLives")]
        [SerializeField]
        private TextMeshProUGUI textLives;

        [SerializeField]
        private GameObject HUD;

        [FormerlySerializedAs("PlayerLifes")]
        [Header("Player")]
        [Range(1, 6)]
        [SerializeField]
        private int PlayerLifes = 3;

        private int _playerScore;
        private int _gamesPlayed;

        public Chunk _entryChunk;
        public Chunk _middleChunk;
        public Chunk _exitChunk;

        private Tile _backgroundTile;
        private TouchControls _touchControls;

        private TouchControls TouchControls
        {
            get
            {
                if (_touchControls == null)
                {
                    _touchControls = FindObjectOfType<TouchControls>();
                }
                return _touchControls;
            }

            set
            {
                _touchControls = value;
            }
        }

        private DateTime SessionCreatedTime { get; } = DateTime.Now;

        public IEnumerator ProcessPlayerInjury(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (PlayerLifes > 1)
            {
                PlayerLoseLife();
            }
            else
            {
                PlayerLoseLife();
                LoseMenu();
            }

            textLives.text = PlayerLifes.ToString();
        }

        public void ShowHUD()
        {
            HUD.SetActive(true);
            TouchControls.gameObject.SetActive(true);
        }

        public void HideHUD()
        {
            HUD.SetActive(false);
            TouchControls.gameObject.SetActive(false);
        }

        public void GamePlayedIncrement()
        {
            _gamesPlayed++;
        }

        public int GetGamesPlayed() => _gamesPlayed;

        public void GainScore(int score)
        {
            _playerScore += score;
            Debug.Log($"Score gained ({score}), total score: {_playerScore}");
            textScore.text = _playerScore.ToString();
        }

        public void SpendScore(int score)
        {
            _playerScore -= score;
            Debug.Log($"Score spent ({score}), total score: {_playerScore}");
            textScore.text = _playerScore.ToString();
        }

        public void ClearScore()
        {
            _playerScore = 0;
            Debug.Log($"Score cleared");
            textScore.text = _playerScore.ToString();
        }

        public int GetScore()
        {
            return _playerScore;
        }

        public void GainLife(int lifesGained = 1)
        {
            PlayerLifes += lifesGained;
            Debug.Log($"Player life(s) gained ({lifesGained}), total lifes: {PlayerLifes}");
            textLives.text = PlayerLifes.ToString();
        }

        public bool IsChunksAndTilesDataSaved => (_entryChunk != null && _middleChunk != null && _exitChunk != null && _backgroundTile != null);

        public void SaveChunks(Chunk entryChunk, Chunk middleChunk, Chunk exitChunk)
        {
            _entryChunk = entryChunk;
            _middleChunk = middleChunk;
            _exitChunk = exitChunk;
        }

        public void SaveBackgroundTile(Tile tile)
        {
            _backgroundTile = tile;
        }

        public (Chunk, Chunk, Chunk) GetSavedChunks()
        {
            return (_entryChunk, _middleChunk, _exitChunk);
        }

        public Tile GetSavedBackgroundTile()
        {
            return _backgroundTile;
        }

        public void ClearSavedChunksAndTiles()
        {
            _entryChunk = null;
            _middleChunk = null;
            _exitChunk = null;
            _backgroundTile = null;
        }

        private void LoseMenu()
        {
            Array.Find(gameObject.GetComponents<Canvas>(), x => x.CompareTag("HUD"))?.gameObject.SetActive(false);
            AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.Lose);
            var gameSession = FindObjectOfType<GameSession>();
            gameSession?.HideHUD();
        }

        private void PlayerLoseLife()
        {
            PlayerLifes--;
            var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            AnimatedSceneLoader.Instance.LoadAnimatedScene(currentSceneIndex);
        }

        private void Awake()
        {
            var gameSessions = FindObjectsOfType<GameSession>();
            if (gameSessions.Length > 1)
            {
                var minDate = gameSessions.Min(x => x.SessionCreatedTime);
                foreach (var settings in gameSessions)
                {
                    if (settings.SessionCreatedTime != minDate)
                    {
                        Destroy(gameObject);
                    }
                }
            }
            else
            {
                DontDestroyOnLoad(gameObject);
            }

            textLives.text = PlayerLifes.ToString();
            textScore.text = _playerScore.ToString();

            TouchControls = FindObjectOfType<TouchControls>();
        }

        private void Update()
        {
            Time.timeScale = gameSpeed;

            var gameSession = FindObjectOfType<GameSession>();
            textLives.gameObject.SetActive(gameSession.PlayerLifes != 0);
        }
    }
}