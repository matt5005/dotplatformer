using Common;
using UnityEngine;

public class GameMusicPlayer : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.Stop(NameConstants.Sounds.LoseTheme);
        AudioManager.Instance.Stop(NameConstants.Sounds.MenuTheme);
        AudioManager.Instance.Play(NameConstants.Sounds.GameTheme);
    }
}