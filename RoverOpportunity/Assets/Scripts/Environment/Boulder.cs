using UnityEngine;

using Framework.Extensions;
using Framework.Randomness;

namespace Environment
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Boulder : MonoBehaviour
    {
        [SerializeField] private Vector2 randomScaleRange;
        [SerializeField] private bool isLevelWall;

        private SpriteRenderer _spriteRenderer;
        
        private void Awake()
        {
            float randomScale = isLevelWall
                ? randomScaleRange.RandomRange()
                : RandomSeedSystem.GetRandomFloat(randomScaleRange.x, randomScaleRange.y);
            
            transform.localScale = randomScale * Vector3.one;
        }
    }
}