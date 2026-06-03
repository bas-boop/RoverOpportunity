using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using UI.Canvas.Upgrade;

namespace Player.Upgrades
{
    public sealed class UpgradeHolder : MonoBehaviour
    {
        [SerializeField] private SpeedUpgrade speedUpgrade;
        [SerializeField] private AccelerationUpgrade accelerationUpgrade;
        [SerializeField] private SteeringUpgrade steeringUpgrade;
        
        private static readonly List<UpgradeData> _upgrades = new();

        private void Start()
        {
            foreach (UpgradeData upgrade in _upgrades)
            {
                switch (upgrade.type)
                {
                    case UpgradeType.NONE:
                    default:
                        break;
                    case UpgradeType.STAT_BOOST:
                        HandleStatUpgrade(upgrade);
                        break;
                    case UpgradeType.NEW_MECHANIC:
                        HandleMechanicUpgrade(upgrade);
                        break;
                }
            }
        }

        public void AddUpgrade(UpgradeData upgradeData) => _upgrades.Add(upgradeData);

        public static UpgradeData GetMechanicUpgradeData(string name)
            => _upgrades.FirstOrDefault(upgradeData => upgradeData.mechanicName == name);

        private void HandleStatUpgrade(UpgradeData upgrade)
        {
            switch (upgrade.statName)
            {
                default:
                case StatUpgradeType.NONE:
                    break;
                case StatUpgradeType.SPEED:
                    speedUpgrade.ActivateUpgrade();
                    break;
                case StatUpgradeType.STEERING:
                    steeringUpgrade.ActivateUpgrade();
                    break;
                case StatUpgradeType.HEALTH:
                    break;
                case StatUpgradeType.ACCELERATION:
                    accelerationUpgrade.ActivateUpgrade();
                    break;
            }
        }
        
        private void HandleMechanicUpgrade(UpgradeData upgrade)
        {
            Transform childMechanic = transform.Find(upgrade.mechanicName);
            
            if (childMechanic)
                childMechanic.gameObject.SetActive(true);
            else
                Debug.LogError(upgrade.mechanicName);
        }
    }
}