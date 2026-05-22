using Framework;

namespace Environment.LevelGeneration
{
    public sealed class LevelHolder : Singleton<LevelHolder>
    {
        public int CurrentLevel { get; set; }
    }
}