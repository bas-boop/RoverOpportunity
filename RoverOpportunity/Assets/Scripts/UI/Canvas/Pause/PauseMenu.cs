using UnityEngine;
using UnityEngine.Events;

using Framework.Audio;
using Framework.Extensions;

namespace UI.Canvas.Pause
{
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject visuals;

        [SerializeField] private UnityEvent onPause = new();
        [SerializeField] private UnityEvent onResume = new();
        
        private bool _isPaused;
        private float _previousGameState;

        public void Toggle()
        {
            _isPaused = !_isPaused;
            Time.timeScale = _isPaused ? 0 : 1;
            visuals.SetActive(_isPaused);

            if (_isPaused)
            {
                _previousGameState = GlobalParamSetter.GetGlobalParam(GlobalParams.GAMESTATE);
                GlobalParamSetter.SetGlobalParam(GlobalParams.GAMESTATE.GetStringValue(), 3);
                Debug.Log(_previousGameState);
                onPause?.Invoke();
            }
            else
            {
                GlobalParamSetter.SetGlobalParam(GlobalParams.GAMESTATE.GetStringValue(), _previousGameState);
                onResume?.Invoke();
            }
        }
    }
}