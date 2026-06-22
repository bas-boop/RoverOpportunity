using Environment.LevelGeneration;

namespace Framework.Score
{
    public sealed class Points : Singleton<Points>
    {
        private int _points;
        private int _profit;
        private int _levelProgress;
        
        protected override void Awake()
        {
            base.Awake();
            CanDestroyOnLoad = false;
        }

        public void IncreasePoints() => _points++;

        public void ResetPointsAndProfit()
        {
            _points = 0;
            _profit = 0;
        }

        public int GetPoints() => _points;

        public void AddProfit(int amount)
        {
            if (amount <= 0)
                return;

            _profit += amount;
        }

        public bool SubtractProfit(int amount)
        {
            if (amount > _profit
                || amount < 0)
                return false;

            _profit -= amount;
            return true;
        }

        public int GetProfit() => _profit;

        public void IncreaseLevelProgress()
        {
            if (LevelHolder.Instance.CurrentLevel == _levelProgress)
                _levelProgress++;
        }

        public void SetLevelProgress(int target) => _levelProgress = target;

        public int GetLevelProgress() => _levelProgress;
    }
}