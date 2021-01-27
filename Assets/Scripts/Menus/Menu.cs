using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject PanelMain = null;
    [SerializeField] private GameObject PanelOptions = null;
    [SerializeField] private GameObject PanelShop = null;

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
        PanelMain.SetActive(false);
        PanelOptions.SetActive(true);
    }

    public void OptionsClose()
    {
        PanelOptions.SetActive(false);
        PanelMain.SetActive(true);
    }

    public void ShopOpen()
    {
        PanelMain.SetActive(false);
        PanelShop.SetActive(true);
    }

    public void ShopClose()
    {
        PanelShop.SetActive(false);
        PanelMain.SetActive(true);
    }

    public void ShowAdvertismentAndRestartLevel()
    {
        //TODO: play advertisment before loading current level
        var gameSession = FindObjectOfType<GameSettings>();
        var index = gameSession.RstartToSceneIndex;
        Destroy(gameSession);
        SceneManager.LoadScene(index);
    }
}
