#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye e idempotentemente actualiza todos los materiales MUUKIA/Art/DecaySurface,
    /// vidrios, emisivos, vehículos, UI y VFX enlazando shaders por AssetDatabase.
    /// </summary>
    public static class MaterialFactory
    {
        public const string MatArchDir = "Assets/_Project/Art/Materials/Architecture";
        public const string MatPropsDir = "Assets/_Project/Art/Materials/Props";
        public const string MatCharDir = "Assets/_Project/Art/Materials/Characters";
        public const string MatUIDir = "Assets/_Project/Art/Materials/UI";
        public const string MatVfxDir = "Assets/_Project/Art/Materials/VFX";

        public sealed class MaterialLibrary
        {
            public Material PlasterOchre;
            public Material PlasterHallway;
            public Material ConcreteBlock;
            public Material TileFloor;
            public Material WoodDoor;
            public Material WoodDark;
            public Material WallBaseboard;
            public Material MetalRustCorrugated;
            public Material PatioDirt;
            public Material ConcretePatio;
            public Material WindowGlass;
            public Material WindowBlinds;
            public Material DesertRidge;
            public Material SonoraSky;

            public Material CeramicWhite;
            public Material MetalBrushed;
            public Material FabricSofa;
            public Material FabricSheet;
            public Material FabricCurtain;
            public Material GlassWater;
            public Material PillAmber;
            public Material PaperPrinted;
            public Material PrescriptionPaper;
            public Material CRTGlass;
            public Material FoliageDesert;
            public Material MesquiteBark;
            public Material EmissiveBulb;
            public Material EmissiveRedLED;
            public Material CamcorderBody;
            public Material CamcorderGrip;
            public Material CamcorderLens;

            public Material ShirtOchre;
            public Material DenimJeans;
            public Material BandageWhite;
            public Material SkinNatural;
            public Material HairDark;
            public Material MotherCardigan;
            public Material MotherBlouse;
            public Material MotherHairGray;

            public Material CarPaint;
            public Material CarGlass;
            public Material CarRubber;
            public Material CarChrome;

            public Material UiGrungeTitle;
            public Material SunShaftAdditive;
            public Material DustParticleAdditive;
            public Material InteractableOutline;
        }

        public static MaterialLibrary BuildAllMaterials(TextureFactory.TextureLibrary tex)
        {
            BuildReflect.EnsureDir(MatArchDir);
            BuildReflect.EnsureDir(MatPropsDir);
            BuildReflect.EnsureDir(MatCharDir);
            BuildReflect.EnsureDir(MatUIDir);
            BuildReflect.EnsureDir(MatVfxDir);
            BuildReflect.EnsureDir("Assets/_Project/Resources");

            Shader decayShader = LoadShader("Assets/_Project/Art/Shaders/MUUKIA_DecayLit.shader", "MUUKIA/Art/DecaySurface", "Universal Render Pipeline/Lit");
            Shader sunShader = LoadShader("Assets/_Project/Art/Shaders/VFX/MUUKIA_SunShaftAdditive.shader", "MUUKIA/VFX/SunShaftAdditive", "Universal Render Pipeline/Particles/Unlit");
            Shader grungeUiShader = LoadShader("Assets/_Project/Art/Shaders/UI/MUUKIA_GrungeTitle.shader", "MUUKIA/UI/GrungeTitle", "UI/Default");
            Shader outlineShader = LoadShader("Assets/_Project/Art/Shaders/VFX/MUUKIA_InteractableOutline.shader", "MUUKIA/UI/InteractableOutline", "Universal Render Pipeline/Unlit");
            Shader skyShader = LoadShader("Assets/_Project/Art/Shaders/Environment/MUUKIA_SonoraSky.shader", "MUUKIA/Env/SonoraSky", "Skybox/Procedural");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");

            var lib = new MaterialLibrary
            {
                PlasterOchre = CreateDecayMat(MatArchDir + "/M_Arch_PlasterOchre.mat", decayShader, tex.PlasterOchre, new Color(0.84f, 0.80f, 0.72f), 0f, 0.22f, Vector2.one * 2f),
                PlasterHallway = CreateDecayMat(MatArchDir + "/M_Arch_PlasterHallway.mat", decayShader, tex.PlasterHallway, new Color(0.76f, 0.73f, 0.68f), 0f, 0.18f, Vector2.one * 2f),
                ConcreteBlock = CreateDecayMat(MatArchDir + "/M_Arch_ConcreteBlock.mat", decayShader, tex.ConcreteBlock, new Color(0.78f, 0.74f, 0.68f), 0f, 0.24f, Vector2.one * 2f),
                TileFloor = CreateDecayMat(MatArchDir + "/M_Arch_TileFloor.mat", decayShader, tex.TileFloor, new Color(0.82f, 0.78f, 0.72f), 0f, 0.50f, new Vector2(3f, 3f)),
                WoodDoor = CreateDecayMat(MatArchDir + "/M_Arch_WoodDoor.mat", decayShader, tex.WoodDoor, new Color(0.72f, 0.58f, 0.44f), 0f, 0.42f),
                WoodDark = CreateDecayMat(MatPropsDir + "/M_Prop_WoodDark.mat", decayShader, tex.WoodWorn, new Color(0.55f, 0.42f, 0.30f), 0f, 0.38f),
                WallBaseboard = CreateDecayMat(MatArchDir + "/M_Arch_WallBaseboard.mat", decayShader, tex.WoodWorn, new Color(0.40f, 0.34f, 0.28f), 0f, 0.28f, new Vector2(2f, 1f)),
                MetalRustCorrugated = CreateDecayMat(MatArchDir + "/M_Arch_MetalRust.mat", decayShader, tex.MetalRust, new Color(0.68f, 0.62f, 0.56f), 0.60f, 0.32f, new Vector2(3f, 2f)),
                PatioDirt = CreateDecayMat(MatArchDir + "/M_Arch_PatioDirt.mat", decayShader, tex.DirtSonora, new Color(0.82f, 0.76f, 0.68f), 0f, 0.10f, new Vector2(5f, 5f)),
                ConcretePatio = CreateDecayMat(MatArchDir + "/M_Arch_ConcretePatio.mat", decayShader, tex.ConcretePatio, new Color(0.80f, 0.78f, 0.73f), 0f, 0.24f, new Vector2(3f, 3f)),
                WindowGlass = CreateTransparentMat(MatArchDir + "/M_Arch_WindowGlass.mat", urpLit, tex.GlassDirty.Albedo, new Color(0.84f, 0.88f, 0.87f, 0.22f), 0.92f),
                WindowBlinds = CreateDecayMat(MatPropsDir + "/M_Prop_WindowBlinds.mat", decayShader, tex.PlasterOchre, new Color(0.80f, 0.78f, 0.73f), 0f, 0.54f),
                DesertRidge = CreateDecayMat(MatArchDir + "/M_Arch_DesertRidge.mat", decayShader, tex.DirtSonora, new Color(0.62f, 0.54f, 0.45f), 0f, 0.08f, new Vector2(18f, 10f)),
                SonoraSky = CreateSonoraSkyMat("Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat", skyShader),

                CeramicWhite = CreateDecayMat(MatPropsDir + "/M_Prop_CeramicWhite.mat", decayShader, tex.PlasterOchre, new Color(0.86f, 0.85f, 0.82f), 0f, 0.72f),
                MetalBrushed = CreateDecayMat(MatPropsDir + "/M_Prop_MetalBrushed.mat", decayShader, tex.MetalBrushed, new Color(0.80f, 0.82f, 0.80f), 0.75f, 0.56f),
                FabricSofa = CreateDecayMat(MatPropsDir + "/M_Prop_FabricSofa.mat", decayShader, tex.FabricDomestic, new Color(0.64f, 0.52f, 0.40f), 0f, 0.14f, Vector2.one * 3f),
                FabricSheet = CreateDecayMat(MatPropsDir + "/M_Prop_FabricSheet.mat", decayShader, tex.FabricDomestic, new Color(0.78f, 0.76f, 0.71f), 0f, 0.12f, Vector2.one * 2f),
                FabricCurtain = CreateDecayMat(MatPropsDir + "/M_Prop_FabricCurtain.mat", decayShader, tex.FabricDomestic, new Color(0.72f, 0.68f, 0.60f), 0f, 0.10f, Vector2.one * 2f),
                GlassWater = CreateTransparentMat(MatPropsDir + "/M_Prop_WaterGlass.mat", urpLit, null, new Color(0.75f, 0.86f, 0.88f, 0.40f), 0.94f),
                PillAmber = CreateDecayMat(MatPropsDir + "/M_Prop_PillAmber.mat", decayShader, tex.PlasterOchre, new Color(0.76f, 0.42f, 0.14f), 0f, 0.78f),
                PaperPrinted = CreateDecayMat(MatPropsDir + "/M_Prop_PaperPrinted.mat", decayShader, tex.PaperPrinted, Color.white, 0f, 0.16f),
                PrescriptionPaper = CreateDecayMat(MatPropsDir + "/M_Prop_PrescriptionPaper.mat", decayShader, tex.PaperPrinted, new Color(0.92f, 0.90f, 0.84f), 0f, 0.14f),
                CRTGlass = CreateDecayMat(MatPropsDir + "/M_Prop_CRTGlass.mat", decayShader, tex.MetalBrushed, new Color(0.14f, 0.16f, 0.15f), 0.10f, 0.86f),
                FoliageDesert = CreateDecayMat(MatPropsDir + "/M_Prop_AgaveDesert.mat", decayShader, tex.DirtSonora, new Color(0.32f, 0.42f, 0.28f), 0f, 0.24f),
                MesquiteBark = CreateDecayMat(MatPropsDir + "/M_Prop_MesquiteBark.mat", decayShader, tex.WoodWorn, new Color(0.38f, 0.30f, 0.22f), 0f, 0.18f, Vector2.one * 2f),
                EmissiveBulb = CreateEmissiveMat(MatPropsDir + "/M_Prop_EmissiveBulb.mat", decayShader, new Color(0.95f, 0.84f, 0.62f), new Color(1.0f, 0.80f, 0.48f) * 2.2f),
                EmissiveRedLED = CreateEmissiveMat(MatPropsDir + "/M_Prop_RedLED.mat", decayShader, new Color(0.75f, 0.08f, 0.08f), new Color(1.0f, 0.12f, 0.10f) * 3.0f),
                CamcorderBody = CreateDecayMat(MatPropsDir + "/M_Prop_CamcorderBody.mat", decayShader, tex.MetalBrushed, new Color(0.18f, 0.19f, 0.20f), 0.45f, 0.42f),
                CamcorderGrip = CreateDecayMat(MatPropsDir + "/M_Prop_CamcorderGrip.mat", decayShader, tex.FabricDomestic, new Color(0.12f, 0.12f, 0.13f), 0f, 0.22f),
                CamcorderLens = CreateDecayMat(MatPropsDir + "/M_Prop_CamcorderLens.mat", decayShader, tex.MetalBrushed, new Color(0.08f, 0.11f, 0.14f), 0.20f, 0.94f),

                ShirtOchre = CreateDecayMat(MatCharDir + "/M_Char_GustavoShirt.mat", decayShader, tex.FabricDomestic, new Color(0.64f, 0.48f, 0.28f), 0f, 0.15f),
                DenimJeans = CreateDecayMat(MatCharDir + "/M_Char_GustavoJeans.mat", decayShader, tex.FabricDomestic, new Color(0.24f, 0.30f, 0.40f), 0f, 0.18f),
                BandageWhite = CreateDecayMat(MatCharDir + "/M_Char_Bandage.mat", decayShader, tex.FabricDomestic, new Color(0.84f, 0.81f, 0.75f), 0f, 0.12f),
                SkinNatural = CreateDecayMat(MatCharDir + "/M_Char_Skin.mat", decayShader, tex.SkinNatural, Color.white, 0f, 0.26f),
                HairDark = CreateDecayMat(MatCharDir + "/M_Char_HairDark.mat", decayShader, tex.FabricDomestic, new Color(0.16f, 0.13f, 0.11f), 0f, 0.22f),
                MotherCardigan = CreateDecayMat(MatCharDir + "/M_Char_MotherCardigan.mat", decayShader, tex.FabricDomestic, new Color(0.42f, 0.37f, 0.34f), 0f, 0.14f),
                MotherBlouse = CreateDecayMat(MatCharDir + "/M_Char_MotherBlouse.mat", decayShader, tex.FabricDomestic, new Color(0.68f, 0.63f, 0.57f), 0f, 0.16f),
                MotherHairGray = CreateDecayMat(MatCharDir + "/M_Char_MotherHairGray.mat", decayShader, tex.FabricDomestic, new Color(0.48f, 0.46f, 0.44f), 0f, 0.26f),

                CarPaint = CreateDecayMat(MatPropsDir + "/M_Veh_SedanPaint.mat", decayShader, tex.MetalBrushed, new Color(0.46f, 0.42f, 0.36f), 0.35f, 0.62f),
                CarGlass = CreateTransparentMat(MatPropsDir + "/M_Veh_Glass.mat", urpLit, tex.GlassDirty.Albedo, new Color(0.14f, 0.18f, 0.19f, 0.58f), 0.90f),
                CarRubber = CreateDecayMat(MatPropsDir + "/M_Veh_Rubber.mat", decayShader, tex.DirtSonora, new Color(0.16f, 0.16f, 0.17f), 0f, 0.18f),
                CarChrome = CreateDecayMat(MatPropsDir + "/M_Veh_Chrome.mat", decayShader, tex.MetalBrushed, new Color(0.86f, 0.86f, 0.84f), 0.90f, 0.88f),

                UiGrungeTitle = CreateGrungeUiMat(MatUIDir + "/M_UI_GrungeTitle.mat", grungeUiShader, tex.GrungeMaskTex),
                SunShaftAdditive = CreateSunShaftMat(MatVfxDir + "/M_VFX_SunShaft.mat", sunShader, tex.SunRayTex),
                DustParticleAdditive = CreateDustParticleMat(MatVfxDir + "/M_VFX_DustMote.mat", tex.DustMoteTex),
                InteractableOutline = CreateOutlineMat("Assets/_Project/Resources/M_InteractableOutline.mat", outlineShader)
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        private static Shader LoadShader(string assetPath, string primaryName, string fallbackName)
        {
            Shader s = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
            if (s != null) return s;
            s = Shader.Find(primaryName);
            return s != null ? s : Shader.Find(fallbackName);
        }

        private static Material CreateDecayMat(string path, Shader shader, TextureFactory.PbrTextureSet set, Color tint, float metallic, float smooth, Vector2? tiling = null)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;

            mat.SetColor("_BaseColor", tint);
            mat.SetTexture("_BaseMap", set.Albedo);
            mat.SetTexture("_BumpMap", set.Normal);
            mat.SetTexture("_MaskMap", set.MaskMap);
            mat.SetTexture("_DecayMaskMap", set.DecayMask);
            mat.SetFloat("_UseMaskMap", 1f);
            mat.EnableKeyword("_MASKMAP");
            mat.SetFloat("_UseDecayMaskMap", 1f);
            mat.EnableKeyword("_DECAYMASKMAP");
            mat.SetFloat("_Metallic", metallic > 0.01f ? 1f : 0f);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_BumpScale", 0.9f);
            mat.SetFloat("_LocalDecayMix", 0f);
            mat.enableInstancing = true;
            if (tiling.HasValue) mat.SetTextureScale("_BaseMap", tiling.Value);

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateEmissiveMat(string path, Shader shader, Color baseCol, Color emission)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;

            mat.SetColor("_BaseColor", baseCol);
            mat.SetFloat("_UseMaskMap", 0f);
            mat.DisableKeyword("_MASKMAP");
            mat.SetFloat("_UseDecayMaskMap", 0f);
            mat.DisableKeyword("_DECAYMASKMAP");
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", 0.65f);
            mat.SetFloat("_UseEmission", 1f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateTransparentMat(string path, Shader urpLit, Texture2D baseMap, Color col, float smoothness)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(urpLit); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != urpLit) mat.shader = urpLit;

            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = 3000;
            if (baseMap != null) mat.SetTexture("_BaseMap", baseMap);
            mat.SetColor("_BaseColor", col);
            mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateGrungeUiMat(string path, Shader shader, Texture2D grungeTex)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;

            mat.SetTexture("_GrungeTex", grungeTex);
            mat.SetColor("_Color", new Color(0.86f, 0.82f, 0.76f, 1f));
            mat.SetFloat("_GrungeStrength", 0.52f);
            mat.SetFloat("_FadeEdges", 0.30f);
            mat.SetFloat("_GrungeTiling", 1.6f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateSunShaftMat(string path, Shader shader, Texture2D tex)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;

            mat.SetTexture("_MainTex", tex);
            mat.SetColor("_TintColor", new Color(0.98f, 0.86f, 0.64f, 0.15f));
            mat.SetFloat("_Softness", 1.85f);
            mat.SetFloat("_ScrollSpeed", 0.025f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateDustParticleMat(string path, Texture2D tex)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(s); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != s) mat.shader = s;

            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 2f);
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", new Color(1.0f, 0.90f, 0.72f, 0.35f));
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = 3005;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOutlineMat(string path, Shader shader)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;

            mat.SetColor("_Color", new Color(0.86f, 0.68f, 0.36f, 0.45f));
            mat.SetFloat("_Power", 2.5f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateSonoraSkyMat(string path, Shader shader)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;

            if (shader != null && shader.name == "MUUKIA/Env/SonoraSky")
            {
                mat.SetColor("_ZenithColor", new Color(0.11f, 0.15f, 0.22f, 1f));
                mat.SetColor("_MidSkyColor", new Color(0.28f, 0.32f, 0.36f, 1f));
                mat.SetColor("_HorizonColor", new Color(0.62f, 0.46f, 0.31f, 1f));
                mat.SetColor("_FogMatchColor", new Color(0.24f, 0.21f, 0.19f, 1f));
                mat.SetColor("_GroundColor", new Color(0.13f, 0.11f, 0.09f, 1f));
                mat.SetColor("_SunTint", new Color(1.00f, 0.78f, 0.48f, 1f));
                mat.SetVector("_SunDir", new Vector4(0.19f, 0.41f, 0.89f, 0f));
                mat.SetFloat("_SunGlowStrength", 0.90f);
                mat.SetColor("_CloudTint", new Color(0.78f, 0.65f, 0.50f, 1f));
                mat.SetFloat("_CloudCoverage", 0.38f);
                mat.SetFloat("_Exposure", 1.0f);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
#endif
