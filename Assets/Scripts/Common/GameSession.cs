using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [Range(0.01f, 3f)]
    [SerializeField]
    public float GameSpeed = 1f;

    [Header("HUB")]
    [SerializeField]
    private TextMeshProUGUI TextScore = null;

    [SerializeField]
    private TextMeshProUGUI TextLives = null;

    [Header("Player")]
    [Range(1, 6)]
    [SerializeField]
    private int PlayerLifes = 3;

    private int _playerScore = 0;

    public IEnumerator ProcessPlayerInjury(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (PlayerLifes > 1)
        {
            PlayerLoseLife();
        }
        else
        {
            LoseMenu();
        }

        TextLives.text = PlayerLifes.ToString();
    }

    public void GainScore(int score)
    {
        _playerScore += score;
        Debug.Log($"Score gained ({score}), total score: {_playerScore}");
        TextScore.text = _playerScore.ToString();
    }

    public void GainLife(int lifesGained = 1)
    {
        PlayerLifes += lifesGained;
        Debug.Log($"Player life(s) gained ({lifesGained}), total lifes: {PlayerLifes}");
        TextLives.text = PlayerLifes.ToString();
    }

    private void LoseMenu()
    {
        SceneManager.LoadScene(SceneIndexes.Lose);
        Destroy(gameObject);
    }

    private void PlayerLoseLife()
    {
        PlayerLifes--;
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

        TextLives.text = PlayerLifes.ToString();
        TextScore.text = _playerScore.ToString();
    }

    private void Update()
    {
        Time.timeScale = GameSpeed;
    }
}
