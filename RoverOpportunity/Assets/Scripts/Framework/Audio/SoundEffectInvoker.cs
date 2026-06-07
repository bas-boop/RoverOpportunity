using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Framework.Audio
{
    public sealed class SoundEffectInvoker : MonoBehaviour
    {
        [SerializeField] private EventReference eventRef;
        [SerializeField] private bool playOnStart;
        [SerializeField] private bool stopOnDestroy = true;
        [SerializeField] private STOP_MODE stopMode = STOP_MODE.ALLOWFADEOUT;
        
        private EventInstance _instance;

        private void Awake() => _instance = RuntimeManager.CreateInstance(eventRef);

        private void Start()
        {
            if (playOnStart)
                Play();
        }

        private void OnDestroy()
        {
            if (stopOnDestroy)
                _instance.stop(stopMode);
        }
        
        public void Play() => _instance.start();
    }
}