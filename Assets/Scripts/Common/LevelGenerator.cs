using Cinemachine;
using Common.Levels;
using Entities.Enemy.Types;
using Entities.Player;
using Pickups;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Common
{
    public class LevelGenerator : MonoBehaviour
    {
        private const float ObjectOffset = 0.5f;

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

        private void Awake()
        {
            //player.transform.position = new Vector3(2, 2, 0);

            //var backgroundTile = backgroundTiles[Random.Range(0, backgroundTiles.Length - 1)];
            //for (var w = 0; w < 20; w++)
            //{
            //    for (var h = 0; h < 10; h++)
            //    {
            //        backgroundTilemap.SetTile(new Vector3Int(w, h, 0), backgroundTile);
            //    }
            //}
        }

        public void DrawFromChunks(List<TileType> entry, List<TileType> middle, List<TileType> exit)
        {
            var backgroundTile = backgroundTiles[Random.Range(0, backgroundTiles.Length - 1)];

            for (var x = -1; x <= 30; x++)
            {
                for (var y = -1; y <= 10; y++)
                {
                    backgroundTilemap.SetTile(new Vector3Int(x, y, 0), backgroundTile);
                }
            }

            for (var index = 0; index < entry.Count; index++)
            {
                var tile = entry[index];
                var x = index % 10;
                var y = index / 10;

                DrawTileByType(tile, x, 9 - y, backgroundTile);
            }
        }

        private void DrawTileByType(TileType tileType, int x, int y, Tile backgroundTile = null)
        {
            switch (tileType)
            {
                case TileType.Ground:
                    foregroundTilemap.SetTile(new Vector3Int(x, y, 0), foregroundRuleTile);
                    break;

                case TileType.Coin:
                    {
                        var scenePersist = FindObjectOfType<ScenePersist>();
                        var coinPickup = Instantiate(coin, scenePersist.transform);
                        coinPickup.transform.position = new Vector3(x + ObjectOffset, y + ObjectOffset, 0);
                        break;
                    }
                case TileType.Player:
                    {
                        var playerInstance = Instantiate(player);
                        playerInstance.transform.position = new Vector3(x + ObjectOffset, y + 1, 0);
                        var vcam = FindObjectOfType<CinemachineVirtualCamera>();
                        vcam.LookAt = playerInstance.transform;
                        vcam.Follow = playerInstance.transform;
                        break;
                    }
                case TileType.Spikes:
                    hazardsTilemap.SetTile(new Vector3Int(x, y, 0), hazardsTile);
                    break;
            }
        }
    }
}