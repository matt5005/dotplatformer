using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAnimationLoader : MonoBehaviour
{
    [SerializeField]
    private Animator CrossfadeTransition = null;

    [SerializeField]
    private float TransitionTime = 1f;

    #region Singleton Instance

    private static SceneAnimationLoader _instance;

    public static SceneAnimationLoader Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<SceneAnimationLoader>();
            }
            return _instance;
        }
    }

    #endregion

    #region Public

    public void Load(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void LoadAnimated(int sceneIndex, TransitionAnimationType animationType = TransitionAnimationType.Crossfade)
    {
        var animator = GetAnimator(animationType);
        StartCoroutine(LoadAnimatedScene(sceneIndex, animator));
    }

    #endregion

    private Animator GetAnimator(TransitionAnimationType animationType)
    {
        switch (animationType)
        {
            case TransitionAnimationType.Crossfade:
            default:
                {
                    return CrossfadeTransition;
                }
        }
    }

    private IEnumerator LoadAnimatedScene(int sceneIndex, Animator animator)
    {
        animator.SetTrigger("Start");
        yield return new WaitForSeconds(TransitionTime);
        SceneManager.LoadScene(sceneIndex);
    }
}
