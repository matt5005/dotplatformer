using Entities.Enemy.Types;
using System.Collections.Generic;

namespace Assets.Scripts.Levels
{
    public class LevelChunk
    {
        public List<TileField> Tiles { get; set; }

        public List<EnemyWalker> EnemyWalkers { get; set; }

        public List<EnemyFlying> EnemiyFliers { get; set; }
    }
}