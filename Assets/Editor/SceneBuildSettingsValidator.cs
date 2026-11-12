#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SceneBuildSettingsValidator
{
    private static readonly string[] RequiredScenes =
    {
        "Assets/Scenes/MainMenu.unity",
        "Assets/Scenes/LoseMenu.unity",
        "Assets/Scenes/Levels/Level_Generated.unity",
        "Assets/Scenes/Levels/LevelsEnumerated/Level_1.unity",
        "Assets/Scenes/Levels/LevelsEnumerated/Level_2.unity",
        "Assets/Scenes/Levels/LevelsEnumerated/Level_3.unity",
        "Assets/Scenes/Levels/LevelsEnumerated/Level_4.unity",
        "Assets/Scenes/WinMenu.unity",
        "Assets/Scenes/Title.unity",
        "Assets/Scenes/Levels/Level_Tutorial_Jump.unity",
        "Assets/Scenes/Levels/Level_Tutorial_Enemy.unity",
        "Assets/Scenes/Levels/Level_Tutorial_Enemy_Multiple.unity",
        "Assets/Scenes/Levels/Level_Tutorial_Static_Hazards.unity"
    };

    static SceneBuildSettingsValidator()
    {
        EditorApplication.delayCall += ValidateRequiredScenes;
    }

    [MenuItem("Tools/DotPlatformer/Validate Build Scenes")]
    public static void ValidateRequiredScenes()
    {
        var configuredScenes = new HashSet<string>(
            EditorBuildSettings.scenes.Select(scene => scene.path));
        var missingScenes = RequiredScenes.Where(scene => !configuredScenes.Contains(scene)).ToList();

        if (missingScenes.Count == 0)
        {
            Debug.Log($"DotPlatformer build scene validation passed ({RequiredScenes.Length} required scenes).");
            return;
        }

        foreach (var scene in missingScenes)
        {
            Debug.LogError($"Required scene is missing from Build Settings: {scene}");
        }
    }
}
#endif
