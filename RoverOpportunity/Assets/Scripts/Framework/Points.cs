namespace Framework
{
    public sealed class Points : Singleton<Points>
    {
        private int _points;
        private int _profit;
        
        protected override void Awake()
        {
            base.Awake();
            CanDestroyOnLoad = false;
        }

        public void IncreasePoints() => _points++;

        public void Reset()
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
    }
}