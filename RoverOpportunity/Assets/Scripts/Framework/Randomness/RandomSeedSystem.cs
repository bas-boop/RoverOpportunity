using UnityEngine;
using Random = System.Random;

namespace Framework.Randomness
{
    public static class RandomSeedSystem
    {
        private static int _seed = 00000;
        private static Random _random;

        public static void SetSeed(string seed)
        {
            //Debug.Log($"SET SEED: {seed}");
            _seed = seed.GetHashCode();
            //Debug.Log($"SEED HASH: {_seed}");
            _seed = 1;
            _random = new (_seed);
        }

        public static double GetRandomDouble() => _random.NextDouble();

        public static int GetRandomInt() => _random.Next();
        
        public static int GetRandomInt(int min, int max) => _random.Next(min, max);

        public static float GetRandomFloat() => (float) GetRandomDouble();
        
        public static float GetRandomFloat(float min, float max) => (float) (_random.NextDouble() * (max - min) + min);

        public static Random GetRandom() => _random;
    }
}