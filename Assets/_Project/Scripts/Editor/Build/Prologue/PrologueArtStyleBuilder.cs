#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Builder de la Sub-fase 5A (Extracción de estilo de MainMenu):
    /// genera textura y material de polvo cuadrado pixelado, prefabs VFX compartidos,
    /// los 4 VolumeProfile URP del Prólogo persistiendo sub-assets y MUUKIA_StyleProfile.asset.
    /// No añade MenuItem secundarios para mantener un único menú en MUUKIA → Build.
    /// </summary>
    public static class PrologueArtStyleBuilder
    {
        public const string StyleProfilePath = "Assets/_Project/Settings/Art/MUUKIA_StyleProfile.asset";
        public const string VolumeDir = "Assets/_Project/Settings/Rendering/Prologue";
        public const string SharedVfxDir = "Assets/_Project/Prefabs/VFX/Shared";
        public const string SquareDustTexPath = "Assets/_Project/Art/Textures/VFX/TEX_VFX_DustMote_Square.png";
        public const string SquareDustMatPath = "Assets/_Project/Art/Materials/VFX/M_VFX_DustMote_Square.mat";

        public static MUUKIA_StyleProfile BuildSharedStyleAssets(
            TextureFactory.TextureLibrary tex,
            MaterialFactory.MaterialLibrary mats,
            MeshFactory.MeshLibrary meshes,
            PrefabFactory_Props.PropsPrefabLibrary props)
        {
            BuildReflect.EnsureDir(Path.GetDirectoryName(StyleProfilePath).Replace('\\', '/'));
            BuildReflect.EnsureDir(VolumeDir);
            BuildReflect.EnsureDir(SharedVfxDir);
            BuildReflect.EnsureDir(Path.GetDirectoryName(SquareDustTexPath).Replace('\\', '/'));
            BuildReflect.EnsureDir(Path.GetDirectoryName(SquareDustMatPath).Replace('\\', '/'));

            Texture2D squareDustTex = BuildSquareDustTexture();
            Material squareDustMat = BuildSquareDustMaterial(squareDustTex);
            GameObject sharedShaft = BuildSharedSunShaftPrefab(meshes, mats);
            GameObject sharedDustPixel = BuildSharedPixelDustPrefab(squareDustMat);

            VolumeProfile dayInterior = BuildPrologueVolume(
                VolumeDir + "/VP_PR_DayInterior.asset",
                postExp: 0.06f, contrast: 14f, saturation: -14f,
                colorFilter: new Color(1.00f, 0.96f, 0.90f),
                lift: new Vector4(-0.02f, -0.015f, 0.01f, -0.02f),
                vignette: 0.34f, grainType: FilmGrainLookup.Thin1, grain: 0.26f,
                bloomThresh: 1.05f, bloomInt: 0.24f,
                dofActive: false, dofRadius: 0f, chromatic: 0.02f, motionBlur: 0.15f);

            VolumeProfile highwayDay = BuildPrologueVolume(
                VolumeDir + "/VP_PR_HighwayDay.asset",
                postExp: 0.08f, contrast: 16f, saturation: -12f,
                colorFilter: new Color(1.00f, 0.95f, 0.87f),
                lift: new Vector4(-0.02f, -0.015f, 0.008f, -0.015f),
                vignette: 0.35f, grainType: FilmGrainLookup.Thin1, grain: 0.24f,
                bloomThresh: 1.05f, bloomInt: 0.26f,
                dofActive: false, dofRadius: 0f, chromatic: 0.03f, motionBlur: 0.18f);

            VolumeProfile wreckDust = BuildPrologueVolume(
                VolumeDir + "/VP_PR_WreckDust.asset",
                postExp: -0.04f, contrast: 18f, saturation: -24f,
                colorFilter: new Color(1.00f, 0.91f, 0.82f),
                lift: new Vector4(-0.025f, -0.02f, 0.005f, -0.025f),
                vignette: 0.38f, grainType: FilmGrainLookup.Medium1, grain: 0.30f,
                bloomThresh: 1.02f, bloomInt: 0.30f,
                dofActive: false, dofRadius: 0f, chromatic: 0.04f, motionBlur: 0.16f);

            VolumeProfile supernatural = BuildPrologueVolume(
                VolumeDir + "/VP_PR_SupernaturalEvent.asset",
                postExp: -0.18f, contrast: 24f, saturation: -58f,
                colorFilter: new Color(0.94f, 0.84f, 0.82f),
                lift: new Vector4(-0.035f, -0.03f, -0.005f, -0.04f),
                vignette: 0.58f, grainType: FilmGrainLookup.Medium1, grain: 0.42f,
                bloomThresh: 0.95f, bloomInt: 0.38f,
                dofActive: true, dofRadius: 1.60f, chromatic: 0.48f, motionBlur: 0.22f);

            MUUKIA_StyleProfile profile = LoadOrCreateProfile();
            profile.SetTypographyAndUi(
                UIBuilderUtil.LoadTitleFont(),
                UIBuilderUtil.LoadBodyFont(),
                tex != null ? tex.RoundedFrameSprite : null,
                mats != null ? mats.UiGrungeTitle : null,
                mats != null ? mats.InteractableOutline : null);

            VolumeProfile mainMenuVol = AssetDatabase.LoadAssetAtPath<VolumeProfile>(LightingSetup.VolumeDir + "/VP_MainMenu.asset");
            profile.SetLightingAndVolumes(
                mats != null ? mats.SonoraSky : null,
                LightingSetup.LightingSettingsPath,
                mainMenuVol, dayInterior, highwayDay, wreckDust, supernatural);

            profile.SetSharedVfx(
                sharedShaft,
                props != null ? props.DustMotes : null,
                sharedDustPixel,
                mats != null ? mats.SunShaftAdditive : null,
                mats != null ? mats.DustParticleAdditive : null,
                squareDustMat);

            if (mats != null)
            {
                profile.SetBaseMaterials(
                    mats.PlasterOchre, mats.ConcreteBlock, mats.TileFloor,
                    mats.WoodDoor, mats.WoodDark, mats.MetalRustCorrugated,
                    mats.PatioDirt, mats.ConcretePatio, mats.WindowGlass,
                    mats.WindowBlinds, mats.FoliageDesert, mats.MesquiteBark,
                    mats.DesertRidge, mats.EmissiveBulb, mats.EmissiveRedLED);
            }

            PrologueMaterialLibrarySO prMats = PrologueMaterialLibraryBuilder.BuildAll();
            profile.SetPrologueMaterialLibrary(prMats);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        public static void SyncMainMenuVolumeOnProfile()
        {
            MUUKIA_StyleProfile profile = AssetDatabase.LoadAssetAtPath<MUUKIA_StyleProfile>(StyleProfilePath);
            if (profile == null) return;
            VolumeProfile menuVol = AssetDatabase.LoadAssetAtPath<VolumeProfile>(LightingSetup.VolumeDir + "/VP_MainMenu.asset");
            if (menuVol == null || profile.MainMenuVolume == menuVol) return;

            profile.SetLightingAndVolumes(
                profile.SonoraSkyMaterial,
                profile.SharedLightingSettingsPath,
                menuVol,
                profile.PrologueDayInteriorVolume,
                profile.PrologueHighwayVolume,
                profile.PrologueWreckVolume,
                profile.SupernaturalEventVolume);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
        }

        public static void Build5ASharedAssetsBatch()
        {
            var tex = TextureFactory.BuildAllTextures();
            var mats = MaterialFactory.BuildAllMaterials(tex);
            var meshes = MeshFactory.BuildAllMeshes();
            var audio = AudioFactory.BuildAllAudio();
            var props = PrefabFactory_Props.BuildAllPropsPrefabs(meshes, mats, audio);
            BuildSharedStyleAssets(tex, mats, meshes, props);
            AssetDatabase.Refresh();
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        private static MUUKIA_StyleProfile LoadOrCreateProfile()
        {
            MUUKIA_StyleProfile profile = AssetDatabase.LoadAssetAtPath<MUUKIA_StyleProfile>(StyleProfilePath);
            if (profile != null) return profile;

            profile = ScriptableObject.CreateInstance<MUUKIA_StyleProfile>();
            AssetDatabase.CreateAsset(profile, StyleProfilePath);
            return profile;
        }

        private static Texture2D BuildSquareDustTexture()
        {
            const int size = 16;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool border = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                    bool innerCore = x >= 3 && x <= size - 4 && y >= 3 && y <= size - 4;
                    float alpha = border ? 0.18f : (innerCore ? 1.0f : 0.65f);
                    pixels[y * size + x] = new Color(1.0f, 0.96f, 0.86f, alpha);
                }
            }

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.SetPixels32(pixels);
            tex.Apply(false);
            byte[] generatedPng = tex.EncodeToPNG();
            bool needsWrite = !File.Exists(SquareDustTexPath);
            if (!needsWrite)
            {
                byte[] existingPng = File.ReadAllBytes(SquareDustTexPath);
                needsWrite = existingPng.Length != generatedPng.Length;
                if (!needsWrite)
                {
                    for (int i = 0; i < generatedPng.Length; i++)
                    {
                        if (existingPng[i] == generatedPng[i]) continue;
                        needsWrite = true;
                        break;
                    }
                }
            }
            if (needsWrite) File.WriteAllBytes(SquareDustTexPath, generatedPng);
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(SquareDustTexPath, ImportAssetOptions.ForceUpdate);

            if (AssetImporter.GetAtPath(SquareDustTexPath) is TextureImporter imp)
            {
                bool dirty = false;
                if (imp.textureType != TextureImporterType.Default) { imp.textureType = TextureImporterType.Default; dirty = true; }
                if (!imp.sRGBTexture) { imp.sRGBTexture = true; dirty = true; }
                if (imp.wrapMode != TextureWrapMode.Clamp) { imp.wrapMode = TextureWrapMode.Clamp; dirty = true; }
                if (imp.filterMode != FilterMode.Point) { imp.filterMode = FilterMode.Point; dirty = true; }
                if (imp.mipmapEnabled) { imp.mipmapEnabled = false; dirty = true; }
                if (dirty) imp.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(SquareDustTexPath);
        }

        private static Material BuildSquareDustMaterial(Texture2D dustTex)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(SquareDustMatPath);
            if (mat == null)
            {
                mat = new Material(s);
                AssetDatabase.CreateAsset(mat, SquareDustMatPath);
            }
            else if (mat.shader != s)
            {
                mat.shader = s;
            }

            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 2f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.One);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetTexture("_BaseMap", dustTex);
            mat.SetColor("_BaseColor", new Color(1.0f, 0.90f, 0.72f, 0.38f));
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = 3005;
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject BuildSharedSunShaftPrefab(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            string path = SharedVfxDir + "/PF_VFX_Shared_SunShaft.prefab";
            var root = new GameObject("PF_VFX_Shared_SunShaft");
            var beam = new GameObject("Beam");
            beam.transform.SetParent(root.transform, false);
            beam.AddComponent<MeshFilter>().sharedMesh = meshes != null ? meshes.SunShaftCone : null;
            var r = beam.AddComponent<MeshRenderer>();
            r.sharedMaterial = mats != null ? mats.SunShaftAdditive : null;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildSharedPixelDustPrefab(Material dustMat)
        {
            string path = SharedVfxDir + "/PF_VFX_Shared_DustMotes_Pixel.prefab";
            var root = new GameObject("PF_VFX_Shared_DustMotes_Pixel");
            var ps = root.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 8f;
            main.startSpeed = 0.04f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.018f, 0.032f);
            main.maxParticles = 60;
            main.startColor = new Color(1f, 0.92f, 0.76f, 0.34f);

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2.2f, 1.8f, 2.2f);

            var r = root.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = dustMat;
            return BuildReflect.SavePrefab(root, path);
        }

        private static VolumeProfile BuildPrologueVolume(
            string path, float postExp, float contrast, float saturation,
            Color colorFilter, Vector4 lift, float vignette,
            FilmGrainLookup grainType, float grain,
            float bloomThresh, float bloomInt,
            bool dofActive, float dofRadius, float chromatic, float motionBlur)
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile != null && profile.components.Exists(c => c == null))
            {
                AssetDatabase.DeleteAsset(path);
                profile = null;
            }
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            T EnsureComp<T>(bool active) where T : VolumeComponent
            {
                if (!profile.TryGet(out T comp) || comp == null) comp = profile.Add<T>(active);
                comp.active = active;
                if (!AssetDatabase.Contains(comp)) AssetDatabase.AddObjectToAsset(comp, profile);
                return comp;
            }

            var tm = EnsureComp<Tonemapping>(true);
            tm.mode.Override(TonemappingMode.ACES);

            var ca = EnsureComp<ColorAdjustments>(true);
            ca.postExposure.Override(postExp);
            ca.contrast.Override(contrast);
            ca.saturation.Override(saturation);
            ca.colorFilter.Override(colorFilter);

            var lgg = EnsureComp<LiftGammaGain>(true);
            lgg.lift.Override(lift);

            var bloom = EnsureComp<Bloom>(true);
            bloom.threshold.Override(bloomThresh);
            bloom.intensity.Override(bloomInt);

            var vig = EnsureComp<Vignette>(true);
            vig.intensity.Override(vignette);
            vig.smoothness.Override(0.55f);

            var fg = EnsureComp<FilmGrain>(true);
            fg.type.Override(grainType);
            fg.intensity.Override(grain);

            var dof = EnsureComp<DepthOfField>(dofActive);
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(0.4f);
            dof.gaussianEnd.Override(6.0f);
            dof.gaussianMaxRadius.Override(dofRadius);

            var caAb = EnsureComp<ChromaticAberration>(true);
            caAb.intensity.Override(chromatic);

            var mb = EnsureComp<MotionBlur>(true);
            mb.intensity.Override(motionBlur);

            EditorUtility.SetDirty(profile);
            return profile;
        }
    }
}
#endif
