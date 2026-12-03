#ifndef MUUKIA_DECAY_SURFACE_CORE_INCLUDED
#define MUUKIA_DECAY_SURFACE_CORE_INCLUDED

// ============================================================================
// MUUKIA - Decay Surface Core (Unity 6 URP 17.6+ / Forward+ & Shader Graph)
// Layout custom de MaskMap: R = Metallic, G = AO, B = Height/Cavity, A = Smoothness
// Compatible con SRP Batcher y GPU Resident Drawer (sin MaterialPropertyBlock).
// ============================================================================

#define MUUKIA_MAX_DECAY_ZONES 8

// Propiedades globales empujadas por GlobalDecayController.cs
float _GlobalDecayLevel;
float _GlobalDirtBoost;
float _GlobalWetnessBoost;
float _GlobalRustBoost;
float _GlobalMoldBoost;
float _GlobalBloodBoost;
half4 _GlobalDecayTint; // rgb = tinte enfermizo, a = fuerza máxima

float _MUUKIA_DecayZoneCount;
float4 _MUUKIA_DecayZoneBounds[MUUKIA_MAX_DECAY_ZONES]; // xyz = center, w = radius
float4 _MUUKIA_DecayZoneParams[MUUKIA_MAX_DECAY_ZONES]; // x = targetDecay, y = blendWeight, z = extraWetness, w = extraMold

// Evalúa Decay efectivo combinando Global + Local + hasta 8 zonas espaciales en World Space
void ComputeWorldSpaceDecay_float(
    float3 positionWS,
    float localDecayOverride,
    float localDecayMix,
    out float effectiveDecay,
    out float zoneWetnessExtra,
    out float zoneMoldExtra)
{
    float baseDecay = lerp(_GlobalDecayLevel, localDecayOverride, saturate(localDecayMix));
    effectiveDecay = baseDecay;
    zoneWetnessExtra = 0.0;
    zoneMoldExtra = 0.0;

    int count = 0;
    if (_MUUKIA_DecayZoneCount > 0.5)
    {
        count = min((int)(_MUUKIA_DecayZoneCount + 0.5), MUUKIA_MAX_DECAY_ZONES);
        [loop]
        for (int i = 0; i < count; i++)
        {
            float4 bounds = _MUUKIA_DecayZoneBounds[i];
            float4 parms = _MUUKIA_DecayZoneParams[i];
            float radius = max(bounds.w, 0.001);
            float dist = distance(positionWS, bounds.xyz);
            float falloff = saturate(1.0 - (dist / radius));
            // Smoothstep cúbico para bordes suaves entre habitaciones
            falloff = falloff * falloff * (3.0 - 2.0 * falloff);
            float w = saturate(falloff * parms.y);

            effectiveDecay = lerp(effectiveDecay, parms.x, w);
            zoneWetnessExtra = max(zoneWetnessExtra, parms.z * w);
            zoneMoldExtra = max(zoneMoldExtra, parms.w * w);
        }
    }

    effectiveDecay = saturate(effectiveDecay);
}

// Función principal compatible con Shader Graph (Custom Function Node) y MUUKIA_DecayLit.shader
void EvaluateDecaySurface_float(
    float3 baseAlbedo,
    float3 baseNormalTS,
    float4 customMaskRGBA,   // R=Metallic, G=AO, B=Height, A=Smoothness
    float3 decayMaskRGB,     // R=DirtMask, G=RustEdgeMask, B=MoldMoistureMask
    float4 vertexColorRGBA,  // R=Dirt, G=Mold, B=Rust, A=OrganicVariation
    float grungeSample,      // 0..1 ruido triplanar o detalle
    float3 positionWS,
    float dirtParam,
    float wetnessParam,
    float rustParam,
    float moldParam,
    float bloodParam,
    float localDecayOverride,
    float localDecayMix,
    out float3 outAlbedo,
    out float3 outNormalTS,
    out float outMetallic,
    out float outSmoothness,
    out float outOcclusion)
{
    float decay;
    float zoneWetExtra;
    float zoneMoldExtra;
    ComputeWorldSpaceDecay_float(positionWS, localDecayOverride, localDecayMix, decay, zoneWetExtra, zoneMoldExtra);

    float metallic = customMaskRGBA.r;
    float ao = customMaskRGBA.g;
    float height = customMaskRGBA.b;
    float smoothness = customMaskRGBA.a;
    float3 normalTS = baseNormalTS;
    float3 albedo = baseAlbedo;

    // 1. Tinte atmosférico sutil hacia verdes/amarillos enfermizos al subir Decay
    float tintWeight = saturate(decay * _GlobalDecayTint.a);
    albedo = lerp(albedo, albedo * _GlobalDecayTint.rgb, tintWeight);

    // Factor de variación orgánica por vértice y grunge triplanar
    float organicNoise = saturate(lerp(grungeSample, vertexColorRGBA.a, 0.35));
    float cavityFactor = saturate(1.0 - ao);

    // 2. DIRT / MUGRE (aparece primero, desde Decay bajo)
    float dirtDriver = saturate(dirtParam + (_GlobalDirtBoost * decay));
    float dirtSource = saturate(max(decayMaskRGB.r, vertexColorRGBA.r) * 0.75 + cavityFactor * 0.55 + (organicNoise - 0.35) * 0.6);
    float dirtMask = smoothstep(1.0 - dirtDriver - 0.15, 1.0 - dirtDriver + 0.25, dirtSource) * step(0.001, dirtDriver);
    dirtMask = saturate(dirtMask * dirtDriver * 1.35);

    float3 dirtColor = float3(0.095, 0.088, 0.068); // Mugre marrón-oliva desaturada
    albedo = lerp(albedo, dirtColor, dirtMask * 0.72);
    smoothness = lerp(smoothness, 0.10, dirtMask * 0.85);
    ao = lerp(ao, ao * 0.75, dirtMask);

    // 3. RUST / ÓXIDO (en bordes, metal y grietas conforme sube Decay)
    float rustDriver = saturate(rustParam + (_GlobalRustBoost * decay));
    float rustSource = saturate(max(decayMaskRGB.g, vertexColorRGBA.b) * 0.85 + (1.0 - height) * 0.35 + (organicNoise - 0.4) * 0.5);
    float rustMask = smoothstep(1.0 - rustDriver - 0.12, 1.0 - rustDriver + 0.22, rustSource) * step(0.001, rustDriver);
    rustMask = saturate(rustMask * rustDriver * 1.4);

    float3 rustColor = lerp(float3(0.145, 0.055, 0.038), float3(0.22, 0.095, 0.055), organicNoise);
    albedo = lerp(albedo, rustColor, rustMask * 0.88);
    metallic = lerp(metallic, 0.08, rustMask * 0.85); // El óxido mata la conductividad metálica
    smoothness = lerp(smoothness, 0.14, rustMask * 0.90);

    // 4. MOLD / MOHO Y ESPORAS (zonas húmedas, baja luminosidad)
    float moldDriver = saturate(moldParam + (_GlobalMoldBoost * decay) + zoneMoldExtra);
    float moldSource = saturate(max(decayMaskRGB.b, vertexColorRGBA.g) * 0.85 + cavityFactor * 0.45 + (organicNoise - 0.45) * 0.7);
    float moldMask = smoothstep(1.0 - moldDriver - 0.10, 1.0 - moldDriver + 0.20, moldSource) * step(0.001, moldDriver);
    moldMask = saturate(moldMask * moldDriver * 1.45);

    float3 moldColor = lerp(float3(0.045, 0.055, 0.036), float3(0.09, 0.105, 0.068), organicNoise);
    albedo = lerp(albedo, moldColor, moldMask * 0.85);
    smoothness = lerp(smoothness, 0.07, moldMask * 0.92);
    ao = lerp(ao, ao * 0.65, moldMask);

    // 5. BLOOD STAIN (sangre seca/oxidada sutil, sin rojo saturado de caricatura)
    float bloodDriver = saturate(bloodParam + (_GlobalBloodBoost * decay));
    float bloodSource = saturate(decayMaskRGB.r * 0.6 + (1.0 - height) * 0.4 + (grungeSample - 0.5) * 0.65);
    float bloodMask = smoothstep(1.0 - bloodDriver - 0.08, 1.0 - bloodDriver + 0.15, bloodSource) * step(0.001, bloodDriver);
    bloodMask = saturate(bloodMask * bloodDriver * 1.3);

    float3 bloodColor = lerp(float3(0.075, 0.015, 0.014), float3(0.14, 0.028, 0.022), grungeSample);
    albedo = lerp(albedo, bloodColor, bloodMask * 0.88);
    smoothness = lerp(smoothness, 0.26, bloodMask * 0.75);

    // 6. WETNESS / HUMEDAD (oscurecimiento por porosidad + reflejo especular realista)
    float wetDriver = saturate(wetnessParam + (_GlobalWetnessBoost * decay) + zoneWetExtra);
    float wetSource = saturate(max(decayMaskRGB.b, vertexColorRGBA.g) * 0.65 + (1.0 - height) * 0.55 + (grungeSample - 0.3) * 0.4);
    float wetMask = smoothstep(1.0 - wetDriver - 0.15, 1.0 - wetDriver + 0.20, wetSource) * step(0.001, wetDriver);
    wetMask = saturate(wetMask * wetDriver * 1.25);

    // Superficie porosa húmeda absorbe luz (albedo más oscuro) y gana smoothness alto
    float porosityDarken = lerp(1.0, 0.56, wetMask * (1.0 - metallic));
    albedo *= porosityDarken;
    smoothness = lerp(smoothness, 0.91, wetMask);
    // Agua acumulada aplana suavemente el micro-relieve normal
    normalTS = normalize(lerp(normalTS, float3(0.0, 0.0, 1.0), wetMask * 0.55));

    outAlbedo = saturate(albedo);
    outNormalTS = normalTS;
    outMetallic = saturate(metallic);
    outSmoothness = saturate(smoothness);
    outOcclusion = saturate(ao);
}

// Variante half precision para Shader Graph si el grafo usa Half
void EvaluateDecaySurface_half(
    half3 baseAlbedo,
    half3 baseNormalTS,
    half4 customMaskRGBA,
    half3 decayMaskRGB,
    half4 vertexColorRGBA,
    half grungeSample,
    float3 positionWS,
    half dirtParam,
    half wetnessParam,
    half rustParam,
    half moldParam,
    half bloodParam,
    half localDecayOverride,
    half localDecayMix,
    out half3 outAlbedo,
    out half3 outNormalTS,
    out half outMetallic,
    out half outSmoothness,
    out half outOcclusion)
{
    float3 oAlb, oNrm;
    float oMet, oSmo, oOcc;
    EvaluateDecaySurface_float(
        baseAlbedo, baseNormalTS, customMaskRGBA, decayMaskRGB, vertexColorRGBA,
        (float)grungeSample, positionWS,
        (float)dirtParam, (float)wetnessParam, (float)rustParam, (float)moldParam, (float)bloodParam,
        (float)localDecayOverride, (float)localDecayMix,
        oAlb, oNrm, oMet, oSmo, oOcc);

    outAlbedo = (half3)oAlb;
    outNormalTS = (half3)oNrm;
    outMetallic = (half)oMet;
    outSmoothness = (half)oSmo;
    outOcclusion = (half)oOcc;
}

#endif
