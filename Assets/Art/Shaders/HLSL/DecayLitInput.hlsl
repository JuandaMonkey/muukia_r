#ifndef MUUKIA_DECAY_LIT_INPUT_INCLUDED
#define MUUKIA_DECAY_LIT_INPUT_INCLUDED

// Evita doble inclusión si un pass de URP intenta incluir LitInput.hlsl
#define UNIVERSAL_LIT_INPUT_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DBuffer.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/Utils/SurfaceType.hlsl"
#include "DecaySurfaceCore.hlsl"

// Layout idéntico en todos los passes para compatibilidad estricta con SRP Batcher
CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    float4 _BaseMap_TexelSize;
    half4 _BaseColor;
    half4 _EmissionColor;
    half _Cutoff;
    half _BumpScale;
    half _Metallic;
    half _Smoothness;
    half _OcclusionStrength;
    half _GrungeScale;
    half _Dirt;
    half _Wetness;
    half _Rust;
    half _Mold;
    half _BloodStain;
    half _Decay;
    half _LocalDecayMix;
    UNITY_TEXTURE_STREAMING_DEBUG_VARS;
CBUFFER_END

#ifdef UNITY_DOTS_INSTANCING_ENABLED
UNITY_DOTS_INSTANCING_START(MaterialPropertyMetadata)
    UNITY_DOTS_INSTANCED_PROP(float4, _BaseColor)
    UNITY_DOTS_INSTANCED_PROP(float4, _EmissionColor)
    UNITY_DOTS_INSTANCED_PROP(float,  _Cutoff)
    UNITY_DOTS_INSTANCED_PROP(float,  _BumpScale)
    UNITY_DOTS_INSTANCED_PROP(float,  _Metallic)
    UNITY_DOTS_INSTANCED_PROP(float,  _Smoothness)
    UNITY_DOTS_INSTANCED_PROP(float,  _OcclusionStrength)
    UNITY_DOTS_INSTANCED_PROP(float,  _GrungeScale)
    UNITY_DOTS_INSTANCED_PROP(float,  _Dirt)
    UNITY_DOTS_INSTANCED_PROP(float,  _Wetness)
    UNITY_DOTS_INSTANCED_PROP(float,  _Rust)
    UNITY_DOTS_INSTANCED_PROP(float,  _Mold)
    UNITY_DOTS_INSTANCED_PROP(float,  _BloodStain)
    UNITY_DOTS_INSTANCED_PROP(float,  _Decay)
    UNITY_DOTS_INSTANCED_PROP(float,  _LocalDecayMix)
UNITY_DOTS_INSTANCING_END(MaterialPropertyMetadata)

static float4 unity_DOTS_Sampled_BaseColor;
static float4 unity_DOTS_Sampled_EmissionColor;
static float  unity_DOTS_Sampled_Cutoff;
static float  unity_DOTS_Sampled_BumpScale;
static float  unity_DOTS_Sampled_Metallic;
static float  unity_DOTS_Sampled_Smoothness;
static float  unity_DOTS_Sampled_OcclusionStrength;
static float  unity_DOTS_Sampled_GrungeScale;
static float  unity_DOTS_Sampled_Dirt;
static float  unity_DOTS_Sampled_Wetness;
static float  unity_DOTS_Sampled_Rust;
static float  unity_DOTS_Sampled_Mold;
static float  unity_DOTS_Sampled_BloodStain;
static float  unity_DOTS_Sampled_Decay;
static float  unity_DOTS_Sampled_LocalDecayMix;

void SetupDOTSDecayMaterialPropertyCaches()
{
    unity_DOTS_Sampled_BaseColor         = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float4, _BaseColor);
    unity_DOTS_Sampled_EmissionColor     = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float4, _EmissionColor);
    unity_DOTS_Sampled_Cutoff            = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Cutoff);
    unity_DOTS_Sampled_BumpScale         = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _BumpScale);
    unity_DOTS_Sampled_Metallic          = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Metallic);
    unity_DOTS_Sampled_Smoothness        = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Smoothness);
    unity_DOTS_Sampled_OcclusionStrength = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _OcclusionStrength);
    unity_DOTS_Sampled_GrungeScale       = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _GrungeScale);
    unity_DOTS_Sampled_Dirt              = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Dirt);
    unity_DOTS_Sampled_Wetness           = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Wetness);
    unity_DOTS_Sampled_Rust              = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Rust);
    unity_DOTS_Sampled_Mold              = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Mold);
    unity_DOTS_Sampled_BloodStain        = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _BloodStain);
    unity_DOTS_Sampled_Decay             = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _Decay);
    unity_DOTS_Sampled_LocalDecayMix     = UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float,  _LocalDecayMix);
}

#undef UNITY_SETUP_DOTS_MATERIAL_PROPERTY_CACHES
#define UNITY_SETUP_DOTS_MATERIAL_PROPERTY_CACHES() SetupDOTSDecayMaterialPropertyCaches()

#define _BaseColor         unity_DOTS_Sampled_BaseColor
#define _EmissionColor     unity_DOTS_Sampled_EmissionColor
#define _Cutoff            unity_DOTS_Sampled_Cutoff
#define _BumpScale         unity_DOTS_Sampled_BumpScale
#define _Metallic          unity_DOTS_Sampled_Metallic
#define _Smoothness        unity_DOTS_Sampled_Smoothness
#define _OcclusionStrength unity_DOTS_Sampled_OcclusionStrength
#define _GrungeScale       unity_DOTS_Sampled_GrungeScale
#define _Dirt              unity_DOTS_Sampled_Dirt
#define _Wetness           unity_DOTS_Sampled_Wetness
#define _Rust              unity_DOTS_Sampled_Rust
#define _Mold              unity_DOTS_Sampled_Mold
#define _BloodStain        unity_DOTS_Sampled_BloodStain
#define _Decay             unity_DOTS_Sampled_Decay
#define _LocalDecayMix     unity_DOTS_Sampled_LocalDecayMix
#endif

// Texturas custom (NO usar layout estándar de URP/Lit)
// _MaskMap:      R=Metallic, G=AO, B=Height/Cavity, A=Smoothness
// _DecayMaskMap: R=Dirt, G=Rust/Edge, B=Mold/Moisture
TEXTURE2D(_MaskMap);       SAMPLER(sampler_MaskMap);
TEXTURE2D(_DecayMaskMap);  SAMPLER(sampler_DecayMaskMap);
TEXTURE2D(_GrungeMap);     SAMPLER(sampler_GrungeMap);

// Muestreo triplanar ligero en World Space para evitar costuras en kits modulares
half SampleTriplanarGrunge(float3 positionWS, half3 normalWS, float scale)
{
    half3 blend = abs(normalWS);
    blend = pow(max(blend, half3(0.001, 0.001, 0.001)), 4.0);
    blend /= dot(blend, half3(1.0, 1.0, 1.0));

    float3 scaledPos = positionWS * max(scale, 0.01);
    half gx = SAMPLE_TEXTURE2D(_GrungeMap, sampler_GrungeMap, scaledPos.zy).r;
    half gy = SAMPLE_TEXTURE2D(_GrungeMap, sampler_GrungeMap, scaledPos.xz).r;
    half gz = SAMPLE_TEXTURE2D(_GrungeMap, sampler_GrungeMap, scaledPos.xy).r;

    return gx * blend.x + gy * blend.y + gz * blend.z;
}

// Requerido por DepthNormalsPass / LitMetaPass estándar de URP
inline void InitializeStandardLitSurfaceData(float2 uv, out SurfaceData outSurfaceData)
{
    outSurfaceData = (SurfaceData)0;
    half4 albedoAlpha = SampleAlbedoAlpha(uv, TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap));
    outSurfaceData.alpha = Alpha(albedoAlpha.a, _BaseColor, _Cutoff);
    outSurfaceData.albedo = albedoAlpha.rgb * _BaseColor.rgb;

#ifdef _MASKMAP
    half4 mask = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, uv);
    outSurfaceData.metallic = mask.r * _Metallic;
    outSurfaceData.occlusion = LerpWhiteTo(mask.g, _OcclusionStrength);
    outSurfaceData.smoothness = mask.a * _Smoothness;
#else
    outSurfaceData.metallic = _Metallic;
    outSurfaceData.occlusion = half(1.0);
    outSurfaceData.smoothness = _Smoothness;
#endif

    outSurfaceData.normalTS = SampleNormal(uv, TEXTURE2D_ARGS(_BumpMap, sampler_BumpMap), _BumpScale);
    outSurfaceData.emission = SampleEmission(uv, _EmissionColor.rgb, TEXTURE2D_ARGS(_EmissionMap, sampler_EmissionMap));
    outSurfaceData.specular = half3(0.0, 0.0, 0.0);
    outSurfaceData.clearCoatMask = half(0.0);
    outSurfaceData.clearCoatSmoothness = half(0.0);
}

// Inicialización completa con capas de Decay + Vertex Color + World Zones
inline void InitializeDecayLitSurfaceData(
    float2 uv,
    float3 positionWS,
    half3 normalWS,
    half4 vertexColor,
    out SurfaceData outSurfaceData)
{
    outSurfaceData = (SurfaceData)0;

    half4 albedoAlpha = SampleAlbedoAlpha(uv, TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap));
    outSurfaceData.alpha = Alpha(albedoAlpha.a, _BaseColor, _Cutoff);
    half3 baseAlbedo = albedoAlpha.rgb * _BaseColor.rgb;

#ifdef _MASKMAP
    half4 rawMask = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, uv);
    half4 customMask = half4(
        rawMask.r * _Metallic,
        LerpWhiteTo(rawMask.g, _OcclusionStrength),
        rawMask.b,
        rawMask.a * _Smoothness
    );
#else
    half4 customMask = half4(_Metallic, half(1.0), half(0.5), _Smoothness);
#endif

#ifdef _DECAYMASKMAP
    half3 decayMask = SAMPLE_TEXTURE2D(_DecayMaskMap, sampler_DecayMaskMap, uv).rgb;
#else
    half3 decayMask = half3(0.5, 0.35, 0.35);
#endif

    half3 baseNormalTS = SampleNormal(uv, TEXTURE2D_ARGS(_BumpMap, sampler_BumpMap), _BumpScale);
    half grunge = SampleTriplanarGrunge(positionWS, normalWS, _GrungeScale);

    float3 finalAlbedo;
    float3 finalNormalTS;
    float finalMetallic;
    float finalSmoothness;
    float finalOcclusion;

    EvaluateDecaySurface_float(
        baseAlbedo,
        baseNormalTS,
        customMask,
        decayMask,
        vertexColor,
        grunge,
        positionWS,
        _Dirt,
        _Wetness,
        _Rust,
        _Mold,
        _BloodStain,
        _Decay,
        _LocalDecayMix,
        finalAlbedo,
        finalNormalTS,
        finalMetallic,
        finalSmoothness,
        finalOcclusion
    );

    outSurfaceData.albedo = AlphaModulate((half3)finalAlbedo, outSurfaceData.alpha);
    outSurfaceData.normalTS = (half3)finalNormalTS;
    outSurfaceData.metallic = (half)finalMetallic;
    outSurfaceData.smoothness = (half)finalSmoothness;
    outSurfaceData.occlusion = (half)finalOcclusion;
    outSurfaceData.emission = SampleEmission(uv, _EmissionColor.rgb, TEXTURE2D_ARGS(_EmissionMap, sampler_EmissionMap));
    outSurfaceData.specular = half3(0.0, 0.0, 0.0);
    outSurfaceData.clearCoatMask = half(0.0);
    outSurfaceData.clearCoatSmoothness = half(0.0);
}

#endif
