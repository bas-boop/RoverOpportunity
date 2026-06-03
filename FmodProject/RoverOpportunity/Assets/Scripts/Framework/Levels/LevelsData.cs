using UnityEngine;

using Environment.LevelGeneration;
using Framework.Extensions;

namespace Framework.Levels
{
    [CreateAssetMenu(fileName = "NewLevelsData", menuName = "Rover/Levels", order = 0)]
    public sealed class LevelsData : ScriptableObject
    {
        [SerializeField] private LevelData[] levelDatas;

        private bool _isEndless;

        public LevelData GetLevelData() => _isEndless
            ? GetRandomLevelData()
            : GetLevelData(LevelHolder.Instance.CurrentLevel);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns>Returns -1 when given index is under or over levelDatas lenght</returns>
        public LevelData GetLevelData(int index)
        {
            if (index < 0
                || index > levelDatas.Length)
                return new (-1);

            return levelDatas[index];
        }

        public LevelData GetRandomLevelData() => CollectionExtensions.GetRandomItem(levelDatas);

        public int GetLevelAmount() => levelDatas.Length;

        public void SetEndless(bool target) => _isEndless = target;
    }
}