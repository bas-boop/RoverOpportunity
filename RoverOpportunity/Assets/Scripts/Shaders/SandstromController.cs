using UnityEngine;

namespace Shaders
{
    public sealed class SandstormController : MonoBehaviour
    {
        private static readonly int idIntensity = Shader.PropertyToID("_Intensity");
        private static readonly int idSpeed = Shader.PropertyToID("_Speed");
        private static readonly int idScrollDir1 = Shader.PropertyToID("_ScrollDir1");
        private static readonly int idScrollDir2 = Shader.PropertyToID("_ScrollDir2");
        private static readonly int idColorA = Shader.PropertyToID("_ColorA");
        private static readonly int idColorB = Shader.PropertyToID("_ColorB");
        private static readonly int idColorC = Shader.PropertyToID("_ColorC");
        private static readonly int idContrast = Shader.PropertyToID("_Contrast");
        
        [Header("Material")]
        [SerializeField] private Material sandstormMaterial;

        [Header("Intensity & Speed")]
        [SerializeField, Range(0f, 1f)] private float intensity = 0.5f;
        [SerializeField, Range(0f, 5f)] private float speed = 1.0f;

        [Header("Noise Scrolling")]
        [SerializeField] private Vector2 scrollDir1 = new ( 0.10f,  0.05f);
        [SerializeField] private Vector2 scrollDir2 = new (-0.07f,  0.12f);

        [Header("Colors")]
        [SerializeField] private Color colorDark = new (0.55f, 0.35f, 0.10f);
        [SerializeField] private Color colorMid = new (0.85f, 0.65f, 0.25f);
        [SerializeField] private Color colorLight = new (1.00f, 0.90f, 0.60f);

        [Header("Noise Contrast")]
        [SerializeField, Range(0.5f, 4f)] private float contrast = 1.8f;

        private void OnValidate() => PushToMaterial();
        private void Update() => PushToMaterial();

        private void PushToMaterial()
        {
            if (sandstormMaterial == null)
                return;

            sandstormMaterial.SetFloat(idIntensity, intensity);
            sandstormMaterial.SetFloat(idSpeed, speed);
            sandstormMaterial.SetVector(idScrollDir1, new (scrollDir1.x, scrollDir1.y, 0f, 0f));
            sandstormMaterial.SetVector(idScrollDir2, new (scrollDir2.x, scrollDir2.y, 0f, 0f));
            sandstormMaterial.SetColor(idColorA, colorDark);
            sandstormMaterial.SetColor(idColorB, colorMid);
            sandstormMaterial.SetColor(idColorC, colorLight);
            sandstormMaterial.SetFloat(idContrast, contrast);
        }

        public void SetIntensity(float value) => intensity = Mathf.Clamp01(value);

        public void SetSpeed(float value) => speed = Mathf.Clamp(value, 0f, 5f);

        public void SetColors(Color dark, Color mid, Color light)
        {
            colorDark  = dark;
            colorMid   = mid;
            colorLight = light;
        }
    }
}