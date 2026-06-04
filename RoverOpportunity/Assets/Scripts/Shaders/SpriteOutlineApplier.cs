using UnityEngine;

namespace Shaders
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteOutlineApplier : MonoBehaviour
    {
        [SerializeField] private Material outlineMaterial;

        private static readonly int mainTexID = Shader.PropertyToID("_MainTex");
        private static readonly int worldScaleID = Shader.PropertyToID("_WorldScale");

        private void Awake() => Apply();

        private void Apply()
        {
            SpriteRenderer spriteRenderer  = GetComponent<SpriteRenderer>();
            MaterialPropertyBlock materialPropertyBlock = new ();

            spriteRenderer.GetPropertyBlock(materialPropertyBlock);
            spriteRenderer.sharedMaterial = outlineMaterial;

            materialPropertyBlock.SetTexture(mainTexID, spriteRenderer.sprite.texture);
            materialPropertyBlock.SetFloat(worldScaleID, transform.lossyScale.x);
            spriteRenderer.SetPropertyBlock(materialPropertyBlock);
        }
    }
}