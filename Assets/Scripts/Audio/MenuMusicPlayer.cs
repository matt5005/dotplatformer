using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuMusicPlayer : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.Stop(NameConstants.Music.LoseTheme);
        AudioManager.Instance.Stop(NameConstants.Music.GameTheme);
        AudioManager.Instance.PlayMusic(NameConstants.Music.MenuTheme);
    }
}
