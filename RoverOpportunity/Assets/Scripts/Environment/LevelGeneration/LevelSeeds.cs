using System.Collections.Generic;
using System.Linq;
using CollectionExtensions = Framework.Extensions.CollectionExtensions;

namespace Environment.LevelGeneration
{
    public static class LevelSeeds
    {
        private static List<string> _seeds = new ();
        private static List<string> _endlessSeeds = new ();

        public static void AddSeed(string targetSeed)
        {
            if (_seeds.Any(currentSeed => currentSeed == targetSeed))
                return;

            _seeds.Add(targetSeed);
        }
        
        public static void AddEndlessSeed(string targetSeed)
        {
            if (_endlessSeeds.Any(currentSeed => currentSeed == targetSeed))
                return;

            _endlessSeeds.Add(targetSeed);
        }

        public static string GetSeed(int levelIndex)
        {
            if (levelIndex < 0
                || levelIndex > _seeds.Count)
                return null;

            return _seeds[levelIndex];
        }
        
        public static string GetEndlessSeed() => CollectionExtensions.GetRandomItem(_endlessSeeds);
    }
}