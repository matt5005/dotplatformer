using Common;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuMusicPlayer : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.Stop(NameConstants.Sounds.LoseTheme);
        AudioManager.Instance.Stop(NameConstants.Sounds.GameTheme);
        AudioManager.Instance.Play(NameConstants.Sounds.MenuTheme);
    }
}
