using System;
using Menus;
using UnityEngine;
using UnityEngine.Serialization;
using static System.String;

namespace Audio
{
    public class AudioManager : MonoBehaviour
    {
        private const int DefaultMusicVolume = 5;
        private const int DefaultSoundEffectsVolume = 2;

        public static AudioManager Instance;

        [FormerlySerializedAs("Sounds")] public Sound[] sounds;

        public void ChangeVolume(string soundName, float volume)
        {
            var sound = Array.Find(sounds, s => Compare(s.name, soundName, StringComparison.Ordinal) == 0);
            if (sound == null)
            {
                Debug.LogWarning($"Sound '{soundName}' not found in the Audio Manager");
                return;
            }

            sound.source.volume = volume;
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
            var sound = Array.Find(sounds, s => Compare(s.name, soundName, StringComparison.Ordinal) == 0);
            if (sound == null)
            {
                Debug.LogWarning($"Sound '{soundName}' not found in the Audio Manager");
                return;
            }

            sound.source.Stop();
        }

        private void Awake()
        {
            Instantiate();

            foreach (var sound in sounds)
            {
                sound.source = gameObject.AddComponent<AudioSource>();
                sound.source.clip = sound.clip;
                sound.source.pitch = sound.pitch;
                sound.source.loop = sound.isLooped;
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

            var sound = Array.Find(sounds, s => Compare(s.name, soundName, StringComparison.Ordinal) == 0);
            if (sound == null)
            {
                Debug.LogWarning($"Sound '{soundName}' not found in the Audio Manager");
                return;
            }

            if (sound.source.isPlaying)
            {
                return;
            }

            var isMusicSet = volumeKey == Options.MusicVolumeKey;
            float volume = (PlayerPrefs.HasKey(volumeKey) ? PlayerPrefs.GetInt(volumeKey) : isMusicSet ? DefaultMusicVolume : DefaultSoundEffectsVolume) / 10f;
            sound.source.volume = volume;
            sound.source.Play();
        }
    }
}