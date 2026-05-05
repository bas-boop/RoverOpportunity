using UnityEngine;

using Framework.Extensions;

namespace Environment
{
    public sealed class ObstacleRock : MonoBehaviour
    {
        [SerializeField] private Vector2 randomScaleRange;

        private void Awake()
        {
            transform.localScale = randomScaleRange.RandomRange() * Vector3.one;
        }
    }
}