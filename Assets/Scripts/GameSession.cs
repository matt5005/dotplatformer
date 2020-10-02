using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSession : MonoBehaviour
{
    [SerializeField]
    private Text TextScore = null;

    [SerializeField]
    private Text TextLives = null;

    [Range(1, 6)]
    [SerializeField]
    private int PlayerLifes = 3;

    private int _playerScore = 0;

    #region Public

    public IEnumerator ProcessPlayerInjury(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (PlayerLifes > 1)
        {
            LoseLife();
        }
        else
        {
            ResetGameSession();
        }

        TextLives.text = PlayerLifes.ToString();
    }

    public void GainScore(int score)
    {
        _playerScore += score;
        TextScore.text = _playerScore.ToString();
    }

    #endregion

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

    private void ResetGameSession()
    {
        SceneManager.LoadScene(0);
        Destroy(gameObject);
    }

    private void LoseLife()
    {
        PlayerLifes--;
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
}
