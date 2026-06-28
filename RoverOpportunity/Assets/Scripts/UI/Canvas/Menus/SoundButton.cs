using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using Framework.Audio;

namespace UI.Canvas.Menus
{
    [RequireComponent(typeof(SoundEffectInvoker), typeof(SoundEffectInvoker))]
    public class SoundButton : Button
    {
        [SerializeField] private SoundEffectInvoker soundPress;
        [SerializeField] private SoundEffectInvoker soundHover;

        protected override void Start()
        {
            base.Start();
            
            if (soundPress)
                onClick.AddListener(soundPress.Play);
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            
            if (soundHover)
                soundHover.Play();
        }
    }
}