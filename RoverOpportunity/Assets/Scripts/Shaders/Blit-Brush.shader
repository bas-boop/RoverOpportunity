Shader "Custom/Blit-Brush"
{
    Properties
    {
        _BrushTex ("Brush", 2D) = "black" {}
        _BrushPos ("Brush Pos", Vector) = (0, 0, 0, 0)
        _BrushSize ("Brush Size", Float) = 0.05
        _BrushColor ("Brush Color", Color) = (1, 1, 1, 1)
        _Hardness ("Hardness", Range(0,1)) = 0.8
        _StampBias ("StampBias", Range(0.01,0.5)) = 0.05
        _BrushAngle ("Brush Angle", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }
        
        Cull Off  ZWrite Off  ZTest Always

        Pass
        {
            HLSLPROGRAM
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex   Vert
            #pragma fragment Frag

            TEXTURE2D(_BrushTex);
            SAMPLER(sampler_BrushTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _BrushPos;
                float  _BrushSize;
                float4 _BrushColor;
                float  _Hardness;
                float  _StampBias;
                float  _BrushAngle;
            CBUFFER_END

            float2 Rotate(float2 v, float angle)
            {
                float s = sin(-angle);
                float c = cos(-angle);
                return float2(v.x * c - v.y * s, v.x * s + v.y * c);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float2 delta = uv - _BrushPos.xy;
                float2 localUv = Rotate(delta, _BrushAngle) / max(_BrushSize, 0.0001);
                half4 canvas = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                if (abs(localUv.x) > 1.0
                    || abs(localUv.y) > 1.0)
                    return canvas;

                float2 brushUV = localUv * 0.5 + 0.5;
                half4 stamp = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, brushUV);
                float mask = saturate(stamp.r - _StampBias);
                float edgeDist = length(localUv);
                float edge = lerp(0.5, 0.99, _Hardness);
                
                mask *= 1.0 - smoothstep(edge, 1.0, edgeDist);

                half4 result = lerp(canvas, _BrushColor, mask * _BrushColor.a);
                return result;
            }
            
            ENDHLSL
        }
    }
}
