using UnityEngine;

using Environment.LevelGeneration;

namespace Framework.Randomness
{
    public sealed class SeedSetter : MonoBehaviour
    {
        [SerializeField] private int levelAmount = 5;
        
        private string _seed = "00000";
        
        private void Awake()
        {
            _seed = DiceRoller.Roll(5, 10).ToString();
            Debug.Log(_seed);
            RandomSeedSystem.SetSeed(_seed);

            for (int i = 0; i < levelAmount; i++)
            {
                string randomLevelSeed = RandomSeedSystem.GetRandomFloat().ToString();
                LevelSeeds.AddSeed(randomLevelSeed);
            }
        }
    }
}