using UnityEngine;

using Framework.Event;
using Framework.Score;
using UI.Canvas.GameHud;
using UI.Canvas.Menus;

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
            
            Points.Instance.ResetPointsAndProfit();
            EventObserver.InvokeEvent(ObserverEventType.GAME_END_LOSE);
        }

        public void SetWon(bool target)
        {
            _hasWonLevel = target;
            EventObserver.InvokeEvent(ObserverEventType.GAME_END_WON);
            SceneSwitchMenuOpener.Instance.OpenLevelMenu = true;
        }

        public void UpdateProfit() => Points.Instance.AddProfit(quotaText.GetProfit());
    }
}