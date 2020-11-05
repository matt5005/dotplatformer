using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSession : MonoBehaviour
{
    [Header("Options")]
    [SerializeField]
    public bool IsMusicMute = true;

    [SerializeField]
    public bool AreSoundEffectsMute = true;

    [Range(0.01f, 3f)]
    [SerializeField]
    public float GameSpeed = 1f;

    [Header("SFX")]
    [SerializeField]
    private AudioClip[] PlayerDeathSoundEffects = null;

    [SerializeField]
    private AudioClip[] PlayerLoseSoundEffects = null;

    [Header("HUB")]
    [SerializeField]
    private Text TextScore = null;

    [SerializeField]
    private Text TextLives = null;

    [Header("Player")]
    [Range(1, 6)]
    [SerializeField]
    private int PlayerLifes = 3;

    private int _playerScore = 0;

    #region Public

    public IEnumerator ProcessPlayerInjury(float delay)
    {
        if (PlayerLifes > 1)
        {
            PlayInjurySoundEffect();
        }
        else
        {
            PlayDeathSoundEffect();
        }

        yield return new WaitForSecondsRealtime(delay);

        if (PlayerLifes > 1)
        {
            LoseLife();
        }
        else
        {
            ResetGameSession();
        }

        TextLives.text = PlayerLifes.ToString();
    }

    public void GainScore(int score)
    {
        _playerScore += score;
        TextScore.text = _playerScore.ToString();
    }

    public void PlayInjurySoundEffect()
    {
        if (AreSoundEffectsMute || PlayerDeathSoundEffects == null || PlayerDeathSoundEffects.Length == 0)
        {
            return;
        }

        var clip = PlayerDeathSoundEffects[Random.Range(0, PlayerDeathSoundEffects.Length)];
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }

    public void PlayDeathSoundEffect()
    {
        if (AreSoundEffectsMute || PlayerLoseSoundEffects == null || PlayerLoseSoundEffects.Length == 0)
        {
            return;
        }

        var clip = PlayerLoseSoundEffects[Random.Range(0, PlayerLoseSoundEffects.Length)];
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }

    #endregion

    private void Awake()
    {
        var gameSessionsCount = FindObjectsOfType<GameSession>().Length;
        if (gameSessionsCount > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }

        TextLives.text = PlayerLifes.ToString();
        TextScore.text = _playerScore.ToString();
    }

    private void Start()
    {
        if (IsMusicMute)
        {
            return;
        }

        var audioSource = transform.GetComponent<AudioSource>();
        audioSource.volume = 0.15f;
        audioSource.Play();
    }

    private void Update()
    {
        Time.timeScale = GameSpeed;
    }

    private void ResetGameSession()
    {
        SceneAnimationLoader.Instance.LoadAnimated(0, TransitionAnimationType.Crossfade);
        Destroy(gameObject);
    }

    private void LoseLife()
    {
        PlayerLifes--;
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneAnimationLoader.Instance.LoadAnimated(currentSceneIndex, TransitionAnimationType.SwipeFromTop);
    }
}
