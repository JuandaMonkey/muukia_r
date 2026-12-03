Shader "MUUKIA/UI/GrungeTitle"
{
    Properties
    {
        [PerRendererData] _MainTex ("TMP SDF Atlas", 2D) = "white" {}
        _GrungeTex ("Grunge Erosion Mask", 2D) = "white" {}
        _Color ("Tint", Color) = (0.86, 0.82, 0.76, 1)
        _GrungeStrength ("Grunge Erosion", Range(0, 1)) = 0.52
        _FadeEdges ("Edge Distress", Range(0, 1)) = 0.30
        _GrungeTiling ("Grunge Scale", Float) = 1.6
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 maskUV : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_GrungeTex);
            SAMPLER(sampler_GrungeTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _GrungeStrength;
                float _FadeEdges;
                float _GrungeTiling;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.texcoord;
                OUT.maskUV = IN.positionOS.xy * 0.0045 * _GrungeTiling;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half sdf = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).a;
                float fw = fwidth(sdf) * 1.15 + 0.02;
                half glyphAlpha = smoothstep(0.5 - fw, 0.5 + fw, sdf);

                half grunge = SAMPLE_TEXTURE2D(_GrungeTex, sampler_GrungeTex, IN.maskUV + float2(0.17, 0.31)).r;
                half erosion = lerp(1.0, smoothstep(_GrungeStrength * 0.58, 0.90, grunge), _GrungeStrength);
                half distress = saturate(glyphAlpha - (1.0 - grunge) * _FadeEdges) * erosion;

                half3 wornCol = IN.color.rgb * lerp(0.76, 1.04, grunge);
                return half4(wornCol, IN.color.a * distress);
            }
            ENDHLSL
        }
    }
}
