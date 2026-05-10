using UnityEngine;

namespace Framework.ButtonPromptSystem
{
    public sealed class ButtonPrompConnector : MonoBehaviour
    {
        public void CallButtonPrompt(PromptPriority prio) => ButtonPrompt.Instance.CallButtonPrompt(prio);
    }
}