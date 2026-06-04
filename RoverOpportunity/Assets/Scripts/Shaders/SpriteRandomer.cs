using UnityEngine;

using Framework.Extensions;
using Framework.Randomness;

namespace Shaders
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteRandomer : MonoBehaviour
    {
        [SerializeField] private Sprite[] sprites;
        
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            Sprite s = CollectionExtensions.GetRandomItem(sprites);
            _spriteRenderer.sprite = s;
            
            float randomRotation = RandomSeedSystem.GetRandomFloat(0, 360);
            transform.localRotation = Quaternion.Euler(0, 0, randomRotation);
        }
    }
}