using UnityEngine;

namespace Shaders
{
    /// <summary>
    /// Drives the SandstormEffect shader as a URP Full-Screen Render Feature.
    ///
    /// Setup:
    ///  1. Create a Material using the Custom/SandstormEffect shader.
    ///  2. In URP Renderer Data, add a "Full Screen Pass Renderer Feature".
    ///     Assign the material and set "Injection Point" to AfterRenderingPostProcessing.
    ///  3. Attach this script to any GameObject in the scene.
    ///  4. Assign the same Material to the [SerializeField] below.
    /// </summary>
    public class SandstormController : MonoBehaviour
    {
        [Header("Material")]
        [SerializeField] private Material sandstormMaterial;

        [Header("Intensity & Speed")]
        [SerializeField, Range(0f, 1f)] private float intensity = 0.5f;
        [SerializeField, Range(0f, 5f)] private float speed     = 1.0f;

        [Header("Noise Scrolling")]
        [SerializeField] private Vector2 scrollDir1 = new Vector2( 0.10f,  0.05f);
        [SerializeField] private Vector2 scrollDir2 = new Vector2(-0.07f,  0.12f);

        [Header("Colors")]
        [SerializeField] private Color colorDark  = new Color(0.55f, 0.35f, 0.10f);
        [SerializeField] private Color colorMid   = new Color(0.85f, 0.65f, 0.25f);
        [SerializeField] private Color colorLight = new Color(1.00f, 0.90f, 0.60f);

        [Header("Noise Contrast")]
        [SerializeField, Range(0.5f, 4f)] private float contrast = 1.8f;

        // Cached shader property IDs for performance
        private static readonly int ID_Intensity   = Shader.PropertyToID("_Intensity");
        private static readonly int ID_Speed       = Shader.PropertyToID("_Speed");
        private static readonly int ID_ScrollDir1  = Shader.PropertyToID("_ScrollDir1");
        private static readonly int ID_ScrollDir2  = Shader.PropertyToID("_ScrollDir2");
        private static readonly int ID_ColorA      = Shader.PropertyToID("_ColorA");
        private static readonly int ID_ColorB      = Shader.PropertyToID("_ColorB");
        private static readonly int ID_ColorC      = Shader.PropertyToID("_ColorC");
        private static readonly int ID_Contrast    = Shader.PropertyToID("_Contrast");

        private void OnValidate() => PushToMaterial(); // Live-update in Editor
        private void Update()     => PushToMaterial(); // Keep in sync at runtime

        private void PushToMaterial()
        {
            if (sandstormMaterial == null) return;

            sandstormMaterial.SetFloat(ID_Intensity,  intensity);
            sandstormMaterial.SetFloat(ID_Speed,      speed);
            sandstormMaterial.SetVector(ID_ScrollDir1, new Vector4(scrollDir1.x, scrollDir1.y, 0f, 0f));
            sandstormMaterial.SetVector(ID_ScrollDir2, new Vector4(scrollDir2.x, scrollDir2.y, 0f, 0f));
            sandstormMaterial.SetColor(ID_ColorA,     colorDark);
            sandstormMaterial.SetColor(ID_ColorB,     colorMid);
            sandstormMaterial.SetColor(ID_ColorC,     colorLight);
            sandstormMaterial.SetFloat(ID_Contrast,   contrast);
        }

        // ── Public API — call these from other scripts ───────────────────────────

        /// <summary>Animate intensity from any coroutine or script.</summary>
        public void SetIntensity(float value)
        {
            intensity = Mathf.Clamp01(value);
        }

        /// <summary>Animate speed from any coroutine or script.</summary>
        public void SetSpeed(float value)
        {
            speed = Mathf.Clamp(value, 0f, 5f);
        }

        /// <summary>Replace all three gradient stops at once.</summary>
        public void SetColors(Color dark, Color mid, Color light)
        {
            colorDark  = dark;
            colorMid   = mid;
            colorLight = light;
        }

        /// <summary>Fade the storm in over <paramref name="duration"/> seconds.</summary>
        public System.Collections.IEnumerator FadeIn(float duration, float targetIntensity = 1f)
        {
            float start = intensity;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                SetIntensity(Mathf.Lerp(start, targetIntensity, elapsed / duration));
                yield return null;
            }
            SetIntensity(targetIntensity);
        }

        /// <summary>Fade the storm out over <paramref name="duration"/> seconds.</summary>
        public System.Collections.IEnumerator FadeOut(float duration)
        {
            float start = intensity;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                SetIntensity(Mathf.Lerp(start, 0f, elapsed / duration));
                yield return null;
            }
            SetIntensity(0f);
        }
    }
}