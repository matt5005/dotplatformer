using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private const int EndGameDelay = 2;

    public void LoadGame()
    {
        SceneManager.LoadScene("Game");
        FindObjectOfType<GameSession>()?.ClearGame();
    }

    public void LoadGameOver()
    {
        StartCoroutine(WaitAndLoad(EndGameDelay, () => {
            SceneManager.LoadScene("GameOver");
        }));
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    #region Coroutines

    private IEnumerator WaitAndLoad(int delayInSeconds, Action sceneLoaderDelegate)
    {
        yield return new WaitForSeconds(delayInSeconds);
        sceneLoaderDelegate();
    }

    #endregion
}