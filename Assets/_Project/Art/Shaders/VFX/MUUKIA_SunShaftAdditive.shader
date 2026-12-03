Shader "MUUKIA/VFX/SunShaftAdditive"
{
    Properties
    {
        _MainTex ("Shaft Noise Texture", 2D) = "white" {}
        _TintColor ("Shaft Color", Color) = (0.98, 0.86, 0.64, 0.14)
        _Softness ("Edge Softness", Range(0.5, 4.0)) = 2.0
        _ScrollSpeed ("Dust Drift Speed", Float) = 0.03
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha One
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _TintColor;
                float _Softness;
                float _ScrollSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float edgeX = sin(saturate(IN.uv.x) * PI);
                float lengthFade = pow(saturate(1.0 - IN.uv.y), _Softness) * smoothstep(0.0, 0.12, IN.uv.y);
                float2 noiseUV = float2(IN.uv.x * 1.4, IN.uv.y * 0.6 - _Time.y * _ScrollSpeed);
                half noise = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, noiseUV).r;

                half alpha = _TintColor.a * IN.color.a * pow(edgeX, _Softness) * lengthFade * lerp(0.65, 1.0, noise);
                return half4(_TintColor.rgb * IN.color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
