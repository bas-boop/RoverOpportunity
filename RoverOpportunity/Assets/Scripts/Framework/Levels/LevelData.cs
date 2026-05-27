namespace Framework.Levels
{
    [System.Serializable]
    public struct LevelData
    {
        public int quota;
        public float timeBeforeSandstorm;
        public float sandstromSteps;
        
        public LevelData(int target)
        {
            quota = target;
            timeBeforeSandstorm = target;
            sandstromSteps = target;
        }
    }
}