#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye Assets/_Project/Scenes/Chapter1/CH01_Casa.unity completa y jugable de principio a fin:
    /// arquitectura 11×8.6 + patio, 8 habitaciones con >=3 props, 5 equipajes, mesa medicamentos, Mamá 1.60m,
    /// sedán, jugador 1.80m/r=0.30 con sombra y cámara hero, HUD completo, pausa compartida y Unease por progreso.
    /// </summary>
    public static class CH01CasaSceneBuilder
    {
        public const string ScenePath = SceneMigrationUtil.CanonCH01HomePath;

        public static void BuildCH01CasaScene(
            TextureFactory.TextureLibrary tex, MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            PrefabFactory_House.HousePrefabLibrary house, PrefabFactory_Props.PropsPrefabLibrary props,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so)
        {
            BuildReflect.EnsureDir(SceneMigrationUtil.CanonCH01HomeDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            so = ScriptableObjectFactory.LoadExistingLibrary();

            var layout = CH01CasaLayoutBuilder.BuildHouseShell(mats, house, props);
            SceneMigrationUtil.CreateMetricReferenceGauges(null, new Vector3(24f, 0f, -4f), mats.ConcreteBlock);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            // Decay Global & Monitores de Inquietud por Progreso
            var decayGo = new GameObject("[MUUKIA] GlobalDecayController");
            var gdc = BuildReflect.AddComp(decayGo, "MUUKIA.GlobalDecayController");
            BuildReflect.SetObj(gdc, "activeProfile", so.DecayCasaInterior);

            var uneaseGo = new GameObject("[MUUKIA] UneaseSystem");
            var uneaseMgr = BuildReflect.AddComp(uneaseGo, "MUUKIA.UneaseManager");
            var progMon = BuildReflect.AddComp(uneaseGo, "MUUKIA.ProgressUneaseMonitor");

            // Mobiliario, pistas, equipaje, medicamentos, Mamá y Auto
            PopulateRoomsAndInteractables(layout, mats, audio, house, props, chars, so, progMon,
                out Transform furnishingsRoot, out GameObject keysObj, out GameObject familyPhotoObj,
                out Component momComp, out GameObject medsObj, out GameObject carObj, out AudioSource clockAudio, out AudioSource fridgeAudio);

            CH01HomeArtPassBuilder.Apply(layout.EnvRoot, furnishingsRoot, keysObj, familyPhotoObj, mats, props);
            CH01HomeArtPassBuilder.BuildRoomVisitTriggers(progMon);
            BuildPlayerAndCamera(mats, audio, chars, so, actions, out Camera mainCam, out Component hudComp);
            var spGo = new GameObject("SpawnPoint_Casa");
            spGo.transform.SetPositionAndRotation(new Vector3(1.80f, 0.05f, 6.80f), Quaternion.Euler(0f, 35f, 0f));
            var sp = BuildReflect.AddComp(spGo, "MUUKIA.SpawnPoint");
            BuildReflect.SetStr(sp, "spawnId", "SpawnPoint_Casa");
            BuildReflect.SetBool(sp, "snapToGroundRaycast", false);
            BuildReflect.SetFloat(sp, "safetyOffset", 0.02f);

            BuildReflect.SetObj(uneaseMgr, "playerCamera", mainCam);
            BuildReflect.SetObj(progMon, "clockAudioSource", clockAudio);
            BuildReflect.SetObj(progMon, "fridgeAudioSource", fridgeAudio);
            BuildReflect.SetObj(progMon, "hallwayDoorAjarEvent", so.UneaseDoorAjar);
            BuildReflect.SetObj(progMon, "objectShiftEvent", so.UneaseObjectShift);

            // Ambientación exterior e interior
            AddAmbientSource("AMB_RoomTone_Casa", new Vector3(5.5f, 1.5f, 4.3f), audio.RoomTone, 0.20f, 14f, 0f);
            AddAmbientSource("AMB_Birds_Patio", new Vector3(16.0f, 2.2f, 5.0f), audio.MorningBirds, 0.34f, 16f, 0.85f);
            AddAmbientSource("AMB_Traffic_Distant", new Vector3(18.0f, 1.8f, 1.5f), audio.DistantTraffic, 0.14f, 22f, 0.90f);

            // HUD + Subtítulos + Objetivos + DocumentViewer + Pausa + Director
            BuildUIAndDirector(tex, audio, so, momComp, progMon, carObj, medsObj, hudComp, mainCam);

            LightingSetup.ApplyHouseLighting(
                layout.SunLight, layout.FillLights, layout.HallwayBulbLight, layout.HallwayBulbRenderer,
                so.FlickerHallway, audio.FridgeHumLoop);

            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (LightingSetup.BakeCurrentScene()) EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        private static void PopulateRoomsAndInteractables(
            CH01CasaLayoutBuilder.HouseRefs layout,
            MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            PrefabFactory_House.HousePrefabLibrary house, PrefabFactory_Props.PropsPrefabLibrary props,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so,
            Component progMon,
            out Transform furnishingsRoot, out GameObject keysObj, out GameObject familyPhotoObj,
            out Component motherNpc, out GameObject medsObj, out GameObject sedanObj,
            out AudioSource clockAudio, out AudioSource fridgeAudio)
        {
            var extSo = Chapter1SoFactory.BuildAll(audio, so.TextTableMaster);
            var r = new GameObject("Furnishings_And_Interactables").transform;
            furnishingsRoot = r;

            // 1. Recámara Gustavo (x0..3.8, z5.4..8.6) — muebles sin superposición y alturas exactas sobre superficie
            Spawn(house.BedSingle, new Vector3(0.68f, 0f, 7.42f), Quaternion.identity, r);
            Spawn(props.SuitcaseTarget, new Vector3(1.68f, 0.05f, 7.45f), Quaternion.Euler(0f, 20f, 0f), r);
            Spawn(house.DeskGustavo, new Vector3(2.90f, 0f, 8.12f), Quaternion.identity, r);
            Spawn(house.DiningChair, new Vector3(2.90f, 0f, 7.42f), Quaternion.identity, r);
            var closetGo = Spawn(house.Closet, new Vector3(0.45f, 0f, 5.95f), Quaternion.Euler(0f, 90f, 0f), r);
            closetGo.transform.localScale = new Vector3(0.75f, 1f, 1f);
            Spawn(house.Rug, new Vector3(2.05f, 0f, 6.85f), Quaternion.identity, r);
            Spawn(props.DeskLamp, new Vector3(2.38f, 0.74f, 8.20f), Quaternion.identity, r);
            Spawn(props.Book, new Vector3(3.38f, 0.74f, 8.15f), Quaternion.identity, r);

            // 5 Objetos de Equipaje Requeridos (exactamente sobre colchón y=0.50, escritorio y=0.74 y suelo y=0.00)
            SpawnPack(props.PackCamisas, new Vector3(0.68f, 0.50f, 7.05f), Quaternion.Euler(0f, 15f, 0f), r, so.TextTableMaster);
            SpawnPack(props.PackCamara, new Vector3(2.45f, 0.74f, 8.05f), Quaternion.Euler(0f, -22f, 0f), r, so.TextTableMaster);
            SpawnPack(props.PackCargadores, new Vector3(3.35f, 0.74f, 7.95f), Quaternion.Euler(0f, 35f, 0f), r, so.TextTableMaster);
            SpawnPack(props.PackLibretas, new Vector3(2.92f, 0.74f, 8.15f), Quaternion.identity, r, so.TextTableMaster);
            SpawnPack(props.PackEquipoReportero, new Vector3(1.08f, 0f, 6.02f), Quaternion.Euler(0f, 25f, 0f), r, so.TextTableMaster);

            // 2. Baño (x3.8..6.0, z5.4..8.6)
            Spawn(house.BathToilet, new Vector3(4.25f, 0.20f, 8.10f), Quaternion.Euler(0f, 180f, 0f), r);
            Spawn(house.BathSink, new Vector3(5.55f, 0.36f, 8.20f), Quaternion.Euler(0f, 180f, 0f), r);
            Spawn(house.Nightstand, new Vector3(4.90f, 0f, 8.20f), Quaternion.identity, r);
            Spawn(props.Mug, new Vector3(4.90f, 0.56f, 8.20f), Quaternion.identity, r);
            if (layout.BathroomDoorLeaf != null)
            {
                var dAnch = BuildReflect.AddComp(layout.BathroomDoorLeaf, "MUUKIA.UneaseAnchor");
                BuildReflect.SetStr(dAnch, "anchorId", "anchor_door");
                BuildReflect.SetObj(dAnch, "doorComponent", layout.BathroomDoorLeaf.GetComponent(BuildReflect.FindType("MUUKIA.InteractiveDoor")));
            }

            // 3. Recámara Mamá (x6.0..9.6, z5.4..8.6)
            Spawn(house.BedDouble, new Vector3(7.80f, 0f, 7.45f), Quaternion.Euler(0f, 180f, 0f), r);
            Spawn(house.Nightstand, new Vector3(6.65f, 0f, 8.15f), Quaternion.identity, r);
            Spawn(house.Nightstand, new Vector3(8.95f, 0f, 8.15f), Quaternion.identity, r);
            Spawn(house.Nightstand, new Vector3(6.65f, 0f, 5.95f), Quaternion.identity, r);
            Spawn(house.Wardrobe, new Vector3(9.20f, 0f, 6.15f), Quaternion.Euler(0f, -90f, 0f), r);
            Spawn(house.Rug, new Vector3(7.80f, 0f, 6.60f), Quaternion.identity, r);
            SpawnClue(props.ClueFatherWatch, new Vector3(6.65f, 0.56f, 8.15f), Quaternion.identity, r, so.ClueFatherWatch, extSo.DiaryFatherWatch, true);
            SpawnClue(props.CluePrescriptionNote, new Vector3(8.95f, 0.56f, 8.15f), Quaternion.Euler(0f, 22f, 0f), r, so.CluePharmacyReceipt, extSo.DiaryPharmacyReceipt, true);
            familyPhotoObj = SpawnClue(props.ClueFamilyPhoto, new Vector3(6.65f, 0.56f, 5.95f), Quaternion.Euler(0f, 180f, 0f), r, so.ClueFamilyPhoto, extSo.DiaryFamilyPhoto, true);
            var shiftedBook = Spawn(props.Book, new Vector3(6.80f, 0.56f, 8.10f), Quaternion.identity, r);
            var bookPose = new GameObject("Book_ShiftedPose").transform;
            bookPose.SetParent(r, false); bookPose.SetPositionAndRotation(new Vector3(6.55f, 0.56f, 8.20f), Quaternion.Euler(0f, 42f, 0f));
            var bAnch = BuildReflect.AddComp(shiftedBook, "MUUKIA.UneaseAnchor");
            BuildReflect.SetStr(bAnch, "anchorId", "anchor_book");
            BuildReflect.SetObj(bAnch, "displacedPose", bookPose);

            // 4. Pasillo (x0..11.0, z4.2..5.4) — libretas de cobertura en credenza y estampa
            Spawn(house.Credenza, new Vector3(3.30f, 0f, 4.46f), Quaternion.identity, r);
            Spawn(props.Mug, new Vector3(3.15f, 0.62f, 4.46f), Quaternion.identity, r);
            SpawnClue(props.CluePrescriptionNote, new Vector3(3.58f, 0.62f, 4.46f), Quaternion.Euler(0f, 14f, 0f), r, so.ClueGustavoNotes, extSo.DiaryGustavoNotes, true);
            SpawnClue(props.ClueReligiousStamp, new Vector3(9.35f, 1.50f, 5.26f), Quaternion.Euler(0f, 180f, 0f), r, so.ClueReligiousStamp, extSo.DiaryStamp, true);

            // 5. Sala (x0..4.5, z0..4.2) — Llaves con KeysInteractable + recorte de prensa
            Spawn(house.Sofa, new Vector3(0.85f, 0f, 2.10f), Quaternion.Euler(0f, 90f, 0f), r);
            Spawn(house.CoffeeTable, new Vector3(2.25f, 0f, 2.10f), Quaternion.identity, r);
            keysObj = Spawn(props.HouseKeys, new Vector3(2.35f, 0.44f, 2.15f), Quaternion.identity, r);
            CH01HomeArtPassBuilder.WireKeysAndHoldBar(keysObj, so.TextTableMaster, audio.PickZipper, mats.InteractableOutline, null);
            Spawn(props.Book, new Vector3(2.05f, 0.44f, 2.02f), Quaternion.Euler(0f, 18f, 0f), r);
            Spawn(house.Credenza, new Vector3(3.30f, 0f, 0.55f), Quaternion.identity, r);
            Spawn(house.CrtTv, new Vector3(3.04f, 0.62f, 0.55f), Quaternion.identity, r);
            SpawnClue(props.CluePrescriptionNote, new Vector3(3.66f, 0.62f, 0.55f), Quaternion.Euler(0f, -14f, 0f), r, so.CluePressClipping, extSo.DiaryPressClipping, true);
            Spawn(house.Rug, new Vector3(2.15f, 0f, 2.10f), Quaternion.identity, r);
            Spawn(props.PottedPlant, new Vector3(0.50f, 0f, 0.55f), Quaternion.identity, r);

            // 6. Comedor (x4.5..7.5, z0..4.2) — Mamá sentada, medicinas y tarjeta de cita
            Spawn(house.DiningTable, new Vector3(6.00f, 0f, 2.15f), Quaternion.identity, r);
            Spawn(house.DiningChair, new Vector3(4.94f, 0f, 2.15f), Quaternion.Euler(0f, 90f, 0f), r);
            Spawn(house.DiningChair, new Vector3(7.06f, 0f, 2.15f), Quaternion.Euler(0f, -90f, 0f), r);
            Spawn(house.DiningChair, new Vector3(6.00f, 0f, 2.94f), Quaternion.Euler(0f, 180f, 0f), r);
            var momChair = Spawn(house.DiningChair, new Vector3(6.00f, 0f, 1.38f), Quaternion.identity, r);
            var chairCol = momChair.GetComponent<Collider>();
            if (chairCol != null) Object.DestroyImmediate(chairCol);
            Spawn(props.PottedPlant, new Vector3(4.80f, 0f, 0.55f), Quaternion.identity, r);

            var clockGo = Spawn(house.WallClock, new Vector3(7.42f, 1.85f, 2.65f), Quaternion.Euler(0f, 90f, 0f), r);
            clockAudio = clockGo.GetComponent<AudioSource>();
            var cAnch = BuildReflect.AddComp(clockGo, "MUUKIA.UneaseAnchor");
            BuildReflect.SetStr(cAnch, "anchorId", "anchor_clock");

            medsObj = Spawn(props.MedicineTableSet, new Vector3(6.00f, 0.76f, 2.08f), Quaternion.identity, r);
            var medsComp = medsObj.GetComponent(BuildReflect.FindType("MUUKIA.MedicineTableInteractable"));
            BuildReflect.SetObj(medsComp, "textTable", so.TextTableMaster);
            BuildReflect.SetObj(medsComp, "prescriptionClue", so.CluePrescription);
            SpawnClue(props.CluePrescriptionNote, new Vector3(5.60f, 0.765f, 2.40f), Quaternion.Euler(0f, 8f, 0f), r, so.ClueAppointmentCard, extSo.DiaryClinicCard, true);

            var wpRoot = new GameObject("Mother_WalkToCar_Waypoints").transform;
            wpRoot.SetParent(r, false);
            Transform wp1 = MakeWaypoint("WP1_ClearChair", wpRoot, new Vector3(5.25f, 0f, 1.45f));
            Transform wp2 = MakeWaypoint("WP2_NorthComedor", wpRoot, new Vector3(5.35f, 0f, 4.75f));
            Transform wp3 = MakeWaypoint("WP3_EastDoor", wpRoot, new Vector3(10.60f, 0f, 4.80f));
            Transform wp4 = MakeWaypoint("WP4_Patio", wpRoot, new Vector3(13.60f, 0f, 2.20f));
            Transform wp5 = MakeWaypoint("WP5_SedanSide", wpRoot, new Vector3(14.90f, 0f, 1.95f));

            var momGo = Spawn(chars.Mother, new Vector3(6.00f, 0f, 1.44f), Quaternion.identity, r);
            motherNpc = momGo.GetComponent(BuildReflect.FindType("MUUKIA.MotherNPC"));
            Transform momLookPt = momGo.transform.Find("Visual/Hips/Spine/Chest/Neck/Head");
            BuildReflect.SetObj(motherNpc, "houseDialogueSequence", so.DialogueCH01S1);
            BuildReflect.SetObj(motherNpc, "textTable", so.TextTableMaster);
            BuildReflect.SetObj(motherNpc, "lookTargetPoint", momLookPt != null ? momLookPt : momGo.transform);
            var mSo = new SerializedObject(motherNpc);
            var wps = mSo.FindProperty("walkToCarWaypoints");
            wps.ClearArray();
            Transform[] arr = { wp1, wp2, wp3, wp4, wp5 };
            for (int i = 0; i < arr.Length; i++) { wps.InsertArrayElementAtIndex(i); wps.GetArrayElementAtIndex(i).objectReferenceValue = arr[i]; }
            mSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(motherNpc);
            if (PrefabUtility.IsPartOfPrefabInstance(motherNpc))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(motherNpc);
            }

            // 7. Cocina (x7.5..11.0, z0..4.2) — ventana Este despejada para entrada de luz matutina
            var fridgeGo = Spawn(house.Refrigerator, new Vector3(10.42f, 0f, 0.72f), Quaternion.Euler(0f, -90f, 0f), r);
            fridgeAudio = fridgeGo.GetComponent<AudioSource>();
            var fAnch = BuildReflect.AddComp(fridgeGo, "MUUKIA.UneaseAnchor");
            BuildReflect.SetStr(fAnch, "anchorId", "anchor_fridge");

            Spawn(house.KitchenStove, new Vector3(9.45f, 0f, 0.50f), Quaternion.identity, r);
            Spawn(house.KitchenSink, new Vector3(8.42f, 0f, 0.50f), Quaternion.identity, r);
            Spawn(house.KitchenCupboard, new Vector3(8.42f, 1.55f, 0.34f), Quaternion.identity, r);
            Spawn(props.Mug, new Vector3(8.18f, 0.88f, 0.48f), Quaternion.identity, r);
            SpawnClue(props.ClueCalendar, new Vector3(7.60f, 1.65f, 2.85f), Quaternion.Euler(0f, -90f, 0f), r, so.ClueCalendar, extSo.DiaryCalendar, true);
            SpawnClue(props.CluePrescriptionNote, new Vector3(8.68f, 0.88f, 0.52f), Quaternion.Euler(0f, -14f, 0f), r, so.ClueMomTodoList, extSo.DiaryMomTodo, true);

            // 8. Patio Sedán (x15.2, z3.0, sobre plataforma cochera Y=0.02)
            sedanObj = Spawn(props.SedanGustavo, new Vector3(15.2f, 0.02f, 3.0f), Quaternion.Euler(0f, 90f, 0f), r);
            var passengerAnchor = new GameObject("PassengerSeat_Copiloto").transform;
            passengerAnchor.SetParent(sedanObj.transform, false);
            passengerAnchor.localPosition = new Vector3(0.38f, 0.14f, 0.06f);
            passengerAnchor.localRotation = Quaternion.identity;
            BuildReflect.SetObj(motherNpc, "passengerSeatAnchor", passengerAnchor);
            var carExit = sedanObj.GetComponent(BuildReflect.FindType("MUUKIA.CarExitInteractable"));
            BuildReflect.SetObj(carExit, "textTable", so.TextTableMaster);
            BuildReflect.SetBool(carExit, "requireKeysFlag", true);
        }

        private static void BuildPlayerAndCamera(
            MaterialFactory.MaterialLibrary mats, AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars, ScriptableObjectFactory.SoLibrary so,
            InputActionAsset actions, out Camera mainCam, out Component hudPlaceholder)
        {
            hudPlaceholder = null;
            var p = new GameObject("Player_Gustavo") { tag = "Player" };
            p.transform.position = new Vector3(1.80f, 0.05f, 6.80f);
            p.transform.rotation = Quaternion.Euler(0f, 35f, 0f);

            var cc = p.AddComponent<CharacterController>();
            cc.height = 1.80f; cc.radius = 0.30f; cc.center = new Vector3(0f, 0.90f, 0f); cc.stepOffset = 0.30f;

            var camGo = new GameObject("PlayerCamera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(p.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            mainCam = camGo.GetComponent<Camera>();
            mainCam.nearClipPlane = 0.08f; mainCam.fieldOfView = 60f;
            var urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;

            var fpArms = (GameObject)PrefabUtility.InstantiatePrefab(chars.FPArmsCamcorder);
            fpArms.transform.SetParent(camGo.transform, false);
            fpArms.transform.localPosition = new Vector3(0f, -0.02f, 0.14f);
            fpArms.SetActive(false);

            // Cuerpo 3D de Gustavo 1.78 m en modo ShadowsOnly para proyectar sombra realista en el sol
            var shadowBody = (GameObject)PrefabUtility.InstantiatePrefab(chars.Gustavo);
            shadowBody.name = "Gustavo_ShadowBody_1p78";
            shadowBody.transform.SetParent(p.transform, false);
            foreach (var r in shadowBody.GetComponentsInChildren<Renderer>(true))
                r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            Animator gAnim = shadowBody.GetComponent<Animator>();

            var srcSteps = p.AddComponent<AudioSource>();
            srcSteps.playOnAwake = false; srcSteps.spatialBlend = 0f;
            var chSfx = BuildReflect.AddComp(p, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(chSfx, "channel", 1);

            BuildReflect.AddComp(p, "PlayerStamina");
            BuildReflect.AddComp(p, "PlayerHealth");
            var inv = BuildReflect.AddComp(p, "MUUKIA.PlayerInventory");
            BuildReflect.SetObj(inv, "audioSource", srcSteps);

            var crouch = BuildReflect.AddComp(p, "PlayerCrouch");
            BuildReflect.SetObj(crouch, "playerCamera", camGo.transform);

            var move = BuildReflect.AddComp(p, "PlayerMovement");
            BuildReflect.SetFloat(move, "walkSpeed", 1.6f);
            BuildReflect.SetFloat(move, "runSpeed", 3.0f);
            BuildReflect.SetBool(move, "allowJump", false);

            var look = BuildReflect.AddComp(p, "PlayerLook");
            BuildReflect.SetObj(look, "playerCamera", camGo.transform);

            var inter = BuildReflect.AddComp(p, "PlayerInteraction");
            BuildReflect.SetObj(inter, "playerCamera", mainCam);
            BuildReflect.SetFloat(inter, "interactionDistance", 2.2f);
            BuildReflect.AddComp(p, "MUUKIA.HoldInteractionController");

            var foot = BuildReflect.AddComp(p, "MUUKIA.FootstepAudioController");
            BuildReflect.SetObj(foot, "characterAnimator", gAnim);
            BuildReflect.SetObj(foot, "stepAudioSource", srcSteps);
            BuildReflect.SetObj(foot, "tileStepClip", audio.StepsTile[0]);
            BuildReflect.SetObj(foot, "woodStepClip", audio.StepsWood[0]);
            BuildReflect.SetObj(foot, "dirtStepClip", audio.StepsDirt[0]);

            BuildReflect.AddComp(p, "MUUKIA.GustavoController");

            var rig = BuildReflect.AddComp(p, "MUUKIA.VideoCameraRig");
            BuildReflect.SetObj(rig, "targetCamera", mainCam);
            BuildReflect.SetObj(rig, "settings", so.VideoCameraDefault);
            BuildReflect.SetObj(rig, "inputActionsAsset", actions);
            BuildReflect.SetBool(rig, "allowFreeToggle", false);
            BuildReflect.SetBool(rig, "requireUnlockFlag", true);
            BuildReflect.SetStr(rig, "requiredUnlockFlagKey", "packed_camcorder");
            BuildReflect.SetObj(rig, "fpArmsRoot", fpArms);
            BuildReflect.SetObj(rig, "fpArmsAnimator", fpArms.GetComponent<Animator>());
            BuildReflect.SetObj(rig, "cameraAudioSource", srcSteps);
            BuildReflect.SetObj(rig, "equipCameraClip", audio.CamcorderPowerOn);

            var bat = BuildReflect.AddComp(p, "MUUKIA.BatterySystem");
            var rec = BuildReflect.AddComp(p, "MUUKIA.EvidenceRecorder");
            BuildReflect.SetObj(rec, "aimCamera", mainCam); BuildReflect.SetObj(rec, "cameraRig", rig);
            var ccCtrl = BuildReflect.AddComp(p, "MUUKIA.CamcorderController");
            BuildReflect.SetObj(ccCtrl, "videoCameraRig", rig); BuildReflect.SetObj(ccCtrl, "batterySystem", bat);
            BuildReflect.SetObj(ccCtrl, "evidenceRecorder", rec); BuildReflect.SetBool(ccCtrl, "enabledOnSceneStart", false);

            var nv = BuildReflect.AddComp(p, "MUUKIA.NightVisionCameraController");
            var irGo = new GameObject("Camcorder_IR_Spot");
            irGo.transform.SetParent(camGo.transform, false);
            var irLight = irGo.AddComponent<Light>();
            irLight.type = LightType.Spot; irLight.range = 16f; irLight.spotAngle = 62f; irLight.intensity = 4.2f; irLight.shadows = LightShadows.None; irLight.enabled = false;
            BuildReflect.SetObj(nv, "irSpotLight", irLight);
            BuildReflect.SetObj(nv, "cameraAudioSource", srcSteps);
            BuildReflect.SetObj(nv, "nightVisionOnClip", audio.NightVisionToggle);
            BuildReflect.SetObj(nv, "nightVisionOffClip", audio.NightVisionToggle);
        }

        private static void BuildUIAndDirector(
            TextureFactory.TextureLibrary tex, AudioFactory.AudioLibrary audio,
            ScriptableObjectFactory.SoLibrary so, Component momComp, Component progMon,
            GameObject carObj, GameObject medsObj, Component _, Camera __)
        {
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();
            Canvas hudCanvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_HUD", 20);

            var hud = BuildReflect.AddComp(hudCanvas.gameObject, "PlayerHUD");

            // Objetivo HUD (esquina superior izquierda)
            var objGo = new GameObject("Panel_Objective", typeof(RectTransform), typeof(CanvasGroup));
            objGo.transform.SetParent(hudCanvas.transform, false);
            var ort = objGo.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0f, 1f); ort.anchorMax = new Vector2(0f, 1f);
            ort.pivot = new Vector2(0f, 1f); ort.anchoredPosition = new Vector2(36f, -32f); ort.sizeDelta = new Vector2(380f, 70f);
            var objHud = BuildReflect.AddComp(objGo, "MUUKIA.ObjectiveHUD");
            var objHead = AddTmp(objGo.transform, "Header", bodyFont, "OBJETIVO", 12f, new Color(0.75f, 0.70f, 0.62f, 0.85f), new Vector2(0f, 18f), new Vector2(360f, 20f), TextAlignmentOptions.Left);
            var objDesc = AddTmp(objGo.transform, "Desc", bodyFont, "", 18f, new Color(0.92f, 0.89f, 0.84f), new Vector2(0f, -8f), new Vector2(360f, 34f), TextAlignmentOptions.Left);
            BuildReflect.SetObj(objHud, "canvasGroup", objGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(objHud, "headerText", objHead);
            BuildReflect.SetObj(objHud, "descriptionText", objDesc);

            // Caja de Subtítulos (franja inferior oscura con degradado sutil)
            var dlgGo = new GameObject("Panel_Subtitles", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            dlgGo.transform.SetParent(hudCanvas.transform, false);
            var drt = dlgGo.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.15f, 0f); drt.anchorMax = new Vector2(0.85f, 0f);
            drt.pivot = new Vector2(0.5f, 0f); drt.anchoredPosition = new Vector2(0f, 22f); drt.sizeDelta = new Vector2(0f, 92f);
            dlgGo.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.02f, 0.68f);
            dlgGo.GetComponent<Image>().raycastTarget = false;

            var spkTmp = AddTmp(dlgGo.transform, "Txt_Speaker", bodyFont, "", 13f, new Color(0.70f, 0.67f, 0.62f), new Vector2(0f, 26f), new Vector2(720f, 24f), TextAlignmentOptions.Center);
            var txtTmp = AddTmp(dlgGo.transform, "Txt_Content", bodyFont, "", 20f, new Color(0.95f, 0.93f, 0.88f), new Vector2(0f, -10f), new Vector2(760f, 54f), TextAlignmentOptions.Center);

            var dmg = BuildReflect.AddComp(dlgGo, "MUUKIA.DialogueManager");
            var dlgSrc = dlgGo.AddComponent<AudioSource>(); dlgSrc.playOnAwake = false;
            var chDlg = BuildReflect.AddComp(dlgGo, "MUUKIA.AudioChannel"); BuildReflect.SetEnum(chDlg, "channel", 3);
            BuildReflect.SetObj(dmg, "dialogueCanvasGroup", dlgGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dmg, "speakerTextTMP", spkTmp);
            BuildReflect.SetObj(dmg, "contentTextTMP", txtTmp);
            BuildReflect.SetObj(dmg, "dialogueAudioSource", dlgSrc);
            BuildReflect.SetObj(dmg, "defaultTypewriterBlip", audio.UiTypewriterBlip);

            // Visor de documentos
            var docPanel = new GameObject("Panel_DocumentViewer", typeof(RectTransform), typeof(Image));
            docPanel.transform.SetParent(hudCanvas.transform, false);
            docPanel.GetComponent<RectTransform>().sizeDelta = new Vector2(620f, 440f);
            docPanel.GetComponent<Image>().color = new Color(0.06f, 0.055f, 0.05f, 0.94f);
            var docT = AddTmp(docPanel.transform, "DocTitle", bodyFont, "", 22f, Color.white, new Vector2(0f, 165f), new Vector2(560f, 36f), TextAlignmentOptions.Center);
            var docD = AddTmp(docPanel.transform, "DocDate", bodyFont, "", 14f, new Color(0.75f, 0.70f, 0.60f), new Vector2(0f, 130f), new Vector2(560f, 24f), TextAlignmentOptions.Center);
            var docB = AddTmp(docPanel.transform, "DocBody", bodyFont, "", 17f, new Color(0.88f, 0.86f, 0.80f), new Vector2(0f, -10f), new Vector2(540f, 220f), TextAlignmentOptions.TopLeft);
            var closeDoc = UIBuilderUtil.CreateMenuButton(docPanel.transform, "Btn_CloseDoc", "Cerrar [E]", bodyFont, tex.RoundedFrameSprite, 16f, new Vector2(160f, 34f), TextAlignmentOptions.Center);
            closeDoc.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -180f);
            var docUi = BuildReflect.AddComp(hudCanvas.gameObject, "MUUKIA.DocumentViewerUI");
            BuildReflect.SetObj(docUi, "viewerRootPanel", docPanel);
            BuildReflect.SetObj(docUi, "titleTextTMP", docT);
            BuildReflect.SetObj(docUi, "dateTextTMP", docD);
            BuildReflect.SetObj(docUi, "contentTextTMP", docB);
            BuildReflect.SetObj(docUi, "closeButton", closeDoc);
            docPanel.SetActive(false);

            // Fade overlay + Location Banner
            var fadeGo = new GameObject("Panel_FadeOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            fadeGo.transform.SetParent(hudCanvas.transform, false);
            var frt = fadeGo.GetComponent<RectTransform>(); frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
            fadeGo.GetComponent<Image>().color = Color.black; fadeGo.GetComponent<Image>().raycastTarget = false;

            var banGo = new GameObject("Panel_LocationBanner", typeof(RectTransform), typeof(CanvasGroup));
            banGo.transform.SetParent(hudCanvas.transform, false);
            banGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 140f);
            banGo.GetComponent<RectTransform>().sizeDelta = new Vector2(720f, 64f);
            var banTmp = AddTmp(banGo.transform, "Txt_Banner", bodyFont, "", 24f, new Color(0.92f, 0.89f, 0.84f), Vector2.zero, new Vector2(700f, 48f), TextAlignmentOptions.Center);

            // Menú de Pausa compartiendo Panel_Options idéntico al MainMenu
            var pauseRoot = new GameObject("Panel_Pause", typeof(RectTransform), typeof(Image));
            pauseRoot.transform.SetParent(hudCanvas.transform, false);
            var prt = pauseRoot.GetComponent<RectTransform>(); prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.sizeDelta = Vector2.zero;
            pauseRoot.GetComponent<Image>().color = new Color(0.01f, 0.01f, 0.01f, 0.78f);

            var pauseBtns = new GameObject("PauseButtons", typeof(RectTransform));
            pauseBtns.transform.SetParent(pauseRoot.transform, false);
            pauseBtns.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, 240f);
            var bRes = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_Resume", "Reanudar", bodyFont, tex.RoundedFrameSprite, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bRes.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 64f);
            var bOpt = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_PauseOptions", "Opciones", bodyFont, tex.RoundedFrameSprite, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bOpt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 6f);
            var bMenu = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_MainMenu", "Menú principal", bodyFont, tex.RoundedFrameSprite, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bMenu.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -52f);

            UIBuilderUtil.BuildOptionsPanel(pauseRoot.transform, bodyFont, tex.RoundedFrameSprite, audio.UiSelect, pauseBtns, out Component pauseOptCtrl);
            var pauseCtrl = BuildReflect.AddComp(hudCanvas.gameObject, "MUUKIA.PauseMenuController");
            BuildReflect.SetObj(pauseCtrl, "pauseRootPanel", pauseRoot);
            BuildReflect.SetObj(pauseCtrl, "pauseButtonsContainer", pauseBtns);
            BuildReflect.SetObj(pauseCtrl, "optionsMenu", pauseOptCtrl);
            BuildReflect.SetObj(pauseCtrl, "resumeButton", bRes);
            BuildReflect.SetObj(pauseCtrl, "optionsButton", bOpt);
            BuildReflect.SetObj(pauseCtrl, "mainMenuButton", bMenu);
            pauseRoot.SetActive(false);

            // CH01CasaDirector
            var dirGo = new GameObject("[MUUKIA] CH01CasaDirector");
            var sfxSrc = dirGo.AddComponent<AudioSource>(); sfxSrc.playOnAwake = false;
            var dir = BuildReflect.AddComp(dirGo, "MUUKIA.CH01CasaDirector");
            BuildReflect.SetObj(dir, "masterTextTable", so.TextTableMaster);
            BuildReflect.SetObj(dir, "houseCleanDecayProfile", so.DecayCasaInterior);
            BuildReflect.SetObj(dir, "objPackGear", so.ObjPackGear);
            BuildReflect.SetObj(dir, "objGoToMother", so.ObjTalkMother);
            BuildReflect.SetObj(dir, "objArrangeMeds", so.ObjArrangeMeds);
            BuildReflect.SetObj(dir, "objTakeKeys", so.ObjTakeKeys);
            BuildReflect.SetObj(dir, "objGoToCar", so.ObjGoToCar);
            CH01HomeArtPassBuilder.WireKeysAndHoldBar(null, null, null, null, hudCanvas.transform);
            BuildReflect.SetObj(dir, "motherNPC", momComp);
            BuildReflect.SetObj(dir, "uneaseMonitor", progMon);
            BuildReflect.SetObj(dir, "fadeOverlayGroup", fadeGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dir, "titleBannerGroup", banGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dir, "titleBannerText", banTmp);
            BuildReflect.SetObj(dir, "sceneSfxSource", sfxSrc);
            BuildReflect.SetObj(dir, "carBoardClip", audio.CarDoorSlam);
        }

        private static TMP_Text AddTmp(Transform p, string name, TMP_FontAsset font, string txt, float sz, Color col, Vector2 pos, Vector2 size, TextAlignmentOptions align)
        {
            var g = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            g.transform.SetParent(p, false);
            g.GetComponent<RectTransform>().anchoredPosition = pos; g.GetComponent<RectTransform>().sizeDelta = size;
            var t = g.GetComponent<TextMeshProUGUI>(); if (font != null) t.font = font;
            t.text = txt; t.fontSize = sz; t.color = col; t.alignment = align; t.raycastTarget = false; return t;
        }

        private static void SpawnPack(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent, ScriptableObject table) =>
            BuildReflect.SetObj(Spawn(prefab, pos, rot, parent).GetComponent(BuildReflect.FindType("MUUKIA.PackableItemInteractable")), "textTable", table);

        private static GameObject SpawnClue(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent, ScriptableObject clueDef, ScriptableObject diaryDef = null, bool openViewer = false)
        {
            var go = Spawn(prefab, pos, rot, parent);
            var c = go.GetComponent(BuildReflect.FindType("MUUKIA.ClueInteractable"));
            BuildReflect.SetObj(c, "clueDefinition", clueDef);
            if (diaryDef != null) BuildReflect.SetObj(c, "diaryEntryOnExamine", diaryDef);
            if (openViewer) BuildReflect.SetBool(c, "openInDocumentViewer", true);
            return go;
        }

        private static Transform MakeWaypoint(string name, Transform p, Vector3 pos)
        {
            var g = new GameObject(name).transform; g.SetParent(p, false); g.position = pos; return g;
        }

        private static void AddAmbientSource(string name, Vector3 pos, AudioClip clip, float vol, float maxDist, float spatial)
        {
            var g = new GameObject(name); g.transform.position = pos;
            var s = g.AddComponent<AudioSource>();
            s.clip = clip; s.loop = true; s.playOnAwake = true; s.volume = vol; s.spatialBlend = spatial; s.maxDistance = maxDist;
            var ch = BuildReflect.AddComp(g, "MUUKIA.AudioChannel"); BuildReflect.SetEnum(ch, "channel", 2);
        }

        private static GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent, false);
            inst.transform.SetPositionAndRotation(pos, rot);
            return inst;
        }
    }
}
#endif
