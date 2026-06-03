using UnityEngine;
using UnityEngine.Events;

namespace Framework.Equipment
{
    public sealed class EventInteractable : Interactable
    {
        [SerializeField] private UnityEvent onInteract = new();

        public override void Interact() => onInteract?.Invoke();
    }
}