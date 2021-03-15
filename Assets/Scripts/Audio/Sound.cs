using System;
using UnityEngine;

namespace Assets.Scripts.Audio
{
    [Serializable]
    public class Sound
    {
        public AudioClip Clip;

        public bool IsLooped;

        public string Name;

        [Range(0.1f, 3f)]
        public float Pitch = 1f;

        [HideInInspector]
        public AudioSource Source;
    }
}