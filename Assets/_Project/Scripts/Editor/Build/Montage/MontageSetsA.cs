#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    public struct MontageSetsAResult
    {
        public GameObject[] Sets; // Set_01..Set_04
        public Transform Ambulance;
        public Vector3 AmbulanceStart;
        public Vector3 AmbulanceEnd;
        public List<Transform> Beacons;
        public List<Light> EmergencyLights;
        public List<Transform> Flashlights;
        public List<Transform> WindSway;
        public List<MontageHumanRigRefs> Rigs;
    }

    /// <summary>
    /// Modela los Sets 1–4 de MONTAGE_01 aislados a X = 0, 300, 600, 900 m
    /// sin primitivos flotantes ni texturas repetidas planas.
    /// </summary>
    public static class MontageSetsA
    {
        public static MontageSetsAResult Build(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats, MontageArtAssets.Bundle art)
        {
            var res = new MontageSetsAResult
            {
                Sets = new GameObject[4],
                Beacons = new List<Transform>(),
                EmergencyLights = new List<Light>(),
                Flashlights = new List<Transform>(),
                WindSway = new List<Transform>(),
                Rigs = new List<MontageHumanRigRefs>()
            };

            MontageVehicleFactory.MaterialLibraryBundle vehBundle = BuildVehicleBundle(mats, pMats, art);

            res.Sets[0] = BuildSet01Highway(envRoot, mats, pMats, art, vehBundle, ref res);
            res.Sets[1] = BuildSet02HospitalWait(envRoot, mats, pMats, art, ref res);
            res.Sets[2] = BuildSet03CrashArea(envRoot, mats, pMats, art, vehBundle, ref res);
            res.Sets[3] = BuildSet04Posters(envRoot, mats, pMats, art, ref res);

            for (int i = 0; i < res.Sets.Length; i++) GroundAndVerifySet(res.Sets[i]);
            return res;
        }

        private static GameObject BuildSet01Highway(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, MontageVehicleFactory.MaterialLibraryBundle veh, ref MontageSetsAResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_01_Highway", 0f);
            BuildSonoraRoadBase(root, mats, pMats, art, 180f, 180f);

            // 3 capas de cerros en profundidad (+Z)
            Material ridgeMat = SafeMat(mats.DesertRidge, mats.PlasterOchre);
            SpawnRidge(root, "Ridge_Near", new Vector3(0f, -0.5f, 75f), 190f, 16f, 22, 11, ridgeMat);
            SpawnRidge(root, "Ridge_Mid", new Vector3(12f, -0.8f, 115f), 250f, 26f, 26, 27, ridgeMat);
            SpawnRidge(root, "Ridge_Far", new Vector3(-18f, -1.0f, 160f), 320f, 38f, 30, 49, ridgeMat);

            // Postes eléctricos y alambres colgados + cercos de rancho
            Mesh poleM = MontageMeshUtil.BuildBeveledWorldBox("MESH_UtilPole", new Vector3(0.24f, 7.2f, 0.24f), 0.02f, 1.5f);
            Mesh crossM = MontageMeshUtil.BuildBeveledWorldBox("MESH_PoleCross", new Vector3(1.5f, 0.14f, 0.14f), 0.015f, 1f);
            Mesh fenceM = MontageMeshUtil.BuildBeveledWorldBox("MESH_FencePost", new Vector3(0.11f, 1.25f, 0.11f), 0.015f, 1f);
            Mesh railM = MontageMeshUtil.BuildBeveledWorldBox("MESH_FenceRail", new Vector3(0.05f, 0.05f, 18f), 0.01f, 3f, false);
            for (int i = 0; i < 6; i++)
            {
                float z = -10f + i * 22f;
                MontageMeshUtil.SpawnMesh(root, $"Pole_L_{i}", poleM, SafeMat(mats.WoodDark, pMats?.WoodDarkWorn), new Vector3(-8.2f, 3.6f, z), Vector3.zero, Vector3.one);
                MontageMeshUtil.SpawnMesh(root, $"PoleCross_L_{i}", crossM, SafeMat(mats.WoodDark, pMats?.WoodDarkWorn), new Vector3(-8.2f, 6.85f, z), Vector3.zero, Vector3.one);
                MontageMeshUtil.SpawnMesh(root, $"FencePost_R_{i}", fenceM, SafeMat(mats.WoodDoor, pMats?.WoodDarkWorn), new Vector3(7.4f, 0.62f, z), Vector3.zero, Vector3.one);
                if (i < 5)
                    MontageMeshUtil.SpawnMesh(root, $"FenceWire_R_{i}", railM, art.PoliceDarkNavy, new Vector3(7.4f, 0.92f, z + 11f), Vector3.zero, Vector3.one);
            }

            PopulateDesertFlora(root, mats, pMats, seed: 101);

            res.AmbulanceStart = new Vector3(1.55f, 0f, 9.5f);
            res.AmbulanceEnd = new Vector3(1.55f, 0f, 56f);
            GameObject amb = MontageVehicleFactory.BuildAmbulance(root, res.AmbulanceStart, veh, out Transform[] ambBeacons, out Light[] ambLights, out _);
            res.Ambulance = amb.transform;
            if (ambBeacons != null) res.Beacons.AddRange(ambBeacons);
            if (ambLights != null) res.EmergencyLights.AddRange(ambLights);
            return root.gameObject;
        }

        private static GameObject BuildSet02HospitalWait(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, ref MontageSetsAResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_02_HospitalWait", 300f);

            // Cuarto cerrado 5.0 x 6.0 x 2.8 m (suelo linóleo UVs 0.5 m)
            Material floorM = SafeMat(mats.TileFloor, pMats?.TileFloor);
            Material wallM = SafeMat(mats.PlasterHallway, mats.PlasterOchre);
            Material baseM = SafeMat(mats.WallBaseboard, mats.WoodDark);
            Mesh floorMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_Floor", new Vector3(5.0f, 0.14f, 6.0f), 0.01f, 2.0f);
            Mesh ceilMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_Ceil", new Vector3(5.2f, 0.16f, 6.2f), 0.01f, 1.5f);
            Mesh wallZMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_WallZ", new Vector3(5.0f, 2.8f, 0.18f), 0.01f, 1.0f);
            Mesh wallXMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_WallX", new Vector3(0.18f, 2.8f, 6.0f), 0.01f, 1.0f);
            Mesh baseZ = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_BaseZ", new Vector3(4.9f, 0.14f, 0.05f), 0.01f, 1.5f);

            MontageMeshUtil.SpawnMesh(root, "Floor_Linoleum", floorMesh, floorM, new Vector3(0f, -0.07f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Ceiling", ceilMesh, mats.ConcreteBlock, new Vector3(0f, 2.88f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_North", wallZMesh, wallM, new Vector3(0f, 1.4f, 3.0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_South", wallZMesh, wallM, new Vector3(0f, 1.4f, -3.0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_West", wallXMesh, wallM, new Vector3(-2.5f, 1.4f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_East", wallXMesh, wallM, new Vector3(2.5f, 1.4f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Baseboard_N", baseZ, baseM, new Vector3(0f, 0.07f, 2.89f), Vector3.zero, Vector3.one);

            // Puerta hospitalaria 1.10 x 2.10 m y mostrador 1.05 m
            SpawnAssetProp(root, "Door_Clinic", "Assets/_Project/Art/Meshes/Architecture/MESH_DoorFrame.asset", baseM, new Vector3(-1.35f, 1.05f, 2.88f), Vector3.zero, new Vector3(1.1f, 1f, 1f));
            SpawnAssetProp(root, "DoorLeaf_Clinic", "Assets/_Project/Art/Meshes/Architecture/MESH_DoorLeaf_Int.asset", mats.WoodDoor, new Vector3(-1.35f, 1.05f, 2.86f), Vector3.zero, new Vector3(1.1f, 1f, 1f));
            Mesh counterMesh = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_Counter", new Vector3(2.2f, 1.05f, 0.65f), 0.025f, 1.0f);
            MontageMeshUtil.SpawnMesh(root, "ReceptionCounter", counterMesh, mats.WoodDark, new Vector3(1.15f, 0.525f, 2.25f), Vector3.zero, Vector3.one);

            // Ventana oeste con persianas + haz cálido contraste vs tubo fluorescente frío
            SpawnAssetProp(root, "Window_Blinds", "Assets/_Project/Art/Meshes/Architecture/MESH_WindowBlinds.asset", mats.WindowBlinds, new Vector3(-2.38f, 1.55f, 0.35f), new Vector3(0f, 90f, 0f), new Vector3(1.3f, 1.1f, 1f));
            Mesh tubeM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_Neon", new Vector3(1.4f, 0.06f, 0.22f), 0.01f, 1f, false);
            MontageMeshUtil.SpawnMesh(root, "CeilingFluorescent", tubeM, art.NeonClinicCold, new Vector3(0f, 2.77f, 0.5f), Vector3.zero, Vector3.one);
            AddPointLight(root, "Light_FluorescentCold", new Vector3(0f, 2.55f, 0.5f), new Color(0.74f, 0.88f, 0.96f), 4.2f, 8.5f);
            AddPointLight(root, "Light_WindowAmberFill", new Vector3(-1.85f, 1.65f, 0.35f), new Color(1.0f, 0.72f, 0.42f), 3.6f, 5.5f);

            // Sillas de espera (asiento 0.45 m), reloj, papelera, maceta y tablero
            Mesh chairSeatM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_ChairSeat", new Vector3(0.48f, 0.06f, 0.46f), 0.015f, 1f);
            Mesh chairBackM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_ChairBack", new Vector3(0.48f, 0.44f, 0.06f), 0.015f, 1f);
            Mesh chairLegM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Wait_ChairLeg", new Vector3(0.44f, 0.42f, 0.40f), 0.01f, 1f);
            for (int c = 0; c < 3; c++)
            {
                float cz = -0.35f + c * 0.62f;
                var ch = new GameObject($"WaitChair_{c}").transform;
                ch.SetParent(root, false);
                ch.localPosition = new Vector3(2.02f, 0f, cz);
                ch.localEulerAngles = new Vector3(0f, -90f, 0f);
                MontageMeshUtil.SpawnMesh(ch, "Legs", chairLegM, mats.MetalBrushed, new Vector3(0f, 0.21f, 0f), Vector3.zero, Vector3.one);
                MontageMeshUtil.SpawnMesh(ch, "Seat", chairSeatM, pMats?.BusVinylSeat ?? mats.FabricSofa, new Vector3(0f, 0.45f, 0f), Vector3.zero, Vector3.one);
                MontageMeshUtil.SpawnMesh(ch, "Back", chairBackM, pMats?.BusVinylSeat ?? mats.FabricSofa, new Vector3(0f, 0.69f, -0.20f), Vector3.zero, Vector3.one);
            }
            SpawnAssetProp(root, "WallClock", "Assets/_Project/Art/Meshes/Props/MESH_WallClock.asset", mats.MetalBrushed, new Vector3(1.1f, 2.25f, 2.89f), Vector3.zero, Vector3.one);
            Mesh binM = MontageMeshUtil.BuildLatheMesh("MESH_Wait_Bin", new[] { new Vector2(0.14f, 0f), new Vector2(0.17f, 0.44f), new Vector2(0.15f, 0.44f), new Vector2(0.12f, 0.02f) }, 12);
            MontageMeshUtil.SpawnMesh(root, "TrashBin", binM, mats.MetalBrushed, new Vector3(2.15f, 0f, -1.25f), Vector3.zero, Vector3.one);
            SpawnVfxPrefab(root, "Assets/_Project/Prefabs/VFX/Shared/PF_VFX_Shared_SunShaft.prefab", new Vector3(-1.3f, 1.35f, 0.35f), new Vector3(32f, 90f, 0f));
            SpawnVfxPrefab(root, "Assets/_Project/Prefabs/VFX/Shared/PF_VFX_Shared_DustMotes_Pixel.prefab", new Vector3(-0.6f, 1.3f, 0.35f), Vector3.zero);

            // Gustavo niño (1.48 m) sentado balanceando pies (tizne y polvo en ropa)
            MontageHumanRigRefs gustavo = MontageCharacterRigBuilder.BuildRiggedCharacter(
                root, "Gustavo_Child_HospitalWait", new Vector3(1.86f, 0.26f, 0.27f), -92f, 1.48f,
                pMats?.BrickAdobePlasterDamaged ?? mats.ShirtOchre, mats.DenimJeans, mats.SkinNatural, mats.HairDark, mats.WoodDark,
                withFlashlight: false);
            gustavo.isSeatedDangling = true;
            gustavo.spine.localRotation = Quaternion.Euler(8f, 0f, 0f);
            gustavo.leftLeg.localRotation = Quaternion.Euler(-74f, 0f, 0f);
            gustavo.rightLeg.localRotation = Quaternion.Euler(-74f, 0f, 0f);
            res.Rigs.Add(gustavo);
            return root.gameObject;
        }

        private static GameObject BuildSet03CrashArea(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, MontageVehicleFactory.MaterialLibraryBundle veh, ref MontageSetsAResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_03_CrashArea", 600f);
            BuildSonoraRoadBase(root, mats, pMats, art, 170f, 170f);
            PopulateDesertFlora(root, mats, pMats, seed: 303);

            // Autobús PR03 reutilizado + pedestal vacío (sin estatua) + silueta gasolinera genérica
            MontageVehicleFactory.BuildCrashedBus(root, new Vector3(4.8f, 0f, 14f), 28f, veh, pMats?.GlassShattered, pMats?.PaintedMetalRustDamaged);
            Mesh pedBase = MontageMeshUtil.BuildBeveledWorldBox("MESH_Pedestal_Base", new Vector3(1.6f, 0.32f, 1.6f), 0.04f, 1f);
            Mesh pedCol = MontageMeshUtil.BuildBeveledWorldBox("MESH_Pedestal_Col", new Vector3(1.0f, 1.05f, 1.0f), 0.04f, 1f);
            MontageMeshUtil.SpawnMesh(root, "Pedestal_Empty_Base", pedBase, SafeMat(pMats?.PedestalConcrete, mats.ConcreteBlock), new Vector3(-6.2f, 0.16f, 15.5f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Pedestal_Empty_Col", pedCol, SafeMat(pMats?.PedestalConcrete, mats.ConcreteBlock), new Vector3(-6.2f, 0.84f, 15.5f), Vector3.zero, Vector3.one);

            // Gasolinera silueta genérica al fondo
            Mesh canopyM = MontageMeshUtil.BuildBeveledWorldBox("MESH_GasCanopy", new Vector3(11f, 0.45f, 6f), 0.05f, 1.5f);
            Mesh pillarM = MontageMeshUtil.BuildBeveledWorldBox("MESH_GasPillar", new Vector3(0.45f, 4.2f, 0.45f), 0.02f, 1f);
            MontageMeshUtil.SpawnMesh(root, "GasStation_Canopy", canopyM, pMats?.GasStationSheet ?? mats.ConcreteBlock, new Vector3(-11f, 4.3f, 29f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "GasStation_PillarL", pillarM, mats.MetalBrushed, new Vector3(-15f, 2.1f, 29f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "GasStation_PillarR", pillarM, mats.MetalBrushed, new Vector3(-7f, 2.1f, 29f), Vector3.zero, Vector3.one);

            // 2 patrullas genéricas con torretas + conos + cinta acordonado ondeante + equipaje
            GameObject p1 = MontageVehicleFactory.BuildPoliceCruiser(root, "Police_Cruiser_1", new Vector3(-3.8f, 0f, 8.2f), 142f, veh, out Light[] p1Lights);
            GameObject p2 = MontageVehicleFactory.BuildPoliceCruiser(root, "Police_Cruiser_2", new Vector3(8.5f, 0f, 21f), -135f, veh, out Light[] p2Lights);
            if (p1Lights != null) res.EmergencyLights.AddRange(p1Lights);
            if (p2Lights != null) res.EmergencyLights.AddRange(p2Lights);

            Mesh coneM = MontageMeshUtil.BuildLatheMesh("MESH_SafetyCone", new[] { new Vector2(0.18f, 0f), new Vector2(0.16f, 0.04f), new Vector2(0.05f, 0.56f), new Vector2(0.03f, 0.58f) }, 10);
            Mesh tapeM = MontageMeshUtil.BuildBeveledWorldBox("MESH_CordonTape", new Vector3(4.8f, 0.07f, 0.015f), 0.004f, 1f, false);
            for (int c = 0; c < 4; c++)
            {
                float x = -3.5f + c * 3.8f;
                MontageMeshUtil.SpawnMesh(root, $"Cone_{c}", coneM, art.VestOrange, new Vector3(x, 0f, 4.5f), Vector3.zero, Vector3.one);
                if (c < 3)
                {
                    GameObject tape = MontageMeshUtil.SpawnMesh(root, $"CordonTape_{c}", tapeM, art.CordonTapeYellow, new Vector3(x + 1.9f, 0.85f, 4.5f), Vector3.zero, Vector3.one);
                    res.WindSway.Add(tape.transform);
                }
            }
            SpawnAssetProp(root, "Dropped_Backpack", "Assets/_Project/Art/Meshes/Props/MESH_BackpackReporter.asset", mats.PatioDirt, new Vector3(1.1f, 0.14f, 7.6f), new Vector3(0f, 48f, 75f), Vector3.one);
            SpawnAssetProp(root, "Dropped_Suitcase", "Assets/_Project/Art/Meshes/Props/MESH_Suitcase_Lower.asset", mats.WoodDark, new Vector3(2.3f, 0.12f, 9.2f), new Vector3(0f, -32f, 0f), Vector3.one);

            // 3 rescatistas / policías con uniformes genéricos y linternas barriendo la zona
            for (int r = 0; r < 3; r++)
            {
                Vector3 pos = r == 0 ? new Vector3(1.6f, 0f, 11.2f) : (r == 1 ? new Vector3(-2.1f, 0f, 13.5f) : new Vector3(4.1f, 0f, 9.8f));
                Material matShirt = r == 1 ? art.PoliceDarkNavy : mats.ConcreteBlock;
                Material matVest = r == 1 ? art.PoliceGoldTrim : (r == 0 ? art.VestOrange : art.VestLime);
                MontageHumanRigRefs rig = MontageCharacterRigBuilder.BuildRiggedCharacter(
                    root, $"Rescuer_{r}", pos, r == 2 ? -55f : 25f, 1.75f, matShirt, art.PoliceDarkNavy, mats.SkinNatural, mats.HairDark, mats.WoodDark,
                    addVest: r != 1, addCap: true, accentMat: matVest, withFlashlight: true);
                rig.isFlashlightSweep = true;
                rig.phaseOffset = r * 1.4f;
                res.Rigs.Add(rig);
                if (rig.flashlightPivot != null) res.Flashlights.Add(rig.flashlightPivot);
            }
            return root.gameObject;
        }

        private static GameObject BuildSet04Posters(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, ref MontageSetsAResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_04_Posters", 900f);
            BuildSonoraRoadBase(root, mats, pMats, art, 150f, 150f);
            PopulateDesertFlora(root, mats, pMats, seed: 404);

            // P4 primer plano: poste 8 m con cartel A3 de Sofí a 1.5 m ante carretera vacía
            Mesh postM = MontageMeshUtil.BuildBeveledWorldBox("MESH_PosterPole", new Vector3(0.24f, 8.0f, 0.24f), 0.02f, 1.2f);
            MontageMeshUtil.SpawnMesh(root, "Pole_Sofi_8m", postM, mats.WoodDark, new Vector3(-0.95f, 4.0f, 3.8f), Vector3.zero, Vector3.one);
            Mesh a3M = MontageMeshUtil.BuildBeveledWorldBox("MESH_PosterA3", new Vector3(0.32f, 0.44f, 0.015f), 0.002f, 1.0f, false);
            GameObject sofiPole = MontageMeshUtil.SpawnMesh(root, "Poster_Sofi_Flutter", a3M, art.PosterSofi, new Vector3(-0.95f, 1.50f, 3.66f), new Vector3(0f, 180f, 1.5f), Vector3.one);
            res.WindSway.Add(sofiPole.transform);

            // P5: muro de estuco y escaparate cubierto por carteles superpuestos de los 5 niños
            Mesh wallM = MontageMeshUtil.BuildBeveledWorldBox("MESH_MissingWall", new Vector3(5.6f, 3.1f, 0.28f), 0.03f, 1.0f);
            Mesh glassM = MontageMeshUtil.BuildBeveledWorldBox("MESH_ShopGlass", new Vector3(2.1f, 2.0f, 0.05f), 0.01f, 1.0f, false);
            MontageMeshUtil.SpawnMesh(root, "StuccoWall_P5", wallM, SafeMat(pMats?.BrickAdobePlaster, mats.PlasterOchre), new Vector3(0.2f, 1.55f, 26.5f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "StorefrontGlass_P5", glassM, SafeMat(pMats?.GlassDirty, mats.WindowGlass), new Vector3(1.55f, 1.45f, 26.32f), Vector3.zero, Vector3.one);

            Material[] flyers = { art.PosterSofi, art.PosterKike, art.PosterCarlitos, art.PosterAlexito, art.PosterJuanda };
            for (int i = 0; i < 10; i++)
            {
                float px = -1.6f + (i % 5) * 0.78f + ((i / 5) * 0.16f);
                float py = i < 5 ? 1.85f : 1.24f;
                float pz = 26.34f - (i * 0.004f);
                float rotZ = ((i % 3) - 1) * 4.5f;
                GameObject flyer = MontageMeshUtil.SpawnMesh(root, $"Poster_Wall_{i}", a3M, flyers[i % flyers.Length], new Vector3(px, py, pz), new Vector3(0f, 180f, rotZ), Vector3.one * (i % 2 == 0 ? 1.05f : 0.92f));
                if (i % 3 == 0) res.WindSway.Add(flyer.transform);
            }
            return root.gameObject;
        }

        private static MontageVehicleFactory.MaterialLibraryBundle BuildVehicleBundle(
            MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats, MontageArtAssets.Bundle art)
        {
            return new MontageVehicleFactory.MaterialLibraryBundle
            {
                PlasterCream = SafeMat(mats.CeramicWhite, mats.PlasterOchre),
                PlasterDamaged = SafeMat(pMats?.BrickAdobePlasterDamaged, mats.ConcreteBlock),
                DarkMetal = SafeMat(art.PoliceDarkNavy, mats.WoodDark),
                MetalBrushed = SafeMat(mats.MetalBrushed, mats.ConcreteBlock),
                Rubber = SafeMat(mats.CarRubber, mats.WoodDark),
                GlassDark = SafeMat(mats.CarGlass, mats.WindowGlass),
                AccentRed = SafeMat(mats.EmissiveRedLED, art.EmissiveRed),
                EmissiveRed = art.EmissiveRed,
                EmissiveAmber = art.EmissiveAmber,
                DustParticleMat = SafeMat(mats.DustParticleAdditive, mats.PatioDirt)
            };
        }

        private static Transform CreateSetRoot(Transform parent, string name, float posX)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(posX, 0f, 0f);
            return go.transform;
        }

        private static void BuildSonoraRoadBase(Transform root, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats, MontageArtAssets.Bundle art, float w, float l)
        {
            Mesh terrainM = MontageMeshUtil.BuildSonoraTerrainMesh($"MESH_Terrain_{root.name}", w, l, 28, 28, 4.2f);
            MontageMeshUtil.SpawnMesh(root, "Ground_Sonora", terrainM, SafeMat(pMats?.SonoraDirtStone, mats.PatioDirt), new Vector3(0f, -0.02f, l * 0.35f), Vector3.zero, Vector3.one);
            Mesh roadM = MontageMeshUtil.BuildBeveledWorldBox($"MESH_Road_{root.name}", new Vector3(6.8f, 0.08f, l), 0.02f, 2.0f);
            Mesh shoulderM = MontageMeshUtil.BuildBeveledWorldBox($"MESH_Shoulder_{root.name}", new Vector3(9.4f, 0.05f, l), 0.02f, 2.0f);
            Mesh stripeM = MontageMeshUtil.BuildBeveledWorldBox($"MESH_Stripe_{root.name}", new Vector3(0.12f, 0.01f, 3.2f), 0.002f, 1.0f, false);
            MontageMeshUtil.SpawnMesh(root, "Highway_Shoulder", shoulderM, art.RoadShoulderGravel, new Vector3(0f, 0.01f, l * 0.35f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Highway_Asphalt", roadM, SafeMat(pMats?.AsphaltRoad, mats.ConcreteBlock), new Vector3(0f, 0.04f, l * 0.35f), Vector3.zero, Vector3.one);
            for (float z = -8f; z < l * 0.78f; z += 7.5f)
                MontageMeshUtil.SpawnMesh(root, $"RoadStripe_{z:F0}", stripeM, art.RoadStripeYellow, new Vector3(0f, 0.082f, z), Vector3.zero, Vector3.one);
        }

        private static void SpawnRidge(Transform parent, string name, Vector3 pos, float w, float h, int segs, int seed, Material mat)
        {
            Mesh m = MontageMeshUtil.BuildRidgeSilhouetteMesh($"MESH_{name}", w, h, 10f, segs, seed);
            MontageMeshUtil.SpawnMesh(parent, name, m, mat, pos, Vector3.zero, Vector3.one);
        }

        private static void PopulateDesertFlora(Transform root, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats, int seed)
        {
            var rng = new System.Random(seed);
            for (int i = 0; i < 16; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float x = side * (6.8f + (float)rng.NextDouble() * 18f);
                float z = 4f + (float)rng.NextDouble() * 58f;
                float sc = 0.75f + (float)rng.NextDouble() * 0.65f;
                string asset = i % 3 == 0 ? "Assets/_Project/Art/Meshes/Props/MESH_Saguaro.asset" : "Assets/_Project/Art/Meshes/Props/MESH_Mesquite_Canopy.asset";
                Material m = i % 3 == 0 ? mats.FoliageDesert : SafeMat(mats.MesquiteBark, pMats?.SonoraDirtStone);
                SpawnAssetProp(root, $"Flora_{i}", asset, m, new Vector3(x, 0f, z), new Vector3(0f, (float)rng.NextDouble() * 360f, 0f), Vector3.one * sc);
            }
        }

        internal static GameObject SpawnAssetProp(Transform parent, string name, string meshAssetPath, Material mat, Vector3 localPos, Vector3 euler, Vector3 scale)
        {
            Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath)
                  ?? MontageMeshUtil.BuildBeveledWorldBox($"MESH_Fallback_{name}", new Vector3(0.4f, 0.4f, 0.4f), 0.03f, 1f);
            return MontageMeshUtil.SpawnMesh(parent, name, m, mat, localPos, euler, scale);
        }

        internal static Light AddPointLight(Transform parent, string name, Vector3 localPos, Color col, float intensity, float range)
        {
            var l = new GameObject(name).AddComponent<Light>();
            l.transform.SetParent(parent, false);
            l.transform.localPosition = localPos;
            l.type = LightType.Point; l.color = col; l.intensity = intensity; l.range = range; l.shadows = LightShadows.None;
            return l;
        }

        internal static void SpawnVfxPrefab(Transform parent, string assetPath, Vector3 localPos, Vector3 euler)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null) return;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.transform.localPosition = localPos;
            inst.transform.localEulerAngles = euler;
        }

        internal static Material SafeMat(Material primary, Material fallback)
        {
            return primary != null ? primary : fallback;
        }

        internal static void GroundAndVerifySet(GameObject setRoot)
        {
            if (setRoot == null) return;
            foreach (Renderer r in setRoot.GetComponentsInChildren<Renderer>(true))
            {
                if (r.sharedMaterial == null) Debug.LogError($"[MUUKIA Montage] Material nulo en {r.name} ({setRoot.name}).");
            }
        }
    }
}
#endif
