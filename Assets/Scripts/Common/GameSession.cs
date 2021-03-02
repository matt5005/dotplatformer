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

        [FormerlySerializedAs("TextLives")] [SerializeField]
        private TextMeshProUGUI textLives;

        [FormerlySerializedAs("PlayerLifes")]
        [Header("Player")]
        [Range(1, 6)]
        [SerializeField]
        private int playerLifes = 3;

        private int _playerScore;

        private Chunk _entryChunk;
        private Chunk _middleChunk;
        private Chunk _exitChunk;
        private Tile _backgroundTile;

        private DateTime SessionCreatedTime { get; } = DateTime.Now;

        public IEnumerator ProcessPlayerInjury(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (playerLifes > 1)
            {
                PlayerLoseLife();
            }
            else
            {
                PlayerLoseLife(false);
                LoseMenu();
            }

            textLives.text = playerLifes.ToString();
        }

        public void GainScore(int score)
        {
            _playerScore += score;
            Debug.Log($"Score gained ({score}), total score: {_playerScore}");
            textScore.text = _playerScore.ToString();
        }

        public void GainLife(int lifesGained = 1)
        {
            playerLifes += lifesGained;
            Debug.Log($"Player life(s) gained ({lifesGained}), total lifes: {playerLifes}");
            textLives.text = playerLifes.ToString();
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

        private void ClearSavedChunksAndTiles()
        {
            _entryChunk = null;
            _middleChunk = null;
            _exitChunk = null;
            _backgroundTile = null;
        }

        private static void LoseMenu()
        {
            SceneManager.LoadScene(SceneIndexes.Lose);
        }

        private void PlayerLoseLife(bool processSceneReloading = true)
        {
            playerLifes--;
            var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }

        private void Awake()
        {
            var gameSessionsCount = FindObjectsOfType<GameSession>()?.Length ?? 0;
            if (gameSessionsCount > 1)
            {
                Destroy(gameObject);
            }
            else
            {
                DontDestroyOnLoad(gameObject);
            }

            textLives.text = playerLifes.ToString();
            textScore.text = _playerScore.ToString();
        }

        private void Update()
        {
            Time.timeScale = gameSpeed;
        }
    }
}