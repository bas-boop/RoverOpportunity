using Gameplay;
using UnityEngine;

namespace UI.Canvas.GameHud
{
    public sealed class HealthText : BaseText
    {
        [SerializeField] private Health health;
        
        public void UpdateText() => p_text.text = p_prefix + health.CurrentHealth + p_subfix;
    }
}