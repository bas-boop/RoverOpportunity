using System;
using UnityEngine;

using Framework.Extensions;

namespace Framework.TriggerArea
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class TriggerArea2D : TriggerAreaBase
    {
        private const string PNG_SUFFIX = ".png";
        private const string SPRITE_PATH = "Packages/com.unity.2d.sprite/Editor/ObjectMenuCreation/DefaultAssets/Textures/v2/";

        [SerializeField] private StandardSprites shapeToUse;
        [SerializeField] private bool overrideSprite;

        private SpriteRenderer _spriteRenderer;
        private BoxCollider2D _boxCollider;
        private CircleCollider2D _sphereCollider;
        private CapsuleCollider2D _capsuleCollider;

        private void Awake()
        {
            _boxCollider = GetComponent<BoxCollider2D>();
            _sphereCollider = GetComponent<CircleCollider2D>();
            _capsuleCollider = GetComponent<CapsuleCollider2D>();

            _boxCollider.isTrigger = true;
            _sphereCollider.isTrigger = true;
            _capsuleCollider.isTrigger = true;

            _spriteRenderer = GetComponent<SpriteRenderer>();
            
            if (!shouldKeepRenderer)
                _spriteRenderer.sprite = null;
        }

        private void OnTriggerEnter2D(Collider2D other) => HandleEnter(other.gameObject);
        private void OnTriggerExit2D(Collider2D other) => HandleExit(other.gameObject);
        
        public void TestTrigger() => Debug.Log(shapeToUse);

#if UNITY_EDITOR
        private void OnValidate() => UpdateShape();

        protected override void UpdateShape()
        {
            string spriteName = shapeToUse.GetStringValue();
            Sprite sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_PATH + spriteName + PNG_SUFFIX);
            _spriteRenderer = GetComponent<SpriteRenderer>();

            if (sprite != null)
            {
                if (!overrideSprite)
                    _spriteRenderer.sprite = sprite;
            }
            else
                Debug.LogWarning($"[TriggerArea] Sprite not found: {spriteName}");

            _boxCollider = GetComponent<BoxCollider2D>();
            _sphereCollider = GetComponent<CircleCollider2D>();
            _capsuleCollider = GetComponent<CapsuleCollider2D>();

            switch (shapeToUse)
            {
                case StandardSprites.BOX:
                    _boxCollider.enabled = true;
                    _sphereCollider.enabled = false;
                    _capsuleCollider.enabled = false;
                    break;
                case StandardSprites.CIRCLE:
                    _boxCollider.enabled = false;
                    _sphereCollider.enabled = true;
                    _capsuleCollider.enabled = false;
                    break;
                case StandardSprites.CAPSULE:
                    _boxCollider.enabled = false;
                    _sphereCollider.enabled = false;
                    _capsuleCollider.enabled = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
#endif
    }
}