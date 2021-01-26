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

    private int _currentVolumeSoundEffects = 2;
    private int _currentVolumeMusic = 2;

    private bool _isMusicMute = false;
    private bool _isSoundEffectMute = false;

    private void Start()
    {
        //TODO: replace local "current" values with GameSession global settings
        
        UpdateMusicMuteButton();
        UpdateMusicVolumeImage();
        UpdateSoundEffectsMuteButton();
        UpdateSoundEffectsVolumeImage();
    }

    #region SoundEffects

    public void SoundEffectsVolumeUp()
    {
        if (_currentVolumeSoundEffects < MaxVolumeLevel)
        {
            _currentVolumeSoundEffects++;
            UpdateSoundEffectsVolumeImage();
        }
    }

    public void SoundEffectsVolumeDown()
    {
        if (_currentVolumeSoundEffects > MinVolumeLevel)
        {
            _currentVolumeSoundEffects--;
            UpdateSoundEffectsVolumeImage();
        }
    }

    public void MuteSoundEffects()
    {
        _isSoundEffectMute = !_isSoundEffectMute;
        UpdateSoundEffectsMuteButton();
    }

    private void UpdateSoundEffectsMuteButton()
    {
        SoundEffectsMuteButton.image.sprite = _isSoundEffectMute ? SpriteSoundEffectsMute : SpriteSoundEffectsUnmute;
    }

    private void UpdateSoundEffectsVolumeImage()
    {
        ImageSoundEffectsVolumeLevel.sprite = VolumeLevels[_currentVolumeSoundEffects - 1];
    }

    #endregion

    #region Music

    public void MusicVolumeUp()
    {
        if (_currentVolumeMusic < MaxVolumeLevel)
        {
            _currentVolumeMusic++;
            UpdateMusicVolumeImage();
        }
    }

    public void MusicVolumeDown()
    {
        if (_currentVolumeMusic > MinVolumeLevel)
        {
            _currentVolumeMusic--;
            UpdateMusicVolumeImage();
        }
    }

    public void MuteMusic()
    {
        _isMusicMute = !_isMusicMute;
        UpdateMusicMuteButton();
    }

    private void UpdateMusicMuteButton()
    {
        MusicMuteButton.image.sprite = _isMusicMute ? SpriteMusicMute : SpriteMusicUnmute;
    }

    private void UpdateMusicVolumeImage()
    {
        ImageMusicVolumeLevel.sprite = VolumeLevels[_currentVolumeMusic - 1];
    }

    #endregion
}
