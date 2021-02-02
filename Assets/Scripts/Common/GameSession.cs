using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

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
        private TextMeshProUGUI textScore = null;

        [FormerlySerializedAs("TextLives")] [SerializeField]
        private TextMeshProUGUI textLives = null;

        [FormerlySerializedAs("PlayerLifes")]
        [Header("Player")]
        [Range(1, 6)]
        [SerializeField]
        private int playerLifes = 3;

        private int _playerScore = 0;

        public IEnumerator ProcessPlayerInjury(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (playerLifes > 1)
            {
                PlayerLoseLife();
            }
            else
            {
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

        private void LoseMenu()
        {
            SceneManager.LoadScene(SceneIndexes.Lose);
            Destroy(gameObject);
        }

        private void PlayerLoseLife()
        {
            playerLifes--;
            var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }

        private void Awake()
        {
            var gameSessionsCount = FindObjectsOfType<GameSession>().Length;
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
