using Common;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Menus
{
    public class Menu : MonoBehaviour
    {
        [FormerlySerializedAs("PanelMain")] [SerializeField] private GameObject panelMain;
        [FormerlySerializedAs("PanelOptions")] [SerializeField] private GameObject panelOptions;
        [FormerlySerializedAs("PanelShop")] [SerializeField] private GameObject panelShop;

        public void StartFirstLevel()
        {
            var session = FindObjectOfType<GameSession>();
            session.ClearScore();
            session.GainLife(3);
            Destroy(session);
            StartCoroutine(LoadFirstSceneAtEndOfFrame());
        }

        private IEnumerator LoadFirstSceneAtEndOfFrame()
        {
            yield return new WaitForEndOfFrame();

            AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.FirstLevel);
            var gameSession = FindObjectOfType<GameSession>();
            gameSession?.ShowHUD();
            gameSession?.GamePlayedIncrement();
        }

        public void MainMenu()
        {
            AnimatedSceneLoader.Instance.LoadAnimatedScene(SceneIndexes.Menu);
            var gameSession = FindObjectOfType<GameSession>();
            gameSession?.HideHUD();
        }

        public void OptionsOpen()
        {
            panelMain.SetActive(false);
            panelOptions.SetActive(true);
        }

        public void OptionsClose()
        {
            panelOptions.SetActive(false);
            panelMain.SetActive(true);
        }

        public void ShopOpen()
        {
            panelMain.SetActive(false);
            panelShop.SetActive(true);
        }

        public void ShopClose()
        {
            panelShop.SetActive(false);
            panelMain.SetActive(true);
        }

        public void ShowAdvertismentAndRestartLevel()
        {
            //TODO: play advertisment before loading current level
            var gameSettings = FindObjectOfType<GameSettings>();
            var index = gameSettings.restartToSceneIndex;

            var gameSession = FindObjectOfType<GameSession>();
            if (gameSession == null)
            {
                return;
            }
            gameSession.GainLife(1);
            gameSession.ShowHUD();

            AnimatedSceneLoader.Instance.LoadAnimatedScene(index);
        }
    }
}