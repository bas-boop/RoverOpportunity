using UnityEngine;

using Framework.Equipment;

namespace Framework.ButtonPromptSystem
{
    public class ButtonPromptChecker : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour buttonPrompter;

        public void SetPrompt(bool target)
        {
            if (target)
            {
                switch (buttonPrompter)
                {
                    case Item { IsEquipped: false }:
                        gameObject.SetActive(true);
                        return;
                    case Interactable:
                        gameObject.SetActive(true);
                        return;
                }
            }
            
            gameObject.SetActive(false);
        }

        public void Test(PromptData yes)
        {
            
        }
    }
}