using UnityEngine;

namespace Shaders
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteOutlineApplier : MonoBehaviour
    {
        private const float APPLY_DELAY = 0.001f;
        
        [SerializeField] private Material outlineMaterial;
        [SerializeField] private Transform scalerTransform;

        private static readonly int mainTexID = Shader.PropertyToID("_MainTex");
        private static readonly int worldScaleID = Shader.PropertyToID("_WorldScale");

        private void OnEnable()
        {
            Invoke(nameof(Apply), APPLY_DELAY);
        }

        private void Apply()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            MaterialPropertyBlock materialPropertyBlock = new ();

            spriteRenderer.GetPropertyBlock(materialPropertyBlock);
            spriteRenderer.sharedMaterial = outlineMaterial;

            float scale = scalerTransform != null ? scalerTransform.lossyScale.x : transform.lossyScale.x;
            
            materialPropertyBlock.SetTexture(mainTexID, spriteRenderer.sprite.texture);
            materialPropertyBlock.SetFloat(worldScaleID, scale);
            spriteRenderer.SetPropertyBlock(materialPropertyBlock);
        }
    }
}