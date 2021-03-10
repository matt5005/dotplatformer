using Common;
using UnityEngine;
using UnityEngine.UI;

public class OptionsAssistant : MonoBehaviour
{
    public const string PlayerSkinKey = "PlayerSkin";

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
        UpdateStoredUserSkinPreferences();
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

        //enemySkinWalkerZeroToggle.interactable = true;
        //enemySkinWalkerOneToggle.interactable = purchases.IsEnemySkinOneBought;
        //enemySkinWalkerTwoToggle.interactable = purchases.IsEnemySkinTwoBought;

        //enemySkinFlyZeroToggle.interactable = true;
        //enemySkinFlyOneToggle.interactable = purchases.IsEnemySkinThreeBought;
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

        UpdateStoredUserSkinPreferences();
    }

    private void UpdateStoredUserSkinPreferences()
    {
        var playerSkinId = playerSkinZeroToggle.isOn ? 0 : playerSkinOneToggle.isOn ? 1 : playerSkinTwoToggle.isOn ? 2 : playerSkinThreeToggle.isOn ? 3 : 0;
        PlayerPrefs.SetInt(PlayerSkinKey, playerSkinId);
    }
}