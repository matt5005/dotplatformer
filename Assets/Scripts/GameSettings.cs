using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

public class GameSettings : MonoBehaviour
{
    private const string SaveGameFileName = "gamedata.save";

    [FormerlySerializedAs("RestartToSceneIndex")]
    public int restartToSceneIndex = SceneIndexes.FirstLevel;

    public SavedData StoredData { get; private set; }

    private DateTime SettingsCreatedTime { get; } = DateTime.Now;

    private void Awake()
    {
        var gameSettings = FindObjectsOfType<GameSettings>();
        if (gameSettings.Length > 1)
        {
            var minDate = gameSettings.Min(x => x.SettingsCreatedTime);
            foreach (var settings in gameSettings)
            {
                if (settings.SettingsCreatedTime != minDate)
                {
                    Destroy(gameObject);
                }
            }
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        var savedData = LoadSavedData();
        StoredData = savedData ?? new SavedData();

        if (savedData == null)
        {
            StoreUserData();
        }
    }

    public void StoreUserData()
    {
        if (StoredData == null)
            StoredData = new SavedData();

        var path = Path.Combine(Application.persistentDataPath, SaveGameFileName);
        File.WriteAllText(path, JsonUtility.ToJson(StoredData, true));
    }

    public void LoadUserData()
    {
        var data = LoadSavedData();
        StoredData = data ?? new SavedData();
    }

    public SavedData GetStoredData()
    {
        if (StoredData == null)
        {
            LoadUserData();
        }
        return StoredData;
    }

    private SavedData LoadSavedData()
    {
        if (!File.Exists(Application.persistentDataPath + $"/{SaveGameFileName}"))
        {
            return null;
        }

        var path = Path.Combine(Application.persistentDataPath, SaveGameFileName);
        try
        {
            var json = File.ReadAllText(path);
            return string.IsNullOrWhiteSpace(json) ? null : JsonUtility.FromJson<SavedData>(json);
        }
        catch (IOException exception)
        {
            Debug.LogWarning($"Could not read saved data: {exception.Message}");
            return null;
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning($"Saved data is invalid and will be reset: {exception.Message}");
            return null;
        }
    }

    internal void SpendPoints(int amount)
    {
        StoredData.Score -= amount;
    }
}
