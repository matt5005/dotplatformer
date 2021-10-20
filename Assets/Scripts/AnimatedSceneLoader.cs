using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class AnimatedSceneLoader : MonoBehaviour
{
    private Dictionary<TransitionAnimationType, Animator> _animators;

    [FormerlySerializedAs("CircleWipeTransition")] [SerializeField]
    private Animator circleWipeTransition;

    [FormerlySerializedAs("CrossfadeTransition")] [SerializeField]
    private Animator crossfadeTransition;

    [FormerlySerializedAs("SwipeFromTopTransition")] [SerializeField]
    private Animator swipeFromTopTransition;

    [FormerlySerializedAs("TransitionTime")] [SerializeField]
    private float transitionTime = 1f;

    #region Singleton Instance

    private static AnimatedSceneLoader _instance;
    private static readonly int StartTriggerIndex = Animator.StringToHash("Start");
    private static readonly int EndTriggerIndex = Animator.StringToHash("End");

    public static AnimatedSceneLoader Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AnimatedSceneLoader>();
            }
            return _instance;
        }
    }

    #endregion Singleton Instance

    public void LoadAnimatedScene(int sceneIndex, TransitionAnimationType animationType = TransitionAnimationType.Undefined)
    {
        var animator = GetAnimator(animationType);
        StartCoroutine(LoadAnimatedScene(sceneIndex, animator));
    }

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    private Animator GetAnimator(TransitionAnimationType animationType = TransitionAnimationType.Undefined)
    {
        return _animators.ContainsKey(animationType) ?
            _animators[animationType] :
            _animators.ElementAt(Random.Range(0, _animators.Count)).Value;
    }

    private void HideAnimatedScene(Animator animator)
    {
        Debug.Log("Transition animation (start / hide scene)");
        animator.SetTrigger(StartTriggerIndex);
    }

    private void UnvailAnimatedScene(Animator animator)
    {
        Debug.Log("Transition animation (end / unveil scene)");
        animator.SetTrigger(EndTriggerIndex);
    }

    private IEnumerator LoadAnimatedScene(int sceneIndex, Animator animator)
    {
        HideAnimatedScene(animator);

        yield return new WaitForSeconds(transitionTime);
        var asyncOperation = SceneManager.LoadSceneAsync(sceneIndex, LoadSceneMode.Single);
        asyncOperation.allowSceneActivation = true;

        Array.Find(FindObjectsOfType<Canvas>(), x => x.CompareTag("HUD"))?.gameObject.SetActive(true);
    }

    private void Start()
    {
        _animators = new Dictionary<TransitionAnimationType, Animator>
        {
            { TransitionAnimationType.Crossfade, crossfadeTransition },
            { TransitionAnimationType.CircleWipe, circleWipeTransition },
            { TransitionAnimationType.SwipeFromTop, swipeFromTopTransition },
        };
        UnvailAnimatedScene(GetAnimator());
    }
}