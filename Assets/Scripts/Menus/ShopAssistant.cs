using Assets.Scripts;
using Common;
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
    private GameSettings _gameSettings;

    public void BuyPlayerSkinOne()
    {
        _gameSession.SpendTotalScore(PlayerSkinCost);
        UpdateScore();
        buttonPlayerSkinOne.interactable = false;
        if (_gameSettings != null)
        {
            _gameSettings.SavedData.Purchases.IsPlayerSkinThreeBought = true;
        }
    }

    public void BuyPlayerSkinTwo()
    {
        _gameSession.SpendTotalScore(PlayerSkinCost);
        UpdateScore();
        buttonPlayerSkinTwo.interactable = false;
        if (_gameSettings != null)
        {
            _gameSettings.SavedData.Purchases.IsPlayerSkinThreeBought = true;
        }
    }

    public void BuyPlayerSkinThree()
    {
        _gameSession.SpendTotalScore(PlayerSkinCost);
        UpdateScore();
        buttonPlayerSkinThree.interactable = false;
        if (_gameSettings != null)
        {
            _gameSettings.SavedData.Purchases.IsPlayerSkinThreeBought = true;
        }
    }

    public void BuyEnemySkinOne()
    {
        _gameSession.SpendTotalScore(EnemySkinCost);
        UpdateScore();
        buttonEnemySkinOne.interactable = false;
        var settings = FindObjectOfType<GameSettings>();
        if (settings != null)
        {
            _gameSettings.SavedData.Purchases.IsEnemySkinOneBought = true;
        }
    }

    public void BuyEnemySkinTwo()
    {
        _gameSession.SpendTotalScore(EnemySkinCost);
        UpdateScore();
        buttonEnemySkinTwo.interactable = false;
        if (_gameSettings != null)
        {
            _gameSettings.SavedData.Purchases.IsEnemySkinTwoBought = true;
        }
    }

    public void BuyEnemySkinThree()
    {
        _gameSession.SpendTotalScore(EnemySkinCost);
        UpdateScore();
        buttonEnemySkinThree.interactable = false;
        if (_gameSettings != null)
        {
            _gameSettings.SavedData.Purchases.IsEnemySkinThreeBought = true;
        }
    }

    private void Start()
    {
        //TODO: load purchases and adjust button availability
        _gameSession = FindObjectOfType<GameSession>();
        _gameSettings = FindObjectOfType<GameSettings>();

        var purchases = FindObjectOfType<GameSettings>()?.SavedData.Purchases;

        if(purchases?.IsPlayerSkinOneBought ?? false)
        {
            buttonPlayerSkinOne.interactable = false;
        }

        if (purchases?.IsPlayerSkinTwoBought ?? false)
        {
            buttonPlayerSkinTwo.interactable = false;
        }

        if (purchases?.IsPlayerSkinThreeBought ?? false)
        {
            buttonPlayerSkinThree.interactable = false;
        }

        if (purchases?.IsEnemySkinOneBought ?? false)
        {
            buttonEnemySkinOne.interactable = false;
        }

        if (purchases?.IsEnemySkinTwoBought ?? false)
        {
            buttonEnemySkinTwo.interactable = false;
        }

        if (purchases?.IsEnemySkinThreeBought ?? false)
        {
            buttonEnemySkinThree.interactable = false;
        }


        UpdateScore();
    }

    private void UpdateScore()
    {
        var score = _gameSession.GetTotalScore();
        playerScore.text = score.ToString();
    }
}