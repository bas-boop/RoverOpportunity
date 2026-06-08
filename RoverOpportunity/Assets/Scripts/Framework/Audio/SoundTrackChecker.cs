using UnityEngine;

namespace Framework.Audio
{
    public sealed class SoundTrackChecker : MonoBehaviour
    {
        private void Start() => SoundTrackInvoker.Instance.CheckPlaying();
    }
}