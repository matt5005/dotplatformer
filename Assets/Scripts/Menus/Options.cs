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

    #region SoundEffects

    public void SoundEffectsVolumeUp()
    {
        if (_currentVolumeSoundEffects < MaxVolumeLevel)
        {
            _currentVolumeSoundEffects++;
            SoundEffectsVolumeImageUpdate();
        }
    }

    public void SoundEffectsVolumeDown()
    {
        if (_currentVolumeSoundEffects > MinVolumeLevel)
        {
            _currentVolumeSoundEffects--;
            SoundEffectsVolumeImageUpdate();
        }
    }

    public void MuteSoundEffects()
    {
        _isSoundEffectMute = !_isSoundEffectMute;
        SoundEffectsMuteButton.image.sprite = _isSoundEffectMute ? SpriteSoundEffectsMute : SpriteSoundEffectsUnmute;
    }

    private void SoundEffectsVolumeImageUpdate()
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
            MusicVolumeImageUpdate();
        }
    }

    public void MusicVolumeDown()
    {
        if (_currentVolumeMusic > MinVolumeLevel)
        {
            _currentVolumeMusic--;
            MusicVolumeImageUpdate();
        }
    }

    public void MuteMusic()
    {
        _isMusicMute = !_isMusicMute;
        MusicMuteButton.image.sprite = _isMusicMute ? SpriteMusicMute : SpriteMusicUnmute;
    }

    private void MusicVolumeImageUpdate()
    {
        ImageMusicVolumeLevel.sprite = VolumeLevels[_currentVolumeMusic - 1];
    }

    #endregion
}
