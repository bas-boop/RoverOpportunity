using UnityEngine;

namespace UI.Canvas.Menus
{
    public sealed class SceneSwitchMenuOpenerConnector : MonoBehaviour
    {
        public void SetMainMenuToOpen() => SceneSwitchMenuOpener.Instance.OpenLevelMenu = false;
        
        public void SetLevelSelectToOpen() => SceneSwitchMenuOpener.Instance.OpenLevelMenu = true;
    }
}