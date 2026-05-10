using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.ButtonPromptSystem
{
    public sealed class ButtonPrompt : Singleton<ButtonPrompt>
    {
        [SerializeField] private List<PromptData> allPrompts;
 
        private readonly Stack<ButtonPrompter> _prompterStack = new();
 
        protected override void Awake()
        {
            base.Awake();
            CanDestroyOnLoad = true;
            HideAll();
        }

        public void CallButtonPrompt(PromptPriority prio)
        {
            foreach (PromptData promptData in allPrompts.Where(promptData => promptData.PromptPriority == prio))
            {
                promptData.CallOnPrompt();
            }
        }
        
        public void Register(ButtonPrompter prompter)
        {
            Debug.Log("reg1");
            
            if (_prompterStack.Contains(prompter))
                return;

            Debug.Log("reg2");
            
            HideAll();
 
            _prompterStack.Push(prompter);
            Show(prompter.RequestedPrompts);
        }
 
        public void Unregister(ButtonPrompter prompter)
        {
            if (!_prompterStack.Contains(prompter))
                return;
 
            ButtonPrompter[] temp = _prompterStack.ToArray().Where(p => p != prompter).ToArray();
            _prompterStack.Clear();
 
            for (int i = temp.Length - 1; i >= 0; i--)
                _prompterStack.Push(temp[i]);
 
            HideAll();
 
            if (_prompterStack.Count > 0)
                Show(_prompterStack.Peek().RequestedPrompts);
        }
 
        private void Show(IEnumerable<PromptInfo> requested)
        {
            foreach (PromptInfo promptInfo in requested)
            {
                Debug.Log("uyhbeg");
                
                PromptData match = allPrompts.FirstOrDefault(p => p.PromptPriority == promptInfo.promptPriority
                                                                            && p.canPrompt);

                if (match != null)
                {
                    match.gameObject.SetActive(true);
                    match.SetOnPrompt(promptInfo.onPrompt);
                }
            }
        }
 
        private void HideAll()
        {
            foreach (PromptData prompt in allPrompts)
                prompt.gameObject.SetActive(false);
        }
    }
}