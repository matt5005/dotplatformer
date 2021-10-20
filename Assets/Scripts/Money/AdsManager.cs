using Menus;
using Money.Listeners;
using RemoteConfigs;
using Unity.RemoteConfig;
using UnityEngine;
using UnityEngine.Advertisements;

namespace Money
{
    public class AdsManager : MonoBehaviour
    {
        public const string RewardedAdPlacement = "Rewarded_Android";
        
        private const string InterstitialAdPlacement = "Interstitial_Android";
        private const string GooglePlayId = "4052461";
        private int _maxAdExtraMoney = 100;
        private int _levelsCompletedCapForAd = 7;
        private int _minAdExtraMoney = 200;

        public void ShowRewardedAd(string placementId, RewardType rewardType)
        {
            IUnityAdsListener adsListener = null;
            switch (rewardType)
            {
                case RewardType.ExtraLife:
                {
                    var gameSettings = FindObjectOfType<GameSettings>();
                    var gameSession = FindObjectOfType<GameSession>();

                    adsListener = new ExtraLifeAdsListener(gameSettings, gameSession);
                    break;
                }
                case RewardType.ExtraMoney:
                {
                    var gameSettings = FindObjectOfType<GameSettings>();
                    var shopAssistant = FindObjectOfType<ShopAssistant>();
                    adsListener = new ExtraMoneyAdsListener(gameSettings, shopAssistant, _minAdExtraMoney, _maxAdExtraMoney);
                    break;
                }
            }
            Advertisement.AddListener(adsListener);
            Advertisement.Show(placementId);
        }

        public void ShowInterstitialAdAfterNumberOfLevelsCompleted(int levelsCompleted)
        {
            if(levelsCompleted % _levelsCompletedCapForAd != 0)
            {
                return;
            }

            Advertisement.Show(InterstitialAdPlacement);
        }

        private void Awake()
        {
            ConfigManager.FetchCompleted += UpdateConfigManagerFetchCompleted;
            ConfigManager.FetchConfigs(
                new Attributes.User(),
                new Attributes.Application());
        }

        private void OnDestroy()
        {
            ConfigManager.FetchCompleted -= UpdateConfigManagerFetchCompleted;
        }

        private void Start()
        {
            Advertisement.Initialize(GooglePlayId, true);
        }

        private void UpdateConfigManagerFetchCompleted(ConfigResponse configResponse)
        {
            if (configResponse.status != ConfigRequestStatus.Success)
            {
                Debug.LogError($"Could not load RemoteConfig, response status: {configResponse.status}");
                return;
            }
            UpdateExtraMoneyParameters();
        }

        private void UpdateExtraMoneyParameters()
        {
            _minAdExtraMoney = ConfigManager.appConfig.GetInt("MinAdExtraMoney");
            _maxAdExtraMoney = ConfigManager.appConfig.GetInt("MaxAdExtraMoney");
            _levelsCompletedCapForAd = ConfigManager.appConfig.GetInt("LevelsCompletedCapForAd");

            Debug.Log($"Ad money updated: {_minAdExtraMoney}, {_maxAdExtraMoney}; LevelsCompletedCapForAd: {_levelsCompletedCapForAd}");
        }
    }
}