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
                _instance = FindAnyObjectByType<AnimatedSceneLoader>();
            }
            return _instance;
        }
    }

    #endregion Singleton Instance

    public void LoadAnimatedScene(int sceneIndex, TransitionAnimationType animationType = TransitionAnimationType.Undefined)
    {
        if (!IsValidSceneIndex(sceneIndex))
        {
            Debug.LogError($"Cannot load scene index {sceneIndex}; it is not present in Build Settings.");
            return;
        }

        InitializeAnimators();
        var animator = GetAnimator(animationType);
        StartCoroutine(LoadAnimatedScene(sceneIndex, animator));
    }

    public void LoadScene(int sceneIndex)
    {
        if (!IsValidSceneIndex(sceneIndex))
        {
            Debug.LogError($"Cannot load scene index {sceneIndex}; it is not present in Build Settings.");
            return;
        }

        SceneManager.LoadScene(sceneIndex);
    }

    private Animator GetAnimator(TransitionAnimationType animationType = TransitionAnimationType.Undefined)
    {
        InitializeAnimators();
        if (_animators.TryGetValue(animationType, out var requestedAnimator) && requestedAnimator != null)
        {
            return requestedAnimator;
        }

        var availableAnimators = _animators.Values.Where(animator => animator != null).ToList();
        return availableAnimators.Count == 0 ? null : availableAnimators[Random.Range(0, availableAnimators.Count)];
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
        if (animator != null)
        {
            HideAnimatedScene(animator);
        }

        yield return new WaitForSeconds(animator == null ? 0f : transitionTime);
        var asyncOperation = SceneManager.LoadSceneAsync(sceneIndex, LoadSceneMode.Single);
        asyncOperation.allowSceneActivation = true;

        Array.Find(FindObjectsByType<Canvas>(), x => x.CompareTag("HUD"))?.gameObject.SetActive(true);
    }

    private void Start()
    {
        InitializeAnimators();
        if (GetAnimator() == null)
        {
            Debug.LogWarning("AnimatedSceneLoader has no transition animators assigned; scenes will still load without a transition.");
            return;
        }

        UnvailAnimatedScene(GetAnimator());
    }

    private void Awake()
    {
        InitializeAnimators();
    }

    private void InitializeAnimators()
    {
        if (_animators != null)
        {
            return;
        }

        _animators = new Dictionary<TransitionAnimationType, Animator>
        {
            { TransitionAnimationType.Crossfade, crossfadeTransition },
            { TransitionAnimationType.CircleWipe, circleWipeTransition },
            { TransitionAnimationType.SwipeFromTop, swipeFromTopTransition },
        };
    }

    private static bool IsValidSceneIndex(int sceneIndex)
    {
        return sceneIndex >= 0 && sceneIndex < SceneManager.sceneCountInBuildSettings;
    }
}
