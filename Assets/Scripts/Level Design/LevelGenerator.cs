using Assets.Scripts.Entities.Player;
using Assets.Scripts.Levels;
using Assets.Scripts.Levels.Serialization;
using Assets.Scripts.Pickups;
using Cinemachine;
using Entities.Enemy;
using Entities.Enemy.Types;
using Unity.RemoteConfig;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts
{
    public class LevelGenerator : MonoBehaviour
    {
        private DifficultyLevelType _difficultyLevel { get; set; } = DifficultyLevelType.Hard;

        private const float ObjectOffset = 0.5f;
        private const float PlayerOffset = 1f;

        [Header("Tiles")]
        [SerializeField] private RuleTile foregroundRuleTile;

        [SerializeField] private RuleTile pipesRuleTile;
        [SerializeField] private Tile hazardsTile;
        [SerializeField] private Tile[] backgroundTiles;

        [Header("TileMaps")]
        [SerializeField] private Tilemap foregroundTilemap;

        [SerializeField] private Tilemap backgroundTilemap;
        [SerializeField] private Tilemap backgroundElementsTilemap;
        [SerializeField] private Tilemap hazardsTilemap;

        [Header("Prefabs")]
        [SerializeField] private Player player;

        [SerializeField] private EnemyWalker enemyWalker;
        [SerializeField] private EnemyFlying enemyFlying;
        [SerializeField] private LevelFinish finish;
        [SerializeField] private CoinPickup coin;
        [SerializeField] private HeartPickup heart;
        [SerializeField] private Lamp lamp;

        public void DrawFromChunks(Chunk entry, Chunk middle, Chunk exit)
        {
            var gameSession = FindObjectOfType<GameSession>();
            var ignoreScenePersists = gameSession.IsChunksAndTilesDataSaved;
            DrawFrameAndBackground(gameSession);

            // Entry chunk
            for (var index = 0; index < entry.Tiles.Count; index++)
            {
                var tile = entry.Tiles[index];
                var x = index % 10;
                var y = index / 10;

                DrawTileByType(tile, x, 9 - y, ignoreScenePersists);
            }
            foreach (var enemyData in entry.Enemies)
            {
                AddEnemy(enemyData, enemyData.TileX, enemyData.TileY);
            }

            // Middle chunk
            for (var index = 0; index < middle.Tiles.Count; index++)
            {
                var tile = middle.Tiles[index];
                var x = index % 10 + 10;
                var y = index / 10;

                DrawTileByType(tile, x, 9 - y, ignoreScenePersists);
            }
            foreach (var enemyData in middle.Enemies)
            {
                AddEnemy(enemyData, enemyData.TileX + 10, enemyData.TileY);
            }

            // End chunk
            for (var index = 0; index < exit.Tiles.Count; index++)
            {
                var tile = exit.Tiles[index];
                var x = index % 10 + 20;
                var y = index / 10;

                DrawTileByType(tile, x, 9 - y, ignoreScenePersists);
            }
            foreach (var enemyData in exit.Enemies)
            {
                AddEnemy(enemyData, enemyData.TileX + 20, enemyData.TileY);
            }
        }

        private void DrawFrameAndBackground(GameSession gameSession)
        {
            const int StartX = -2;
            const int EndX = 31;
            const int StaryY = -3;
            const int EndY = 11;

            var backgroundTile = gameSession.GetSavedBackgroundTile();
            if (backgroundTile == null)
            {
                backgroundTile = backgroundTiles[Random.Range(0, backgroundTiles.Length - 1)];
                gameSession.SaveBackgroundTile(backgroundTile);
            }

            // Background on game field + 1 tile extra
            for (var x = StartX; x <= EndX; x++)
            {
                for (var y = StaryY; y <= EndY; y++)
                {
                    backgroundTilemap.SetTile(new Vector3Int(x, y, 0), backgroundTile);
                }
            }

            // Top and bottom horizontal frame line
            for (var x = StartX; x <= EndX; x++)
            {
                foregroundTilemap.SetTile(new Vector3Int(x, -3, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, -2, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, -1, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, 10, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, 11, 0), foregroundRuleTile);
            }
            // Left and right vertical frame line
            for (var y = 0; y < 10; y++)
            {
                foregroundTilemap.SetTile(new Vector3Int(-2, y, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(-1, y, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(30, y, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(31, y, 0), foregroundRuleTile);
            }
        }

        private void AddEnemy(EnemyData enemy, int x, int y)
        {
            if ((int)enemy.Difficulty > (int)_difficultyLevel)
            {
                return;
            }

            switch (enemy.Type)
            {
                case EnemyType.Walker:
                    {
                        var instance = Instantiate(enemyWalker);
                        instance.transform.position = new Vector3(x + ObjectOffset, y + PlayerOffset, 0);
                        var randomFactor = Random.Range(-0.25f, 0.6f);
                        instance.SetSpeed(enemy.HorizontalPower + randomFactor);
                        instance.SetJumpPower(enemy.VerticalPower + randomFactor);
                        instance.SetDifficultyLevel(enemy.Difficulty);
                        break;
                    }
                case EnemyType.Flying:
                    {
                        var instance = Instantiate(enemyFlying);
                        instance.transform.position = new Vector3(x + ObjectOffset, y + ObjectOffset, 0);
                        instance.SetSpeed(enemy.HorizontalPower);
                        instance.SetJumpPower(enemy.VerticalPower);
                        instance.DistanceToFlyHorizontally = enemy.RangeHorizontal;
                        instance.DistanceToFlyVertically = enemy.RangeVertical;
                        instance.SetDifficultyLevel(enemy.Difficulty);
                        break;
                    }
            }
        }

        private void DrawTileByType(TileType tileType, int x, int y, bool ignoreScenePersists)
        {
            switch (tileType)
            {
                case TileType.Ground:
                    {
                        foregroundTilemap.SetTile(new Vector3Int(x, y, 0), foregroundRuleTile);
                        break;
                    }
                case TileType.Coin:
                    {
                        if (ignoreScenePersists) break;

                        InstantiateScenePersistObject(coin, x, y);
                        break;
                    }
                case TileType.Heart:
                    {
                        if (ignoreScenePersists) break;

                        InstantiateScenePersistObject(heart, x, y);
                        break;
                    }
                case TileType.Lamp:
                    {
                        if (ignoreScenePersists) break;

                        InstantiateScenePersistObject(lamp, x, y);
                        break;
                    }
                case TileType.Exit:
                    {
                        var instance = Instantiate(finish);
                        instance.transform.position = new Vector3(x + ObjectOffset, y + ObjectOffset, 0);
                        break;
                    }
                case TileType.Player:
                    {
                        var playerInstance = Instantiate(player);
                        playerInstance.transform.position = new Vector3(x + ObjectOffset, y + PlayerOffset, 0);
                        var vcam = FindObjectOfType<CinemachineVirtualCamera>();
                        vcam.LookAt = playerInstance.transform;
                        vcam.Follow = playerInstance.transform;
                        break;
                    }
                case TileType.Spikes:
                    {
                        hazardsTilemap.SetTile(new Vector3Int(x, y, 0), hazardsTile);
                        break;
                    }
            }
        }

        private void InstantiateScenePersistObject(MonoBehaviour obj, int x, int y)
        {
            var scenePersist = FindObjectOfType<ScenePersist>();
            var instance = Instantiate(obj, scenePersist.transform);
            instance.transform.position = new Vector3(x + ObjectOffset, y + 0.45f, 0);
        }

        private void Awake()
        {
            ConfigManager.FetchCompleted += ConfigManagerFetchCompleted;
            ConfigManager.FetchConfigs(
                new RemoteConfigs.Attributes.User(),
                new RemoteConfigs.Attributes.Application());
        }

        private void OnDestroy()
        {
            ConfigManager.FetchCompleted -= ConfigManagerFetchCompleted;
        }

        private void ConfigManagerFetchCompleted(ConfigResponse obj)
        {
            var difficulty = ConfigManager.appConfig.GetInt("DifficultyLevel");
            _difficultyLevel = (DifficultyLevelType)difficulty;

            Debug.Log($"Read level difficulty level: {difficulty} => {_difficultyLevel}");

            ClearInvalidEnemies(FindObjectsOfType<EnemyWalker>());
            ClearInvalidEnemies(FindObjectsOfType<EnemyFlying>());
        }

        private void ClearInvalidEnemies(Enemy[] enemies)
        {
            foreach (var enemy in enemies)
            {
                if (enemy.DifficultyLevel > _difficultyLevel)
                {
                    DestroyImmediate(enemy.gameObject);
                }
            }
        }
    }
}