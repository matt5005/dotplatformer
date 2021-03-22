using UnityEngine;

namespace Assets.Scripts.Audio
{
    public class GameMusicPlayer : MonoBehaviour
    {
        private void Start()
        {
            AudioManager.Instance.Stop(Names.Music.LoseTheme);
            AudioManager.Instance.Stop(Names.Music.MenuTheme);
            AudioManager.Instance.PlayMusic(Names.Music.GameTheme);
        }
    }
}