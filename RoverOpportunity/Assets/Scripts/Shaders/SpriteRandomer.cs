using UnityEngine;

using Framework.Extensions;
using Framework.Randomness;

namespace Shaders
{
    public sealed class SpriteRandomer : MonoBehaviour
    {
        [SerializeField] private Sprite[] sprites;
        [SerializeField] private GameObject[] spriteGameobjects;
        
        private SpriteRenderer _spriteRenderer;

        private void OnEnable()
        {
            if (sprites.Length > 0)
            {
                _spriteRenderer = GetComponent<SpriteRenderer>();
                Sprite s = CollectionExtensions.GetRandomItem(sprites, RandomSeedSystem.GetRandom());
                _spriteRenderer.sprite = s;
            }
            else if (spriteGameobjects.Length > 0)
            {
                Boulder();
            }
            else
                throw new ("No sprite to get");

            float randomRotation = RandomSeedSystem.GetRandomFloat(0, 360);
            transform.localRotation = Quaternion.Euler(0, 0, randomRotation);
        }

        private void OnDisable()
        {
            foreach (GameObject o in spriteGameobjects)
            {
                o.SetActive(false);
            }
        }

        private void Boulder()
        {
            int r = RandomSeedSystem.GetRandom().Next(0, spriteGameobjects.Length);
            GameObject sprite = spriteGameobjects[r];
            sprite.SetActive(true);
            sprite.GetComponent<PolygonCollider2D>().enabled = true;
        }
    }
}