using FMODUnity;
using UnityEngine;

namespace UI.Canvas.Menus.Audio
{
    /// <summary>
    /// unfinnshed class, should be made some day
    /// </summary>
    public sealed class VolumeSlider : MonoBehaviour
    {
        [SerializeField] private string vcaPath = "vca:/Master";
        
        public void SetVolume(float value)
        {
            FMOD.RESULT result = RuntimeManager.GetVCA(vcaPath).setVolume(value);

            if (result != FMOD.RESULT.OK)
                Debug.LogError($"FMOD VCA '{vcaPath}' not found: {result}");
        }
    }
}