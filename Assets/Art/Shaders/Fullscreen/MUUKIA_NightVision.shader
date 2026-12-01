Shader "MUUKIA/Art/NightVisionCamcorder"
{
    Properties
    {
        _IRTint ("IR Phosphor Green", Color) = (0.392, 0.851, 0.482, 1.0)
        _IRShadowColor ("IR Shadow Floor", Color) = (0.035, 0.094, 0.051, 1.0)
        _Gain ("Amplification Gain", Range(1.0, 12.0)) = 5.2
        _GammaLift ("Shadow Gamma Lift", Range(0.3, 1.2)) = 0.62
        _HighlightBloom ("Highlight Soft Boost", Range(0.0, 1.5)) = 0.42
        _NoiseIntensity ("Sensor Grain Intensity", Range(0.0, 0.5)) = 0.14
        _ScanlineIntensity ("Scanline Intensity", Range(0.0, 0.5)) = 0.16
        _VignetteStrength ("Lens Vignette", Range(0.0, 1.5)) = 0.72
        _LensDistortion ("Barrel Distortion", Range(-0.25, 0.25)) = -0.055
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        LOD 100
        ZTest Always
        ZWrite Off
        Cull Off

        Pass
        {
            Name "MUUKIA_NightVisionPass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _IRTint;
                half4 _IRShadowColor;
                float _Gain;
                float _GammaLift;
                float _HighlightBloom;
                float _NoiseIntensity;
                float _ScanlineIntensity;
                float _VignetteStrength;
                float _LensDistortion;
            CBUFFER_END

            // Empujado por eventos desde NightVisionCameraController (sin polling en Update)
            float _MUUKIA_NightVisionBattery;

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float2 ApplyBarrelDistortion(float2 uv, float k)
            {
                float2 centered = uv - 0.5;
                float r2 = dot(centered, centered);
                centered *= (1.0 + k * r2);
                return centered + 0.5;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = ApplyBarrelDistortion(input.texcoord, _LensDistortion);
                float2 clampedUV = saturate(uv);

                // Degradación y parpadeo por batería baja (< 25%)
                float bat = saturate(_MUUKIA_NightVisionBattery);
                float lowBatFactor = saturate(1.0 - (bat / 0.25));
                float t = _Time.y;
                float flickerHash = Hash21(float2(floor(t * 24.0), 7.13));
                float batteryFlicker = 1.0 - (lowBatFactor * step(0.62, flickerHash) * 0.55);

                // Tracking horizontal sutil cuando batería está muy baja
                float lineJitter = (Hash21(float2(floor(clampedUV.y * 120.0), floor(t * 30.0))) - 0.5) * 0.015 * lowBatFactor;
                clampedUV.x = saturate(clampedUV.x + lineJitter);

                half3 sceneCol = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, clampedUV).rgb;

                // Luminancia perceptual + amplificación IR
                float lum = dot(sceneCol, float3(0.2126, 0.7152, 0.0722));
                float boosted = saturate(pow(max(lum * _Gain * batteryFlicker, 0.0001), _GammaLift));

                // Realce suave en fuentes de luz / ojos reflejantes
                float highlight = smoothstep(0.65, 1.35, lum * _Gain * 0.6) * _HighlightBloom;

                // Grano analógico y scanlines horizontales
                float grain = (Hash21(clampedUV * _ScreenParams.xy + frac(t * 60.0) * 100.0) - 0.5)
                    * (_NoiseIntensity + lowBatFactor * 0.14);
                float scan = sin(clampedUV.y * _ScreenParams.y * 0.55) * _ScanlineIntensity * 0.5;

                // Viñeta de lente + máscara fuera de bordes distorsionados
                float2 vigVec = (uv - 0.5) * 1.45;
                float vig = saturate(1.0 - dot(vigVec, vigVec) * _VignetteStrength);
                float inBounds = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);

                float finalLum = saturate(boosted + highlight + grain - scan);
                half3 nightColor = lerp(_IRShadowColor.rgb, _IRTint.rgb, finalLum) * vig * inBounds;

                return half4(nightColor, 1.0);
            }
            ENDHLSL
        }
    }
}
