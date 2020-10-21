using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAnimationLoader : MonoBehaviour
{
    [SerializeField]
    private Animator CrossfadeTransition = null;

    [SerializeField]
    private Animator CircleWipeTransition = null;

    [SerializeField]
    private Animator SwipeFromTopTransition = null;

    [SerializeField]
    private Animator UveilSceneTransition = null;

    [SerializeField]
    private float TransitionTime = 1f;

    private Dictionary<TransitionAnimationType, Animator> _animators;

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
        _animators = new Dictionary<TransitionAnimationType, Animator>
        {
            { TransitionAnimationType.Crossfade, CrossfadeTransition },
            { TransitionAnimationType.CircleWipe, CircleWipeTransition },
            { TransitionAnimationType.SwipeFromTop, SwipeFromTopTransition },
        };

        if (UveilSceneTransition == null)
        {
            UnvailAnimatedScene(GetAnimator());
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

    private Animator GetAnimator(TransitionAnimationType animationType = TransitionAnimationType.Undefined)
    {
        var animator = _animators.ContainsKey(animationType) ?
                            _animators[animationType] :
                            _animators.Values.FirstOrDefault(x => x != null);
        return animator;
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
