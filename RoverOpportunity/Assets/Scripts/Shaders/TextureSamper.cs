using UnityEngine;
using UnityEngine.Rendering;

namespace Shaders
{
    public sealed class TextureSamper : MonoBehaviour
    {
        private static readonly int brushSize = Shader.PropertyToID("_BrushSize");
        private static readonly int brushTex = Shader.PropertyToID("_BrushTex");
        private static readonly int color = Shader.PropertyToID("_BrushColor");
        private static readonly int brushPos = Shader.PropertyToID("_BrushPos");
        private static readonly int bias = Shader.PropertyToID("_StampBias");
        private static readonly int hardness1 = Shader.PropertyToID("_Hardness");
        private static readonly int brushAngle = Shader.PropertyToID("_BrushAngle");
        private static readonly int tint = Shader.PropertyToID("_Tint");

        private const float HALF = 0.5f;
        
        [Header("References")]
        [SerializeField] private Texture2D brush;
        [SerializeField] private Transform brushPosition;
        [SerializeField] private Transform paintSurface;

        [Header("Background")]
        [SerializeField] private Color backgroundColor;
        [SerializeField] private Material colorizeMaterial;

        [Header("Settings")]
        [SerializeField] private Color brushColor;
        [SerializeField, Range(0.00001f, 1f)] private float scale = 1f;
        [SerializeField, Range(0.00001f, 0.5f)] private float stampBias = 0.05f;
        [SerializeField, Range(0f, 1f)] private float hardness = 1f;
        [SerializeField, Range(0.00001f, 0.2f)] private float stampSpacing = 0.04f;
        [SerializeField] private float meshHalfSize = 5f;

        [Header("Resolution")]
        [SerializeField] private int textureResolution = 4096;

        [Header("Shader")]
        [SerializeField] private Shader brushShader;
        [SerializeField] private Material targetMaterial;
        [SerializeField] private string targetMaterialProperty;

        private RenderTexture _renderTextureIn;
        private RenderTexture _renderTextureOut;
        private Material _brushMaterial;
        private Vector2 _lastStampPos;
        private bool _hasLastPos;
        private float _currentAngle;

        private RTHandle _srcHandle;
        private RTHandle _dstHandle;

        private void Start()
        {
            _brushMaterial = new (brushShader);

            RenderTextureDescriptor desc = new (textureResolution, textureResolution, RenderTextureFormat.ARGB32, 0)
            {
                useMipMap = false,
                autoGenerateMips = false,
                sRGB = true,
            };

            _renderTextureIn  = new (desc);
            _renderTextureOut = new (desc);
            _renderTextureIn.Create();
            _renderTextureOut.Create();
            RTHandles.Initialize(textureResolution, textureResolution);

            _srcHandle = RTHandles.Alloc(_renderTextureIn);
            _dstHandle = RTHandles.Alloc(_renderTextureOut);

            ClearTargets();
        }
        
        private void Update()
        {
            scale = Mathf.Clamp(scale, 1e-12f, 1);
            Vector2 pos = WorldToUV(brushPosition.position);

            if (!_hasLastPos)
            {
                Vector3 local = paintSurface.InverseTransformDirection(brushPosition.up);
                _currentAngle = Mathf.Atan2(local.y, local.x);
                _lastStampPos = pos;
                _hasLastPos   = true;
                Stamp(pos);
                return;
            }

            Vector2 delta = pos - _lastStampPos;
            float dist = delta.magnitude;

            if (dist < stampSpacing)
                return;

            _currentAngle = Mathf.Atan2(delta.y, delta.x);
            int steps = Mathf.FloorToInt(dist / stampSpacing);

            for (int i = 0; i < steps; i++)
            {
                float t = (i + 1) / steps;
                Stamp(Vector2.Lerp(_lastStampPos, pos, t));
            }

            _lastStampPos = pos;
        }

        private void OnDestroy()
        {
            _srcHandle?.Release();
            _dstHandle?.Release();
            _renderTextureIn?.Release();
            _renderTextureOut?.Release();
            Destroy(_brushMaterial);
        }

        private Vector2 WorldToUV(Vector3 worldPos)
        {
            Vector3 local = paintSurface.InverseTransformPoint(worldPos);
            float u = local.x / meshHalfSize * HALF + HALF;
            float v = local.y / meshHalfSize * HALF + HALF;
            return new (u, v);
        }

        private void ClearTargets()
        {
            Material colorizeMat = new (colorizeMaterial);
            colorizeMat.SetColor(tint, backgroundColor);
            Graphics.Blit(null, _renderTextureIn,  colorizeMat);
            Graphics.Blit(null, _renderTextureOut, colorizeMat);
            Destroy(colorizeMat);
            targetMaterial.SetTexture(targetMaterialProperty, _renderTextureIn);
        }

        private void Stamp(Vector2 uv)
        {
            _brushMaterial.SetFloat(brushSize,  scale);
            _brushMaterial.SetTexture(brushTex, brush);
            _brushMaterial.SetColor(color, brushColor);
            _brushMaterial.SetVector(brushPos,  uv);
            _brushMaterial.SetFloat(bias,  stampBias);
            _brushMaterial.SetFloat(hardness1,   hardness);
            _brushMaterial.SetFloat(brushAngle, _currentAngle);

            _srcHandle = RTHandles.Alloc(_renderTextureIn);
            _dstHandle = RTHandles.Alloc(_renderTextureOut);

            CommandBuffer cmd = CommandBufferPool.Get("BrushPaint");
            Blitter.BlitCameraTexture(cmd, _srcHandle, _dstHandle, _brushMaterial, 0);
            Graphics.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);

            // Ping-pong: swap RTs so next stamp reads what we just wrote
            (_renderTextureIn, _renderTextureOut) = (_renderTextureOut, _renderTextureIn);
            targetMaterial.SetTexture(targetMaterialProperty, _renderTextureIn);
        }
    }
}