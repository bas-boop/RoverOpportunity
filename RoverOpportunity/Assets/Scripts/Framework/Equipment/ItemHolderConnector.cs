using UnityEngine;

namespace Framework.Equipment
{
    public sealed class ItemHolderConnector : MonoBehaviour
    {
        [SerializeField] private bool shouldLogFoundObject;
        
        private ItemHolder _itemHolder;

        private void Start()
        {
            _itemHolder = FindAnyObjectByType<ItemHolder>();
            
            if (shouldLogFoundObject)
                Debug.Log(_itemHolder.gameObject.name);
        }

        public void SetItem(GameObject targetItem) => _itemHolder.SetItem(targetItem);

        public void UnSelectItem() => _itemHolder.UnSelectItem();
    }
}