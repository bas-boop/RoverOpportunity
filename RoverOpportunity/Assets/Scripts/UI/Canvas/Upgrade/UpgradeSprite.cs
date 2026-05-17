using UnityEngine;
using UnityEngine.UI;

namespace UI.Canvas.Upgrade
{
    [RequireComponent(typeof(Image))]
    public sealed class UpgradeSprite : MonoBehaviour
    {
        [SerializeField] private UpgradeDataHolder upgradeDataHolder;
        [SerializeField] private Image image;
        [SerializeField] private float boughtAlpha = 0.5f;

        private void Start()
        {
            if (!upgradeDataHolder)
                upgradeDataHolder = GetComponentInParent<UpgradeDataHolder>();

            image.sprite = upgradeDataHolder.UpgradeData.upgradeSprite;
        }
        
        private void OnEnable() => upgradeDataHolder.AddListenerOnBought(ChangeToBought);

        private void OnDisable() => upgradeDataHolder.RemoveListenerOnBought(ChangeToBought);

        private void ChangeToBought() => image.color = new (image.color.r, image.color.g, image.color.b, boughtAlpha);
    }
}