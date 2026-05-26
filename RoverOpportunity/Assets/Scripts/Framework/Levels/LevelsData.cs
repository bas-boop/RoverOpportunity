using UnityEngine;

using Environment.LevelGeneration;

namespace Framework.Levels
{
    [CreateAssetMenu(fileName = "NewLevelsData", menuName = "Rover/Levels", order = 0)]
    public sealed class LevelsData : ScriptableObject
    {
        [SerializeField] private LevelData[] levelDatas;

        public LevelData GetLevelData() => GetLevelData(LevelHolder.Instance.CurrentLevel);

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

        public int GetLevelAmount() => levelDatas.Length;
    }
}