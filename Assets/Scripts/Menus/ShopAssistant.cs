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

    [SerializeField] public GameObject PanelMain;
    [SerializeField] public GameObject PanelOptions;
    [SerializeField] public GameObject PanelShop;

    [SerializeField] public int AdvertismentMoneyBoostMin = 10;
    [SerializeField] public int AdvertismentMoneyBoostMax = 500;

    private GameSettings _gameSettings;

    public void BuyPlayerSkinOne()
    {
        _gameSettings.SpendPoints(PlayerSkinCost);
        buttonPlayerSkinOne.interactable = false;
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsPlayerSkinThreeBought = true;
        }
        InvalidateButtons();
        UpdateScore();
    }

    public void BuyPlayerSkinTwo()
    {
        _gameSettings.SpendPoints(PlayerSkinCost);
        buttonPlayerSkinTwo.interactable = false;
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsPlayerSkinThreeBought = true;
        }
        InvalidateButtons();
        UpdateScore();
    }

    public void BuyPlayerSkinThree()
    {
        _gameSettings.SpendPoints(PlayerSkinCost);
        buttonPlayerSkinThree.interactable = false;
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsPlayerSkinThreeBought = true;
            _gameSettings.UpdateSavedData();
        }
        InvalidateButtons();
        UpdateScore();
    }

    public void BuyEnemySkinOne()
    {
        _gameSettings.SpendPoints(EnemySkinCost);
        buttonEnemySkinOne.interactable = false;
        var settings = FindObjectOfType<GameSettings>();
        if (settings != null)
        {
            _gameSettings.StoredData.Purchases.IsEnemySkinOneBought = true;
            _gameSettings.UpdateSavedData();
        }
        InvalidateButtons();
        UpdateScore();
    }

    public void BuyEnemySkinTwo()
    {
        _gameSettings.SpendPoints(EnemySkinCost);
        buttonEnemySkinTwo.interactable = false;
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsEnemySkinTwoBought = true;
            _gameSettings.UpdateSavedData();
        }
        InvalidateButtons();
        UpdateScore();
    }

    public void BuyEnemySkinThree()
    {
        _gameSettings.SpendPoints(EnemySkinCost);
        buttonEnemySkinThree.interactable = false;
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsEnemySkinThreeBought = true;
            _gameSettings.UpdateSavedData();
        }
        InvalidateButtons();
        UpdateScore();
    }

    private void Start()
    {
        InvalidateButtons();
        UpdateScore();
    }

    public void UpdateScore()
    {
        var score = _gameSettings.StoredData.Score;
        playerScore.text = score.ToString();
    }

    public void InvalidateButtons()
    {
        _gameSettings = FindObjectOfType<GameSettings>();
        var purchases = _gameSettings?.StoredData.Purchases;

        buttonPlayerSkinOne.interactable = !((purchases?.IsPlayerSkinOneBought ?? false) || _gameSettings.StoredData.Score < PlayerSkinCost);
        buttonPlayerSkinTwo.interactable = !((purchases?.IsPlayerSkinTwoBought ?? false) || _gameSettings.StoredData.Score < PlayerSkinCost);
        buttonPlayerSkinThree.interactable = !((purchases?.IsPlayerSkinThreeBought ?? false) || _gameSettings.StoredData.Score < PlayerSkinCost);

        buttonEnemySkinOne.interactable = !((purchases?.IsEnemySkinOneBought ?? false) || _gameSettings.StoredData.Score < EnemySkinCost);
        buttonEnemySkinTwo.interactable = !((purchases?.IsEnemySkinTwoBought ?? false) || _gameSettings.StoredData.Score < EnemySkinCost);
        buttonEnemySkinThree.interactable = !((purchases?.IsEnemySkinThreeBought ?? false) || _gameSettings.StoredData.Score < EnemySkinCost);
    }
}