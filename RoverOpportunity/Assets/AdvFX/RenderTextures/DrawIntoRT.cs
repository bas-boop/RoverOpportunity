using UnityEngine;
using UnityEngine.Rendering;

public class DrawIntoRT : MonoBehaviour
{
    [Header("References")]
    private RenderTexture rt;
    private RenderTexture rt2;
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

    private Material _brushMaterial;
    private Vector2 _lastStampPos;
    private bool _hasLastPos;
    private float _currentAngle;

    // Persistent RTHandles — allocated once, reused every stamp
    private RTHandle _srcHandle;
    private RTHandle _dstHandle;

    private void Start()
    {
        _brushMaterial = new Material(brushShader);

        RenderTextureDescriptor desc = new RenderTextureDescriptor(
            textureResolution, textureResolution, RenderTextureFormat.ARGB32, 0)
        {
            useMipMap = false,
            autoGenerateMips = false,
            sRGB = true,
        };

        rt  = new RenderTexture(desc);
        rt2 = new RenderTexture(desc);
        rt.Create();
        rt2.Create();

        // Initialize RTHandles to the RT size, not screen size.
        // This ensures Blitter uses the correct reference dimensions.
        RTHandles.Initialize(textureResolution, textureResolution);

        _srcHandle = RTHandles.Alloc(rt);
        _dstHandle = RTHandles.Alloc(rt2);

        ClearTargets();
    }

    private void OnDestroy()
    {
        _srcHandle?.Release();
        _dstHandle?.Release();
        rt?.Release();
        rt2?.Release();
        Destroy(_brushMaterial);
    }

    private Vector2 WorldToUV(Vector3 worldPos)
    {
        Vector3 local = paintSurface.InverseTransformPoint(worldPos);
        float u = (local.x / meshHalfSize) * 0.5f + 0.5f;
        float v = (local.y / meshHalfSize) * 0.5f + 0.5f;
        return new Vector2(u, v);
    }

    private void ClearTargets()
    {
        Material colorizeMat = new Material(colorizeMaterial);
        colorizeMat.SetColor("_Tint", backgroundColor);
        Graphics.Blit(null, rt,  colorizeMat);
        Graphics.Blit(null, rt2, colorizeMat);
        Destroy(colorizeMat);

        targetMaterial.SetTexture(targetMaterialProperty, rt);
    }

    private void Stamp(Vector2 uv)
    {
        _brushMaterial.SetFloat("_BrushSize",  scale);
        _brushMaterial.SetTexture("_BrushTex", brush);
        _brushMaterial.SetColor("_BrushColor", brushColor);
        _brushMaterial.SetVector("_BrushPos",  uv);
        _brushMaterial.SetFloat("_StampBias",  stampBias);
        _brushMaterial.SetFloat("_Hardness",   hardness);
        _brushMaterial.SetFloat("_BrushAngle", _currentAngle);

        // Swap which RT the persistent handles point to
        _srcHandle = RTHandles.Alloc(rt);
        _dstHandle = RTHandles.Alloc(rt2);

        CommandBuffer cmd = CommandBufferPool.Get("BrushPaint");
        Blitter.BlitCameraTexture(cmd, _srcHandle, _dstHandle, _brushMaterial, 0);
        Graphics.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);

        // Ping-pong: swap RTs so next stamp reads what we just wrote
        (rt, rt2) = (rt2, rt);
        targetMaterial.SetTexture(targetMaterialProperty, rt);
    }

    private void Update()
    {
        scale = Mathf.Clamp(scale, 1e-12f, 1f);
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
            float t = (i + 1f) / steps;
            Stamp(Vector2.Lerp(_lastStampPos, pos, t));
        }

        _lastStampPos = pos;
    }
}