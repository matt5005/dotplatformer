using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private int _currentSceneIndex;

    [Range(1, 10)]
    [SerializeField]
    private float DelayLoadNextScene = 2f;

    private void LoadNextScene()
    {
        SceneManager.LoadScene(++_currentSceneIndex);
    }

    private IEnumerator WaitForTimeAndLoadNextScene()
    {
        yield return new WaitForSeconds(DelayLoadNextScene);
        LoadNextScene();
    }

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
}