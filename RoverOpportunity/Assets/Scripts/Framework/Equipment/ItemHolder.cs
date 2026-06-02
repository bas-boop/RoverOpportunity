    using UnityEngine;

    using Framework.Extensions;

    namespace Framework.Equipment
    {
        public sealed class ItemHolder : MonoBehaviour
        {
            public Item CurrentItem { get; private set; }
            public Item ItemToEquip { get; private set; }
            public Interactable Interactable { get; private set; }

            public void HandelInput()
            {
                if (CurrentItem)
                    UseItem(ItemToEquip);
                else
                {
                    if (Interactable)
                    {
                        Interactable.Interact();
                        return;
                    }

                    ForceSetItem(ItemToEquip);
                }
            }
            
            public void SetItem(GameObject targetItem)
            {
                if (targetItem.TryGetComponent(out Item item))
                    ItemToEquip = item;
                
                if (targetItem.TryGetComponent(out Interactable interactable))
                    Interactable = interactable;
            }

            public void UnSelectItem()
            {
                ItemToEquip = null;
                Interactable = null;
            }

            public void ForceSetItem(Item targetItem)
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