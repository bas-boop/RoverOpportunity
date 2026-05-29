using UnityEngine;

using Player.Movement;

namespace Player.Upgrades
{
    public sealed class AccelerationUpgrade : Upgrade
    {
        [SerializeField] private Driver driver;
        [SerializeField] private float speedToAdd = 1;
        
        public override void ActivateUpgrade() => driver.IncreaseAcceleration(speedToAdd);
    }
}