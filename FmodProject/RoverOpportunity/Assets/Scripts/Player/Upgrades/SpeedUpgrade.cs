using UnityEngine;

using Player.Movement;

namespace Player.Upgrades
{
    public sealed class SpeedUpgrade : Upgrade
    {
        [SerializeField] private Driver driver;
        [SerializeField] private float speedToAdd = 2;
        
        public override void ActivateUpgrade() => driver.IncreaseTopSpeed(speedToAdd);
    }
}