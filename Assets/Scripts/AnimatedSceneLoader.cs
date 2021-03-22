using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class AnimatedSceneLoader : MonoBehaviour
    {
        private Dictionary<TransitionAnimationType, Animator> _animators;

        [SerializeField]
        private Animator BitesSwipeTransition = null;

        [SerializeField]
        private Animator CircleWipeTransition = null;

        [SerializeField]
        private Animator CrossfadeTransition = null;

        [SerializeField]
        private Animator SwipeFromTopTransition = null;

        [SerializeField]
        private float TransitionTime = 1f;

        #region Singleton Instance

        private static AnimatedSceneLoader _instance;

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
            animator.SetTrigger("Start");
        }

        private void UnvailAnimatedScene(Animator animator)
        {
            Debug.Log("Transition animation (end / unveil scene)");
            animator.SetTrigger("End");
        }

        private IEnumerator LoadAnimatedScene(int sceneIndex, Animator animator)
        {
            HideAnimatedScene(animator);

            yield return new WaitForSeconds(TransitionTime);
            var asyncOperation = SceneManager.LoadSceneAsync(sceneIndex, LoadSceneMode.Single);
            asyncOperation.allowSceneActivation = true;

            System.Array.Find(FindObjectsOfType<Canvas>(), x => x.CompareTag("HUD"))?.gameObject.SetActive(true);
        }

        private void Start()
        {
            _animators = new Dictionary<TransitionAnimationType, Animator>
            {
                { TransitionAnimationType.Crossfade, CrossfadeTransition },
                { TransitionAnimationType.CircleWipe, CircleWipeTransition },
                { TransitionAnimationType.SwipeFromTop, SwipeFromTopTransition },
                //{ TransitionAnimationType.BitesSwipe, BitesSwipeTransition }
            };
            UnvailAnimatedScene(GetAnimator());
        }
    }
}