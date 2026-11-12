using System;
using System.Collections;
using System.Linq;
using Entities.Player;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Menus
{
    public class HeadUpDisplay : MonoBehaviour
    {
        [FormerlySerializedAs("TextLives")] [SerializeField]
        private TextMeshProUGUI textLives;

        [FormerlySerializedAs("TextScore")] [SerializeField]
        private TextMeshProUGUI textScore;

        [FormerlySerializedAs("TextPopup")] [SerializeField]
        private TextMeshProUGUI textPopup;

        [FormerlySerializedAs("TextTimer")] [SerializeField]
        private TextMeshProUGUI textTimer;

        [FormerlySerializedAs("PopupLevelInformationDisplayDuration")]
        [SerializeField]
        [Range(0f, 5f)]
        private float popupLevelInformationDisplayDuration = 2f;

        [FormerlySerializedAs("PopupStartFontSize")]
        [SerializeField]
        [Range(40f, 120f)]
        private float popupStartFontSize = 60f;

        [SerializeField]
        [Range(20f, 60f)]
        private float popupInstructionFontSize = 32f;

        [FormerlySerializedAs("PopupGoSignFontSize")]
        [SerializeField]
        [Range(40f, 120f)]
        private float popupGoSignFontSize = 72f;

        private Queue _popupDisplayStrings;
        private int _popupQueueInitialCount;
        private int _timerWarningLevel;
        private DateTime _timePopupCreated;
        private Coroutine _checkpointMessageCoroutine;

        private void Start()
        {
            var session = GetGameSession();
            textLives.text = session.GetLifes().ToString();
            textScore.text = session.GetScore().ToString();

            var player = FindAnyObjectByType<Player>();
            player.CanMove = false;

            textPopup.gameObject.SetActive(true);
            textPopup.SetText(string.Empty);
            _timePopupCreated = DateTime.Now;

            _popupDisplayStrings = new Queue();
            _popupDisplayStrings.Enqueue($"Level #{session.GetLevelsCompleted() + 1}");
            foreach (var prompt in GetIntroPrompts(session))
            {
                _popupDisplayStrings.Enqueue(prompt);
            }
            _popupDisplayStrings.Enqueue("Go!");

            _popupQueueInitialCount = _popupDisplayStrings.Count;
        }

        private void Update()
        {
            var session = GetGameSession();
            var timeRemaining = session.GameTimeRemaining;
            textTimer.text = timeRemaining.ToString("ss");

            var timeSinceMessagePopupCreated = (DateTime.Now - _timePopupCreated).TotalSeconds;
            var isLevelInfoFinishedDisplaying = timeSinceMessagePopupCreated < popupLevelInformationDisplayDuration && _popupDisplayStrings.Count < _popupQueueInitialCount;
            if (!textPopup.IsActive() || isLevelInfoFinishedDisplaying)
            {
                if (session.GameTimerIsActive())
                {
                    var timeRemainingPercent = (float)(1 - timeRemaining.TotalMilliseconds / session.GameTimePerRound.TotalMilliseconds);
                    var timerWarningLevel = GetTimerWarningLevel(timeRemaining);
                    if (timerWarningLevel != _timerWarningLevel)
                    {
                        _timerWarningLevel = timerWarningLevel;
                        if (_timerWarningLevel > 0)
                        {
                            StartCoroutine(GameSession.ScreenShake(
                                GameSession.ShakeAmplitude * (0.35f + timeRemainingPercent),
                                GameSession.ShakeFrequency * (0.35f + timeRemainingPercent),
                                .2f));
                        }
                    }

                    var player = FindAnyObjectByType<Player>();
                    var playerSpriteRenderer = player.GetComponent<SpriteRenderer>();
                    playerSpriteRenderer.color = Color.Lerp(Color.white, Color.red, timeRemainingPercent);
                    var emission = player.fireParticles.emission;
                    emission.rateOverTime = (float)((session.GameTimePerRound.TotalMilliseconds - timeRemaining.TotalMilliseconds) / 100);

                    if (timeRemaining <= TimeSpan.Zero)
                    {
                        timeRemaining = TimeSpan.Zero;
                        textTimer.text = timeRemaining.ToString("ss");

                        session.GameTimerStop();
                        player.KillPlayer(DeathCause.Timeout);
                    }
                }

                return;
            }

            const float messageSpeedCoefficient = 1.6f;
            textPopup.color = new Color(
                    textPopup.color.r,
                    textPopup.color.g,
                    textPopup.color.b,
                    textPopup.color.a - (Time.deltaTime * messageSpeedCoefficient));
            textPopup.fontSize -= Time.deltaTime * 20f;

            if (textPopup.color.a <= 0)
            {
                textPopup.color = new Color(textPopup.color.r, textPopup.color.g, textPopup.color.b, 1);

                if (_popupDisplayStrings.Count > 0)
                {
                    if (_popupDisplayStrings.Count <= _popupQueueInitialCount - 1)
                    {
                        textPopup.fontSize = _popupDisplayStrings.Count == 1
                            ? popupGoSignFontSize
                            : _popupDisplayStrings.Count == _popupQueueInitialCount - 1
                                ? popupStartFontSize
                                : popupInstructionFontSize;
                    }

                    var textToDisplay = _popupDisplayStrings.Dequeue() as string;
                    textPopup.SetText(textToDisplay);
                }
                else
                {
                    textPopup.gameObject.SetActive(false);

                    var player = FindAnyObjectByType<Player>();
                    player.CanMove = true;
                    session.GameTimerStart();
                }
            }
        }

        private static int GetTimerWarningLevel(TimeSpan timeRemaining)
        {
            if (timeRemaining.TotalSeconds <= 5)
            {
                return 2;
            }

            if (timeRemaining.TotalSeconds <= 15)
            {
                return 1;
            }

            return 0;
        }

        private static string[] GetIntroPrompts(GameSession session)
        {
            var profile = session.GetDifficultyProfile();
            if (!profile.TutorialPromptsEnabled)
            {
                return new string[0];
            }

            if (session.GetTotalLevelsCompleted() == 0)
            {
                return new[]
                {
                    "Move with A/D or the left/right buttons",
                    "Jump with Space or the jump button",
                    "Reach the flag before the timer runs out"
                };
            }

            return new[] { "Move, jump, and reach the flag" };
        }

        public void ShowCheckpointReached()
        {
            if (textPopup == null)
            {
                return;
            }

            if (_checkpointMessageCoroutine != null)
            {
                StopCoroutine(_checkpointMessageCoroutine);
            }

            _checkpointMessageCoroutine = StartCoroutine(ShowCheckpointMessage());
        }

        private IEnumerator ShowCheckpointMessage()
        {
            textPopup.gameObject.SetActive(true);
            textPopup.color = new Color(textPopup.color.r, textPopup.color.g, textPopup.color.b, 1f);
            textPopup.fontSize = popupInstructionFontSize;
            textPopup.SetText("Checkpoint reached");

            yield return new WaitForSecondsRealtime(1.25f);

            if (_popupDisplayStrings == null || _popupDisplayStrings.Count == 0)
            {
                textPopup.gameObject.SetActive(false);
            }

            _checkpointMessageCoroutine = null;
        }

        private GameSession GetGameSession()
        {
            var gameSessions = FindObjectsByType<GameSession>();
            var session = gameSessions.OrderByDescending(i => i.SessionCreatedTime).LastOrDefault();
            return session;
        }
    }
}
