using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [Range(1, 6)]
    [SerializeField]
    private int PlayerLifes = 3;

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
    }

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
