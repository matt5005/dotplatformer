using Assets.Scripts.Menus;
using System;
using UnityEngine;

namespace Assets.Scripts.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public const int DefaultMusicVolume = 5;
        public const int DefaultSoundEffectsVolume = 2;

        public static AudioManager Instance;

        public Sound[] Sounds;

        public void ChangeVolume(string soundName, float volume)
        {
            var sound = Array.Find(Sounds, s => s.Name.CompareTo(soundName) == 0);
            if (sound == null)
            {
                Debug.LogWarning($"Sound '{soundName}' not found in the Audio Manager");
                return;
            }

            sound.Source.volume = volume;
        }

        public void PlayMusic(string soundName)
        {
            Play(soundName, Options.MusicVolumeKey, Options.IsMusicVolumeOnKey);
        }

        public void PlaySoundEffect(string soundName)
        {
            Play(soundName, Options.SoundEffectsVolumeKey, Options.AreSoundEffectsVolumeOnKey);
        }

        public void Stop(string soundName)
        {
            var sound = Array.Find(Sounds, s => s.Name.CompareTo(soundName) == 0);
            if (sound == null)
            {
                Debug.LogWarning($"Sound '{soundName}' not found in the Audio Manager");
                return;
            }

            sound.Source.Stop();
        }

        private void Awake()
        {
            Instantiate();

            foreach (var sound in Sounds)
            {
                sound.Source = gameObject.AddComponent<AudioSource>();
                sound.Source.clip = sound.Clip;
                sound.Source.pitch = sound.Pitch;
                sound.Source.loop = sound.IsLooped;
            }
        }

        private void Instantiate()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
            DontDestroyOnLoad(gameObject);
        }

        private void Play(string soundName, string volumeKey, string muteKey)
        {
            if (PlayerPrefs.HasKey(muteKey) && PlayerPrefs.GetInt(muteKey) == 0)
            {
                return;
            }

            var sound = Array.Find(Sounds, s => s.Name.CompareTo(soundName) == 0);
            if (sound == null)
            {
                Debug.LogWarning($"Sound '{soundName}' not found in the Audio Manager");
                return;
            }

            if (sound.Source.isPlaying)
            {
                return;
            }

            var isMusicSet = volumeKey == Options.MusicVolumeKey;
            float volume = (PlayerPrefs.HasKey(volumeKey) ? PlayerPrefs.GetInt(volumeKey) : isMusicSet ? DefaultMusicVolume : DefaultSoundEffectsVolume) / 10f;
            sound.Source.volume = volume;
            sound.Source.Play();
        }
    }
}