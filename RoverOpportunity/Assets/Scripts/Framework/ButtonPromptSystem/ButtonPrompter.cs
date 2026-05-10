using System.Collections.Generic;
using UnityEngine;

using Framework.Equipment;

namespace Framework.ButtonPromptSystem
{
    public sealed class ButtonPrompter : MonoBehaviour
    {
        [Tooltip("Which prompts this object wants to display, in priority order.")]
        [SerializeField] private List<PromptInfo> requestedPrompts;
 
        [Tooltip("Optional: if set, pick-up prompts are hidden while this item is equipped.")]
        [SerializeField] private BaseInteractable trackedItem;
 
        public IReadOnlyList<PromptInfo> RequestedPrompts => requestedPrompts;

        private Item _itemToTrack;
        private Interactable _interactableToTrack;

        private void Start()
        {
            switch (trackedItem)
            {
                case Item item:
                    _itemToTrack = item;
                    return;
                case Interactable interactable:
                    _interactableToTrack = interactable;
                    return;
                default:
                    Debug.LogError($"{gameObject.name} has not a correct component in {trackedItem}");
                    break;
            }
        }

        public void Reg()
        {
            if (trackedItem != null
                && GetItem())
                return;
 
            ButtonPrompt.Instance.Register(this);
        }

        public void Un()
        {
            ButtonPrompt.Instance.Unregister(this);
        }
 
        public void RefreshPrompts()
        {
            bool shouldShow = trackedItem == null || !GetItem();
 
            if (shouldShow)
                ButtonPrompt.Instance.Register(this);
            else
                ButtonPrompt.Instance.Unregister(this);
        }

        private bool GetItem()
        {
            if (_interactableToTrack != null)
                return true;

            return _itemToTrack != null
                   && _itemToTrack.IsEquipped;
        }
    }
}