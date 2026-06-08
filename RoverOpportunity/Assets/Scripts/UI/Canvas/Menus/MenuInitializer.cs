using UnityEngine;
using UnityEngine.Events;

namespace UI.Canvas.Menus
{
    public sealed class MenuInitializer : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuObject;
        [SerializeField] private GameObject levelMenuObject;

        [SerializeField] private UnityEvent onMainMenu = new();
        [SerializeField] private UnityEvent onOpenLevelMenu = new();
        
        private void Start()
        {
            if (SceneSwitchMenuOpener.Instance.OpenLevelMenu)
            {
                levelMenuObject.SetActive(true);
                mainMenuObject.SetActive(false);
                onOpenLevelMenu?.Invoke();
            }
            else
            {
                mainMenuObject.SetActive(true);
                levelMenuObject.SetActive(false);
                onMainMenu?.Invoke();
            }
        }
    }
}