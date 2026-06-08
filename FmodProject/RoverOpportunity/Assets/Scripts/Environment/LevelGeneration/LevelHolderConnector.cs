using UnityEngine;

namespace Environment.LevelGeneration
{
    public sealed class LevelHolderConnector : MonoBehaviour
    {
        public void SetCurrentLevel(int target) => LevelHolder.Instance.CurrentLevel = target;

        public void SetEndless(bool target) => LevelHolder.Instance.SetEndless(target);
    }
}