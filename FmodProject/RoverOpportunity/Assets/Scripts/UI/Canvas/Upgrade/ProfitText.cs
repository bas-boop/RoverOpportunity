using Framework.Score;

namespace UI.Canvas.Upgrade
{
    public sealed class ProfitText : BaseText
    {
        private void OnEnable() => UpdateText();

        public void UpdateText()
        {
            int p = Points.Instance.GetProfit();
            p_text.text = p_prefix + p + p_subfix;
        }
    }
}