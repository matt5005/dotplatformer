using Common;
using UnityEngine;

public class LoseMenuMusicPlayer : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.Stop(NameConstants.Sounds.GameTheme);
        AudioManager.Instance.Stop(NameConstants.Sounds.MenuTheme);
        AudioManager.Instance.Play(NameConstants.Sounds.LoseTheme);
    }
}