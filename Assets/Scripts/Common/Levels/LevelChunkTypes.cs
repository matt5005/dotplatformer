namespace Assets.Scripts.Common.Levels
{
    public enum ChunkEntryType
    {
        LowExit = 0,
        HighExit = 1
    }

    public enum ChunkMiddleType
    {
        LowEntryLowExit = 0,
        LowEntryHighExit = 1,
        HighEntryLowExit = 2,
        HighEntryHighExit = 3,
    }

    public enum ChunkExitType
    {
        LowEntry = 0,
        HighEntry = 1
    }
}
