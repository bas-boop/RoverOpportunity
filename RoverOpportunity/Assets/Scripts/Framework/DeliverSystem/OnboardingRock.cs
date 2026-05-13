using UnityEngine;
using UnityEngine.Events;

using Framework.Equipment;

namespace Framework.DeliverSystem
{
    public class OnboardingRock : Rock
    {
        [SerializeField] private UnityEvent onEquip = new();
        
        public override void Equip(ItemHolder sender)
        {
            base.Equip(sender);
            onEquip?.Invoke();
        }
    }
}