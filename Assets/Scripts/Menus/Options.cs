using Common;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Menus
{
    public class Options : MonoBehaviour
    {
        private const int MinVolumeLevel = 1;
        private const int MaxVolumeLevel = 3;

        [FormerlySerializedAs("VolumeLevels")] [SerializeField] private Sprite[] volumeLevels = null;
        [FormerlySerializedAs("SpriteMusicMute")] [SerializeField] private Sprite spriteMusicMute = null;
        [FormerlySerializedAs("SpriteMusicUnmute")] [SerializeField] private Sprite spriteMusicUnmute = null;
        [FormerlySerializedAs("SpriteSoundEffectsMute")] [SerializeField] private Sprite spriteSoundEffectsMute = null;
        [FormerlySerializedAs("SpriteSoundEffectsUnmute")] [SerializeField] private Sprite spriteSoundEffectsUnmute = null;

        [FormerlySerializedAs("MusicMuteButton")] [SerializeField] private Button musicMuteButton = null;
        [FormerlySerializedAs("SoundEffectsMuteButton")] [SerializeField] private Button soundEffectsMuteButton = null;

        [FormerlySerializedAs("ImageMusicVolumeLevel")] [SerializeField] private Image imageMusicVolumeLevel = null;
        [FormerlySerializedAs("ImageSoundEffectsVolumeLevel")] [SerializeField] private Image imageSoundEffectsVolumeLevel = null;

        private GameSettings _gameSettings = null;

        private void Awake()
        {
            _gameSettings = FindObjectOfType<GameSettings>();

            UpdateMusicMuteButton();
            UpdateMusicVolumeImage();
            UpdateSoundEffectsMuteButton();
            UpdateSoundEffectsVolumeImage();
        }

        #region SoundEffects

        public void SoundEffectsVolumeUp()
        {
            if (_gameSettings.soundEffectsVolumeLevel < MaxVolumeLevel)
            {
                _gameSettings.soundEffectsVolumeLevel++;
                UpdateSoundEffectsVolumeImage();
            }
        }

        public void SoundEffectsVolumeDown()
        {
            if (_gameSettings.soundEffectsVolumeLevel > MinVolumeLevel)
            {
                _gameSettings.soundEffectsVolumeLevel--;
                UpdateSoundEffectsVolumeImage();
            }
        }

        public void MuteSoundEffects()
        {
            _gameSettings.isSoundEffectMute = !_gameSettings.isSoundEffectMute;
            UpdateSoundEffectsMuteButton();
        }

        private void UpdateSoundEffectsMuteButton()
        {
            soundEffectsMuteButton.image.sprite = _gameSettings.isSoundEffectMute ? spriteSoundEffectsMute : spriteSoundEffectsUnmute;
        }

        private void UpdateSoundEffectsVolumeImage()
        {
            imageSoundEffectsVolumeLevel.sprite = volumeLevels[_gameSettings.soundEffectsVolumeLevel - 1];
        }

        #endregion

        #region Music

        public void MusicVolumeUp()
        {
            if (_gameSettings.musicVolumeLevel < MaxVolumeLevel)
            {
                _gameSettings.musicVolumeLevel++;
                UpdateMusicVolumeImage();
            }
        }

        public void MusicVolumeDown()
        {
            if (_gameSettings.musicVolumeLevel > MinVolumeLevel)
            {
                _gameSettings.musicVolumeLevel--;
                UpdateMusicVolumeImage();
            }
        }

        public void MuteMusic()
        {
            _gameSettings.isMusicMute = !_gameSettings.isMusicMute;
            UpdateMusicMuteButton();
        }

        private void UpdateMusicMuteButton()
        {
            musicMuteButton.image.sprite = _gameSettings.isMusicMute ? spriteMusicMute : spriteMusicUnmute;
        }

        private void UpdateMusicVolumeImage()
        {
            imageMusicVolumeLevel.sprite = volumeLevels[_gameSettings.musicVolumeLevel - 1];
        }

        #endregion
    }
}
