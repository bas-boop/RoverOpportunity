using System;
using UnityEngine;

using Framework.Equipment;
using Framework.Event;

namespace Framework.DeliverSystem
{
    public sealed class Rock : Item
    {
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private float obstacleRangDetection = 1;
        
        private bool _isInRange;

        public override void Interact()
        {
            base.Interact();

            if (!_isInRange)
                return;
            
            p_holder.ForgetItem();
            EventObserver.InvokeEvent(ObserverEventType.ROCK_DELIVERED);
            Destroy(gameObject);
        }

        public void SetRange(bool target) => _isInRange = target;

        public bool CheckSpawnLocation()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, obstacleRangDetection, obstacleMask);
            return colliders.Length < 1;
        }
    }
}