using UnityEngine;

using Framework;
using Framework.Event;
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
                return;
            
            Points.Instance.Reset();
            EventObserver.InvokeEvent(ObserverEventType.GAME_END_LOSE);
        }

        public void SetWon(bool target)
        {
            _hasWonLevel = target;
            EventObserver.InvokeEvent(ObserverEventType.GAME_END_WON);
        }

        public void UpdateProfit() => Points.Instance.AddProfit(quotaText.GetProfit());
    }
}