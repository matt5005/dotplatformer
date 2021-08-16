using Assets.Scripts.Entities.Player;
using System;
using System.Collections;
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

        [SerializeField]
        [Range(0f, 5f)]
        private float PopupLevelInformationDisplayDuration = 2f;

        private Queue _popupDisplayStrings;

        private DateTime _timePopupCreated;

        private void Start()
        {
            var gameSessions = FindObjectsOfType<GameSession>();
            var session = gameSessions.OrderByDescending(i => i.SessionCreatedTime).LastOrDefault();

            TextLives.text = session.GetLifes().ToString();
            TextScore.text = session.GetScore().ToString();

            var player = FindObjectOfType<Player>();
            player.CanMove = false;

            TextPopup.gameObject.SetActive(true);
            _timePopupCreated = DateTime.Now;

            _popupDisplayStrings = new Queue();
            _popupDisplayStrings.Enqueue($"Level #{session.GetLevelsCompleted() + 1}");
            _popupDisplayStrings.Enqueue("3");
            _popupDisplayStrings.Enqueue("2");
            _popupDisplayStrings.Enqueue("1");
            _popupDisplayStrings.Enqueue("Go!");
        }

        private void Update()
        {
            var timeSinceMessagePopupCreated = (DateTime.Now - _timePopupCreated).TotalSeconds;
            var isLevelInfoFinishedDisplaying = timeSinceMessagePopupCreated < PopupLevelInformationDisplayDuration && _popupDisplayStrings.Count < 5;
            if (!TextPopup.IsActive() || isLevelInfoFinishedDisplaying)
            {
                return;
            }

            const float messageSpeedCoefficient = 2f;
            TextPopup.color = new Color(
                    TextPopup.color.r,
                    TextPopup.color.g,
                    TextPopup.color.b,
                    TextPopup.color.a - (Time.deltaTime * messageSpeedCoefficient));

            if (TextPopup.color.a <= 0)
            {
                TextPopup.color = new Color(TextPopup.color.r, TextPopup.color.g, TextPopup.color.b, 1);

                if (_popupDisplayStrings.Count > 0)
                {
                    var textToDisplay = _popupDisplayStrings.Dequeue() as string;
                    TextPopup.SetText(textToDisplay);
                }
                else
                {
                    TextPopup.gameObject.SetActive(false);

                    var player = FindObjectOfType<Player>();
                    player.CanMove = true;
                }
            }
        }
    }
}