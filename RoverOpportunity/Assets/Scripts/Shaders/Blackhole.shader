Shader "Custom/Blackhole"
{
    Properties
    {
        _HorizonRadius  ("Event Horizon Radius",  Range(0.01, 0.49)) = 0.22
        _DiskInner      ("Disk Inner Radius",     Range(0.0,  0.6))  = 0.26
        _DiskOuter      ("Disk Outer Radius",     Range(0.5,  3.0))  = 1.0
        _DiskThickness  ("Disk Thickness",        Range(0.001,0.3))  = 0.045
        _BandCount      ("Band Count",            Range(2,    60))   = 26
        _BandSharpness  ("Band Sharpness",        Range(1,    30))   = 11.0
        _DiskBrightness ("Disk Brightness",       Range(0,    12))   = 5.0
        _LensStrength   ("Lensing Strength",      Range(0,    2))    = 0.9
        _DopplerStr     ("Doppler Strength",      Range(0,    1))    = 0.4
        _RotationSpeed  ("Rotation Speed",        Range(0,    3))    = 0.2
        _GlowIntensity  ("Glow Intensity",        Range(0,    3))    = 0.7
        _ColorInner     ("Color Inner",           Color) = (1.0, 1.0, 1.0, 1.0)
        _ColorMid       ("Color Mid",             Color) = (0.4, 0.5, 1.0, 1.0)
        _ColorOuter     ("Color Outer",           Color) = (0.05, 0.0, 0.35, 1.0)
        _GlowColor      ("Glow Color",            Color) = (0.15, 0.05, 0.5, 1.0)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+10" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float  _HorizonRadius, _DiskInner, _DiskOuter, _DiskThickness;
            float  _BandCount, _BandSharpness, _DiskBrightness, _LensStrength;
            float  _DopplerStr, _RotationSpeed, _GlowIntensity;
            float4 _ColorInner, _ColorMid, _ColorOuter, _GlowColor;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 clip     : SV_POSITION;
                // Screen UV in [-1,1]
                float2 screenUV : TEXCOORD0;
                // World-space ray direction
                float3 rayDir   : TEXCOORD1;
                // World-space camera pos
                float3 camPos   : TEXCOORD2;
                // Object centre world
                float3 centre   : TEXCOORD3;
                // Sphere world radius
                float  radius   : TEXCOORD4;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.clip = UnityObjectToClipPos(v.vertex);

                // World position of this vertex
                float3 worldVert = mul(unity_ObjectToWorld, v.vertex).xyz;

                o.camPos  = _WorldSpaceCameraPos;
                o.rayDir  = worldVert - _WorldSpaceCameraPos;

                o.centre  = float3(
                    unity_ObjectToWorld[0][3],
                    unity_ObjectToWorld[1][3],
                    unity_ObjectToWorld[2][3]);

                // Uniform scale = X column length
                o.radius  = length(float3(
                    unity_ObjectToWorld[0][0],
                    unity_ObjectToWorld[1][0],
                    unity_ObjectToWorld[2][0]));

                o.screenUV = v.uv * 2.0 - 1.0;
                return o;
            }

            // Color of disk at normalised radius r (0=inner, 1=outer)
            float3 diskCol(float r)
            {
                float g = smoothstep(_DiskInner, _DiskOuter, r);
                return lerp(_ColorInner.rgb,
                       lerp(_ColorMid.rgb, _ColorOuter.rgb, smoothstep(0.35,1.0,g)), g);
            }

            // Evaluate one disk intersection given a ray (ro, rd) in world space.
            // diskY = world-space Y of the disk plane.
            // Returns additive colour contribution.
            float3 evalDisk(float3 ro, float3 rd,
                            float diskY, float scale,
                            float spinT, float brightnessScale)
            {
                // Ray-plane intersection at y = diskY
                float denom = rd.y;
                if (abs(denom) < 0.00001) return float3(0,0,0);

                float tHit = (diskY - ro.y) / denom;
                if (tHit < 0.001) return float3(0,0,0);

                float3 hit = ro + rd * tHit;

                // Radius in disk plane (XZ), normalised by sphere scale
                float r = length(float2(hit.x - 0.0, hit.z - 0.0)) / scale;
                // (centre is already subtracted because ro = camPos - centre)

                // Radial mask
                float rMask = smoothstep(_DiskInner - 0.01, _DiskInner + 0.02, r)
                            * smoothstep(_DiskOuter + 0.02, _DiskOuter - 0.01, r);
                if (rMask < 0.001) return float3(0,0,0);

                // Horizon occluder
                if (r < _HorizonRadius) return float3(0,0,0);

                // Thickness (how far above/below plane we accept)
                float thicknessWorld = _DiskThickness * scale;
                float latWorld       = abs(hit.y - diskY);
                float latMask        = smoothstep(thicknessWorld,
                                                  thicknessWorld * 0.02,
                                                  latWorld);
                if (latMask < 0.001) return float3(0,0,0);

                // Bands
                float wave  = sin(r * _BandCount * 3.14159265);
                float bands = pow(max(0.0, wave), _BandSharpness);

                // Heat falloff
                float heat = 1.0 - smoothstep(_DiskInner, _DiskOuter * 0.65, r);

                // Doppler
                float angle = atan2(hit.z, hit.x) + spinT;
                float dopp  = 1.0 + _DopplerStr * cos(angle);

                float3 col   = diskCol(r) * (0.3 + 0.7 * heat);
                float  bright = rMask * latMask * (0.2 + 0.8 * bands)
                              * _DiskBrightness * brightnessScale * dopp;

                return col * bright;
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 centre = i.centre;
                float  sR     = i.radius;
                float3 camPos = i.camPos;
                float3 rd     = normalize(i.rayDir);

                // Ray origin relative to BH centre
                float3 ro = camPos - centre;

                float spinT = _Time.y * _RotationSpeed;

                float3 col = float3(0,0,0);

                // -------------------------------------------------------
                // Ray-sphere intersection: find if/where ray hits sphere
                // -------------------------------------------------------
                float b = dot(ro, rd);
                float c = dot(ro, ro) - sR * sR;
                float disc = b * b - c;

                bool  hitsphere = disc >= 0.0;
                float tSphere   = hitsphere ? (-b - sqrt(max(disc,0.0))) : 1e9;

                // -------------------------------------------------------
                // 1. DIRECT DISK — ray hits the equatorial plane (y=0 in
                //    centred coords, i.e. world y = centre.y)
                // -------------------------------------------------------
                col += evalDisk(ro, rd, 0.0, sR, spinT, 1.0);

                // -------------------------------------------------------
                // 2. LENSED ARC — deflect ray toward centre, flip y,
                //    intersect disk again.  This creates the arch over top.
                // -------------------------------------------------------
                {
                    // Impact parameter (perpendicular distance from BH)
                    float3 roCross = cross(ro / sR, rd);
                    float  impact  = max(length(roCross), 0.08);

                    float  deflect = _LensStrength / (impact * impact + 0.01);
                    float3 toC     = -normalize(ro);
                    // Component of toC perpendicular to rd
                    float3 perp    = normalize(toC - rd * dot(toC, rd));
                    float3 rdL     = normalize(rd + perp * deflect * 0.07);
                    // Flip y so we sample the back side of the disk
                    rdL.y = -rdL.y;

                    col += evalDisk(ro, rdL, 0.0, sR, spinT, 0.65);
                }

                // -------------------------------------------------------
                // 3. SECONDARY LENSED ARC (tighter, dimmer)
                // -------------------------------------------------------
                {
                    float3 roCross = cross(ro / sR, rd);
                    float  impact  = max(length(roCross), 0.08);

                    float  deflect = _LensStrength * 2.3 / (impact * impact + 0.01);
                    float3 toC     = -normalize(ro);
                    float3 perp    = normalize(toC - rd * dot(toC, rd));
                    float3 rdL     = normalize(rd + perp * deflect * 0.07);
                    rdL.y = -rdL.y;

                    col += evalDisk(ro, rdL, 0.0, sR, spinT, 0.28);
                }

                // -------------------------------------------------------
                // 4. EVENT HORIZON — black filled circle on the sphere
                // -------------------------------------------------------
                if (hitsphere)
                {
                    float3 hitPt  = ro + rd * tSphere;
                    float  hitR   = length(float2(hitPt.x, hitPt.z)) / sR;
                    float  hitLen = length(hitPt) / sR;

                    if (hitLen < _HorizonRadius + 0.005)
                        return float4(0, 0, 0, 1);

                    // -------------------------------------------------------
                    // 5. GLOW around horizon on sphere surface
                    // -------------------------------------------------------
                    float glowMask = pow(smoothstep(_HorizonRadius + 0.55,
                                                    _HorizonRadius, hitLen), 2.5);
                    col += _GlowColor.rgb * glowMask * _GlowIntensity;

                    // Photon ring
                    float pd   = abs(hitLen - (_HorizonRadius + 0.025));
                    float ring = smoothstep(0.02, 0.0, pd);
                    col       += _ColorInner.rgb * ring * 3.5;
                }

                return float4(col, 1.0);
            }
            ENDCG
        }
    }
    FallBack Off
}