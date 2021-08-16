using System;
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

        [SerializeField]
        private TextMeshProUGUI TextPopup;
        private DateTime _timePopupCreated;

        private void Start()
        {
            var gameSessions = FindObjectsOfType<GameSession>();
            var session = gameSessions.OrderByDescending(i => i.SessionCreatedTime).LastOrDefault();

            TextLives.text = session.GetLifes().ToString();
            TextScore.text = session.GetScore().ToString();

            TextPopup.gameObject.SetActive(true);
            TextPopup.SetText($"Level #{session.GetLevelsCompleted() + 1}");
            _timePopupCreated = DateTime.Now;
        }

        private void Update()
        {
            if (!TextPopup.IsActive() || (DateTime.Now - _timePopupCreated).TotalSeconds < 2)
            {
                return;
            }

            TextPopup.color = new Color(TextPopup.color.r, TextPopup.color.g, TextPopup.color.b, TextPopup.color.a - Time.deltaTime);

            if (TextPopup.color.a <= 0)
            {
                TextPopup.gameObject.SetActive(false);
                TextPopup.color = new Color(TextPopup.color.r, TextPopup.color.g, TextPopup.color.b, 255);
            }
        }
    }
}