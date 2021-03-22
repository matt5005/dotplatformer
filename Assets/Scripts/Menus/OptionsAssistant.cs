using Assets.Scripts.Audio;
using Assets.Scripts.Entities.Player;
using Entities.Enemy.Types;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Menus
{
    public class OptionsAssistant : MonoBehaviour
    {
        public const string PlayerSkinKey = "PlayerSkin";
        public const string EnemyWalkerSkinKey = "EnemyWalkerSkin";
        public const string EnemyFlySkinKey = "EnemyFlySkin";

        [SerializeField] private Toggle playerSkinZeroToggle;
        [SerializeField] private Toggle playerSkinOneToggle;
        [SerializeField] private Toggle playerSkinTwoToggle;
        [SerializeField] private Toggle playerSkinThreeToggle;

        [SerializeField] private Toggle enemySkinWalkerZeroToggle;
        [SerializeField] private Toggle enemySkinWalkerOneToggle;
        [SerializeField] private Toggle enemySkinWalkerTwoToggle;

        [SerializeField] private Toggle enemySkinFlyZeroToggle;
        [SerializeField] private Toggle enemySkinFlyOneToggle;

        private GameSettings _gameSettings;
        private bool _isLockOn = false;

        private void Start()
        {
            _gameSettings = FindObjectOfType<GameSettings>();
            InvalidateSkinToggles();
            UpdateSelectionFromUserPrefs();
        }

        private void UpdateSelectionFromUserPrefs()
        {
            var enemyWalkerSkin = PlayerPrefs.GetInt(EnemyWalkerSkinKey);
            enemySkinWalkerOneToggle.isOn = enemyWalkerSkin == 1;
            enemySkinWalkerTwoToggle.isOn = enemyWalkerSkin == 2;
            enemySkinWalkerZeroToggle.isOn = !enemySkinWalkerOneToggle.isOn && !enemySkinWalkerTwoToggle.isOn;

            var enemyFlySkin = PlayerPrefs.GetInt(EnemyFlySkinKey);
            enemySkinFlyOneToggle.isOn = enemyFlySkin == 1;
            enemySkinFlyZeroToggle.isOn = !enemySkinFlyOneToggle.isOn;

            var playerSkin = PlayerPrefs.GetInt(PlayerSkinKey);
            playerSkinOneToggle.isOn = playerSkin == 1;
            playerSkinTwoToggle.isOn = playerSkin == 2;
            playerSkinThreeToggle.isOn = playerSkin == 3;
            playerSkinZeroToggle.isOn = !playerSkinOneToggle.isOn && !playerSkinTwoToggle.isOn && !playerSkinThreeToggle.isOn;
        }

        public void InvalidateSkinToggles()
        {
            var purchases = _gameSettings.GetStoredData()?.Purchases;
            if (purchases == null)
            {
                Debug.Log("Could not load purchases data");
                return;
            }

            playerSkinZeroToggle.interactable = true;
            playerSkinOneToggle.interactable = purchases.IsPlayerSkinOneBought;
            playerSkinTwoToggle.interactable = purchases.IsPlayerSkinTwoBought;
            playerSkinThreeToggle.interactable = purchases.IsPlayerSkinThreeBought;

            enemySkinWalkerZeroToggle.interactable = true;
            enemySkinWalkerOneToggle.interactable = purchases.IsEnemySkinOneBought;
            enemySkinWalkerTwoToggle.interactable = purchases.IsEnemySkinTwoBought;

            enemySkinFlyZeroToggle.interactable = true;
            enemySkinFlyOneToggle.interactable = purchases.IsEnemySkinThreeBought;
        }

        public void EnemyFlySkinToggleChanged(Toggle skinToggle)
        {
            if (_isLockOn)
            {
                return;
            }

            if (!enemySkinFlyZeroToggle.isOn && !enemySkinFlyOneToggle.isOn)
            {
                skinToggle.isOn = true;
                return;
            }

            _isLockOn = true;
            enemySkinFlyZeroToggle.isOn = enemySkinFlyOneToggle.isOn = false;
            skinToggle.isOn = true;
            _isLockOn = false;

            UpdateStoredEnemyFlySkinPreferences();

            var enemies = FindObjectsOfType<EnemyFlying>();
            if (enemies?.Any() ?? false)
            {
                foreach (var enemy in enemies)
                {
                    enemy.UpdateSkin();
                }
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Toggle);
        }

        public void EnemyWalkerSkinToggleChanged(Toggle skinToggle)
        {
            if (_isLockOn)
            {
                return;
            }

            if (!enemySkinWalkerZeroToggle.isOn && !enemySkinWalkerOneToggle.isOn && !enemySkinWalkerTwoToggle.isOn)
            {
                skinToggle.isOn = true;
                return;
            }

            _isLockOn = true;
            enemySkinWalkerZeroToggle.isOn = enemySkinWalkerOneToggle.isOn = enemySkinWalkerTwoToggle.isOn = false;
            skinToggle.isOn = true;
            _isLockOn = false;

            UpdateStoredEnemyWalkerSkinPreferences();

            var enemies = FindObjectsOfType<EnemyWalker>();
            if (enemies?.Any() ?? false)
            {
                foreach (var enemy in enemies)
                {
                    enemy.UpdateSkin();
                }
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Toggle);
        }

        public void PlayerSkinToggleChenged(Toggle skinToggle)
        {
            if (_isLockOn)
            {
                return;
            }

            if (!playerSkinZeroToggle.isOn && !playerSkinOneToggle.isOn && !playerSkinTwoToggle.isOn && !playerSkinThreeToggle.isOn)
            {
                skinToggle.isOn = true;
                return;
            }

            _isLockOn = true;
            playerSkinZeroToggle.isOn = playerSkinOneToggle.isOn = playerSkinTwoToggle.isOn = playerSkinThreeToggle.isOn = false;
            skinToggle.isOn = true;
            _isLockOn = false;

            UpdateStoredPlayerSkinPreferences();

            var player = FindObjectOfType<Player>();
            if (player != null)
            {
                player.UpdateSkin();
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Toggle);
        }

        private void UpdateStoredEnemyWalkerSkinPreferences()
        {
            var enemySkinId = enemySkinWalkerZeroToggle.isOn ? 0 : enemySkinWalkerOneToggle.isOn ? 1 : enemySkinWalkerTwoToggle.isOn ? 2 : 0;
            PlayerPrefs.SetInt(EnemyWalkerSkinKey, enemySkinId);
        }

        private void UpdateStoredEnemyFlySkinPreferences()
        {
            var enemySkinId = enemySkinFlyZeroToggle.isOn ? 0 : enemySkinFlyOneToggle.isOn ? 1 : 0;
            PlayerPrefs.SetInt(EnemyFlySkinKey, enemySkinId);
        }

        private void UpdateStoredPlayerSkinPreferences()
        {
            var playerSkinId = playerSkinZeroToggle.isOn ? 0 : playerSkinOneToggle.isOn ? 1 : playerSkinTwoToggle.isOn ? 2 : playerSkinThreeToggle.isOn ? 3 : 0;
            PlayerPrefs.SetInt(PlayerSkinKey, playerSkinId);
        }
    }
}