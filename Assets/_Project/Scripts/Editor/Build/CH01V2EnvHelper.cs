#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Utilidades compartidas de ambiente, cielos, VolumeProfiles URP y props exteriores
    /// para llevar MONTAGE_01 y CH01_02..CH01_End al estándar visual de V1/PR01/MainMenu (sin colliders).
    /// </summary>
    public static class CH01V2EnvHelper
    {
        public static void ApplyDaylightAtmosphere(
            string profilePath, string sunName, float pitch, float yaw,
            Color fogColor, float fogDensity, float sunIntensity = 3.1f,
            float exposure = 0.10f, float contrast = 15f, float saturation = -14f,
            float grain = 0.28f, float vignette = 0.35f)
        {
            Material skyMat = LightingSetup.CreateDaylightSkyMat();
            if (skyMat != null) RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.54f, 0.50f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.39f, 0.35f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.25f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;

            ConfigureMainSun(sunName, pitch, yaw, new Color(1.00f, 0.89f, 0.72f), sunIntensity, 0.74f);
            CreateSceneVolume(profilePath, exposure, contrast, saturation, new Color(1.00f, 0.96f, 0.90f), grain, vignette, 0.24f, 0.02f);
        }

        public static void ApplyMoodAtmosphere(
            string profilePath, string sunName, float pitch, float yaw,
            Color skyAmb, Color eqAmb, Color gndAmb, Color fogColor, float fogDensity,
            Color sunColor, float sunIntensity, float shadowStrength, bool sunEnabled,
            float exposure, float contrast, float saturation, Color colorFilter,
            float grain, float vignette, float bloom, float chromatic = 0.04f)
        {
            Material skyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat");
            if (skyMat != null) RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = skyAmb;
            RenderSettings.ambientEquatorColor = eqAmb;
            RenderSettings.ambientGroundColor = gndAmb;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;

            Light sun = ConfigureMainSun(sunName, pitch, yaw, sunColor, sunEnabled ? sunIntensity : 0f, shadowStrength);
            if (sun != null && !sunEnabled) sun.shadows = LightShadows.None;

            CreateSceneVolume(profilePath, exposure, contrast, saturation, colorFilter, grain, vignette, bloom, chromatic);
        }

        private static Light ConfigureMainSun(string fallbackName, float pitch, float yaw, Color color, float intensity, float shadowStrength)
        {
            Light sun = RenderSettings.sun;
            if (sun == null)
            {
                var go = new GameObject(fallbackName);
                sun = go.AddComponent<Light>();
                sun.type = LightType.Directional;
                RenderSettings.sun = sun;
            }
            sun.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            sun.color = color;
            sun.intensity = intensity;
            sun.shadows = intensity > 0.01f ? LightShadows.Soft : LightShadows.None;
            sun.shadowStrength = shadowStrength;
            sun.shadowBias = 0.025f;
            sun.shadowNormalBias = 0.35f;
            return sun;
        }

        public static void CreateSceneVolume(
            string profilePath, float exposure, float contrast, float saturation,
            Color colorFilter, float grain, float vignette, float bloomInt, float chromatic)
        {
            BuildReflect.EnsureDir(LightingSetup.VolumeDir);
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

            T Ensure<T>() where T : VolumeComponent
            {
                if (!profile.TryGet(out T c) || c == null) c = profile.Add<T>(true);
                if (!AssetDatabase.Contains(c)) AssetDatabase.AddObjectToAsset(c, profile);
                return c;
            }

            var tm = Ensure<Tonemapping>();
            tm.mode.overrideState = true; tm.mode.value = TonemappingMode.ACES;
            var ca = Ensure<ColorAdjustments>();
            ca.postExposure.overrideState = true; ca.postExposure.value = exposure;
            ca.contrast.overrideState = true; ca.contrast.value = contrast;
            ca.saturation.overrideState = true; ca.saturation.value = saturation;
            ca.colorFilter.overrideState = true; ca.colorFilter.value = colorFilter;
            var bloom = Ensure<Bloom>();
            bloom.threshold.overrideState = true; bloom.threshold.value = 1.04f;
            bloom.intensity.overrideState = true; bloom.intensity.value = bloomInt;
            var vig = Ensure<Vignette>();
            vig.intensity.overrideState = true; vig.intensity.value = vignette;
            vig.smoothness.overrideState = true; vig.smoothness.value = 0.56f;
            var fg = Ensure<FilmGrain>();
            fg.type.overrideState = true; fg.type.value = FilmGrainLookup.Thin1;
            fg.intensity.overrideState = true; fg.intensity.value = grain;
            var ch = Ensure<ChromaticAberration>();
            ch.intensity.overrideState = true; ch.intensity.value = chromatic;

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            GameObject existing = GameObject.Find("Volume_ScenePostProcess");
            if (existing != null) Object.DestroyImmediate(existing);
            var go = new GameObject("Volume_ScenePostProcess");
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        public static void ApplyMaterialOnNamed(Transform root, string exactOrPrefix, Material mat, bool prefix = false)
        {
            if (root == null || mat == null) return;
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                bool match = prefix ? t.name.StartsWith(exactOrPrefix) : t.name == exactOrPrefix;
                if (match) PrologueArtPassUtil.ApplyMat(t.gameObject, mat);
            }
        }

        public static GameObject LoadSharedSunShaft() =>
            PrologueArtPassUtil.LoadPrefab(PrologueArtStyleBuilder.SharedVfxDir + "/PF_VFX_Shared_SunShaft.prefab");

        public static GameObject LoadSharedPixelDust() =>
            PrologueArtPassUtil.LoadPrefab(PrologueArtStyleBuilder.SharedVfxDir + "/PF_VFX_Shared_DustMotes_Pixel.prefab");

        public static string VisualName(string name) => name.StartsWith("Visual_") ? name : "Visual_" + name;

        public static void AddSedanVisual(Transform parent, string name, Vector3 pos, float yaw, Material bodyMat, Material rubberMat)
        {
            Mesh body = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Vehicles/MESH_Sedan_LOD0.asset");
            Mesh wheel = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Vehicles/MESH_Sedan_Wheel.asset");
            if (body == null) return;
            var root = new GameObject(VisualName(name)).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localEulerAngles = new Vector3(0f, yaw, 0f);
            PrologueArtPassUtil.AddVisualMesh(root, "Body", body, Vector3.zero, Vector3.zero, Vector3.one, bodyMat, true);
            if (wheel != null)
            {
                foreach (float wx in new[] { -0.84f, 0.84f })
                foreach (float wz in new[] { 1.38f, -1.38f })
                    PrologueArtPassUtil.AddVisualMesh(root, $"Wheel_{wx:F1}_{wz:F1}", wheel, new Vector3(wx, 0.32f, wz), Vector3.zero, Vector3.one, rubberMat, true);
            }
        }

        public static void AddPalmVisual(Transform parent, string name, Vector3 pos, float height, Material trunkMat, Material foliageMat)
        {
            var p = new GameObject(VisualName(name)).transform;
            p.SetParent(parent, false);
            p.localPosition = pos;
            for (int i = 0; i < 4; i++)
            {
                float segH = height * 0.25f;
                PrologueArtPassUtil.AddVisualPrim(p, "Trunk_" + i, PrimitiveType.Cylinder,
                    new Vector3(i * 0.05f, (i + 0.5f) * segH, 0f), new Vector3(0f, 0f, -2.5f),
                    new Vector3(0.30f - i * 0.02f, segH * 0.52f, 0.30f - i * 0.02f), trunkMat, true);
            }
            Vector3 crown = new Vector3(0.20f, height, 0f);
            PrologueArtPassUtil.AddVisualPrim(p, "Hub", PrimitiveType.Sphere, crown, Vector3.zero, new Vector3(0.8f, 0.5f, 0.8f), foliageMat, true);
            for (int f = 0; f < 9; f++)
            {
                float yaw = f * 40f;
                PrologueArtPassUtil.AddVisualPrim(p, "Frond_" + f, PrimitiveType.Cube,
                    crown + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, -0.14f, 1.2f),
                    new Vector3(f % 2 == 0 ? 18f : 32f, yaw, 0f), new Vector3(0.40f, 0.045f, 2.3f), foliageMat, true);
            }
        }

        public static void AddDesertFlora(Transform parent, Material foliageMat, Material barkMat, PrefabFactory_Props.PropsPrefabLibrary props,
            Vector3[] bushPositions, Vector3[] saguaroPositions)
        {
            for (int i = 0; i < bushPositions.Length; i++)
            {
                Vector3 p = bushPositions[i];
                PrologueArtPassUtil.AddVisualPrim(parent, $"Scrub_{i}_A", PrimitiveType.Sphere, p + new Vector3(0f, 0.34f, 0f), Vector3.zero, new Vector3(1.1f, 0.72f, 1.0f), foliageMat, true);
                PrologueArtPassUtil.AddVisualPrim(parent, $"Scrub_{i}_B", PrimitiveType.Sphere, p + new Vector3(0.35f, 0.28f, -0.2f), Vector3.zero, new Vector3(0.75f, 0.55f, 0.8f), barkMat, true);
            }
            GameObject saguaro = (props != null && props.Saguaro != null)
                ? props.Saguaro
                : PrologueArtPassUtil.LoadPrefab("Assets/_Project/Prefabs/Props/PF_EXT_Saguaro.prefab");
            if (saguaro != null)
            {
                for (int i = 0; i < saguaroPositions.Length; i++)
                    PrologueArtPassUtil.SpawnVisualPrefab(saguaro, parent, "Visual_Saguaro_" + i, saguaroPositions[i], new Vector3(0f, i * 47f, 0f), Vector3.one, true);
            }
        }

        public static void AddHumanSilhouette(Transform parent, string name, Vector3 pos, float yaw, float height, Material shirt, Material pants, Material skin, Material hair)
        {
            var root = new GameObject(VisualName(name)).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localEulerAngles = new Vector3(0f, yaw, 0f);
            float s = height / 1.75f;
            PrologueArtPassUtil.AddVisualPrim(root, "LegL", PrimitiveType.Capsule, new Vector3(-0.10f * s, 0.44f * s, 0f), Vector3.zero, new Vector3(0.14f, 0.44f, 0.14f) * s, pants, true);
            PrologueArtPassUtil.AddVisualPrim(root, "LegR", PrimitiveType.Capsule, new Vector3(0.10f * s, 0.44f * s, 0f), Vector3.zero, new Vector3(0.14f, 0.44f, 0.14f) * s, pants, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Torso", PrimitiveType.Cube, new Vector3(0f, 1.08f * s, 0f), Vector3.zero, new Vector3(0.38f, 0.52f, 0.22f) * s, shirt, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.52f * s, 0f), Vector3.zero, new Vector3(0.20f, 0.23f, 0.21f) * s, skin, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Hair", PrimitiveType.Sphere, new Vector3(0f, 1.58f * s, -0.02f * s), Vector3.zero, new Vector3(0.21f, 0.14f, 0.21f) * s, hair, true);
        }

        public static void AddOverheadWireSpan(Transform parent, Vector3 a, Vector3 b, Material wireMat)
        {
            Vector3 p0 = a + Vector3.up * 5.75f;
            Vector3 p1 = b + Vector3.up * 5.75f;
            for (int s = 0; s < 3; s++)
            {
                float t0 = s / 3f; float t1 = (s + 1) / 3f;
                Vector3 a0 = Vector3.Lerp(p0, p1, t0) - Vector3.up * Mathf.Sin(t0 * Mathf.PI) * 0.38f;
                Vector3 a1 = Vector3.Lerp(p0, p1, t1) - Vector3.up * Mathf.Sin(t1 * Mathf.PI) * 0.38f;
                var go = PrologueArtPassUtil.AddVisualPrim(parent, $"Wire_{a.z:F0}_{s}", PrimitiveType.Cylinder,
                    (a0 + a1) * 0.5f, Vector3.zero, new Vector3(0.024f, Vector3.Distance(a0, a1) * 0.5f, 0.024f), wireMat, true, false);
                go.transform.up = (a1 - a0).normalized;
            }
        }

        public static void AddLanternFixture(
            Transform parent, string name, Vector3 pos, float intensity, float range,
            Color lightColor, Material metalMat, Material glassMat)
        {
            var root = new GameObject(VisualName(name)).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            PrologueArtPassUtil.AddVisualPrim(root, "Cap", PrimitiveType.Cylinder, new Vector3(0f, 0.24f, 0f), Vector3.zero, new Vector3(0.32f, 0.05f, 0.32f), metalMat, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Core", PrimitiveType.Cube, Vector3.zero, Vector3.zero, new Vector3(0.18f, 0.28f, 0.18f), glassMat, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Base", PrimitiveType.Cylinder, new Vector3(0f, -0.20f, 0f), Vector3.zero, new Vector3(0.24f, 0.04f, 0.24f), metalMat, true);
            var l = new GameObject("Point").AddComponent<Light>();
            l.transform.SetParent(root, false);
            l.type = LightType.Point; l.range = range; l.intensity = intensity; l.color = lightColor; l.shadows = LightShadows.None;
        }

        public static void AddVaultRib(
            Transform parent, string name, float z, float spanX, float height,
            Material stoneMat, Material trimMat)
        {
            float halfX = spanX * 0.5f;
            PrologueArtPassUtil.AddVisualPrim(parent, name + "_Beam", PrimitiveType.Cube, new Vector3(0f, height - 0.28f, z), Vector3.zero, new Vector3(spanX + 0.4f, 0.56f, 0.55f), trimMat, true);
            PrologueArtPassUtil.AddVisualPrim(parent, name + "_PilL", PrimitiveType.Cube, new Vector3(-halfX, height * 0.5f, z), Vector3.zero, new Vector3(0.55f, height, 0.58f), stoneMat, true);
            PrologueArtPassUtil.AddVisualPrim(parent, name + "_PilR", PrimitiveType.Cube, new Vector3(halfX, height * 0.5f, z), Vector3.zero, new Vector3(0.55f, height, 0.58f), stoneMat, true);
        }

        public static void AddRockScatter(Transform parent, string prefix, Vector3[] spots, Material stoneMat)
        {
            for (int i = 0; i < spots.Length; i++)
            {
                Vector3 p = spots[i];
                float sx = 0.34f + (i % 3) * 0.18f;
                float sy = 0.16f + (i % 2) * 0.10f;
                PrologueArtPassUtil.AddVisualPrim(parent, $"{prefix}_{i}", PrimitiveType.Sphere, p + new Vector3(0f, sy * 0.42f, 0f),
                    new Vector3(0f, i * 37f, 0f), new Vector3(sx, sy, sx * 0.85f), stoneMat, true, false);
            }
        }
    }
}
#endif
