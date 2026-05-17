using UnityEngine;

using Player.Upgrades;

namespace UI.Canvas.Upgrade
{
    [CreateAssetMenu(fileName = "NewUpgrade", menuName = "Rover/Upgrade", order = 0)]
    public sealed class UpgradeData : ScriptableObject
    {
        public string upgradeName;
        public Sprite upgradeSprite;
        public int cost;
        public UpgradeType type;
        public StatUpgradeType statName;
        public string mechanicName;
    }
}