using UnityEngine;
using UnityEngine.Events;

using Framework.Equipment;
using Framework.Event;
using Player.Upgrades;

namespace Framework.DeliverSystem
{
    public class Rock : Item
    {
        private const string UPGRADE_NAME_SLOT = "SecondSlot";
        private const string UPGRADE_NAME_MAGNATE = "RockMagnate";
        private const int UPGRADE_MAX_SLOTS = 2;
        
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private float obstacleRangDetection = 1;

        [SerializeField] private UnityEvent<GameObject> onInteract = new ();
        [SerializeField] private UnityEvent<GameObject> onMagnate = new ();

        private ItemHolderConnector _itemHolderConnector;
        private int _amount = 1;

        private void Awake() => _itemHolderConnector = GetComponent<ItemHolderConnector>();

        public override void Interact(Item otherItem)
        {
            base.Interact(otherItem);
            HandlePickup(otherItem);
        }

        public override void Unequip()
        {
            base.Unequip();
            
            p_holder.ForgetItem();

            for (int i = 0; i < _amount; i++)
            {
                EventObserver.InvokeEvent(ObserverEventType.ROCK_DELIVERED);
            }
            
            Destroy(gameObject);
        }

        public void HandleOnPickup(GameObject otherItem)
        {
            if (UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME_MAGNATE))
                onMagnate?.Invoke(otherItem);
            else
                onInteract?.Invoke(gameObject);
        }

        public void HandlePickup(Item otherItem)
        {
            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME_SLOT)
                || _amount >= UPGRADE_MAX_SLOTS
                || otherItem is not Rock rock)
                return;
            
            if (_itemHolderConnector.CurrentItem
                && UPGRADE_MAX_SLOTS > rock._amount)
                Destroy(rock.gameObject);
            
            _amount++;
            _itemHolderConnector.ForceSetItem(this);
        }
        
        public void HandleMagnatePickup()
        {
            Item currentItem = _itemHolderConnector.CurrentItem;
            
            if (currentItem)
                HandleMagnateWithOtherItem(currentItem);
            else
                HandleMagnate();
        }
        
        public bool CheckSpawnLocation()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, obstacleRangDetection, obstacleMask);
            return colliders.Length < 1;
        }

        private void HandleMagnate()
        {
            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME_MAGNATE)
                || _amount >= UPGRADE_MAX_SLOTS)
                return;

            _itemHolderConnector.ForceSetItem(this);
        }

        private void HandleMagnateWithOtherItem(Item currentItem)
        {
            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME_SLOT)
                || _amount >= UPGRADE_MAX_SLOTS)
                return;

            Rock otherRock = currentItem as Rock;

            if (UPGRADE_MAX_SLOTS <= otherRock._amount)
                return;
            
            if (currentItem)
            {
                Destroy(gameObject);
                otherRock._amount++;
                _itemHolderConnector.ForceSetItem(this);
                return;
            }

            _amount++;
            _itemHolderConnector.ForceSetItem(this);
        }
    }
}