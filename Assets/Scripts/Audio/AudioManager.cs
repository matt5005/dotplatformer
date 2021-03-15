using Assets.Scripts.Audio;
using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public Sound[] Sounds;

    public void Play(string soundName)
    {
        var sound = Array.Find(Sounds, s => s.Name.CompareTo(soundName) == 0);
        if (sound == null)
        {
            Debug.LogWarning($"Sound '{soundName}' not found in the Audio Manager");
            return;
        }

        sound.Source.volume = 1f;
        sound.Source.Play();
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
}