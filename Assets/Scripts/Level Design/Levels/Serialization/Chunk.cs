using System.Collections.Generic;

namespace Assets.Scripts.Levels.Serialization
{
    public class Chunk
    {
        public int Id { get; set; }

        public List<TileType> Tiles { get; set; }

        public List<EnemyData> Enemies { get; set; }
    }
}