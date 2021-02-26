using Common.Levels;
using System.Collections.Generic;

namespace Assets.Scripts.Common.Levels.Serialization
{
    public class ChunksMiddle
    {
        public List<List<TileType>> HighEntryHighExit;

        public List<List<TileType>> HighEntryLowExit;

        public List<List<TileType>> LowEntryHighExit;

        public List<List<TileType>> LowEntryLowExit;
    }
}
