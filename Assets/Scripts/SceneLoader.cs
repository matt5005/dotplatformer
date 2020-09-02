using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private const int IndexGame = 3;
    private const int IndexMainMenu = 1;
    private const int IndexShop = 2;

    private int _currentSceneIndex;

    [Range(1, 10)]
    [SerializeField]
    private float DelayLoadNextScene = 2f;

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(IndexMainMenu);
    }

    public void LoadNewGame()
    {
        SceneManager.LoadScene(IndexGame);
    }

    public void LoadShop()
    {
        SceneManager.LoadScene(IndexShop);
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene(++_currentSceneIndex);
    }

    private IEnumerator WaitForTimeAndLoadNextScene()
    {
        yield return new WaitForSeconds(DelayLoadNextScene);
        LoadNextScene();
    }

    #region Events

    private void Start()
    {
        _currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (_currentSceneIndex == 0)
        {
            StartCoroutine(WaitForTimeAndLoadNextScene());
        }
    }

    private void Update()
    {
    }

    #endregion Events
}