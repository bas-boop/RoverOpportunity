using UnityEngine;

using Framework.Randomness;

namespace Environment
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Boulder : MonoBehaviour
    {
        [SerializeField] private bool isWall;
        [SerializeField] private Vector2 randomScaleRange;

        private SpriteRenderer _spriteRenderer;
        
        private void Start()
        {
            float randomScale = RandomSeedSystem.GetRandomFloat(randomScaleRange.x, randomScaleRange.y);
            transform.localScale = randomScale * Vector3.one;
            
            if (!isWall)
                return;
            
            float randomRotation = RandomSeedSystem.GetRandomFloat(0, 360);
            transform.localRotation = Quaternion.Euler(0, 0, randomRotation);
        }
    }
}