using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

using Framework.Audio;
using Framework.Event;
using Framework.Score;
using Player.Upgrades;

namespace UI.Canvas.Upgrade
{
    public sealed class Shop : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private SoundEffectInvoker soundEffectInvoker;
        
        [Header("Upgrades")]
        [SerializeField] private UpgradeHolder upgradeHolder;
        [SerializeField] private UpgradeDataHolder[] upgradeDataHolders;
        [SerializeField] private List<UpgradeData> upgrades;

        private void Start()
        {
            foreach (UpgradeDataHolder dataHolder in upgradeDataHolders)
            {
                dataHolder.UpgradeData = GetRandomUpgrade();
            }
        }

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
            soundEffectInvoker.Play();
            EventObserver.InvokeEvent(ObserverEventType.UPGRADE_BOUGHT);
            return true;
        }
        
        private UpgradeData GetRandomUpgrade()
        {
            int r = Random.Range(0, upgrades.Count);
            UpgradeData randomUpgrade = upgrades[r];

            if (randomUpgrade.type == UpgradeType.NEW_MECHANIC
                && UpgradeHolder.GetMechanicUpgradeData(randomUpgrade.mechanicName))
            {
                upgrades.Remove(randomUpgrade);
                return GetRandomUpgrade();
            }
            
            upgrades.Remove(randomUpgrade);
            return randomUpgrade;
        }
    }
}