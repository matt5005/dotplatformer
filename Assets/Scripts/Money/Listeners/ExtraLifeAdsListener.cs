using UnityEngine;
using UnityEngine.Advertisements;

namespace Money.Listeners
{
    internal class ExtraLifeAdsListener : IUnityAdsLoadListener, IUnityAdsShowListener
    {
        private readonly GameSettings _gameSettings;
        private readonly GameSession _gameSession;

        public ExtraLifeAdsListener(GameSettings gameSettings, GameSession gameSession)
        {
            _gameSettings = gameSettings;
            _gameSession = gameSession;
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
            if (showCompletionState == UnityAdsShowCompletionState.COMPLETED)
            {
                _gameSession.SetLifes();
                AnimatedSceneLoader.Instance.LoadAnimatedScene(_gameSettings.restartToSceneIndex);
            }
        }
    }
}
