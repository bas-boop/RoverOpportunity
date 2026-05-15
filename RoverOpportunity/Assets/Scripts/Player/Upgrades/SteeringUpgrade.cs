using UnityEngine;

using Player.Movement;

namespace Player.Upgrades
{
    public sealed class SteeringUpgrade : Upgrade
    {
        [SerializeField] private Driver driver;
        [SerializeField] private float steeringToAdd = 30;
        
        public override void ActivateUpgrade() => driver.IncreaseSteering(steeringToAdd);
    }
}