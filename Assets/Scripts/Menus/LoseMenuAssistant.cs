using System.Linq;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.Menus
{
    public class LoseMenuAssistant : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _textScore;

        public void UpdateScore()
        {
            var session = FindObjectsOfType<GameSession>()?.Aggregate((s1, s2) => s1.SessionCreatedTime < s2.SessionCreatedTime ? s1 : s2);
            if (session == null)
            {
                _textScore.text = string.Empty;
            }

            var score = session.GetScore();
            _textScore.text = score.ToString();
        }

        private void Start()
        {
            UpdateScore();
        }
    }
}