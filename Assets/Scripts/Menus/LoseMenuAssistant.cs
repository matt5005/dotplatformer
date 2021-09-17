using System.Linq;
using TMPro;
using Unity.RemoteConfig;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Menus
{
    public class LoseMenuAssistant : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _textScore;

        [SerializeField]
        private Button _buttonWatchAdToGetLife;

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

        private void Awake()
        {
            ConfigManager.FetchCompleted += ConfigManagerFetchCompleted;
            ConfigManager.FetchConfigs(
                new RemoteConfigs.Attributes.User(),
                new RemoteConfigs.Attributes.Application());
        }

        private void OnDestroy()
        {
            ConfigManager.FetchCompleted -= ConfigManagerFetchCompleted;
        }

        private void ConfigManagerFetchCompleted(ConfigResponse obj)
        {
            var shouldDisplayAds = ConfigManager.appConfig.GetBool("DisplayAdsAndGetLife");
            _buttonWatchAdToGetLife.gameObject.SetActive(shouldDisplayAds);
        }
    }
}