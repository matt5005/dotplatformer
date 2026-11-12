using Menus;
using UnityEngine;
using UnityEngine.Advertisements;

namespace Money.Listeners
{
    internal class ExtraMoneyAdsListener : IUnityAdsLoadListener, IUnityAdsShowListener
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

        public void OnUnityAdsAdLoaded(string adUnitId)
        {
            Advertisement.Show(adUnitId, this);
        }

        public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
        {
            Debug.LogWarning($"Could not load ad {adUnitId}: {error} - {message}");
        }

        public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
        {
            Debug.LogWarning($"Could not show ad {adUnitId}: {error} - {message}");
        }

        public void OnUnityAdsShowStart(string adUnitId)
        {
        }

        public void OnUnityAdsShowClick(string adUnitId)
        {
        }

        public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
        {
            if (showCompletionState != UnityAdsShowCompletionState.COMPLETED)
            {
                Debug.Log($"Ad did not finish (id:{adUnitId} / result:{showCompletionState}");
                return;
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
        }
    }
}
