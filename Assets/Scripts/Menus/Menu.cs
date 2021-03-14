using Common;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Menus
{
    public class Menu : MonoBehaviour
    {
        private Button _retryButton;
        private ShopAssistant _shopAssistant;

        public void MainMenu()
        {
            AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.Menu);
            var gameSession = FindObjectOfType<GameSession>();
            var gameSettings = FindObjectOfType<GameSettings>();
            if (gameSettings != null && gameSession != null)
            {
                gameSettings.StoredData.Score += gameSession.GetScore();
                gameSettings.StoreUserData();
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
            StartCoroutine(DisableWatchingAdvertismentButtonForThreeSeconds());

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
            var session = FindObjectOfType<GameSession>();
            session.ClearScore();
            session.GainLife(3);
            Destroy(session);
            LoadFirstSceneAtEndOfFrame();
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

        private IEnumerator DisableWatchingAdvertismentButtonForThreeSeconds()
        {
            _retryButton.interactable = false;
            yield return new WaitForSeconds(3);

            _retryButton.interactable = true;
        }

        private void LoadFirstSceneAtEndOfFrame()
        {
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

            var gameSettings = FindObjectOfType<GameSettings>();
            var gameSession = FindObjectOfType<GameSession>();
            if (gameSettings != null && gameSession != null)
            {
                gameSettings.StoredData.Score += gameSession.GetScore();
                gameSettings.StoreUserData();
            }
        }

        private void Start()
        {
            _shopAssistant = FindObjectOfType<ShopAssistant>();
            _retryButton = FindObjectsOfType<Button>().FirstOrDefault(b => b.CompareTag("Pause"));
        }
    }
}