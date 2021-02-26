namespace Assets.Scripts.Common.Levels
{
    public class TileField
    {
        private int _index;

        public TileField(int index)
        {
            _index = index;
        }

        public int Index
        {
            get { return _index; }
            private set
            {
                _index = value;
                Y = (value / 10) - 1;
                X = (value % 10) - 1;
            }
        }

        public int X { get; private set; }

        public int Y { get; private set; }
    }
}