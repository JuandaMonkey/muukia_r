Shader "MUUKIA/Art/CameraVHS"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _DistortionIntensity ("Distortion Intensity", Range(0, 1)) = 0.04
        _ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.28
        _Vignette ("Vignette", Range(0, 1)) = 0.42
        _ColorJitter ("Color Jitter", Range(0, 0.05)) = 0.004
        _GlitchSpike ("Glitch Spike", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Overlay"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off

        Pass
        {
            Name "MUUKIA_CameraVHSOverlay"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float _DistortionIntensity;
                float _ScanlineIntensity;
                float _Vignette;
                float _ColorJitter;
                float _GlitchSpike;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float Hash12(float2 co)
            {
                return frac(sin(dot(co, float2(12.9898, 78.233))) * 43758.5453);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float t = _Time.y;

                // Tracking jitter horizontal analógico del visor
                float jitter = (Hash12(float2(t, floor(uv.y * 90.0))) - 0.5) * _DistortionIntensity;
                if (_GlitchSpike > 0.01)
                {
                    jitter += sin(uv.y * 32.0 + t * 42.0) * _GlitchSpike * 0.08;
                }
                uv.x += jitter;

                // Barra de tracking vertical descendente
                float bar = sin(uv.y * 3.0 - t * 2.0);
                float barNoise = (bar > 0.95) ? 0.08 * _DistortionIntensity : 0.0;

                // Scanlines sutiles del visor de videocámara
                float scanline = sin(uv.y * 480.0 * 3.14159) * _ScanlineIntensity * 0.12;

                // Grano fino analógico con leve aberración de color en interferencias
                float shift = _ColorJitter + (_GlitchSpike * 0.02);
                float rNoise = (Hash12(uv * 110.0 + float2(t * 15.0 + shift, t * 23.0)) - 0.5) * 0.16;
                float gNoise = (Hash12(uv * 110.0 + float2(t * 15.0, t * 23.0)) - 0.5) * 0.16;
                float bNoise = (Hash12(uv * 110.0 + float2(t * 15.0 - shift, t * 23.0)) - 0.5) * 0.16;

                // Viñeta oscura en bordes del visor
                float2 vigCoord = (input.uv - 0.5) * 2.0;
                float vig = saturate(1.0 - dot(vigCoord, vigCoord) * _Vignette);

                half4 col;
                col.r = saturate(0.04 + rNoise + barNoise + scanline + (_GlitchSpike * 0.18));
                col.g = saturate(0.04 + gNoise + barNoise + scanline);
                col.b = saturate(0.05 + bNoise + barNoise + scanline);
                col.a = saturate(0.06 + (_ScanlineIntensity * 0.16) + (_GlitchSpike * 0.45) + (1.0 - vig) * 0.35);

                return col;
            }
            ENDHLSL
        }
    }
}
