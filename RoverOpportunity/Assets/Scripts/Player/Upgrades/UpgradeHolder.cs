using System.Collections.Generic;
using UnityEngine;

using UI.Canvas.Upgrade;

namespace Player.Upgrades
{
    public sealed class UpgradeHolder : MonoBehaviour
    {
        private static readonly List<UpgradeData> _upgrades = new();

        private void Awake()
        {
            Debug.Log(_upgrades.Count);
            
            foreach (UpgradeData upgrade in _upgrades)
            {
                Debug.Log(upgrade.upgradeName);
                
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

        private void HandleStatUpgrade(UpgradeData upgrade)
        {
            Debug.Log($"Added stat {upgrade.upgradeName}");
        }
        
        private void HandleMechanicUpgrade(UpgradeData upgrade)
        {
            Debug.Log($"Added mechanic {upgrade.upgradeName}");
        }
    }
}