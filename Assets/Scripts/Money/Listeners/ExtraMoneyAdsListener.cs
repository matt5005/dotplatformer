using Assets.Scripts.Menus;
using UnityEngine;
using UnityEngine.Advertisements;

namespace Assets.Scripts.Money.Listeners
{
    internal class ExtraMoneyAdsListener : IUnityAdsListener
    {
        private readonly GameSettings _gameSettings;
        private readonly ShopAssistant _shopAssistant;

        public ExtraMoneyAdsListener(GameSettings gameSettings, ShopAssistant shopAssistant)
        {
            _gameSettings = gameSettings;
            _shopAssistant = shopAssistant;
        }

        public void OnUnityAdsDidError(string message)
        {
            Debug.LogWarning(message);
        }

        public void OnUnityAdsDidFinish(string placementId, ShowResult showResult)
        {
            if (showResult != ShowResult.Finished)
            {
                Debug.Log($"Ad did not finish (id:{placementId} / result:{showResult}");
            }

            if (_gameSettings.StoredData == null)
            {
                _gameSettings.LoadUserData();
            }
            _gameSettings.StoredData.Score += Random.Range(350, 550);
            _gameSettings.StoreUserData();

            _shopAssistant.InvalidateButtons();
            _shopAssistant.UpdateScoreText();
        }

        public void OnUnityAdsDidStart(string placementId)
        {
        }

        public void OnUnityAdsReady(string placementId)
        {
        }
    }
}