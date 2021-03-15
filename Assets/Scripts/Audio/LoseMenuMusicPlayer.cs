using Common;
using UnityEngine;

public class LoseMenuMusicPlayer : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.Stop(NameConstants.Music.GameTheme);
        AudioManager.Instance.Stop(NameConstants.Music.MenuTheme);
        AudioManager.Instance.PlayMusic(NameConstants.Music.LoseTheme);
    }
}