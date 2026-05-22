using UnityEngine;

using Framework;

namespace UI.Canvas.Menus
{
    public sealed class SceneSwitchMenuOpener : Singleton<SceneSwitchMenuOpener>
    {
        public bool OpenLevelMenu { get; set; }
    }
}