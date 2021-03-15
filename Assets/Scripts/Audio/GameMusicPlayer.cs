using Common;
using UnityEngine;

public class GameMusicPlayer : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.Stop(NameConstants.Music.LoseTheme);
        AudioManager.Instance.Stop(NameConstants.Music.MenuTheme);
        AudioManager.Instance.PlayMusic(NameConstants.Music.GameTheme);
    }
}