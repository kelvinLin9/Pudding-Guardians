namespace ProjectSurvivor.Systems
{
    public struct RunResultData
    {
        public bool IsVictory;
        public int LevelId;
        public int KillCount;
        public float SurvivalSeconds;
    }

    public static class RunResultRuntime
    {
        public static bool HasResult { get; private set; }
        public static RunResultData Current { get; private set; }

        public static void Set(RunResultData data)
        {
            Current = data;
            HasResult = true;
        }

        public static void Clear()
        {
            HasResult = false;
            Current = default;
        }
    }
}
