using System.Linq;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.Menus
{
    public class HeadUpDisplay : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI TextLives;

        [SerializeField]
        private TextMeshProUGUI TextScore;

        private void Start()
        {
            var gameSessions = FindObjectsOfType<GameSession>();
            var session = gameSessions.OrderByDescending(i => i.SessionCreatedTime).LastOrDefault();

            TextLives.text = session.GetLifes().ToString();
            TextScore.text = session.GetScore().ToString();
        }
    }
}