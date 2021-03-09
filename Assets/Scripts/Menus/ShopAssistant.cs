using Common;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class ShopAssistant : MonoBehaviour
{
    private const int PlayerSkinCost = 15750;
    private const int EnemySkinCost = 12500;

    [SerializeField] private Text playerScore;

    [SerializeField] private Button buttonPlayerSkinOne;

    [SerializeField] private Button buttonPlayerSkinTwo;

    [SerializeField] private Button buttonPlayerSkinThree;

    [SerializeField] private Button buttonEnemySkinOne;

    [SerializeField] private Button buttonEnemySkinTwo;

    [SerializeField] private Button buttonEnemySkinThree;

    private GameSession _gameSession;

    public void BuyPlayerSkinOne()
    {
        _gameSession.SpendTotalScore(PlayerSkinCost);
        UpdateScore();
        buttonPlayerSkinOne.interactable = false;
    }

    public void BuyPlayerSkinTwo()
    {
        _gameSession.SpendTotalScore(PlayerSkinCost);
        UpdateScore();
        buttonPlayerSkinTwo.interactable = false;
    }

    public void BuyPlayerSkinThree()
    {
        _gameSession.SpendTotalScore(PlayerSkinCost);
        UpdateScore();
        buttonPlayerSkinThree.interactable = false;
    }

    public void BuyEnemySkinOne()
    {
        _gameSession.SpendTotalScore(EnemySkinCost);
        UpdateScore();
        buttonEnemySkinOne.interactable = false;
    }

    public void BuyEnemySkinTwo()
    {
        _gameSession.SpendTotalScore(EnemySkinCost);
        UpdateScore();
        buttonEnemySkinTwo.interactable = false;
    }

    public void BuyEnemySkinThree()
    {
        _gameSession.SpendTotalScore(EnemySkinCost);
        UpdateScore();
        buttonEnemySkinThree.interactable = false;
    }

    private void Start()
    {
        //TODO: load purchases and adjust button availability
        _gameSession = FindObjectOfType<GameSession>();
        UpdateScore();
    }

    private void UpdateScore()
    {
        var score = _gameSession.GetTotalScore();
        playerScore.text = score.ToString();
    }
}