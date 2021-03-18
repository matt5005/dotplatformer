using Common;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Menus
{
    public class Menu : MonoBehaviour
    {
        private const int GainLifeCost = 1000;

        private Button _retryButton, _newGameButton, _mainMenuButton;
        private ShopAssistant _shopAssistant;
        private AdsManager _adsManager;

        public void MainMenu()
        {
            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);

            StartCoroutine(DisableSceneTransitionButtonsForThreeSeconds());

            AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.Menu);

            var session = FindObjectOfType<GameSession>();
            var settings = FindObjectOfType<GameSettings>();
            if (settings != null && session != null)
            {
                settings.StoredData.Score += session.GetScore();
                settings.StoreUserData();
            }
        }

        public void OptionsClose()
        {
            _shopAssistant.PanelOptions.SetActive(false);
            _shopAssistant.PanelMain.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);
        }

        public void OptionsOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelOptions.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);
        }

        public void Quit()
        {
            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);
            Application.Quit();
        }

        public void ShopClose()
        {
            _shopAssistant.PanelShop.SetActive(false);
            _shopAssistant.PanelMain.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);
        }

        public void ShopOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelShop.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);
        }

        public void WatchAdAndRestartLevel()
        {
            var session = GetSession();
            if (session == null)
            {
                _retryButton.interactable = false;
                return;
            }

            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);
            StartCoroutine(DisableSceneTransitionButtonsForThreeSeconds());

            session.SpendScore(GainLifeCost);
            _adsManager.ShowRewardedAd(AdsManager.RewardedAdPlacement, Assets.Scripts.Money.Listeners.RewardType.ExtraLife);
        }

        public void StartFirstLevel()
        {
            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);

            StartCoroutine(DisableSceneTransitionButtonsForThreeSeconds());

            var scenePersists = FindObjectsOfType<ScenePersist>();
            if (scenePersists != null)
            {
                foreach (var scenePersist in scenePersists)
                {
                    foreach (Transform child in scenePersist.transform)
                    {
                        Destroy(child.gameObject);
                    }
                }
            }

            AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.FirstLevel);

            var session = FindObjectOfType<GameSession>();
            var settings = FindObjectOfType<GameSettings>();
            if (settings != null && session != null)
            {
                settings.StoredData.Score += session.GetScore();
                settings.StoreUserData();
            }

            session.ClearScore();
            session.GainLife(3);
            Destroy(session);
        }

        public void WatchAdToGetMoney()
        {
            AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);

            _adsManager.ShowRewardedAd(AdsManager.RewardedAdPlacement, Assets.Scripts.Money.Listeners.RewardType.ExtraMoney);
        }

        private IEnumerator DisableSceneTransitionButtonsForThreeSeconds()
        {
            if (_retryButton != null)
                _retryButton.interactable = false;
            if (_newGameButton != null)
                _newGameButton.interactable = false;
            if (_mainMenuButton != null)
                _mainMenuButton.interactable = false;

            yield return new WaitForSeconds(3);

            if (_retryButton != null)
                _retryButton.interactable = true;
            if (_newGameButton != null)
                _newGameButton.interactable = true;
            if (_mainMenuButton != null)
                _mainMenuButton.interactable = true;
        }

        private void Start()
        {
            _shopAssistant = FindObjectOfType<ShopAssistant>();
            _adsManager = FindObjectOfType<AdsManager>();

            _retryButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("Retry"));
            _newGameButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("NewGame"));
            _mainMenuButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("MainMenu"));

            if (_retryButton == null)
            {
                return;
            }

            var sessionScore = GetSession()?.GetScore();
            if (sessionScore == null || sessionScore < GainLifeCost)
            {
                _retryButton.interactable = false;
            }
        }

        private GameSession GetSession()
        {
            var sessions = FindObjectsOfType<GameSession>();
            if (sessions == null || !sessions.Any())
            {
                return null;
            }

            var session = sessions.Aggregate((s1, s2) => s1.SessionCreatedTime < s2.SessionCreatedTime ? s1 : s2);
            return session;
        }
    }
}