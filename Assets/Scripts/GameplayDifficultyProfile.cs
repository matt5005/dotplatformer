using Level_Design.Levels.Serialization;

public sealed class GameplayDifficultyProfile
{
    public string Id { get; }
    public int RoundTimeSeconds { get; }
    public int MinimumTimeAfterDeathSeconds { get; }
    public int MaximumEnemyCount { get; }
    public DifficultyLevelType MaximumEnemyDifficulty { get; }
    public bool FlyersEnabled { get; }
    public float HazardDensityMultiplier { get; }
    public float EnemySpeedMultiplier { get; }
    public float PostHitInvulnerabilitySeconds { get; }
    public float CoyoteTimeSeconds { get; }
    public float JumpBufferSeconds { get; }

    private GameplayDifficultyProfile(
        string id,
        int roundTimeSeconds,
        int minimumTimeAfterDeathSeconds,
        int maximumEnemyCount,
        DifficultyLevelType maximumEnemyDifficulty,
        bool flyersEnabled,
        float hazardDensityMultiplier,
        float enemySpeedMultiplier,
        float postHitInvulnerabilitySeconds,
        float coyoteTimeSeconds,
        float jumpBufferSeconds)
    {
        Id = id;
        RoundTimeSeconds = roundTimeSeconds;
        MinimumTimeAfterDeathSeconds = minimumTimeAfterDeathSeconds;
        MaximumEnemyCount = maximumEnemyCount;
        MaximumEnemyDifficulty = maximumEnemyDifficulty;
        FlyersEnabled = flyersEnabled;
        HazardDensityMultiplier = hazardDensityMultiplier;
        EnemySpeedMultiplier = enemySpeedMultiplier;
        PostHitInvulnerabilitySeconds = postHitInvulnerabilitySeconds;
        CoyoteTimeSeconds = coyoteTimeSeconds;
        JumpBufferSeconds = jumpBufferSeconds;
    }

    public static GameplayDifficultyProfile ForCompletedLevels(int completedLevels)
    {
        if (completedLevels <= 2)
        {
            return new GameplayDifficultyProfile(
                "Beginner", 75, 45, 1, DifficultyLevelType.Easy, false,
                0.35f, 0.85f, 1.0f, 0.25f, 0.20f);
        }

        if (completedLevels <= 5)
        {
            return new GameplayDifficultyProfile(
                "EarlyGame", 65, 40, 2, DifficultyLevelType.Easy, false,
                0.50f, 0.90f, 0.85f, 0.22f, 0.18f);
        }

        if (completedLevels <= 9)
        {
            return new GameplayDifficultyProfile(
                "Developing", 55, 35, 2, DifficultyLevelType.Medium, true,
                0.65f, 0.95f, 0.70f, 0.20f, 0.16f);
        }

        if (completedLevels <= 15)
        {
            return new GameplayDifficultyProfile(
                "MidGame", 48, 32, 3, DifficultyLevelType.Medium, true,
                0.80f, 1.0f, 0.55f, 0.18f, 0.15f);
        }

        if (completedLevels <= 25)
        {
            return new GameplayDifficultyProfile(
                "Advanced", 42, 30, 4, DifficultyLevelType.Hard, true,
                0.95f, 1.05f, 0.40f, 0.16f, 0.14f);
        }

        return new GameplayDifficultyProfile(
            "Mastery", 40, 25, 5, DifficultyLevelType.Hard, true,
            1.0f, 1.10f, 0.25f, 0.14f, 0.12f);
    }
}
