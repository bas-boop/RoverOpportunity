using UnityEngine;
using UnityEngine.Events;

using Environment.LevelGeneration;
using Framework;
using Framework.Audio;
using Framework.Levels;
using Shaders;

namespace Environment
{
    public sealed class SandStorm : MonoBehaviour
    {
        private const int HUNDRED = 100;
        private const int FIVE = 5;
        
        [Header("References")]
        [SerializeField] private Timer timer;
        [SerializeField] private SandstormController sandstormController;
        [SerializeField] private GlobalParamSetterInstance paramSetterTimer;
        [SerializeField] private GlobalParamSetterInstance paramSetterSandstormTimer;
        
        [Header("Settings")]
        [SerializeField] private float stormStepAmount = 0.01f;
        [SerializeField] private float endIntensity = 1;

        [SerializeField] private UnityEvent onDoneStorming = new();
        
        private bool _canStorm;

        private float _intensity;

        private void Start()
        {
            if (LevelHolder.Exist)
            {
                LevelData levelData = LevelHolder.Instance.LevelsData.GetLevelData();
                stormStepAmount = levelData.sandstromSteps;
                timer.SetTime(levelData.timeBeforeSandstorm);
            }
            
            timer.RestartTimer();
        }

        private void Update()
        {
            if (timer.IsCounting)
                paramSetterTimer.Set(timer.GetCurrentTimerPercentage() * HUNDRED);
            
            if (!_canStorm
                || _intensity >= endIntensity)
                return;

            _intensity += stormStepAmount * Time.deltaTime;
            sandstormController.SetIntensity(_intensity);
            sandstormController.SetSpeed(_intensity * FIVE);
            paramSetterSandstormTimer.Set(HUNDRED - _intensity * HUNDRED);

            if (_intensity >= endIntensity)
                onDoneStorming?.Invoke();
        }

        public void SetCanStorm(bool target) => _canStorm = target;
    }
}