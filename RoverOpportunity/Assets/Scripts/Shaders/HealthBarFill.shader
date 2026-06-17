Shader "UI/HealthBarFill"
{
    Properties
    {
        [PerRendererData] _MainTex ("Fill Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _FillAmount ("Fill Amount", Range(0,1)) = 1
        _FillDirection ("Fill Direction (0=Up,1=Down,2=Right,3=Left)", Int) = 0
        _EmptyDarkness ("Empty Area Darkness", Range(0,1)) = 0.35
        _EdgeSoftness ("Fill Edge Softness", Range(0, 0.05)) = 0

        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineWidth ("Outline Width (px)", Range(0,10)) = 2

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;

            float _FillAmount;
            int   _FillDirection;
            float _EmptyDarkness;
            float _EdgeSoftness;

            fixed4 _OutlineColor;
            float  _OutlineWidth;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;

                fixed4 texColor = tex2D(_MainTex, uv) + _TextureSampleAdd;
                fixed4 color;
                color.rgb = IN.color.rgb;
                color.a   = texColor.a * IN.color.a;

                float fillCoord;
                if (_FillDirection == 0)
                    fillCoord = uv.y;
                else if (_FillDirection == 1)
                    fillCoord = 1.0 - uv.y;
                else if (_FillDirection == 2)
                    fillCoord = uv.x;
                else
                    fillCoord = 1.0 - uv.x;

                float soft = max(_EdgeSoftness, 0.0001);
                float filledAmount = 1.0 - smoothstep(_FillAmount - soft, _FillAmount + soft, fillCoord);

                color.rgb *= lerp(_EmptyDarkness, 1.0, filledAmount);

                float2 offset = _MainTex_TexelSize.xy * _OutlineWidth;
                float centerA = texColor.a;

                float maxNeighbor =
                    max(
                        max(
                            tex2D(_MainTex, uv + float2( offset.x, 0)).a,
                            tex2D(_MainTex, uv + float2(-offset.x, 0)).a
                        ),
                        max(
                            tex2D(_MainTex, uv + float2(0,  offset.y)).a,
                            tex2D(_MainTex, uv + float2(0, -offset.y)).a
                        )
                    );

                float outlineMask =
                    (centerA < 0.01 && maxNeighbor > 0.01)
                    ? 1.0
                    : 0.0;

                color.rgb = lerp(color.rgb, _OutlineColor.rgb, outlineMask * _OutlineColor.a);
                color.a = max(color.a, outlineMask * _OutlineColor.a);

                return color;
            }
            ENDCG
        }
    }
} 