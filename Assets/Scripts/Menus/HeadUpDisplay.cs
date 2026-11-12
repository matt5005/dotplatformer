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

        [SerializeField]
        [Range(0.1f, 1.5f)]
        private float popupMessageFadeDuration = 0.35f;

        [SerializeField]
        [Range(8f, 24f)]
        private float popupReadingCharactersPerSecond = 14f;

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
        private bool _startupSequenceActive;
        private float _popupMessageElapsed;
        private float _popupMessageDisplayDuration;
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
            _popupDisplayStrings = new Queue();
            _popupDisplayStrings.Enqueue($"Level #{session.GetLevelsCompleted() + 1}");
            foreach (var prompt in GetIntroPrompts(session))
            {
                _popupDisplayStrings.Enqueue(prompt);
            }
            _popupDisplayStrings.Enqueue("Go!");

            _popupQueueInitialCount = _popupDisplayStrings.Count;
            _startupSequenceActive = true;
            DisplayNextStartupMessage();
        }

        private void Update()
        {
            var session = GetGameSession();

            if (_startupSequenceActive)
            {
                UpdateStartupPopup();
                return;
            }

            var timeRemaining = session.GameTimeRemaining;
            textTimer.text = timeRemaining.ToString("ss");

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
        }

        private void DisplayNextStartupMessage()
        {
            if (_popupDisplayStrings.Count == 0)
            {
                FinishStartupSequence();
                return;
            }

            var messagesRemaining = _popupDisplayStrings.Count;
            textPopup.fontSize = messagesRemaining == _popupQueueInitialCount
                ? popupStartFontSize
                : messagesRemaining == 1
                    ? popupGoSignFontSize
                    : popupInstructionFontSize;
            var message = _popupDisplayStrings.Dequeue() as string;
            textPopup.SetText(message);
            textPopup.gameObject.SetActive(true);
            textPopup.color = new Color(textPopup.color.r, textPopup.color.g, textPopup.color.b, 1f);
            _popupMessageDisplayDuration = Mathf.Max(
                popupLevelInformationDisplayDuration,
                message.Length / popupReadingCharactersPerSecond);
            _popupMessageElapsed = 0f;
        }

        private void UpdateStartupPopup()
        {
            _popupMessageElapsed += Time.unscaledDeltaTime;
            var fadeProgress = Mathf.Clamp01(
                (_popupMessageElapsed - _popupMessageDisplayDuration) / popupMessageFadeDuration);
            textPopup.color = new Color(textPopup.color.r, textPopup.color.g, textPopup.color.b, 1f - fadeProgress);

            if (fadeProgress >= 1f)
            {
                DisplayNextStartupMessage();
            }
        }

        private void FinishStartupSequence()
        {
            _startupSequenceActive = false;
            textPopup.gameObject.SetActive(false);

            var player = FindAnyObjectByType<Player>();
            player.CanMove = true;
            GetGameSession().GameTimerStart();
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
