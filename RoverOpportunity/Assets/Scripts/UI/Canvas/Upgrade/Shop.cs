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
            Debug.Log("yes");

            if (Points.Instance.SubtractProfit(upgradeData.cost))
            {
                upgradeHolder.AddUpgrade(upgradeData);
                Debug.Log("maybe");
            }
        }
    }
}