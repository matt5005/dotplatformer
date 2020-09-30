using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Range(1f, 5f)]
    private float LoadLevelDelay = 2f;

    [SerializeField]
    private Player Player;

    [Range(0f, 3f)]
    [SerializeField]
    private float PlayerFreezeDelay = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        StartCoroutine(LoadNextLevel());
        StartCoroutine(FreezePlayerAndWin());
    }

    private IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(LoadLevelDelay);

        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(++currentSceneIndex);
    }

    private IEnumerator FreezePlayerAndWin()
    {
        yield return new WaitForSecondsRealtime(PlayerFreezeDelay);

        Player?.Win();
    }
}
