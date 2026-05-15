using System;
using UnityEngine;

namespace UI.Canvas.Upgrade
{
    public sealed class UpgradeDataHolder : MonoBehaviour
    {
        [field: SerializeField] public UpgradeData UpgradeData { get; private set; }

        public bool IsBought { get; private set; }
        public bool yes;
        
        public event Action OnBought;

        public void UpgradeIsBought()
        {
            IsBought = true;
            OnBought?.Invoke();
        }

        public void AddListenerOnBought(Action func) => OnBought += func;

        public void RemoveListenerOnBought(Action func) => OnBought -= func;
    }
}