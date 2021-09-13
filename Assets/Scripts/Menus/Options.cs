using Assets.Scripts.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Menus
{
    public class Options : MonoBehaviour
    {
        public const string IsMusicVolumeOnKey = "IsMusicVolumeOn";
        public const string MusicVolumeKey = "VolumeSetForMusic";
        public const string AreSoundEffectsVolumeOnKey = "IsSoundEffectsVolumeOn";
        public const string SoundEffectsVolumeKey = "VolumeSetForSoundEffects";

        [SerializeField]
        private Slider MusicSlider;

        [SerializeField]
        private Toggle MusicToggle;

        [SerializeField]
        private Slider SoundEffectsSlider;

        [SerializeField]
        private Toggle SoundEffectsToggle;

        private void Start()
        {
            var isMusicMuteKey = PlayerPrefs.HasKey(IsMusicVolumeOnKey);
            MusicToggle.isOn = !isMusicMuteKey || PlayerPrefs.GetInt(IsMusicVolumeOnKey) == 1;

            if (!isMusicMuteKey)
            {
                var isMute = MusicToggle.isOn ? 1 : 0;
                PlayerPrefs.SetInt(IsMusicVolumeOnKey, isMute);
            }

            var isMusicVolumeKey = PlayerPrefs.HasKey(MusicVolumeKey);
            if (isMusicVolumeKey)
            {
                MusicSlider.value = PlayerPrefs.GetInt(MusicVolumeKey);
            }
            else
            {
                PlayerPrefs.SetInt(MusicVolumeKey, (int)MusicSlider.value);
            }

            var areSoundEffectsMuteKey = PlayerPrefs.HasKey(AreSoundEffectsVolumeOnKey);
            SoundEffectsToggle.isOn = !areSoundEffectsMuteKey || PlayerPrefs.GetInt(AreSoundEffectsVolumeOnKey) == 1;

            if (!areSoundEffectsMuteKey)
            {
                var isMute = SoundEffectsToggle.isOn ? 1 : 0;
                PlayerPrefs.SetInt(AreSoundEffectsVolumeOnKey, isMute);
            }

            var isSoundEffectsVolumeKey = PlayerPrefs.HasKey(SoundEffectsVolumeKey);
            if (isSoundEffectsVolumeKey)
            {
                SoundEffectsSlider.value = PlayerPrefs.GetInt(SoundEffectsVolumeKey);
            }
            else
            {
                PlayerPrefs.SetInt(SoundEffectsVolumeKey, (int)SoundEffectsSlider.value);
            }
        }

        public void MusicVolumeChanged(Slider slider)
        {
            var volume = (int)slider.value;
            PlayerPrefs.SetInt(MusicVolumeKey, volume);
            Debug.Log($"Music volume: {volume}");

            AudioManager.Instance.ChangeVolume(Names.Music.MenuTheme, volume / 10f);
        }

        public void MusicVolumeChecked(Toggle toggle)
        {
            var isMusicOn = toggle.isOn ? 1 : 0;
            PlayerPrefs.SetInt(IsMusicVolumeOnKey, isMusicOn);
            Debug.Log($"Music is {(toggle.isOn ? "on" : "off")}");

            if (toggle.isOn)
            {
                AudioManager.Instance.PlayMusic(Names.Music.MenuTheme);
            }
            else
            {
                AudioManager.Instance.Stop(Names.Music.MenuTheme);
            }

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Toggle);
        }

        public void SoundEffectsVolumeChanged(Slider slider)
        {
            var volume = (int)slider.value;
            PlayerPrefs.SetInt(SoundEffectsVolumeKey, volume);
            Debug.Log($"Sound effects volume: {volume}");
        }

        public void SoundEffectsVolumeChecked(Toggle toggle)
        {
            var isSoundOn = toggle.isOn ? 1 : 0;
            PlayerPrefs.SetInt(AreSoundEffectsVolumeOnKey, isSoundOn);
            Debug.Log($"Sound effects are {(toggle.isOn ? "on" : "off")}");

            AudioManager.Instance.PlaySoundEffect(Names.Sounds.UI_Toggle);
        }

        private void OnEnable()
        {
            var assistant = FindObjectOfType<OptionsAssistant>();
            if (assistant != null)
            {
                assistant.UpdateSelectionFromUserPrefs();
            }
        }
    }
}