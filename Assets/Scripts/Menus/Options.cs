using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    private const int MinVolumeLevel = 1;
    private const int MaxVolumeLevel = 3;

    [SerializeField] private Sprite[] VolumeLevels = null;
    [SerializeField] private Sprite SpriteMusicMute = null;
    [SerializeField] private Sprite SpriteMusicUnmute = null;
    [SerializeField] private Sprite SpriteSoundEffectsMute = null;
    [SerializeField] private Sprite SpriteSoundEffectsUnmute = null;

    [SerializeField] private Button MusicMuteButton = null;
    [SerializeField] private Button SoundEffectsMuteButton = null;

    [SerializeField] private Image ImageMusicVolumeLevel = null;
    [SerializeField] private Image ImageSoundEffectsVolumeLevel = null;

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
        if (_gameSettings.SoundEffectsVolumeLevel < MaxVolumeLevel)
        {
            _gameSettings.SoundEffectsVolumeLevel++;
            UpdateSoundEffectsVolumeImage();
        }
    }

    public void SoundEffectsVolumeDown()
    {
        if (_gameSettings.SoundEffectsVolumeLevel > MinVolumeLevel)
        {
            _gameSettings.SoundEffectsVolumeLevel--;
            UpdateSoundEffectsVolumeImage();
        }
    }

    public void MuteSoundEffects()
    {
        _gameSettings.IsSoundEffectMute = !_gameSettings.IsSoundEffectMute;
        UpdateSoundEffectsMuteButton();
    }

    private void UpdateSoundEffectsMuteButton()
    {
        SoundEffectsMuteButton.image.sprite = _gameSettings.IsSoundEffectMute ? SpriteSoundEffectsMute : SpriteSoundEffectsUnmute;
    }

    private void UpdateSoundEffectsVolumeImage()
    {
        ImageSoundEffectsVolumeLevel.sprite = VolumeLevels[_gameSettings.SoundEffectsVolumeLevel - 1];
    }

    #endregion

    #region Music

    public void MusicVolumeUp()
    {
        if (_gameSettings.MusicVolumeLevel < MaxVolumeLevel)
        {
            _gameSettings.MusicVolumeLevel++;
            UpdateMusicVolumeImage();
        }
    }

    public void MusicVolumeDown()
    {
        if (_gameSettings.MusicVolumeLevel > MinVolumeLevel)
        {
            _gameSettings.MusicVolumeLevel--;
            UpdateMusicVolumeImage();
        }
    }

    public void MuteMusic()
    {
        _gameSettings.IsMusicMute = !_gameSettings.IsMusicMute;
        UpdateMusicMuteButton();
    }

    private void UpdateMusicMuteButton()
    {
        MusicMuteButton.image.sprite = _gameSettings.IsMusicMute ? SpriteMusicMute : SpriteMusicUnmute;
    }

    private void UpdateMusicVolumeImage()
    {
        ImageMusicVolumeLevel.sprite = VolumeLevels[_gameSettings.MusicVolumeLevel - 1];
    }

    #endregion
}
