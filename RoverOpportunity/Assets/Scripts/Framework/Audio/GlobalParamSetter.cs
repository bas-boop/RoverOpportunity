using FMOD;
using FMODUnity;
using Debug = UnityEngine.Debug;

using Framework.Extensions;

namespace Framework.Audio
{
    public static class GlobalParamSetter
    {
        public static void SetGlobalParam(string paramName, float value)
        {
            RESULT result = RuntimeManager.StudioSystem.getParameterByName(paramName, out float _);

            if (result != 0)
            {
                Debug.LogError($"Failed to param {paramName}!");
                return;
            }
            
            RuntimeManager.StudioSystem.setParameterByName(paramName, value);
            Debug.Log($"{paramName} {value}");
        }

        public static void SetGlobalParam(GlobalParams paramName, float value)
        {
            SetGlobalParam(paramName.GetStringValue(), value);
        }
    }
}