using Assets.Scripts;
using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.Serialization;

namespace Common
{
    public class GameSettings : MonoBehaviour
    {
        private const string SaveGameFileName = "gamedata.save";

        [FormerlySerializedAs("IsMusicMute")] public bool isMusicMute;
        [FormerlySerializedAs("IsSoundEffectMute")] public bool isSoundEffectMute;
        [FormerlySerializedAs("MusicVolumeLevel")] public int musicVolumeLevel = 2;
        [FormerlySerializedAs("RestartToSceneIndex")] public int restartToSceneIndex = SceneIndexes.FirstLevel;
        [FormerlySerializedAs("SoundEffectsVolumeLevel")] public int soundEffectsVolumeLevel = 2;

        public SavedData StoredData { get; set; }

        private DateTime SettingsCreatedTime { get; } = DateTime.Now;

        public void UpdateSavedData()
        {
            var formatter = new BinaryFormatter();
            using (FileStream file = File.Create(Application.persistentDataPath + $"/{SaveGameFileName}"))
            {
                formatter.Serialize(file, StoredData);
            }
        }

        private SavedData LoadSavedData()
        {
            if (!File.Exists(Application.persistentDataPath + $"/{SaveGameFileName}"))
            {
                return null;
            }

            var formatter = new BinaryFormatter();
            using (FileStream file = File.Open(Application.persistentDataPath + $"/{SaveGameFileName}", FileMode.Open))
            {
                return (SavedData)formatter.Deserialize(file);
            }
        }

        internal void SpendPoints(int amount)
        {
            StoredData.Score -= amount;
            UpdateSavedData();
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
            var savedData = LoadSavedData();

            StoredData = savedData ?? new SavedData();
        }
    }
}