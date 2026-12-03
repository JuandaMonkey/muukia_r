#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Configura de forma idempotente PC_Renderer y PC_RPAsset:
    /// - DecalRendererFeature (DBuffer, AlbedoNormalMAOS, draw distance 35m, decal layers)
    /// - NightVisionRendererFeature (referencia directa a M_NightVision_Camcorder y shader para no stripearse)
    /// - Shadow Atlas adicional 4096 y tiers optimizados para luces puntuales/spot.
    /// </summary>
    public static class RendererSetup
    {
        public const string PCRendererPath = "Assets/_Project/Settings/URP/PC_Renderer.asset";
        public const string PCRPAssetPath = "Assets/_Project/Settings/URP/PC_RPAsset.asset";
        public const string NightVisionShaderPath = "Assets/_Project/Art/Shaders/Fullscreen/MUUKIA_NightVision.shader";
        public const string NightVisionMaterialDir = "Assets/_Project/Art/Materials";
        public const string NightVisionMaterialPath = "Assets/_Project/Art/Materials/M_NightVision_Camcorder.mat";

        public static void Configure()
        {
            BuildReflect.EnsureDir(NightVisionMaterialDir);

            Material nvMat = CreateOrUpdateNightVisionMaterial();
            ConfigurePCRenderer(nvMat);
            ConfigurePCRPAsset();

            AssetDatabase.SaveAssets();
            Debug.Log("[MUUKIA Build] RendererSetup completado (Decal DBuffer + NightVision + Shadow Atlas 4096).");
        }

        private static Material CreateOrUpdateNightVisionMaterial()
        {
            Shader nvShader = AssetDatabase.LoadAssetAtPath<Shader>(NightVisionShaderPath);
            if (nvShader == null)
            {
                Debug.LogError($"[MUUKIA Build] Falta el shader Night Vision en '{NightVisionShaderPath}'.");
                return null;
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(NightVisionMaterialPath);
            if (mat == null)
            {
                mat = new Material(nvShader);
                AssetDatabase.CreateAsset(mat, NightVisionMaterialPath);
            }
            else if (mat.shader != nvShader)
            {
                mat.shader = nvShader;
            }

            mat.SetColor("_IRTint", new Color(0.392f, 0.851f, 0.482f, 1f));
            mat.SetColor("_IRShadowColor", new Color(0.035f, 0.094f, 0.051f, 1f));
            mat.SetFloat("_Gain", 5.2f);
            mat.SetFloat("_GammaLift", 0.62f);
            mat.SetFloat("_HighlightBloom", 0.42f);
            mat.SetFloat("_NoiseIntensity", 0.14f);
            mat.SetFloat("_ScanlineIntensity", 0.16f);
            mat.SetFloat("_VignetteStrength", 0.72f);
            mat.SetFloat("_LensDistortion", -0.055f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void ConfigurePCRenderer(Material nvMat)
        {
            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(PCRendererPath);
            if (rendererData == null)
            {
                Debug.LogError($"[MUUKIA Build] Falta '{PCRendererPath}'.");
                return;
            }

            DecalRendererFeature decalFeature = FindOrCreateFeature<DecalRendererFeature>(rendererData, "DecalRendererFeature");
            if (decalFeature != null)
            {
                SerializedObject dso = new SerializedObject(decalFeature);
                SerializedProperty settings = dso.FindProperty("m_Settings");
                if (settings != null)
                {
                    SerializedProperty tech = settings.FindPropertyRelative("technique");
                    if (tech != null) tech.intValue = 1; // DBuffer
                    SerializedProperty maxDist = settings.FindPropertyRelative("maxDrawDistance");
                    if (maxDist != null) maxDist.floatValue = 35f;
                    SerializedProperty layers = settings.FindPropertyRelative("decalLayers");
                    if (layers != null) layers.boolValue = true;
                    SerializedProperty dbuf = settings.FindPropertyRelative("dBufferSettings");
                    if (dbuf != null)
                    {
                        SerializedProperty surf = dbuf.FindPropertyRelative("surfaceData");
                        if (surf != null) surf.intValue = 2; // AlbedoNormalMAOS
                    }
                }
                dso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(decalFeature);
            }

            NightVisionRendererFeature nvFeature = FindOrCreateFeature<NightVisionRendererFeature>(rendererData, "NightVisionRendererFeature");
            if (nvFeature != null)
            {
                nvFeature.NightVisionMaterial = nvMat;
                nvFeature.NightVisionShader = nvMat != null ? nvMat.shader : AssetDatabase.LoadAssetAtPath<Shader>(NightVisionShaderPath);
                nvFeature.SetActive(true);
                EditorUtility.SetDirty(nvFeature);
            }

            EditorUtility.SetDirty(rendererData);
        }

        private static T FindOrCreateFeature<T>(UniversalRendererData rendererData, string featureName) where T : ScriptableRendererFeature
        {
            foreach (ScriptableRendererFeature f in rendererData.rendererFeatures)
            {
                if (f is T typed) return typed;
            }

            T created = ScriptableObject.CreateInstance<T>();
            created.name = featureName;
            AssetDatabase.AddObjectToAsset(created, rendererData);
            rendererData.rendererFeatures.Add(created);
            rendererData.SetDirty();
            return created;
        }

        private static void ConfigurePCRPAsset()
        {
            UniversalRenderPipelineAsset rpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PCRPAssetPath);
            if (rpAsset == null) return;

            SerializedObject rso = new SerializedObject(rpAsset);
            SetRPInt(rso, "m_AdditionalLightsShadowmapResolution", 4096);
            SetRPInt(rso, "m_AdditionalLightsShadowResolutionTierLow", 256);
            SetRPInt(rso, "m_AdditionalLightsShadowResolutionTierMedium", 512);
            SetRPInt(rso, "m_AdditionalLightsShadowResolutionTierHigh", 1024);
            SetRPInt(rso, "m_MainLightShadowmapResolution", 2048);
            rso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(rpAsset);
        }

        private static void SetRPInt(SerializedObject so, string prop, int value)
        {
            SerializedProperty p = so.FindProperty(prop);
            if (p != null) p.intValue = value;
        }
    }
}
#endif
