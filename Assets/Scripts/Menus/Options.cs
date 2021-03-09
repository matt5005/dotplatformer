using Common;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Menus
{
    public class Options : MonoBehaviour
    {
        private const string IsMusicVolumeOnKey = "IsMusicVolumeOn";
        private const string MusicVolumeKey = "MusicVolume";
        private const string IsSoundEffectsVolumeOnKey = "IsSoundEffectsVolumeOn";
        private const string SoundEffectsVolumeKey = "SoundEffectsVolume";

        public void MusicVolumeChanged(Slider slider)
        {
            var volume = (int)slider.value;
            PlayerPrefs.SetInt(IsMusicVolumeOnKey, volume);
            Debug.Log($"Music volume: {volume}");
        }

        public void MusicVolumeChecked(Toggle toggle)
        {
            var isMusicOn = toggle.isOn ? 1 : 0;
            PlayerPrefs.SetInt(MusicVolumeKey, isMusicOn);
            Debug.Log($"Music is {(toggle.isOn ? "on" : "off")}");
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
            PlayerPrefs.SetInt(IsSoundEffectsVolumeOnKey, isSoundOn);
            Debug.Log($"Sound effects are {(toggle.isOn ? "on" : "off")}");
        }
    }
}
