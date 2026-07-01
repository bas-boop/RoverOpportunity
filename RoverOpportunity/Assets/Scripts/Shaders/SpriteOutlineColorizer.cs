using System;
using Environment.LevelGeneration;
using UnityEngine;

using Framework.Randomness;

namespace Shaders
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteOutlineColorizer : MonoBehaviour
    {
        [SerializeField] private Material outlineMaterial;
        [SerializeField] private int paletteToUse;
        [SerializeField] private ColorPaletteRocks[] palettes;

        private static readonly int colorProperty = Shader.PropertyToID("_Color");
        private static readonly int outlineColorProperty = Shader.PropertyToID("_OutlineColor");
        private static readonly int patternColorProperty = Shader.PropertyToID("_PatternColor");

        private void OnEnable() => Apply();

        private void Apply()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            MaterialPropertyBlock materialPropertyBlock = new ();

            spriteRenderer.GetPropertyBlock(materialPropertyBlock);
            spriteRenderer.sharedMaterial = outlineMaterial;

            int paletteIndex = LevelHolder.Instance
                               && !LevelHolder.Instance.IsEndless
                                ? LevelHolder.Instance.CurrentLevel
                                : RandomSeedSystem.GetRandomInt(0, palettes.Length);

            ColorPaletteRocks cpr = palettes[paletteIndex];
            
            materialPropertyBlock.SetColor(colorProperty, cpr.color);
            materialPropertyBlock.SetColor(outlineColorProperty, cpr.outlineColor);
            materialPropertyBlock.SetColor(patternColorProperty, cpr.patternColor);
            spriteRenderer.SetPropertyBlock(materialPropertyBlock);
        }
    }
}