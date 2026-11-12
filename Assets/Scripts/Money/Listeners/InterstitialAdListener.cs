using UnityEngine;
using UnityEngine.Advertisements;

namespace Money.Listeners
{
    internal sealed class InterstitialAdListener : IUnityAdsLoadListener, IUnityAdsShowListener
    {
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

        public void OnUnityAdsShowStart(string adUnitId) { }
        public void OnUnityAdsShowClick(string adUnitId) { }
        public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState) { }
    }
}
