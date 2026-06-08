using UnityEngine;

using Framework.Extensions;
using Framework.Randomness;

namespace Shaders
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteRandomer : MonoBehaviour
    {
        [SerializeField] private bool useRandomSeed;
        [SerializeField] private Sprite[] sprites;
        
        private SpriteRenderer _spriteRenderer;
        private Vector2 _rotation = new (0, 360);

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            Sprite s = CollectionExtensions.GetRandomItem(sprites);
            _spriteRenderer.sprite = s;
            
            float randomRotation = useRandomSeed 
                ? RandomSeedSystem.GetRandomFloat(0, 360)
                : _rotation.RandomRange();
            transform.localRotation = Quaternion.Euler(0, 0, randomRotation);
        }
    }
}