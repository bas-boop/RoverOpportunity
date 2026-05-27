using UnityEngine;

using Framework.Randomness;

namespace Environment
{
    public sealed class ObstacleRock : MonoBehaviour
    {
        [SerializeField] private Vector2 randomScaleRange;

        private void Awake()
        {
            float randomScale = RandomSeedSystem.GetRandomFloat(randomScaleRange.x, randomScaleRange.y);
            transform.localScale = randomScale * Vector3.one;
        }
    }
}