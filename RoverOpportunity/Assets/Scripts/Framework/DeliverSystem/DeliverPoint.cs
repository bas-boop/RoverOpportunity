using UnityEngine;
using UnityEngine.Events;

using Environment.LevelGeneration;
using Framework.Equipment;
using Framework.Event;
using Framework.Score;
using UI.Canvas.GameHud;

namespace Framework.DeliverSystem
{
    public sealed class DeliverPoint : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ItemHolder itemHolder;
        [SerializeField] private MissionText missionText;
        [SerializeField] private QuotaText quotaText;
        [SerializeField] private bool isOnboarding;
        
        [Header("Events")]
        [SerializeField] private UnityEvent onDeliver = new();
        [SerializeField] private UnityEvent onQuotaReached = new();

        private int _quota = 1;
        private bool _isQuotaReached;
        
        private void Start()
        {
            if (!isOnboarding
                && LevelHolder.Exist)
                _quota = LevelHolder.Instance.LevelsData.GetLevelData().quota;
            
            if (missionText)
                missionText.UpdateText(_quota);
            
            if (quotaText)
                quotaText.UpdateQuota(_quota, 0);
        }

        private void OnEnable() => EventObserver.AddListener(ObserverEventType.ROCK_DELIVERED, CallOnDeliver);

        private void OnDisable() => EventObserver.RemoveListener(ObserverEventType.ROCK_DELIVERED, CallOnDeliver);
        
        private void CallOnDeliver()
        {
            Points.Instance.IncreasePoints();
            onDeliver?.Invoke();
            
            if (!_isQuotaReached
                && quotaText.GetCurrentQuota() >= _quota)
            {
                _isQuotaReached = true;
                onQuotaReached?.Invoke();
            }
        }
    }
}