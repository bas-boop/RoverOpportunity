using System;

namespace UI.Canvas.GameHud
{
    public sealed class MissionText : BaseText
    {
        public void UpdateText(int quota) => p_text.text = $"{p_prefix} {quota} {p_subfix}";
    }
}