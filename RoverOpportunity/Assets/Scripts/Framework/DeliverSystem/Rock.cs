using UnityEngine;

using Framework.Equipment;
using Framework.Event;
using Player.Upgrades;
using UnityEngine.Events;

namespace Framework.DeliverSystem
{
    public class Rock : Item
    {
        private const string UPGRADE_NAME = "SecondSlot";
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
            Do(otherItem);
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

        public void OnInteract(GameObject otherItem)
        {
            if (UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME))
                onMagnate?.Invoke(otherItem);
            else
                onInteract?.Invoke(gameObject);
        }

        public void Do(Item otherItem)
        {
            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME)
                || _amount >= UPGRADE_MAX_SLOTS
                || otherItem is not Rock rock)
                return;
            
            if (_itemHolderConnector.CurrentItem
                && UPGRADE_MAX_SLOTS > rock._amount)
                Destroy(rock.gameObject);
            
            _amount++;
            _itemHolderConnector.ForceSetItem(this);
        }
        
        public void Do(GameObject otherItem)
        {
            Item i = _itemHolderConnector.CurrentItem;
            
            if (i)
                YesOther();
            else
                NoOther();
        }
        
        public bool CheckSpawnLocation()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, obstacleRangDetection, obstacleMask);
            return colliders.Length < 1;
        }

        private void NoOther()
        {
            Debug.Log(_amount + " " + UPGRADE_MAX_SLOTS);

            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME)
                || _amount >= UPGRADE_MAX_SLOTS)
                return;

            _itemHolderConnector.ForceSetItem(this);
            Debug.Log(_amount + " " + UPGRADE_MAX_SLOTS);
        }

        private void YesOther()
        {
            Debug.Log("yes");
            
            Item i = _itemHolderConnector.ItemToEquip;
            Item i2 = _itemHolderConnector.CurrentItem;

            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME)
                || _amount >= UPGRADE_MAX_SLOTS
                || (i && i is not Rock))
            {
                Debug.Log("fail");
                return;
            }

            Rock rock = i as Rock;
            Rock rock2 = i2 as Rock;

            Debug.Log($"{rock}\n{rock2._amount}\n{i2}");

            if (UPGRADE_MAX_SLOTS > rock2._amount)
            {
                if (rock
                    && i2)
                {
                    Debug.Log(gameObject.name + " " + UPGRADE_MAX_SLOTS + " " + _amount);
                    Destroy(rock.gameObject);
                    rock2._amount++;
                    _itemHolderConnector.ForceSetItem(this);
                    return;
                }

                _amount++;
                _itemHolderConnector.ForceSetItem(this);
                Debug.Log("here");
            }
        }
    }
}