using Assets.Scripts.Audio;
using UnityEngine;

namespace Assets.Scripts.Menus
{
    public class PauseAssistant : MonoBehaviour
    {
        private const float PauseGameSpeedValue = 0f;

        private GameSession _gameSession;
        private float _gameSpeed;

        [SerializeField]
        private GameObject pausePanel;

        [SerializeField]
        private Menu menu;

        public void PauseGame()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);

            _gameSession.gameSpeed = PauseGameSpeedValue;
            pausePanel.SetActive(true);
        }

        public void UnPauseGame()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);

            _gameSession.gameSpeed = _gameSpeed;
            pausePanel.SetActive(false);
        }

        public void GoToMainMenu()
        {
            _gameSession.gameSpeed = _gameSpeed;
            menu.MainMenu();
        }

        private void Start()
        {
            _gameSession = FindObjectOfType<GameSession>();
            _gameSpeed = _gameSession.gameSpeed;
        }
    }
}