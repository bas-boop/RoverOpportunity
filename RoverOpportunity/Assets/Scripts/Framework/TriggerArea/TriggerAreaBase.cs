using System.Linq;
using UnityEngine;
using UnityEngine.Events;

using Framework.Attributes;

namespace Framework.TriggerArea
{
    public abstract class TriggerAreaBase : MonoBehaviour
    {
        [SerializeField, Tag] protected string[] tagsToTriggerWith = { "Player" };
        [SerializeField] protected TriggerBehaviour behaviour;
        [SerializeField] protected bool isOneTimeUse;
        [SerializeField] protected bool shouldKeepRenderer;

        [Space(20)]
        [SerializeField] private UnityEvent<GameObject> onEnter = new();
        [SerializeField] private UnityEvent<GameObject> onExit = new();

        protected bool p_isTriggered;
        
        protected void HandleEnter(GameObject other)
        {
            if (behaviour == TriggerBehaviour.EXIT_ONLY
                || CheckOneTimeUse()
                || !HandleTags(other))
                return;

            p_isTriggered = true;
            onEnter?.Invoke(other);
        }

        protected void HandleExit(GameObject other)
        {
            if (behaviour == TriggerBehaviour.ENTER_ONLY
                || CheckOneTimeUse()
                || !HandleTags(other))
                return;

            p_isTriggered = true;
            onExit?.Invoke(other);
        }

#if UNITY_EDITOR
        protected abstract void UpdateShape();
#endif

        private bool HandleTags(GameObject other) => tagsToTriggerWith.Any(other.CompareTag);
        private bool CheckOneTimeUse() => isOneTimeUse && p_isTriggered;
    }
}