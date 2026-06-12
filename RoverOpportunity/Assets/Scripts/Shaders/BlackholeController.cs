using UnityEngine;

namespace Shaders
{
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class BlackholeController : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("Assign a Material using Custom/Blackhole shader.")]
        public Material blackholeMaterial;
     
        [Header("Animation")]
        [Tooltip("Slowly rotate the disk plane for a dynamic look.")]
        public bool   rotateDiskPlane   = true;
        public float  diskPlaneRotSpeed = 4f;
     
        [Tooltip("Pulse the glow intensity like a quasar.")]
        public bool   pulseGlow         = false;
        [Range(0f, 2f)]
        public float  pulseFrequency    = 0.4f;
        [Range(0f, 3f)]
        public float  pulseAmplitude    = 0.6f;
     
        [Header("Runtime Tweaks (mirrored from shader)")]
        [Range(0.1f, 0.8f)]
        public float eventHorizonRadius  = 0.35f;
        [Range(0f, 5f)]
        public float gravityStrength     = 2f;
        [Range(0f, 8f)]
        public float diskBrightness      = 3.5f;
        [Range(0f, 5f)]
        public float glowIntensity       = 1.8f;
     
        // ---------------------------------------------------------------
        //  Cached shader property IDs (avoid string lookups every frame)
        // ---------------------------------------------------------------
        static readonly int ID_EventHorizon    = Shader.PropertyToID("_EventHorizonRadius");
        static readonly int ID_Gravity         = Shader.PropertyToID("_GravityStrength");
        static readonly int ID_DiskBrightness  = Shader.PropertyToID("_DiskBrightness");
        static readonly int ID_GlowIntensity   = Shader.PropertyToID("_GlowIntensity");
     
        Material _mat;
     
        void Start()
        {
            // Use instance material so we don't modify the shared asset
            _mat = blackholeMaterial != null
                 ? blackholeMaterial
                 : GetComponent<MeshRenderer>().material;
        }
     
        void Update()
        {
            if (_mat == null) return;
     
            // Push inspector values to shader each frame
            _mat.SetFloat(ID_EventHorizon,   eventHorizonRadius);
            _mat.SetFloat(ID_Gravity,        gravityStrength);
            _mat.SetFloat(ID_DiskBrightness, diskBrightness);
     
            // Optional glow pulse
            float glow = glowIntensity;
            if (pulseGlow)
                glow += Mathf.Sin(Time.time * pulseFrequency * Mathf.PI * 2f) * pulseAmplitude;
            _mat.SetFloat(ID_GlowIntensity, Mathf.Max(0f, glow));
     
            // Optional slow roll of the whole sphere (rotates disk plane)
            if (rotateDiskPlane)
                transform.Rotate(Vector3.up, diskPlaneRotSpeed * Time.deltaTime, Space.World);
        }
     
        /// <summary>
        /// Call from gameplay code to dramatically increase mass / gravity (e.g. eating stars).
        /// </summary>
        public void SetMass(float normalised01)
        {
            gravityStrength      = Mathf.Lerp(0.5f, 5f, normalised01);
            eventHorizonRadius   = Mathf.Lerp(0.15f, 0.7f, normalised01);
            diskBrightness       = Mathf.Lerp(1f, 6f, normalised01);
        }
    }
}