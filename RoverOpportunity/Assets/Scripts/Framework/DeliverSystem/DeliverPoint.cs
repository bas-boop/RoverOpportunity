using UnityEngine;

using Framework.Equipment;

namespace Framework.DeliverSystem
{
    public sealed class DeliverPoint : MonoBehaviour
    {
        [SerializeField] private ItemHolder itemHolder;

        public void SetItemholderItemRange(bool target)
        {
            if (itemHolder.CurrentItem
                && itemHolder.CurrentItem is Rock rock)
                rock.SetRange(target);
        }
    }
}