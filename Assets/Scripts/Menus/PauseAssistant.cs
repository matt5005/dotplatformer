using Audio;
using UnityEngine;

using UnityEngine.InputSystem;

namespace Menus
{
    public class PauseAssistant : MonoBehaviour
    {
        private const float PauseGameSpeedValue = 0f;

        private GameSession _gameSession;
        private float _gameSpeed;

        [SerializeField]
        private Menu menu;

        [SerializeField]
        private GameObject pausePanel;

        public void GoToMainMenu()
        {
            _gameSession.gameSpeed = _gameSpeed;
            menu.MainMenu();
        }

        public void PauseGame()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UIButton);

            _gameSession.gameSpeed = PauseGameSpeedValue;
            _gameSession.GameTimerStop();
            pausePanel.SetActive(true);
        }

        public void UnPauseGame()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UIButton);

            _gameSession.gameSpeed = _gameSpeed;
            _gameSession.GameTimerStart();
            pausePanel.SetActive(false);
        }

        private void PauseUnpauseOnOneKey()
        {
            if (pausePanel.activeInHierarchy)
            {
                UnPauseGame();
                return;
            }
            PauseGame();
        }

        private void Start()
        {
            _gameSession = FindAnyObjectByType<GameSession>();
            _gameSpeed = _gameSession.gameSpeed;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null &&
                (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame))
            {
                PauseUnpauseOnOneKey();
            }
        }
    }
}
