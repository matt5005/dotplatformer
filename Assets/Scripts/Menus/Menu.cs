using Assets.Scripts.Audio;
using Assets.Scripts.Money;
using System.Collections;
using System.Linq;
using Unity.RemoteConfig;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Menus
{
    public class Menu : MonoBehaviour
    {
        private const int GainLifeCost = 1000;
        private const string PrivacyPolicyUrl = "https://unity3d.com/legal/privacy-policy";

        private AdsManager _adsManager;
        private Button _retryButton, _newGameButton, _mainMenuButton, _tutorialButton, _continueButton;
        private ShopAssistant _shopAssistant;

        public void MainMenu()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);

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

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void OptionsOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelOptions.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void NewGameClose()
        {
            _shopAssistant.PanelNewGame.SetActive(false);
            _shopAssistant.PanelMain.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void NewGameOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelNewGame.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void AboutOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelAbout.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void AboutClose()
        {
            _shopAssistant.PanelMain.SetActive(true);
            _shopAssistant.PanelAbout.SetActive(false);

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void OpenWebsitePrivacyPolicy()
        {
            Application.OpenURL(PrivacyPolicyUrl);
        }

        public void Quit()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void ShopClose()
        {
            _shopAssistant.PanelShop.SetActive(false);
            _shopAssistant.PanelMain.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void ShopOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelShop.SetActive(true);

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
        }

        public void StartFirstLevel()
        {
            LoadLevel();
        }

        public void StartTutorialLevel()
        {
            LoadLevel(SceneIndexes.Tutorial);
        }

        public void WatchAdAndRestartLevel()
        {
            var session = GetSession();
            if (session == null)
            {
                _retryButton.interactable = false;
                return;
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);
            StartCoroutine(DisableSceneTransitionButtonsForThreeSeconds());

            session.SpendScore(GainLifeCost);
            var assistant = FindObjectOfType<LoseMenuAssistant>();
            if (assistant != null)
            {
                assistant.UpdateScore();
            }
            _adsManager.ShowRewardedAd(AdsManager.RewardedAdPlacement, Money.Listeners.RewardType.ExtraLife);
        }

        public void WatchAdToGetMoney()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);

            _adsManager.ShowRewardedAd(AdsManager.RewardedAdPlacement, Money.Listeners.RewardType.ExtraMoney);
        }

        private IEnumerator DisableSceneTransitionButtonsForThreeSeconds()
        {
            if (_retryButton != null)
                _retryButton.interactable = false;
            if (_continueButton != null)
                _continueButton.interactable = false;
            if (_newGameButton != null)
                _newGameButton.interactable = false;
            if (_mainMenuButton != null)
                _mainMenuButton.interactable = false;
            if (_tutorialButton != null)
                _tutorialButton.interactable = false;

            yield return new WaitForSeconds(3);

            if (_retryButton != null)
                _retryButton.interactable = true;
            if (_continueButton != null)
                _continueButton.interactable = true;
            if (_newGameButton != null)
                _newGameButton.interactable = true;
            if (_mainMenuButton != null)
                _mainMenuButton.interactable = true;
            if (_tutorialButton != null)
                _tutorialButton.interactable = true;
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

        private void LoadLevel(int sceneIndex = SceneIndexes.FirstLevel)
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Button);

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

            AnimatedSceneLoader.Instance.LoadAnimatedScene(sceneIndex);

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

        private void Start()
        {
            _shopAssistant = FindObjectOfType<ShopAssistant>();
            _adsManager = FindObjectOfType<AdsManager>();

            _continueButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("Continue"));
            _retryButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("Retry"));
            _newGameButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("NewGame"));
            _mainMenuButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("MainMenu"));
            _tutorialButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("Tutorial"));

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
    }
}