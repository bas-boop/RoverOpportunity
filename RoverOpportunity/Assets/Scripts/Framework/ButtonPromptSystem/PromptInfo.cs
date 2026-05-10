using System;
using UnityEngine.Events;

namespace Framework.ButtonPromptSystem
{
    [Serializable]
    public struct PromptInfo
    {
        public PromptPriority promptPriority;
        public UnityEvent onPrompt;
    }
}