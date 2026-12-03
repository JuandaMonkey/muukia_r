Shader "MUUKIA/Env/SonoraSky"
{
    Properties
    {
        _ZenithColor ("Zenith Color", Color) = (0.11, 0.15, 0.22, 1)
        _MidSkyColor ("Mid Sky Color", Color) = (0.28, 0.32, 0.36, 1)
        _HorizonColor ("Horizon Glow Color", Color) = (0.62, 0.46, 0.31, 1)
        _FogMatchColor ("Fog Match Color", Color) = (0.24, 0.21, 0.19, 1)
        _GroundColor ("Ground Color", Color) = (0.13, 0.11, 0.09, 1)
        _SunTint ("Sun Tint", Color) = (1.0, 0.78, 0.48, 1)
        _SunDir ("Direction Toward Sun", Vector) = (0.19, 0.41, 0.89, 0)
        _SunGlowStrength ("Sun Glow Strength", Range(0.0, 3.0)) = 0.90
        _CloudTint ("Cloud Tint", Color) = (0.78, 0.65, 0.50, 1)
        _CloudCoverage ("Cloud Coverage", Range(0.0, 1.0)) = 0.38
        _Exposure ("Exposure", Range(0.2, 3.0)) = 1.0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "PreviewType" = "Skybox"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off
        ZTest LEqual

        Pass
        {
            Name "SonoraSky"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 dirOS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _ZenithColor;
                half4 _MidSkyColor;
                half4 _HorizonColor;
                half4 _FogMatchColor;
                half4 _GroundColor;
                half4 _SunTint;
                float4 _SunDir;
                float _SunGlowStrength;
                half4 _CloudTint;
                float _CloudCoverage;
                float _Exposure;
            CBUFFER_END

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float CloudFbm(float2 uv)
            {
                float sum = 0.0;
                float amp = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    sum += amp * ValueNoise(uv);
                    uv = uv * 2.07 + float2(13.7, 7.3);
                    amp *= 0.5;
                }
                return sum;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.dirOS = IN.positionOS.xyz;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 dir = normalize(IN.dirOS);
                float y = dir.y;

                half3 upperCol = lerp(_HorizonColor.rgb, _MidSkyColor.rgb, smoothstep(0.02, 0.24, y));
                upperCol = lerp(upperCol, _ZenithColor.rgb, smoothstep(0.20, 0.72, y));

                // Mezcla limpia en la línea del horizonte para empatar con la neblina atmosférica
                float fogBand = 1.0 - smoothstep(0.0, 0.065, abs(y));
                half3 lowerCol = lerp(_FogMatchColor.rgb, _GroundColor.rgb, smoothstep(0.0, -0.25, y));
                half3 skyCol = y >= 0.0 ? upperCol : lowerCol;
                skyCol = lerp(skyCol, _FogMatchColor.rgb, fogBand * 0.78);

                float3 sunDir = dot(_MainLightPosition.xyz, _MainLightPosition.xyz) > 0.001
                    ? normalize(_MainLightPosition.xyz)
                    : normalize(_SunDir.xyz);
                float sunDot = saturate(dot(dir, sunDir));
                float aboveHorizon = smoothstep(-0.04, 0.09, y);

                // Dispersión solar matutina (halo amplio + disco tenue detrás de bruma)
                float wideGlow = pow(sunDot, 4.0) * 0.36;
                float tightHalo = pow(sunDot, 36.0) * 0.75;
                float sunDisk = smoothstep(0.9988, 0.9997, sunDot) * 1.4;
                skyCol += _SunTint.rgb * ((wideGlow + tightHalo + sunDisk) * _SunGlowStrength * aboveHorizon);

                // Estratos sutiles de nubes altas desérticas
                if (y > 0.015)
                {
                    float2 cloudUV = dir.xz / (y + 0.22);
                    cloudUV = float2(cloudUV.x * 0.42 + _Time.y * 0.0018, cloudUV.y * 0.95 + 2.4);
                    float n = CloudFbm(cloudUV);
                    float threshold = lerp(0.75, 0.38, _CloudCoverage);
                    float cloudMask = smoothstep(threshold, threshold + 0.24, n) * smoothstep(0.02, 0.20, y) * (1.0 - smoothstep(0.55, 0.95, y));
                    half3 cloudCol = lerp(_CloudTint.rgb * 0.65, _SunTint.rgb * 0.95, pow(sunDot, 2.0) * 0.7 + 0.15);
                    skyCol = lerp(skyCol, cloudCol, cloudMask * 0.48);
                }

                return half4(skyCol * _Exposure, 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
