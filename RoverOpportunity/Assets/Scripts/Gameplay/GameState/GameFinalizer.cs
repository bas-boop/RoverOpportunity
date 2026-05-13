using UnityEngine;

using Framework;
using UI.Canvas.GameHud;

namespace Gameplay.GameState
{
    public sealed class GameFinalizer : MonoBehaviour
    {
        [SerializeField] private QuotaText quotaText;
        
        private bool _hasWonLevel;
        
        private void OnDestroy()
        {
            if (_hasWonLevel)
            {
                Points.Instance.AddProfit(quotaText.GetProfit());
            }
            else
            {
                Points.Instance.Reset();
            }
        }

        public void SetWon(bool target) => _hasWonLevel = target;
    }
}