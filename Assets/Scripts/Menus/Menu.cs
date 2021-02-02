using Common;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Menus
{
    public class Menu : MonoBehaviour
    {
        [FormerlySerializedAs("PanelMain")] [SerializeField] private GameObject panelMain = null;
        [FormerlySerializedAs("PanelOptions")] [SerializeField] private GameObject panelOptions = null;
        [FormerlySerializedAs("PanelShop")] [SerializeField] private GameObject panelShop = null;

        public void StartFirstLevel()
        {
            var gameSession = FindObjectOfType<GameSession>();
            Destroy(gameSession);
            SceneManager.LoadScene(SceneIndexes.FirstLevel, LoadSceneMode.Single);
        }

        public void MainMenu()
        {
            SceneManager.LoadScene(SceneIndexes.Menu, LoadSceneMode.Single);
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
            var gameSession = FindObjectOfType<GameSettings>();
            var index = gameSession.rstartToSceneIndex;
            Destroy(gameSession);
            SceneManager.LoadScene(index);
        }
    }
}
