using UnityEngine;

using Framework;
using Player.Upgrades;

namespace UI.Canvas.Upgrade
{
    public sealed class Shop : MonoBehaviour
    {
        [SerializeField] private UpgradeHolder upgradeHolder;
        
        public void BuyUpgrade(UpgradeData upgradeData)
        {
            if (Points.Instance.SubtractProfit(upgradeData.cost))
                upgradeHolder.AddUpgrade(upgradeData);
        }
    }
}