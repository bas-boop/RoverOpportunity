using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Environment.LevelGeneration
{
    public static class LevelSeeds
    {
        private static List<string> _seeds = new ();

        public static void AddSeed(string targetSeed)
        {
            if (_seeds.Any(currentSeed => currentSeed == targetSeed))
                return;

            _seeds.Add(targetSeed);
        }

        public static string GetSeed(int levelIndex)
        {
            if (levelIndex < 0
                || levelIndex > _seeds.Count)
                return null;

            Debug.Log(_seeds.Count + " " + levelIndex);
            return _seeds[levelIndex];
        }
    }
}