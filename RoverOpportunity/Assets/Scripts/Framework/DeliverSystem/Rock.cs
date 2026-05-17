using UnityEngine;

using Framework.Equipment;
using Framework.Event;
using Player.Upgrades;

namespace Framework.DeliverSystem
{
    public class Rock : Item
    {
        private const string UPGRADE_NAME = "SecondSlot";
        private const int UPGRADE_MAX_SLOTS = 2;
        
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private float obstacleRangDetection = 1;
        
        private int _amount = 1;

        public override void Interact(Item otherItem)
        {
            base.Interact(otherItem);

            if (!UpgradeHolder.GetMechanicUpgradeData(UPGRADE_NAME)
                || _amount >= UPGRADE_MAX_SLOTS
                || otherItem is not Rock rock)
                return;
            
            _amount++;
            Destroy(rock.gameObject);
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

        public bool CheckSpawnLocation()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, obstacleRangDetection, obstacleMask);
            return colliders.Length < 1;
        }
    }
}