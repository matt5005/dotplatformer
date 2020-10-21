using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAnimationLoader : MonoBehaviour
{
    [SerializeField]
    private Animator CrossfadeTransition = null;

    [SerializeField]
    private Animator CircleWipeTransition = null;

    [SerializeField]
    private Animator UveilSceneTransition = null;

    [SerializeField]
    private float TransitionTime = 1f;

    private Animator[] _animators = null;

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

    private void Start()
    {
        _animators = new Animator[]
            {
                CrossfadeTransition,
                CircleWipeTransition
            };

        if (UveilSceneTransition == null)
        {
            UnvailAnimatedScene(CircleWipeTransition);
        }
        else
        {
            UnvailAnimatedScene(UveilSceneTransition);
        }
    }

    #region Public

    public void Load(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void LoadAnimated(int sceneIndex, TransitionAnimationType animationType = TransitionAnimationType.Undefined)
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
                return CrossfadeTransition;
            case TransitionAnimationType.CircleWipe:
                return CircleWipeTransition;
            default:
                {
                    if (_animators == null || _animators.Length == 0)
                    {
                        return CrossfadeTransition;
                    }
                    var fadeIndex = Random.Range(0, _animators.Length);
                    return _animators[fadeIndex];
                }
        }
    }

    private IEnumerator LoadAnimatedScene(int sceneIndex, Animator animator)
    {
        HideAnimatedScene(animator);

        yield return new WaitForSeconds(TransitionTime);
        SceneManager.LoadScene(sceneIndex);
    }

    private void HideAnimatedScene(Animator animator)
    {
        animator.SetTrigger("Start");
    }

    private void UnvailAnimatedScene(Animator animator)
    {
        animator.SetTrigger("End");
    }
}
