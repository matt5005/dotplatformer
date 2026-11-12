using System.Collections.Generic;
using Level_Design;
using Level_Design.Levels;
using Level_Design.Levels.Serialization;
using NUnit.Framework;

public class GameplayDifficultyTests
{
    [Test]
    public void BeginnerProfileProvidesLearningForgiveness()
    {
        var profile = GameplayDifficultyProfile.ForCompletedLevels(0);

        Assert.That(profile.RoundTimeSeconds, Is.EqualTo(90));
        Assert.That(profile.MaximumEnemyCount, Is.EqualTo(1));
        Assert.That(profile.FlyersEnabled, Is.False);
        Assert.That(profile.TimePickupSeconds, Is.EqualTo(5));
        Assert.That(profile.TutorialPromptsEnabled, Is.True);
    }

    [Test]
    public void MasteryProfileRemovesTutorialAssistance()
    {
        var profile = GameplayDifficultyProfile.ForCompletedLevels(26);

        Assert.That(profile.RoundTimeSeconds, Is.EqualTo(40));
        Assert.That(profile.MaximumEnemyCount, Is.EqualTo(5));
        Assert.That(profile.FlyersEnabled, Is.True);
        Assert.That(profile.TimePickupSeconds, Is.EqualTo(0));
        Assert.That(profile.TutorialPromptsEnabled, Is.False);
    }

    [Test]
    public void ValidChunkPassesStructuralValidation()
    {
        var chunk = CreateChunk();

        Assert.That(LevelChunkValidator.TryValidate(chunk, "test", out var error), Is.True, error);
        Assert.That(LevelChunkValidator.HasSafeBoundary(chunk, true), Is.True);
        Assert.That(LevelChunkValidator.HasSafeBoundary(chunk, false), Is.True);
    }

    [Test]
    public void InvalidTileCountIsRejected()
    {
        var chunk = CreateChunk();
        chunk.Tiles.RemoveAt(chunk.Tiles.Count - 1);

        Assert.That(LevelChunkValidator.TryValidate(chunk, "test", out var error), Is.False);
        Assert.That(error, Does.Contain("expected 100"));
    }

    [Test]
    public void UnsafeBoundaryIsRejected()
    {
        var chunk = CreateChunk();
        chunk.Tiles[0] = TileType.Spikes;

        Assert.That(LevelChunkValidator.TryValidate(chunk, "test", out _), Is.True);
        Assert.That(LevelChunkValidator.HasSafeBoundary(chunk, true), Is.False);
    }

    private static Chunk CreateChunk()
    {
        var tiles = new List<TileType>();
        for (var index = 0; index < LevelChunkValidator.TileCount; index++)
        {
            tiles.Add(index >= 90 ? TileType.Ground : TileType.None);
        }

        return new Chunk
        {
            Id = 1,
            Tiles = tiles,
            Enemies = new List<EnemyData>()
        };
    }
}
