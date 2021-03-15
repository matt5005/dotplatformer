using Common;
using Menus;
using UnityEngine;

public class MenuMusicPlayer : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.Stop(NameConstants.Music.LoseTheme);
        AudioManager.Instance.Stop(NameConstants.Music.GameTheme);
        AudioManager.Instance.PlayMusic(NameConstants.Music.MenuTheme);

        if (!PlayerPrefs.HasKey(Options.IsMusicVolumeOnKey))
        {
            PlayerPrefs.SetInt(Options.IsMusicVolumeOnKey, 1);
        }

        if (!PlayerPrefs.HasKey(Options.MusicVolumeKey))
        {
            PlayerPrefs.SetInt(Options.MusicVolumeKey, 5);
        }

        if (!PlayerPrefs.HasKey(Options.AreSoundEffectsVolumeOnKey))
        {
            PlayerPrefs.SetInt(Options.AreSoundEffectsVolumeOnKey, 1);
        }

        if (!PlayerPrefs.HasKey(Options.SoundEffectsVolumeKey))
        {
            PlayerPrefs.SetInt(Options.SoundEffectsVolumeKey, 5);
        }
    }
}