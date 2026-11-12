using Menus;
using Money.Listeners;
using RemoteConfigs;
using Unity.Services.RemoteConfig;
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
            IUnityAdsLoadListener adsListener = null;
            switch (rewardType)
            {
                case RewardType.ExtraLife:
                {
                    var gameSettings = FindAnyObjectByType<GameSettings>();
                    var gameSession = FindAnyObjectByType<GameSession>();

                    adsListener = new ExtraLifeAdsListener(gameSettings, gameSession);
                    break;
                }
                case RewardType.ExtraMoney:
                {
                    var gameSettings = FindAnyObjectByType<GameSettings>();
                    var shopAssistant = FindAnyObjectByType<ShopAssistant>();
                    adsListener = new ExtraMoneyAdsListener(gameSettings, shopAssistant, _minAdExtraMoney, _maxAdExtraMoney);
                    break;
                }
            }
            if (adsListener != null)
            {
                Advertisement.Load(placementId, adsListener);
            }
        }

        public void ShowInterstitialAdAfterNumberOfLevelsCompleted(int levelsCompleted)
        {
            if(levelsCompleted % _levelsCompletedCapForAd != 0)
            {
                return;
            }

            Advertisement.Load(InterstitialAdPlacement, new InterstitialAdListener());
        }

        private void Awake()
        {
            RemoteConfigService.Instance.FetchCompleted += UpdateConfigManagerFetchCompleted;
            RemoteConfigService.Instance.FetchConfigs(
                new Attributes.User(),
                new Attributes.Application());
        }

        private void OnDestroy()
        {
            RemoteConfigService.Instance.FetchCompleted -= UpdateConfigManagerFetchCompleted;
        }

        private void Start()
        {
            Advertisement.Initialize(GooglePlayId, true, new AdsInitializationListener());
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
            _minAdExtraMoney = RemoteConfigService.Instance.appConfig.GetInt("MinAdExtraMoney", 120);
            _maxAdExtraMoney = RemoteConfigService.Instance.appConfig.GetInt("MaxAdExtraMoney", 350);
            _levelsCompletedCapForAd = RemoteConfigService.Instance.appConfig.GetInt("LevelsCompletedCapForAd", 7);

            Debug.Log($"Ad money updated: {_minAdExtraMoney}, {_maxAdExtraMoney}; LevelsCompletedCapForAd: {_levelsCompletedCapForAd}");
        }

        private sealed class AdsInitializationListener : IUnityAdsInitializationListener
        {
            public void OnInitializationComplete()
            {
                Debug.Log("Unity Ads initialization complete.");
            }

            public void OnInitializationFailed(UnityAdsInitializationError error, string message)
            {
                Debug.LogWarning($"Unity Ads initialization failed: {error} - {message}");
            }
        }
    }
}
