using UnityEngine;

namespace UI.Canvas.Upgrade
{
    [CreateAssetMenu(fileName = "NewUpgrade", menuName = "Rover/Upgrade", order = 0)]
    public sealed class UpgradeData : ScriptableObject
    {
        public string upgradeName;
        public int cost;
        public UpgradeType type;
    }
}