using UnityEngine;

using Framework.Extensions;

namespace Framework.Equipment
{
    public sealed class ItemHolder : MonoBehaviour
    {
        public Item CurrentItem { get; private set; }
        
        private Item _itemToEquip;
        private Interactable _interactable;

        public void HandelInput()
        {
            if (CurrentItem)
                UseItem(_itemToEquip);
            else
            {
                if (_interactable)
                {
                    _interactable.Interact();
                    return;
                }

                SetItem(_itemToEquip);
            }
        }
        
        public void SetItem(GameObject targetItem)
        {
            if (targetItem.TryGetComponent(out Item item))
                _itemToEquip = item;
            
            if (targetItem.TryGetComponent(out Interactable interactable))
                _interactable = interactable;
        }

        public void UnSelectItem()
        {
            _itemToEquip = null;
            _interactable = null;
        }

        public void SetItem(Item targetItem)
        {
            if (targetItem == null
                || targetItem == CurrentItem
                || targetItem.IsEquipped)
                return;

            if (CurrentItem)
                Unequip();
            
            Equip(targetItem);
        }

        public void ForgetItem()
        {
            CurrentItem = null;
        }
        
        public void Unequip()
        {
            if (!CurrentItem)
                return;
            
            CurrentItem.transform.SetParent(null);
            CurrentItem.Unequip();
            CurrentItem = null;
        }

        private void UseItem(Item itemToEquip)
        {
            if (CurrentItem)
                CurrentItem.Interact(itemToEquip);
        }

        private void Equip(Item targetItem)
        {
            CurrentItem = targetItem;
            CurrentItem.Equip(this);
            transform.SetObjectAsChild(CurrentItem.transform);
        }
    }
}