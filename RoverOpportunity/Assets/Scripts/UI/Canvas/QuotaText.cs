using TMPro;
using UnityEngine;

namespace UI.Canvas
{
    [RequireComponent(typeof(TMP_Text))]
    public sealed class QuotaText : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField] private string prefix;
        [SerializeField] private string subfix;

        private int _quota;
        private int _currentQuota;
        
        private void Awake()
        {
            if (!text)
                text = GetComponent<TMP_Text>();
        }

        public void UpdateQuota(int quota, int currentQuota)
        {
            _quota = quota;
            _currentQuota = currentQuota;
            text.text = $"{prefix}{_currentQuota}/{_quota}{subfix}";
        }
        
        public void UpdateQuota(int currentQuota)
        {
            _currentQuota = currentQuota;
            text.text = $"{prefix}{_currentQuota}/{_quota}{subfix}";
        }

        public void AddOneToQuota()
        {
            _currentQuota++;
            text.text = $"{prefix}{_currentQuota}/{_quota}{subfix}";
        }

        public int GetCurrentQuota() => _currentQuota;
    }
}