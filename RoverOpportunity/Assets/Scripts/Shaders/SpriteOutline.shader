Shader "Custom/SpriteOutline"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Toggle] _OutlineEnabled ("Outline Enabled", Float) = 1
        _OutlineColor ("Outline Color", Color) = (0.4, 0.4, 0.4, 1)
        _OutlineThickness ("Outline Thickness (px)", Range(0, 256)) = 8
        _WorldScale ("World Scale", Float) = 1

        [Header(Fill Pattern)]
        [Toggle] _PatternEnabled ("Pattern Enabled", Float) = 0
        _PatternColor ("Pattern Color", Color) = (0.2, 0.2, 0.2, 0.5)
        _DotScale ("Dot Scale", Range(0.001, 0.2)) = 0.03
        _DotRadius ("Dot Radius", Range(0.01, 0.5)) = 0.35
        _DotSoftness ("Dot Edge Softness", Range(0.0, 1.0)) = 0.15
        _DotJitter ("Dot Jitter", Range(0.0, 1.0)) = 0.6

        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [HideInInspector] _AlphaTex ("External Alpha", 2D) = "white" {}
        [HideInInspector] _EnableExternalAlpha ("EnableExternalAlpha", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "SpriteOutline"
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 color       : COLOR;
                float2 uv          : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _MainTex_TexelSize;
                half4  _Color;
                half4  _RendererColor;
                half4  _OutlineColor;
                half   _OutlineThickness;
                half   _OutlineEnabled;
                half   _WorldScale;

                // Pattern
                half   _PatternEnabled;
                half4  _PatternColor;
                half   _DotScale;
                half   _DotRadius;
                half   _DotSoftness;
                half   _DotJitter;
            CBUFFER_END

            // -------------------------------------------------------
            // Outline helpers
            // -------------------------------------------------------
            half OutlineRing(float2 uv, half r)
            {
                half maxA = 0;
                const int n = 16;

                UNITY_UNROLL
                for (int i = 0; i < n; i++)
                {
                    float angle = TWO_PI * i / n;
                    float2 ofs = float2(cos(angle), sin(angle)) * r * _MainTex_TexelSize.xy;
                    maxA = max(maxA, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + ofs).a);
                }
                return maxA;
            }

            // -------------------------------------------------------
            // Dot / crater pattern helpers
            // -------------------------------------------------------

            // Fast hash for pseudo-random per-cell offsets.
            // Returns a value in [0, 1).
            float2 Hash2(float2 p)
            {
                p = float2(dot(p, float2(127.1, 311.7)),
                           dot(p, float2(269.5, 183.3)));
                return frac(sin(p) * 43758.5453123);
            }

            // Returns how "inside a dot" a given uv point is, across
            // the nearest Worley-like grid cells.
            // Output: 1 = fully inside a dot, 0 = fully outside.
            half DotPattern(float2 uv)
            {
                // Scale uv into grid space
                float2 gUV = uv / _DotScale;
                float2 cellID  = floor(gUV);
                float2 cellFrac = frac(gUV);

                half result = 0;

                // Check 3×3 neighbours so dots that straddle cell edges render
                UNITY_UNROLL
                for (int y = -1; y <= 1; y++)
                {
                    UNITY_UNROLL
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 neighbour = float2(x, y);
                        float2 h = Hash2(cellID + neighbour);

                        // Jitter the dot centre within its cell
                        float2 centre = neighbour + h * _DotJitter + (1.0 - _DotJitter) * 0.5;

                        float dist = length(cellFrac - centre);
                        // Smooth-step from radius to radius+softness
                        half edge0 = _DotRadius * (1.0 - _DotSoftness);
                        half edge1 = _DotRadius;
                        half inside = 1.0 - smoothstep(edge0, edge1, dist);
                        result = max(result, inside);
                    }
                }

                return result;
            }

            // -------------------------------------------------------
            // Vertex
            // -------------------------------------------------------
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv          = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color       = IN.color * _Color * _RendererColor;
                return OUT;
            }

            // -------------------------------------------------------
            // Fragment
            // -------------------------------------------------------
            half4 frag(Varyings IN) : SV_Target
            {
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                sprite *= IN.color;

                // --- Outline ---
                if (_OutlineEnabled >= 0.5)
                {
                    half scaledThickness = _OutlineThickness / max(_WorldScale, 0.0001);
                    half ring    = OutlineRing(IN.uv, scaledThickness);
                    half outline = ring * (1.0 - sprite.a);

                    sprite.rgb = lerp(sprite.rgb, _OutlineColor.rgb, outline);
                    sprite.a   = max(sprite.a, outline * _OutlineColor.a);
                }

                // --- Dot/crater fill pattern ---
                // Only drawn where the sprite itself is visible.
                if (_PatternEnabled >= 0.5 && sprite.a > 0.01)
                {
                    half dots = DotPattern(IN.uv);

                    // Blend pattern colour over the sprite using the pattern's alpha
                    half blendAlpha = dots * _PatternColor.a;
                    sprite.rgb = lerp(sprite.rgb, _PatternColor.rgb, blendAlpha);
                    // Keep sprite alpha unchanged – pattern lives inside the sprite
                }

                return sprite;
            }
            ENDHLSL
        }
    }

    Fallback "Sprites/Default"
}
