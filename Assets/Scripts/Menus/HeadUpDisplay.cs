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
        private TextMeshProUGUI TextTimer;

        [SerializeField]
        [Range(0f, 5f)]
        private float PopupLevelInformationDisplayDuration = 2f;

        [SerializeField]
        [Range(40f, 120f)]
        private float PopupStartFontSize = 60f;

        [SerializeField]
        [Range(40f, 120f)]
        private float PopupGoSignFontSize = 80f;

        private Queue _popupDisplayStrings;
        private int _popupQueueInitialCount;
        private DateTime _timePopupCreated;

        private void Start()
        {
            var session = GetGameSession();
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

            _popupQueueInitialCount = _popupDisplayStrings.Count;
        }

        private void Update()
        {
            var session = GetGameSession();
            var timeRemaining = session.GameTimeRemaining;
            TextTimer.text = timeRemaining.ToString("ss':'fff");

            var timeSinceMessagePopupCreated = (DateTime.Now - _timePopupCreated).TotalSeconds;
            var isLevelInfoFinishedDisplaying = timeSinceMessagePopupCreated < PopupLevelInformationDisplayDuration && _popupDisplayStrings.Count < 5;
            if (!TextPopup.IsActive() || isLevelInfoFinishedDisplaying)
            {
                if (session.GameTimerIsActive())
                {
                    var timeRemainingPercent = (float)(1 - timeRemaining.TotalMilliseconds / session.GameTimePerRound.TotalMilliseconds);
                    StartCoroutine(GameSession.ScreenShake(GameSession.ShakeAmplitude * timeRemainingPercent, GameSession.ShakeFrequency * timeRemainingPercent, .2f));

                    var player = FindObjectOfType<Player>();
                    var playerSpriteRenderer = player.GetComponent<SpriteRenderer>();
                    playerSpriteRenderer.color = Color.Lerp(Color.white, Color.red, timeRemainingPercent);
                    var emission = player.FireParticles.emission;
                    emission.rateOverTime = (float)((session.GameTimePerRound.TotalMilliseconds - timeRemaining.TotalMilliseconds) / 100);

                    if (timeRemaining <= TimeSpan.Zero)
                    {
                        timeRemaining = TimeSpan.Zero;
                        TextTimer.text = timeRemaining.ToString("ss':'fff");

                        session.GameTimerStop();
                        player.KillPlayer();
                    }
                }

                return;
            }

            const float messageSpeedCoefficient = 2f;
            TextPopup.color = new Color(
                    TextPopup.color.r,
                    TextPopup.color.g,
                    TextPopup.color.b,
                    TextPopup.color.a - (Time.deltaTime * messageSpeedCoefficient));
            TextPopup.fontSize -= Time.deltaTime * 20f;

            if (TextPopup.color.a <= 0)
            {
                TextPopup.color = new Color(TextPopup.color.r, TextPopup.color.g, TextPopup.color.b, 1);

                if (_popupDisplayStrings.Count > 0)
                {
                    if (_popupDisplayStrings.Count <= _popupQueueInitialCount - 1)
                    {
                        TextPopup.fontSize = _popupDisplayStrings.Count == 1 ? PopupGoSignFontSize : PopupStartFontSize;
                    }

                    var textToDisplay = _popupDisplayStrings.Dequeue() as string;
                    TextPopup.SetText(textToDisplay);
                }
                else
                {
                    TextPopup.gameObject.SetActive(false);

                    var player = FindObjectOfType<Player>();
                    player.CanMove = true;
                    session.GameTimerStart();
                }
            }
        }

        private GameSession GetGameSession()
        {
            var gameSessions = FindObjectsOfType<GameSession>();
            var session = gameSessions.OrderByDescending(i => i.SessionCreatedTime).LastOrDefault();
            return session;
        }
    }
}