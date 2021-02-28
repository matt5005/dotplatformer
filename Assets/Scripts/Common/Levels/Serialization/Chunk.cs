using Common.Levels;
using System.Collections.Generic;

namespace Assets.Scripts.Common.Levels.Serialization
{
    public class Chunk
    {
        public List<TileType> Tiles { get; set; }

        public List<EnemyData> Enemies { get; set; }
    }
}