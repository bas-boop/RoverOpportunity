namespace Framework
{
    public sealed class Points : Singleton<Points>
    {
        private int _points;
        
        protected override void Awake()
        {
            base.Awake();
            CanDestroyOnLoad = false;
        }

        public void IncreasePoints() => _points++;

        public int GetAndResetPoints()
        {
            int p = _points;
            _points = 0;
            return p;
        }
    }
}