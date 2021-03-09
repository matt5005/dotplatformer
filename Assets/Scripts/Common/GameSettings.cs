using Assets.Scripts;
using System;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.Serialization;

namespace Common
{
    public class GameSettings : MonoBehaviour
    {
        [FormerlySerializedAs("IsMusicMute")] public bool isMusicMute;
        [FormerlySerializedAs("IsSoundEffectMute")] public bool isSoundEffectMute;
        [FormerlySerializedAs("MusicVolumeLevel")] public int musicVolumeLevel = 2;
        [FormerlySerializedAs("RestartToSceneIndex")] public int restartToSceneIndex = SceneIndexes.FirstLevel;
        [FormerlySerializedAs("SoundEffectsVolumeLevel")] public int soundEffectsVolumeLevel = 2;

        public SavedData SavedData { get; set; }

        private DateTime SettingsCreatedTime { get; } = DateTime.Now;
        private Mutex _mutex = new Mutex();

        public void UpdateSavedData()
        {
            //TODO: save data

        }

        private void Awake()
        {
            var gameSettings = FindObjectsOfType<GameSettings>();
            if (gameSettings.Length > 1)
            {
                var minDate = gameSettings.Min(x => x.SettingsCreatedTime);
                foreach (var settings in gameSettings)
                {
                    if (settings.SettingsCreatedTime != minDate)
                    {
                        Destroy(gameObject);
                    }
                }
            }
            else
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void Start()
        {
            //TODO: get saved data
            SavedData = new SavedData
            {
                GamesPlayed = 5,
                Score = 5000,
                Purchases = new ShopPurchases
                {
                    IsPlayerSkinOneBought = true,
                    IsEnemySkinThreeBought = true
                }
            };

            var session = FindObjectOfType<GameSession>();
            if (session != null)
            {
                session.SetTotalScore(SavedData.Score);
            }
        }
    }
}