public sealed class DifficultyDirector
{
    public GameplayDifficultyProfile ResolveProfile(int completedLevels)
    {
        return GameplayDifficultyProfile.ForCompletedLevels(completedLevels);
    }
}
