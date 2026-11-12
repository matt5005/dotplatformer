using Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Menus
{
    public class InstructionsAssistant : MonoBehaviour
    {
        [SerializeField]
        private GameObject instructionsPanel;

        [SerializeField]
        private Text instructionsText;

        [SerializeField]
        [Range(0.00f, 1.00f)]
        private float instructionsMenuGameSpeed;

        private GameSession _gameSession;
        private float _gameSpeed;

        private void Start()
        {
            _gameSession = FindAnyObjectByType<GameSession>();
            _gameSpeed = _gameSession.gameSpeed;
        }

        public void ShowInstuction(string text, int fontSize)
        {
            instructionsPanel.SetActive(true);
            instructionsText.text = text;
            instructionsText.fontSize = fontSize;

            _gameSession.gameSpeed = instructionsMenuGameSpeed;
        }

        public void HideInstructions()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UIButton);

            _gameSession.gameSpeed = _gameSpeed;
            instructionsPanel.SetActive(false);
        }
    }
}
