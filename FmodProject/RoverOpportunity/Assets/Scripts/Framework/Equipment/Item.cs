using UnityEngine;

namespace Framework.Equipment
{
    public class Item : MonoBehaviour
    {
        public bool IsEquipped { get; protected set; }

        protected ItemHolder p_holder;
        
        public virtual void Equip(ItemHolder sender)
        {
            p_holder = sender;
            IsEquipped = true;
        }

        public virtual void Unequip()
        {
            IsEquipped = false;
        }
        
        public virtual void Interact(Item otherItem) { }
    }
}