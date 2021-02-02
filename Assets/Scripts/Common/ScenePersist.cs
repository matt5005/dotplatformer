using UnityEngine;
using UnityEngine.SceneManagement;

namespace Common
{
    public class ScenePersist : MonoBehaviour
    {
        private static int _startingIndex = -1;
        private static ScenePersist _instance;

        public static ScenePersist Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<ScenePersist>();
                    DontDestroyOnLoad(_instance.gameObject);
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
            else if (_instance != this)
            {
                var currentIndex = SceneManager.GetActiveScene().buildIndex;
                if (currentIndex == _startingIndex)
                {
                    Destroy(gameObject);
                    return;
                }
                else
                {
                    Destroy(_instance.gameObject);
                    _instance = this;
                }
            }
            _startingIndex = SceneManager.GetActiveScene().buildIndex;
            DontDestroyOnLoad(gameObject);
        }
    }
}
