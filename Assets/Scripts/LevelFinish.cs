using Common;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        LoadNextLevel();
    }

    private static void LoadNextLevel()
    {
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        var nextSceneIndex = currentSceneIndex + 1;

        var gameSession = FindObjectOfType<GameSettings>();
        if (gameSession != null)
        {
            gameSession.restartToSceneIndex = nextSceneIndex;
        }

        SceneManager.LoadScene(nextSceneIndex);
    }
}