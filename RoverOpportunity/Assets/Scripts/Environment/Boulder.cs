using UnityEngine;

using Framework.Randomness;

namespace Environment
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Boulder : MonoBehaviour
    {
        [SerializeField] private Vector2 randomScaleRange;

        private SpriteRenderer _spriteRenderer;
        
        private void Awake()
        {
            Sprite();
            
            float randomScale = RandomSeedSystem.GetRandomFloat(randomScaleRange.x, randomScaleRange.y);
            transform.localScale = randomScale * Vector3.one;
        }

        private void Sprite()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            PolygonCollider2D c = GetComponent<PolygonCollider2D>();
            c.enabled = true;
            c.CreateFromSprite(_spriteRenderer.sprite);
        }
    }
}