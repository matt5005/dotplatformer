using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Range(1f, 5f)]
    [SerializeField]
    private float LoadLevelDelay = 2f;

    [Range(0.1f, 1f)]
    [SerializeField]
    private float SlowmotionFactor = 0.9f;

    [Header("Player")]
    [SerializeField]
    private Player Player = null;

    [Range(0f, 3f)]
    [SerializeField]
    private float PlayerFreezeDelay = 1f;

    [Header("SFX")]
    [SerializeField]
    private AudioClip[] WinLevelSoundEffects = null;

    [Header("VFX")]
    [SerializeField]
    private GameObject WinLevelParticleEffect = null;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var gameSession = FindObjectOfType<GameSession>();
        var isMute = gameSession?.AreSoundEffectsMute ?? false;

        if (!isMute && WinLevelSoundEffects != null && WinLevelSoundEffects.Length > 0)
        {
            var clip = WinLevelSoundEffects[UnityEngine.Random.Range(0, WinLevelSoundEffects.Length)];
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }

        SpawnParticleEffect();
        StartCoroutine(LoadNextLevel());
        StartCoroutine(FreezePlayerAndWin());
    }

    private void SpawnParticleEffect()
    {
        var particles = Instantiate(WinLevelParticleEffect, transform.position, Quaternion.identity);
        Destroy(particles, 5f);
    }

    private IEnumerator LoadNextLevel()
    {
        EnableSlowmotion();
        yield return new WaitForSecondsRealtime(LoadLevelDelay);
        DisableSlowmotion();

        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneAnimationLoader.Instance.LoadAnimated(++currentSceneIndex, TransitionAnimationType.CircleWipe);
    }

    private IEnumerator FreezePlayerAndWin()
    {
        if (Player == null)
        {
            throw new System.ArgumentNullException(nameof(Player));
        }

        yield return new WaitForSecondsRealtime(PlayerFreezeDelay);
        Player.Win();
    }

    private void EnableSlowmotion()
    {
        Time.timeScale = SlowmotionFactor;
    }

    private void DisableSlowmotion()
    {
        Time.timeScale = 1f;
    }
}
