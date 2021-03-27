using Newtonsoft.Json;

namespace Assets.Scripts.Levels.Serialization
{
    public class EnemyData
    {
        public float HorizontalPower { get; set; }

        public float VerticalPower { get; set; }

        public float RangeHorizontal { get; set; }

        public float RangeVertical { get; set; }

        public int TileX { get; set; }

        public int TileY { get; set; }

        public EnemyType Type { get; set; }

        public DifficultyLevelType Difficulty { get; set; }

        [JsonIgnore]
        public bool IsDestroyed { get; set; }
    }
}