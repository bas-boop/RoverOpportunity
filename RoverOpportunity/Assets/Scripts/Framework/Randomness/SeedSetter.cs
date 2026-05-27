using UnityEngine;

using Environment.LevelGeneration;

namespace Framework.Randomness
{
    public sealed class SeedSetter : MonoBehaviour
    {
        private const int ENDLESS_LEVEL_AMOUNT = 999;
        
        private string _seed = "00000";
        
        private void Start()
        {
            _seed = DiceRoller.Roll(5, 10).ToString();
            RandomSeedSystem.SetSeed(_seed);

            int levelAmount = LevelHolder.Instance.LevelsData.GetLevelAmount();
            
            for (int i = 0; i < levelAmount; i++)
            {
                string randomLevelSeed = RandomSeedSystem.GetRandomFloat().ToString();
                LevelSeeds.AddSeed(randomLevelSeed);
            }

            for (int i = 0; i < ENDLESS_LEVEL_AMOUNT; i++)
            {
                string randomLevelSeed = RandomSeedSystem.GetRandomFloat().ToString();
                LevelSeeds.AddEndlessSeed(randomLevelSeed);
            }
        }
    }
}