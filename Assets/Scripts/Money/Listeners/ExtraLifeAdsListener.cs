using UnityEngine;
using UnityEngine.Advertisements;

namespace Assets.Scripts.Money.Listeners
{
    internal class ExtraLifeAdsListener : IUnityAdsListener
    {
        private readonly GameSettings _gameSettings;
        private readonly GameSession _gameSession;

        public ExtraLifeAdsListener(GameSettings gameSettings, GameSession gameSession)
        {
            _gameSettings = gameSettings;
            _gameSession = gameSession;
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

            _gameSession.SetLifes(1);
            AnimatedSceneLoader.Instance.LoadAnimatedScene(_gameSettings.restartToSceneIndex);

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