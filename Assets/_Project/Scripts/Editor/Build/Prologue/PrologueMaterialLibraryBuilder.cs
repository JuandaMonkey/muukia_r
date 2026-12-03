#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Builder de la librería de materiales PBR procedurales para el Prólogo (Sub-fase 5B).
    /// Crea cada material base sobre MUUKIA/Art/DecaySurface con Triplanar Grunge, NormalMap y MaskMap,
    /// su variante dañada/ceniza para PR03_Restos, vidrios, espejo, aceite seco y ojos emisivos.
    /// </summary>
    public static class PrologueMaterialLibraryBuilder
    {
        public const string MatDir = "Assets/_Project/Art/Materials/Prologue";
        public const string LibAssetPath = "Assets/_Project/Settings/Art/Prologue_MaterialLibrary.asset";

        private readonly struct Spec
        {
            public readonly string FileKey;
            public readonly TextureFactory.PbrTextureSet Tex;
            public readonly Color BaseTint, DamagedTint;
            public readonly float MetallicMul, BaseSmoothMul, DamagedSmoothMul;
            public readonly float BaseDirt, BaseRust, DamagedDirt, DamagedRust;
            public readonly float GrungeScale;
            public readonly Vector2 Tiling;

            public Spec(
                string fileKey, TextureFactory.PbrTextureSet tex, Color baseTint, Color dmgTint,
                float metallicMul, float baseSmoothMul, float dmgSmoothMul,
                float baseDirt, float baseRust, float dmgDirt, float dmgRust,
                float grungeScale, Vector2 tiling)
            {
                FileKey = fileKey; Tex = tex; BaseTint = baseTint; DamagedTint = dmgTint;
                MetallicMul = metallicMul; BaseSmoothMul = baseSmoothMul; DamagedSmoothMul = dmgSmoothMul;
                BaseDirt = baseDirt; BaseRust = baseRust; DamagedDirt = dmgDirt; DamagedRust = dmgRust;
                GrungeScale = grungeScale; Tiling = tiling;
            }
        }

        public static PrologueMaterialLibrarySO BuildAll(bool forceRegenerateTextures = false)
        {
            BuildReflect.EnsureDir(MatDir);
            BuildReflect.EnsureDir(Path.GetDirectoryName(LibAssetPath).Replace('\\', '/'));

            var tex = PrologueTextureGenerator.GenerateAll(forceRegenerateTextures);
            Shader decay = LoadShader("Assets/_Project/Art/Shaders/MUUKIA_DecayLit.shader", "MUUKIA/Art/DecaySurface", "Universal Render Pipeline/Lit");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? decay;

            var specs = new Spec[]
            {
                new Spec("BrickAdobePlaster", tex.BrickAdobePlaster, new Color(0.86f, 0.80f, 0.72f), new Color(0.56f, 0.50f, 0.45f), 0f, 0.95f, 0.52f, 0.14f, 0.00f, 0.58f, 0.18f, 0.34f, new Vector2(2f, 2f)),
                new Spec("TileFloor", tex.TileFloor, new Color(0.84f, 0.79f, 0.72f), new Color(0.54f, 0.49f, 0.44f), 0f, 0.98f, 0.50f, 0.10f, 0.00f, 0.62f, 0.12f, 0.42f, new Vector2(3f, 3f)),
                new Spec("WoodDarkWorn", tex.WoodDarkWorn, new Color(0.76f, 0.64f, 0.52f), new Color(0.46f, 0.38f, 0.32f), 0f, 0.95f, 0.48f, 0.12f, 0.00f, 0.60f, 0.15f, 0.45f, Vector2.one),
                new Spec("PaintedMetalRust", tex.PaintedMetalRust, new Color(0.88f, 0.80f, 0.66f), new Color(0.56f, 0.48f, 0.40f), 1f, 0.95f, 0.52f, 0.16f, 0.22f, 0.56f, 0.58f, 0.36f, new Vector2(2f, 2f)),
                new Spec("BusVinylSeat", tex.BusVinylSeat, new Color(0.84f, 0.82f, 0.76f), new Color(0.54f, 0.50f, 0.45f), 0f, 0.92f, 0.48f, 0.14f, 0.00f, 0.64f, 0.12f, 0.50f, new Vector2(2f, 2f)),
                new Spec("BusRubberFloor", tex.BusRubberFloor, new Color(0.82f, 0.80f, 0.76f), new Color(0.52f, 0.48f, 0.44f), 0f, 0.90f, 0.48f, 0.18f, 0.00f, 0.68f, 0.10f, 0.40f, new Vector2(3f, 3f)),
                new Spec("AsphaltRoad", tex.AsphaltRoad, new Color(0.80f, 0.78f, 0.75f), new Color(0.50f, 0.46f, 0.42f), 0f, 0.90f, 0.45f, 0.15f, 0.00f, 0.66f, 0.14f, 0.24f, new Vector2(6f, 6f)),
                new Spec("SonoraDirtStone", tex.SonoraDirtStone, new Color(0.84f, 0.78f, 0.70f), new Color(0.56f, 0.49f, 0.42f), 0f, 0.88f, 0.45f, 0.18f, 0.00f, 0.60f, 0.12f, 0.22f, new Vector2(8f, 8f)),
                new Spec("GasStationSheet", tex.GasStationSheet, new Color(0.84f, 0.80f, 0.75f), new Color(0.54f, 0.48f, 0.42f), 1f, 0.94f, 0.50f, 0.16f, 0.24f, 0.58f, 0.58f, 0.32f, new Vector2(3f, 2f)),
                new Spec("PedestalConcrete", tex.PedestalConcrete, new Color(0.84f, 0.80f, 0.74f), new Color(0.54f, 0.48f, 0.43f), 0f, 0.90f, 0.46f, 0.16f, 0.00f, 0.65f, 0.18f, 0.36f, new Vector2(2f, 2f)),
                new Spec("YaquiStatueStone", tex.YaquiStatueStone, new Color(0.84f, 0.79f, 0.72f), new Color(0.54f, 0.48f, 0.42f), 0f, 0.92f, 0.48f, 0.14f, 0.00f, 0.58f, 0.14f, 0.38f, Vector2.one),
                new Spec("FabricCanvas", tex.FabricCanvas, new Color(0.84f, 0.79f, 0.71f), new Color(0.54f, 0.48f, 0.42f), 0f, 0.88f, 0.46f, 0.14f, 0.00f, 0.62f, 0.10f, 0.48f, new Vector2(2f, 2f)),
                new Spec("YaquiCeremonialCloth", tex.YaquiCeremonialCloth, new Color(0.90f, 0.87f, 0.80f), new Color(0.58f, 0.52f, 0.46f), 0f, 0.88f, 0.46f, 0.10f, 0.00f, 0.54f, 0.08f, 0.46f, new Vector2(2f, 2f))
            };

            var pairs = new (Material baseMat, Material dmgMat)[specs.Length];
            for (int i = 0; i < specs.Length; i++)
            {
                pairs[i].baseMat = BuildOpaqueMat(specs[i], tex.TriplanarGrunge, decay, damaged: false);
                pairs[i].dmgMat = BuildOpaqueMat(specs[i], tex.TriplanarGrunge, decay, damaged: true);
            }

            Material glassClean = BuildTransparentMat($"{MatDir}/M_PR_Glass_Clean.mat", urpLit, null, null, new Color(0.84f, 0.90f, 0.89f, 0.20f), 0.94f, 3000);
            Material glassDirty = BuildTransparentMat($"{MatDir}/M_PR_Glass_Dirty.mat", urpLit, tex.GlassDirty.Albedo, tex.GlassDirty.Normal, new Color(0.82f, 0.86f, 0.84f, 0.36f), 0.84f, 3000);
            Material glassShattered = BuildTransparentMat($"{MatDir}/M_PR_Glass_Shattered.mat", urpLit, tex.GlassShattered.Albedo, tex.GlassShattered.Normal, new Color(0.90f, 0.92f, 0.90f, 0.78f), 0.72f, 3000, bumpScale: 1.35f);
            Material mirrorMat = BuildMirrorMat($"{MatDir}/M_PR_Mirror_Reflective.mat", decay);
            Material oilStainMat = BuildTransparentMat($"{MatDir}/M_PR_DryOilStain.mat", urpLit, tex.DryOilStain, null, new Color(0.92f, 0.88f, 0.82f, 0.92f), 0.24f, 3002);
            Material dancerEyesMat = BuildEmissiveMat($"{MatDir}/M_PR_Dancer_RedEyes.mat", decay, new Color(0.65f, 0.05f, 0.04f), new Color(1.0f, 0.12f, 0.10f) * 4.0f);

            PrologueMaterialLibrarySO lib = LoadOrCreateLibrary();
            lib.AssignAll(
                pairs[0].baseMat, pairs[0].dmgMat,
                pairs[1].baseMat, pairs[1].dmgMat,
                pairs[2].baseMat, pairs[2].dmgMat,
                pairs[3].baseMat, pairs[3].dmgMat,
                pairs[4].baseMat, pairs[4].dmgMat,
                pairs[5].baseMat, pairs[5].dmgMat,
                pairs[6].baseMat, pairs[6].dmgMat,
                pairs[7].baseMat, pairs[7].dmgMat,
                pairs[8].baseMat, pairs[8].dmgMat,
                pairs[9].baseMat, pairs[9].dmgMat,
                pairs[10].baseMat, pairs[10].dmgMat,
                pairs[11].baseMat, pairs[11].dmgMat,
                pairs[12].baseMat, pairs[12].dmgMat,
                glassClean, glassDirty, glassShattered,
                mirrorMat, oilStainMat, dancerEyesMat);

            EditorUtility.SetDirty(lib);
            AssetDatabase.SaveAssets();
            ValidateLibrary(lib);
            return lib;
        }

        private static Material BuildOpaqueMat(Spec s, Texture2D grunge, Shader shader, bool damaged)
        {
            string suffix = damaged ? "_Damaged" : string.Empty;
            string path = $"{MatDir}/M_PR_{s.FileKey}{suffix}.mat";
            Material mat = LoadOrCreateMaterial(path, shader);

            mat.SetColor("_BaseColor", damaged ? s.DamagedTint : s.BaseTint);
            mat.SetTexture("_BaseMap", s.Tex.Albedo);
            mat.SetTextureScale("_BaseMap", s.Tiling);
            mat.SetTexture("_BumpMap", s.Tex.Normal);
            mat.SetFloat("_BumpScale", damaged ? 1.25f : 0.95f);
            mat.EnableKeyword("_NORMALMAP");

            mat.SetTexture("_MaskMap", s.Tex.MaskMap);
            mat.SetFloat("_UseMaskMap", 1f);
            mat.EnableKeyword("_MASKMAP");

            mat.SetTexture("_DecayMaskMap", s.Tex.DecayMask);
            mat.SetFloat("_UseDecayMaskMap", 1f);
            mat.EnableKeyword("_DECAYMASKMAP");

            mat.SetTexture("_GrungeMap", grunge);
            mat.SetFloat("_GrungeScale", s.GrungeScale);
            mat.SetFloat("_Metallic", s.MetallicMul);
            mat.SetFloat("_Smoothness", damaged ? s.DamagedSmoothMul : s.BaseSmoothMul);
            mat.SetFloat("_OcclusionStrength", 1.0f);

            mat.SetFloat("_Dirt", damaged ? s.DamagedDirt : s.BaseDirt);
            mat.SetFloat("_Rust", damaged ? s.DamagedRust : s.BaseRust);
            mat.SetFloat("_Wetness", 0f);
            mat.SetFloat("_Mold", damaged ? 0.14f : 0f);
            mat.SetFloat("_BloodStain", 0f);
            mat.SetFloat("_Decay", damaged ? 0.68f : 0.08f);
            mat.SetFloat("_LocalDecayMix", damaged ? 0.85f : 0f);
            mat.enableInstancing = true;

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material BuildTransparentMat(
            string path, Shader shader, Texture2D baseMap, Texture2D normalMap,
            Color tint, float smoothness, int renderQueue, float bumpScale = 1.0f)
        {
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = renderQueue;
            mat.SetTexture("_BaseMap", baseMap);
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", 0f);

            if (normalMap != null)
            {
                mat.SetTexture("_BumpMap", normalMap);
                mat.SetFloat("_BumpScale", bumpScale);
                mat.EnableKeyword("_NORMALMAP");
            }
            else
            {
                mat.DisableKeyword("_NORMALMAP");
            }

            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material BuildMirrorMat(string path, Shader shader)
        {
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetColor("_BaseColor", new Color(0.86f, 0.88f, 0.86f));
            mat.SetFloat("_UseMaskMap", 0f);
            mat.DisableKeyword("_MASKMAP");
            mat.SetFloat("_UseDecayMaskMap", 0f);
            mat.DisableKeyword("_DECAYMASKMAP");
            mat.DisableKeyword("_NORMALMAP");
            mat.SetFloat("_Metallic", 0.98f);
            mat.SetFloat("_Smoothness", 0.96f);
            mat.SetFloat("_LocalDecayMix", 0f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material BuildEmissiveMat(string path, Shader shader, Color baseCol, Color emission)
        {
            Material mat = LoadOrCreateMaterial(path, shader);
            mat.SetColor("_BaseColor", baseCol);
            mat.SetFloat("_UseMaskMap", 0f);
            mat.DisableKeyword("_MASKMAP");
            mat.SetFloat("_UseDecayMaskMap", 0f);
            mat.DisableKeyword("_DECAYMASKMAP");
            mat.DisableKeyword("_NORMALMAP");
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", 0.72f);
            mat.SetFloat("_UseEmission", 1f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material LoadOrCreateMaterial(string path, Shader shader)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;
            return mat;
        }

        private static PrologueMaterialLibrarySO LoadOrCreateLibrary()
        {
            var lib = AssetDatabase.LoadAssetAtPath<PrologueMaterialLibrarySO>(LibAssetPath);
            if (lib != null) return lib;
            lib = ScriptableObject.CreateInstance<PrologueMaterialLibrarySO>();
            AssetDatabase.CreateAsset(lib, LibAssetPath);
            return lib;
        }

        private static Shader LoadShader(string assetPath, string primaryName, string fallbackName)
        {
            Shader s = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
            if (s != null) return s;
            s = Shader.Find(primaryName);
            return s != null ? s : Shader.Find(fallbackName);
        }

        private static void ValidateLibrary(PrologueMaterialLibrarySO lib)
        {
            List<Material> all = lib.GetAllMaterials();
            int bad = 0;
            for (int i = 0; i < all.Count; i++)
            {
                Material m = all[i];
                if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader")
                {
                    bad++;
                    Debug.LogError($"[MUUKIA 5B] Material inválido/rosa en índice {i} de Prologue_MaterialLibrary.");
                }
            }
            if (bad == 0) Debug.Log($"[MUUKIA 5B] Librería PBR validada ({all.Count} materiales, 0 errores, 0 rosas).");
        }
    }
}
#endif
