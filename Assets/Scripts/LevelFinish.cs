using Audio;
using Entities.Player;
using Money;
using RemoteConfigs;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class LevelFinish : MonoBehaviour
{
    // ReSharper disable once UnusedMember.Local
    private const int ShowAdsAfterLevelsCompletedCount = 8;

    [FormerlySerializedAs("DestinationSceneIndex")]
    [SerializeField]
    private int destinationSceneIndex = 2;

    [SerializeField]
    private bool ignoreEverythingAndLoadNextSceneIndex;
    
    private bool _shouldDisplayAdsAfterFewLevels;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = FindAnyObjectByType<Player>();
        if (player == null || !player.IsAlive || !player.CanMove)
        {
            return;
        }
        
        if (player != null)
        {
            player.CanMove = false;
            player.IsImmune = true;
        }
        LoadNextLevel();
        player.CanMove = false;

        AudioManager.Instance.PlaySoundEffect(Names.Sounds.WinLevel);
    }

    private void Start()
    {
        AssignSceneRestartPoint();
    }

    private void Awake()
    {
        RemoteConfigService.Instance.FetchCompleted += ConfigManagerFetchCompleted;
        RemoteConfigService.Instance.FetchConfigs(
            new Attributes.User(),
            new Attributes.Application());
    }

    private void OnDestroy()
    {
        RemoteConfigService.Instance.FetchCompleted -= ConfigManagerFetchCompleted;
    }

    private void ConfigManagerFetchCompleted(ConfigResponse obj)
    {
        _shouldDisplayAdsAfterFewLevels = RemoteConfigService.Instance.appConfig.GetBool("DisplayAdsAfterFewLevels", false);
    }

    private void LoadNextLevel()
    {
        var gameSession = FindAnyObjectByType<GameSession>();
        gameSession.RecordAttemptCompletion();
        gameSession.MarkToLoadNewLevel();
        gameSession.LevelCompletedCountIncrease();
        gameSession.GameTimerStop();
        gameSession.GameTimerReset();

        var levelsCompletedCount = gameSession.GetLevelsCompleted();
        Debug.Log($"Loading next level. Level counter increased to: {levelsCompletedCount}");

        if (_shouldDisplayAdsAfterFewLevels)
        {
            var adsManager = FindAnyObjectByType<AdsManager>();
            if (adsManager != null)
            {
                adsManager.ShowInterstitialAdAfterNumberOfLevelsCompleted(levelsCompletedCount);
            }
        }

        foreach (var scenePersist in FindObjectsByType<ScenePersist>())
        {
            foreach (Transform child in scenePersist.transform)
            {
                Destroy(child.gameObject);
            }
        }

        gameSession.ClearCheckpoint();

        int sceneIndex;
        if (!ignoreEverythingAndLoadNextSceneIndex)
        {
            sceneIndex = destinationSceneIndex > 0 ? destinationSceneIndex : SceneManager.GetActiveScene().buildIndex;
        }
        else
        {
            sceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        }
        AnimatedSceneLoader.Instance.LoadAnimatedScene(sceneIndex);
    }

    private void AssignSceneRestartPoint()
    {
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        var gameSettings = FindAnyObjectByType<GameSettings>();
        if (gameSettings != null)
        {
            gameSettings.restartToSceneIndex = currentSceneIndex;
        }
    }
}
