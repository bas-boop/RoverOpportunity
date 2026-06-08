namespace UI.Canvas.GameHud
{
    public sealed class QuotaText : BaseText
    {
        private int _quota;
        private int _currentQuota;

        public void UpdateQuota(int quota, int currentQuota)
        {
            _quota = quota;
            _currentQuota = currentQuota;
            p_text.text = $"{p_prefix}{_currentQuota}/{_quota}{p_subfix}";
        }
        
        public void UpdateQuota(int currentQuota)
        {
            _currentQuota = currentQuota;
            p_text.text = $"{p_prefix}{_currentQuota}/{_quota}{p_subfix}";
        }

        public void AddOneToQuota()
        {
            _currentQuota++;
            p_text.text = $"{p_prefix}{_currentQuota}/{_quota}{p_subfix}";
        }

        public int GetCurrentQuota() => _currentQuota;

        public int GetProfit() => _currentQuota - _quota;
    }
}