using UnityEngine;
using UnityEngine.Events;

using Framework.Equipment;
using Framework.Event;
using UI.Canvas;
using UI.Canvas.GameHud;

namespace Framework.DeliverSystem
{
    public sealed class DeliverPoint : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ItemHolder itemHolder;
        [SerializeField] private QuotaText quotaText;

        [Header("Values")]
        [SerializeField] private int quota = 3;
        
        [Header("Events")]
        [SerializeField] private UnityEvent onDeliver = new();
        [SerializeField] private UnityEvent onQuotaReached = new();

        private bool _isQuotaReached;
        
        private void Start() => quotaText.UpdateQuota(quota, 0);

        private void OnEnable() => EventObserver.AddListener(ObserverEventType.ROCK_DELIVERED, CallOnDeliver);

        private void OnDisable() => EventObserver.RemoveListener(ObserverEventType.ROCK_DELIVERED, CallOnDeliver);

        public void SetItemholderItemRange(bool target)
        {
            if (itemHolder.CurrentItem
                && itemHolder.CurrentItem is Rock rock)
                rock.SetRange(target);
        }
        
        private void CallOnDeliver()
        {
            Points.Instance.IncreasePoints();
            onDeliver?.Invoke();
            
            if (!_isQuotaReached
                && quotaText.GetCurrentQuota() >= quota)
            {
                _isQuotaReached = true;
                onQuotaReached?.Invoke();
            }
        }
    }
}