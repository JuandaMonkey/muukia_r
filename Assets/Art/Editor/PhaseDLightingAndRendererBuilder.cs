#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MUUKIA.Art.Editor
{
    /// <summary>
    /// Constructor Editor de Fase D:
    /// - Configura PC_Renderer.asset con DecalRendererFeature (DBuffer AlbedoNormalMAOS) y NightVisionRendererFeature
    /// - Crea M_NightVision_Camcorder.mat, VolumeProfiles URP y FlickerProfileSOs
    /// - Aplica iluminación calibrada, Probes, Volumes, Flicker y NightVision por eventos en CH01_Prologo_Casa.unity
    /// </summary>
    public static class PhaseDLightingAndRendererBuilder
    {
        private const string PCRendererPath = "Assets/Settings/PC_Renderer.asset";
        private const string CasaScenePath = "Assets/Scenes/Chapter1/Scenes/CH01_Prologo_Casa.unity";

        private const string FullscreenMatDir = "Assets/Art/Materials/Fullscreen";
        private const string VolumesDir = "Assets/Art/Lighting/Volumes";
        private const string FlickerProfilesDir = "Assets/Art/Lighting/LightProfiles";
        private const string LightingDir = "Assets/Art/Lighting";
        private const string DecaySODir = "Assets/Art/ScriptableObjects/Decay";
        private const string NightVisionShaderPath = "Assets/Art/Shaders/Fullscreen/MUUKIA_NightVision.shader";
        private const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";

        [MenuItem("MUUKIA/Art/Fase D: Configurar Renderer + Volumes + Iluminación CH01_Prologo_Casa")]
        public static void BuildPhaseDAndApplyToHouse()
        {
            EnsureDirectories();

            // 1. Material Fullscreen Night Vision
            Material nvMat = CreateOrUpdateNightVisionMaterial(FullscreenMatDir + "/M_NightVision_Camcorder.mat");

            // 2. Configurar PC_Renderer.asset (Decal DBuffer + NightVisionRendererFeature)
            ConfigurePCRenderer(nvMat);

            // 3. Perfiles Volume URP
            VolumeProfile vpHouseClean = CreateOrUpdateHouseCleanVolume(VolumesDir + "/VP_House_Clean.asset");
            CreateOrUpdateHouseCorruptVolume(VolumesDir + "/VP_House_Corrupt.asset");
            VolumeProfile vpCamViewfinder = CreateOrUpdateCameraViewfinderVolume(VolumesDir + "/VP_Camera_Viewfinder.asset");
            VolumeProfile vpNightVision = CreateOrUpdateNightVisionVolume(VolumesDir + "/VP_NightVision_IR.asset");

            // 4. Perfiles de Flicker (ScriptableObjects)
            FlickerProfileSO subtleFlicker = CreateOrUpdateFlickerProfile(
                FlickerProfilesDir + "/SO_Flicker_SubtleHouse.asset",
                cycleDuration: 6.0f,
                minMul: 0.55f,
                maxMul: 1.02f,
                decayWeight: 0.70f,
                curve: new AnimationCurve(
                    new Keyframe(0.00f, 1.00f),
                    new Keyframe(0.58f, 0.98f),
                    new Keyframe(0.60f, 0.42f),
                    new Keyframe(0.62f, 0.96f),
                    new Keyframe(0.85f, 0.99f),
                    new Keyframe(0.87f, 0.65f),
                    new Keyframe(0.89f, 1.00f),
                    new Keyframe(1.00f, 1.00f)));

            CreateOrUpdateFlickerProfile(
                FlickerProfilesDir + "/SO_Flicker_FaultyHallway.asset",
                cycleDuration: 3.4f,
                minMul: 0.06f,
                maxMul: 1.08f,
                decayWeight: 0.85f,
                curve: new AnimationCurve(
                    new Keyframe(0.00f, 1.00f),
                    new Keyframe(0.28f, 0.92f),
                    new Keyframe(0.30f, 0.08f),
                    new Keyframe(0.33f, 0.85f),
                    new Keyframe(0.35f, 0.12f),
                    new Keyframe(0.39f, 0.96f),
                    new Keyframe(0.74f, 0.98f),
                    new Keyframe(0.77f, 0.15f),
                    new Keyframe(0.81f, 0.94f),
                    new Keyframe(1.00f, 1.00f)));

            // 5. Aplicar iluminación y sistemas Fase D en CH01_Prologo_Casa.unity (NO en Showcase)
            ApplyLightingToPrologoCasa(vpHouseClean, vpCamViewfinder, vpNightVision, subtleFlicker);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MUUKIA Fase D] Renderer (DBuffer + NightVision), Volumes, Flicker Profiles e iluminación en CH01_Prologo_Casa.unity aplicados.");
        }

        private static void EnsureDirectories()
        {
            string[] dirs = { FullscreenMatDir, VolumesDir, FlickerProfilesDir };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        private static Material CreateOrUpdateNightVisionMaterial(string matPath)
        {
            Shader nvShader = AssetDatabase.LoadAssetAtPath<Shader>(NightVisionShaderPath);
            if (nvShader == null)
            {
                Debug.LogError($"[PhaseD] No se encontró el shader asset en {NightVisionShaderPath}.");
                return null;
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(nvShader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = nvShader;
            }

            mat.SetColor("_IRTint", new Color(0.392f, 0.851f, 0.482f, 1f)); // #64D97B
            mat.SetColor("_IRShadowColor", new Color(0.035f, 0.094f, 0.051f, 1f)); // #09180D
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
                Debug.LogError($"[PhaseD] No se encontró {PCRendererPath}");
                return;
            }

            // Verificar DecalRendererFeature (DBuffer)
            DecalRendererFeature decalFeature = FindOrCreateRendererFeature<DecalRendererFeature>(rendererData, "DecalRendererFeature");
            if (decalFeature != null)
            {
                SerializedObject dso = new SerializedObject(decalFeature);
                SerializedProperty settings = dso.FindProperty("m_Settings");
                if (settings != null)
                {
                    SerializedProperty tech = settings.FindPropertyRelative("technique");
                    if (tech != null) tech.intValue = 1; // DecalTechniqueOption.DBuffer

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

            // Verificar NightVisionRendererFeature (referencia directa a material + shader para evitar stripping)
            NightVisionRendererFeature nvFeature = FindOrCreateRendererFeature<NightVisionRendererFeature>(rendererData, "NightVisionRendererFeature");
            if (nvFeature != null)
            {
                nvFeature.NightVisionMaterial = nvMat;
                nvFeature.NightVisionShader = AssetDatabase.LoadAssetAtPath<Shader>(NightVisionShaderPath);
                EditorUtility.SetDirty(nvFeature);
            }

            rendererData.SetDirty();
            EditorUtility.SetDirty(rendererData);
        }

        private static T FindOrCreateRendererFeature<T>(UniversalRendererData rendererData, string featureName) where T : ScriptableRendererFeature
        {
            foreach (ScriptableRendererFeature existing in rendererData.rendererFeatures)
            {
                if (existing is T typed)
                {
                    return typed;
                }
            }

            T feature = ScriptableObject.CreateInstance<T>();
            feature.name = featureName;
            feature.hideFlags |= HideFlags.HideInHierarchy;

            AssetDatabase.AddObjectToAsset(feature, rendererData);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId);

            SerializedObject rso = new SerializedObject(rendererData);
            SerializedProperty featuresProp = rso.FindProperty("m_RendererFeatures");
            SerializedProperty mapProp = rso.FindProperty("m_RendererFeatureMap");

            featuresProp.arraySize++;
            featuresProp.GetArrayElementAtIndex(featuresProp.arraySize - 1).objectReferenceValue = feature;

            mapProp.arraySize++;
            mapProp.GetArrayElementAtIndex(mapProp.arraySize - 1).longValue = localId;

            rso.ApplyModifiedPropertiesWithoutUndo();
            return feature;
        }

        private static VolumeProfile CreateOrUpdateHouseCleanVolume(string path)
        {
            VolumeProfile profile = LoadOrCreateProfile(path);

            ColorAdjustments color = GetOrAdd<ColorAdjustments>(profile);
            color.postExposure.Override(0.05f);
            color.contrast.Override(12f);
            color.saturation.Override(-16f);

            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.35f);
            bloom.scatter.Override(0.65f);

            Vignette vig = GetOrAdd<Vignette>(profile);
            vig.intensity.Override(0.24f);
            vig.smoothness.Override(0.45f);

            FilmGrain grain = GetOrAdd<FilmGrain>(profile);
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.18f);
            grain.response.Override(0.75f);

            ChromaticAberration ca = GetOrAdd<ChromaticAberration>(profile);
            ca.intensity.Override(0.06f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static VolumeProfile CreateOrUpdateHouseCorruptVolume(string path)
        {
            VolumeProfile profile = LoadOrCreateProfile(path);

            ColorAdjustments color = GetOrAdd<ColorAdjustments>(profile);
            color.postExposure.Override(-0.35f);
            color.contrast.Override(24f);
            color.saturation.Override(-38f);
            color.colorFilter.Override(new Color(0.83f, 0.87f, 0.78f, 1f));

            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.threshold.Override(0.90f);
            bloom.intensity.Override(0.55f);
            bloom.scatter.Override(0.72f);

            Vignette vig = GetOrAdd<Vignette>(profile);
            vig.intensity.Override(0.38f);
            vig.smoothness.Override(0.42f);

            FilmGrain grain = GetOrAdd<FilmGrain>(profile);
            grain.type.Override(FilmGrainLookup.Large01);
            grain.intensity.Override(0.38f);
            grain.response.Override(0.85f);

            ChromaticAberration ca = GetOrAdd<ChromaticAberration>(profile);
            ca.intensity.Override(0.15f);

            LensDistortion ld = GetOrAdd<LensDistortion>(profile);
            ld.intensity.Override(-0.06f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static VolumeProfile CreateOrUpdateCameraViewfinderVolume(string path)
        {
            VolumeProfile profile = LoadOrCreateProfile(path);

            ColorAdjustments color = GetOrAdd<ColorAdjustments>(profile);
            color.contrast.Override(16f);
            color.saturation.Override(-24f);

            Vignette vig = GetOrAdd<Vignette>(profile);
            vig.intensity.Override(0.40f);
            vig.smoothness.Override(0.38f);

            FilmGrain grain = GetOrAdd<FilmGrain>(profile);
            grain.type.Override(FilmGrainLookup.Large02);
            grain.intensity.Override(0.42f);
            grain.response.Override(0.85f);

            ChromaticAberration ca = GetOrAdd<ChromaticAberration>(profile);
            ca.intensity.Override(0.28f);

            LensDistortion ld = GetOrAdd<LensDistortion>(profile);
            ld.intensity.Override(-0.22f);
            ld.scale.Override(0.96f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static VolumeProfile CreateOrUpdateNightVisionVolume(string path)
        {
            VolumeProfile profile = LoadOrCreateProfile(path);

            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.threshold.Override(0.72f);
            bloom.intensity.Override(0.85f);
            bloom.scatter.Override(0.74f);
            bloom.tint.Override(new Color(0.50f, 1.0f, 0.58f, 1f));

            Vignette vig = GetOrAdd<Vignette>(profile);
            vig.intensity.Override(0.46f);
            vig.smoothness.Override(0.34f);

            FilmGrain grain = GetOrAdd<FilmGrain>(profile);
            grain.type.Override(FilmGrainLookup.Large01);
            grain.intensity.Override(0.55f);
            grain.response.Override(0.90f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static VolumeProfile LoadOrCreateProfile(string path)
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            return profile;
        }

        private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (!profile.TryGet(out T comp))
            {
                comp = profile.Add<T>(true);
            }
            comp.active = true;
            return comp;
        }

        private static FlickerProfileSO CreateOrUpdateFlickerProfile(
            string path, float cycleDuration, float minMul, float maxMul, float decayWeight, AnimationCurve curve)
        {
            FlickerProfileSO so = AssetDatabase.LoadAssetAtPath<FlickerProfileSO>(path);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<FlickerProfileSO>();
                AssetDatabase.CreateAsset(so, path);
            }

            SerializedObject serialized = new SerializedObject(so);
            serialized.FindProperty("flickerCurve").animationCurveValue = curve;
            serialized.FindProperty("cycleDuration").floatValue = cycleDuration;
            serialized.FindProperty("minIntensityMultiplier").floatValue = minMul;
            serialized.FindProperty("maxIntensityMultiplier").floatValue = maxMul;
            serialized.FindProperty("decayInstabilityWeight").floatValue = decayWeight;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(so);
            return so;
        }

        private static void ApplyLightingToPrologoCasa(
            VolumeProfile vpHouseClean,
            VolumeProfile vpCamViewfinder,
            VolumeProfile vpNightVision,
            FlickerProfileSO subtleFlicker)
        {
            if (!File.Exists(CasaScenePath))
            {
                Debug.LogWarning($"[PhaseD] No existe {CasaScenePath}; omitiendo aplicación en escena.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(CasaScenePath, OpenSceneMode.Single);

            // 1. Ambiente bajo realista con contraste de luz motivada
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.24f, 0.22f, 0.19f);
            RenderSettings.ambientEquatorColor = new Color(0.14f, 0.12f, 0.10f);
            RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.04f);
            RenderSettings.ambientIntensity = 0.65f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.20f, 0.18f, 0.15f);
            RenderSettings.fogDensity = 0.012f;

            // 2. Calibrar Morning_SunLight como luz cálida rasante por ventanas (no luz plana)
            GameObject sunGO = GameObject.Find("Morning_SunLight");
            if (sunGO != null && sunGO.TryGetComponent(out Light sunLight))
            {
                sunLight.color = new Color(1.0f, 0.88f, 0.68f);
                sunLight.intensity = 1.15f;
                sunLight.shadows = LightShadows.Soft;
                sunGO.transform.rotation = Quaternion.Euler(26f, -48f, 0f);
            }

            // 3. Calibrar luces puntuales interiores + Flicker sutil en pasillo
            ConfigureHouseLight("Light_Sala", new Color(1.0f, 0.87f, 0.66f), 1.45f, 8.5f, LightShadows.Soft);
            ConfigureHouseLight("Light_Comedor", new Color(1.0f, 0.89f, 0.70f), 1.65f, 9.0f, LightShadows.Soft);
            ConfigureHouseLight("Light_Cocina", new Color(0.95f, 0.92f, 0.84f), 1.10f, 7.5f, LightShadows.None);
            GameObject hallLightGO = ConfigureHouseLight("Light_Pasillo", new Color(0.94f, 0.86f, 0.68f), 0.75f, 6.5f, LightShadows.None);
            if (hallLightGO != null)
            {
                FlickeringLightController flc = hallLightGO.GetComponent<FlickeringLightController>();
                if (flc == null) flc = hallLightGO.AddComponent<FlickeringLightController>();
                SerializedObject fso = new SerializedObject(flc);
                fso.FindProperty("flickerProfile").objectReferenceValue = subtleFlicker;
                fso.ApplyModifiedPropertiesWithoutUndo();
            }

            // 4. Reflection Probe + Light Probe Group
            GameObject lightingRoot = GameObject.Find("PhaseD_LightingAndPostProcess");
            if (lightingRoot == null) lightingRoot = new GameObject("PhaseD_LightingAndPostProcess");

            EnsureReflectionProbe(lightingRoot.transform);
            EnsureLightProbeGroup(lightingRoot.transform);

            // 5. Volumes URP (Global Base + Viewfinder + Night Vision)
            Volume globalVol = EnsureVolume(lightingRoot.transform, "Volume_HouseBase", vpHouseClean, priority: 1f, weight: 1f);
            Volume camVol = EnsureVolume(lightingRoot.transform, "Volume_CameraViewfinder", vpCamViewfinder, priority: 10f, weight: 0f);
            Volume nvVol = EnsureVolume(lightingRoot.transform, "Volume_NightVisionIR", vpNightVision, priority: 20f, weight: 0f);

            // 6. NightVisionCameraController + Luz IR en cámara principal
            Camera mainCam = Camera.main;
            Light irSpot = null;
            if (mainCam != null)
            {
                Transform irTf = mainCam.transform.Find("Camcorder_IR_SpotLight");
                GameObject irGO = irTf != null ? irTf.gameObject : new GameObject("Camcorder_IR_SpotLight");
                irGO.transform.SetParent(mainCam.transform, false);
                irGO.transform.localPosition = new Vector3(0.06f, -0.02f, 0.15f);
                irGO.transform.localRotation = Quaternion.identity;
                irSpot = irGO.GetComponent<Light>();
                if (irSpot == null) irSpot = irGO.AddComponent<Light>();
                irSpot.type = LightType.Spot;
                irSpot.range = 14f;
                irSpot.spotAngle = 68f;
                irSpot.innerSpotAngle = 36f;
                irSpot.intensity = 4.5f;
                irSpot.color = new Color(0.75f, 1.0f, 0.80f);
                irSpot.shadows = LightShadows.None;
                irSpot.enabled = false;
            }

            NightVisionCameraController nvCtrl = lightingRoot.GetComponent<NightVisionCameraController>();
            if (nvCtrl == null) nvCtrl = lightingRoot.AddComponent<NightVisionCameraController>();
            SerializedObject nso = new SerializedObject(nvCtrl);
            nso.FindProperty("cameraViewfinderVolume").objectReferenceValue = camVol;
            nso.FindProperty("nightVisionVolume").objectReferenceValue = nvVol;
            nso.FindProperty("irSpotLight").objectReferenceValue = irSpot;
            nso.ApplyModifiedPropertiesWithoutUndo();

            // 7. GlobalDecayController + UneaseManager (techo 0.08 para Escena 1)
            DecayProfileSO cleanProfile = AssetDatabase.LoadAssetAtPath<DecayProfileSO>(DecaySODir + "/SO_Decay_HouseClean.asset");
            GlobalDecayController gdc = lightingRoot.GetComponent<GlobalDecayController>();
            if (gdc == null) gdc = lightingRoot.AddComponent<GlobalDecayController>();
            if (cleanProfile != null)
            {
                SerializedObject gso = new SerializedObject(gdc);
                gso.FindProperty("activeProfile").objectReferenceValue = cleanProfile;
                gso.ApplyModifiedPropertiesWithoutUndo();
            }

            UneaseManager um = lightingRoot.GetComponent<UneaseManager>();
            if (um == null) um = lightingRoot.AddComponent<UneaseManager>();
            um.SetStageMappings(new[]
            {
                new StageDecayMapping
                {
                    stageIndex = 0,
                    stageName = "Scene1_House_Hermosillo",
                    decayProfile = cleanProfile,
                    snapImmediately = true,
                    maxAllowedDecayInStage = 0.08f
                }
            });

            // 8. Vincular InputSystem_Actions.inputactions a VideoCameraRig
            InputActionAsset inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            if (inputAsset != null)
            {
                System.Type rigType = System.Type.GetType("MUUKIA.VideoCameraRig, Assembly-CSharp");
                if (rigType != null)
                {
                    Object rig = Object.FindAnyObjectByType(rigType, FindObjectsInactive.Include);
                    if (rig != null)
                    {
                        SerializedObject rigSO = new SerializedObject(rig);
                        SerializedProperty prop = rigSO.FindProperty("inputActionsAsset");
                        if (prop != null)
                        {
                            prop.objectReferenceValue = inputAsset;
                            rigSO.ApplyModifiedPropertiesWithoutUndo();
                        }
                    }
                }
            }

            // 9. Preparar Bake: LightmapParameters + LightingSettings interiores
            ConfigureBakeSettingsForScene();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, CasaScenePath);
        }

        private static void ConfigureBakeSettingsForScene()
        {
            string giParamsPath = LightingDir + "/LP_House_Interior.giparams";
            LightmapParameters lp = AssetDatabase.LoadAssetAtPath<LightmapParameters>(giParamsPath);
            if (lp == null)
            {
                lp = new LightmapParameters();
                AssetDatabase.CreateAsset(lp, giParamsPath);
            }
            SerializedObject lpso = new SerializedObject(lp);
            SetFloatIfFound(lpso, "resolution", 1.0f);
            SetFloatIfFound(lpso, "pushoff", 0.0001f);
            SetFloatIfFound(lpso, "backFaceTolerance", 0.7f);
            SetIntIfFound(lpso, "AOQuality", 128);
            SetIntIfFound(lpso, "AOAntiAliasingSamples", 16);
            lpso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(lp);

            string lsPath = LightingDir + "/LS_House_Interior.lighting";
            LightingSettings ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(lsPath);
            if (ls == null)
            {
                ls = new LightingSettings();
                AssetDatabase.CreateAsset(ls, lsPath);
            }
            ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
            ls.mixedBakeMode = MixedLightingMode.Shadowmask;
            ls.lightmapResolution = 24f;
            ls.lightmapPadding = 4;
            ls.lightmapMaxSize = 1024;
            ls.ao = true;
            ls.aoMaxDistance = 1.2f;
            SerializedObject lsSO = new SerializedObject(ls);
            SerializedProperty lpProp = lsSO.FindProperty("m_LightmapParameters");
            if (lpProp != null)
            {
                lpProp.objectReferenceValue = lp;
                lsSO.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(ls);

            Lightmapping.lightingSettings = ls;
        }

        private static void SetFloatIfFound(SerializedObject so, string propName, float val)
        {
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) p.floatValue = val;
        }

        private static void SetIntIfFound(SerializedObject so, string propName, int val)
        {
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) p.intValue = val;
        }

        private static GameObject ConfigureHouseLight(string name, Color color, float intensity, float range, LightShadows shadows)
        {
            GameObject go = GameObject.Find(name);
            if (go != null && go.TryGetComponent(out Light light))
            {
                light.color = color;
                light.intensity = intensity;
                light.range = range;
                light.shadows = shadows;
                light.lightmapBakeType = LightmapBakeType.Mixed;
            }
            return go;
        }

        private static void EnsureReflectionProbe(Transform parent)
        {
            Transform existing = parent.Find("ReflectionProbe_HouseInterior");
            GameObject go = existing != null ? existing.gameObject : new GameObject("ReflectionProbe_HouseInterior");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 1.6f, 0.5f);

            ReflectionProbe probe = go.GetComponent<ReflectionProbe>();
            if (probe == null) probe = go.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Baked;
            probe.boxProjection = true;
            probe.size = new Vector3(10.5f, 3.3f, 12.5f);
            probe.intensity = 0.65f;
            probe.resolution = 256;
        }

        private static void EnsureLightProbeGroup(Transform parent)
        {
            Transform existing = parent.Find("LightProbeGroup_House");
            GameObject go = existing != null ? existing.gameObject : new GameObject("LightProbeGroup_House");
            go.transform.SetParent(parent, false);
            go.transform.position = Vector3.zero;

            LightProbeGroup lpg = go.GetComponent<LightProbeGroup>();
            if (lpg == null) lpg = go.AddComponent<LightProbeGroup>();

            var positions = new System.Collections.Generic.List<Vector3>();
            for (float x = -4f; x <= 4f; x += 2f)
            {
                for (float z = -4.5f; z <= 5.5f; z += 2.5f)
                {
                    positions.Add(new Vector3(x, 0.4f, z));
                    positions.Add(new Vector3(x, 2.2f, z));
                }
            }
            lpg.probePositions = positions.ToArray();
        }

        private static Volume EnsureVolume(Transform parent, string name, VolumeProfile profile, float priority, float weight)
        {
            Transform existing = parent.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name);
            go.transform.SetParent(parent, false);

            Volume vol = go.GetComponent<Volume>();
            if (vol == null) vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
            vol.priority = priority;
            vol.weight = weight;
            return vol;
        }
    }
}
#endif
