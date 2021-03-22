using Assets.Scripts.Audio;
using Assets.Scripts.Entities.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class LevelFinish : MonoBehaviour
    {
        [SerializeField]
        private int DestinationSceneIndex = -1;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = FindObjectOfType<Player>();
            if (player?.IsAlive ?? true)
            {
                if (player != null)
                {
                    player.CanMove = false;
                    player.IsImmune = true;
                }
                LoadNextLevel();

                AudioManager.Instance.PlaySoundEffect(Names.Sounds.WinLevel);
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

            var destinationSceneIndex = DestinationSceneIndex > 0 ? DestinationSceneIndex : SceneManager.GetActiveScene().buildIndex;
            AnimatedSceneLoader.Instance.LoadAnimatedScene(destinationSceneIndex);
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
}