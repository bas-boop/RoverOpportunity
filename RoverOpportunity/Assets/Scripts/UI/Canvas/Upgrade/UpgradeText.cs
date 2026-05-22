using UnityEngine;

using Framework.Event;
using Framework.Score;

namespace UI.Canvas.Upgrade
{
    public sealed class UpgradeText : BaseText
    {
        [SerializeField] private UpgradeDataHolder upgradeDataHolder;
        [SerializeField] private Color canBuyColor = Color.green;
        [SerializeField] private Color cannotBuyColor = Color.red;
        [SerializeField] private Color boughtColor = Color.gray;

        private bool _isBought;
        
        private void Start()
        {
            if (!upgradeDataHolder)
                upgradeDataHolder = GetComponentInParent<UpgradeDataHolder>();
            
            UpdateText();
        }

        private void OnEnable()
        {
            upgradeDataHolder.AddListenerOnBought(ChangeToBought);
            EventObserver.AddListener(ObserverEventType.UPGRADE_BOUGHT, UpdateText);
        }

        private void OnDisable()
        {
            upgradeDataHolder.RemoveListenerOnBought(ChangeToBought);
            EventObserver.RemoveListener(ObserverEventType.UPGRADE_BOUGHT, UpdateText);
        }

        public void UpdateText()
        {
            if (_isBought)
                return;
            
            p_text.text = p_prefix + upgradeDataHolder.UpgradeData.upgradeName + p_infix + upgradeDataHolder.UpgradeData.cost + p_subfix;
            p_text.color = Points.Instance.GetProfit() >= upgradeDataHolder.UpgradeData.cost ? canBuyColor : cannotBuyColor;
        }

        private void ChangeToBought()
        {
            _isBought = true;
            p_text.color = boughtColor;
        }
    }
}