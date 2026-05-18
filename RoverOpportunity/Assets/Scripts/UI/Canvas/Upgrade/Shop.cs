using UnityEngine;

using Framework;
using Framework.Event;
using Player.Upgrades;

namespace UI.Canvas.Upgrade
{
    public sealed class Shop : MonoBehaviour
    {
        [SerializeField] private UpgradeHolder upgradeHolder;
        
        public void BuyUpgrade(UpgradeDataHolder upgradeDataHolder)
        {
            if (upgradeDataHolder.IsBought
                || !BuyUpgrade(upgradeDataHolder.UpgradeData))
                return;
            
            upgradeDataHolder.UpgradeIsBought();
        }
        
        private bool BuyUpgrade(UpgradeData upgradeData)
        {
            if (!Points.Instance.SubtractProfit(upgradeData.cost))
                return false;
            
            upgradeHolder.AddUpgrade(upgradeData);
            EventObserver.InvokeEvent(ObserverEventType.UPGRADE_BOUGHT);
            return true;
        }
    }
}