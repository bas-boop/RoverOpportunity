using UnityEngine;
using UnityEngine.UI;

namespace UI.Canvas.Menus
{
    public sealed class QuitButton : SoundButton
    {
        protected override void Start()
        {
            base.Start();
            
#if !UNITY_WEBGL
            onClick.AddListener(Application.Quit);
#else
            gameObject.SetActive(false);
#endif
        }
    }
}