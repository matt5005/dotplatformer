using Assets.Scripts.Levels;
using Assets.Scripts.Levels.Serialization;
using Newtonsoft.Json;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class LevelLibrary : MonoBehaviour
    {
        private LevelChunks _chunks = null;

        private void Awake()
        {
            StartCoroutine(RenderLevel());
        }

        private void Start()
        {
            var gameSession = FindObjectOfType<GameSession>();
            if (gameSession != null)
            {
                gameSession.GamePlayedIncrement();
            }
        }

        private IEnumerator RenderLevel()
        {
            yield return new WaitForEndOfFrame();

            ParseJsonIntoLevelChunks(LevelDesign.DataJson);

            var gameSession = FindObjectOfType<GameSession>();

            var (entry, middle, exit) = gameSession.GetSavedChunks();
            if (entry == null || middle == null || exit == null)
            {
                (entry, middle, exit) = GenerateRandomLevel();
                gameSession.SaveChunks(entry, middle, exit);
            }

            var generator = FindObjectOfType<LevelGenerator>();
            generator.DrawFromChunks(entry, middle, exit);
        }

        private void ParseJsonIntoLevelChunks(string json)
        {
            _chunks = JsonConvert.DeserializeObject<LevelChunks>(json);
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