using UnityEngine;

using Framework.Extensions;
using Framework.Randomness;

namespace Environment
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Boulder : MonoBehaviour
    {
        [SerializeField] private Sprite[] sprites;
        [SerializeField] private Vector2 randomScaleRange;

        private SpriteRenderer _spriteRenderer;
        
        private void Awake()
        {
            Sprite();
            
            float randomScale = RandomSeedSystem.GetRandomFloat(randomScaleRange.x, randomScaleRange.y);
            transform.localScale = randomScale * Vector3.one;
            
            float randomRotation = RandomSeedSystem.GetRandomFloat(0, 360);
            transform.localRotation = Quaternion.Euler(0, 0, randomRotation);
        }

        private void Sprite()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            var s = CollectionExtensions.GetRandomItem(sprites);
            _spriteRenderer.sprite = s;
            
            var c = GetComponent<PolygonCollider2D>();
            c.enabled = true;
            c.CreateFromSprite(s);
        }
    }
}