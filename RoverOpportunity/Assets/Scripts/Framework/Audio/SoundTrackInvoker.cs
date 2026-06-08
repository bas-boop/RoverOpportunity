using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Framework.Audio
{
    public sealed class SoundTrackInvoker : Singleton<SoundTrackInvoker>
    {
        [SerializeField] private EventReference eventRef;
        [SerializeField] private bool playOnStart;
        [SerializeField] private bool shouldLoop;
        [SerializeField] private bool stopOnDestroy = true;
        [SerializeField] private STOP_MODE stopMode = STOP_MODE.ALLOWFADEOUT;
        
        private EventInstance _instance;
        private bool _isPlaying;

        protected override void Awake()
        {
            CanDestroyOnLoad = false;
            base.Awake();
            _instance = RuntimeManager.CreateInstance(eventRef);
        }

        private void Start()
        {
            if (playOnStart)
                Play();
        }

        private void Update()
        {
            if (shouldLoop
                && _isPlaying)
                CheckAndLoop();
        }

        private void OnDestroy()
        {
            if (stopOnDestroy)
                _instance.stop(stopMode);
        }
        
        public void Play()
        {
            _instance.start();
            _isPlaying = true;
        }

        public void CheckPlaying() => CheckAndLoop();

        private void CheckAndLoop()
        {
            _instance.getPlaybackState(out PLAYBACK_STATE state);

            if (state == PLAYBACK_STATE.STOPPED)
                Play();
        }
    }
}