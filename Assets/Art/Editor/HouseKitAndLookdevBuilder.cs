#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MUUKIA.Art.Editor
{
    /// <summary>
    /// Constructor Editor para Fase C:
    /// - Genera texturas PBR calibradas (Albedo 30..225 sRGB, Normal, MaskMap custom R:Metal G:AO B:Height A:Smooth, DecayMask, Triplanar Grunge)
    /// - Genera materiales con MUUKIA/Art/DecaySurface (SRP Batcher compatible)
    /// - Genera mallas modulares 1m (UV0, UV1 Lightmap, Vertex Color RGBA) + props Sala/Comedor con LODGroup
    /// - Crea Prefabs Clean y Prefab Variants Degraded (Mamá, Maleta, Videocámara, Medicinas, Mobiliario, Puerta)
    /// - Crea ScriptableObjects de Decay y Unease
    /// - Construye ART_Lookdev.unity y ART_House_LivingDining_Showcase.unity
    /// </summary>
    public static class HouseKitAndLookdevBuilder
    {
        private const string ArtRoot = "Assets/Art";
        private const string ModelsArchDir = ArtRoot + "/Models/Architecture/House_Modular";
        private const string ModelsPropsDir = ArtRoot + "/Models/Props/House";
        private const string TexturesDir = ArtRoot + "/Textures/House";
        private const string MasksDir = ArtRoot + "/Textures/Masks";
        private const string MatArchDir = ArtRoot + "/Materials/Architecture";
        private const string MatPropsDir = ArtRoot + "/Materials/Props";
        private const string MatDecalsDir = ArtRoot + "/Materials/Decals";
        private const string PrefabArchDir = ArtRoot + "/Prefabs/Architecture";
        private const string PrefabCleanDir = ArtRoot + "/Prefabs/Props/Clean";
        private const string PrefabDegradedDir = ArtRoot + "/Prefabs/Props/Degraded";
        private const string PrefabDecalsDir = ArtRoot + "/Prefabs/Decals";
        private const string DecaySODir = ArtRoot + "/ScriptableObjects/Decay";
        private const string UneaseSODir = ArtRoot + "/ScriptableObjects/Unease";
        private const string ScenesDir = ArtRoot + "/Scenes";

        public const string LookdevScenePath = ScenesDir + "/ART_Lookdev.unity";
        public const string ShowcaseScenePath = ScenesDir + "/ART_House_LivingDining_Showcase.unity";

        [MenuItem("MUUKIA/Art/Fase C: Construir Kit Casa + Props + Lookdev")]
        public static void BuildAllPhaseC()
        {
            EnsureDirectories();

            // 1. Texturas PBR y Máscaras
            Texture2D grungeTex = CreateGrungeTexture(MasksDir + "/T_Grunge_Triplanar.png", 256);

            Material matPlaster = BuildDecayMaterial(
                MatArchDir + "/M_Arch_HousePlaster.mat",
                "HousePlaster",
                new Color32(201, 190, 176, 255), // #C9BEB0
                new Color32(178, 166, 152, 255),
                metallic: 0.0f,
                smoothness: 0.14f,
                grungeTex: grungeTex,
                grungeScale: 0.45f,
                noiseStrength: 0.08f);

            Material matFloorTile = BuildDecayMaterial(
                MatArchDir + "/M_Arch_HouseFloorTile.mat",
                "HouseFloorTile",
                new Color32(158, 142, 123, 255), // #9E8E7B
                new Color32(124, 110, 95, 255),
                metallic: 0.0f,
                smoothness: 0.34f,
                grungeTex: grungeTex,
                grungeScale: 0.6f,
                noiseStrength: 0.12f,
                tileGrid: true);

            Material matWoodTrim = BuildDecayMaterial(
                MatArchDir + "/M_Trim_HouseWood.mat",
                "HouseWood",
                new Color32(110, 78, 55, 255), // #6E4E37
                new Color32(79, 54, 38, 255),
                metallic: 0.0f,
                smoothness: 0.38f,
                grungeTex: grungeTex,
                grungeScale: 0.7f,
                noiseStrength: 0.14f);

            Material matFabric = BuildDecayMaterial(
                MatPropsDir + "/M_Prop_SofaFabric.mat",
                "SofaFabric",
                new Color32(79, 106, 110, 255), // #4F6A6E
                new Color32(62, 84, 88, 255),
                metallic: 0.0f,
                smoothness: 0.11f,
                grungeTex: grungeTex,
                grungeScale: 0.9f,
                noiseStrength: 0.10f);

            Material matSuitcase = BuildDecayMaterial(
                MatPropsDir + "/M_Prop_Suitcase.mat",
                "Suitcase",
                new Color32(84, 70, 58, 255),
                new Color32(58, 48, 40, 255),
                metallic: 0.05f,
                smoothness: 0.25f,
                grungeTex: grungeTex,
                grungeScale: 1.0f,
                noiseStrength: 0.10f);

            Material matCamcorder = BuildDecayMaterial(
                MatPropsDir + "/M_Prop_Camcorder.mat",
                "Camcorder",
                new Color32(46, 48, 52, 255),
                new Color32(68, 72, 76, 255),
                metallic: 0.35f,
                smoothness: 0.48f,
                grungeTex: grungeTex,
                grungeScale: 1.5f,
                noiseStrength: 0.05f);

            Material matMedicine = BuildDecayMaterial(
                MatPropsDir + "/M_Prop_Medicine.mat",
                "Medicine",
                new Color32(198, 132, 62, 255),
                new Color32(214, 210, 198, 255),
                metallic: 0.0f,
                smoothness: 0.62f,
                grungeTex: grungeTex,
                grungeScale: 1.4f,
                noiseStrength: 0.04f);

            Material matMetalDark = BuildDecayMaterial(
                MatPropsDir + "/M_Prop_MetalDark.mat",
                "MetalDark",
                new Color32(62, 64, 68, 255),
                new Color32(44, 46, 50, 255),
                metallic: 0.85f,
                smoothness: 0.42f,
                grungeTex: grungeTex,
                grungeScale: 1.2f,
                noiseStrength: 0.08f);

            Material matDecalWaterMold = BuildDecalMaterial(
                MatDecalsDir + "/DC_House_WaterMold.mat",
                new Color32(66, 74, 52, 215));

            // 2. Mallas Modulares 1m y Props con UV1 + Vertex Color RGBA
            Mesh wall2m = CreateModularBoxMesh(ModelsArchDir + "/SM_Arch_Wall_2m_01.asset", new Vector3(2.0f, 2.8f, 0.2f), Vector3.zero, true, false);
            Mesh wall1m = CreateModularBoxMesh(ModelsArchDir + "/SM_Arch_Wall_1m_01.asset", new Vector3(1.0f, 2.8f, 0.2f), Vector3.zero, true, false);
            Mesh wallDoor2m = CreateWallWithDoorOpeningMesh(ModelsArchDir + "/SM_Arch_WallDoor_2m_01.asset");
            Mesh wallWindow2m = CreateWallWithWindowOpeningMesh(ModelsArchDir + "/SM_Arch_WallWindow_2m_01.asset");
            Mesh floor2m = CreateModularBoxMesh(ModelsArchDir + "/SM_Arch_Floor_2m_01.asset", new Vector3(2.0f, 0.1f, 2.0f), new Vector3(0f, -0.1f, 0f), false, false);
            Mesh ceiling2m = CreateModularBoxMesh(ModelsArchDir + "/SM_Arch_Ceiling_2m_01.asset", new Vector3(2.0f, 0.12f, 2.0f), Vector3.zero, false, true);
            Mesh baseboard2m = CreateModularBoxMesh(ModelsArchDir + "/SM_Arch_Baseboard_2m_01.asset", new Vector3(2.0f, 0.12f, 0.03f), Vector3.zero, true, false);
            Mesh doorLeaf = CreateModularBoxMesh(ModelsArchDir + "/SM_Arch_DoorLeaf_01.asset", new Vector3(0.88f, 2.12f, 0.045f), Vector3.zero, true, false);

            Mesh suitcaseMesh = CreatePropBoxMesh(ModelsPropsDir + "/SM_Prop_Suitcase.asset", new Vector3(0.56f, 0.38f, 0.22f), centeredXZ: true, bottomYZero: true);
            Mesh camcorderMesh = CreatePropBoxMesh(ModelsPropsDir + "/SM_Prop_Camcorder.asset", new Vector3(0.14f, 0.11f, 0.24f), centeredXZ: true, bottomYZero: true);
            Mesh medBottleMesh = CreateCylinderPropMesh(ModelsPropsDir + "/SM_Prop_MedicineBottle.asset", 0.032f, 0.095f, 16);
            Mesh medBoxMesh = CreatePropBoxMesh(ModelsPropsDir + "/SM_Prop_MedicineBox.asset", new Vector3(0.11f, 0.038f, 0.065f), centeredXZ: true, bottomYZero: true);
            Mesh sofaMesh = CreateSofaMesh(ModelsPropsDir + "/SM_Prop_Sofa.asset");
            Mesh diningTableMesh = CreateTableMesh(ModelsPropsDir + "/SM_Prop_DiningTable.asset", 1.70f, 0.78f, 1.00f);
            Mesh chairMesh = CreateChairMesh(ModelsPropsDir + "/SM_Prop_DiningChair.asset");
            Mesh coffeeTableMesh = CreateTableMesh(ModelsPropsDir + "/SM_Prop_CoffeeTable.asset", 1.05f, 0.44f, 0.62f);
            Mesh photoFrameMesh = CreatePropBoxMesh(ModelsPropsDir + "/SM_Prop_PhotoFrame.asset", new Vector3(0.22f, 0.28f, 0.03f), centeredXZ: true, bottomYZero: true);
            Mesh tvStandMesh = CreatePropBoxMesh(ModelsPropsDir + "/SM_Prop_TVStand.asset", new Vector3(1.25f, 0.56f, 0.50f), centeredXZ: true, bottomYZero: true);
            Mesh tvCrtMesh = CreatePropBoxMesh(ModelsPropsDir + "/SM_Prop_CRT_TV.asset", new Vector3(0.68f, 0.54f, 0.46f), centeredXZ: true, bottomYZero: true);

            // 3. Prefabs Arquitectura + Props Clean & Prefab Variants Degraded
            CreateSimpleMeshPrefab(PrefabArchDir + "/PF_Arch_Wall_2m.prefab", wall2m, matPlaster, true, useMeshCollider: false);
            CreateSimpleMeshPrefab(PrefabArchDir + "/PF_Arch_Wall_1m.prefab", wall1m, matPlaster, true, useMeshCollider: false);
            CreateSimpleMeshPrefab(PrefabArchDir + "/PF_Arch_WallDoor_2m.prefab", wallDoor2m, matPlaster, true, useMeshCollider: true);
            CreateSimpleMeshPrefab(PrefabArchDir + "/PF_Arch_WallWindow_2m.prefab", wallWindow2m, matPlaster, true, useMeshCollider: true);
            CreateSimpleMeshPrefab(PrefabArchDir + "/PF_Arch_Floor_2m.prefab", floor2m, matFloorTile, true, useMeshCollider: false);
            CreateSimpleMeshPrefab(PrefabArchDir + "/PF_Arch_Ceiling_2m.prefab", ceiling2m, matPlaster, true, useMeshCollider: false);
            CreateSimpleMeshPrefab(PrefabArchDir + "/PF_Arch_Baseboard_2m.prefab", baseboard2m, matWoodTrim, true, useMeshCollider: false);

            GameObject pfDoor = BuildDoorPrefab(PrefabArchDir + "/PF_Arch_DoorHinged.prefab", doorLeaf, matWoodTrim, matMetalDark);

            GameObject pfSuitcaseClean = BuildSuitcaseCleanPrefab(suitcaseMesh, matSuitcase, matMetalDark);
            GameObject pfSuitcaseDegraded = BuildDegradedVariant(pfSuitcaseClean, PrefabDegradedDir + "/PFV_Art_Suitcase_Degraded.prefab",
                localRotOffset: new Vector3(0f, 18f, 78f), localPosOffset: new Vector3(0.12f, 0.11f, 0f), extraName: "SpilledCloth");

            GameObject pfCamcorder = BuildCamcorderPrefab(camcorderMesh, matCamcorder, matMetalDark);

            GameObject pfMedicineClean = BuildMedicineCleanPrefab(medBottleMesh, medBoxMesh, matMedicine, matPlaster);
            GameObject pfMedicineDegraded = BuildMedicineDegradedVariant(pfMedicineClean, medBottleMesh, matMedicine);

            GameObject pfSofaClean = CreatePropPrefabWithLOD(PrefabCleanDir + "/PF_Art_Sofa_Clean.prefab", sofaMesh, matFabric, true);
            GameObject pfSofaDegraded = BuildDegradedVariant(pfSofaClean, PrefabDegradedDir + "/PFV_Art_Sofa_Degraded.prefab",
                localRotOffset: new Vector3(0f, 6f, 0f), localPosOffset: Vector3.zero, extraName: null);

            GameObject pfDiningTable = CreatePropPrefabWithLOD(PrefabCleanDir + "/PF_Art_DiningTable_Clean.prefab", diningTableMesh, matWoodTrim, true);
            GameObject pfChairClean = CreatePropPrefabWithLOD(PrefabCleanDir + "/PF_Art_DiningChair_Clean.prefab", chairMesh, matWoodTrim, true);
            GameObject pfChairDegraded = BuildDegradedVariant(pfChairClean, PrefabDegradedDir + "/PFV_Art_DiningChair_Degraded.prefab",
                localRotOffset: new Vector3(0f, 115f, 0f), localPosOffset: new Vector3(0f, 0f, -0.22f), extraName: null);

            GameObject pfCoffeeTable = CreatePropPrefabWithLOD(PrefabCleanDir + "/PF_Art_CoffeeTable_Clean.prefab", coffeeTableMesh, matWoodTrim, true);
            GameObject pfPhotoClean = CreatePropPrefabWithLOD(PrefabCleanDir + "/PF_Art_PhotoFrame_Clean.prefab", photoFrameMesh, matWoodTrim, true);
            GameObject pfPhotoDegraded = BuildDegradedVariant(pfPhotoClean, PrefabDegradedDir + "/PFV_Art_PhotoFrame_Degraded.prefab",
                localRotOffset: new Vector3(0f, 0f, 14f), localPosOffset: Vector3.zero, extraName: null);

            GameObject pfTvStand = CreatePropPrefabWithLOD(PrefabCleanDir + "/PF_Art_TVStand_Clean.prefab", tvStandMesh, matWoodTrim, true);
            GameObject pfTvCrt = CreatePropPrefabWithLOD(PrefabCleanDir + "/PF_Art_CRT_TV_Clean.prefab", tvCrtMesh, matCamcorder, true);
            GameObject pfDecalWater = BuildDecalPrefab(PrefabDecalsDir + "/PF_Decal_WaterMold.prefab", matDecalWaterMold);

            // 4. ScriptableObjects de Decay y Unease para Escena 1
            DecayProfileSO cleanProfile = CreateOrLoadDecayProfile(
                DecaySODir + "/SO_Decay_HouseClean.asset", "House_Clean", 0.01f, 0.25f, new Color(0.75f, 0.78f, 0.65f, 1f), 0.18f);
            DecayProfileSO corruptProfile = CreateOrLoadDecayProfile(
                DecaySODir + "/SO_Decay_HouseCorrupt.asset", "House_Corrupt", 0.92f, 0.45f, new Color(0.68f, 0.74f, 0.56f, 1f), 0.30f);

            UneaseEventSO ueChair = CreateOrLoadUneaseEvent(
                UneaseSODir + "/SO_UE_House_ChairShift.asset", "UE_House_ChairShift", 0f, 0.08f, true, 1.4f, true, 0.015f,
                new UneaseActionEntry { targetAnchorId = "Anchor_DiningChair_02", actionType = UneaseActionType.DisplacePose });

            UneaseEventSO uePhoto = CreateOrLoadUneaseEvent(
                UneaseSODir + "/SO_UE_House_PhotoTilt.asset", "UE_House_PhotoTilt", 0f, 0.08f, true, 0.9f, true, 0.015f,
                new UneaseActionEntry { targetAnchorId = "Anchor_FamilyPhoto", actionType = UneaseActionType.DisplacePose });

            UneaseEventSO ueMeds = CreateOrLoadUneaseEvent(
                UneaseSODir + "/SO_UE_House_MedicineSpill.asset", "UE_House_MedicineSpill", 0f, 0.08f, true, 1.1f, true, 0.02f,
                new UneaseActionEntry { targetAnchorId = "Anchor_MedicineTable", actionType = UneaseActionType.SwapToDegradedVariant });

            UneaseEventSO ueDoor = CreateOrLoadUneaseEvent(
                UneaseSODir + "/SO_UE_House_HallDoorAjar.asset", "UE_House_HallDoorAjar", 0f, 0.08f, true, 1.3f, true, 0.02f,
                new UneaseActionEntry { targetAnchorId = "Anchor_HallDoor", actionType = UneaseActionType.OpenDoorAjar, floatParameter = 22f });

            // 5. Escenas ART_Lookdev y ART_House_LivingDining_Showcase
            BuildLookdevScene(cleanProfile, matPlaster, matFloorTile, matWoodTrim, matFabric, matMetalDark,
                pfSuitcaseClean, pfCamcorder, pfMedicineClean, pfChairClean);

            BuildLivingDiningShowcaseScene(
                cleanProfile,
                new[] { ueChair, uePhoto, ueMeds, ueDoor },
                pfDoor, pfSuitcaseClean, pfSuitcaseDegraded, pfCamcorder, pfMedicineClean, pfMedicineDegraded,
                pfSofaClean, pfDiningTable, pfChairClean, pfCoffeeTable, pfPhotoClean, pfTvStand, pfTvCrt, pfDecalWater);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MUUKIA Fase C] Kit modular, props Clean/Degraded, ART_Lookdev.unity y Showcase Sala/Comedor generados.");
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                ArtRoot, ModelsArchDir, ModelsPropsDir, TexturesDir, MasksDir,
                MatArchDir, MatPropsDir, MatDecalsDir,
                PrefabArchDir, PrefabCleanDir, PrefabDegradedDir, PrefabDecalsDir,
                DecaySODir, UneaseSODir, ScenesDir
            };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        private static Texture2D CreateGrungeTexture(string path, int size)
        {
            if (File.Exists(path))
            {
                return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float v = (float)y / size;
                    float n1 = Mathf.PerlinNoise(u * 6f, v * 6f);
                    float n2 = Mathf.PerlinNoise(u * 18f + 13.7f, v * 18f + 5.1f) * 0.5f;
                    float val = Mathf.Clamp01((n1 * 0.7f + n2 * 0.3f));
                    byte b = (byte)(val * 255f);
                    tex.SetPixel(x, y, new Color32(b, b, b, 255));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.sRGBTexture = false;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material BuildDecayMaterial(
            string matPath,
            string texPrefix,
            Color32 colA,
            Color32 colB,
            float metallic,
            float smoothness,
            Texture2D grungeTex,
            float grungeScale,
            float noiseStrength,
            bool tileGrid = false)
        {
            const int res = 256;
            string albPath = $"{TexturesDir}/T_{texPrefix}_Albedo.png";
            string maskPath = $"{TexturesDir}/T_{texPrefix}_Mask.png";
            string decayMaskPath = $"{TexturesDir}/T_{texPrefix}_DecayMask.png";
            string normPath = $"{TexturesDir}/T_{texPrefix}_Normal.png";

            Texture2D albTex = CreateOrLoadProceduralAlbedo(albPath, res, colA, colB, noiseStrength, tileGrid);
            Texture2D maskTex = CreateOrLoadCustomMaskMap(maskPath, res, metallic, smoothness, tileGrid);
            Texture2D decayTex = CreateOrLoadDecayMask(decayMaskPath, res);
            Texture2D normTex = CreateOrLoadNormalMap(normPath, res, tileGrid);

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader decayShader = Shader.Find("MUUKIA/Art/DecaySurface");
            if (decayShader == null)
            {
                Debug.LogError("[HouseKitAndLookdevBuilder] No se encontró MUUKIA/Art/DecaySurface.");
                decayShader = Shader.Find("Universal Render Pipeline/Lit");
            }

            if (mat == null)
            {
                mat = new Material(decayShader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = decayShader;
            }

            mat.SetTexture("_BaseMap", albTex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetTexture("_BumpMap", normTex);
            mat.SetFloat("_BumpScale", tileGrid ? 0.6f : 0.35f);
            mat.SetTexture("_MaskMap", maskTex);
            mat.SetFloat("_Metallic", 1.0f);
            mat.SetFloat("_Smoothness", 1.0f);
            mat.SetFloat("_OcclusionStrength", 1.0f);
            mat.SetTexture("_DecayMaskMap", decayTex);
            mat.SetTexture("_GrungeMap", grungeTex);
            mat.SetFloat("_GrungeScale", grungeScale);
            mat.EnableKeyword("_NORMALMAP");
            mat.EnableKeyword("_MASKMAP");
            mat.EnableKeyword("_DECAYMASKMAP");
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Texture2D CreateOrLoadProceduralAlbedo(string path, int size, Color32 a, Color32 b, float noiseStrength, bool tileGrid)
        {
            if (File.Exists(path)) return AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float v = (float)y / size;
                    float n = Mathf.PerlinNoise(u * 10f, v * 10f) * noiseStrength;
                    Color c = Color.Lerp(a, b, Mathf.Clamp01(0.35f + n * 4f));
                    if (tileGrid && (x % 64 < 3 || y % 64 < 3))
                    {
                        c *= 0.72f; // junta de loseta
                    }
                    // Clamp estricto PBR 30..225 sRGB
                    c.r = Mathf.Clamp(c.r, 30f / 255f, 225f / 255f);
                    c.g = Mathf.Clamp(c.g, 30f / 255f, 225f / 255f);
                    c.b = Mathf.Clamp(c.b, 30f / 255f, 225f / 255f);
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // Custom MaskMap: R = Metallic, G = AO, B = Height/Cavity, A = Smoothness
        private static Texture2D CreateOrLoadCustomMaskMap(string path, int size, float metallic, float smoothness, bool tileGrid)
        {
            if (File.Exists(path)) return AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float v = (float)y / size;
                    float n = Mathf.PerlinNoise(u * 14f + 4f, v * 14f + 9f);
                    bool grout = tileGrid && (x % 64 < 3 || y % 64 < 3);

                    float ao = grout ? 0.55f : Mathf.Lerp(0.88f, 1.0f, n);
                    float height = grout ? 0.25f : Mathf.Lerp(0.45f, 0.75f, n);
                    float smooth = grout ? 0.12f : Mathf.Clamp01(smoothness + (n - 0.5f) * 0.08f);

                    tex.SetPixel(x, y, new Color(metallic, ao, height, smooth));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.sRGBTexture = false;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadDecayMask(string path, int size)
        {
            if (File.Exists(path)) return AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float v = (float)y / size;
                    float dirt = Mathf.Clamp01(Mathf.PerlinNoise(u * 5f, v * 5f) * 0.7f + (1f - v) * 0.45f);
                    float rust = Mathf.Clamp01(Mathf.PerlinNoise(u * 12f + 7f, v * 12f + 2f));
                    float mold = Mathf.Clamp01(Mathf.PerlinNoise(u * 8f + 3f, v * 8f + 11f) * 0.8f + (1f - v) * 0.35f);
                    tex.SetPixel(x, y, new Color(dirt, rust, mold, 1f));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.sRGBTexture = false;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D CreateOrLoadNormalMap(string path, int size, bool tileGrid)
        {
            if (File.Exists(path)) return AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float v = (float)y / size;
                    float dx = (Mathf.PerlinNoise((u + 0.01f) * 20f, v * 20f) - Mathf.PerlinNoise((u - 0.01f) * 20f, v * 20f)) * 1.8f;
                    float dy = (Mathf.PerlinNoise(u * 20f, (v + 0.01f) * 20f) - Mathf.PerlinNoise(u * 20f, (v - 0.01f) * 20f)) * 1.8f;
                    if (tileGrid && (x % 64 == 2)) dx -= 0.4f;
                    if (tileGrid && (y % 64 == 2)) dy -= 0.4f;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized * 0.5f + Vector3.one * 0.5f;
                    tex.SetPixel(x, y, new Color(n.x, n.y, n.z, 1f));
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.NormalMap;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material BuildDecalMaterial(string matPath, Color32 tint)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            Shader decalShader = Shader.Find("Shader Graphs/Decal");
            if (decalShader == null) decalShader = Shader.Find("Universal Render Pipeline/Lit");

            if (mat == null)
            {
                mat = new Material(decalShader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = decalShader;
            }

            if (mat.HasProperty("Base_Color")) mat.SetColor("Base_Color", tint);
            else if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", tint);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Mesh CreateModularBoxMesh(string assetPath, Vector3 size, Vector3 pivotOffset, bool wallVertexBias, bool ceilingVertexBias)
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh src = temp.GetComponent<MeshFilter>().sharedMesh;
            Mesh mesh = Object.Instantiate(src);
            Object.DestroyImmediate(temp);

            Vector3[] verts = mesh.vertices;
            Color[] colors = new Color[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                // Pivote esquina inferior izquierda frontal (0..size.x, 0..size.y, 0..size.z)
                Vector3 v = new Vector3(
                    (verts[i].x + 0.5f) * size.x + pivotOffset.x,
                    (verts[i].y + 0.5f) * size.y + pivotOffset.y,
                    (verts[i].z + 0.5f) * size.z + pivotOffset.z
                );
                verts[i] = v;

                float rDirt = wallVertexBias ? Mathf.Clamp01(1f - (v.y / 0.55f)) : 0.25f;
                float gMold = ceilingVertexBias ? 0.75f : (wallVertexBias ? Mathf.Clamp01(1f - (v.y / 0.35f)) * 0.6f : 0.2f);
                float bRust = 0.15f;
                float aVar = Mathf.PerlinNoise(v.x * 0.8f + 1.3f, v.y * 0.8f + 2.7f);
                colors[i] = new Color(rDirt, gMold, bRust, aVar);
            }

            mesh.vertices = verts;
            mesh.colors = colors;
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            GenerateLightmapUVs(mesh);

            return SaveMeshAsset(mesh, assetPath);
        }

        private static Mesh CreateWallWithDoorOpeningMesh(string assetPath)
        {
            // Muro 2m ancho x 2.8m alto con vano centrado de 0.90m x 2.15m
            List<CombineInstance> parts = new List<CombineInstance>();
            AddBoxPart(parts, new Vector3(0.55f, 2.8f, 0.2f), new Vector3(0f, 0f, 0f));
            AddBoxPart(parts, new Vector3(0.55f, 2.8f, 0.2f), new Vector3(1.45f, 0f, 0f));
            AddBoxPart(parts, new Vector3(0.90f, 0.65f, 0.2f), new Vector3(0.55f, 2.15f, 0f));
            return CombineAndPaint(parts, assetPath, true);
        }

        private static Mesh CreateWallWithWindowOpeningMesh(string assetPath)
        {
            // Muro 2m ancho x 2.8m alto con ventana central de 1.10m x 1.25m (antepecho a 0.95m)
            List<CombineInstance> parts = new List<CombineInstance>();
            AddBoxPart(parts, new Vector3(0.45f, 2.8f, 0.2f), new Vector3(0f, 0f, 0f));
            AddBoxPart(parts, new Vector3(0.45f, 2.8f, 0.2f), new Vector3(1.55f, 0f, 0f));
            AddBoxPart(parts, new Vector3(1.10f, 0.95f, 0.2f), new Vector3(0.45f, 0f, 0f));
            AddBoxPart(parts, new Vector3(1.10f, 0.60f, 0.2f), new Vector3(0.45f, 2.20f, 0f));
            return CombineAndPaint(parts, assetPath, true);
        }

        private static Mesh CreatePropBoxMesh(string assetPath, Vector3 size, bool centeredXZ, bool bottomYZero)
        {
            Vector3 offset = new Vector3(
                centeredXZ ? -size.x * 0.5f : 0f,
                bottomYZero ? 0f : -size.y * 0.5f,
                centeredXZ ? -size.z * 0.5f : 0f);
            return CreateModularBoxMesh(assetPath, size, offset, false, false);
        }

        private static Mesh CreateCylinderPropMesh(string assetPath, float radius, float height, int segs)
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Mesh mesh = Object.Instantiate(temp.GetComponent<MeshFilter>().sharedMesh);
            Object.DestroyImmediate(temp);

            Vector3[] verts = mesh.vertices;
            Color[] colors = new Color[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                verts[i] = new Vector3(verts[i].x * radius * 2f, (verts[i].y + 1f) * 0.5f * height, verts[i].z * radius * 2f);
                colors[i] = new Color(0.25f, 0.1f, 0.1f, 0.5f);
            }
            mesh.vertices = verts;
            mesh.colors = colors;
            mesh.RecalculateBounds();
            Unwrapping.GenerateSecondaryUVSet(mesh);
            return SaveMeshAsset(mesh, assetPath);
        }

        private static Mesh CreateSofaMesh(string assetPath)
        {
            List<CombineInstance> parts = new List<CombineInstance>();
            AddBoxPart(parts, new Vector3(2.05f, 0.42f, 0.85f), new Vector3(-1.025f, 0f, -0.425f));
            AddBoxPart(parts, new Vector3(2.05f, 0.46f, 0.20f), new Vector3(-1.025f, 0.42f, 0.225f));
            AddBoxPart(parts, new Vector3(0.20f, 0.28f, 0.85f), new Vector3(-1.025f, 0.42f, -0.425f));
            AddBoxPart(parts, new Vector3(0.20f, 0.28f, 0.85f), new Vector3(0.825f, 0.42f, -0.425f));
            return CombineAndPaint(parts, assetPath, false);
        }

        private static Mesh CreateTableMesh(string assetPath, float w, float h, float d)
        {
            List<CombineInstance> parts = new List<CombineInstance>();
            AddBoxPart(parts, new Vector3(w, 0.05f, d), new Vector3(-w * 0.5f, h - 0.05f, -d * 0.5f));
            float lw = 0.06f;
            float lh = h - 0.05f;
            AddBoxPart(parts, new Vector3(lw, lh, lw), new Vector3(-w * 0.5f + 0.04f, 0f, -d * 0.5f + 0.04f));
            AddBoxPart(parts, new Vector3(lw, lh, lw), new Vector3(w * 0.5f - lw - 0.04f, 0f, -d * 0.5f + 0.04f));
            AddBoxPart(parts, new Vector3(lw, lh, lw), new Vector3(-w * 0.5f + 0.04f, 0f, d * 0.5f - lw - 0.04f));
            AddBoxPart(parts, new Vector3(lw, lh, lw), new Vector3(w * 0.5f - lw - 0.04f, 0f, d * 0.5f - lw - 0.04f));
            return CombineAndPaint(parts, assetPath, false);
        }

        private static Mesh CreateChairMesh(string assetPath)
        {
            List<CombineInstance> parts = new List<CombineInstance>();
            AddBoxPart(parts, new Vector3(0.46f, 0.04f, 0.44f), new Vector3(-0.23f, 0.44f, -0.22f));
            AddBoxPart(parts, new Vector3(0.46f, 0.46f, 0.04f), new Vector3(-0.23f, 0.48f, 0.18f));
            AddBoxPart(parts, new Vector3(0.045f, 0.44f, 0.045f), new Vector3(-0.21f, 0f, -0.20f));
            AddBoxPart(parts, new Vector3(0.045f, 0.44f, 0.045f), new Vector3(0.165f, 0f, -0.20f));
            AddBoxPart(parts, new Vector3(0.045f, 0.44f, 0.045f), new Vector3(-0.21f, 0f, 0.155f));
            AddBoxPart(parts, new Vector3(0.045f, 0.44f, 0.045f), new Vector3(0.165f, 0f, 0.155f));
            return CombineAndPaint(parts, assetPath, false);
        }

        private static void AddBoxPart(List<CombineInstance> list, Vector3 size, Vector3 minCorner)
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh m = Object.Instantiate(temp.GetComponent<MeshFilter>().sharedMesh);
            Object.DestroyImmediate(temp);

            Vector3[] v = m.vertices;
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = new Vector3(
                    (v[i].x + 0.5f) * size.x + minCorner.x,
                    (v[i].y + 0.5f) * size.y + minCorner.y,
                    (v[i].z + 0.5f) * size.z + minCorner.z);
            }
            m.vertices = v;
            m.RecalculateBounds();
            list.Add(new CombineInstance { mesh = m, transform = Matrix4x4.identity });
        }

        private static Mesh CombineAndPaint(List<CombineInstance> parts, string assetPath, bool wallBias)
        {
            Mesh combined = new Mesh();
            combined.CombineMeshes(parts.ToArray(), true, false);
            foreach (var p in parts) Object.DestroyImmediate(p.mesh);

            Vector3[] verts = combined.vertices;
            Color[] cols = new Color[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                float rDirt = wallBias ? Mathf.Clamp01(1f - (verts[i].y / 0.55f)) : 0.25f;
                float gMold = wallBias ? Mathf.Clamp01(1f - (verts[i].y / 0.35f)) * 0.65f : 0.15f;
                cols[i] = new Color(rDirt, gMold, 0.2f, Mathf.PerlinNoise(verts[i].x, verts[i].y));
            }
            combined.colors = cols;
            combined.RecalculateNormals();
            combined.RecalculateBounds();
            GenerateLightmapUVs(combined);
            return SaveMeshAsset(combined, assetPath);
        }

        private static void GenerateLightmapUVs(Mesh mesh)
        {
            UnwrapParam param = new UnwrapParam();
            UnwrapParam.SetDefaults(out param);
            param.packMargin = 0.008f; // ~8 px en lightmap 1024 para evitar bleed
            param.angleError = 0.08f;
            param.areaError = 0.15f;
            Unwrapping.GenerateSecondaryUVSet(mesh, param);
        }

        private static Mesh SaveMeshAsset(Mesh mesh, string path)
        {
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                Object.DestroyImmediate(mesh);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static GameObject CreateSimpleMeshPrefab(string prefabPath, Mesh mesh, Material mat, bool isStatic, bool useMeshCollider)
        {
            GameObject go = new GameObject(Path.GetFileNameWithoutExtension(prefabPath));
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            if (useMeshCollider)
            {
                MeshCollider mc = go.AddComponent<MeshCollider>();
                mc.sharedMesh = mesh;
            }
            else
            {
                go.AddComponent<BoxCollider>();
            }
            if (isStatic)
            {
                GameObjectUtility.SetStaticEditorFlags(go,
                    StaticEditorFlags.ContributeGI |
                    StaticEditorFlags.OccluderStatic |
                    StaticEditorFlags.OccludeeStatic |
                    StaticEditorFlags.BatchingStatic |
                    StaticEditorFlags.ReflectionProbeStatic);
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);
            return saved;
        }

        private static GameObject CreatePropPrefabWithLOD(string prefabPath, Mesh mesh, Material mat, bool addBoxCollider)
        {
            GameObject root = new GameObject(Path.GetFileNameWithoutExtension(prefabPath));
            GameObject lod0 = new GameObject("LOD0");
            lod0.transform.SetParent(root.transform, false);
            lod0.AddComponent<MeshFilter>().sharedMesh = mesh;
            Renderer r0 = lod0.AddComponent<MeshRenderer>();
            r0.sharedMaterial = mat;

            LODGroup group = root.AddComponent<LODGroup>();
            group.SetLODs(new[]
            {
                new LOD(0.18f, new[] { r0 }),
                new LOD(0.03f, new[] { r0 })
            });
            group.RecalculateBounds();

            if (addBoxCollider)
            {
                BoxCollider col = root.AddComponent<BoxCollider>();
                col.center = mesh.bounds.center;
                col.size = mesh.bounds.size;
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildDoorPrefab(string path, Mesh leafMesh, Material woodMat, Material metalMat)
        {
            GameObject root = new GameObject("PF_Arch_DoorHinged");
            GameObject leaf = new GameObject("DoorLeaf_Hinge");
            leaf.transform.SetParent(root.transform, false);
            leaf.AddComponent<MeshFilter>().sharedMesh = leafMesh;
            leaf.AddComponent<MeshRenderer>().sharedMaterial = woodMat;
            BoxCollider col = leaf.AddComponent<BoxCollider>();
            col.center = leafMesh.bounds.center;
            col.size = leafMesh.bounds.size;

            GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            handle.name = "Handle";
            handle.transform.SetParent(leaf.transform, false);
            handle.transform.localPosition = new Vector3(0.76f, 1.02f, 0.045f);
            handle.transform.localScale = new Vector3(0.11f, 0.035f, 0.05f);
            handle.GetComponent<Renderer>().sharedMaterial = metalMat;

            Component doorComp = AddAssemblyCSharpComponent(leaf, "MUUKIA.InteractiveDoor");
            UneaseAnchor anchor = leaf.AddComponent<UneaseAnchor>();
            anchor.SetAnchorId("Anchor_HallDoor");
            if (doorComp != null)
            {
                SerializedObject dso = new SerializedObject(anchor);
                dso.FindProperty("doorComponent").objectReferenceValue = doorComp;
                dso.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildSuitcaseCleanPrefab(Mesh suitcaseMesh, Material matSuitcase, Material matMetal)
        {
            GameObject root = new GameObject("PF_Art_Suitcase_Clean");
            root.AddComponent<MeshFilter>().sharedMesh = suitcaseMesh;
            root.AddComponent<MeshRenderer>().sharedMaterial = matSuitcase;
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.center = suitcaseMesh.bounds.center;
            col.size = suitcaseMesh.bounds.size;

            GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            handle.name = "Handle";
            handle.transform.SetParent(root.transform, false);
            handle.transform.localPosition = new Vector3(0f, 0.40f, 0f);
            handle.transform.localScale = new Vector3(0.16f, 0.04f, 0.04f);
            handle.GetComponent<Renderer>().sharedMaterial = matMetal;

            Component interactable = AddAssemblyCSharpComponent(root, "InteractableObject");
            if (interactable != null)
            {
                SerializedObject iso = new SerializedObject(interactable);
                iso.FindProperty("objectName").stringValue = "Maleta de Gustavo";
                iso.FindProperty("promptMessage").stringValue = "Presiona E para revisar la maleta";
                iso.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabCleanDir + "/PF_Art_Suitcase_Clean.prefab");
            Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildCamcorderPrefab(Mesh camMesh, Material matCam, Material matMetal)
        {
            GameObject root = new GameObject("PF_Art_Camcorder_Hero");
            root.AddComponent<MeshFilter>().sharedMesh = camMesh;
            root.AddComponent<MeshRenderer>().sharedMaterial = matCam;
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.center = camMesh.bounds.center;
            col.size = camMesh.bounds.size;

            GameObject lens = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lens.name = "Lens";
            lens.transform.SetParent(root.transform, false);
            lens.transform.localPosition = new Vector3(0f, 0.06f, 0.13f);
            lens.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            lens.transform.localScale = new Vector3(0.06f, 0.03f, 0.06f);
            lens.GetComponent<Renderer>().sharedMaterial = matMetal;

            Component interactable = AddAssemblyCSharpComponent(root, "InteractableObject");
            if (interactable != null)
            {
                SerializedObject iso = new SerializedObject(interactable);
                iso.FindProperty("objectName").stringValue = "Videocámara de Gustavo";
                iso.FindProperty("promptMessage").stringValue = "Presiona E para revisar tu videocámara";
                iso.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabCleanDir + "/PF_Art_Camcorder_Hero.prefab");
            Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildMedicineCleanPrefab(Mesh bottleMesh, Mesh boxMesh, Material matMedicine, Material matBox)
        {
            GameObject root = new GameObject("PF_Art_Medicine_Clean");
            GameObject bottle = new GameObject("Bottle");
            bottle.transform.SetParent(root.transform, false);
            bottle.AddComponent<MeshFilter>().sharedMesh = bottleMesh;
            bottle.AddComponent<MeshRenderer>().sharedMaterial = matMedicine;

            GameObject box = new GameObject("MedicineBox");
            box.transform.SetParent(root.transform, false);
            box.transform.localPosition = new Vector3(0.09f, 0f, 0.02f);
            box.transform.localRotation = Quaternion.Euler(0f, 18f, 0f);
            box.AddComponent<MeshFilter>().sharedMesh = boxMesh;
            box.AddComponent<MeshRenderer>().sharedMaterial = matBox;

            BoxCollider col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0.04f, 0.05f, 0f);
            col.size = new Vector3(0.24f, 0.14f, 0.16f);

            Component interactable = AddAssemblyCSharpComponent(root, "InteractableObject");
            if (interactable != null)
            {
                SerializedObject iso = new SerializedObject(interactable);
                iso.FindProperty("objectName").stringValue = "Medicinas de Mamá";
                iso.FindProperty("promptMessage").stringValue = "Presiona E para revisar las pastillas";
                iso.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabCleanDir + "/PF_Art_Medicine_Clean.prefab");
            Object.DestroyImmediate(root);
            return saved;
        }

        private static GameObject BuildMedicineDegradedVariant(GameObject cleanBase, Mesh bottleMesh, Material matMedicine)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(cleanBase);
            Transform bottle = instance.transform.Find("Bottle");
            if (bottle != null)
            {
                bottle.localPosition = new Vector3(-0.06f, 0.032f, 0.04f);
                bottle.localRotation = Quaternion.Euler(0f, 35f, 88f);
            }

            // Pastillas dispersas
            for (int i = 0; i < 4; i++)
            {
                GameObject pill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                pill.name = $"Pill_{i}";
                pill.transform.SetParent(instance.transform, false);
                pill.transform.localPosition = new Vector3(-0.11f - i * 0.022f, 0.008f, 0.05f + (i % 2) * 0.025f);
                pill.transform.localScale = Vector3.one * 0.012f;
                pill.GetComponent<Renderer>().sharedMaterial = matMedicine;
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, PrefabDegradedDir + "/PFV_Art_Medicine_Degraded.prefab");
            Object.DestroyImmediate(instance);
            return saved;
        }

        private static GameObject BuildDegradedVariant(GameObject basePrefab, string variantPath, Vector3 localRotOffset, Vector3 localPosOffset, string extraName)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
            instance.transform.localPosition += localPosOffset;
            instance.transform.localRotation = Quaternion.Euler(localRotOffset);
            if (!string.IsNullOrEmpty(extraName))
            {
                GameObject extra = GameObject.CreatePrimitive(PrimitiveType.Cube);
                extra.name = extraName;
                extra.transform.SetParent(instance.transform, false);
                extra.transform.localPosition = new Vector3(0.28f, -0.02f, 0.14f);
                extra.transform.localScale = new Vector3(0.24f, 0.05f, 0.18f);
            }
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, variantPath);
            Object.DestroyImmediate(instance);
            return saved;
        }

        private static GameObject BuildDecalPrefab(string path, Material decalMat)
        {
            GameObject go = new GameObject("PF_Decal_WaterMold");
            DecalProjector dp = go.AddComponent<DecalProjector>();
            dp.material = decalMat;
            dp.size = new Vector3(1.6f, 1.6f, 0.4f);
            dp.fadeFactor = 0f;
            dp.enabled = false;
            go.AddComponent<UneaseAnchor>().SetAnchorId("Anchor_Decal_WindowMold");

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return saved;
        }

        private static DecayProfileSO CreateOrLoadDecayProfile(string path, string id, float decay, float speed, Color tint, float tintStrength)
        {
            DecayProfileSO so = AssetDatabase.LoadAssetAtPath<DecayProfileSO>(path);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<DecayProfileSO>();
                AssetDatabase.CreateAsset(so, path);
            }
            SerializedObject serialized = new SerializedObject(so);
            serialized.FindProperty("profileId").stringValue = id;
            serialized.FindProperty("targetDecayLevel").floatValue = decay;
            serialized.FindProperty("transitionSpeed").floatValue = speed;
            serialized.FindProperty("sicklyTintColor").colorValue = tint;
            serialized.FindProperty("sicklyTintStrength").floatValue = tintStrength;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(so);
            return so;
        }

        private static UneaseEventSO CreateOrLoadUneaseEvent(
            string path, string id, float minD, float maxD, bool notLooking, float dur, bool cancelLook, float delta, UneaseActionEntry entry)
        {
            UneaseEventSO so = AssetDatabase.LoadAssetAtPath<UneaseEventSO>(path);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<UneaseEventSO>();
                AssetDatabase.CreateAsset(so, path);
            }
            so.ConfigureForTest(id, minD, maxD, notLooking, dur, cancelLook, delta, new[] { entry });
            EditorUtility.SetDirty(so);
            return so;
        }

        private static void BuildLookdevScene(
            DecayProfileSO cleanProfile,
            Material matPlaster,
            Material matTile,
            Material matWood,
            Material matFabric,
            Material matMetal,
            GameObject suitcase,
            GameObject camcorder,
            GameObject medicine,
            GameObject chair)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Iluminación neutra de calibración
            GameObject dirGO = new GameObject("Lookdev_KeyLight");
            Light dir = dirGO.AddComponent<Light>();
            dir.type = LightType.Directional;
            dir.intensity = 1.15f;
            dir.color = new Color(1f, 0.96f, 0.90f);
            dir.shadows = LightShadows.Soft;
            dirGO.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

            GameObject camGO = new GameObject("Lookdev_Camera");
            Camera cam = camGO.AddComponent<Camera>();
            camGO.tag = "MainCamera";
            camGO.transform.position = new Vector3(0f, 1.55f, -4.5f);
            camGO.transform.LookAt(new Vector3(0f, 1.1f, 0f));

            // GlobalDecayController para barrer 0 -> 1 en Lookdev
            GameObject decayCtrlGO = new GameObject("GlobalDecayController");
            GlobalDecayController ctrl = decayCtrlGO.AddComponent<GlobalDecayController>();
            SerializedObject cso = new SerializedObject(ctrl);
            cso.FindProperty("activeProfile").objectReferenceValue = cleanProfile;
            cso.ApplyModifiedPropertiesWithoutUndo();

            // Regla métrica 1m y cápsula referencia Gustavo (1.75m)
            GameObject ref1m = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ref1m.name = "ScaleRef_1m";
            ref1m.transform.position = new Vector3(-3.2f, 0.5f, 0f);

            GameObject gustavoRef = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            gustavoRef.name = "ScaleRef_Gustavo_1_75m";
            gustavoRef.transform.position = new Vector3(-2.0f, 0.875f, 0f);
            gustavoRef.transform.localScale = new Vector3(0.45f, 0.875f, 0.45f);

            // Esferas de calibración PBR
            Material[] mats = { matPlaster, matTile, matWood, matFabric, matMetal };
            for (int i = 0; i < mats.Length; i++)
            {
                GameObject sph = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sph.name = $"CalibSphere_{mats[i].name}";
                sph.transform.position = new Vector3(-1.2f + i * 0.9f, 1.2f, 1.5f);
                sph.GetComponent<Renderer>().sharedMaterial = mats[i];
            }

            // Props de muestra
            PrefabUtility.InstantiatePrefab(suitcase);
            GameObject camInst = (GameObject)PrefabUtility.InstantiatePrefab(camcorder);
            camInst.transform.position = new Vector3(0.9f, 0.8f, 0f);
            GameObject medInst = (GameObject)PrefabUtility.InstantiatePrefab(medicine);
            medInst.transform.position = new Vector3(1.6f, 0.8f, 0f);
            GameObject chInst = (GameObject)PrefabUtility.InstantiatePrefab(chair);
            chInst.transform.position = new Vector3(2.4f, 0f, 0f);

            EditorSceneManager.SaveScene(scene, LookdevScenePath);
        }

        private static void BuildLivingDiningShowcaseScene(
            DecayProfileSO cleanProfile,
            UneaseEventSO[] events,
            GameObject pfDoor,
            GameObject pfSuitcaseClean,
            GameObject pfSuitcaseDegraded,
            GameObject pfCamcorder,
            GameObject pfMedicineClean,
            GameObject pfMedicineDegraded,
            GameObject pfSofa,
            GameObject pfDiningTable,
            GameObject pfChair,
            GameObject pfCoffeeTable,
            GameObject pfPhoto,
            GameObject pfTvStand,
            GameObject pfTvCrt,
            GameObject pfDecalWater)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject wall2m = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_Wall_2m.prefab");
            GameObject wallDoor = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_WallDoor_2m.prefab");
            GameObject wallWin = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_WallWindow_2m.prefab");
            GameObject floor2m = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_Floor_2m.prefab");
            GameObject ceiling2m = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabArchDir + "/PF_Arch_Ceiling_2m.prefab");

            // Capa 1: Estructura modular 1m (Sala/Comedor 8m x 6m, altura 2.8m)
            GameObject archRoot = new GameObject("01_Architecture_Modular_1m");
            for (int x = -4; x < 4; x += 2)
            {
                for (int z = -3; z < 3; z += 2)
                {
                    Place(floor2m, archRoot.transform, new Vector3(x, 0f, z), Quaternion.identity);
                    Place(ceiling2m, archRoot.transform, new Vector3(x, 2.8f, z), Quaternion.identity);
                }
                // Muros Norte y Sur (caras interiores en Z = 3.0 y Z = -3.0)
                GameObject nWall = (x == -2) ? wallDoor : wall2m;
                Place(nWall, archRoot.transform, new Vector3(x, 0f, 3f), Quaternion.identity);
                Place(wall2m, archRoot.transform, new Vector3(x, 0f, -3.2f), Quaternion.identity);
            }
            for (int z = -3; z < 3; z += 2)
            {
                // Muros Este y Oeste (caras interiores en X = 4.0 y X = -4.0)
                GameObject eWall = (z == -1) ? wallWin : wall2m;
                Place(eWall, archRoot.transform, new Vector3(4f, 0f, z + 2f), Quaternion.Euler(0f, 90f, 0f));
                Place(wall2m, archRoot.transform, new Vector3(-4.2f, 0f, z + 2f), Quaternion.Euler(0f, 90f, 0f));
            }
            // Puerta al pasillo oscuro en vano Norte (-2..0, z=3)
            Place(pfDoor, archRoot.transform, new Vector3(-1.45f, 0f, 3.08f), Quaternion.identity);

            // Capa 2: Mobiliario
            GameObject furnRoot = new GameObject("02_Furniture");
            Place(pfSofa, furnRoot.transform, new Vector3(-2.8f, 0f, -0.8f), Quaternion.Euler(0f, 90f, 0f));
            Place(pfCoffeeTable, furnRoot.transform, new Vector3(-1.6f, 0f, -0.8f), Quaternion.identity);
            Place(pfTvStand, furnRoot.transform, new Vector3(-2.1f, 0f, -2.5f), Quaternion.identity);
            Place(pfTvCrt, furnRoot.transform, new Vector3(-2.1f, 0.56f, -2.5f), Quaternion.identity);

            Place(pfDiningTable, furnRoot.transform, new Vector3(1.8f, 0f, 0.4f), Quaternion.identity);
            Place(pfChair, furnRoot.transform, new Vector3(1.8f, 0f, -0.25f), Quaternion.identity);

            GameObject chair2 = Place(pfChair, furnRoot.transform, new Vector3(1.8f, 0f, 1.05f), Quaternion.Euler(0f, 180f, 0f));
            GameObject chair2Displaced = new GameObject("Chair2_DisplacedPose");
            chair2Displaced.transform.SetParent(furnRoot.transform, false);
            chair2Displaced.transform.position = new Vector3(1.45f, 0f, 1.38f);
            chair2Displaced.transform.rotation = Quaternion.Euler(0f, -65f, 0f);
            UneaseAnchor chairAnchor = chair2.AddComponent<UneaseAnchor>();
            chairAnchor.SetAnchorId("Anchor_DiningChair_02");
            chairAnchor.ConfigureDisplacedPoseForTest(chair2Displaced.transform);

            // Capa 3 y 4: Props Narrativos (Mamá, Maleta, Cámara, Medicinas, Foto)
            GameObject propsRoot = new GameObject("03_NarrativeProps_Scene1");

            // Maleta Clean + Degraded Swap Anchor
            GameObject suitcaseGroup = new GameObject("Suitcase_UneasePair");
            suitcaseGroup.transform.SetParent(propsRoot.transform, false);
            suitcaseGroup.transform.position = new Vector3(-0.9f, 0f, -2.1f);
            GameObject scClean = Place(pfSuitcaseClean, suitcaseGroup.transform, suitcaseGroup.transform.position, Quaternion.Euler(0f, 25f, 0f));
            GameObject scDeg = Place(pfSuitcaseDegraded, suitcaseGroup.transform, suitcaseGroup.transform.position, Quaternion.Euler(0f, 25f, 0f));
            scDeg.SetActive(false);
            UneaseAnchor suitcaseAnchor = suitcaseGroup.AddComponent<UneaseAnchor>();
            suitcaseAnchor.SetAnchorId("Anchor_Suitcase");
            SerializedObject saso = new SerializedObject(suitcaseAnchor);
            saso.FindProperty("cleanVariantRoot").objectReferenceValue = scClean;
            saso.FindProperty("degradedVariantRoot").objectReferenceValue = scDeg;
            saso.ApplyModifiedPropertiesWithoutUndo();

            // Videocámara sobre mesa de centro
            Place(pfCamcorder, propsRoot.transform, new Vector3(-1.55f, 0.44f, -0.75f), Quaternion.Euler(0f, -35f, 0f));

            // Medicinas Clean + Degraded Swap Anchor sobre comedor
            GameObject medGroup = new GameObject("Medicine_UneasePair");
            medGroup.transform.SetParent(propsRoot.transform, false);
            medGroup.transform.position = new Vector3(1.95f, 0.78f, 0.35f);
            GameObject mClean = Place(pfMedicineClean, medGroup.transform, medGroup.transform.position, Quaternion.identity);
            GameObject mDeg = Place(pfMedicineDegraded, medGroup.transform, medGroup.transform.position, Quaternion.identity);
            mDeg.SetActive(false);
            UneaseAnchor medAnchor = medGroup.AddComponent<UneaseAnchor>();
            medAnchor.SetAnchorId("Anchor_MedicineTable");
            SerializedObject maso = new SerializedObject(medAnchor);
            maso.FindProperty("cleanVariantRoot").objectReferenceValue = mClean;
            maso.FindProperty("degradedVariantRoot").objectReferenceValue = mDeg;
            maso.ApplyModifiedPropertiesWithoutUndo();

            // Foto familiar con DisplacePose
            GameObject photo = Place(pfPhoto, propsRoot.transform, new Vector3(-2.45f, 0.56f, -2.45f), Quaternion.Euler(0f, 15f, 0f));
            GameObject photoTilt = new GameObject("Photo_DisplacedPose");
            photoTilt.transform.SetParent(propsRoot.transform, false);
            photoTilt.transform.position = photo.transform.position;
            photoTilt.transform.rotation = Quaternion.Euler(0f, 15f, 14f);
            UneaseAnchor photoAnchor = photo.AddComponent<UneaseAnchor>();
            photoAnchor.SetAnchorId("Anchor_FamilyPhoto");
            photoAnchor.ConfigureDisplacedPoseForTest(photoTilt.transform);

            // Mamá (reutiliza NPC_Mother.prefab si existe)
            GameObject motherPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Characters/NPC_Mother.prefab");
            if (motherPrefab != null)
            {
                Place(motherPrefab, propsRoot.transform, new Vector3(2.35f, 0f, 1.35f), Quaternion.Euler(0f, -140f, 0f));
            }
            else
            {
                GameObject motherFallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                motherFallback.name = "Mother_Placeholder";
                motherFallback.transform.SetParent(propsRoot.transform, false);
                motherFallback.transform.position = new Vector3(2.35f, 0.85f, 1.35f);
                AddAssemblyCSharpComponent(motherFallback, "MUUKIA.MotherNPC");
            }

            // Capa 5 y 6: DecayZone bajo ventana + Decal DBuffer oculto
            GameObject decayZoneGO = new GameObject("DecayZone_Window");
            decayZoneGO.transform.position = new Vector3(3.8f, 0.9f, 0f);
            DecayZone dz = decayZoneGO.AddComponent<DecayZone>();
            dz.SetZoneParameters(0.05f, 0.6f, 0.1f, 0.15f);

            Place(pfDecalWater, propsRoot.transform, new Vector3(3.85f, 0.6f, 0f), Quaternion.Euler(0f, -90f, 0f));

            // Luz cálida motivada desde ventana + foco comedor
            GameObject winLightGO = new GameObject("Light_Window_AfternoonSonora");
            Light winLight = winLightGO.AddComponent<Light>();
            winLight.type = LightType.Spot;
            winLight.color = new Color(1.0f, 0.84f, 0.62f);
            winLight.intensity = 18f;
            winLight.range = 10f;
            winLight.spotAngle = 72f;
            winLight.shadows = LightShadows.Soft;
            winLightGO.transform.position = new Vector3(4.5f, 2.2f, 0f);
            winLightGO.transform.LookAt(new Vector3(1.5f, 0.8f, 0.35f));

            // Managers de Decay & Unease
            GameObject sysRoot = new GameObject("04_Systems_Decay_Unease");
            GlobalDecayController gdc = sysRoot.AddComponent<GlobalDecayController>();
            SerializedObject gso = new SerializedObject(gdc);
            gso.FindProperty("activeProfile").objectReferenceValue = cleanProfile;
            gso.ApplyModifiedPropertiesWithoutUndo();

            UneaseManager um = sysRoot.AddComponent<UneaseManager>();
            SerializedObject uso = new SerializedObject(um);
            SerializedProperty listProp = uso.FindProperty("scheduledEvents");
            listProp.arraySize = events.Length;
            for (int i = 0; i < events.Length; i++)
            {
                listProp.GetArrayElementAtIndex(i).objectReferenceValue = events[i];
            }
            uso.ApplyModifiedPropertiesWithoutUndo();

            GameObject camGO = new GameObject("Preview_PlayerCamera");
            Camera cam = camGO.AddComponent<Camera>();
            camGO.tag = "MainCamera";
            camGO.transform.position = new Vector3(-0.2f, 1.60f, -1.8f);
            camGO.transform.LookAt(new Vector3(1.8f, 0.9f, 0.4f));

            EditorSceneManager.SaveScene(scene, ShowcaseScenePath);
        }

        private static GameObject Place(GameObject prefab, Transform parent, Vector3 pos, Quaternion rot)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.SetPositionAndRotation(pos, rot);
            return go;
        }

        private static Component AddAssemblyCSharpComponent(GameObject target, string fullTypeName)
        {
            if (target == null) return null;
            System.Type type = System.Type.GetType($"{fullTypeName}, Assembly-CSharp");
            if (type == null)
            {
                Debug.LogWarning($"[HouseKitAndLookdevBuilder] No se encontró el tipo '{fullTypeName}, Assembly-CSharp'.");
                return null;
            }
            return target.AddComponent(type);
        }
    }
}
#endif
