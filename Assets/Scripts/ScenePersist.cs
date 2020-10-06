using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePersist : MonoBehaviour
{
    private int _startingSceneIndex;

    public void Invalidate()
    {
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex != _startingSceneIndex)
        {
            DestroyImmediate(gameObject);
        }
    }

    private void Awake()
    {
        var persistsCount = FindObjectsOfType<ScenePersist>().Length;
        if (persistsCount > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        _startingSceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    private void Update()
    {
        Invalidate();
    }
}