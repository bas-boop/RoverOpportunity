using UnityEngine;
using UnityEngine.Events;

using Environment.LevelGeneration;
using Framework;
using Framework.Levels;
using Shaders;

namespace Environment
{
    public sealed class SandStorm : MonoBehaviour
    {
        [SerializeField] private Timer timer;
        [SerializeField] private SandstormController sandstormController;
        [SerializeField] private float stormStepAmount = 0.01f;
        [SerializeField] private float endIntensity = 1;

        [SerializeField] private UnityEvent onDoneStorming = new();
        
        [SerializeField] private bool _canStorm;

        private float _intensity;

        private void Start()
        {
            if (LevelHolder.Exist)
            {
                LevelData levelData = LevelHolder.Instance.LevelsData.GetLevelData();
                stormStepAmount = levelData.sandstromSteps;
                timer.SetTime(levelData.timeBeforeSandstorm);
            }
            
            timer.StartTimer();
        }

        private void Update()
        {
            if (!_canStorm
                || _intensity >= endIntensity)
                return;

            _intensity += stormStepAmount * Time.deltaTime;
            sandstormController.SetIntensity(_intensity);
            sandstormController.SetSpeed(_intensity * 5);

            if (_intensity >= endIntensity)
                onDoneStorming?.Invoke();
        }

        public void SetCanStorm(bool target) => _canStorm = target;
    }
}