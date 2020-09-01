using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private void SetUpSingleton()
    {
        var numberOfMusicPlayers = FindObjectsOfType(GetType()).Length;
        if (numberOfMusicPlayers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Awake()
    {
        SetUpSingleton();
    }

    private void Update()
    {

    }
}
