using Level_Design.Levels;
using Level_Design.Levels.Serialization;
using Newtonsoft.Json;
using UnityEngine;

namespace Level_Design
{
    public class LevelLibrary : MonoBehaviour
    {
        private LevelChunks _chunks;

        private void Awake()
        {
            RenderLevel();
        }

        private void RenderLevel()
        {
            if (!ParseJsonIntoLevelChunks(LevelDesign.DataJson))
            {
                return;
            }

            var gameSession = FindAnyObjectByType<GameSession>();
            var generator = FindAnyObjectByType<LevelGenerator>();
            var levelSeed = gameSession.PrepareLevelSeed();
            Random.InitState(levelSeed);

            var (entry, middle, exit) = gameSession.GetSavedChunks();
            if (gameSession.LoadNextLevel || entry == null || middle == null || exit == null)
            {
                Chunk newEntry, newMiddle, newExit;

                (newEntry, newMiddle, newExit) = GeneratePlayableLevel(entry, middle, exit);
                Debug.Log($"New chunks generated: #{newEntry.Id}, #{newMiddle.Id}, #{newExit.Id}");

                gameSession.SaveChunks(newEntry, newMiddle, newExit);
                gameSession.BeginLevelAttempt(newEntry, newMiddle, newExit);
                generator.DrawFromChunks(newEntry, newMiddle, newExit);
                Debug.Log($"Generated level seed: {levelSeed}");
                gameSession.LoadNextLevel = false;
                return;
            }
            gameSession.BeginLevelAttempt(entry, middle, exit);
            generator.DrawFromChunks(entry, middle, exit);
            Debug.Log($"Reloaded level seed: {levelSeed}");
            gameSession.LoadNextLevel = false;
        }

        private bool ParseJsonIntoLevelChunks(string json)
        {
            try
            {
                _chunks = JsonConvert.DeserializeObject<LevelChunks>(json);
            }
            catch (System.Exception exception)
            {
                Debug.LogError($"Level data could not be parsed: {exception.Message}");
                return false;
            }

            if (_chunks == null || _chunks.ChunksEntry == null || _chunks.ChunksMiddle == null || _chunks.ChunksExit == null)
            {
                Debug.LogError("Level data is missing one or more chunk groups.");
                return false;
            }

            //Entry Id update
            if (_chunks.ChunksEntry.HighExit != null)
            {
                for (var i = 0; i < _chunks.ChunksEntry.HighExit.Count; i++)
                {
                    _chunks.ChunksEntry.HighExit[i].Id = i;
                }
            }
            if (_chunks.ChunksEntry.LowExit != null)
            {
                for (var i = 0; i < _chunks.ChunksEntry.LowExit.Count; i++)
                {
                    _chunks.ChunksEntry.LowExit[i].Id = i;
                }
            }

            //Middle Id update
            if (_chunks.ChunksMiddle.LowEntryHighExit != null)
            {
                for (var i = 0; i < _chunks.ChunksMiddle.LowEntryHighExit.Count; i++)
                {
                    _chunks.ChunksMiddle.LowEntryHighExit[i].Id = i;
                }
            }
            if (_chunks.ChunksMiddle.LowEntryLowExit != null)
            {
                for (var i = 0; i < _chunks.ChunksMiddle.LowEntryLowExit.Count; i++)
                {
                    _chunks.ChunksMiddle.LowEntryLowExit[i].Id = i;
                }
            }
            if (_chunks.ChunksMiddle.HighEntryHighExit != null)
            {
                for (var i = 0; i < _chunks.ChunksMiddle.HighEntryHighExit.Count; i++)
                {
                    _chunks.ChunksMiddle.HighEntryHighExit[i].Id = i;
                }
            }
            if (_chunks.ChunksMiddle.HighEntryLowExit != null)
            {
                for (var i = 0; i < _chunks.ChunksMiddle.HighEntryLowExit.Count; i++)
                {
                    _chunks.ChunksMiddle.HighEntryLowExit[i].Id = i;
                }
            }

            //Exit Id update
            if (_chunks.ChunksExit.LowEntry != null)
            {
                for (var i = 0; i < _chunks.ChunksExit.LowEntry.Count; i++)
                {
                    _chunks.ChunksExit.LowEntry[i].Id = i;
                }
            }
            if (_chunks.ChunksExit.HighEntry != null)
            {
                for (var i = 0; i < _chunks.ChunksExit.HighEntry.Count; i++)
                {
                    _chunks.ChunksExit.HighEntry[i].Id = i;
                }
            }

            return ValidateChunkGroups();
        }

        private bool ValidateChunkGroups()
        {
            var isValid = true;
            isValid &= ValidateChunkGroup(_chunks.ChunksEntry.HighExit, "entry/high-exit");
            isValid &= ValidateChunkGroup(_chunks.ChunksEntry.LowExit, "entry/low-exit");
            isValid &= ValidateChunkGroup(_chunks.ChunksMiddle.LowEntryHighExit, "middle/low-entry-high-exit");
            isValid &= ValidateChunkGroup(_chunks.ChunksMiddle.LowEntryLowExit, "middle/low-entry-low-exit");
            isValid &= ValidateChunkGroup(_chunks.ChunksMiddle.HighEntryHighExit, "middle/high-entry-high-exit");
            isValid &= ValidateChunkGroup(_chunks.ChunksMiddle.HighEntryLowExit, "middle/high-entry-low-exit");
            isValid &= ValidateChunkGroup(_chunks.ChunksExit.LowEntry, "exit/low-entry");
            isValid &= ValidateChunkGroup(_chunks.ChunksExit.HighEntry, "exit/high-entry");
            return isValid;
        }

        private static bool ValidateChunkGroup(System.Collections.Generic.List<Chunk> chunks, string groupName)
        {
            if (chunks == null || chunks.Count == 0)
            {
                Debug.LogError($"Level data group '{groupName}' is empty.");
                return false;
            }

            var isValid = true;
            foreach (var chunk in chunks)
            {
                if (!LevelChunkValidator.TryValidate(chunk, $"{groupName} chunk", out var error))
                {
                    Debug.LogError(error);
                    isValid = false;
                }
            }

            return isValid;
        }

        private (Chunk, Chunk, Chunk) GeneratePlayableLevel(Chunk previousEntry, Chunk previousMiddle, Chunk previousExit)
        {
            const int maximumAttempts = 24;
            (Chunk, Chunk, Chunk) fallback = default;
            var hasFallback = false;
            for (var attempt = 0; attempt < maximumAttempts; attempt++)
            {
                var candidate = GenerateRandomLevel();
                if (!IsDifferentFromPrevious(candidate, previousEntry, previousMiddle, previousExit))
                {
                    continue;
                }

                if (!hasFallback)
                {
                    fallback = candidate;
                    hasFallback = true;
                }

                if (LevelChunkValidator.HasSafeBoundary(candidate.Item1, true) &&
                    LevelChunkValidator.HasSafeBoundary(candidate.Item3, false))
                {
                    return candidate;
                }
            }

            if (hasFallback)
            {
                Debug.LogWarning("Could not find a fresh candidate with safe boundaries; using a structurally validated fresh candidate.");
                return fallback;
            }

            Debug.LogWarning("Could not find a fresh candidate; retaining the current chunk combination.");
            return (previousEntry, previousMiddle, previousExit);
        }

        private static bool IsDifferentFromPrevious(
            (Chunk, Chunk, Chunk) candidate,
            Chunk previousEntry,
            Chunk previousMiddle,
            Chunk previousExit)
        {
            return candidate.Item1.Id != (previousEntry?.Id ?? -1) &&
                   candidate.Item2.Id != (previousMiddle?.Id ?? -1) &&
                   candidate.Item3.Id != (previousExit?.Id ?? -1);
        }

        private (Chunk, Chunk, Chunk) GenerateRandomLevel()
        {
            var chunkEntryType = (ChunkEntryType)Random.Range(0, 2);
            var chunkMiddleType = chunkEntryType == ChunkEntryType.LowExit ? (ChunkMiddleType)Random.Range(0, 2) : (ChunkMiddleType)Random.Range(2, 4);

            var isHighEntryForExitChunk = chunkMiddleType == ChunkMiddleType.HighEntryHighExit || chunkMiddleType == ChunkMiddleType.LowEntryHighExit;
            var chunkExitType = isHighEntryForExitChunk ? ChunkExitType.HighEntry : ChunkExitType.LowEntry;

            Chunk entry = null, middle = null, exit = null;
            switch (chunkEntryType)
            {
                case ChunkEntryType.LowExit:
                    entry = _chunks.ChunksEntry.LowExit[Random.Range(0, _chunks.ChunksEntry.LowExit.Count)];
                    break;

                case ChunkEntryType.HighExit:
                    entry = _chunks.ChunksEntry.HighExit[Random.Range(0, _chunks.ChunksEntry.HighExit.Count)];
                    break;
            }

            switch (chunkMiddleType)
            {
                case ChunkMiddleType.LowEntryLowExit:
                    middle = _chunks.ChunksMiddle.LowEntryLowExit[Random.Range(0, _chunks.ChunksMiddle.LowEntryLowExit.Count)];
                    break;

                case ChunkMiddleType.LowEntryHighExit:
                    middle = _chunks.ChunksMiddle.LowEntryHighExit[Random.Range(0, _chunks.ChunksMiddle.LowEntryHighExit.Count)];
                    break;

                case ChunkMiddleType.HighEntryLowExit:
                    middle = _chunks.ChunksMiddle.HighEntryLowExit[Random.Range(0, _chunks.ChunksMiddle.HighEntryLowExit.Count)];
                    break;

                case ChunkMiddleType.HighEntryHighExit:
                    middle = _chunks.ChunksMiddle.HighEntryHighExit[Random.Range(0, _chunks.ChunksMiddle.HighEntryHighExit.Count)];
                    break;
            }

            switch (chunkExitType)
            {
                case ChunkExitType.LowEntry:
                    exit = _chunks.ChunksExit.LowEntry[Random.Range(0, _chunks.ChunksExit.LowEntry.Count)];
                    break;

                case ChunkExitType.HighEntry:
                    exit = _chunks.ChunksExit.HighEntry[Random.Range(0, _chunks.ChunksExit.HighEntry.Count)];
                    break;
            }

            return (entry, middle, exit);
        }
    }
}
