#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye los 5 prefabs de equipaje, maleta abierta, mesa de medicamentos, pistas opcionales,
    /// props domésticos, sedán con LODGroup y luces apagadas, vegetación desértica y VFX solares.
    /// </summary>
    public static class PrefabFactory_Props
    {
        public const string PropsDir = "Assets/_Project/Prefabs/Props";
        public const string InteractDir = "Assets/_Project/Prefabs/Interactables";
        public const string VfxDir = "Assets/_Project/Prefabs/VFX";

        public sealed class PropsPrefabLibrary
        {
            public GameObject SuitcaseTarget;
            public GameObject PackCamisas, PackCamara, PackCargadores, PackLibretas, PackEquipoReportero;
            public GameObject MedicineTableSet;
            public GameObject ClueCalendar, ClueFamilyPhoto, ClueFatherWatch, CluePrescriptionNote, ClueReligiousStamp;
            public GameObject HouseKeys, Book, Mug, DeskLamp, PottedPlant;
            public GameObject SedanGustavo, PatioGate, Mesquite, Saguaro, Agave;
            public GameObject SonoraHorizon, UtilityPole, DesertBush;
            public GameObject SunShaftMorning, DustMotes;
        }

        public static PropsPrefabLibrary BuildAllPropsPrefabs(
            MeshFactory.MeshLibrary meshes,
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio)
        {
            BuildReflect.EnsureDir(PropsDir);
            BuildReflect.EnsureDir(InteractDir);
            BuildReflect.EnsureDir(VfxDir);

            var lib = new PropsPrefabLibrary
            {
                SuitcaseTarget = BuildSuitcase(meshes, mats),
                PackCamisas = BuildPackable(InteractDir + "/PF_INT_Pack_Camisas.prefab", "packed_shirts", "ui.prompt.pack_shirts", "ch01.s1.thought.shirts", meshes.ShirtFolded, mats.ShirtOchre, mats.InteractableOutline, audio.PickCloth, false, new Vector3(0.36f, 0.14f, 0.30f)),
                PackCamara = BuildCamcorderPickup(meshes, mats, audio),
                PackCargadores = BuildPackable(InteractDir + "/PF_INT_Pack_Cargadores.prefab", "packed_chargers", "ui.prompt.pack_chargers", "ch01.s1.thought.chargers", meshes.ChargerCoil, mats.CarRubber, mats.InteractableOutline, audio.PickZipper, false, new Vector3(0.24f, 0.12f, 0.24f)),
                PackLibretas = BuildNotebooksPackable(meshes, mats, audio),
                PackEquipoReportero = BuildPackable(InteractDir + "/PF_INT_Pack_EquipoReportero.prefab", "packed_reporter_kit", "ui.prompt.pack_reporter_kit", "ch01.s1.thought.reporter_kit", meshes.BackpackReporter, mats.FabricSofa, mats.InteractableOutline, audio.PickZipper, false, new Vector3(0.38f, 0.44f, 0.26f)),

                MedicineTableSet = BuildMedicineTableSet(meshes, mats, audio),
                ClueCalendar = BuildClue(InteractDir + "/PF_INT_Clue_Calendar.prefab", meshes.PaperCurled, mats.PaperPrinted, mats.InteractableOutline, audio.PickPaper, true, new Vector3(0.30f, 0.36f, 0.04f), Quaternion.Euler(-90f, 0f, 0f)),
                ClueFamilyPhoto = BuildClue(InteractDir + "/PF_INT_Clue_FamilyPhoto.prefab", meshes.PaperCurled, mats.PaperPrinted, mats.InteractableOutline, audio.PickPaper, true, new Vector3(0.20f, 0.24f, 0.14f), Quaternion.Euler(-72f, 0f, 0f)),
                ClueFatherWatch = BuildClue(InteractDir + "/PF_INT_Clue_FatherWatch.prefab", meshes.MedBottleCap, mats.CarChrome, mats.InteractableOutline, audio.PickPills, false, new Vector3(0.14f, 0.08f, 0.14f), Quaternion.identity),
                CluePrescriptionNote = BuildClue(InteractDir + "/PF_INT_Clue_PrescriptionNote.prefab", meshes.PaperCurled, mats.PrescriptionPaper, mats.InteractableOutline, audio.PickPaper, true, new Vector3(0.24f, 0.06f, 0.30f), Quaternion.identity),
                ClueReligiousStamp = BuildClue(InteractDir + "/PF_INT_Clue_ReligiousStamp.prefab", meshes.PaperCurled, mats.PaperPrinted, mats.InteractableOutline, audio.PickPaper, true, new Vector3(0.14f, 0.18f, 0.04f), Quaternion.Euler(-78f, 0f, 0f)),

                HouseKeys = BuildStaticProp(PropsDir + "/PF_PROP_HouseKeys.prefab", meshes.DoorLever, mats.CarChrome, 0.45f),
                Book = BuildStaticProp(PropsDir + "/PF_PROP_Book.prefab", meshes.NotebookClosed, mats.MotherCardigan, 1.0f),
                Mug = BuildStaticProp(PropsDir + "/PF_PROP_Mug.prefab", meshes.WaterGlass, mats.CeramicWhite, 0.85f),
                DeskLamp = BuildDeskLamp(mats),
                PottedPlant = BuildPottedPlant(meshes, mats),

                SedanGustavo = BuildSedan(meshes, mats, audio),
                PatioGate = BuildPatioGate(mats),
                Mesquite = BuildMesquite(meshes, mats),
                Saguaro = BuildSaguaro(meshes, mats),
                Agave = BuildAgave(meshes, mats),
                SonoraHorizon = BuildSonoraHorizon(meshes, mats),
                UtilityPole = BuildUtilityPole(mats),
                DesertBush = BuildDesertBush(meshes, mats),

                SunShaftMorning = BuildSunShaft(meshes, mats),
                DustMotes = BuildDustMotes(mats)
            };

            AssetDatabase.SaveAssets();
            return lib;
        }

        private static GameObject BuildSuitcase(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_INT_Suitcase_Target");
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.14f, 0f); col.size = new Vector3(0.62f, 0.28f, 0.44f);
            var vis = NewVisual(root);
            AddChild("Lower", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SuitcaseLower, mats.DenimJeans);
            AddChild("LidOpen", vis.transform, new Vector3(0f, 0.14f, -0.20f), new Vector3(-72f, 0f, 0f), Vector3.one, meshes.SuitcaseLid, mats.DenimJeans);
            return BuildReflect.SavePrefab(root, InteractDir + "/PF_INT_Suitcase_Target.prefab");
        }

        private static GameObject BuildPackable(
            string path, string flagKey, string promptKey, string thoughtKey,
            Mesh mesh, Material mat, Material outlineMat, AudioClip clip, bool unlocksCam, Vector3 colSize)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, colSize.y * 0.5f, 0f); col.size = colSize;

            var src = WireAudio(root, clip, 1);
            var pack = BuildReflect.AddComp(root, "MUUKIA.PackableItemInteractable");
            BuildReflect.SetStr(pack, "packFlagKey", flagKey);
            BuildReflect.SetStr(pack, "promptKey", promptKey);
            BuildReflect.SetStr(pack, "thoughtTextKey", thoughtKey);
            BuildReflect.SetBool(pack, "unlocksVideoCamera", unlocksCam);
            BuildReflect.SetObj(pack, "audioSource", src);
            BuildReflect.SetObj(pack, "pickupClip", clip);

            var outline = BuildReflect.AddComp(root, "InteractableOutline");
            BuildReflect.SetObj(outline, "outlineMaterial", outlineMat);

            var vis = NewVisual(root);
            AddChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, mesh, mat);
            BuildReflect.SetObj(pack, "visualRoot", vis);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildCamcorderPickup(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio)
        {
            string path = InteractDir + "/PF_INT_Pack_Camara.prefab";
            var root = new GameObject("PF_INT_Pack_Camara");
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.08f, 0f); col.size = new Vector3(0.28f, 0.18f, 0.28f);

            var src = WireAudio(root, audio.CamcorderPowerOn, 1);
            var pack = BuildReflect.AddComp(root, "MUUKIA.PackableItemInteractable");
            BuildReflect.SetStr(pack, "packFlagKey", "packed_camcorder");
            BuildReflect.SetStr(pack, "promptKey", "ui.prompt.pack_camcorder");
            BuildReflect.SetStr(pack, "thoughtTextKey", "ch01.s1.thought.camcorder");
            BuildReflect.SetBool(pack, "unlocksVideoCamera", true);
            BuildReflect.SetObj(pack, "audioSource", src);
            BuildReflect.SetObj(pack, "pickupClip", audio.CamcorderPowerOn);

            var outline = BuildReflect.AddComp(root, "InteractableOutline");
            BuildReflect.SetObj(outline, "outlineMaterial", mats.InteractableOutline);

            var vis = NewVisual(root);
            var r0 = AddChild("Hero_LOD0", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.HeroCamcorderLod0, mats.CamcorderBody).GetComponent<Renderer>();
            var r1 = AddChild("Hero_LOD1", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.HeroCamcorderLod1, mats.CamcorderBody).GetComponent<Renderer>();
            var lg = root.AddComponent<LODGroup>();
            lg.SetLODs(new[] { new LOD(0.30f, new[] { r0 }), new LOD(0.02f, new[] { r1 }) });
            BuildReflect.SetObj(pack, "visualRoot", vis);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildNotebooksPackable(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio)
        {
            string path = InteractDir + "/PF_INT_Pack_Libretas.prefab";
            var root = new GameObject("PF_INT_Pack_Libretas");
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.05f, 0f); col.size = new Vector3(0.28f, 0.12f, 0.30f);

            var src = WireAudio(root, audio.PickPaper, 1);
            var pack = BuildReflect.AddComp(root, "MUUKIA.PackableItemInteractable");
            BuildReflect.SetStr(pack, "packFlagKey", "packed_notebooks");
            BuildReflect.SetStr(pack, "promptKey", "ui.prompt.pack_notebooks");
            BuildReflect.SetStr(pack, "thoughtTextKey", "ch01.s1.thought.notebooks");
            BuildReflect.SetObj(pack, "audioSource", src);
            BuildReflect.SetObj(pack, "pickupClip", audio.PickPaper);

            var outline = BuildReflect.AddComp(root, "InteractableOutline");
            BuildReflect.SetObj(outline, "outlineMaterial", mats.InteractableOutline);

            var vis = NewVisual(root);
            AddChild("Notebook_1", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.NotebookClosed, mats.PaperPrinted);
            AddChild("Notebook_2", vis.transform, new Vector3(0.02f, 0.025f, 0.01f), new Vector3(0f, 14f, 0f), Vector3.one, meshes.NotebookClosed, mats.WoodDoor);
            BuildReflect.SetObj(pack, "visualRoot", vis);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildMedicineTableSet(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio)
        {
            var root = new GameObject("PF_INT_MedicineTableSet");
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.08f, 0f); col.size = new Vector3(0.60f, 0.20f, 0.42f);

            var src = WireAudio(root, audio.PickPills, 1);
            var outline = BuildReflect.AddComp(root, "InteractableOutline");
            BuildReflect.SetObj(outline, "outlineMaterial", mats.InteractableOutline);

            var vis = NewVisual(root);
            var mBottle = BuildBottle("Bottle_Morning", vis.transform, new Vector3(-0.18f, 0f, -0.08f), Quaternion.Euler(0f, 22f, 0f), meshes, mats.PillAmber, mats.CeramicWhite);
            var nBottle = BuildBottle("Bottle_Night", vis.transform, new Vector3(0.14f, 0f, 0.09f), Quaternion.Euler(0f, -34f, 0f), meshes, mats.PillAmber, mats.CeramicWhite);

            var mTarget = new GameObject("Target_MorningPose").transform; mTarget.SetParent(root.transform, false); mTarget.localPosition = new Vector3(-0.11f, 0f, 0.0f);
            var nTarget = new GameObject("Target_NightPose").transform; nTarget.SetParent(root.transform, false); nTarget.localPosition = new Vector3(0.05f, 0f, 0.0f);

            AddChild("Blister_1", vis.transform, new Vector3(-0.04f, 0f, 0.08f), new Vector3(0f, 12f, 0f), Vector3.one, meshes.BlisterSheet, mats.MetalBrushed);
            AddChild("Blister_2", vis.transform, new Vector3(0.04f, 0f, -0.10f), new Vector3(0f, -18f, 0f), Vector3.one, meshes.BlisterSheet, mats.MetalBrushed);
            AddChild("PrescriptionSheet", vis.transform, new Vector3(0.18f, 0.002f, -0.02f), new Vector3(0f, 8f, 0f), Vector3.one, meshes.PaperCurled, mats.PrescriptionPaper);
            AddChild("WaterGlass", vis.transform, new Vector3(-0.26f, 0f, 0.06f), Vector3.zero, Vector3.one, meshes.WaterGlass, mats.GlassWater);

            var med = BuildReflect.AddComp(root, "MUUKIA.MedicineTableInteractable");
            BuildReflect.SetObj(med, "morningBottle", mBottle);
            BuildReflect.SetObj(med, "nightBottle", nBottle);
            BuildReflect.SetObj(med, "morningArrangedPose", mTarget);
            BuildReflect.SetObj(med, "nightArrangedPose", nTarget);
            BuildReflect.SetObj(med, "audioSource", src);
            BuildReflect.SetObj(med, "pillsArrangeClip", audio.PickPills);

            return BuildReflect.SavePrefab(root, InteractDir + "/PF_INT_MedicineTableSet.prefab");
        }

        private static Transform BuildBottle(string name, Transform parent, Vector3 pos, Quaternion rot, MeshFactory.MeshLibrary meshes, Material bodyMat, Material capMat)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos; g.transform.localRotation = rot;
            AddChild("Body", g.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.MedBottleBody, bodyMat);
            AddChild("Cap", g.transform, new Vector3(0f, 0.078f, 0f), Vector3.zero, Vector3.one, meshes.MedBottleCap, capMat);
            return g.transform;
        }

        private static GameObject BuildClue(string path, Mesh m, Material mat, Material outlineMat, AudioClip clip, bool openViewer, Vector3 colSize, Quaternion visRot)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, colSize.y * 0.5f, 0f); col.size = colSize;
            var src = WireAudio(root, clip, 1);

            var clue = BuildReflect.AddComp(root, "MUUKIA.ClueInteractable");
            BuildReflect.SetBool(clue, "openInDocumentViewer", openViewer);
            BuildReflect.SetObj(clue, "audioSource", src);
            BuildReflect.SetObj(clue, "interactClip", clip);

            var outline = BuildReflect.AddComp(root, "InteractableOutline");
            BuildReflect.SetObj(outline, "outlineMaterial", outlineMat);

            var vis = NewVisual(root);
            AddChild("Mesh", vis.transform, Vector3.zero, visRot.eulerAngles, Vector3.one, m, mat);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildSedan(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio)
        {
            var root = new GameObject("PF_VEH_Sedan_Gustavo");
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.78f, 0f); col.size = new Vector3(1.90f, 1.50f, 4.55f);

            var src = WireAudio(root, audio.CarDoorSlam, 1);
            BuildReflect.AddComp(root, "MUUKIA.CarExitInteractable");
            var outline = BuildReflect.AddComp(root, "InteractableOutline");
            BuildReflect.SetObj(outline, "outlineMaterial", mats.InteractableOutline);

            var vis = NewVisual(root);
            var r0 = AddChild("Body_LOD0", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SedanBodyLod0, mats.CarPaint).GetComponent<Renderer>();
            var r1 = AddChild("Body_LOD1", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SedanBodyLod1, mats.CarPaint).GetComponent<Renderer>();
            var lg = root.AddComponent<LODGroup>();
            lg.SetLODs(new[] { new LOD(0.25f, new[] { r0 }), new LOD(0.02f, new[] { r1 }) });

            AddChild("Windshield", vis.transform, new Vector3(0f, 1.18f, 0.88f), new Vector3(-48f, 0f, 0f), new Vector3(1.48f, 0.04f, 0.78f), meshes.WindowGlassPane, mats.CarGlass);
            float[] wx = { -0.84f, 0.84f };
            float[] wz = { 1.38f, -1.38f };
            for (int i = 0; i < 4; i++)
                AddChild("Wheel_" + i, vis.transform, new Vector3(wx[i % 2], 0.32f, wz[i / 2]), Vector3.zero, Vector3.one, meshes.SedanWheel, mats.CarRubber);

            AddHeadlight("Headlight_L", vis.transform, new Vector3(-0.62f, 0.62f, 2.24f));
            AddHeadlight("Headlight_R", vis.transform, new Vector3( 0.62f, 0.62f, 2.24f));
            return BuildReflect.SavePrefab(root, InteractDir + "/PF_VEH_Sedan_Gustavo.prefab");
        }

        private static void AddHeadlight(string name, Transform parent, Vector3 pos)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = pos;
            var l = g.AddComponent<Light>(); l.type = LightType.Spot; l.range = 14f; l.spotAngle = 48f; l.intensity = 3.5f;
            l.shadows = LightShadows.None; l.enabled = false;
        }

        private static GameObject BuildPatioGate(MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_EXT_PatioGate");
            var col = root.AddComponent<BoxCollider>(); col.center = new Vector3(0f, 1.0f, 0f); col.size = new Vector3(2.8f, 2.0f, 0.14f);
            var vis = NewVisual(root);
            var f = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.DestroyImmediate(f.GetComponent<Collider>());
            f.transform.SetParent(vis.transform, false); f.transform.localPosition = new Vector3(0f, 1.0f, 0f); f.transform.localScale = new Vector3(2.8f, 1.9f, 0.08f);
            f.GetComponent<Renderer>().sharedMaterial = mats.MetalRustCorrugated;
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_EXT_PatioGate.prefab");
        }

        private static GameObject BuildMesquite(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_EXT_Mesquite");
            var col = root.AddComponent<CapsuleCollider>(); col.center = new Vector3(0f, 1.2f, 0f); col.radius = 0.25f; col.height = 2.4f;
            var vis = NewVisual(root);
            AddChild("Trunk", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.MesquiteTrunk, mats.MesquiteBark);
            AddChild("Canopy", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.MesquiteCanopy, mats.FoliageDesert);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_EXT_Mesquite.prefab");
        }

        private static GameObject BuildSaguaro(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_EXT_Saguaro");
            var col = root.AddComponent<CapsuleCollider>(); col.center = new Vector3(0f, 1.65f, 0f); col.radius = 0.22f; col.height = 3.3f;
            var vis = NewVisual(root);
            AddChild("Cactus", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SaguaroRibbed, mats.FoliageDesert);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_EXT_Saguaro.prefab");
        }

        private static GameObject BuildAgave(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_EXT_Agave");
            var collider = root.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, 0.27f, 0f);
            collider.radius = 0.18f;
            collider.height = 0.56f;
            var vis = NewVisual(root);
            AddPrim("Pot", vis.transform, new Vector3(0f, 0.16f, 0f), Vector3.zero, new Vector3(0.36f, 0.16f, 0.36f), PrimitiveType.Cylinder, mats.CeramicWhite);
            AddPrim("Soil", vis.transform, new Vector3(0f, 0.305f, 0f), Vector3.zero, new Vector3(0.32f, 0.015f, 0.32f), PrimitiveType.Cylinder, mats.PatioDirt);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f;
                AddPrim("Leaf_" + i, vis.transform,
                    new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * 0.10f, 0.39f, Mathf.Cos(a * Mathf.Deg2Rad) * 0.10f),
                    new Vector3(32f, a, 0f),
                    new Vector3(0.06f, 0.32f, 0.02f),
                    PrimitiveType.Cube, mats.FoliageDesert);
            }
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_EXT_Agave.prefab");
        }

        private static GameObject BuildSonoraHorizon(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_EXT_SonoraHorizon");
            var vis = NewVisual(root);
            var r = AddChild("Ridge", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SonoraHorizonRidge, mats.DesertRidge).GetComponent<Renderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_EXT_SonoraHorizon.prefab");
        }

        private static GameObject BuildUtilityPole(MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_EXT_UtilityPole");
            var vis = NewVisual(root);
            AddPrim("Pole", vis.transform, new Vector3(0f, 3.1f, 0f), Vector3.zero, new Vector3(0.20f, 3.1f, 0.20f), PrimitiveType.Cylinder, mats.MesquiteBark);
            AddPrim("Crossarm", vis.transform, new Vector3(0f, 5.75f, 0f), Vector3.zero, new Vector3(1.45f, 0.10f, 0.10f), PrimitiveType.Cube, mats.WoodDark);
            AddPrim("BraceL", vis.transform, new Vector3(-0.26f, 5.48f, 0f), new Vector3(0f, 0f, 40f), new Vector3(0.04f, 0.65f, 0.04f), PrimitiveType.Cube, mats.MetalRustCorrugated);
            AddPrim("BraceR", vis.transform, new Vector3(0.26f, 5.48f, 0f), new Vector3(0f, 0f, -40f), new Vector3(0.04f, 0.65f, 0.04f), PrimitiveType.Cube, mats.MetalRustCorrugated);
            float[] insX = { -0.58f, 0f, 0.58f };
            for (int i = 0; i < insX.Length; i++)
                AddPrim("Insulator_" + i, vis.transform, new Vector3(insX[i], 5.84f, 0f), Vector3.zero, new Vector3(0.07f, 0.06f, 0.07f), PrimitiveType.Cylinder, mats.CeramicWhite);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_EXT_UtilityPole.prefab");
        }

        private static GameObject BuildDesertBush(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_EXT_DesertBush");
            var vis = NewVisual(root);
            AddChild("Shrub", vis.transform, new Vector3(0f, -0.53f, 0f), Vector3.zero, new Vector3(0.44f, 0.30f, 0.44f), meshes.MesquiteCanopy, mats.FoliageDesert);
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_EXT_DesertBush.prefab");
        }

        private static void AddPrim(string name, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale, PrimitiveType prim, Material mat)
        {
            var go = GameObject.CreatePrimitive(prim);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localEulerAngles = rot;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static GameObject BuildDeskLamp(MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_PROP_DeskLamp");
            var vis = NewVisual(root);
            var b = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(b.GetComponent<Collider>());
            b.transform.SetParent(vis.transform, false); b.transform.localPosition = new Vector3(0f, 0.02f, 0f); b.transform.localScale = new Vector3(0.14f, 0.02f, 0.14f); b.GetComponent<Renderer>().sharedMaterial = mats.MetalBrushed;
            var s = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(s.GetComponent<Collider>());
            s.transform.SetParent(vis.transform, false); s.transform.localPosition = new Vector3(0f, 0.22f, 0f); s.transform.localScale = new Vector3(0.02f, 0.20f, 0.02f); s.GetComponent<Renderer>().sharedMaterial = mats.MetalBrushed;
            var head = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(head.GetComponent<Collider>());
            head.transform.SetParent(vis.transform, false); head.transform.localPosition = new Vector3(0f, 0.40f, 0.06f); head.transform.localEulerAngles = new Vector3(40f, 0f, 0f); head.transform.localScale = new Vector3(0.16f, 0.09f, 0.16f); head.GetComponent<Renderer>().sharedMaterial = mats.CarRubber;
            return BuildReflect.SavePrefab(root, PropsDir + "/PF_PROP_DeskLamp.prefab");
        }

        private static GameObject BuildPottedPlant(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats) =>
            BuildAgave(meshes, mats);

        private static GameObject BuildStaticProp(string path, Mesh m, Material mat, float scale)
        {
            var root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            var vis = NewVisual(root);
            AddChild("Mesh", vis.transform, Vector3.zero, Vector3.zero, Vector3.one * scale, m, mat);
            return BuildReflect.SavePrefab(root, path);
        }

        private static GameObject BuildSunShaft(MeshFactory.MeshLibrary meshes, MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_VFX_SunShaft_Morning");
            var vis = NewVisual(root);
            var r = AddChild("Beam", vis.transform, Vector3.zero, Vector3.zero, Vector3.one, meshes.SunShaftCone, mats.SunShaftAdditive).GetComponent<Renderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return BuildReflect.SavePrefab(root, VfxDir + "/PF_VFX_SunShaft_Morning.prefab");
        }

        private static GameObject BuildDustMotes(MaterialFactory.MaterialLibrary mats)
        {
            var root = new GameObject("PF_VFX_DustMotes");
            var ps = root.AddComponent<ParticleSystem>();
            var main = ps.main; main.startLifetime = 8f; main.startSpeed = 0.04f; main.startSize = 0.025f; main.maxParticles = 60;
            main.startColor = new Color(1f, 0.92f, 0.76f, 0.32f);
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(2.2f, 1.8f, 2.2f);
            var r = root.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mats.DustParticleAdditive;
            return BuildReflect.SavePrefab(root, VfxDir + "/PF_VFX_DustMotes.prefab");
        }

        private static GameObject NewVisual(GameObject root)
        {
            var v = new GameObject("Visual"); v.transform.SetParent(root.transform, false); return v;
        }

        private static AudioSource WireAudio(GameObject root, AudioClip clip, int channelIndex)
        {
            var src = root.AddComponent<AudioSource>();
            src.clip = clip; src.playOnAwake = false; src.spatialBlend = 1f; src.maxDistance = 12f;
            var ch = BuildReflect.AddComp(root, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", channelIndex);
            return src;
        }

        private static GameObject AddChild(string name, Transform p, Vector3 pos, Vector3 rot, Vector3 scale, Mesh m, Material mat)
        {
            var g = new GameObject(name); g.transform.SetParent(p, false);
            g.transform.localPosition = pos; g.transform.localEulerAngles = rot; g.transform.localScale = scale;
            g.AddComponent<MeshFilter>().sharedMesh = m;
            g.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return g;
        }
    }
}
#endif
