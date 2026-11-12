
using Entities.Enemy;
using Entities.Enemy.Types;
using Entities.Player;
using Level_Design.Levels;
using Level_Design.Levels.Serialization;
using Pickups;
using RemoteConfigs;
using Unity.Services.RemoteConfig;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Level_Design
{
    public class LevelGenerator : MonoBehaviour
    {
        private DifficultyLevelType DifficultyLevel { get; set; } = DifficultyLevelType.Hard;

        private const int GameFrameStartX = -2;
        private const int GameFrameEndX = 31;
        private const int GameFrameStaryY = -3;
        private const int GameFrameEndY = 11;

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
        [SerializeField] private Tilemap foregroundBackgroundTilemap;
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
            var ignoreScenePersists = !gameSession.LoadNextLevel;

            var backgroundTileIndex = Random.Range(0, backgroundTiles.Length - 1);
            int foregroundBackgroundTileIndex;
            do
            {
                foregroundBackgroundTileIndex = Random.Range(0, backgroundTiles.Length - 1);
            }
            while (backgroundTileIndex == foregroundBackgroundTileIndex && backgroundTiles.Length > 1);

            var backgroundTile = gameSession.GetSavedBackgroundTile();
            if (backgroundTile == null)
            {
                backgroundTile = backgroundTiles[backgroundTileIndex];
                gameSession.SaveBackgroundTile(backgroundTile);
            }

            var foregroundBackgroundTile = gameSession.GetSavedForegroundBackgroundTile();
            if (foregroundBackgroundTile == null)
            {
                foregroundBackgroundTile = backgroundTiles[foregroundBackgroundTileIndex];
                gameSession.SaveForegroundBackgroundTile(foregroundBackgroundTile);
            }

            DrawFrameAndBackground(gameSession, backgroundTile, foregroundBackgroundTile);

            // Entry chunk
            for (var index = 0; index < entry.Tiles.Count; index++)
            {
                var tile = entry.Tiles[index];
                var x = index % 10;
                var y = index / 10;

                DrawTileByType(tile, x, 9 - y, ignoreScenePersists, foregroundBackgroundTile);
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

                DrawTileByType(tile, x, 9 - y, ignoreScenePersists, foregroundBackgroundTile);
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

                DrawTileByType(tile, x, 9 - y, ignoreScenePersists, foregroundBackgroundTile);
            }
            foreach (var enemyData in exit.Enemies)
            {
                AddEnemy(enemyData, enemyData.TileX + 20, enemyData.TileY);
            }
        }

        private void DrawFrameAndBackground(GameSession gameSession, Tile backgroundTile, Tile foregroundBackgroundTile)
        {
            // Background on game field + 1 tile extra
            for (var x = GameFrameStartX; x <= GameFrameEndX; x++)
            {
                for (var y = GameFrameStaryY; y <= GameFrameEndY; y++)
                {
                    backgroundTilemap.SetTile(new Vector3Int(x, y, 0), backgroundTile);
                }
            }

            // Top and bottom horizontal frame line
            for (var x = GameFrameStartX; x <= GameFrameEndX; x++)
            {
                foregroundTilemap.SetTile(new Vector3Int(x, -3, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, -2, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, -1, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, 10, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(x, 11, 0), foregroundRuleTile);

                foregroundBackgroundTilemap.SetTile(new Vector3Int(x, -3, 0), foregroundBackgroundTile);
                foregroundBackgroundTilemap.SetTile(new Vector3Int(x, -2, 0), foregroundBackgroundTile);
                foregroundBackgroundTilemap.SetTile(new Vector3Int(x, -1, 0), foregroundBackgroundTile);
                foregroundBackgroundTilemap.SetTile(new Vector3Int(x, 10, 0), foregroundBackgroundTile);
                foregroundBackgroundTilemap.SetTile(new Vector3Int(x, 11, 0), foregroundBackgroundTile);
            }
            // Left and right vertical frame line
            for (var y = 0; y < 10; y++)
            {
                foregroundTilemap.SetTile(new Vector3Int(-2, y, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(-1, y, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(30, y, 0), foregroundRuleTile);
                foregroundTilemap.SetTile(new Vector3Int(31, y, 0), foregroundRuleTile);

                foregroundBackgroundTilemap.SetTile(new Vector3Int(-2, y, 0), foregroundBackgroundTile);
                foregroundBackgroundTilemap.SetTile(new Vector3Int(-1, y, 0), foregroundBackgroundTile);
                foregroundBackgroundTilemap.SetTile(new Vector3Int(30, y, 0), foregroundBackgroundTile);
                foregroundBackgroundTilemap.SetTile(new Vector3Int(31, y, 0), foregroundBackgroundTile);
            }
        }

        private void AddEnemy(EnemyData enemy, int x, int y)
        {
            if ((int)enemy.Difficulty > (int)DifficultyLevel)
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
                        instance.distanceToFlyHorizontally = enemy.RangeHorizontal;
                        instance.distanceToFlyVertically = enemy.RangeVertical;
                        instance.SetDifficultyLevel(enemy.Difficulty);
                        break;
                    }
            }
        }

        private void DrawTileByType(TileType tileType, int x, int y, bool ignoreScenePersists, Tile foregroundBackgroundTile)
        {
            switch (tileType)
            {
                case TileType.Ground:
                    {
                        foregroundTilemap.SetTile(new Vector3Int(x, y, 0), foregroundRuleTile);
                        foregroundBackgroundTilemap.SetTile(new Vector3Int(x, y, 0), foregroundBackgroundTile);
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
                        var vcam = FindObjectOfType<Unity.Cinemachine.CinemachineVirtualCamera>();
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
            RemoteConfigService.Instance.FetchCompleted += ConfigManagerFetchCompleted;
            RemoteConfigService.Instance.FetchConfigs(
                new Attributes.User(),
                new Attributes.Application());
        }

        private void OnDestroy()
        {
            RemoteConfigService.Instance.FetchCompleted -= ConfigManagerFetchCompleted;
        }

        private void ConfigManagerFetchCompleted(ConfigResponse obj)
        {
            var difficulty = RemoteConfigService.Instance.appConfig.GetInt("DifficultyLevel", 1);
            DifficultyLevel = (DifficultyLevelType)difficulty;

            Debug.Log($"Read level difficulty level: {difficulty} => {DifficultyLevel}");

            ClearInvalidEnemies(FindObjectsOfType<EnemyWalker>());
            ClearInvalidEnemies(FindObjectsOfType<EnemyFlying>());
        }

        private void ClearInvalidEnemies(Enemy[] enemies)
        {
            foreach (var enemy in enemies)
            {
                if (enemy.DifficultyLevel > DifficultyLevel)
                {
                    DestroyImmediate(enemy.gameObject);
                }
            }
        }
    }
}
