using UnityEngine;
using UnityEngine.Events;

using Environment.LevelGeneration;
using Framework.Audio;
using Framework.Equipment;
using Framework.Event;
using Player.Upgrades;
using UI.Canvas.Upgrade;

namespace Framework.DeliverSystem
{
    public class Rock : Item
    {
        private const string UPGRADE_NAME_SLOT = "SecondSlot";
        private const string UPGRADE_NAME_AUTO_PICKUP = "AutoPickup";
        private const string UPGRADE_NAME_BIGGER_RANGE = "BiggerRange";
        private const int UPGRADE_MAX_SLOTS = 2;

        [Header("Audio")]
        [SerializeField] private SoundEffectInvoker soundEffectPickup;

        [Header("Settings")]
        [SerializeField] private Transform collider;
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private float obstacleRangDetection = 1;

        [Space(20)]
        [SerializeField] private UnityEvent<GameObject> onInteract = new ();
        [SerializeField] private UnityEvent<GameObject> onMagnate = new ();

        private ItemHolderConnector _itemHolderConnector;
        private RockPoolObject _poolObject;
        private int _amount = 1;

        private void OnEnable()
        {
            _itemHolderConnector = GetComponent<ItemHolderConnector>();

            UpgradeData upgradeDataMagnate = UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME_BIGGER_RANGE);
            
            if (upgradeDataMagnate != null)
                collider.localScale *= 2;
        }

        public override void Interact(Item otherItem)
        {
            if (UpgradeHolder.GetMechanicUpgradeData("AutoPickup"))
                return;
            
            base.Interact(otherItem);
            HandlePickup(otherItem);
        }

        public override void Equip(ItemHolder sender)
        {
            base.Equip(sender);
            soundEffectPickup.Play();
        }

        public override void Unequip()
        {
            base.Unequip();
            
            p_holder.ForgetItem();

            for (int i = 0; i < _amount; i++)
            {
                EventObserver.InvokeEvent(ObserverEventType.ROCK_DELIVERED);
            }
            
            if (_poolObject)
                _poolObject.ReturnToPool();
        }

        public void HandleOnPickup(GameObject otherItem)
        {
            if (UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME_AUTO_PICKUP))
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
                rock._poolObject.ReturnToPool();
            
            soundEffectPickup.Play();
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

        public void SetPoolObject(RockPoolObject target) => _poolObject = target;

        private void HandleMagnate()
        {
            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME_AUTO_PICKUP)
                || _amount >= UPGRADE_MAX_SLOTS)
                return;

            soundEffectPickup.Play();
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
                otherRock.soundEffectPickup.ForcePlay();
                otherRock._amount++;
                _itemHolderConnector.ForceSetItem(this);
                _poolObject.ReturnToPool();
                return;
            }

            soundEffectPickup.Play();
            _amount++;
            _itemHolderConnector.ForceSetItem(this);
        }
    }
}