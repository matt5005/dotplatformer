using Assets.Scripts.Menus;
using UnityEngine;
using UnityEngine.Advertisements;

namespace Assets.Scripts.Money.Listeners
{
    internal class ExtraMoneyAdsListener : IUnityAdsListener
    {
        private readonly GameSettings _gameSettings;
        private readonly ShopAssistant _shopAssistant;

        private readonly int _minAdExtraMoney;
        private readonly int _maxAdExtraMoney;

        public ExtraMoneyAdsListener(GameSettings gameSettings, ShopAssistant shopAssistant, int minAdExtraMoney, int maxAdExtraMoney)
        {
            _gameSettings = gameSettings;
            _shopAssistant = shopAssistant;
            _minAdExtraMoney = minAdExtraMoney < maxAdExtraMoney ? minAdExtraMoney : maxAdExtraMoney;
            _maxAdExtraMoney = minAdExtraMoney < maxAdExtraMoney ? maxAdExtraMoney : minAdExtraMoney;
        }

        public void OnUnityAdsDidError(string message)
        {
            Debug.LogWarning(message);

            Advertisement.RemoveListener(this);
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

            var score = Random.Range(_minAdExtraMoney, _maxAdExtraMoney);
            var previousScore = _gameSettings.StoredData.Score;
            _gameSettings.StoredData.Score += score;
            Debug.Log($"ExtraMoneyAdsListener. Extra money added: {score}, was: {previousScore}, is now: {_gameSettings.StoredData.Score}");
            _gameSettings.StoreUserData();

            _shopAssistant.InvalidateButtons();
            _shopAssistant.UpdateScoreText();

            Advertisement.RemoveListener(this);
        }

        public void OnUnityAdsDidStart(string placementId)
        {
        }

        public void OnUnityAdsReady(string placementId)
        {
        }
    }
}