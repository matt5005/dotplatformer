using System.Linq;
using Audio;
using Entities.Enemy.Types;
using Entities.Player;
using RemoteConfigs;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Menus
{
    public class ShopAssistant : MonoBehaviour
    {
        [FormerlySerializedAs("PanelMain")] [SerializeField] public GameObject panelMain;
        [FormerlySerializedAs("PanelOptions")] [SerializeField] public GameObject panelOptions;
        [FormerlySerializedAs("PanelShop")] [SerializeField] public GameObject panelShop;
        [FormerlySerializedAs("PanelNewGame")] [SerializeField] public GameObject panelNewGame;
        [FormerlySerializedAs("PanelAbout")] [SerializeField] public GameObject panelAbout;

        private const int EnemySkinCost = 12500;
        private const int PlayerSkinCost = 15750;

        private GameSettings _gameSettings;
        private OptionsAssistant _optionsAssistant;

        [SerializeField] private Button buttonEnemySkinOne;
        [SerializeField] private Button buttonEnemySkinThree;
        [SerializeField] private Button buttonEnemySkinTwo;
        [SerializeField] private Button buttonPlayerSkinOne;
        [SerializeField] private Button buttonPlayerSkinThree;
        [SerializeField] private Button buttonPlayerSkinTwo;

        [SerializeField] private GameObject shopPanelCommercial;

        [SerializeField] private Text playerScore;

        public void BuyEnemySkinOne()
        {
            _gameSettings.SpendPoints(EnemySkinCost);
            if (_gameSettings?.StoredData != null)
            {
                _gameSettings.StoredData.Purchases.IsEnemySkinOneBought = true;
            }
            PlayerPrefs.SetInt(OptionsAssistant.EnemyWalkerSkinKey, 1);
            ProcessSkinBought();
            UpdateEnemyWalkerSkinInBackground();
        }

        public void BuyEnemySkinThree()
        {
            _gameSettings.SpendPoints(EnemySkinCost);
            if (_gameSettings?.StoredData != null)
            {
                _gameSettings.StoredData.Purchases.IsEnemySkinThreeBought = true;
            }
            PlayerPrefs.SetInt(OptionsAssistant.EnemyFlySkinKey, 1);
            ProcessSkinBought();
            UpdateEnemyFlyingSkinInBackground();
        }

        public void BuyEnemySkinTwo()
        {
            _gameSettings.SpendPoints(EnemySkinCost);
            if (_gameSettings?.StoredData != null)
            {
                _gameSettings.StoredData.Purchases.IsEnemySkinTwoBought = true;
            }
            PlayerPrefs.SetInt(OptionsAssistant.EnemyWalkerSkinKey, 2);
            ProcessSkinBought();
            UpdateEnemyWalkerSkinInBackground();
        }

        public void BuyPlayerSkinOne()
        {
            _gameSettings.SpendPoints(PlayerSkinCost);
            if (_gameSettings?.StoredData != null)
            {
                _gameSettings.StoredData.Purchases.IsPlayerSkinOneBought = true;
            }
            PlayerPrefs.SetInt(OptionsAssistant.PlayerSkinKey, 1);
            ProcessSkinBought();
            UpdatePlayerSkinInBackground();
        }

        public void BuyPlayerSkinThree()
        {
            _gameSettings.SpendPoints(PlayerSkinCost);
            if (_gameSettings?.StoredData != null)
            {
                _gameSettings.StoredData.Purchases.IsPlayerSkinThreeBought = true;
            }
            PlayerPrefs.SetInt(OptionsAssistant.PlayerSkinKey, 3);
            ProcessSkinBought();
            UpdatePlayerSkinInBackground();
        }

        public void BuyPlayerSkinTwo()
        {
            _gameSettings.SpendPoints(PlayerSkinCost);
            if (_gameSettings?.StoredData != null)
            {
                _gameSettings.StoredData.Purchases.IsPlayerSkinTwoBought = true;
            }
            PlayerPrefs.SetInt(OptionsAssistant.PlayerSkinKey, 2);
            ProcessSkinBought();
            UpdatePlayerSkinInBackground();
        }

        public void InvalidateButtons()
        {
            if (_gameSettings?.StoredData == null)
            {
                _gameSettings.LoadUserData();
            }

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
            if (playerScore != null)
            {
                playerScore.text = score.ToString();
            }
        }

        private void Start()
        {
            _gameSettings = FindAnyObjectByType<GameSettings>();
            _optionsAssistant = FindAnyObjectByType<OptionsAssistant>();

            InvalidateButtons();
            UpdateScoreText();
        }

        private void Awake()
        {
            RemoteConfigService.Instance.FetchCompleted += ConfigManagerFetchCompleted;
            RemoteConfigService.Instance.FetchConfigs(
                new Attributes.User(),
                new Attributes.Application());
        }

        private void OnDestroy()
        {
            RemoteConfigService.Instance.FetchCompleted -= ConfigManagerFetchCompleted;
        }

        private void ConfigManagerFetchCompleted(ConfigResponse obj)
        {
            var shouldDisplayAds = RemoteConfigService.Instance.appConfig.GetBool("DisplayAdsAndGetMoney", false);
            shopPanelCommercial.SetActive(shouldDisplayAds);
        }

        private void ProcessSkinBought()
        {
            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UIButton);

            _gameSettings.StoreUserData();
            InvalidateButtons();
            UpdateScoreText();

            _optionsAssistant.InvalidateSkinToggles();
        }

        private void UpdatePlayerSkinInBackground()
        {
            var player = FindAnyObjectByType<Player>();
            if (player != null)
            {
                player.UpdateSkin();
            }
        }

        private void UpdateEnemyWalkerSkinInBackground()
        {
            var enemies = FindObjectsByType<EnemyWalker>();
            if (enemies?.Any() ?? false)
            {
                foreach (var enemy in enemies)
                {
                    enemy.UpdateSkin();
                }
            }
        }

        private void UpdateEnemyFlyingSkinInBackground()
        {
            var enemies = FindObjectsByType<EnemyFlying>();
            if (enemies?.Any() ?? false)
            {
                foreach (var enemy in enemies)
                {
                    enemy.UpdateSkin();
                }
            }
        }
    }
}
