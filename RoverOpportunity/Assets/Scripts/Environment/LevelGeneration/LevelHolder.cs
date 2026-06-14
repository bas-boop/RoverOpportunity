using System.Collections.Generic;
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

        private readonly Dictionary<int, List<Vector2>> _levelRockPositions = new ();
        
        public void SetEndless(bool target)
        {
            IsEndless = target;
            LevelsData.SetEndless(IsEndless);
        }

        public void AddLevelRockPositions(int index, List<Vector2> positions)
        {
            if (IsEndless)
                return;
            
            _levelRockPositions.Add(index, positions);
        }

        public List<Vector2> GetLevelRockPositions(int index)
        {
            if (_levelRockPositions.ContainsKey(index))
                return IsEndless ? null : _levelRockPositions[index];
            
            return null;
        }
    }
}