#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace MUUKIA.Chapter1.Editor
{
    /// <summary>
    /// Constructor integral del Prólogo «El Accidente» dentro de Assets/Scenes/Chapter1/.
    /// Genera prefabs, construye las 3 escenas jugables (Casa, Autobús, Accidente/Gasolinera/Danzante),
    /// configura iluminación, colisiones, audio, objetivos, diálogos y registra las escenas en Build Settings.
    /// </summary>
    public static class PrologueSceneBuilder
    {
        public const string RootDir = "Assets/Scenes/Chapter1";
        public const string ScenesDir = RootDir + "/Scenes";
        public const string PrefabsDir = RootDir + "/Prefabs";
        public const string ModelsDir = RootDir + "/Models";
        public const string MatDir = RootDir + "/Materials";
        public const string AudioDir = RootDir + "/Audio";

        public const string SceneCasaPath = ScenesDir + "/CH01_Prologo_Casa.unity";
        public const string SceneAutobusPath = ScenesDir + "/CH01_Prologo_Autobus.unity";
        public const string SceneAccidentePath = ScenesDir + "/CH01_Prologo_Accidente.unity";
        public const string SceneMainMenuPath = "Assets/Scenes/MainMenu/MainMenu.unity";

        [InitializeOnLoadMethod]
        private static void AutoBuildPrologueIfMissing()
        {
            if (!NeedsPrologueRebuild())
                return;

            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                    return;

                if (!NeedsPrologueRebuild())
                    return;

                BuildCompletePrologue();
                PrologueValidator.RunFullValidationAndReport();
            };
        }

        private static bool NeedsPrologueRebuild()
        {
            bool hasAllScenes = File.Exists(SceneCasaPath) && File.Exists(SceneAutobusPath) && File.Exists(SceneAccidentePath);
            bool hasV5Assets = File.Exists(ModelsDir + "/Prop_FuelDrum.asset")
                && File.Exists(PrologueMediaCraft.MatDir + "/M_SmokeParticle.mat")
                && File.Exists(ModelsDir + "/Prop_Camcorder.asset")
                && File.Exists(PrefabsDir + "/PF_Camcorder.prefab");
            string wreckedPrefab = PrefabsDir + "/PF_SchoolBus_Wrecked.prefab";
            bool hasClearBusAisle = File.Exists(wreckedPrefab) && !File.ReadAllText(wreckedPrefab).Contains("x: 0.78");
            return !(hasAllScenes && hasV5Assets && hasClearBusAisle);
        }

        [MenuItem("MUUKIA/Prólogo El Accidente/1. Construir Todo el Prólogo (Assets + Prefabs + Escenas)")]
        public static void BuildCompletePrologue()
        {
            Debug.Log("[MUUKIA Prologue Builder] === INICIANDO CONSTRUCCIÓN DEL PRÓLOGO «EL ACCIDENTE» ===");
            EnsureDirectories();
            PrologueMeshCraft.GenerateAllModels();
            PrologueMediaCraft.GenerateAllMedia();
            BuildAllPrefabs();

            BuildCasaScene();
            BuildAutobusScene();
            BuildAccidenteScene();

            RegisterBuildSettingsAndEntry();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MUUKIA Prologue Builder] === PRÓLOGO «EL ACCIDENTE» CONSTRUIDO EXITOSAMENTE ===");
        }

        private static void EnsureDirectories()
        {
            string[] dirs = { RootDir, ScenesDir, PrefabsDir, ModelsDir, MatDir, AudioDir };
            foreach (string d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        #region PREFABS DEL CAPÍTULO

        private static void BuildAllPrefabs()
        {
            Material matSofi = LoadMat("M_Sofi.mat");
            Material matKike = LoadMat("M_Kike.mat");
            Material matCarlitos = LoadMat("M_Carlitos.mat");
            Material matAlexito = LoadMat("M_Alexito.mat");
            Material matJuanda = LoadMat("M_Juanda.mat");
            Material matDriver = LoadMat("M_BusDriver.mat");
            Material matMama = LoadMat("M_MamaDress.mat");

            Material matSkin = LoadMat("M_SkinWarm.mat");
            Material matHairDark = LoadMat("M_HairDark.mat");
            Material matHairBrown = LoadMat("M_HairBrown.mat");
            Material matDenim = LoadMat("M_DenimBlue.mat");
            Material matSkirt = LoadMat("M_SkirtPlum.mat");
            Material matRubber = LoadMat("M_DarkRubber.mat");
            Material matEyeDark = LoadMat("M_EyeDark.mat");
            Material matCapRed = LoadMat("M_CapRed.mat");
            Material matCream = LoadMat("M_CottonCream.mat");

            Material matBusBody = LoadMat("M_BusBody.mat");
            Material matBusInt = LoadMat("M_BusInterior.mat");
            Material matBusGlass = LoadMat("M_BusGlass.mat");
            Material matGas = LoadMat("M_GasStation.mat");
            Material matDanzante = LoadMat("M_DanzanteStatue.mat");
            Material matEyes = LoadMat("M_DanzanteEyes.mat");
            Material matDeerBone = LoadMat("M_DeerSkullBone.mat");
            Material matFlora = LoadMat("M_CactusFlora.mat");
            Material matSand = LoadMat("M_SonoraSand.mat");
            Material matBackpack = LoadMat("M_BackpackGustavo.mat");
            Material matMirror = LoadMat("M_MirrorMetal.mat");
            Material matWood = LoadMat("M_RusticWood.mat");
            Material matMesa = LoadMat("M_MesaHill.mat");
            Material matMtn = LoadMat("M_DistantMountain.mat");
            Material matMetal = LoadMat("M_MetalDark.mat");
            Material matChrome = LoadMat("M_ChromeTrim.mat");
            Material matBrass = LoadMat("M_BrassGold.mat");
            Material matHeadlight = LoadMat("M_HeadlightGlow.mat");
            Material matTaillight = LoadMat("M_TaillightRed.mat");
            Material matScreen = LoadMat("M_ScreenCRT.mat");

            // Personajes articulados completos con jerarquía de huesos reales
            BuildCharacterPrefab("PF_Sofi.prefab", 1.28f, false, true, false, false, true,
                matSofi, matSkirt, matHairBrown, matSkin, matEyeDark, matRubber, matCream, matCapRed, matMetal, matBusGlass, matBackpack, matBrass, true);
            BuildCharacterPrefab("PF_Sofi_Seated.prefab", 1.28f, true, true, false, false, false,
                matSofi, matSkirt, matHairBrown, matSkin, matEyeDark, matRubber, matCream, matCapRed, matMetal, matBusGlass, matBackpack, matBrass, true);
            BuildCharacterPrefab("PF_Mama_Casa.prefab", 1.66f, false, false, false, false, false,
                matMama, matSkirt, matHairDark, matSkin, matEyeDark, matRubber, matCream, matCapRed, matMetal, matBusGlass, matBackpack, matBrass, true, true);
            BuildCharacterPrefab("PF_BusFriend_Kike.prefab", 1.36f, true, false, true, false, false,
                matKike, matDenim, matHairDark, matSkin, matEyeDark, matRubber, matCream, matCapRed, matMetal, matBusGlass, matBackpack, matBrass, false);
            BuildCharacterPrefab("PF_BusFriend_Carlitos.prefab", 1.32f, true, false, false, true, false,
                matCarlitos, matDenim, matHairBrown, matSkin, matEyeDark, matRubber, matCream, matCapRed, matMetal, matBusGlass, matBackpack, matBrass, false);
            BuildCharacterPrefab("PF_BusFriend_Alexito.prefab", 1.34f, true, false, false, false, true,
                matAlexito, matDenim, matHairDark, matSkin, matEyeDark, matRubber, matCream, matCapRed, matMetal, matBusGlass, matBackpack, matBrass, false);
            BuildCharacterPrefab("PF_BusFriend_Juanda.prefab", 1.38f, true, false, false, false, false,
                matJuanda, matDenim, matHairDark, matSkin, matEyeDark, matRubber, matCream, matCapRed, matMetal, matBusGlass, matBackpack, matBrass, false);
            BuildCharacterPrefab("PF_BusDriver.prefab", 1.72f, true, false, true, false, false,
                matDriver, matRubber, matHairDark, matSkin, matEyeDark, matRubber, matCream, matDriver, matMetal, matBusGlass, matBackpack, matBrass, false);

            // Props multi-material
            BuildPropPrefab("PF_Backpack.prefab", "Prop_Backpack.asset", new[] { matBackpack, matRubber, matBrass });
            BuildPropPrefab("PF_PocketMirror.prefab", "Prop_PocketMirror.asset", new[] { matChrome, matMirror });
            BuildPropPrefab("PF_Camcorder.prefab", "Prop_Camcorder.asset", new[] { matMetal, matScreen, matChrome, matTaillight });
            BuildPropPrefab("PF_Sahuaro.prefab", "Prop_Sahuaro.asset", new[] { matFlora }, true, new Vector3(0.45f, 4.2f, 0.45f), new Vector3(0, 2.1f, 0));
            BuildPropPrefab("PF_MezquiteTree.prefab", "Prop_MezquiteTree.asset", new[] { matWood, matFlora }, true, new Vector3(1.5f, 3.0f, 1.5f), new Vector3(0, 1.5f, 0));
            BuildPropPrefab("PF_DesertBush.prefab", "Prop_DesertBush.asset", new[] { matFlora });
            BuildPropPrefab("PF_DesertRock.prefab", "Prop_DesertRock.asset", new[] { matSand }, true, new Vector3(1.4f, 0.8f, 1.1f), new Vector3(0, 0.4f, 0));
            BuildPropPrefab("PF_FuelDrum.prefab", "Prop_FuelDrum.asset", new[] { matCapRed, matMetal }, true, new Vector3(0.62f, 0.90f, 0.62f), new Vector3(0, 0.45f, 0));
            BuildPropPrefab("PF_UtilityPole.prefab", "Prop_UtilityPole.asset", new[] { matWood, matChrome }, true, new Vector3(0.32f, 7.0f, 0.32f), new Vector3(0, 3.5f, 0));
            BuildPropPrefab("PF_FenceSegment.prefab", "Prop_FenceSegment.asset", new[] { matWood }, true, new Vector3(4.0f, 1.2f, 0.15f), new Vector3(0, 0.6f, 0));
            BuildPropPrefab("PF_MesaHill.prefab", "Prop_MesaHill.asset", new[] { matMesa });
            BuildPropPrefab("PF_MountainRidge.prefab", "Prop_MountainRidge.asset", new[] { matMtn });

            BuildBusIntactPrefab(matBusBody, matRubber, matChrome, matHeadlight, matTaillight, matBusGlass, matBusInt);
            BuildBusWreckedPrefab(matBusBody, matRubber, matChrome, matHeadlight, matTaillight, matBusGlass, matBusInt);
            BuildGasStationPrefab(matGas, matMetal, matChrome, matHeadlight, matRubber, matScreen);
            BuildDanzanteStatuePrefab(matDanzante, matDeerBone, matCapRed, matCream, matEyes);
        }

        private static void BuildCharacterPrefab(
            string prefabName,
            float height,
            bool isSeated,
            bool hasBraids,
            bool hasCap,
            bool hasGlasses,
            bool hasBackpack,
            Material matShirt,
            Material matPantsOrSkirt,
            Material matHair,
            Material matSkin,
            Material matEye,
            Material matRubber,
            Material matCream,
            Material matCap,
            Material matMetal,
            Material matGlass,
            Material matBackpack,
            Material matBrass,
            bool wearsSkirt,
            bool isAdultMama = false)
        {
            GameObject root = new GameObject(Path.GetFileNameWithoutExtension(prefabName));
            float scale = height / 1.35f;

            GameObject visualRoot = new GameObject("VisualRoot");
            visualRoot.transform.SetParent(root.transform, false);
            visualRoot.transform.localScale = Vector3.one * scale;

            GameObject pelvis = new GameObject("Bone_Pelvis");
            pelvis.transform.SetParent(visualRoot.transform, false);
            pelvis.transform.localPosition = new Vector3(0f, isSeated ? 0.05f : 0.58f, 0f);
            AttachMesh(pelvis, "Part_Pelvis.asset", matPantsOrSkirt);

            if (wearsSkirt)
            {
                GameObject skirt = InstantiateMeshAsset("Part_Skirt.asset", pelvis.transform, matPantsOrSkirt);
                skirt.name = "Mesh_Skirt";
            }

            // Torso y hombros
            GameObject torso = new GameObject("Bone_Torso");
            torso.transform.SetParent(pelvis.transform, false);
            torso.transform.localPosition = new Vector3(0f, 0.07f, 0f);
            AttachMesh(torso, isAdultMama ? "Part_TorsoMama.asset" : "Part_TorsoChild.asset", matShirt, matCream);

            if (hasBackpack && !isSeated)
            {
                GameObject bag = InstantiateMeshAsset("Part_BackpackWear.asset", torso.transform, matBackpack, matBrass);
                bag.name = "Prop_BackpackWear";
            }

            // Cabeza + rostro + cabello + accesorios
            GameObject head = new GameObject("Bone_Head");
            head.transform.SetParent(torso.transform, false);
            head.transform.localPosition = new Vector3(0f, isAdultMama ? 0.45f : 0.41f, 0f);
            AttachMesh(head, "Part_HeadBase.asset", matSkin, matHair, matEye);

            if (hasBraids)
            {
                GameObject braids = InstantiateMeshAsset("Part_Braids.asset", head.transform, matHair, matShirt);
                braids.name = "Mesh_Braids";
            }
            if (hasCap)
            {
                GameObject cap = InstantiateMeshAsset("Part_Cap.asset", head.transform, matCap);
                cap.name = "Mesh_Cap";
            }
            if (hasGlasses)
            {
                GameObject glasses = InstantiateMeshAsset("Part_Glasses.asset", head.transform, matMetal, matGlass);
                glasses.name = "Mesh_Glasses";
            }

            // Brazos y antebrazos articulados
            GameObject armL = new GameObject("Bone_ArmL");
            armL.transform.SetParent(torso.transform, false);
            armL.transform.localPosition = new Vector3(-0.18f, isAdultMama ? 0.39f : 0.35f, 0f);
            AttachMesh(armL, "Part_ArmUpper.asset", matShirt);

            GameObject forearmL = new GameObject("Bone_ForearmL");
            forearmL.transform.SetParent(armL.transform, false);
            forearmL.transform.localPosition = new Vector3(0f, -0.21f, 0f);
            AttachMesh(forearmL, "Part_ForearmHand.asset", isAdultMama ? matSkin : matShirt, matSkin);

            GameObject armR = new GameObject("Bone_ArmR");
            armR.transform.SetParent(torso.transform, false);
            armR.transform.localPosition = new Vector3(0.18f, isAdultMama ? 0.39f : 0.35f, 0f);
            AttachMesh(armR, "Part_ArmUpper.asset", matShirt);

            GameObject forearmR = new GameObject("Bone_ForearmR");
            forearmR.transform.SetParent(armR.transform, false);
            forearmR.transform.localPosition = new Vector3(0f, -0.21f, 0f);
            AttachMesh(forearmR, "Part_ForearmHand.asset", isAdultMama ? matSkin : matShirt, matSkin);

            // Socket exacto en la palma derecha para sostener objetos sin flotar
            GameObject handSocketR = new GameObject("HandSocket_R");
            handSocketR.transform.SetParent(forearmR.transform, false);
            handSocketR.transform.localPosition = new Vector3(0f, -0.20f, 0.025f);

            // Piernas, rodillas y zapatos articulados
            Material legUpperMat = wearsSkirt ? matSkin : matPantsOrSkirt;
            Material legLowerMat = wearsSkirt ? matSkin : matPantsOrSkirt;

            GameObject legL = new GameObject("Bone_LegL");
            legL.transform.SetParent(pelvis.transform, false);
            legL.transform.localPosition = new Vector3(-0.088f, 0.01f, 0f);
            AttachMesh(legL, "Part_Thigh.asset", legUpperMat);

            GameObject shinL = new GameObject("Bone_ShinL");
            shinL.transform.SetParent(legL.transform, false);
            shinL.transform.localPosition = new Vector3(0f, -0.26f, 0f);
            AttachMesh(shinL, "Part_Shin.asset", legLowerMat);

            GameObject shoeL = InstantiateMeshAsset("Part_Shoe.asset", shinL.transform, matRubber, matCream);
            shoeL.name = "Mesh_ShoeL";
            shoeL.transform.localPosition = new Vector3(0f, -0.26f, 0f);

            GameObject legR = new GameObject("Bone_LegR");
            legR.transform.SetParent(pelvis.transform, false);
            legR.transform.localPosition = new Vector3(0.088f, 0.01f, 0f);
            AttachMesh(legR, "Part_Thigh.asset", legUpperMat);

            GameObject shinR = new GameObject("Bone_ShinR");
            shinR.transform.SetParent(legR.transform, false);
            shinR.transform.localPosition = new Vector3(0f, -0.26f, 0f);
            AttachMesh(shinR, "Part_Shin.asset", legLowerMat);

            GameObject shoeR = InstantiateMeshAsset("Part_Shoe.asset", shinR.transform, matRubber, matCream);
            shoeR.name = "Mesh_ShoeR";
            shoeR.transform.localPosition = new Vector3(0f, -0.26f, 0f);

            if (isSeated)
            {
                legL.transform.localRotation = Quaternion.Euler(-84f, -3f, 0f);
                legR.transform.localRotation = Quaternion.Euler(-84f, 3f, 0f);
                shinL.transform.localRotation = Quaternion.Euler(84f, 0f, 0f);
                shinR.transform.localRotation = Quaternion.Euler(84f, 0f, 0f);
                armL.transform.localRotation = Quaternion.Euler(-22f, 0f, 5f);
                armR.transform.localRotation = Quaternion.Euler(-20f, 0f, -5f);
                forearmL.transform.localRotation = Quaternion.Euler(-42f, 8f, 0f);
                forearmR.transform.localRotation = Quaternion.Euler(-42f, -8f, 0f);
            }

            PS2CharacterAnimator anim = root.AddComponent<PS2CharacterAnimator>();
            anim.ConfigureRig(
                visualRoot.transform,
                pelvis.transform,
                torso.transform,
                head.transform,
                armL.transform,
                forearmL.transform,
                armR.transform,
                forearmR.transform,
                legL.transform,
                shinL.transform,
                legR.transform,
                shinR.transform);
            anim.SetState(isSeated ? PS2CharacterAnimator.AnimationState.Seated : PS2CharacterAnimator.AnimationState.Idle);

            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.height = height;
            col.radius = 0.26f;
            col.center = new Vector3(0f, isSeated ? 0.35f : height * 0.5f, 0f);

            SavePrefab(root, Path.Combine(PrefabsDir, prefabName));
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildPropPrefab(string prefabName, string assetName, Material[] mats, bool addCol = false, Vector3 colSize = default, Vector3 colCenter = default)
        {
            GameObject go = new GameObject(Path.GetFileNameWithoutExtension(prefabName));
            GameObject mesh = InstantiateMeshAsset(assetName, go.transform, mats);
            mesh.name = "Visual";
            if (addCol)
            {
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.size = colSize;
                bc.center = colCenter;
            }
            SavePrefab(go, Path.Combine(PrefabsDir, prefabName));
            UnityEngine.Object.DestroyImmediate(go);
        }

        private static void BuildBusIntactPrefab(
            Material matBody,
            Material matRubber,
            Material matChrome,
            Material matHeadlight,
            Material matTaillight,
            Material matGlass,
            Material matSeatVinyl)
        {
            GameObject root = new GameObject("PF_SchoolBus_Intact");
            GameObject body = InstantiateMeshAsset("SchoolBus_Intact.asset", root.transform,
                matBody, matRubber, matChrome, matHeadlight, matTaillight, matGlass);
            body.name = "Bus_Chassis";

            // BoxColliders sólidos en piso, techo, paredes y frente del autobús intacto
            AddBoxCol(root, "Col_Floor", new Vector3(0, 0.68f, 0), new Vector3(2.48f, 0.12f, 9.50f));
            AddBoxCol(root, "Col_Roof", new Vector3(0, 2.52f, -0.4f), new Vector3(2.44f, 0.14f, 8.60f));
            AddBoxCol(root, "Col_WallLeft", new Vector3(-1.24f, 1.65f, -0.4f), new Vector3(0.10f, 1.90f, 8.60f));
            AddBoxCol(root, "Col_WallRight", new Vector3(1.24f, 1.65f, -0.4f), new Vector3(0.10f, 1.90f, 8.60f));
            AddBoxCol(root, "Col_Front", new Vector3(0, 1.65f, 4.55f), new Vector3(2.40f, 1.90f, 0.25f));
            AddBoxCol(root, "Col_Rear", new Vector3(0, 1.65f, -4.68f), new Vector3(2.44f, 1.90f, 0.14f));

            Vector3[] wheelPos = {
                new Vector3(-1.18f, 0.46f, 3.2f), new Vector3(1.18f, 0.46f, 3.2f),
                new Vector3(-1.18f, 0.46f, -2.8f), new Vector3(1.18f, 0.46f, -2.8f)
            };
            for (int i = 0; i < wheelPos.Length; i++)
            {
                GameObject w = InstantiateMeshAsset("Prop_BusWheel.asset", root.transform, matRubber, matChrome);
                w.name = $"Wheel_{i}";
                w.transform.localPosition = wheelPos[i];
            }

            for (int r = 0; r < 6; r++)
            {
                float sz = -3.4f + r * 1.25f;
                GameObject seatL = InstantiateMeshAsset("Prop_BusSeat.asset", root.transform, matSeatVinyl, matChrome);
                seatL.name = $"Seat_L_{r}";
                seatL.transform.localPosition = new Vector3(-0.72f, 0.73f, sz);
                AddBoxCol(seatL, "Col_Cushion", new Vector3(0f, 0.24f, 0.02f), new Vector3(0.82f, 0.42f, 0.46f));
                AddBoxCol(seatL, "Col_Backrest", new Vector3(0f, 0.72f, -0.20f), new Vector3(0.82f, 0.64f, 0.14f));

                GameObject seatR = InstantiateMeshAsset("Prop_BusSeat.asset", root.transform, matSeatVinyl, matChrome);
                seatR.name = $"Seat_R_{r}";
                seatR.transform.localPosition = new Vector3(0.72f, 0.73f, sz);
                AddBoxCol(seatR, "Col_Cushion", new Vector3(0f, 0.24f, 0.02f), new Vector3(0.82f, 0.42f, 0.46f));
                AddBoxCol(seatR, "Col_Backrest", new Vector3(0f, 0.72f, -0.20f), new Vector3(0.82f, 0.64f, 0.14f));
            }

            GameObject driverSeat = InstantiateMeshAsset("Prop_BusSeat.asset", root.transform, matSeatVinyl, matChrome);
            driverSeat.name = "Driver_Seat";
            driverSeat.transform.localPosition = new Vector3(-0.65f, 0.73f, 3.55f);
            driverSeat.transform.localScale = new Vector3(0.65f, 1f, 1f);
            AddBoxCol(driverSeat, "Col_Cushion", new Vector3(0f, 0.24f, 0f), new Vector3(0.70f, 0.44f, 0.48f));

            SavePrefab(root, Path.Combine(PrefabsDir, "PF_SchoolBus_Intact.prefab"));
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildBusWreckedPrefab(
            Material matBody,
            Material matRubber,
            Material matChrome,
            Material matHeadlight,
            Material matTaillight,
            Material matGlass,
            Material matSeatVinyl)
        {
            GameObject root = new GameObject("PF_SchoolBus_Wrecked");
            GameObject body = InstantiateMeshAsset("SchoolBus_Wrecked.asset", root.transform,
                matBody, matRubber, matChrome, matHeadlight, matTaillight, matGlass);
            body.name = "BusWreck_Chassis";

            AddBoxCol(root, "Col_Floor", new Vector3(0, 0.68f, 0), new Vector3(2.50f, 0.12f, 9.40f));
            AddBoxCol(root, "Col_Roof", new Vector3(0, 2.51f, 0), new Vector3(2.46f, 0.14f, 9.40f));
            AddBoxCol(root, "Col_WallLeft", new Vector3(-1.24f, 1.65f, 0), new Vector3(0.12f, 1.9f, 9.40f));
            AddBoxCol(root, "Col_WallRight", new Vector3(1.24f, 1.65f, 0), new Vector3(0.12f, 1.9f, 9.40f));
            AddBoxCol(root, "Col_Front", new Vector3(0, 1.65f, 4.65f), new Vector3(2.44f, 1.9f, 0.25f));
            AddBoxCol(root, "Col_Dashboard", new Vector3(-0.55f, 1.15f, 3.50f), new Vector3(1.05f, 0.70f, 0.55f));
            AddBoxCol(root, "Col_RearLeft", new Vector3(-0.88f, 1.65f, -4.68f), new Vector3(0.74f, 1.9f, 0.14f));
            AddBoxCol(root, "Col_RearRight", new Vector3(0.88f, 1.65f, -4.68f), new Vector3(0.74f, 1.9f, 0.14f));

            Vector3[] wheelPos = {
                new Vector3(-1.18f, 0.46f, 3.2f), new Vector3(1.18f, 0.46f, 3.2f),
                new Vector3(-1.18f, 0.46f, -2.8f), new Vector3(1.18f, 0.46f, -2.8f)
            };
            for (int i = 0; i < wheelPos.Length; i++)
            {
                GameObject w = InstantiateMeshAsset("Prop_BusWheel.asset", root.transform, matRubber, matChrome);
                w.name = $"Wheel_{i}";
                w.transform.localPosition = wheelPos[i];
                if (i == 1) w.transform.localRotation = Quaternion.Euler(0, 22f, -15f);
            }

            // Colliders compuestos por asiento (cojín + respaldo) ajustados a las bancas dejando pasillo amplio libre
            for (int r = 0; r < 5; r++)
            {
                float sz = -3.1f + r * 1.32f;
                GameObject seatL = InstantiateMeshAsset("Prop_BusSeat.asset", root.transform, matSeatVinyl, matChrome);
                seatL.name = $"WreckSeat_L_{r}";
                seatL.transform.localPosition = new Vector3(-0.92f, 0.73f, sz);
                seatL.transform.localRotation = Quaternion.Euler(r % 2 == 0 ? 10f : -12f, r == 2 ? 6f : -4f, 4f);
                AddBoxCol(seatL, "Col_Cushion", new Vector3(0f, 0.24f, 0.02f), new Vector3(0.72f, 0.42f, 0.46f));
                AddBoxCol(seatL, "Col_Backrest", new Vector3(0f, 0.72f, -0.20f), new Vector3(0.72f, 0.64f, 0.14f));

                GameObject seatR = InstantiateMeshAsset("Prop_BusSeat.asset", root.transform, matSeatVinyl, matChrome);
                seatR.name = $"WreckSeat_R_{r}";
                seatR.transform.localPosition = new Vector3(0.92f, 0.73f, sz + 0.12f);
                seatR.transform.localRotation = Quaternion.Euler(r % 2 == 0 ? -8f : 12f, r == 1 ? -6f : 4f, -4f);
                AddBoxCol(seatR, "Col_Cushion", new Vector3(0f, 0.24f, 0.02f), new Vector3(0.72f, 0.42f, 0.46f));
                AddBoxCol(seatR, "Col_Backrest", new Vector3(0f, 0.72f, -0.20f), new Vector3(0.72f, 0.64f, 0.14f));
            }

            for (int g = 0; g < 7; g++)
            {
                GameObject shard = InstantiateMeshAsset("Prop_GlassShard.asset", root.transform, matGlass);
                shard.name = $"GlassShard_{g}";
                shard.transform.localPosition = new Vector3((g % 2 == 0 ? -0.15f : 0.18f), 0.74f, -3.5f + g * 1.05f);
                shard.transform.localRotation = Quaternion.Euler(0, g * 43f, 0);
            }

            SavePrefab(root, Path.Combine(PrefabsDir, "PF_SchoolBus_Wrecked.prefab"));
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildGasStationPrefab(Material matGas, Material matMetal, Material matChrome, Material matGlow, Material matRubber, Material matScreen)
        {
            GameObject root = new GameObject("PF_GasStation_Sonora");
            GameObject station = InstantiateMeshAsset("GasStation_Sonora.asset", root.transform,
                matGas, matMetal, matChrome, matGlow);
            station.name = "GasStation_Structure";

            AddBoxCol(root, "Col_Booth", new Vector3(0, 1.75f, -2.2f), new Vector3(6.8f, 3.4f, 3.2f));
            AddBoxCol(root, "Col_PillarL", new Vector3(-3.6f, 2.0f, 1.6f), new Vector3(0.7f, 4.0f, 0.7f));
            AddBoxCol(root, "Col_PillarR", new Vector3(3.6f, 2.0f, 1.6f), new Vector3(0.7f, 4.0f, 0.7f));
            AddBoxCol(root, "Col_Sign", new Vector3(-5.8f, 2.5f, 3.4f), new Vector3(0.4f, 5.0f, 0.4f));

            for (int i = 0; i < 2; i++)
            {
                float px = i == 0 ? -1.4f : 1.4f;
                GameObject pump = InstantiateMeshAsset("Prop_FuelPump.asset", root.transform, matGas, matRubber, matChrome, matScreen);
                pump.name = $"FuelPump_{i + 1}";
                pump.transform.localPosition = new Vector3(px, 0.33f, 1.6f);
                BoxCollider bc = pump.AddComponent<BoxCollider>();
                bc.center = new Vector3(0, 0.8f, 0);
                bc.size = new Vector3(0.75f, 1.6f, 0.55f);
            }

            GameObject lightGo = new GameObject("Canopy_FluorescentLight");
            lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.localPosition = new Vector3(0, 3.9f, 1.6f);
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(0.84f, 0.92f, 0.96f);
            l.range = 20f;
            l.intensity = 2.0f;

            SavePrefab(root, Path.Combine(PrefabsDir, "PF_GasStation_Sonora.prefab"));
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildDanzanteStatuePrefab(Material matStone, Material matDeerBone, Material matRedRibbon, Material matTenabaris, Material matEyes)
        {
            GameObject root = new GameObject("PF_DanzanteYaqui_Statue");
            GameObject statue = InstantiateMeshAsset("DanzanteYaqui_Statue.asset", root.transform,
                matStone, matDeerBone, matRedRibbon, matTenabaris);
            statue.name = "Danzante_Body";

            GameObject eyes = InstantiateMeshAsset("DanzanteYaqui_Eyes.asset", root.transform, matEyes);
            eyes.name = "Danzante_Eyes";

            GameObject eyeLightGo = new GameObject("Danzante_EyesGlowLight");
            eyeLightGo.transform.SetParent(root.transform, false);
            eyeLightGo.transform.localPosition = new Vector3(0, 3.46f, 0.34f);
            Light eyeLight = eyeLightGo.AddComponent<Light>();
            eyeLight.type = LightType.Point;
            eyeLight.color = new Color(0.85f, 0.06f, 0.04f);
            eyeLight.range = 3.2f;
            eyeLight.intensity = 0f;
            eyeLight.enabled = false;

            AddBoxCol(root, "Col_Pedestal", new Vector3(0, 0.6f, 0), new Vector3(2.6f, 1.2f, 2.6f));
            AddBoxCol(root, "Col_StatueBody", new Vector3(0, 2.6f, 0.05f), new Vector3(1.1f, 2.8f, 1.1f));

            SavePrefab(root, Path.Combine(PrefabsDir, "PF_DanzanteYaqui_Statue.prefab"));
            UnityEngine.Object.DestroyImmediate(root);
        }

        #endregion

        #region ESCENA 1 — CASA DE GUSTAVO

        public static void BuildCasaScene()
        {
            Debug.Log("[MUUKIA Prologue Builder] Construyendo Escena 1: Casa de Gustavo...");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Material matAdobe = LoadMat("M_HouseAdobe.mat");
            Material matTile = LoadMat("M_TalaveraTile.mat");
            Material matFloorTile = LoadMat("M_FloorTile.mat");
            Material matWood = LoadMat("M_RusticWood.mat");
            Material matPhoto = LoadMat("M_FamilyPhoto.mat");
            Material matSand = LoadMat("M_SonoraSand.mat");
            Material matFabric = LoadMat("M_FabricSofa.mat");
            Material matCream = LoadMat("M_CottonCream.mat");
            Material matCurtain = LoadMat("M_CurtainCloth.mat");
            Material matMetal = LoadMat("M_MetalDark.mat");
            Material matChrome = LoadMat("M_ChromeTrim.mat");
            Material matBrass = LoadMat("M_BrassGold.mat");
            Material matScreen = LoadMat("M_ScreenCRT.mat");
            Material matGlass = LoadMat("M_BusGlass.mat");
            Material matGlow = LoadMat("M_HeadlightGlow.mat");
            Material matRubber = LoadMat("M_DarkRubber.mat");

            // Atmósfera cálida de recuerdo de infancia por la mañana en Sonora
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.74f, 0.68f, 0.56f);
            RenderSettings.ambientEquatorColor = new Color(0.54f, 0.46f, 0.38f);
            RenderSettings.ambientGroundColor = new Color(0.30f, 0.24f, 0.18f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.78f, 0.72f, 0.60f);
            RenderSettings.fogDensity = 0.003f;

            // Sol cálido matutino entrando por las ventanas
            GameObject sunGo = new GameObject("Morning_SunLight");
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.92f, 0.76f);
            sun.intensity = 1.55f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(34f, -35f, 0f);

            // Arquitectura habitable completa: Sala, Comedor, Cocina y Pasillo (10m x 12m)
            GameObject houseArch = new GameObject("Casa_Gustavo_Arquitectura");
            // Suelo interior de loseta saltillo (contrasta con muebles de madera)
            CreateWallOrFloor("Floor_House", houseArch.transform, new Vector3(0, -0.05f, 0.5f), new Vector3(10.2f, 0.10f, 12.2f), matFloorTile);
            // Techo con vigas y lámparas colgantes
            CreateWallOrFloor("Ceiling_House", houseArch.transform, new Vector3(0, 3.15f, 0.5f), new Vector3(10.2f, 0.12f, 12.2f), matAdobe);
            for (int v = -4; v <= 5; v += 2)
                CreateWallOrFloor($"Viga_{v}", houseArch.transform, new Vector3(0, 3.02f, v), new Vector3(9.8f, 0.14f, 0.18f), matWood);

            // Zócalos de madera para enmarcar muros y piso con coherencia arquitectónica
            CreateWallOrFloor("Zocalo_Back", houseArch.transform, new Vector3(0, 0.06f, 6.37f), new Vector3(9.8f, 0.12f, 0.04f), matWood);
            CreateWallOrFloor("Zocalo_Left_S", houseArch.transform, new Vector3(-4.87f, 0.06f, -1.75f), new Vector3(0.04f, 0.12f, 7.5f), matWood);
            CreateWallOrFloor("Zocalo_Left_N", houseArch.transform, new Vector3(-4.87f, 0.06f, 4.25f), new Vector3(0.04f, 0.12f, 4.5f), matWood);
            CreateWallOrFloor("Zocalo_Right", houseArch.transform, new Vector3(4.87f, 0.06f, 0.5f), new Vector3(0.04f, 0.12f, 12.0f), matWood);

            // Pared Izquierda (X = -5) con vano de ventana en la Sala
            CreateWallOrFloor("Wall_Left_South", houseArch.transform, new Vector3(-5f, 1.55f, -3.5f), new Vector3(0.24f, 3.1f, 4.0f), matAdobe);
            CreateWallOrFloor("Wall_Left_WinBot", houseArch.transform, new Vector3(-5f, 0.45f, -0.5f), new Vector3(0.24f, 0.9f, 2.0f), matAdobe);
            CreateWallOrFloor("Wall_Left_WinTop", houseArch.transform, new Vector3(-5f, 2.70f, -0.5f), new Vector3(0.24f, 0.8f, 2.0f), matAdobe);
            CreateWallOrFloor("Wall_Left_North", houseArch.transform, new Vector3(-5f, 1.55f, 3.5f), new Vector3(0.24f, 3.1f, 6.0f), matAdobe);

            // Pared Derecha (X = +5) con vano de ventana del Comedor
            CreateWallOrFloor("Wall_Right_South", houseArch.transform, new Vector3(5f, 1.55f, -3.5f), new Vector3(0.24f, 3.1f, 4.0f), matAdobe);
            CreateWallOrFloor("Wall_Right_WinBot", houseArch.transform, new Vector3(5f, 0.45f, 0.0f), new Vector3(0.24f, 0.9f, 3.0f), matAdobe);
            CreateWallOrFloor("Wall_Right_WinTop", houseArch.transform, new Vector3(5f, 2.70f, 0.0f), new Vector3(0.24f, 0.8f, 3.0f), matAdobe);
            CreateWallOrFloor("Wall_Right_North", houseArch.transform, new Vector3(5f, 1.55f, 4.0f), new Vector3(0.24f, 3.1f, 5.0f), matAdobe);

            // Pared Trasera (Z = +6.5) - Cocina con franja de Talavera
            CreateWallOrFloor("Wall_Back", houseArch.transform, new Vector3(0, 1.55f, 6.5f), new Vector3(10.2f, 3.1f, 0.24f), matAdobe);
            CreateWallOrFloor("Kitchen_TalaveraBack", houseArch.transform, new Vector3(2.2f, 1.35f, 6.35f), new Vector3(4.2f, 1.2f, 0.04f), matTile);

            // Pared Frontal (Z = -5.5) con vano de la Puerta Principal en X = 0 (ancho 1.3m)
            CreateWallOrFloor("Wall_Front_Left", houseArch.transform, new Vector3(-2.85f, 1.55f, -5.5f), new Vector3(4.5f, 3.1f, 0.24f), matAdobe);
            CreateWallOrFloor("Wall_Front_Right", houseArch.transform, new Vector3(2.85f, 1.55f, -5.5f), new Vector3(4.5f, 3.1f, 0.24f), matAdobe);
            CreateWallOrFloor("Wall_Front_Lintel", houseArch.transform, new Vector3(0f, 2.68f, -5.5f), new Vector3(1.4f, 0.84f, 0.24f), matAdobe);

            // División interior entre Pasillo (izquierda Z>1.2) y Cocina/Comedor (arco amplio transitable)
            CreateWallOrFloor("Div_Pasillo_Wall", houseArch.transform, new Vector3(-1.4f, 1.55f, 4.2f), new Vector3(0.20f, 3.1f, 4.4f), matAdobe);
            CreateWallOrFloor("Div_Sala_HalfWall", houseArch.transform, new Vector3(-3.2f, 1.55f, 1.6f), new Vector3(3.4f, 3.1f, 0.20f), matAdobe);

            // Marcos con cristal transparente y cortinas reales en ventanas
            GameObject winFrameL = InstantiateMeshAsset("Prop_WindowFrame.asset", houseArch.transform, matWood, matCurtain, matGlass);
            winFrameL.name = "Ventana_Sala_Marco";
            winFrameL.transform.localPosition = new Vector3(-5f, 1.60f, -0.5f);
            winFrameL.transform.localRotation = Quaternion.Euler(0, 90f, 0);

            GameObject winFrameR = InstantiateMeshAsset("Prop_WindowFrame.asset", houseArch.transform, matWood, matCurtain, matGlass);
            winFrameR.name = "Ventana_Comedor_Marco";
            winFrameR.transform.localPosition = new Vector3(5f, 1.60f, 0.0f);
            winFrameR.transform.localRotation = Quaternion.Euler(0, -90f, 0);
            winFrameR.transform.localScale = new Vector3(1.42f, 1f, 1f);

            // Lámparas colgantes sobre sala y comedor
            GameObject lampSala = InstantiateMeshAsset("Prop_PendantLamp.asset", houseArch.transform, matMetal, matBrass, matGlow);
            lampSala.name = "Lampara_Sala";
            lampSala.transform.localPosition = new Vector3(-2.5f, 2.68f, -2.5f);

            GameObject lampComedor = InstantiateMeshAsset("Prop_PendantLamp.asset", houseArch.transform, matMetal, matBrass, matGlow);
            lampComedor.name = "Lampara_Comedor";
            lampComedor.transform.localPosition = new Vector3(2.4f, 2.68f, 0.6f);

            // Patio exterior soleado COMPLETAMENTE CERRADO (barda de adobe, calle, casa vecina y cerros de Sonora)
            CreateWallOrFloor("Exterior_YardGround", houseArch.transform, new Vector3(0, -0.12f, -4f), new Vector3(95f, 0.1f, 95f), matSand);
            CreateWallOrFloor("Exterior_Street", houseArch.transform, new Vector3(0, -0.09f, -18f), new Vector3(95f, 0.08f, 9f), LoadMat("M_SonoraRoad.mat"));
            CreateWallOrFloor("Barda_Patio_Left", houseArch.transform, new Vector3(-11f, 1.0f, -4f), new Vector3(0.3f, 2.1f, 24f), matAdobe);
            CreateWallOrFloor("Barda_Patio_Right", houseArch.transform, new Vector3(11f, 1.0f, -4f), new Vector3(0.3f, 2.1f, 24f), matAdobe);
            CreateWallOrFloor("Barda_Patio_Back", houseArch.transform, new Vector3(0, 1.0f, 8.5f), new Vector3(22.5f, 2.1f, 0.3f), matAdobe);

            // Casas vecinas y cerros de Sonora visibles desde las ventanas
            Material[] neighborMats = { matAdobe, matWood, matRubber };
            GameObject neighborH1 = InstantiateMeshAsset("Prop_NeighborHouse.asset", houseArch.transform, neighborMats);
            neighborH1.name = "Casa_Vecina_Izquierda";
            neighborH1.transform.localPosition = new Vector3(-18f, 0, -2f);
            neighborH1.transform.localRotation = Quaternion.Euler(0, 90f, 0);

            GameObject neighborH2 = InstantiateMeshAsset("Prop_NeighborHouse.asset", houseArch.transform, neighborMats);
            neighborH2.name = "Casa_Vecina_Derecha";
            neighborH2.transform.localPosition = new Vector3(18f, 0, 1f);
            neighborH2.transform.localRotation = Quaternion.Euler(0, -90f, 0);

            GameObject neighborH3 = InstantiateMeshAsset("Prop_NeighborHouse.asset", houseArch.transform, neighborMats);
            neighborH3.name = "Casa_Vecina_Enfrente";
            neighborH3.transform.localPosition = new Vector3(-2f, 0, -28f);

            InstantiatePrefab("PF_Sahuaro.prefab", new Vector3(-8.5f, 0, -10f), Quaternion.identity, houseArch.transform);
            InstantiatePrefab("PF_MezquiteTree.prefab", new Vector3(7.5f, 0, -9f), Quaternion.identity, houseArch.transform);
            InstantiatePrefab("PF_MesaHill.prefab", new Vector3(-42f, -0.5f, -32f), Quaternion.Euler(0, 25f, 0), houseArch.transform);
            InstantiatePrefab("PF_MesaHill.prefab", new Vector3(45f, -0.5f, -35f), Quaternion.Euler(0, -35f, 0), houseArch.transform);
            InstantiatePrefab("PF_MountainRidge.prefab", new Vector3(0, -1f, -68f), Quaternion.identity, houseArch.transform);

            // Luces interiores cálidas alineadas con las lámparas y entradas de luz
            CreatePointLight("Light_Sala", new Vector3(-2.5f, 2.48f, -2.5f), new Color(1f, 0.90f, 0.72f), 10f, 1.35f);
            CreatePointLight("Light_Comedor", new Vector3(2.4f, 2.48f, 0.6f), new Color(1f, 0.92f, 0.76f), 11f, 1.45f);
            CreatePointLight("Light_Cocina", new Vector3(2.4f, 2.65f, 4.8f), new Color(1f, 0.94f, 0.82f), 9f, 1.15f);
            CreatePointLight("Light_Pasillo", new Vector3(-3.0f, 2.65f, 4.2f), new Color(1f, 0.88f, 0.70f), 8f, 0.95f);

            // Mobiliario: SALA (lado izquierdo frontal)
            GameObject sofa = InstantiateMeshAsset("Prop_Sofa.asset", null, matWood, matFabric, matCream);
            sofa.name = "Sala_Sofa";
            sofa.transform.position = new Vector3(-3.8f, 0f, -2.5f);
            sofa.transform.rotation = Quaternion.Euler(0, 90f, 0);
            AddBoxCol(sofa, "Col", new Vector3(0, 0.45f, 0), new Vector3(2.15f, 0.9f, 0.9f));

            GameObject coffeeTable = InstantiateMeshAsset("Prop_CoffeeTable.asset", null, matWood, matMetal);
            coffeeTable.name = "Sala_MesaCentro";
            coffeeTable.transform.position = new Vector3(-2.2f, 0f, -2.5f);
            AddBoxCol(coffeeTable, "Col", new Vector3(0, 0.22f, 0), new Vector3(1.05f, 0.44f, 0.62f));

            // Alfombra tejida en la sala para mayor calidez doméstica
            CreateWallOrFloor("Sala_Alfombra", houseArch.transform, new Vector3(-2.6f, 0.005f, -2.5f), new Vector3(2.4f, 0.01f, 3.0f), LoadMat("M_RugHome.mat"));

            // Mueble credenza debajo del televisor (evita TV flotante)
            GameObject tvStand = InstantiateMeshAsset("Prop_TVStand.asset", null, matWood, matBrass);
            tvStand.name = "Sala_MuebleTV";
            tvStand.transform.position = new Vector3(-2.5f, 0f, -4.7f);
            AddBoxCol(tvStand, "Col", new Vector3(0, 0.27f, 0), new Vector3(1.20f, 0.55f, 0.60f));

            GameObject tv = InstantiateMeshAsset("Prop_TVRetro.asset", null, matWood, matScreen, matMetal, matChrome);
            tv.name = "Sala_Televisor";
            tv.transform.position = new Vector3(-2.5f, 0.545f, -4.7f);
            AddBoxCol(tv, "Col", new Vector3(0, 0.28f, 0), new Vector3(0.8f, 0.58f, 0.50f));
            var tvClue = tv.AddComponent<PrologueInteractableClue>();
            SetClueProps(tvClue, "Televisor", "Presiona [E] para examinar televisor", false, "GUSTAVO",
                new[] { "Ayer vimos las noticias antes de dormir. Hoy por fin toca salir de excursión con los del salón." });

            // Mobiliario: COMEDOR (lado derecho central)
            GameObject diningTable = InstantiateMeshAsset("Prop_DiningTable.asset", null, matWood, matCream, matMetal);
            diningTable.name = "Comedor_Mesa";
            diningTable.transform.position = new Vector3(2.4f, 0f, 0.6f);
            AddBoxCol(diningTable, "Col", new Vector3(0, 0.4f, 0), new Vector3(1.75f, 0.82f, 1.08f));

            Vector3[] chairPos = {
                new Vector3(2.4f, 0, -0.15f), new Vector3(2.4f, 0, 1.35f),
                new Vector3(1.3f, 0, 0.6f), new Vector3(3.5f, 0, 0.6f)
            };
            float[] chairRot = { 0f, 180f, 90f, -90f };
            for (int c = 0; c < chairPos.Length; c++)
            {
                GameObject ch = InstantiateMeshAsset("Prop_WoodenChair.asset", null, matWood, matFabric);
                ch.name = $"Comedor_Silla_{c}";
                ch.transform.position = chairPos[c];
                ch.transform.rotation = Quaternion.Euler(0, chairRot[c], 0);
                AddBoxCol(ch, "Col", new Vector3(0, 0.45f, 0), new Vector3(0.45f, 0.9f, 0.45f));
            }

            // Fotografía familiar sobre la mesa de comedor
            GameObject photo = InstantiateMeshAsset("Prop_PhotoFrame.asset", null, matWood, matPhoto);
            photo.name = "Fotografia_Familiar";
            photo.transform.position = new Vector3(2.85f, 0.795f, 0.85f);
            photo.transform.rotation = Quaternion.Euler(0, -140f, 0);
            AddBoxCol(photo, "Col", new Vector3(0, 0.14f, 0), new Vector3(0.35f, 0.35f, 0.25f));
            var photoClue = photo.AddComponent<PrologueInteractableClue>();
            SetClueProps(photoClue, "Fotografía familiar", "Presiona [E] para mirar fotografía familiar", false, "GUSTAVO",
                new[] { "Mamá, Sofi y yo en la presa el verano pasado… Qué lejos parece todo cuando estás por salir." });

            // Mobiliario: COCINA (fondo derecho)
            GameObject kitchen = InstantiateMeshAsset("Prop_KitchenCounter.asset", null, matAdobe, matWood, matTile, matChrome);
            kitchen.name = "Cocina_Barra";
            kitchen.transform.position = new Vector3(2.3f, 0f, 5.85f);
            kitchen.transform.rotation = Quaternion.Euler(0, 180f, 0);
            AddBoxCol(kitchen, "Col", new Vector3(0, 0.5f, 0), new Vector3(2.65f, 1.0f, 0.75f));

            GameObject fridge = InstantiateMeshAsset("Prop_FridgeRetro.asset", null, LoadMat("M_FridgeWhite.mat"), matChrome, matRubber);
            fridge.name = "Cocina_Refrigerador";
            fridge.transform.position = new Vector3(4.35f, 0f, 5.75f);
            fridge.transform.rotation = Quaternion.Euler(0, 180f, 0);
            AddBoxCol(fridge, "Col", new Vector3(0, 0.85f, 0), new Vector3(0.84f, 1.72f, 0.78f));

            GameObject clayPot = InstantiateMeshAsset("Prop_ClayPot.asset", null, matFloorTile, matCream);
            clayPot.name = "Cocina_OllaBarro";
            clayPot.transform.position = new Vector3(1.55f, 0.90f, 5.80f);
            AddBoxCol(clayPot, "Col", new Vector3(0, 0.18f, 0), new Vector3(0.4f, 0.4f, 0.4f));
            var potClue = clayPot.AddComponent<PrologueInteractableClue>();
            SetClueProps(potClue, "Olla de barro y lonche", "Presiona [E] para revisar el desayuno", false, "GUSTAVO",
                new[] { "Mamá se levantó desde muy temprano para hacernos burritos y agua fresca para el camión." });

            // Puerta del PASILLO con marco fijo y bisagra real en el borde izquierdo
            GameObject roomDoor1 = BuildHingedDoor("Pasillo_PuertaCuarto", new Vector3(-3.2f, 0f, 6.32f), matWood, matBrass, matGlass, out Transform roomDoorHinge);
            var roomClue = roomDoorHinge.gameObject.AddComponent<PrologueInteractableClue>();
            SetClueProps(roomClue, "Cuarto de Gustavo", "Presiona [E] para revisar tu cuarto", false, "GUSTAVO",
                new[] { "Ya saqué todo de mi cuarto, el camión pasa en unos minutos." });
            SerializedObject rdso = new SerializedObject(roomClue);
            rdso.FindProperty("optionalHingeDoorPivot").objectReferenceValue = roomDoorHinge;
            rdso.FindProperty("optionalDoorSwingAngle").floatValue = -22f;
            rdso.ApplyModifiedProperties();

            // OBJETO CLAVE 1: Mochila de Gustavo con Espejo Portátil en la mesita de centro
            GameObject gustavoBag = InstantiatePrefab("PF_Backpack.prefab", new Vector3(-2.15f, 0.425f, -2.45f), Quaternion.Euler(0, 35f, 0));
            gustavoBag.name = "Mochila_Gustavo";
            AddBoxCol(gustavoBag, "Col", new Vector3(0, 0.25f, 0), new Vector3(0.55f, 0.55f, 0.45f));
            var bagClue = gustavoBag.AddComponent<PrologueInteractableClue>();
            SetClueProps(bagClue, "Mochila de Gustavo", "Presiona [E] para revisar tu mochila", false, "", null);

            GameObject mirrorInBag = InstantiatePrefab("PF_PocketMirror.prefab", new Vector3(-2.02f, 0.455f, -2.35f), Quaternion.Euler(-15f, 20f, 0f));
            mirrorInBag.name = "Espejo_Portatil_Mochila";

            // Mochila de Sofi junto a la puerta
            GameObject sofiBag = InstantiatePrefab("PF_Backpack.prefab", new Vector3(1.1f, 0f, -4.8f), Quaternion.Euler(0, -25f, 0));
            sofiBag.name = "Mochila_Sofi";
            sofiBag.transform.localScale = Vector3.one * 0.82f;
            AddBoxCol(sofiBag, "Col", new Vector3(0, 0.22f, 0), new Vector3(0.45f, 0.45f, 0.4f));
            var sofiBagClue = sofiBag.AddComponent<PrologueInteractableClue>();
            SetClueProps(sofiBagClue, "Bolsita de Sofi", "Presiona [E] para ver la mochila de Sofi", false, "GUSTAVO",
                new[] { "Sofi ya dejó lista su mochila junto a la puerta desde anoche." });

            // PERSONAJES ARTICULADOS: Mamá y Sofi
            GameObject mother = InstantiatePrefab("PF_Mama_Casa.prefab", new Vector3(2.0f, 0f, 2.6f), Quaternion.Euler(0, -145f, 0));
            mother.name = "Mama_NPC";
            PS2CharacterAnimator motherAnim = mother.GetComponent<PS2CharacterAnimator>();
            var motherClue = mother.AddComponent<PrologueInteractableClue>();
            SetClueProps(motherClue, "Mamá", "Presiona [E] para hablar con mamá", false, "", null);

            Transform motherHandSocket = mother.transform.Find("VisualRoot/Bone_Pelvis/Bone_Torso/Bone_ArmR/Bone_ForearmR/HandSocket_R");
            GameObject camcorderHeld = InstantiatePrefab("PF_Camcorder.prefab", new Vector3(0f, 0.01f, 0.02f), Quaternion.Euler(10f, 180f, 0f), motherHandSocket != null ? motherHandSocket : mother.transform);
            camcorderHeld.name = "Camcorder_EnMano";
            camcorderHeld.SetActive(false);

            GameObject sofi = InstantiatePrefab("PF_Sofi.prefab", new Vector3(0.85f, 0f, 0.45f), Quaternion.Euler(0, -135f, 0));
            sofi.name = "Sofi_NPC";
            PS2CharacterAnimator sofiAnim = sofi.GetComponent<PS2CharacterAnimator>();
            var sofiClue = sofi.AddComponent<PrologueInteractableClue>();
            SetClueProps(sofiClue, "Sofi", "Presiona [E] para hablar / entregar espejo a Sofi", false, "", null);

            Transform sofiHandSocket = sofi.transform.Find("VisualRoot/Bone_Pelvis/Bone_Torso/Bone_ArmR/Bone_ForearmR/HandSocket_R");
            GameObject mirrorHeld = InstantiatePrefab("PF_PocketMirror.prefab", Vector3.zero, Quaternion.Euler(-75f, 0f, 0f), sofiHandSocket != null ? sofiHandSocket : sofi.transform);
            mirrorHeld.name = "Espejo_EnMano";
            mirrorHeld.SetActive(false);

            // Puntos de movimiento de Sofi
            GameObject sofiNearPt = new GameObject("Point_SofiNearGustavo");
            sofiNearPt.transform.position = new Vector3(-0.35f, 0f, -1.5f);
            GameObject sofiExitPt = new GameObject("Point_SofiExitDoor");
            sofiExitPt.transform.position = new Vector3(0.75f, 0f, -4.45f);

            // OBJETO CLAVE 2: Puerta Principal de Salida con bisagra vertical real en el borde izquierdo
            GameObject exitDoor = BuildHingedDoor("Puerta_Principal_Salida", new Vector3(0f, 0f, -5.48f), matWood, matBrass, matGlass, out Transform frontDoorHinge);
            var exitDoorClue = frontDoorHinge.gameObject.AddComponent<PrologueInteractableClue>();
            SetClueProps(exitDoorClue, "Puerta Principal", "Presiona [E] para salir de casa", false, "", null);

            // Spawn del jugador y Jugador (escala infantil)
            GameObject spawnGo = new GameObject("Spawn_CasaGustavo");
            spawnGo.transform.position = new Vector3(-0.35f, 0.02f, -2.8f);
            spawnGo.transform.rotation = Quaternion.Euler(0, 18f, 0);
            SpawnPoint sp = spawnGo.AddComponent<SpawnPoint>();

            GameObject player = InstantiatePlayerAt(spawnGo.transform);
            PrologueFirstPersonHand playerHand = player.GetComponent<PrologueFirstPersonHand>();

            // Sistemas comunes + PrologueHouseController
            AudioClip clipBirds = LoadAudio("amb_morning_birds.wav");
            AudioClip clipZip = LoadAudio("sfx_backpack_zip.wav");
            AudioClip clipChime = LoadAudio("sfx_mirror_chime.wav");
            AudioClip clipDoor = LoadAudio("footstep_dirt.wav", true);

            GameObject sysRoot = BuildCommonPrologueSystems(sp, clipBirds, 0.50f, out _);
            PrologueHouseController houseCtrl = sysRoot.AddComponent<PrologueHouseController>();
            AudioSource sfx = sysRoot.AddComponent<AudioSource>();

            SerializedObject hso = new SerializedObject(houseCtrl);
            hso.FindProperty("motherTransform").objectReferenceValue = mother.transform;
            hso.FindProperty("motherAnimator").objectReferenceValue = motherAnim;
            hso.FindProperty("motherInteractable").objectReferenceValue = motherClue;
            hso.FindProperty("motherCamcorderHeldProp").objectReferenceValue = camcorderHeld;
            hso.FindProperty("sofiTransform").objectReferenceValue = sofi.transform;
            hso.FindProperty("sofiAnimator").objectReferenceValue = sofiAnim;
            hso.FindProperty("sofiNearGustavoPoint").objectReferenceValue = sofiNearPt.transform;
            hso.FindProperty("sofiExitDoorPoint").objectReferenceValue = sofiExitPt.transform;
            hso.FindProperty("backpackInteractable").objectReferenceValue = bagClue;
            hso.FindProperty("backpackMirrorProp").objectReferenceValue = mirrorInBag;
            hso.FindProperty("sofiMirrorHeldProp").objectReferenceValue = mirrorHeld;
            hso.FindProperty("sofiRightHandSocket").objectReferenceValue = sofiHandSocket;
            hso.FindProperty("sofiInteractable").objectReferenceValue = sofiClue;
            hso.FindProperty("frontExitDoor").objectReferenceValue = exitDoorClue;
            hso.FindProperty("frontDoorHingePivot").objectReferenceValue = frontDoorHinge;
            hso.FindProperty("playerHand").objectReferenceValue = playerHand;
            hso.FindProperty("sfxSource").objectReferenceValue = sfx;
            hso.FindProperty("backpackZipClip").objectReferenceValue = clipZip;
            hso.FindProperty("mirrorChimeClip").objectReferenceValue = clipChime;
            hso.FindProperty("doorOpenClip").objectReferenceValue = clipDoor;
            hso.FindProperty("nextBusSceneName").stringValue = "CH01_Prologo_Autobus";
            hso.ApplyModifiedProperties();

            EditorSceneManager.SaveScene(scene, SceneCasaPath);
        }

        #endregion

        #region ESCENA 2 — AUTOBÚS Y CARRETERA

        public static void BuildAutobusScene()
        {
            Debug.Log("[MUUKIA Prologue Builder] Construyendo Escena 2: Autobús y Carretera...");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Material matRoad = LoadMat("M_SonoraRoad.mat");
            Material matSand = LoadMat("M_SonoraSand.mat");

            // Iluminación cálida de tarde en carretera con bruma atmosférica que cierra el horizonte
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.66f, 0.56f, 0.44f);
            RenderSettings.ambientEquatorColor = new Color(0.46f, 0.36f, 0.28f);
            RenderSettings.ambientGroundColor = new Color(0.24f, 0.18f, 0.12f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.70f, 0.58f, 0.45f);
            RenderSettings.fogDensity = 0.007f;

            GameObject sunGo = new GameObject("Afternoon_SonoraSun");
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.88f, 0.70f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(28f, -42f, 0f);

            // Autobús Escolar 3D
            GameObject busRoot = InstantiatePrefab("PF_SchoolBus_Intact.prefab", Vector3.zero, Quaternion.identity);
            busRoot.name = "SchoolBus_Root";

            // Luz cálida sutil dentro del camión
            CreatePointLight("Bus_InteriorLight", new Vector3(0, 2.25f, 0.5f), new Color(1f, 0.90f, 0.74f), 9f, 0.8f, busRoot.transform);

            // Posiciones sentadas dentro del autobús (Gustavo a la izquierda junto a Sofi, altura de niño sobre cojín)
            GameObject seatedAnchor = new GameObject("Gustavo_SeatedAnchor");
            seatedAnchor.transform.SetParent(busRoot.transform, false);
            seatedAnchor.transform.localPosition = new Vector3(-0.88f, 0.80f, 0.43f);

            // Sofi justo al lado de Gustavo sentada limpiamente sobre el cojín (y=1.18, mirando adelante)
            GameObject sofi = InstantiatePrefab("PF_Sofi_Seated.prefab", new Vector3(-0.48f, 1.18f, 0.43f), Quaternion.Euler(0, 14f, 0), busRoot.transform);
            sofi.name = "Sofi_Seated";
            var sofiAnim = sofi.GetComponent<PS2CharacterAnimator>();
            sofiAnim.SetState(PS2CharacterAnimator.AnimationState.Seated);

            // Los 4 amigos diferenciados sentados sobre sus asientos mirando adelante/centro sin atravesar respaldos
            GameObject kike = InstantiatePrefab("PF_BusFriend_Kike.prefab", new Vector3(0.86f, 1.18f, 1.68f), Quaternion.Euler(0, -18f, 0), busRoot.transform);
            kike.name = "Friend_Kike";
            var kAnim = kike.GetComponent<PS2CharacterAnimator>();
            kAnim.SetState(PS2CharacterAnimator.AnimationState.Seated);

            GameObject carlitos = InstantiatePrefab("PF_BusFriend_Carlitos.prefab", new Vector3(0.54f, 1.18f, 0.43f), Quaternion.Euler(0, -22f, 0), busRoot.transform);
            carlitos.name = "Friend_Carlitos";
            var cAnim = carlitos.GetComponent<PS2CharacterAnimator>();
            cAnim.SetState(PS2CharacterAnimator.AnimationState.Seated);

            GameObject alexito = InstantiatePrefab("PF_BusFriend_Alexito.prefab", new Vector3(-0.74f, 1.18f, 1.68f), Quaternion.Euler(0, 15f, 0), busRoot.transform);
            alexito.name = "Friend_Alexito";
            var aAnim = alexito.GetComponent<PS2CharacterAnimator>();
            aAnim.SetState(PS2CharacterAnimator.AnimationState.Seated);

            GameObject juanda = InstantiatePrefab("PF_BusFriend_Juanda.prefab", new Vector3(0.82f, 1.18f, -0.82f), Quaternion.Euler(0, -12f, 0), busRoot.transform);
            juanda.name = "Friend_Juanda";
            var jAnim = juanda.GetComponent<PS2CharacterAnimator>();
            jAnim.SetState(PS2CharacterAnimator.AnimationState.Seated);

            // Conductor en su asiento al frente
            GameObject driver = InstantiatePrefab("PF_BusDriver.prefab", new Vector3(-0.65f, 1.20f, 3.62f), Quaternion.identity, busRoot.transform);
            driver.name = "BusDriver";
            driver.GetComponent<PS2CharacterAnimator>().SetState(PS2CharacterAnimator.AnimationState.Seated);

            // Paisaje Móvil de Carretera Rural de Sonora (8 segmentos x 40m = 320m con cierre total de horizonte)
            GameObject worldScroll = new GameObject("World_HighwayTreadmill");
            Transform[] segments = new Transform[8];
            for (int i = 0; i < 8; i++)
            {
                GameObject seg = new GameObject($"RoadSegment_{i}");
                seg.transform.SetParent(worldScroll.transform, false);
                seg.transform.localPosition = new Vector3(0, 0, i * 40f - 40f);

                // Carretera asfaltada + flancos amplios de desierto (220m de ancho)
                CreateWallOrFloor("Asphalt", seg.transform, Vector3.zero, new Vector3(9.5f, 0.1f, 40f), matRoad);
                CreateWallOrFloor("Desert_L", seg.transform, new Vector3(-60f, -0.15f, 0), new Vector3(110f, 0.1f, 40f), matSand);
                CreateWallOrFloor("Desert_R", seg.transform, new Vector3(60f, -0.15f, 0), new Vector3(110f, 0.1f, 40f), matSand);

                // Postes de luz y cercas en primer plano para sensación real de velocidad
                InstantiatePrefab("PF_UtilityPole.prefab", new Vector3(-7.2f, 0, 0), Quaternion.identity, seg.transform);
                InstantiatePrefab("PF_FenceSegment.prefab", new Vector3(6.8f, 0, -10f), Quaternion.Euler(0, 90f, 0), seg.transform);
                InstantiatePrefab("PF_FenceSegment.prefab", new Vector3(6.8f, 0, 10f), Quaternion.Euler(0, 90f, 0), seg.transform);

                // Flora y cerros en planos medio y fondo
                InstantiatePrefab("PF_Sahuaro.prefab", new Vector3(-11f - (i % 3) * 3f, 0, -10f), Quaternion.Euler(0, i * 47f, 0), seg.transform);
                InstantiatePrefab("PF_Sahuaro.prefab", new Vector3(12f + (i % 2) * 4f, 0, 8f), Quaternion.Euler(0, i * 83f, 0), seg.transform);
                InstantiatePrefab("PF_MezquiteTree.prefab", new Vector3(-16f, 0, 12f), Quaternion.Euler(0, i * 61f, 0), seg.transform);
                InstantiatePrefab("PF_DesertRock.prefab", new Vector3(9.2f, 0, -14f), Quaternion.Euler(0, i * 33f, 0), seg.transform);
                InstantiatePrefab("PF_MesaHill.prefab", new Vector3(-72f, -0.5f, 0), Quaternion.Euler(0, i * 50f, 0), seg.transform);
                InstantiatePrefab("PF_MesaHill.prefab", new Vector3(74f, -0.5f, 15f), Quaternion.Euler(0, i * 75f, 0), seg.transform);

                segments[i] = seg.transform;
            }

            // Cierre lejano de cordilleras abriendo el paso frontal de la carretera hacia el horizonte
            InstantiatePrefab("PF_MountainRidge.prefab", new Vector3(-92f, -1f, 245f), Quaternion.Euler(0, 22f, 0), worldScroll.transform);
            InstantiatePrefab("PF_MountainRidge.prefab", new Vector3(95f, -1f, 248f), Quaternion.Euler(0, -24f, 0), worldScroll.transform);
            InstantiatePrefab("PF_MountainRidge.prefab", new Vector3(0, -1f, -95f), Quaternion.Euler(0, 180f, 0), worldScroll.transform);

            // Grupo de Gasolinera + Danzante para la vista lejana en ruta
            GameObject roadsideGroup = new GameObject("Roadside_GasStationAndStatue");
            roadsideGroup.transform.SetParent(worldScroll.transform, false);
            InstantiatePrefab("PF_GasStation_Sonora.prefab", new Vector3(0, 0, 0), Quaternion.Euler(0, -90f, 0), roadsideGroup.transform);
            InstantiatePrefab("PF_DanzanteYaqui_Statue.prefab", new Vector3(-2.5f, 0, 8.5f), Quaternion.Euler(0, -90f, 0), roadsideGroup.transform);

            // Pivote de la estatua que reaparece e inclina sobre el camino en el accidente
            GameObject crashDanzantePivot = new GameObject("Crash_DanzanteFallPivot");
            crashDanzantePivot.transform.SetParent(worldScroll.transform, false);
            InstantiatePrefab("PF_DanzanteYaqui_Statue.prefab", Vector3.zero, Quaternion.identity, crashDanzantePivot.transform);

            // Spawn + Jugador
            GameObject spawnGo = new GameObject("Spawn_Bus");
            spawnGo.transform.position = new Vector3(-0.85f, 0.75f, 0.35f);
            SpawnPoint sp = spawnGo.AddComponent<SpawnPoint>();
            InstantiatePlayerAt(spawnGo.transform);

            // Sistemas + PrologueBusController
            GameObject sysRoot = BuildCommonPrologueSystems(sp, null, 0f, out CanvasGroup blackCutOverlay);
            PrologueBusController busCtrl = sysRoot.AddComponent<PrologueBusController>();
            AudioSource engineSrc = sysRoot.AddComponent<AudioSource>();
            AudioSource kidsSrc = sysRoot.AddComponent<AudioSource>();
            AudioSource crashSrc = sysRoot.AddComponent<AudioSource>();

            SerializedObject bso = new SerializedObject(busCtrl);
            bso.FindProperty("seatedAnchor").objectReferenceValue = seatedAnchor.transform;
            bso.FindProperty("busInteriorRoot").objectReferenceValue = busRoot.transform;
            bso.FindProperty("roadSpeed").floatValue = 24f;
            bso.FindProperty("segmentLength").floatValue = 40f;

            SerializedProperty segProp = bso.FindProperty("scrollingRoadSegments");
            segProp.arraySize = segments.Length;
            for (int i = 0; i < segments.Length; i++) segProp.GetArrayElementAtIndex(i).objectReferenceValue = segments[i];

            bso.FindProperty("gasStationRoadsideGroup").objectReferenceValue = roadsideGroup.transform;
            bso.FindProperty("crashDanzantePivot").objectReferenceValue = crashDanzantePivot.transform;
            bso.FindProperty("sofiAnimator").objectReferenceValue = sofiAnim;
            SerializedProperty frProp = bso.FindProperty("friendsAnimators");
            frProp.arraySize = 4;
            frProp.GetArrayElementAtIndex(0).objectReferenceValue = kAnim;
            frProp.GetArrayElementAtIndex(1).objectReferenceValue = cAnim;
            frProp.GetArrayElementAtIndex(2).objectReferenceValue = aAnim;
            frProp.GetArrayElementAtIndex(3).objectReferenceValue = jAnim;

            bso.FindProperty("sunLight").objectReferenceValue = sun;
            bso.FindProperty("engineAudioSource").objectReferenceValue = engineSrc;
            bso.FindProperty("kidsAudioSource").objectReferenceValue = kidsSrc;
            bso.FindProperty("crashSfxSource").objectReferenceValue = crashSrc;
            bso.FindProperty("busEngineClip").objectReferenceValue = LoadAudio("sfx_bus_engine_loop.wav");
            bso.FindProperty("kidsChatterClip").objectReferenceValue = LoadAudio("sfx_kids_laughter_chatter.wav");
            bso.FindProperty("brakeScreechClip").objectReferenceValue = LoadAudio("car_brake.wav", true);
            bso.FindProperty("glassCrashClip").objectReferenceValue = LoadAudio("sfx_bus_crash_glass.wav");
            bso.FindProperty("tenabarisOmenClip").objectReferenceValue = LoadAudio("sfx_tenabaris_omen.wav");
            bso.FindProperty("blackCutOverlay").objectReferenceValue = blackCutOverlay;
            bso.FindProperty("nextWreckSceneName").stringValue = "CH01_Prologo_Accidente";
            bso.ApplyModifiedProperties();

            EditorSceneManager.SaveScene(scene, SceneAutobusPath);
        }

        #endregion

        #region ESCENA 3 — DESPERTAR, BÚSQUEDA Y EL DANZANTE

        public static void BuildAccidenteScene()
        {
            Debug.Log("[MUUKIA Prologue Builder] Construyendo Escena 3: Despertar, Búsqueda y El Danzante...");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Material matRoad = LoadMat("M_SonoraRoad_Long.mat");
            Material matSand = LoadMat("M_SonoraSand.mat");
            Material matBus = LoadMat("M_BusBody.mat");
            Material matProps = LoadMat("M_BusInterior.mat");
            Material matWood = LoadMat("M_RusticWood.mat");

            // Atmósfera fría, desaturada e inquietante tras el accidente
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.20f, 0.24f, 0.30f);
            RenderSettings.ambientEquatorColor = new Color(0.14f, 0.17f, 0.21f);
            RenderSettings.ambientGroundColor = new Color(0.06f, 0.07f, 0.08f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.11f, 0.14f, 0.18f);
            RenderSettings.fogDensity = 0.018f;

            GameObject moonLightGo = new GameObject("PostCrash_ColdTwilightLight");
            Light moon = moonLightGo.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(0.55f, 0.65f, 0.78f);
            moon.intensity = 0.58f;
            moon.shadows = LightShadows.Soft;
            moonLightGo.transform.rotation = Quaternion.Euler(22f, 145f, 0f);

            // Terreno amplio 440x460m con carretera continua + curva natural hacia el horizonte norte (nunca choca contra un cerro)
            GameObject terrainRoot = new GameObject("Accident_HighwayAndDesert");
            CreateWallOrFloor("Road_Main", terrainRoot.transform, new Vector3(0, -0.05f, 52f), new Vector3(10.5f, 0.12f, 340f), matRoad);
            GameObject roadCurve = CreateWallOrFloor("Road_NorthCurve", terrainRoot.transform, new Vector3(-28f, -0.055f, 275f), new Vector3(10.5f, 0.12f, 150f), matRoad);
            roadCurve.transform.localRotation = Quaternion.Euler(0f, -24f, 0f);
            CreateWallOrFloor("Desert_ValleyFloor", terrainRoot.transform, new Vector3(0, -0.12f, 80f), new Vector3(440f, 0.12f, 460f), matSand);

            // Rampa / acotamiento de grava uniendo la carretera con la explanada de la gasolinera sin montarse al asfalto
            CreateWallOrFloor("GasStation_Driveway", terrainRoot.transform, new Vector3(-6.45f, -0.045f, 104f), new Vector3(3.1f, 0.11f, 15.5f), LoadMat("M_GravelShoulder.mat"));

            // Límites naturales rodeando el corredor jugable y dejando transitable la explanada de la gasolinera
            AddBoxCol(terrainRoot, "Boundary_South", new Vector3(0, 2f, -12.5f), new Vector3(38f, 5f, 1f));
            AddBoxCol(terrainRoot, "Boundary_North", new Vector3(-3f, 2f, 123.5f), new Vector3(46f, 5f, 1f));
            AddBoxCol(terrainRoot, "Boundary_West_South", new Vector3(-15.5f, 2f, 38f), new Vector3(1f, 5f, 104f));
            AddBoxCol(terrainRoot, "Boundary_West_Station", new Vector3(-21.5f, 2f, 107f), new Vector3(1f, 5f, 36f));
            AddBoxCol(terrainRoot, "Boundary_East", new Vector3(15.5f, 2f, 56f), new Vector3(1f, 5f, 140f));

            // Postes y cercas en el borde del camino (dejando libre la explanada z = 90..118)
            for (int z = -5; z <= 84; z += 14)
            {
                Quaternion poleRot = (z == 9) ? Quaternion.Euler(14f, 0, -22f) : Quaternion.identity;
                InstantiatePrefab("PF_UtilityPole.prefab", new Vector3(-7.4f, 0, z), poleRot, terrainRoot.transform);
                InstantiatePrefab("PF_FenceSegment.prefab", new Vector3(7.4f, 0, z), Quaternion.Euler(0, 90f, 0), terrainRoot.transform);
            }

            // Agrupaciones orgánicas de vegetación y rocas (clustering no simétrico) flanqueando la ruta
            Vector3[] westClusters = {
                new Vector3(-13.5f, 0, 2f), new Vector3(-17.0f, 0, 22f), new Vector3(-13.0f, 0, 46f),
                new Vector3(-16.5f, 0, 68f), new Vector3(-14.5f, 0, 84f), new Vector3(-23.0f, 0, 118f)
            };
            Vector3[] eastClusters = {
                new Vector3(12.5f, 0, -2f), new Vector3(14.5f, 0, 18f), new Vector3(12.0f, 0, 42f),
                new Vector3(15.5f, 0, 64f), new Vector3(13.5f, 0, 86f), new Vector3(14.5f, 0, 116f)
            };
            for (int i = 0; i < westClusters.Length; i++)
                PlaceDesertCluster(terrainRoot.transform, westClusters[i], i * 37 + 11, i % 2 == 0);
            for (int i = 0; i < eastClusters.Length; i++)
                PlaceDesertCluster(terrainRoot.transform, eastClusters[i], i * 53 + 29, i % 2 == 1);

            // Anillo de cerros y cordilleras dejando ABIERTO el paso norte de la carretera (se omite a == 2)
            Vector3 center = new Vector3(0, 0, 52f);
            for (int a = 0; a < 8; a++)
            {
                if (a == 2) continue; // Paso libre para que la carretera gire al horizonte sin chocar de frente
                float rad = a * (Mathf.PI * 2f / 8f);
                Vector3 hillPos = center + new Vector3(Mathf.Cos(rad) * 86f, -0.5f, Mathf.Sin(rad) * 98f);
                InstantiatePrefab("PF_MesaHill.prefab", hillPos, Quaternion.Euler(0, a * 45f, 0), terrainRoot.transform);

                Vector3 mtnPos = center + new Vector3(Mathf.Cos(rad) * 165f, -1.5f, Mathf.Sin(rad) * 175f);
                Vector3 lookDir = (center - mtnPos);
                lookDir.y = 0;
                InstantiatePrefab("PF_MountainRidge.prefab", mtnPos, Quaternion.LookRotation(lookDir), terrainRoot.transform);
            }
            // Cerros flanqueando la salida norte curva hacia la niebla
            InstantiatePrefab("PF_MesaHill.prefab", new Vector3(-62f, -0.5f, 178f), Quaternion.Euler(0, 32f, 0), terrainRoot.transform);
            InstantiatePrefab("PF_MesaHill.prefab", new Vector3(64f, -0.5f, 172f), Quaternion.Euler(0, -28f, 0), terrainRoot.transform);
            InstantiatePrefab("PF_MountainRidge.prefab", new Vector3(-135f, -1.5f, 260f), Quaternion.Euler(0, 145f, 0), terrainRoot.transform);
            InstantiatePrefab("PF_MountainRidge.prefab", new Vector3(135f, -1.5f, 265f), Quaternion.Euler(0, -145f, 0), terrainRoot.transform);

            // SECCIÓN 3: Autobús accidentado y salida trasera transitable
            GameObject busWreck = InstantiatePrefab("PF_SchoolBus_Wrecked.prefab", new Vector3(-1.2f, 0.02f, 0f), Quaternion.Euler(0, 14f, 0));
            busWreck.name = "SchoolBus_Wrecked";

            // Luz ámbar tenue dentro del pasillo trasero + reflejo leve en la parte trasera guía
            CreatePointLight("Wreck_EmergencyAmber", new Vector3(0f, 2.15f, -3.5f), new Color(0.92f, 0.45f, 0.16f), 6.5f, 1.3f, busWreck.transform);
            CreatePointLight("Wreck_RoadsideTaillightGlow", new Vector3(0.8f, 1.0f, -5.2f), new Color(0.85f, 0.18f, 0.10f), 4.5f, 0.85f, busWreck.transform);

            // Humo / polvo ambiental en el motor chocado
            CreateSmokeParticles(busWreck.transform, new Vector3(0, 1.2f, 5.2f));

            // Puerta trasera rota con pivote real en la bisagra vertical izquierda (-0.46f) para abrir hacia afuera
            GameObject rearDoorHinge = new GameObject("Wreck_RearDoor_HingePivot");
            rearDoorHinge.transform.SetParent(busWreck.transform, false);
            rearDoorHinge.transform.localPosition = new Vector3(-0.46f, 1.45f, -4.70f);
            GameObject brokenDoor = CreateWallOrFloor("Wreck_BrokenRearDoor", rearDoorHinge.transform, new Vector3(0.46f, 0f, 0f), new Vector3(0.92f, 1.46f, 0.08f), matBus);
            var exitClue = brokenDoor.AddComponent<PrologueInteractableClue>();
            SetClueProps(exitClue, "Salida de emergencia dañada", "Presiona [E] para forzar la salida y salir del autobús", true, "", null);

            // Spawn interior (pasillo central del autobús apoyado exactamente sobre Col_Floor y=0.74f)
            GameObject spawnInside = new GameObject("Spawn_InsideBusWreck");
            spawnInside.transform.SetParent(busWreck.transform, false);
            spawnInside.transform.localPosition = new Vector3(0f, 0.75f, 1.8f);
            spawnInside.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            SpawnPoint spInside = spawnInside.AddComponent<SpawnPoint>();

            // Spawn exterior justo detrás del autobús sobre el asfalto
            GameObject spawnOutside = new GameObject("Spawn_ExteriorHighway");
            spawnOutside.transform.position = new Vector3(-2.6f, 0.04f, -6.6f);
            spawnOutside.transform.rotation = Quaternion.Euler(0, 12f, 0);
            SpawnPoint spOutside = spawnOutside.AddComponent<SpawnPoint>();

            // SECCIÓN 4: Pistas narrativas distribuidas estratégicamente hacia la gasolinera
            // Pista 1: Mochila abandonada de Carlitos
            GameObject clue1 = InstantiatePrefab("PF_Backpack.prefab", new Vector3(-2.4f, 0.02f, 17f), Quaternion.Euler(78f, 35f, 12f));
            clue1.name = "Clue_MochilaCarlitos";
            AddBoxCol(clue1, "Col", new Vector3(0, 0.15f, 0), new Vector3(0.6f, 0.5f, 0.6f));
            var clue1Comp = clue1.AddComponent<PrologueInteractableClue>();
            SetClueProps(clue1Comp, "Mochila tirada", "Presiona [E] para revisar mochila", false, "GUSTAVO",
                new[] { "Es la mochila de Carlitos… está abierta y vacía, pero no hay señales de él." });

            // Pista 2: Asiento desprendido y prenda/gorra de Kike cerca de marcas de frenado
            GameObject fallenSeat = InstantiateMeshAsset("Prop_BusSeat.asset", null, matProps, LoadMat("M_ChromeTrim.mat"));
            fallenSeat.name = "Debris_AsientoSuelto";
            fallenSeat.transform.position = new Vector3(2.2f, 0.1f, 36f);
            fallenSeat.transform.rotation = Quaternion.Euler(82f, -40f, 15f);
            AddBoxCol(fallenSeat, "Col", new Vector3(0, 0.3f, 0), new Vector3(0.9f, 0.6f, 0.7f));
            var seatClue = fallenSeat.AddComponent<PrologueInteractableClue>();
            SetClueProps(seatClue, "Asiento arrancado y gorra", "Presiona [E] para examinar los restos", false, "GUSTAVO",
                new[] { "La gorra de Kike quedó atorada junto a este asiento… Hay huellas que siguen camino abajo." });

            // Pista 3: Espejo portátil de Sofi junto al borde de la carretera bajo un punto de luz tenue
            CreatePointLight("Clue_MirrorGlintLight", new Vector3(1.5f, 1.8f, 60f), new Color(0.68f, 0.78f, 0.90f), 6.5f, 0.9f);
            GameObject mirrorClueObj = InstantiatePrefab("PF_PocketMirror.prefab", new Vector3(1.5f, 0.04f, 60f), Quaternion.Euler(0, 45f, 0));
            mirrorClueObj.name = "Clue_EspejoSofi";
            mirrorClueObj.transform.localScale = Vector3.one * 1.4f;
            AddBoxCol(mirrorClueObj, "Col", new Vector3(0, 0.1f, 0), new Vector3(0.5f, 0.4f, 0.5f));
            var mirrorClue = mirrorClueObj.AddComponent<PrologueInteractableClue>();
            SetClueProps(mirrorClue, "Espejo de Sofi", "Presiona [E] para recoger el espejo de Sofi", true, "GUSTAVO",
                new[] { "Es el espejo que le regalé a Sofi hace un rato… Está estrellado. Ella tuvo que ir hacia aquella luz." });

            // Pista 4: Equipaje disperso y tabla en la entrada de la gasolinera
            GameObject clue4 = InstantiatePrefab("PF_Backpack.prefab", new Vector3(-1.8f, 0.02f, 80f), Quaternion.Euler(-75f, 110f, 0));
            clue4.name = "Clue_MochilaAlexito";
            AddBoxCol(clue4, "Col", new Vector3(0, 0.15f, 0), new Vector3(0.6f, 0.5f, 0.6f));
            var clue4Comp = clue4.AddComponent<PrologueInteractableClue>();
            SetClueProps(clue4Comp, "Equipaje disperso", "Presiona [E] para examinar el equipaje", false, "GUSTAVO",
                new[] { "Todo está en silencio. Sólo se escucha el viento viniendo de esa gasolinera…" });

            // SECCIÓN 5: Gasolinera Rural separada del acotamiento + tambos y Estatua del Danzante Yaqui
            GameObject gasStation = InstantiatePrefab("PF_GasStation_Sonora.prefab", new Vector3(-12.8f, 0f, 104f), Quaternion.Euler(0, 88f, 0));
            gasStation.name = "GasStation_Sonora";
            Light canopyLight = gasStation.GetComponentInChildren<Light>();

            InstantiatePrefab("PF_FuelDrum.prefab", new Vector3(-14.6f, 0.12f, 99.4f), Quaternion.Euler(0, 20f, 0));
            InstantiatePrefab("PF_FuelDrum.prefab", new Vector3(-14.2f, 0.12f, 100.3f), Quaternion.Euler(0, 65f, 0));

            GameObject danzante = InstantiatePrefab("PF_DanzanteYaqui_Statue.prefab", new Vector3(5.6f, 0f, 108f), Quaternion.Euler(0, 185f, 0));
            danzante.name = "DanzanteYaqui_Statue";

            Transform eyesTr = danzante.transform.Find("Danzante_Eyes");
            Renderer eyesRend = eyesTr != null ? eyesTr.GetComponentInChildren<Renderer>() : null;
            Transform eyeLightTr = danzante.transform.Find("Danzante_EyesGlowLight");
            Light eyeLight = eyeLightTr != null ? eyeLightTr.GetComponent<Light>() : null;

            // Luz dramática de silueta para destacar la estatua desde lejos
            CreatePointLight("Danzante_MoonRimLight", new Vector3(5.6f, 5.8f, 105f), new Color(0.60f, 0.70f, 0.85f), 14f, 1.3f);

            // Triggers de Zona (IsTrigger = true)
            TriggerZoneEvent trigApproach = CreateSphereTrigger("Trigger_GasStationApproach", new Vector3(0f, 1.5f, 88f), 11f);
            TriggerZoneEvent trigObs = CreateSphereTrigger("Trigger_DanzanteObservation", new Vector3(5.6f, 1.5f, 108f), 13.5f);
            TriggerZoneEvent trigCollapse = CreateSphereTrigger("Trigger_DanzanteCollapse", new Vector3(5.6f, 1.5f, 108f), 4.6f);

            // Jugador
            InstantiatePlayerAt(spawnInside.transform);

            // Sistemas comunes + Controladores de Secciones 3, 4 y 5 + Ending
            GameObject sysRoot = BuildCommonPrologueSystems(spInside, null, 0f, out CanvasGroup blackOverlay);
            AudioSource wakeSfx = sysRoot.AddComponent<AudioSource>();
            AudioSource windAudio = sysRoot.AddComponent<AudioSource>();
            AudioSource tensionSfx = sysRoot.AddComponent<AudioSource>();

            // Audio espacial 3D en la estatua para los tenábaris
            AudioSource tenabarisSpatial = danzante.AddComponent<AudioSource>();
            tenabarisSpatial.spatialBlend = 0.85f;
            tenabarisSpatial.minDistance = 4f;
            tenabarisSpatial.maxDistance = 36f;

            PrologueEndingController endCtrl = sysRoot.AddComponent<PrologueEndingController>();
            PrologueExplorationAndDanzanteController expCtrl = sysRoot.AddComponent<PrologueExplorationAndDanzanteController>();
            PrologueAccidentWakeController wakeCtrl = sysRoot.AddComponent<PrologueAccidentWakeController>();

            // Conectar WakeController
            SerializedObject wso = new SerializedObject(wakeCtrl);
            wso.FindProperty("wreckInsideSpawn").objectReferenceValue = spInside;
            wso.FindProperty("exteriorRoadSpawn").objectReferenceValue = spOutside;
            wso.FindProperty("brokenExitInteractable").objectReferenceValue = exitClue;
            wso.FindProperty("jammedDoorTransform").objectReferenceValue = rearDoorHinge.transform;
            wso.FindProperty("wakeBlackOverlay").objectReferenceValue = blackOverlay;
            wso.FindProperty("sfxSource").objectReferenceValue = wakeSfx;
            wso.FindProperty("earRingingClip").objectReferenceValue = LoadAudio("sfx_ear_ringing_tinnitus.wav");
            wso.FindProperty("heavyBreathClip").objectReferenceValue = LoadAudio("gustavo_breath.wav", true);
            wso.FindProperty("metalCreakClip").objectReferenceValue = LoadAudio("sfx_bus_crash_glass.wav");
            wso.FindProperty("explorationController").objectReferenceValue = expCtrl;
            wso.ApplyModifiedProperties();

            // Conectar ExplorationAndDanzanteController
            SerializedObject eso = new SerializedObject(expCtrl);
            eso.FindProperty("gasStationApproachTrigger").objectReferenceValue = trigApproach;
            eso.FindProperty("danzanteObservationTrigger").objectReferenceValue = trigObs;
            eso.FindProperty("danzanteFinalCollapseTrigger").objectReferenceValue = trigCollapse;
            eso.FindProperty("pocketMirrorRoadClue").objectReferenceValue = mirrorClue;
            eso.FindProperty("danzanteStatueRoot").objectReferenceValue = danzante.transform;
            eso.FindProperty("danzanteEyesRenderer").objectReferenceValue = eyesRend;
            eso.FindProperty("danzanteEyesPointLight").objectReferenceValue = eyeLight;
            eso.FindProperty("gasStationCanopyFlickerLight").objectReferenceValue = canopyLight;
            eso.FindProperty("exteriorWindAudioSource").objectReferenceValue = windAudio;
            eso.FindProperty("tenabarisSpatialSource").objectReferenceValue = tenabarisSpatial;
            eso.FindProperty("tensionSfxSource").objectReferenceValue = tensionSfx;
            eso.FindProperty("desertWindClip").objectReferenceValue = LoadAudio("desert_wind.wav", true);
            eso.FindProperty("tenabarisOmenClip").objectReferenceValue = LoadAudio("sfx_tenabaris_omen.wav");
            eso.FindProperty("heartbeatDreadClip").objectReferenceValue = LoadAudio("sfx_heartbeat_dread.wav");
            eso.FindProperty("finalBreathClip").objectReferenceValue = LoadAudio("gustavo_breath.wav", true);
            eso.FindProperty("blackCutOverlay").objectReferenceValue = blackOverlay;
            eso.FindProperty("endingController").objectReferenceValue = endCtrl;
            eso.ApplyModifiedProperties();

            EditorSceneManager.SaveScene(scene, SceneAccidentePath);
        }

        #endregion

        #region SISTEMAS COMUNES DE ESCENA

        private static GameObject BuildCommonPrologueSystems(SpawnPoint defaultSpawn, AudioClip ambientClip, float ambientVol, out CanvasGroup blackFadeOverlay)
        {
            // EventSystem compatible con New Input System
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<InputSystemUIInputModule>();
#else
            esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif

            GameObject sysRoot = new GameObject("--- PROLOGUE SYSTEMS ---");
            PrologueManager pMgr = sysRoot.AddComponent<PrologueManager>();
            sysRoot.AddComponent<PrologueObjectiveManager>();
            sysRoot.AddComponent<RetroFogController>();
            sysRoot.AddComponent<SceneTransitionManager>();
            VHSCameraEffect vhs = sysRoot.AddComponent<VHSCameraEffect>();

            AudioSource ambSrc = sysRoot.AddComponent<AudioSource>();
            SerializedObject pso = new SerializedObject(pMgr);
            pso.FindProperty("defaultSpawnPoint").objectReferenceValue = defaultSpawn;
            pso.FindProperty("ambientAudioSource").objectReferenceValue = ambSrc;
            pso.FindProperty("ambientClip").objectReferenceValue = ambientClip;
            pso.FindProperty("ambientVolume").floatValue = ambientVol;
            pso.ApplyModifiedProperties();

            // Canvas maestro
            GameObject canvasGo = new GameObject("Prologue_MasterCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(640, 480);
            canvasGo.AddComponent<GraphicRaycaster>();

            // VHS Overlay
            Material matVhs = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_VHSTapePS2.mat");
            GameObject vhsPanel = CreateUIPanel("VHS_Overlay", canvasGo.transform, Vector2.zero, Vector2.one);
            Image vhsImg = vhsPanel.AddComponent<Image>();
            if (matVhs != null) vhsImg.material = matVhs;
            vhsImg.color = new Color(1, 1, 1, 0.25f);
            vhsImg.raycastTarget = false;
            CanvasGroup vhsGroup = vhsPanel.AddComponent<CanvasGroup>();
            vhsGroup.blocksRaycasts = false;
            AudioSource vhsAudio = vhsPanel.AddComponent<AudioSource>();

            SerializedObject vhsSO = new SerializedObject(vhs);
            vhsSO.FindProperty("vhsMaterial").objectReferenceValue = matVhs;
            vhsSO.FindProperty("vhsCanvasGroup").objectReferenceValue = vhsGroup;
            vhsSO.FindProperty("vhsAudioSource").objectReferenceValue = vhsAudio;
            vhsSO.FindProperty("glitchAudioClip").objectReferenceValue = LoadAudio("vhs_glitch.wav", true);
            vhsSO.FindProperty("staticHumClip").objectReferenceValue = LoadAudio("vhs_static_hum.wav", true);
            vhsSO.ApplyModifiedProperties();

            // PlayerHUD
            GameObject hudGo = CreateUIPanel("PlayerHUD_Container", canvasGo.transform, Vector2.zero, Vector2.one);
            hudGo.AddComponent<PlayerHUD>();

            // DialogueManager UI
            GameObject dialMgrGo = new GameObject("DialogueManager");
            dialMgrGo.transform.SetParent(sysRoot.transform);
            DialogueManager dialMgr = dialMgrGo.AddComponent<DialogueManager>();
            AudioSource dialBlipSrc = dialMgrGo.AddComponent<AudioSource>();
            AudioSource dialVoiceSrc = dialMgrGo.AddComponent<AudioSource>();

            GameObject dialBox = CreateUIPanel("DialogueBox", canvasGo.transform, new Vector2(0.10f, 0.05f), new Vector2(0.90f, 0.24f));
            Image dialBg = dialBox.AddComponent<Image>();
            dialBg.color = new Color(0.03f, 0.03f, 0.04f, 0.86f);
            dialBg.raycastTarget = false;
            CanvasGroup dialGroup = dialBox.AddComponent<CanvasGroup>();
            dialGroup.alpha = 0f;
            dialGroup.blocksRaycasts = false;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            Text spkTxt = CreateUIText(dialBox.transform, font, "SpeakerName", new Vector2(0.03f, 0.68f), new Vector2(0.97f, 0.94f), "", 14, TextAnchor.MiddleLeft, new Color(0.95f, 0.72f, 0.26f));
            Text cntTxt = CreateUIText(dialBox.transform, font, "ContentText", new Vector2(0.03f, 0.14f), new Vector2(0.97f, 0.66f), "", 13, TextAnchor.UpperLeft, Color.white);
            Text advTxt = CreateUIText(dialBox.transform, font, "AdvancePrompt", new Vector2(0.68f, 0.02f), new Vector2(0.97f, 0.20f), "Presiona [E] ►", 11, TextAnchor.MiddleRight, new Color(0.85f, 0.85f, 0.85f));

            SerializedObject dso = new SerializedObject(dialMgr);
            dso.FindProperty("dialogueCanvasGroup").objectReferenceValue = dialGroup;
            dso.FindProperty("speakerTextLegacy").objectReferenceValue = spkTxt;
            dso.FindProperty("contentTextLegacy").objectReferenceValue = cntTxt;
            dso.FindProperty("promptAdvanceIndicator").objectReferenceValue = advTxt.gameObject;
            dso.FindProperty("dialogueAudioSource").objectReferenceValue = dialBlipSrc;
            dso.FindProperty("voiceAudioSource").objectReferenceValue = dialVoiceSrc;
            dso.FindProperty("defaultTypewriterBlip").objectReferenceValue = LoadAudio("dialogue_blip.wav", true);
            dso.ApplyModifiedProperties();

            // Black Screen Fade / Wake Overlay
            GameObject fadeGo = CreateUIPanel("ScreenBlackOverlay", canvasGo.transform, Vector2.zero, Vector2.one);
            Image fadeImg = fadeGo.AddComponent<Image>();
            fadeImg.color = Color.black;
            fadeImg.raycastTarget = false;
            blackFadeOverlay = fadeGo.AddComponent<CanvasGroup>();
            blackFadeOverlay.alpha = 0f;
            blackFadeOverlay.blocksRaycasts = false;

            // Pause Menu Real Funcional (ESC)
            GameObject pauseRoot = CreateUIPanel("PauseMenuRoot", canvasGo.transform, Vector2.zero, Vector2.one);
            Image pBg = pauseRoot.AddComponent<Image>();
            pBg.color = new Color(0.02f, 0.02f, 0.03f, 0.82f);

            GameObject pauseBtns = CreateUIPanel("PauseButtons", pauseRoot.transform, new Vector2(0.32f, 0.28f), new Vector2(0.68f, 0.72f));
            CreateUIText(pauseBtns.transform, font, "PauseTitle", new Vector2(0, 0.72f), new Vector2(1, 0.96f), "PAUSA", 22, TextAnchor.MiddleCenter, new Color(0.92f, 0.85f, 0.75f));

            Button btnResume = CreatePauseButton(pauseBtns.transform, font, "Btn_Resume", new Vector2(0.1f, 0.42f), new Vector2(0.9f, 0.60f), "REANUDAR");
            Button btnMenu = CreatePauseButton(pauseBtns.transform, font, "Btn_MainMenu", new Vector2(0.1f, 0.14f), new Vector2(0.9f, 0.32f), "MENÚ PRINCIPAL");

            PauseMenuController pauseCtrl = canvasGo.AddComponent<PauseMenuController>();
            SerializedObject pmso = new SerializedObject(pauseCtrl);
            pmso.FindProperty("pauseRootPanel").objectReferenceValue = pauseRoot;
            pmso.FindProperty("pauseButtonsContainer").objectReferenceValue = pauseBtns;
            pmso.FindProperty("resumeButton").objectReferenceValue = btnResume;
            pmso.FindProperty("mainMenuButton").objectReferenceValue = btnMenu;
            pmso.FindProperty("mainMenuSceneName").stringValue = "MainMenu";
            pmso.ApplyModifiedProperties();
            pauseRoot.SetActive(false);

            return sysRoot;
        }

        #endregion

        #region REGISTRO EN BUILD SETTINGS

        public static void RegisterBuildSettingsAndEntry()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
            string[] desired = { SceneMainMenuPath, SceneCasaPath, SceneAutobusPath, SceneAccidentePath };
            foreach (string s in desired)
            {
                if (File.Exists(s)) scenes.Add(new EditorBuildSettingsScene(s, true));
                else Debug.LogError($"[MUUKIA Prologue Builder] Falta escena para Build Settings: {s}");
            }
            EditorBuildSettings.scenes = scenes.ToArray();

            // Actualizar referencia inicial del Menú Principal sin tocar su diseño ni composición
            if (File.Exists(SceneMainMenuPath))
            {
                string activePath = EditorSceneManager.GetActiveScene().path;
                Scene menuScene = EditorSceneManager.OpenScene(SceneMainMenuPath, OpenSceneMode.Single);
                MainMenuController menuCtrl = UnityEngine.Object.FindAnyObjectByType<MainMenuController>();
                if (menuCtrl != null)
                {
                    SerializedObject mso = new SerializedObject(menuCtrl);
                    mso.FindProperty("firstPlayableSceneName").stringValue = "CH01_Prologo_Casa";
                    mso.ApplyModifiedProperties();
                    EditorSceneManager.SaveScene(menuScene, SceneMainMenuPath);
                }
                if (!string.IsNullOrEmpty(activePath) && File.Exists(activePath))
                {
                    EditorSceneManager.OpenScene(activePath, OpenSceneMode.Single);
                }
            }
        }

        #endregion

        #region HELPERS DE CARGA Y GEOMETRÍA

        private static Material LoadMat(string fileName) => AssetDatabase.LoadAssetAtPath<Material>(Path.Combine(MatDir, fileName));

        private static AudioClip LoadAudio(string fileName, bool fromGeneralAudio = false)
        {
            string p = Path.Combine(fromGeneralAudio ? "Assets/Audio" : AudioDir, fileName);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(p);
        }

        private static GameObject InstantiateMeshAsset(string assetName, Transform parent, params Material[] mats)
        {
            GameObject go = new GameObject(Path.GetFileNameWithoutExtension(assetName));
            if (parent != null) go.transform.SetParent(parent, false);
            AttachMesh(go, assetName, mats);
            return go;
        }

        private static void AttachMesh(GameObject target, string assetName, params Material[] mats)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(Path.Combine(ModelsDir, assetName).Replace("\\", "/"));
            if (mesh == null)
            {
                Debug.LogError($"[MUUKIA Prologue Builder] Malla no encontrada: {assetName}");
                return;
            }
            MeshFilter mf = target.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            MeshRenderer mr = target.AddComponent<MeshRenderer>();
            if (mats != null && mats.Length > 0)
            {
                int subCount = Mathf.Max(1, mesh.subMeshCount);
                Material[] finalMats = new Material[subCount];
                for (int i = 0; i < subCount; i++)
                {
                    finalMats[i] = i < mats.Length && mats[i] != null ? mats[i] : mats[0];
                }
                mr.sharedMaterials = finalMats;
            }
        }

        private static GameObject InstantiatePrefab(string fileName, Vector3 pos, Quaternion rot, Transform parent = null)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Path.Combine(PrefabsDir, fileName));
            if (prefab == null)
            {
                Debug.LogError($"[MUUKIA Prologue Builder] Prefab no encontrado: {fileName}");
                return new GameObject(fileName + "_Missing");
            }
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (parent != null) inst.transform.SetParent(parent, false);
            inst.transform.localPosition = pos;
            inst.transform.localRotation = rot;
            return inst;
        }

        private static GameObject LoadAssetOrFallback(string assetPath, Vector3 pos, Quaternion rot)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab != null)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                inst.transform.SetPositionAndRotation(pos, rot);
                return inst;
            }
            return InstantiatePrefab("PF_Sofi.prefab", pos, rot);
        }

        private static GameObject BuildHingedDoor(
            string name,
            Vector3 worldPos,
            Material matWood,
            Material matBrass,
            Material matGlass,
            out Transform hingePivot)
        {
            GameObject doorRoot = new GameObject(name);
            doorRoot.transform.position = worldPos;

            GameObject frame = InstantiateMeshAsset("Prop_DoorFrame.asset", doorRoot.transform, matWood, matBrass);
            frame.name = "Door_Frame";

            GameObject hingeGo = new GameObject("Door_HingePivot");
            hingeGo.transform.SetParent(doorRoot.transform, false);
            hingeGo.transform.localPosition = new Vector3(-0.57f, 0f, 0f);
            hingePivot = hingeGo.transform;

            GameObject leaf = InstantiateMeshAsset("Prop_DoorLeaf.asset", hingePivot, matWood, matBrass, matGlass);
            leaf.name = "Door_Leaf";
            BoxCollider bc = hingeGo.AddComponent<BoxCollider>();
            bc.center = new Vector3(0.57f, 1.10f, 0f);
            bc.size = new Vector3(1.14f, 2.12f, 0.14f);

            return doorRoot;
        }

        private static GameObject InstantiatePlayerAt(Transform spawn)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Characters/Player_Gustavo.prefab");
            GameObject player = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab) : new GameObject("Player_Gustavo");
            player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);

            // Escala física infantil de Gustavo en el Prólogo (niño ~10 años: estatura 1.32m, ojos 1.18m)
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.height = 1.32f;
                cc.radius = 0.24f;
                cc.center = new Vector3(0f, 0.66f, 0f);
                cc.stepOffset = 0.24f;
            }

            Camera cam = player.GetComponentInChildren<Camera>();
            if (cam != null)
            {
                cam.transform.localPosition = new Vector3(0f, 1.18f, 0f);
            }

            PlayerCrouch crouch = player.GetComponent<PlayerCrouch>();
            if (crouch != null)
            {
                SerializedObject cso = new SerializedObject(crouch);
                cso.FindProperty("standingHeight").floatValue = 1.32f;
                cso.FindProperty("crouchingHeight").floatValue = 0.79f;
                cso.ApplyModifiedProperties();
            }

            PlayerMovement move = player.GetComponent<PlayerMovement>();
            if (move != null)
            {
                SerializedObject mso = new SerializedObject(move);
                mso.FindProperty("walkSpeed").floatValue = 2.75f;
                mso.FindProperty("runSpeed").floatValue = 5.2f;
                mso.FindProperty("jumpHeight").floatValue = 0.85f;
                mso.ApplyModifiedProperties();
            }

            PlayerInteraction inter = player.GetComponent<PlayerInteraction>();
            if (inter != null)
            {
                SerializedObject iso = new SerializedObject(inter);
                iso.FindProperty("interactionDistance").floatValue = 1.95f;
                iso.ApplyModifiedProperties();
            }

            PlayerPickup pickup = player.GetComponent<PlayerPickup>();
            if (pickup != null)
            {
                SerializedObject pso = new SerializedObject(pickup);
                pso.FindProperty("dropDistance").floatValue = 0.90f;
                pso.FindProperty("minDropDistance").floatValue = 0.42f;
                pso.ApplyModifiedProperties();
            }

            // Brazo y mano derecha infantil en primera persona con socket de agarre real
            if (cam != null)
            {
                GameObject armPivot = new GameObject("FP_ChildRightArm");
                armPivot.transform.SetParent(cam.transform, false);
                armPivot.transform.localScale = Vector3.one * 0.82f;
                AttachMesh(armPivot, "Part_ArmUpper.asset", LoadMat("M_BackpackGustavo.mat"));

                GameObject forearmPivot = new GameObject("FP_ChildRightForearm");
                forearmPivot.transform.SetParent(armPivot.transform, false);
                forearmPivot.transform.localPosition = new Vector3(0f, -0.21f, 0f);
                AttachMesh(forearmPivot, "Part_ForearmHand.asset", LoadMat("M_BackpackGustavo.mat"), LoadMat("M_SkinWarm.mat"));

                GameObject handSocket = new GameObject("HandSocket");
                handSocket.transform.SetParent(forearmPivot.transform, false);
                handSocket.transform.localPosition = new Vector3(0f, -0.20f, 0.03f);

                PrologueFirstPersonHand fpHand = player.GetComponent<PrologueFirstPersonHand>();
                if (fpHand == null) fpHand = player.AddComponent<PrologueFirstPersonHand>();
                fpHand.ConfigureRig(armPivot.transform, forearmPivot.transform, handSocket.transform, cam, crouch);
            }

            // En el Prólogo la videocámara se desbloquea únicamente cuando Mamá se la entrega a Gustavo
            VideoCameraRig camRig = player.GetComponent<VideoCameraRig>();
            if (camRig != null)
            {
                SerializedObject rso = new SerializedObject(camRig);
                rso.FindProperty("requireMotherGiftUnlock").boolValue = true;
                rso.FindProperty("allowFreeToggle").boolValue = false;
                rso.ApplyModifiedProperties();
            }

            return player;
        }

        private static GameObject CreateWallOrFloor(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static Light CreatePointLight(string name, Vector3 pos, Color col, float range, float intensity, Transform parent = null)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = col;
            l.range = range;
            l.intensity = intensity;
            return l;
        }

        private static TriggerZoneEvent CreateSphereTrigger(string name, Vector3 pos, float radius)
        {
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            SphereCollider sc = go.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius = radius;
            return go.AddComponent<TriggerZoneEvent>();
        }

        private static void PlaceDesertCluster(Transform parent, Vector3 center, int seed, bool preferSahuaro)
        {
            System.Random rng = new System.Random(seed);
            string mainFlora = preferSahuaro ? "PF_Sahuaro.prefab" : "PF_MezquiteTree.prefab";
            GameObject main = InstantiatePrefab(mainFlora, center, Quaternion.Euler(0f, (float)(rng.NextDouble() * 360.0), 0f), parent);
            float mainScale = 0.85f + (float)rng.NextDouble() * 0.40f;
            main.transform.localScale = Vector3.one * mainScale;

            int bushCount = 1 + (seed % 2);
            for (int b = 0; b < bushCount; b++)
            {
                Vector3 offset = new Vector3((float)(rng.NextDouble() * 2.8 - 1.4), 0f, (float)(rng.NextDouble() * 2.8 - 1.4));
                GameObject bush = InstantiatePrefab("PF_DesertBush.prefab", center + offset, Quaternion.Euler(0f, (float)(rng.NextDouble() * 360.0), 0f), parent);
                bush.transform.localScale = Vector3.one * (0.75f + (float)rng.NextDouble() * 0.55f);
            }

            Vector3 rockOffset = new Vector3((float)(rng.NextDouble() * 2.6 - 1.3), 0f, (float)(rng.NextDouble() * 2.6 - 1.3));
            GameObject rock = InstantiatePrefab("PF_DesertRock.prefab", center + rockOffset, Quaternion.Euler(0f, (float)(rng.NextDouble() * 360.0), 0f), parent);
            rock.transform.localScale = Vector3.one * (0.65f + (float)rng.NextDouble() * 0.65f);
        }

        private static void CreateSmokeParticles(Transform parent, Vector3 localPos)
        {
            GameObject go = new GameObject("Wreck_Smoke");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.8f, 4.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 1.05f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.45f, 0.85f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new Color(0.42f, 0.44f, 0.46f, 0.65f);
            main.gravityModifier = -0.06f; // Flotación orgánica ascendente
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 14f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 22f;
            shape.radius = 0.35f;
            shape.rotation = new Vector3(-90f, 0f, 0f);

            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            AnimationCurve sizeCurve = new AnimationCurve(new Keyframe(0f, 0.48f), new Keyframe(0.5f, 1.25f), new Keyframe(1f, 1.95f));
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new[] {
                    new GradientColorKey(new Color(0.28f, 0.29f, 0.31f), 0f),
                    new GradientColorKey(new Color(0.48f, 0.50f, 0.53f), 0.5f),
                    new GradientColorKey(new Color(0.60f, 0.62f, 0.65f), 1f)
                },
                new[] {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(0.68f, 0.18f),
                    new GradientAlphaKey(0.42f, 0.65f),
                    new GradientAlphaKey(0f, 1f)
                });
            colOverLife.color = new ParticleSystem.MinMaxGradient(grad);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.35f;
            noise.frequency = 0.6f;

            // Asignar material URP válido (cero cuadrados magenta)
            ParticleSystemRenderer psr = go.GetComponent<ParticleSystemRenderer>();
            if (psr != null)
            {
                Material smokeMat = LoadMat("M_SmokeParticle.mat");
                if (smokeMat != null) psr.sharedMaterial = smokeMat;
                psr.renderMode = ParticleSystemRenderMode.Billboard;
            }
        }

        private static void AddBoxCol(GameObject target, string childName, Vector3 center, Vector3 size)
        {
            GameObject c = new GameObject(childName);
            c.transform.SetParent(target.transform, false);
            BoxCollider bc = c.AddComponent<BoxCollider>();
            bc.center = center;
            bc.size = size;
        }

        private static void SetClueProps(PrologueInteractableClue clue, string objName, string prompt, bool onlyOnce, string speaker, string[] lines)
        {
            SerializedObject so = new SerializedObject(clue);
            so.FindProperty("objectName").stringValue = objName;
            so.FindProperty("promptMessage").stringValue = prompt;
            so.FindProperty("interactOnce").boolValue = onlyOnce;
            so.FindProperty("speakerName").stringValue = speaker;
            if (lines != null)
            {
                SerializedProperty arr = so.FindProperty("dialogueTexts");
                arr.arraySize = lines.Length;
                for (int i = 0; i < lines.Length; i++) arr.GetArrayElementAtIndex(i).stringValue = lines[i];
            }
            so.ApplyModifiedProperties();
        }

        private static GameObject CreateUIPanel(string name, Transform parent, Vector2 min, Vector2 max)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private static Text CreateUIText(Transform parent, Font font, string name, Vector2 min, Vector2 max, string content, int size, TextAnchor align, Color col)
        {
            GameObject go = CreateUIPanel(name, parent, min, max);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.color = col;
            t.text = content;
            t.raycastTarget = false;
            return t;
        }

        private static Button CreatePauseButton(Transform parent, Font font, string name, Vector2 min, Vector2 max, string label)
        {
            GameObject go = CreateUIPanel(name, parent, min, max);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.14f, 0.12f, 0.10f, 0.9f);
            img.raycastTarget = true;
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            CreateUIText(go.transform, font, "Text", Vector2.zero, Vector2.one, label, 13, TextAnchor.MiddleCenter, Color.white);
            return btn;
        }

        private static void SavePrefab(GameObject go, string path)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            PrefabUtility.SaveAsPrefabAsset(go, path);
        }

        #endregion
    }
}
#endif
