using System;
using Level_Design.Levels;
using Level_Design.Levels.Serialization;

namespace Level_Design
{
    /// <summary>
    /// Runtime validation for JSON-authored chunks. This deliberately checks only
    /// invariants that can be proven from the chunk data; physics reachability is
    /// still covered by the playtest matrix in the redesign plan.
    /// </summary>
    public static class LevelChunkValidator
    {
        public const int ChunkWidth = 10;
        public const int ChunkHeight = 10;
        public const int TileCount = ChunkWidth * ChunkHeight;

        public static bool TryValidate(Chunk chunk, string label, out string error)
        {
            if (chunk == null)
            {
                error = $"{label} is null.";
                return false;
            }

            if (chunk.Tiles == null || chunk.Tiles.Count != TileCount)
            {
                error = $"{label} has {chunk.Tiles?.Count ?? 0} tiles; expected {TileCount}.";
                return false;
            }

            for (var index = 0; index < chunk.Tiles.Count; index++)
            {
                if (!Enum.IsDefined(typeof(TileType), chunk.Tiles[index]))
                {
                    error = $"{label} contains unknown tile value {chunk.Tiles[index]} at index {index}.";
                    return false;
                }
            }

            if (chunk.Enemies == null)
            {
                error = $"{label} has no enemy list.";
                return false;
            }

            for (var index = 0; index < chunk.Enemies.Count; index++)
            {
                var enemy = chunk.Enemies[index];
                if (enemy == null)
                {
                    error = $"{label} contains a null enemy at index {index}.";
                    return false;
                }

                if (enemy.TileX < 0 || enemy.TileX >= ChunkWidth || enemy.TileY < 0 || enemy.TileY >= ChunkHeight)
                {
                    error = $"{label} enemy {index} is outside the 10x10 chunk at ({enemy.TileX}, {enemy.TileY}).";
                    return false;
                }

                if (!Enum.IsDefined(typeof(EnemyType), enemy.Type) ||
                    !Enum.IsDefined(typeof(DifficultyLevelType), enemy.Difficulty))
                {
                    error = $"{label} enemy {index} has an unknown type or difficulty.";
                    return false;
                }

                if (float.IsNaN(enemy.HorizontalPower) || float.IsInfinity(enemy.HorizontalPower) ||
                    float.IsNaN(enemy.VerticalPower) || float.IsInfinity(enemy.VerticalPower) ||
                    float.IsNaN(enemy.RangeHorizontal) || float.IsInfinity(enemy.RangeHorizontal) ||
                    float.IsNaN(enemy.RangeVertical) || float.IsInfinity(enemy.RangeVertical))
                {
                    error = $"{label} enemy {index} has a non-finite movement value.";
                    return false;
                }
            }

            error = null;
            return true;
        }

        public static bool HasSafeBoundary(Chunk chunk, bool isStart)
        {
            if (chunk?.Tiles == null || chunk.Tiles.Count != TileCount || chunk.Enemies == null)
            {
                return false;
            }

            var firstColumn = isStart ? 0 : ChunkWidth - 2;
            var lastColumn = isStart ? 1 : ChunkWidth - 1;
            for (var y = 0; y < ChunkHeight; y++)
            {
                for (var x = firstColumn; x <= lastColumn; x++)
                {
                    if (chunk.Tiles[y * ChunkWidth + x] == TileType.Spikes)
                    {
                        return false;
                    }
                }
            }

            foreach (var enemy in chunk.Enemies)
            {
                if (enemy != null && enemy.TileX >= firstColumn && enemy.TileX <= lastColumn)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
