using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Audio
{
    [Serializable]
    public class Sound
    {
        [FormerlySerializedAs("Clip")] public AudioClip clip;

        [FormerlySerializedAs("IsLooped")] public bool isLooped;

        [FormerlySerializedAs("Name")] public string name;

        [FormerlySerializedAs("Pitch")] [Range(0.1f, 3f)]
        public float pitch = 1f;

        [FormerlySerializedAs("Source")] [HideInInspector]
        public AudioSource source;
    }
}