using Common;
using System;
using UnityEngine;
using UnityEngine.UI;

public class InstructionsAssistant : MonoBehaviour
{
    [SerializeField]
    private GameObject instructionsPanel;

    [SerializeField]
    private Text instructionsText;

    private GameSession _gameSession;
    private float _gameSpeed;

    private void Start()
    {
        _gameSession = FindObjectOfType<GameSession>();
        _gameSpeed = _gameSession.gameSpeed;
    }

    public void ShowInstuction(string text, int fontSize)
    {
        instructionsPanel.SetActive(true);
        instructionsText.text = text;
        instructionsText.fontSize = fontSize;

        _gameSession.gameSpeed = 0f;
    }

    public void HideInstructions()
    {
        AudioManager.Instance.PlaySoundEffect(NameConstants.Sounds.UI_Button);

        _gameSession.gameSpeed = _gameSpeed;
        instructionsPanel.SetActive(false);
    }
}