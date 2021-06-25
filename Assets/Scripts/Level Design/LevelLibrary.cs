using Assets.Scripts.Levels;
using Assets.Scripts.Levels.Serialization;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scripts
{
    public class LevelLibrary : MonoBehaviour
    {
        private LevelChunks _chunks = null;

        private void Awake()
        {
            RenderLevel();
        }

        private void Start()
        {
            var gameSession = FindObjectOfType<GameSession>();
            if (gameSession != null)
            {
                gameSession.GamePlayedIncrement();
            }
        }

        private void RenderLevel()
        {
            ParseJsonIntoLevelChunks(LevelDesign.DataJson);

            var gameSession = FindObjectOfType<GameSession>();
            var generator = FindObjectOfType<LevelGenerator>();

            var (entry, middle, exit) = gameSession.GetSavedChunks();
            if (gameSession.LoadNextLevel || entry == null || middle == null || exit == null)
            {
                Chunk newEntry, newMiddle, newExit;

                do
                {
                    (newEntry, newMiddle, newExit) = GenerateRandomLevel();
                    Debug.Log($"New chunks generated: #{newEntry.Id}, #{newMiddle.Id}, #{newExit.Id}");
                }
                while (newEntry.Id == (entry?.Id ?? -1) || newMiddle.Id == (middle?.Id ?? -1) || newExit.Id == (exit?.Id ?? -1));

                gameSession.SaveChunks(newEntry, newMiddle, newExit);
                generator.DrawFromChunks(newEntry, newMiddle, newExit);
                gameSession.LoadNextLevel = false;
                return;
            }
            generator.DrawFromChunks(entry, middle, exit);
            gameSession.LoadNextLevel = false;
        }

        private void ParseJsonIntoLevelChunks(string json)
        {
            _chunks = JsonConvert.DeserializeObject<LevelChunks>(json);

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