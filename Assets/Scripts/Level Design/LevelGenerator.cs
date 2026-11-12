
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

        private GameplayDifficultyProfile _activeProfile;
        private float _effectiveHazardDensityMultiplier;
        private int _effectiveMaximumEnemyCount;
        private int _spawnedEnemyCount;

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
            var gameSession = FindAnyObjectByType<GameSession>();
            _activeProfile = gameSession != null ? gameSession.GetDifficultyProfile() :
                GameplayDifficultyProfile.ForCompletedLevels(0);
            DifficultyLevel = _activeProfile.MaximumEnemyDifficulty;
            var retryAssistance = gameSession != null && gameSession.IsRetryAssistanceActive;
            _effectiveHazardDensityMultiplier = retryAssistance ?
                Mathf.Max(0.1f, _activeProfile.HazardDensityMultiplier * 0.65f) :
                _activeProfile.HazardDensityMultiplier;
            _effectiveMaximumEnemyCount = retryAssistance ?
                Mathf.Max(0, _activeProfile.MaximumEnemyCount - 1) :
                _activeProfile.MaximumEnemyCount;
            if (retryAssistance)
            {
                Debug.Log("Retry assistance active: reducing hazards and enemy budget for this attempt.");
            }
            _spawnedEnemyCount = 0;
            var ignoreScenePersists = !gameSession.LoadNextLevel;

            var backgroundTileIndex = Random.Range(0, backgroundTiles.Length);
            int foregroundBackgroundTileIndex;
            do
            {
                foregroundBackgroundTileIndex = Random.Range(0, backgroundTiles.Length);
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
            var profile = _activeProfile ?? GameplayDifficultyProfile.ForCompletedLevels(0);
            if ((int)enemy.Difficulty > (int)profile.MaximumEnemyDifficulty ||
                _spawnedEnemyCount >= _effectiveMaximumEnemyCount ||
                enemy.Type == EnemyType.Flying && !profile.FlyersEnabled)
            {
                return;
            }

            _spawnedEnemyCount++;

            switch (enemy.Type)
            {
                case EnemyType.Walker:
                    {
                        var instance = Instantiate(enemyWalker);
                        instance.transform.position = new Vector3(x + ObjectOffset, y + PlayerOffset, 0);
                        var randomFactor = Random.Range(-0.25f, 0.6f);
                        instance.SetSpeed((enemy.HorizontalPower + randomFactor) * profile.EnemySpeedMultiplier);
                        instance.SetJumpPower((enemy.VerticalPower + randomFactor) * profile.EnemySpeedMultiplier);
                        instance.SetDifficultyLevel(enemy.Difficulty);
                        break;
                    }
                case EnemyType.Flying:
                    {
                        var instance = Instantiate(enemyFlying);
                        instance.transform.position = new Vector3(x + ObjectOffset, y + ObjectOffset, 0);
                        instance.SetSpeed(enemy.HorizontalPower * profile.EnemySpeedMultiplier);
                        instance.SetJumpPower(enemy.VerticalPower * profile.EnemySpeedMultiplier);
                        instance.distanceToFlyHorizontally = enemy.RangeHorizontal * profile.EnemySpeedMultiplier;
                        instance.distanceToFlyVertically = enemy.RangeVertical * profile.EnemySpeedMultiplier;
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

                        var coinInstance = InstantiateScenePersistObject(coin, x, y);
                        if (ShouldSpawnTimePickup(x, y))
                        {
                            var coinPickup = coinInstance.GetComponent<CoinPickup>();
                            if (coinPickup != null)
                            {
                                coinPickup.enabled = false;
                            }

                            var timePickup = coinInstance.gameObject.AddComponent<TimePickup>();
                            timePickup.Configure(_activeProfile.TimePickupSeconds);
                        }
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
                        var vcam = FindAnyObjectByType<Unity.Cinemachine.CinemachineVirtualCameraBase>();
                        vcam.LookAt = playerInstance.transform;
                        vcam.Follow = playerInstance.transform;
                        break;
                    }
                case TileType.Spikes:
                    {
                        if (ShouldSpawnHazard(x, y))
                        {
                            hazardsTilemap.SetTile(new Vector3Int(x, y, 0), hazardsTile);
                        }
                        break;
                    }
            }
        }

        private bool ShouldSpawnHazard(int x, int y)
        {
            var profile = _activeProfile ?? GameplayDifficultyProfile.ForCompletedLevels(0);
            var hazardDensityMultiplier = _effectiveHazardDensityMultiplier > 0f ?
                _effectiveHazardDensityMultiplier : profile.HazardDensityMultiplier;
            if (hazardDensityMultiplier >= 0.99f)
            {
                return true;
            }

            if (hazardDensityMultiplier <= 0.01f)
            {
                return false;
            }

            var completedLevels = FindAnyObjectByType<GameSession>()?.GetLevelsCompleted() ?? 0;
            var value = Mathf.Sin((x + completedLevels * 31) * 12.9898f +
                                  (y + completedLevels * 17) * 78.233f) * 43758.5453f;
            value -= Mathf.Floor(value);
            return value <= hazardDensityMultiplier;
        }

        private bool ShouldSpawnTimePickup(int x, int y)
        {
            var profile = _activeProfile ?? GameplayDifficultyProfile.ForCompletedLevels(0);
            if (profile.TimePickupSeconds <= 0 || profile.TimePickupChance <= 0f || x < 10)
            {
                return false;
            }

            var completedLevels = FindAnyObjectByType<GameSession>()?.GetTotalLevelsCompleted() ?? 0;
            var value = Mathf.Sin((x + completedLevels * 47) * 17.123f +
                                  (y + completedLevels * 13) * 31.731f) * 15731.743f;
            value -= Mathf.Floor(value);
            return value <= profile.TimePickupChance;
        }

        private MonoBehaviour InstantiateScenePersistObject(MonoBehaviour obj, int x, int y)
        {
            var scenePersist = FindAnyObjectByType<ScenePersist>();
            var instance = Instantiate(obj, scenePersist.transform);
            instance.transform.position = new Vector3(x + ObjectOffset, y + 0.45f, 0);
            return instance;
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
            var profile = _activeProfile ?? GameplayDifficultyProfile.ForCompletedLevels(0);
            var difficulty = RemoteConfigService.Instance.appConfig.GetInt(
                "DifficultyLevel", (int)profile.MaximumEnemyDifficulty);
            difficulty = Mathf.Clamp(difficulty, (int)DifficultyLevelType.Easy, (int)profile.MaximumEnemyDifficulty);
            DifficultyLevel = (DifficultyLevelType)difficulty;

            Debug.Log($"Read level difficulty level: {difficulty} => {DifficultyLevel}");

            ClearInvalidEnemies(FindObjectsByType<EnemyWalker>());
            ClearInvalidEnemies(FindObjectsByType<EnemyFlying>());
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
