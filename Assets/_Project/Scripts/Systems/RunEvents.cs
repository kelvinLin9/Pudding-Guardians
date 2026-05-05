namespace ProjectSurvivor.Systems
{
    public readonly struct RunStartedEvent
    {
        public RunStartedEvent(int levelId)
        {
            LevelId = levelId;
        }

        public int LevelId { get; }
    }

    public readonly struct RunEndedEvent
    {
        public RunEndedEvent(RunResultData result)
        {
            Result = result;
        }

        public RunResultData Result { get; }
    }
}
