using Common;
using Menus;
using System;
using UnityEngine;

public class PauseAssistant : MonoBehaviour
{
    private const float PauseGameSpeedValue = 0f;

    private GameSession _gameSession;

    private float GameSpeed;

    [SerializeField]
    private GameObject pausePanel;

    [SerializeField]
    private Menu menu;

    public void PauseGame()
    {
        _gameSession.gameSpeed = PauseGameSpeedValue;
        pausePanel.SetActive(true);
    }

    public void UnPauseGame()
    {
        _gameSession.gameSpeed = GameSpeed;
        pausePanel.SetActive(false);
    }

    public void GoToMainMenu()
    {
        _gameSession.gameSpeed = GameSpeed;
        menu.MainMenu();
    }

    private void Start()
    {
        _gameSession = FindObjectOfType<GameSession>();
        GameSpeed = _gameSession.gameSpeed;

        Input.backButtonLeavesApp = true;
    }
}