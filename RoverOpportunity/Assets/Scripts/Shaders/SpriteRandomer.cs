using System;
using UnityEngine;

using Framework.Extensions;
using Framework.Randomness;

namespace Shaders
{
    public sealed class SpriteRandomer : MonoBehaviour
    {
        [SerializeField] private bool useRandomSeed;
        [SerializeField] private Sprite[] sprites;
        [SerializeField] private GameObject[] spriteGameobjects;
        [SerializeField] private PolygonCollider2D col;
        
        private SpriteRenderer _spriteRenderer;
        private Vector2 _rotation = new (0, 360);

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

            float randomRotation = useRandomSeed 
                ? RandomSeedSystem.GetRandomFloat(0, 360)
                : _rotation.RandomRange();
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
            Vector2 a = new (0, spriteGameobjects.Length);
            int r = useRandomSeed
                ? RandomSeedSystem.GetRandom().Next(0, spriteGameobjects.Length)
                : Mathf.Clamp(Mathf.FloorToInt(a.RandomRange()), 0, spriteGameobjects.Length - 1);

            spriteGameobjects[r].SetActive(true);
            return;
            GameObject chosen = spriteGameobjects[r];
            chosen.SetActive(true);

            PolygonCollider2D src = chosen.GetComponent<PolygonCollider2D>();

            if (src)
            {
                col.points = src.points; // this line cost many performance, fix this
                src.enabled = false;
            }
        }
    }
}