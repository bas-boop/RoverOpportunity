using UnityEngine;

using Framework.Extensions;

namespace Framework.Audio
{
    public sealed class GlobalParamSetterInstance : MonoBehaviour
    {
        [SerializeField] private GlobalParams globalParam;
        [SerializeField] private float startValue;
        [SerializeField] private bool setValueOnStart = true;

        private void Start()
        {
            if (setValueOnStart)
                SetGlobalParam(globalParam.GetStringValue(), startValue);
        }

        public void Set(float value) => SetGlobalParam(globalParam.GetStringValue(), value);

        public void SetGlobalParam(string paramName, float value) => GlobalParamSetter.SetGlobalParam(paramName, value);
    }
}