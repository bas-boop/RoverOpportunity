using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

using Environment.LevelGeneration;
using Framework;
using Framework.Levels;

namespace Environment
{
    public sealed class SandStorm : MonoBehaviour
    {
        [SerializeField] private Timer timer;
        [SerializeField] private Image image;
        [SerializeField] private float stormStepAmount = 0.01f;
        [SerializeField] private float startAlpha = 0;
        [SerializeField] private float endAlpha = 0.5f;

        [SerializeField] private UnityEvent onDoneStorming = new();
        
        [SerializeField] private bool _canStorm;

        private void Awake()
        {
            Color color = image.color;
            color.a = startAlpha;
            image.color = color;
        }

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
                || image.color.a >= endAlpha)
                return;

            Color color = image.color;
            color.a += stormStepAmount * Time.deltaTime;
            image.color = color;
            
            if (image.color.a >= endAlpha)
                onDoneStorming?.Invoke();
        }

        public void SetCanStorm(bool target) => _canStorm = target;
    }
}