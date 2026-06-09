namespace Framework.Levels
{
    [System.Serializable]
    public struct LevelData
    {
        public int quota;
        public int boulderAmount;
        public int rockAmount;
        public float timeBeforeSandstorm;
        public float sandstromSteps;
        
        public LevelData(int target)
        {
            quota = target;
            boulderAmount = target;
            rockAmount = target;
            timeBeforeSandstorm = target;
            sandstromSteps = target;
        }
    }
}