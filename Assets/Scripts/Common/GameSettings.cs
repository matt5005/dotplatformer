using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace Common
{
    public class GameSettings : MonoBehaviour
    {
        [FormerlySerializedAs("MusicVolumeLevel")] public int musicVolumeLevel = 2;
        [FormerlySerializedAs("SoundEffectsVolumeLevel")] public int soundEffectsVolumeLevel = 2;
        [FormerlySerializedAs("IsMusicMute")] public bool isMusicMute = false;
        [FormerlySerializedAs("IsSoundEffectMute")] public bool isSoundEffectMute = false;

        private DateTime _settingsCreated = DateTime.Now;
        public DateTime SettingsCreatedTime => _settingsCreated;

        [FormerlySerializedAs("RstartToSceneIndex")] public int rstartToSceneIndex = SceneIndexes.FirstLevel;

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
    }
}
