using Common;
using Entities.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = FindObjectOfType<Player>();
        if (player?.IsAlive ?? true)
        {
            if (player != null)
            {
                player.CanMove = false;
            }
            LoadNextLevel();

            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.WinLevel);
        }
    }

    private void Start()
    {
        AssignSceneRestartPoint();
    }

    private void LoadNextLevel()
    {
        var gameSession = FindObjectOfType<GameSession>();
        gameSession.ClearSavedChunksAndTiles();

        foreach (var scenePersist in FindObjectsOfType<ScenePersist>())
        {
            foreach (Transform child in scenePersist.transform)
            {
                Destroy(child.gameObject);
            }
        }

        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        AnimatedSceneLoader.Instance.LoadAnimatedScene(currentSceneIndex);
    }

    private void AssignSceneRestartPoint()
    {
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        var gameSettings = FindObjectOfType<GameSettings>();
        if (gameSettings != null)
        {
            gameSettings.restartToSceneIndex = currentSceneIndex;
        }
    }
}