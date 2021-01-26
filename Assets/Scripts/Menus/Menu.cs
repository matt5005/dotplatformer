using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    private const int MinVolumeLevel = 1;
    private const int MaxVolumeLevel = 3;

    [SerializeField] private GameObject PanelMain = null;
    [SerializeField] private GameObject PanelOptions = null;
    [SerializeField] private GameObject PanelShop = null;

    [SerializeField] private Sprite[] VolumeLevels = null;

    private int _currentVolumeSoundEffects = 2;
    private int _currentVolumeMusic = 2;

    public void StartFirstLevel()
    {
        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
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
}
