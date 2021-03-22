using Assets.Scripts.Menus;
using UnityEngine;

namespace Assets.Scripts.Audio
{
    public class MenuMusicPlayer : MonoBehaviour
    {
        private void Start()
        {
            AudioManager.Instance.Stop(Names.Music.LoseTheme);
            AudioManager.Instance.Stop(Names.Music.GameTheme);
            AudioManager.Instance.PlayMusic(Names.Music.MenuTheme);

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
}