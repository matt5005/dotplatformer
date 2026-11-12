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

        public void UpdateScore()
        {
            var session = FindObjectsOfType<GameSession>()?.Aggregate((s1, s2) => s1.SessionCreatedTime < s2.SessionCreatedTime ? s1 : s2);
            if (session == null)
            {
                textScore.text = string.Empty;
            }

            var score = session.GetScore();
            textScore.text = score.ToString();
        }

        private void Start()
        {
            UpdateScore();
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
