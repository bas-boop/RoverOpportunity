Shader "Custom/Colorize"
{
    Properties
    {
        _Tint ("Base Color", Color) = (1,1,1,1)

        [Header(Waves)]
        _WaveCount ("Wave Count", Float) = 10.0
        _WaveFrequency ("Wave Frequency", Float) = 4.0
        _WaveAmplitude ("Wave Amplitude", Range(0, 0.08)) = 0.03

        [Header(Shading)]
        _HighlightStrength ("Highlight Strength", Range(0, 1)) = 0.25
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.3
        _Sharpness ("Sharpness", Range(1, 20)) = 8.0

        [Header(Shifting)]
        _ShiftAmount ("Shift Amount", Range(0, 0.5)) = 0.2
        _ShiftFrequency ("Shift Frequency", Float) = 2.0
    }

    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4  _Tint;
                float  _WaveCount;
                float  _WaveFrequency;
                float  _WaveAmplitude;
                float  _HighlightStrength;
                float  _ShadowStrength;
                float  _Sharpness;
                float  _ShiftAmount;
                float  _ShiftFrequency;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings   { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float CrestY(float rowIndex, float x, float shift)
            {
                float base = rowIndex / _WaveCount;
                float wiggle = sin(x * _WaveFrequency + shift) * _WaveAmplitude;
                return base + wiggle;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;

                float shift = sin(uv.y * _ShiftFrequency * 6.28318) * _ShiftAmount;
                float rowF = uv.y * _WaveCount;
                float rowBelow = floor(rowF);
                float rowAbove = rowBelow + 1.0;
                float crestBelow = CrestY(rowBelow, uv.x, shift);
                float crestAbove = CrestY(rowAbove, uv.x, shift);
                float distBelow = (uv.y - crestBelow) * _WaveCount;
                float distAbove = (crestAbove - uv.y) * _WaveCount;
                float dist;

                if (distBelow < distAbove)
                    dist = distBelow;
                else
                    dist = -distAbove;

                float highlight = exp(-dist * dist * _Sharpness) * _HighlightStrength;
                float shadow = saturate(dist * _Sharpness * 0.25) * _ShadowStrength;
                
                shadow *= saturate(1.0 - dist * 2.0);

                float brightness = 1.0 + highlight - shadow;
                return half4(_Tint.rgb * brightness, 1.0);
            }
            ENDHLSL
        }
    }
}