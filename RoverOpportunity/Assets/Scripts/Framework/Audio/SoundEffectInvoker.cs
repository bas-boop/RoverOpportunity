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
        [SerializeField] private bool shouldLoop;
        [SerializeField] private bool stopOnDestroy = true;
        [SerializeField] private STOP_MODE stopMode = STOP_MODE.ALLOWFADEOUT;
        
        private EventInstance _instance;
        private bool _isPlaying;

        private void Awake() => _instance = RuntimeManager.CreateInstance(eventRef);

        private void Start()
        {
            if (playOnStart)
                Play();
        }

        private void Update()
        {
            if (_isPlaying)
                CheckAndLoop();
        }

        private void OnDestroy()
        {
            if (stopOnDestroy)
                _instance.stop(stopMode);
        }
        
        public void Play()
        {
            if (_isPlaying)
                _instance.stop(STOP_MODE.ALLOWFADEOUT);

            DoPlay();
        }

        public void SoftPlay()
        {
            if (!_isPlaying)
                DoPlay();
        }

        public void ForcePlay()
        {
            _instance.stop(STOP_MODE.IMMEDIATE);
            DoPlay();
        }
        
        public void Stop()
        {
            if (!_isPlaying)
                return;

            _instance.stop(stopMode);
            _isPlaying = false;
        }

        private void DoPlay()
        {
            _instance.start();
            _isPlaying = true;
        }
        
        private void CheckAndLoop()
        {
            _instance.getPlaybackState(out PLAYBACK_STATE state);

            if (state != PLAYBACK_STATE.STOPPED)
                return;
            
            _isPlaying = false;
            
            if (shouldLoop)
                Play();
        }
    }
}