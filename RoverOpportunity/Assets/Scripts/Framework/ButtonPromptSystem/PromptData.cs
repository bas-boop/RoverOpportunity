using UnityEngine;
using UnityEngine.Events;

namespace Framework.ButtonPromptSystem
{
    public sealed class PromptData : MonoBehaviour
    {
        [field: SerializeField] public bool canPrompt = true;
        [field: SerializeField] public PromptPriority PromptPriority { get; private set; }
        [SerializeField] private UnityEvent onPrompt;

        public void SetCanPrompt(bool target) => canPrompt = target;

        public void SetOnPrompt(UnityEvent target) => onPrompt = target;
        
        public void CallOnPrompt() => onPrompt?.Invoke();
    }
}