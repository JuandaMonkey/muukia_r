#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    public struct MontageSetsBResult
    {
        public GameObject[] Sets; // Set_05..Set_09
        public List<Transform> WindSway;
        public List<Transform> TapeReels;
        public List<Transform> NewspaperPages;
        public GameObject ChildReflectionObj;
        public GameObject AdultReflectionObj;
        public List<MontageHumanRigRefs> Rigs;
    }

    /// <summary>
    /// Modela los Sets 5–9 de MONTAGE_01 aislados a X = 1200, 1500, 1800, 2100, 2400 m.
    /// </summary>
    public static class MontageSetsB
    {
        public static MontageSetsBResult Build(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats, MontageArtAssets.Bundle art)
        {
            var res = new MontageSetsBResult
            {
                Sets = new GameObject[5],
                WindSway = new List<Transform>(),
                TapeReels = new List<Transform>(),
                NewspaperPages = new List<Transform>(),
                Rigs = new List<MontageHumanRigRefs>()
            };

            res.Sets[0] = BuildSet05Archive(envRoot, mats, pMats, art, ref res);
            res.Sets[1] = BuildSet06Corridor(envRoot, mats, pMats, art, ref res);
            res.Sets[2] = BuildSet07MotherRoom(envRoot, mats, pMats, art, ref res);
            res.Sets[3] = BuildSet08SofiRoom(envRoot, mats, pMats, art, ref res);
            res.Sets[4] = BuildSet09Reflection(envRoot, mats, pMats, art, ref res);

            for (int i = 0; i < res.Sets.Length; i++) MontageSetsA.GroundAndVerifySet(res.Sets[i]);
            return res;
        }

        private static GameObject BuildSet05Archive(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, ref MontageSetsBResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_05_Archive", 1200f);

            // Cuarto oscuro de archivo 4.5 x 4.5 x 2.7 m con lámpara cálida de escritorio
            BuildEnclosedRoom(root, "Archive", 4.5f, 4.5f, 2.7f, mats.TileFloor, mats.PlasterOchre, mats.WallBaseboard, mats.ConcreteBlock);

            Mesh deskTopM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Arch_DeskTop", new Vector3(1.55f, 0.06f, 0.84f), 0.015f, 1f);
            Mesh deskLegM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Arch_DeskLeg", new Vector3(0.08f, 0.72f, 0.72f), 0.01f, 1f);
            MontageMeshUtil.SpawnMesh(root, "DeskTop", deskTopM, mats.WoodDark, new Vector3(0f, 0.75f, 0.6f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "DeskLeg_L", deskLegM, mats.WoodDark, new Vector3(-0.68f, 0.36f, 0.6f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "DeskLeg_R", deskLegM, mats.WoodDark, new Vector3(0.68f, 0.36f, 0.6f), Vector3.zero, Vector3.one);

            // Archivero metálico con cajones + mapa de Sonora clavado en pared
            Mesh cabM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Arch_Cab", new Vector3(0.52f, 1.38f, 0.62f), 0.02f, 1f);
            MontageMeshUtil.SpawnMesh(root, "FilingCabinet", cabM, mats.MetalBrushed, new Vector3(-1.35f, 0.69f, 1.45f), Vector3.zero, Vector3.one);
            Mesh mapM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Arch_Map", new Vector3(1.45f, 1.05f, 0.02f), 0.004f, 1f, false);
            MontageMeshUtil.SpawnMesh(root, "WallMap_Sonora", mapM, art.SonoraMap, new Vector3(0.1f, 1.58f, 2.12f), Vector3.zero, Vector3.one);

            // Lámpara articulada de escritorio + foco cálido focal sobre los periódicos
            Mesh lampBase = MontageMeshUtil.BuildLatheMesh("MESH_LampBase", new[] { new Vector2(0.09f, 0f), new Vector2(0.08f, 0.03f), new Vector2(0.018f, 0.05f), new Vector2(0.018f, 0.42f) }, 10);
            Mesh lampShade = MontageMeshUtil.BuildLatheMesh("MESH_LampShade", new[] { new Vector2(0.03f, 0f), new Vector2(0.11f, -0.09f), new Vector2(0.09f, -0.09f), new Vector2(0.02f, 0f) }, 12);
            MontageMeshUtil.SpawnMesh(root, "DeskLamp_Arm", lampBase, mats.MetalBrushed, new Vector3(0.55f, 0.78f, 0.86f), new Vector3(12f, -35f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "DeskLamp_Shade", lampShade, art.PoliceDarkNavy, new Vector3(0.45f, 1.18f, 0.74f), new Vector3(32f, -35f, 0f), Vector3.one);
            MontageSetsA.AddPointLight(root, "Light_DeskAmber", new Vector3(0.18f, 1.24f, 0.60f), new Color(1.0f, 0.74f, 0.40f), 4.8f, 4.5f);

            // Grabadora de carretes / casete con 2 carretes giratorios (EvaluateAt)
            Mesh recBody = MontageMeshUtil.BuildBeveledWorldBox("MESH_TapeRec", new Vector3(0.32f, 0.08f, 0.22f), 0.01f, 1f);
            Mesh reelM = MontageMeshUtil.BuildLatheMesh("MESH_TapeReel", new[] { new Vector2(0.015f, -0.01f), new Vector2(0.055f, -0.01f), new Vector2(0.055f, 0.01f), new Vector2(0.015f, 0.01f) }, 12);
            MontageMeshUtil.SpawnMesh(root, "ReelRecorder_Body", recBody, art.PoliceDarkNavy, new Vector3(-0.46f, 0.82f, 0.70f), new Vector3(0f, 18f, 0f), Vector3.one);
            GameObject rL = MontageMeshUtil.SpawnMesh(root, "TapeReel_L", reelM, mats.MetalBrushed, new Vector3(-0.52f, 0.865f, 0.72f), Vector3.zero, Vector3.one);
            GameObject rR = MontageMeshUtil.SpawnMesh(root, "TapeReel_R", reelM, mats.MetalBrushed, new Vector3(-0.40f, 0.865f, 0.68f), Vector3.zero, Vector3.one);
            res.TapeReels.Add(rL.transform);
            res.TapeReels.Add(rR.transform);

            // 4 periódicos genéricos por fecha que cambian durante P6 + carpetas y tazas
            Mesh paperM = MontageMeshUtil.BuildBeveledWorldBox("MESH_NewspaperSheet", new Vector3(0.46f, 0.008f, 0.36f), 0.001f, 1f, false);
            Material[] newsMats = { art.Newspaper1999, art.Newspaper2003, art.Newspaper2007, art.Newspaper2011 };
            for (int n = 0; n < 4; n++)
            {
                GameObject np = MontageMeshUtil.SpawnMesh(root, $"Newspaper_Year_{n}", paperM, newsMats[n], new Vector3(0.02f, 0.785f + n * 0.002f, 0.56f), new Vector3(0f, -6f + n * 4f, 0f), Vector3.one);
                np.SetActive(n == 0);
                res.NewspaperPages.Add(np.transform);
            }
            Mesh folderM = MontageMeshUtil.BuildBeveledWorldBox("MESH_CaseFolder", new Vector3(0.24f, 0.025f, 0.32f), 0.003f, 1f);
            MontageMeshUtil.SpawnMesh(root, "Folder_Stack", folderM, mats.PaperPrinted, new Vector3(0.42f, 0.79f, 0.45f), new Vector3(0f, 14f, 0f), Vector3.one);
            Mesh mugM = MontageMeshUtil.BuildLatheMesh("MESH_CoffeeMug", new[] { new Vector2(0.036f, 0f), new Vector2(0.038f, 0.095f), new Vector2(0.032f, 0.095f), new Vector2(0.030f, 0.01f) }, 10);
            MontageMeshUtil.SpawnMesh(root, "Mug_Coffee", mugM, mats.CeramicWhite, new Vector3(-0.34f, 0.78f, 0.42f), Vector3.zero, Vector3.one);
            return root.gameObject;
        }

        private static GameObject BuildSet06Corridor(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, ref MontageSetsBResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_06_Corridor", 1500f);

            // Pasillo hospitalario 2.4 m ancho x 24 m largo x 2.8 m alto
            Mesh floorM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Corr_Floor", new Vector3(2.4f, 0.14f, 24f), 0.01f, 3.0f);
            Mesh ceilM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Corr_Ceil", new Vector3(2.6f, 0.14f, 24f), 0.01f, 2.0f);
            Mesh wallM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Corr_SideWall", new Vector3(0.18f, 2.8f, 24f), 0.01f, 3.0f);
            Mesh endWallM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Corr_EndWall", new Vector3(2.4f, 2.8f, 0.18f), 0.01f, 1.0f);
            MontageMeshUtil.SpawnMesh(root, "Floor_Corridor", floorM, MontageSetsA.SafeMat(mats.TileFloor, pMats?.TileFloor), new Vector3(0f, -0.07f, 11f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Ceiling_Corridor", ceilM, mats.ConcreteBlock, new Vector3(0f, 2.87f, 11f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_L", wallM, mats.PlasterHallway ?? mats.PlasterOchre, new Vector3(-1.28f, 1.4f, 11f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_R", wallM, mats.PlasterHallway ?? mats.PlasterOchre, new Vector3(1.28f, 1.4f, 11f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_FarEnd", endWallM, mats.PlasterHallway ?? mats.PlasterOchre, new Vector3(0f, 1.4f, 22.9f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_BehindCam", endWallM, mats.PlasterHallway ?? mats.PlasterOchre, new Vector3(0f, 1.4f, -0.9f), Vector3.zero, Vector3.one);

            Mesh gurneyBed = MontageMeshUtil.BuildBeveledWorldBox("MESH_Gurney", new Vector3(0.76f, 0.18f, 1.88f), 0.03f, 1f);
            Mesh gurneyLeg = MontageMeshUtil.BuildBeveledWorldBox("MESH_GurneyLegs", new Vector3(0.64f, 0.44f, 1.56f), 0.02f, 1f);
            Mesh tubeM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Corr_Neon", new Vector3(1.2f, 0.05f, 0.22f), 0.01f, 1f, false);
            Mesh signM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Corr_Sign", new Vector3(0.55f, 0.16f, 0.04f), 0.005f, 1f, false);

            for (int i = 0; i < 4; i++)
            {
                float z = 3.5f + i * 5.0f;
                MontageSetsA.SpawnAssetProp(root, $"Door_L_{i}", "Assets/_Project/Art/Meshes/Architecture/MESH_DoorFrame.asset", mats.WoodDark, new Vector3(-1.17f, 1.05f, z), new Vector3(0f, 90f, 0f), new Vector3(1.1f, 1f, 1f));
                MontageSetsA.SpawnAssetProp(root, $"DoorLeaf_L_{i}", "Assets/_Project/Art/Meshes/Architecture/MESH_DoorLeaf_Int.asset", mats.WoodDoor, new Vector3(-1.15f, 1.05f, z), new Vector3(0f, 90f, 0f), new Vector3(1.1f, 1f, 1f));
                MontageMeshUtil.SpawnMesh(root, $"Neon_{i}", tubeM, art.NeonClinicCold, new Vector3(0f, 2.78f, z), Vector3.zero, Vector3.one);
                MontageSetsA.AddPointLight(root, $"Light_Corr_{i}", new Vector3(0f, 2.45f, z), new Color(0.72f, 0.87f, 0.96f), 3.6f, 8.5f);
            }
            MontageMeshUtil.SpawnMesh(root, "Sign_Alcove", signM, art.CorridorSignage, new Vector3(0f, 2.35f, 8.5f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Gurney_Base_1", gurneyLeg, mats.MetalBrushed, new Vector3(0.76f, 0.22f, 7.2f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Gurney_Top_1", gurneyBed, mats.CeramicWhite, new Vector3(0.76f, 0.50f, 7.2f), Vector3.zero, Vector3.one);

            // Madre (1.60 m) caminando por el pasillo + 2 siluetas clínicas lejanas
            MontageHumanRigRefs mother = MontageCharacterRigBuilder.BuildRiggedCharacter(
                root, "Mother_Walking_Corridor", new Vector3(-0.08f, 0f, 3.8f), 0f, 1.60f,
                art.MotherBlueSweater, mats.WoodDark, mats.SkinNatural, mats.HairDark, mats.WoodDark,
                addMotherBun: true, hunchedMother: false, addVest: false, addCap: false, accentMat: null, withFlashlight: false);
            mother.isWalking = true;
            mother.speedScale = 0.72f;
            res.Rigs.Add(mother);

            MontageHumanRigRefs staff = MontageCharacterRigBuilder.BuildRiggedCharacter(
                root, "Staff_Corridor_Far", new Vector3(0.55f, 0f, 15.8f), 180f, 1.72f,
                mats.CeramicWhite, mats.CeramicWhite, mats.SkinNatural, mats.HairDark, mats.CeramicWhite,
                withFlashlight: false);
            res.Rigs.Add(staff);
            return root.gameObject;
        }

        private static GameObject BuildSet07MotherRoom(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, ref MontageSetsBResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_07_MotherRoom", 1800f);
            BuildEnclosedRoom(root, "MotherRoom", 3.0f, 3.5f, 2.7f, mats.TileFloor, mats.PlasterOchre, mats.WallBaseboard, mats.ConcreteBlock);

            // Cama pegada a pared izquierda + mesa de noche con frasco genérico y vaso
            MontageSetsA.SpawnAssetProp(root, "Bed_Frame", "Assets/_Project/Art/Meshes/Props/MESH_Bed_Frame.asset", mats.WoodDark, new Vector3(-0.72f, 0f, 0.35f), Vector3.zero, Vector3.one);
            MontageSetsA.SpawnAssetProp(root, "Bed_Mattress", "Assets/_Project/Art/Meshes/Props/MESH_Bed_Mattress.asset", mats.FabricSheet ?? mats.CeramicWhite, new Vector3(-0.72f, 0.36f, 0.35f), Vector3.zero, Vector3.one);
            MontageSetsA.SpawnAssetProp(root, "Bed_Pillow", "Assets/_Project/Art/Meshes/Props/MESH_Pillow.asset", mats.CeramicWhite, new Vector3(-0.72f, 0.56f, 1.02f), Vector3.zero, Vector3.one);

            Mesh standM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Nightstand", new Vector3(0.46f, 0.54f, 0.44f), 0.02f, 1f);
            MontageMeshUtil.SpawnMesh(root, "Nightstand", standM, mats.WoodDark, new Vector3(0.32f, 0.27f, 1.05f), Vector3.zero, Vector3.one);
            MontageSetsA.SpawnAssetProp(root, "MedBottle_Generic", "Assets/_Project/Art/Meshes/Props/MESH_MedBottle.asset", mats.PillAmber ?? mats.WoodDoor, new Vector3(0.24f, 0.58f, 1.02f), Vector3.zero, Vector3.one);
            MontageSetsA.SpawnAssetProp(root, "WaterGlass", "Assets/_Project/Art/Meshes/Props/MESH_WaterGlass.asset", mats.GlassWater ?? mats.WindowGlass, new Vector3(0.42f, 0.58f, 1.08f), Vector3.zero, Vector3.one);

            // Ventana derecha con cortina mecida por viento + luz lateral dura y polvo cuadrado
            MontageSetsA.SpawnAssetProp(root, "WindowFrame", "Assets/_Project/Art/Meshes/Architecture/MESH_WindowFrame.asset", mats.WoodDark, new Vector3(1.42f, 1.45f, 0.2f), new Vector3(0f, -90f, 0f), Vector3.one);
            Mesh curtainM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Curtain", new Vector3(0.03f, 1.75f, 0.72f), 0.005f, 1f, false);
            GameObject curtain = MontageMeshUtil.SpawnMesh(root, "Curtain_Sway", curtainM, mats.FabricCurtain ?? mats.CeramicWhite, new Vector3(1.36f, 1.40f, 0.22f), Vector3.zero, Vector3.one);
            res.WindSway.Add(curtain.transform);
            MontageSetsA.SpawnVfxPrefab(root, "Assets/_Project/Prefabs/VFX/Shared/PF_VFX_Shared_SunShaft.prefab", new Vector3(0.85f, 1.4f, 0.2f), new Vector3(34f, -90f, 0f));
            MontageSetsA.SpawnVfxPrefab(root, "Assets/_Project/Prefabs/VFX/Shared/PF_VFX_Shared_DustMotes_Pixel.prefab", new Vector3(0.25f, 1.25f, 0.2f), Vector3.zero);
            MontageSetsA.AddPointLight(root, "Light_MotherSideAmber", new Vector3(1.05f, 1.65f, 0.2f), new Color(1.0f, 0.76f, 0.46f), 4.2f, 5.0f);

            // Silla con suéter azul doblado
            MontageSetsA.SpawnAssetProp(root, "Chair_Frame", "Assets/_Project/Art/Meshes/Props/MESH_Chair_Frame.asset", mats.WoodDark, new Vector3(0.85f, 0f, -0.82f), new Vector3(0f, -35f, 0f), Vector3.one);
            MontageSetsA.SpawnAssetProp(root, "Chair_Seat", "Assets/_Project/Art/Meshes/Props/MESH_Chair_Seat.asset", mats.WoodDoor, new Vector3(0.85f, 0.45f, -0.82f), new Vector3(0f, -35f, 0f), Vector3.one);
            MontageSetsA.SpawnAssetProp(root, "Sweater_Folded", "Assets/_Project/Art/Meshes/Props/MESH_ShirtFolded.asset", art.MotherBlueSweater, new Vector3(0.85f, 0.50f, -0.82f), new Vector3(0f, -20f, 0f), Vector3.one);

            // Mamá envejecida y encorvada (1.58 m) abrazando foto enmarcada de Sofí
            MontageHumanRigRefs motherAged = MontageCharacterRigBuilder.BuildRiggedCharacter(
                root, "Mother_Aged_Room", new Vector3(-0.34f, 0.24f, 0.15f), 85f, 1.58f,
                art.MotherBlueSweater, mats.WoodDark, mats.SkinNatural, mats.MotherHairGray ?? mats.ConcreteBlock, mats.WoodDark,
                addMotherBun: true, hunchedMother: true, addVest: false, addCap: false, accentMat: null, withFlashlight: false);
            motherAged.isWeeping = true;
            motherAged.isClutchingPhoto = true;
            motherAged.leftLeg.localRotation = Quaternion.Euler(-76f, 0f, 0f);
            motherAged.rightLeg.localRotation = Quaternion.Euler(-76f, 0f, 0f);

            Mesh frameM = MontageMeshUtil.BuildBeveledWorldBox("MESH_SofiFrame", new Vector3(0.20f, 0.26f, 0.025f), 0.005f, 1f);
            Mesh photoM = MontageMeshUtil.BuildBeveledWorldBox("MESH_SofiPhotoPlane", new Vector3(0.16f, 0.22f, 0.006f), 0.001f, 1f, false);
            MontageMeshUtil.SpawnMesh(motherAged.chest, "Held_SofiFrame", frameM, mats.WoodDark, new Vector3(0f, 0.04f, 0.24f), new Vector3(-18f, 180f, 0f), Vector3.one);
            MontageMeshUtil.SpawnMesh(motherAged.chest, "Held_SofiPhoto", photoM, art.FramedSofiPhoto, new Vector3(0f, 0.04f, 0.224f), new Vector3(-18f, 180f, 0f), Vector3.one);
            res.Rigs.Add(motherAged);
            return root.gameObject;
        }

        private static GameObject BuildSet08SofiRoom(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, ref MontageSetsBResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_08_SofiRoom", 2100f);
            BuildEnclosedRoom(root, "SofiRoom", 3.0f, 3.5f, 2.7f, mats.TileFloor, mats.PlasterOchre, mats.WallBaseboard, mats.ConcreteBlock);

            // Cama intacta con colcha y peluche estilizado
            MontageSetsA.SpawnAssetProp(root, "Sofi_BedFrame", "Assets/_Project/Art/Meshes/Props/MESH_Bed_Frame.asset", mats.WoodDoor, new Vector3(-0.78f, 0f, 0.35f), Vector3.zero, new Vector3(0.95f, 1f, 0.95f));
            MontageSetsA.SpawnAssetProp(root, "Sofi_Mattress", "Assets/_Project/Art/Meshes/Props/MESH_Bed_Mattress.asset", art.QuiltPink, new Vector3(-0.78f, 0.36f, 0.35f), Vector3.zero, new Vector3(0.95f, 1f, 0.95f));
            MontageSetsA.SpawnAssetProp(root, "Sofi_Pillow", "Assets/_Project/Art/Meshes/Props/MESH_Pillow.asset", mats.CeramicWhite, new Vector3(-0.78f, 0.56f, 1.0f), Vector3.zero, Vector3.one);
            Mesh plushM = MontageMeshUtil.BuildLatheMesh("MESH_SofiPlush", new[] { new Vector2(0.08f, 0f), new Vector2(0.09f, 0.14f), new Vector2(0.05f, 0.19f), new Vector2(0.07f, 0.27f), new Vector2(0.01f, 0.32f) }, 12);
            MontageMeshUtil.SpawnMesh(root, "PlushToy_Sofi", plushM, mats.FabricSofa, new Vector3(-0.62f, 0.54f, 0.85f), new Vector3(-12f, 25f, 0f), Vector3.one);

            // Dibujos infantiles pegados en la pared + repisa de listones y juguetes
            Mesh drawM = MontageMeshUtil.BuildBeveledWorldBox("MESH_ChildDrawing", new Vector3(0.32f, 0.24f, 0.01f), 0.002f, 1f, false);
            MontageMeshUtil.SpawnMesh(root, "Drawing_Bus", drawM, art.ChildDrawingBus, new Vector3(-1.39f, 1.48f, 0.15f), new Vector3(0f, -90f, 3f), Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Drawing_Deer", drawM, art.ChildDrawingDeer, new Vector3(-1.39f, 1.42f, -0.30f), new Vector3(0f, -90f, -4f), Vector3.one);
            Mesh shelfM = MontageMeshUtil.BuildBeveledWorldBox("MESH_RibbonShelf", new Vector3(0.88f, 0.04f, 0.22f), 0.01f, 1f);
            MontageMeshUtil.SpawnMesh(root, "WallShelf", shelfM, mats.WoodDoor, new Vector3(0.15f, 1.55f, 1.62f), Vector3.zero, Vector3.one);

            // Tocador / cómoda polvorienta con HUECO RECTANGULAR LIMPIO 0.22 x 0.16 m donde falta el espejo portátil
            Mesh dresserM = MontageMeshUtil.BuildBeveledWorldBox("MESH_SofiDresser", new Vector3(1.12f, 0.84f, 0.46f), 0.02f, 1f);
            Mesh dustyLayerM = MontageMeshUtil.BuildBeveledWorldBox("MESH_DresserDustTop", new Vector3(1.08f, 0.012f, 0.42f), 0.002f, 1f, false);
            Mesh cleanSpotM = MontageMeshUtil.BuildBeveledWorldBox("MESH_EmptyMirrorSpot", new Vector3(0.22f, 0.015f, 0.16f), 0.002f, 1f, false);
            MontageMeshUtil.SpawnMesh(root, "SofiDresser", dresserM, mats.WoodDark, new Vector3(0.62f, 0.42f, 1.38f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Dresser_DustSurface", dustyLayerM, art.DustyWoodTop, new Vector3(0.62f, 0.846f, 1.38f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "EmptyMirrorSpot_DustClean", cleanSpotM, art.DustCleanSpot, new Vector3(0.56f, 0.854f, 1.36f), new Vector3(0f, -8f, 0f), Vector3.one);

            MontageSetsA.SpawnAssetProp(root, "Sofi_Window", "Assets/_Project/Art/Meshes/Architecture/MESH_WindowFrame.asset", mats.WoodDark, new Vector3(1.42f, 1.45f, 0.15f), new Vector3(0f, -90f, 0f), Vector3.one);
            MontageSetsA.SpawnVfxPrefab(root, "Assets/_Project/Prefabs/VFX/Shared/PF_VFX_Shared_SunShaft.prefab", new Vector3(0.85f, 1.38f, 0.35f), new Vector3(36f, -90f, 0f));
            MontageSetsA.SpawnVfxPrefab(root, "Assets/_Project/Prefabs/VFX/Shared/PF_VFX_Shared_DustMotes_Pixel.prefab", new Vector3(0.42f, 1.15f, 0.85f), Vector3.zero);
            MontageSetsA.AddPointLight(root, "Light_SofiSunSpot", new Vector3(0.62f, 1.65f, 0.95f), new Color(1.0f, 0.82f, 0.56f), 4.5f, 4.8f);
            return root.gameObject;
        }

        private static GameObject BuildSet09Reflection(
            Transform envRoot, MaterialFactory.MaterialLibrary mats, PrologueMaterialLibrarySO pMats,
            MontageArtAssets.Bundle art, ref MontageSetsBResult res)
        {
            var root = CreateSetRoot(envRoot, "Set_09_Reflection", 2400f);

            // Fondo nocturno de ventana crepuscular + vidrio con lluvia + Match Cut Niño -> Adulto (1.80 m)
            Mesh backWallM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Refl_Back", new Vector3(5.0f, 3.4f, 0.2f), 0.02f, 1f);
            Mesh floorM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Refl_Floor", new Vector3(5.0f, 0.14f, 5.0f), 0.01f, 1f);
            Mesh paneM = MontageMeshUtil.BuildBeveledWorldBox("MESH_Refl_RainGlass", new Vector3(1.48f, 1.68f, 0.03f), 0.005f, 1f, false);
            MontageMeshUtil.SpawnMesh(root, "NightBackdrop", backWallM, art.DarkBackdrop, new Vector3(0f, 1.6f, 2.8f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Floor_Refl", floorM, mats.WoodDark, new Vector3(0f, -0.07f, 0.8f), Vector3.zero, Vector3.one);
            MontageSetsA.SpawnAssetProp(root, "Refl_WindowFrame", "Assets/_Project/Art/Meshes/Architecture/MESH_WindowFrame.asset", mats.WoodDark, new Vector3(0f, 1.52f, 1.15f), Vector3.zero, new Vector3(1.25f, 1.25f, 1f));
            MontageMeshUtil.SpawnMesh(root, "Refl_RainPane", paneM, art.RainGlassPane, new Vector3(0f, 1.52f, 1.15f), Vector3.zero, Vector3.one);

            MontageSetsA.AddPointLight(root, "Light_ReflRimBlue", new Vector3(-0.95f, 1.95f, 0.55f), new Color(0.55f, 0.72f, 0.92f), 3.4f, 5.5f);
            MontageSetsA.AddPointLight(root, "Light_ReflWarmInterior", new Vector3(0.85f, 1.45f, 0.45f), new Color(0.95f, 0.68f, 0.38f), 2.8f, 5.0f);

            MontageHumanRigRefs childRefl = MontageCharacterRigBuilder.BuildRiggedCharacter(
                root, "Gustavo_Child_Reflection", new Vector3(0f, 0f, 1.85f), 174f, 1.48f,
                pMats?.BrickAdobePlasterDamaged ?? mats.ShirtOchre, mats.DenimJeans, mats.SkinNatural, mats.HairDark, mats.WoodDark,
                withFlashlight: false);
            MontageHumanRigRefs adultRefl = MontageCharacterRigBuilder.BuildRiggedCharacter(
                root, "Gustavo_Adult_Reflection", new Vector3(0f, 0f, 1.85f), 174f, 1.80f,
                art.MotherBlueSweater, mats.DenimJeans, mats.SkinNatural, mats.HairDark, mats.WoodDark,
                withFlashlight: false);
            adultRefl.root.gameObject.SetActive(false);

            res.ChildReflectionObj = childRefl.root.gameObject;
            res.AdultReflectionObj = adultRefl.root.gameObject;
            res.Rigs.Add(childRefl);
            res.Rigs.Add(adultRefl);
            return root.gameObject;
        }

        private static Transform CreateSetRoot(Transform parent, string name, float posX)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(posX, 0f, 0f);
            return go.transform;
        }

        private static void BuildEnclosedRoom(
            Transform root, string tag, float w, float l, float h,
            Material floorMat, Material wallMat, Material baseMat, Material ceilMat)
        {
            Mesh fl = MontageMeshUtil.BuildBeveledWorldBox($"MESH_{tag}_Floor", new Vector3(w, 0.14f, l), 0.01f, 2f);
            Mesh cl = MontageMeshUtil.BuildBeveledWorldBox($"MESH_{tag}_Ceil", new Vector3(w + 0.2f, 0.14f, l + 0.2f), 0.01f, 1f);
            Mesh wz = MontageMeshUtil.BuildBeveledWorldBox($"MESH_{tag}_WallZ", new Vector3(w, h, 0.18f), 0.01f, 1f);
            Mesh wx = MontageMeshUtil.BuildBeveledWorldBox($"MESH_{tag}_WallX", new Vector3(0.18f, h, l), 0.01f, 1f);
            Mesh bz = MontageMeshUtil.BuildBeveledWorldBox($"MESH_{tag}_BaseZ", new Vector3(w - 0.1f, 0.12f, 0.04f), 0.008f, 1.5f);
            MontageMeshUtil.SpawnMesh(root, "Floor", fl, floorMat, new Vector3(0f, -0.07f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Ceiling", cl, ceilMat, new Vector3(0f, h + 0.07f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_N", wz, wallMat, new Vector3(0f, h * 0.5f, l * 0.5f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_S", wz, wallMat, new Vector3(0f, h * 0.5f, -l * 0.5f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_W", wx, wallMat, new Vector3(-w * 0.5f, h * 0.5f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Wall_E", wx, wallMat, new Vector3(w * 0.5f, h * 0.5f, 0f), Vector3.zero, Vector3.one);
            MontageMeshUtil.SpawnMesh(root, "Baseboard_N", bz, baseMat, new Vector3(0f, 0.06f, l * 0.5f - 0.1f), Vector3.zero, Vector3.one);
        }
    }
}
#endif
