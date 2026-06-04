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
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _MainTex_TexelSize;
                half4 _Color;
                half4 _RendererColor;
                half4 _OutlineColor;
                half _OutlineThickness;
                half _OutlineEnabled;
                half _WorldScale;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color * _Color * _RendererColor;
                return OUT;
            }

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

            half4 frag(Varyings IN) : SV_Target
            {
                half4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                sprite *= IN.color;

                if (_OutlineEnabled < 0.5)
                    return sprite;

                half scaledThickness = _OutlineThickness / max(_WorldScale, 0.0001);
                half ring = OutlineRing(IN.uv, scaledThickness);
                half outline = ring * (1.0 - sprite.a);
                half4 col;

                col.rgb = lerp(sprite.rgb, _OutlineColor.rgb, outline);
                col.a = max(sprite.a, outline * _OutlineColor.a);

                return col;
            }
            ENDHLSL
        }
    }

    Fallback "Sprites/Default"
}