using UnityEngine;

using Framework;
using Framework.Levels;

namespace Environment.LevelGeneration
{
    public sealed class LevelHolder : Singleton<LevelHolder>
    {
        public int CurrentLevel { get; set; }
        public bool IsEndless { get; private set; }
        
        [field: SerializeField] public LevelsData LevelsData { get; private set; }
        
        public void SetEndless(bool target)
        {
            IsEndless = target;
            LevelsData.SetEndless(IsEndless);
        }
    }
}