using Common;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Menus
{
    public class Menu : MonoBehaviour
    {
        private Button _retryButton, _newGameButton, _mainMenuButton;
        private ShopAssistant _shopAssistant;

        public void MainMenu()
        {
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
        }

        public void OptionsOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelOptions.SetActive(true);
        }

        public void Quit()
        {
            Application.Quit();
        }

        public void ShopClose()
        {
            _shopAssistant.PanelShop.SetActive(false);
            _shopAssistant.PanelMain.SetActive(true);
        }

        public void ShopOpen()
        {
            _shopAssistant.PanelMain.SetActive(false);
            _shopAssistant.PanelShop.SetActive(true);
        }

        public void ShowAdvertismentAndRestartLevel()
        {
            StartCoroutine(DisableSceneTransitionButtonsForThreeSeconds());

            //TODO: play advertisment before loading current level
            var gameSettings = FindObjectOfType<GameSettings>();
            var index = gameSettings.restartToSceneIndex;

            var gameSession = FindObjectOfType<GameSession>();
            if (gameSession != null)
            {
                gameSession.GainLife(1);
            }

            AnimatedSceneLoader.Instance.LoadAnimatedScene(index);
        }

        public void StartFirstLevel()
        {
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
            //TODO: play advertisment to get money
            var gameSettings = FindObjectOfType<GameSettings>();
            if (gameSettings != null)
            {
                //gameSettings.StoredData.Score += Random.Range(_shopAssistant.AdvertismentMoneyBoostMin, _shopAssistant.AdvertismentMoneyBoostMax + 1);
                gameSettings.StoredData.Score += Random.Range(6000, 10000);
                gameSettings.StoreUserData();
            }
            _shopAssistant.InvalidateButtons();
            _shopAssistant.UpdateScoreText();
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

            _retryButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("Retry"));
            _newGameButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("NewGame"));
            _mainMenuButton = System.Array.Find(FindObjectsOfType<Button>(), b => b.CompareTag("MainMenu"));
        }
    }
}