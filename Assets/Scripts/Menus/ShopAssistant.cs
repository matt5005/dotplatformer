using Common;
using UnityEngine;
using UnityEngine.UI;

public class ShopAssistant : MonoBehaviour
{
    [SerializeField] public int AdvertismentMoneyBoostMax = 500;
    [SerializeField] public int AdvertismentMoneyBoostMin = 10;

    [SerializeField] public GameObject PanelMain;
    [SerializeField] public GameObject PanelOptions;
    [SerializeField] public GameObject PanelShop;

    private const int EnemySkinCost = 12500;
    private const int PlayerSkinCost = 15750;

    private GameSettings _gameSettings;

    [SerializeField] private Button buttonEnemySkinOne;
    [SerializeField] private Button buttonEnemySkinThree;
    [SerializeField] private Button buttonEnemySkinTwo;
    [SerializeField] private Button buttonPlayerSkinOne;
    [SerializeField] private Button buttonPlayerSkinThree;
    [SerializeField] private Button buttonPlayerSkinTwo;

    [SerializeField] private Text playerScore;

    public void BuyEnemySkinOne()
    {
        _gameSettings.SpendPoints(EnemySkinCost);
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsEnemySkinOneBought = true;
        }
        _gameSettings.UpdateSavedData();
        InvalidateButtons();
        UpdateScoreText();
    }

    public void BuyEnemySkinThree()
    {
        _gameSettings.SpendPoints(EnemySkinCost);
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsEnemySkinThreeBought = true;
        }
        _gameSettings.UpdateSavedData();
        InvalidateButtons();
        UpdateScoreText();
    }

    public void BuyEnemySkinTwo()
    {
        _gameSettings.SpendPoints(EnemySkinCost);
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsEnemySkinTwoBought = true;
        }
        _gameSettings.UpdateSavedData();
        InvalidateButtons();
        UpdateScoreText();
    }

    public void BuyPlayerSkinOne()
    {
        _gameSettings.SpendPoints(PlayerSkinCost);
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsPlayerSkinOneBought = true;
        }
        _gameSettings.UpdateSavedData();
        InvalidateButtons();
        UpdateScoreText();
    }

    public void BuyPlayerSkinThree()
    {
        _gameSettings.SpendPoints(PlayerSkinCost);
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsPlayerSkinThreeBought = true;
        }
        _gameSettings.UpdateSavedData();
        InvalidateButtons();
        UpdateScoreText();
    }

    public void BuyPlayerSkinTwo()
    {
        _gameSettings.SpendPoints(PlayerSkinCost);
        if (_gameSettings?.StoredData != null)
        {
            _gameSettings.StoredData.Purchases.IsPlayerSkinTwoBought = true;
        }
        _gameSettings.UpdateSavedData();
        InvalidateButtons();
        UpdateScoreText();
    }

    public void InvalidateButtons()
    {
        var isEnoughMoneyForEnemySkin = _gameSettings.StoredData.Score >= EnemySkinCost;
        buttonEnemySkinOne.interactable = !((_gameSettings.StoredData?.Purchases.IsEnemySkinOneBought ?? false) || !isEnoughMoneyForEnemySkin);
        buttonEnemySkinTwo.interactable = !((_gameSettings.StoredData?.Purchases.IsEnemySkinTwoBought ?? false) || !isEnoughMoneyForEnemySkin);
        buttonEnemySkinThree.interactable = !((_gameSettings.StoredData?.Purchases.IsEnemySkinThreeBought ?? false) || !isEnoughMoneyForEnemySkin);

        var isEnoughMoneyForPlayerSkin = _gameSettings.StoredData.Score >= PlayerSkinCost;
        buttonPlayerSkinOne.interactable = !((_gameSettings.StoredData?.Purchases.IsPlayerSkinOneBought ?? false) || !isEnoughMoneyForPlayerSkin);
        buttonPlayerSkinTwo.interactable = !((_gameSettings.StoredData?.Purchases.IsPlayerSkinTwoBought ?? false) || !isEnoughMoneyForPlayerSkin);
        buttonPlayerSkinThree.interactable = !((_gameSettings.StoredData?.Purchases.IsPlayerSkinThreeBought ?? false) || !isEnoughMoneyForPlayerSkin);
    }

    public void UpdateScoreText()
    {
        var score = _gameSettings.StoredData.Score;
        playerScore.text = score.ToString();
    }

    private void Start()
    {
        _gameSettings = FindObjectOfType<GameSettings>();

        InvalidateButtons();
        UpdateScoreText();
    }
}