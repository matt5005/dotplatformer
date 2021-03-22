using UnityEngine;

namespace Assets.Scripts.Audio
{
    public class LoseMenuMusicPlayer : MonoBehaviour
    {
        private void Start()
        {
            AudioManager.Instance.Stop(Names.Music.GameTheme);
            AudioManager.Instance.Stop(Names.Music.MenuTheme);
            AudioManager.Instance.PlayMusic(Names.Music.LoseTheme);
        }
    }
}