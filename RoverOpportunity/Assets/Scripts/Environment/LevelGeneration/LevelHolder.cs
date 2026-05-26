using UnityEngine;

using Framework;
using Framework.Levels;

namespace Environment.LevelGeneration
{
    public sealed class LevelHolder : Singleton<LevelHolder>
    {
        public int CurrentLevel { get; set; }
        
        [field: SerializeField] public LevelsData LevelsData { get; private set; }
    }
}