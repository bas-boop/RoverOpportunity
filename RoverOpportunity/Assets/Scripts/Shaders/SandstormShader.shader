Shader "Custom/SandstormEffect"
{
    Properties
    {
        _NoiseTex1 ("Noise Texture 1", 2D) = "white" {}
        _NoiseTex2 ("Noise Texture 2", 2D) = "white" {}
        _MaskTex ("Mask Texture (B&W)", 2D) = "white" {}

        _Tiling ("Noise Tiling", Vector) = (4, 4, 6, 6)

        _ScrollDir1 ("Scroll Direction 1", Vector) = (0.1, 0.05, 0, 0)
        _ScrollDir2 ("Scroll Direction 2", Vector) = (-0.07, 0.12, 0, 0)

        _ColorA ("Sand Color Dark", Color) = (0.55, 0.35, 0.10, 1)
        _ColorB ("Sand Color Mid", Color) = (0.85, 0.65, 0.25, 1)
        _ColorC ("Sand Color Light", Color) = (1.00, 0.90, 0.60, 1)

        _Intensity ("Intensity (0-1)", Range(0,1)) = 0.5
        _Speed ("Global Speed", Range(0,5))  = 1.0
        _Contrast ("Noise Contrast", Range(0.5,4)) = 1.8
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Overlay"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        ZTest Always

        Pass
        {
            Name "SandstormPass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_NoiseTex1); SAMPLER(sampler_NoiseTex1);
            TEXTURE2D(_NoiseTex2); SAMPLER(sampler_NoiseTex2);
            TEXTURE2D(_MaskTex); SAMPLER(sampler_MaskTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Tiling;
                float4 _ScrollDir1;
                float4 _ScrollDir2;
                float4 _ColorA;
                float4 _ColorB;
                float4 _ColorC;
                float _Intensity;
                float _Speed;
                float _Contrast;
                float4 _NoiseTex1_ST;
                float4 _NoiseTex2_ST;
                float4 _MaskTex_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            float3 TriColor(float t)
            {
                float3 ab = lerp(_ColorA.rgb, _ColorB.rgb, saturate(t * 2.0));
                float3 bc = lerp(_ColorB.rgb, _ColorC.rgb, saturate(t * 2.0 - 1.0));
                return lerp(ab, bc, step(0.5, t));
            }

            half4 Frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;
                float  t  = _Time.y * _Speed;

                // Explicit tiling via frac() — guarantees repeat regardless
                // of texture import settings or TRANSFORM_TEX scaling.
                // _Tiling.xy = tile count for noise1, _Tiling.zw = tile count for noise2
                float2 uv1 = frac(uv * _Tiling.xy + _ScrollDir1.xy * t);
                float2 uv2 = frac(uv * _Tiling.zw + _ScrollDir2.xy * t);
                float n1 = SAMPLE_TEXTURE2D(_NoiseTex1, sampler_NoiseTex1, uv1).r;
                float n2 = SAMPLE_TEXTURE2D(_NoiseTex2, sampler_NoiseTex2, uv2).r;

                float noise = (n1 + n2) * 0.5;
                noise = saturate(pow(abs(noise), 1.0 / _Contrast));

                // Mask stays un-tiled (it covers the full screen once)
                float mask = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, uv).r;
                float alpha = noise * mask * _Intensity;
                float3 sandColor = TriColor(noise);

                return half4(sandColor, alpha);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}