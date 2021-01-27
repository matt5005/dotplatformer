using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public int MusicVolumeLevel = 2;
    public int SoundEffectsVolumeLevel = 2;
    public bool IsMusicMute = false;
    public bool IsSoundEffectMute = false;

    private DateTime _settingsCreated = DateTime.Now;
    public DateTime SettingsCreatedTime => _settingsCreated;

    public int RstartToSceneIndex = SceneIndexes.FirstLevel;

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
