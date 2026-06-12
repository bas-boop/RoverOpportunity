using UnityEngine;

namespace Framework.Equipment
{
    public sealed class ItemHolderConnector : MonoBehaviour
    {
        public Item CurrentItem => _itemHolder.CurrentItem;
        public Item ItemToEquip => _itemHolder.ItemToEquip;
        public Interactable Interactable => _itemHolder.Interactable;

        [SerializeField] private bool shouldLogFoundObject;
        
        private ItemHolder _itemHolder;

        private void OnEnable()
        {
            _itemHolder = FindAnyObjectByType<ItemHolder>();
            
            if (shouldLogFoundObject)
                Debug.Log(_itemHolder.gameObject.name);
        }

        public void SetItem(GameObject targetItem) => _itemHolder.SetItem(targetItem);

        public void ForceSetItem(Item targetItem)
        {
            if (!_itemHolder.CurrentItem)
                _itemHolder.ForceSetItem(targetItem);
        }

        public void UnSelectItem() => _itemHolder.UnSelectItem();

        public bool HasItem() => _itemHolder.CurrentItem != null;
    }
}