#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Configura iluminación cinematográfica realista (Sonora mañana Outlast 2 vibe),
    /// presupuesto estricto de sombras (<= 4 luces con sombra activa), probes, Volumen URP y LightingSettings.
    /// </summary>
    public static class LightingSetup
    {
        public const string LightingSettingsPath = "Assets/_Project/Settings/MUUKIA_Casa_LightingSettings.asset";
        public const string VolumeDir = "Assets/_Project/Settings/Lighting";

        public static void ApplyMenuLighting(
            Light sunLight,
            Light hallwayBulbLight,
            Renderer bulbRenderer,
            ScriptableObject flickerProfile,
            AudioClip buzzClip)
        {
            Material skyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat");
            if (skyMat != null) RenderSettings.skybox = skyMat;
            if (sunLight != null) RenderSettings.sun = sunLight;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.038f, 0.042f, 0.048f);
            RenderSettings.ambientEquatorColor = new Color(0.028f, 0.024f, 0.020f);
            RenderSettings.ambientGroundColor = new Color(0.016f, 0.013f, 0.011f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.24f, 0.21f, 0.19f);
            RenderSettings.fogDensity = 0.016f;

            if (sunLight != null)
            {
                sunLight.type = LightType.Directional;
                sunLight.color = new Color(1.00f, 0.76f, 0.50f);
                sunLight.intensity = 2.4f;
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = 0.92f;
                sunLight.shadowBias = 0.02f;
                sunLight.shadowNormalBias = 0.25f;
            }

            if (hallwayBulbLight != null)
            {
                hallwayBulbLight.type = LightType.Point;
                hallwayBulbLight.color = new Color(1.0f, 0.78f, 0.46f);
                hallwayBulbLight.range = 4.8f;
                hallwayBulbLight.intensity = 0.42f;
                hallwayBulbLight.shadows = LightShadows.None;

                var flicker = BuildReflect.AddComp(hallwayBulbLight.gameObject, "MUUKIA.FlickeringLightController");
                BuildReflect.SetObj(flicker, "targetLight", hallwayBulbLight);
                if (IsMaterialPropertyBlockCompatible(bulbRenderer)) BuildReflect.SetObj(flicker, "emissiveBulbRenderer", bulbRenderer);
                BuildReflect.SetObj(flicker, "flickerProfile", flickerProfile);

                var src = hallwayBulbLight.gameObject.AddComponent<AudioSource>();
                src.clip = buzzClip; src.loop = true; src.playOnAwake = true; src.spatialBlend = 1f; src.volume = 0.08f; src.maxDistance = 5f;
                BuildReflect.SetObj(flicker, "buzzAudioSource", src);
            }

            CreateVolume(
                VolumeDir + "/VP_MainMenu.asset",
                name: "Volume_MainMenu",
                useDof: true,
                dofFocusDist: 3.1f,
                grainIntensity: 0.36f,
                vignetteIntensity: 0.44f,
                bloomIntensity: 0.28f);

            var rpGo = new GameObject("ReflectionProbe_Menu");
            rpGo.transform.position = new Vector3(2.5f, 1.4f, 2.0f);
            var rp = rpGo.AddComponent<ReflectionProbe>();
            rp.mode = ReflectionProbeMode.Realtime;
            rp.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            rp.boxProjection = true;
            rp.size = new Vector3(5.2f, 2.8f, 4.2f);
            rp.intensity = 0.65f;

            ApplyLightingSettings();
        }

        public static void ApplyHouseLighting(
            Light sunLight,
            Light[] fillLights,
            Light hallwayBulb,
            Renderer hallwayBulbRenderer,
            ScriptableObject flickerProfile,
            AudioClip buzzClip)
        {
            Material skyMat = CreateDaylightSkyMat();
            if (skyMat != null) RenderSettings.skybox = skyMat;
            if (sunLight != null) RenderSettings.sun = sunLight;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.54f, 0.50f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.39f, 0.35f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.25f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.54f, 0.47f, 0.39f);
            RenderSettings.fogDensity = 0.0038f;

            bool hasGpu = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (sunLight != null)
            {
                sunLight.type = LightType.Directional;
                sunLight.color = new Color(1.00f, 0.89f, 0.72f);
                sunLight.intensity = 3.25f;
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = 0.74f;
                sunLight.shadowBias = 0.025f;
                sunLight.shadowNormalBias = 0.35f;
                sunLight.lightmapBakeType = LightmapBakeType.Realtime;
            }

            if (fillLights != null)
            {
                for (int i = 0; i < fillLights.Length; i++)
                {
                    if (fillLights[i] == null) continue;
                    fillLights[i].shadows = LightShadows.None;
                    fillLights[i].lightmapBakeType = LightmapBakeType.Realtime;
                }
            }

            if (hallwayBulb != null)
            {
                hallwayBulb.shadows = LightShadows.None;
                var flicker = BuildReflect.AddComp(hallwayBulb.gameObject, "MUUKIA.FlickeringLightController");
                BuildReflect.SetObj(flicker, "targetLight", hallwayBulb);
                if (IsMaterialPropertyBlockCompatible(hallwayBulbRenderer)) BuildReflect.SetObj(flicker, "emissiveBulbRenderer", hallwayBulbRenderer);
                BuildReflect.SetObj(flicker, "flickerProfile", flickerProfile);

                var src = hallwayBulb.gameObject.AddComponent<AudioSource>();
                src.clip = buzzClip; src.loop = true; src.playOnAwake = true; src.spatialBlend = 1f; src.volume = 0.12f; src.maxDistance = 7f;
                var ch = BuildReflect.AddComp(hallwayBulb.gameObject, "MUUKIA.AudioChannel");
                BuildReflect.SetEnum(ch, "channel", 2);
                BuildReflect.SetObj(flicker, "buzzAudioSource", src);
            }

            CreateVolume(
                VolumeDir + "/VP_CH01_Casa.asset",
                name: "Volume_CH01_Casa",
                useDof: false,
                dofFocusDist: 6.0f,
                grainIntensity: 0.26f,
                vignetteIntensity: 0.34f,
                bloomIntensity: 0.22f,
                postExposure: 0.22f);

            BuildRoomReflectionProbe("RP_Sala", new Vector3(2.25f, 1.35f, 2.1f), new Vector3(4.5f, 2.7f, 4.2f));
            BuildRoomReflectionProbe("RP_Comedor", new Vector3(6.0f, 1.35f, 2.1f), new Vector3(3.0f, 2.7f, 4.2f));
            BuildRoomReflectionProbe("RP_Cocina", new Vector3(9.25f, 1.35f, 2.1f), new Vector3(3.5f, 2.7f, 4.2f));
            BuildRoomReflectionProbe("RP_Pasillo", new Vector3(5.5f, 1.35f, 4.8f), new Vector3(11.0f, 2.7f, 1.2f));
            BuildRoomReflectionProbe("RP_RecamaraGustavo", new Vector3(1.9f, 1.35f, 7.0f), new Vector3(3.8f, 2.7f, 3.2f));
            BuildRoomReflectionProbe("RP_RecamaraMama", new Vector3(7.8f, 1.35f, 7.0f), new Vector3(3.6f, 2.7f, 3.2f));
            BuildRoomReflectionProbe("RP_Patio", new Vector3(15.5f, 1.5f, 4.3f), new Vector3(9.2f, 3.2f, 8.6f));

            ApplyLightingSettings(enableBakedGi: false);
            if (hasGpu) BuildHouseLightProbes();
        }

        private static bool IsMaterialPropertyBlockCompatible(Renderer renderer)
        {
            Material material = renderer != null ? renderer.sharedMaterial : null;
            return material != null && material.shader != null
                && material.shader.name != "MUUKIA/Art/DecaySurface";
        }

        private static void CreateVolume(
            string profilePath, string name, bool useDof, float dofFocusDist,
            float grainIntensity, float vignetteIntensity, float bloomIntensity, float postExposure = 0.05f)
        {
            BuildReflect.EnsureDir(VolumeDir);
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile != null && profile.components.Exists(c => c == null))
            {
                AssetDatabase.DeleteAsset(profilePath);
                profile = null;
            }
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);
            }

            T EnsureOverride<T>() where T : VolumeComponent
            {
                if (!profile.TryGet(out T comp) || comp == null) comp = profile.Add<T>(true);
                if (!AssetDatabase.Contains(comp)) AssetDatabase.AddObjectToAsset(comp, profile);
                return comp;
            }

            var tm = EnsureOverride<Tonemapping>();
            tm.mode.overrideState = true; tm.mode.value = TonemappingMode.ACES;

            var ca = EnsureOverride<ColorAdjustments>();
            ca.postExposure.overrideState = true; ca.postExposure.value = postExposure;
            ca.contrast.overrideState = true; ca.contrast.value = 14f;
            ca.saturation.overrideState = true; ca.saturation.value = -14f;

            var lgg = EnsureOverride<LiftGammaGain>();
            lgg.lift.overrideState = true; lgg.lift.value = Vector4.zero;

            var bloom = EnsureOverride<Bloom>();
            bloom.threshold.overrideState = true; bloom.threshold.value = 1.05f;
            bloom.intensity.overrideState = true; bloom.intensity.value = bloomIntensity;

            var vig = EnsureOverride<Vignette>();
            vig.intensity.overrideState = true; vig.intensity.value = vignetteIntensity;
            vig.smoothness.overrideState = true; vig.smoothness.value = 0.55f;

            var fg = EnsureOverride<FilmGrain>();
            fg.type.overrideState = true; fg.type.value = FilmGrainLookup.Thin1;
            fg.intensity.overrideState = true; fg.intensity.value = grainIntensity;

            if (useDof)
            {
                var dof = EnsureOverride<DepthOfField>();
                dof.mode.overrideState = true; dof.mode.value = DepthOfFieldMode.Bokeh;
                dof.focusDistance.overrideState = true; dof.focusDistance.value = dofFocusDist;
                dof.aperture.overrideState = true; dof.aperture.value = 4.2f;
                dof.focalLength.overrideState = true; dof.focalLength.value = 42f;
            }

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            var go = new GameObject(name);
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        private static void BuildHouseLightProbes()
        {
            var go = new GameObject("LightProbes_Casa");
            var lpg = go.AddComponent<LightProbeGroup>();
            var pts = new List<Vector3>();
            float[] ys = { 0.45f, 2.05f };
            for (float x = 1.0f; x <= 18.0f; x += 3.0f)
            for (float z = 1.2f; z <= 7.8f; z += 2.2f)
            foreach (float y in ys)
                pts.Add(new Vector3(x, y, z));
            lpg.probePositions = pts.ToArray();
        }

        private static void BuildRoomReflectionProbe(string name, Vector3 pos, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var rp = go.AddComponent<ReflectionProbe>();
            rp.mode = ReflectionProbeMode.Realtime;
            rp.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            rp.boxProjection = true;
            rp.size = size;
            rp.intensity = 0.55f;
        }

        private static void ApplyLightingSettings(bool enableBakedGi = true)
        {
            BuildReflect.EnsureDir("Assets/_Project/Settings");
            LightingSettings ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(LightingSettingsPath);
            if (ls == null)
            {
                ls = new LightingSettings { name = "MUUKIA_Casa_LightingSettings" };
                AssetDatabase.CreateAsset(ls, LightingSettingsPath);
            }
#pragma warning disable CS0618
            ls.autoGenerate = false;
#pragma warning restore CS0618
            ls.realtimeGI = false;
            ls.bakedGI = enableBakedGi;
            ls.lightmapResolution = 8f;
            ls.directSampleCount = 12;
            ls.indirectSampleCount = 48;
            ls.maxBounces = 2;
            ls.ao = true;
            EditorUtility.SetDirty(ls);
            Lightmapping.lightingSettings = ls;
        }

        public static Material CreateDaylightSkyMat()
        {
            const string path = "Assets/_Project/Art/Materials/M_Sky_SonoraDaylight.mat";
            Material src = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat");
            Shader s = src != null ? src.shader : Shader.Find("MUUKIA/Env/SonoraSky");
            if (s == null) return src;
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(s); AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != s) mat.shader = s;
            mat.SetColor("_ZenithColor", new Color(0.26f, 0.42f, 0.58f, 1f));
            mat.SetColor("_MidSkyColor", new Color(0.50f, 0.58f, 0.62f, 1f));
            mat.SetColor("_HorizonColor", new Color(0.84f, 0.70f, 0.52f, 1f));
            mat.SetColor("_FogMatchColor", new Color(0.54f, 0.47f, 0.39f, 1f));
            mat.SetColor("_GroundColor", new Color(0.32f, 0.26f, 0.20f, 1f));
            mat.SetColor("_SunTint", new Color(1.00f, 0.88f, 0.66f, 1f));
            mat.SetFloat("_SunGlowStrength", 1.15f);
            mat.SetFloat("_CloudCoverage", 0.32f);
            mat.SetFloat("_Exposure", 1.18f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static bool BakeCurrentScene()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return false;
            ApplyLightingSettings(enableBakedGi: true);
            if (!Lightmapping.isRunning) return Lightmapping.Bake();
            return false;
        }
    }
}
#endif
