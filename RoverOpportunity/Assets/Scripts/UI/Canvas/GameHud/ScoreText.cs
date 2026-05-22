using Framework;
using Framework.Score;

namespace UI.Canvas.GameHud
{
    public sealed class ScoreText : BaseText
    {
        private void Start() => p_text.text = $"{p_prefix}{Points.Instance.GetPoints()}{p_subfix}";
    }
}