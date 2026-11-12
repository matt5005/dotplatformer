using System.Linq;
using RemoteConfigs;
using TMPro;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Menus
{
    public class LoseMenuAssistant : MonoBehaviour
    {
        [FormerlySerializedAs("_textScore")] [SerializeField]
        private TextMeshProUGUI textScore;

        [FormerlySerializedAs("_buttonWatchAdToGetLife")] [SerializeField]
        private Button buttonWatchAdToGetLife;

        [SerializeField]
        private TextMeshProUGUI textDeathCause;

        public void UpdateScore()
        {
            var session = FindObjectsByType<GameSession>()?.Aggregate((s1, s2) => s1.SessionCreatedTime < s2.SessionCreatedTime ? s1 : s2);
            if (session == null)
            {
                textScore.text = string.Empty;
            }

            var score = session.GetScore();
            textScore.text = score.ToString();
        }

        public void UpdateDeathCause()
        {
            var session = FindObjectsByType<GameSession>()?.Aggregate((s1, s2) => s1.SessionCreatedTime < s2.SessionCreatedTime ? s1 : s2);
            if (session == null)
            {
                return;
            }

            var label = textDeathCause ?? FindObjectsByType<TextMeshProUGUI>()
                .FirstOrDefault(text => text.name == "TextGameOver");
            if (label != null)
            {
                label.text = $"GAME OVER\n<size=55>{session.GetLastDeathCauseMessage()}</size>";
            }
        }

        private void Start()
        {
            UpdateScore();
            UpdateDeathCause();
        }

        private void Awake()
        {
            RemoteConfigService.Instance.FetchCompleted += ConfigManagerFetchCompleted;
            RemoteConfigService.Instance.FetchConfigs(
                new Attributes.User(),
                new Attributes.Application());
        }

        private void OnDestroy()
        {
            RemoteConfigService.Instance.FetchCompleted -= ConfigManagerFetchCompleted;
        }

        private void ConfigManagerFetchCompleted(ConfigResponse obj)
        {
            var shouldDisplayAds = RemoteConfigService.Instance.appConfig.GetBool("DisplayAdsAndGetLife", false);
            buttonWatchAdToGetLife.gameObject.SetActive(shouldDisplayAds);
        }
    }
}
