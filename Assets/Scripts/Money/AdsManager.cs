using Assets.Scripts.Money;
using Assets.Scripts.Money.Listeners;
using Common;
using UnityEngine;
using UnityEngine.Advertisements;

public class AdsManager : MonoBehaviour
{
    public const string RewardedAdPlacement = "Rewarded_Android";
    private const string GooglePlayId = "4052461";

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
                    adsListener = new ExtraMoneyAdsListener(gameSettings, shopAssistant);
                    break;
                }
        }
        Advertisement.AddListener(adsListener);
        Advertisement.Show(placementId);
    }

    private void Start()
    {
        Advertisement.Initialize(GooglePlayId, true);
    }
}