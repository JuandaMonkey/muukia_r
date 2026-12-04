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
    /// Construye CH01_02_Clinic (Assets/_Project/Scenes/Chapter1/CH01_02_Clinic/CH01_02_Clinic.unity):
    /// estacionamiento con sedán, rampa accesible (<= 0.30 m), fachada de clínica psiquiátrica y recepción,
    /// Mamá entrando por la puerta, PhoneMessageUI con mensaje literal de Ramírez y retorno al auto.
    /// </summary>
    public static class CH01ClinicSceneBuilder
    {
        public const string SceneDir = "Assets/_Project/Scenes/Chapter1/CH01_02_Clinic";
        public const string ScenePath = SceneDir + "/CH01_02_Clinic.unity";

        public static void BuildClinicScene(
            TextureFactory.TextureLibrary tex,
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            PrefabFactory_House.HousePrefabLibrary house,
            PrefabFactory_Props.PropsPrefabLibrary props,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so,
            Chapter1SoFactory.ExtendedSoLibrary extSo)
        {
            BuildReflect.EnsureDir(SceneDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            var env = new GameObject("Clinic_Exterior_And_Lobby").transform;
            BuildClinicGeometry(env, mats, house);
            SceneMigrationUtil.CreateMetricReferenceGauges(env, new Vector3(-9.0f, 0f, -6.0f), mats.ConcreteBlock);

            var sedanGo = Spawn(props.SedanGustavo, new Vector3(-2.6f, 0.02f, 1.8f), Quaternion.Euler(0f, 90f, 0f), env);
            var oldCarExit = sedanGo.GetComponent(BuildReflect.FindType("MUUKIA.CarExitInteractable"));
            if (oldCarExit != null) Object.DestroyImmediate(oldCarExit);
            var clinicCar = sedanGo.AddComponent<ClinicCarInteractable>();
            clinicCar.Configure(so.TextTableMaster as TextTableSO);

            var wpRoot = new GameObject("Mother_Clinic_Waypoints").transform;
            wpRoot.SetParent(env, false);
            Transform wp1 = MakeWp("WP1_Sidewalk", wpRoot, new Vector3(1.5f, 0.10f, 4.0f));
            Transform wp2 = MakeWp("WP2_ClinicDoor", wpRoot, new Vector3(5.0f, 0.15f, 7.6f));
            Transform wp3 = MakeWp("WP3_InsideLobby", wpRoot, new Vector3(5.0f, 0.15f, 10.6f));

            var momGo = Spawn(chars.Mother, new Vector3(0.35f, 0.05f, 2.5f), Quaternion.Euler(0f, 30f, 0f), env);
            var momComp = momGo.GetComponent<MotherNPC>();
            var momLook = momGo.GetComponent<MotherLookAtController>();
            if (momLook != null) momLook.SetSeated(false);

            // Personal de clínica estilizado en recepción usando la misma fábrica compartida
            var staffGo = new GameObject("NPC_ClinicStaff");
            staffGo.transform.SetParent(env, false);
            staffGo.transform.SetPositionAndRotation(new Vector3(5.20f, 0.15f, 13.0f), Quaternion.Euler(0f, 180f, 0f));
            var staffSpec = CharacterStyleKit.GetPreset("ClinicStaff");
            CharacterRigHierarchy staffRig = CharacterStyleKit.BuildRiggedHierarchy(staffGo.transform, "Visual", staffSpec);
            CharacterStyleKit.AttachControllerAndAnchor(staffGo, staffRig, staffSpec, allowHeadLook: true);
            var momSo = new SerializedObject(momComp);
            momSo.FindProperty("isInClinicScene").boolValue = true;
            var wps = momSo.FindProperty("walkToCarWaypoints");
            wps.ClearArray();
            Transform[] arr = { wp1, wp2, wp3 };
            for (int i = 0; i < arr.Length; i++)
            {
                wps.InsertArrayElementAtIndex(i);
                wps.GetArrayElementAtIndex(i).objectReferenceValue = arr[i];
            }
            momSo.ApplyModifiedPropertiesWithoutUndo();

            var trigGo = new GameObject("Trigger_ClinicEntrance");
            trigGo.transform.SetParent(env, false);
            trigGo.transform.position = new Vector3(5.0f, 1.1f, 6.2f);
            var trigCol = trigGo.AddComponent<BoxCollider>();
            trigCol.isTrigger = true;
            trigCol.size = new Vector3(4.5f, 2.2f, 2.6f);
            trigGo.AddComponent<ClinicEntranceTrigger>();

            GameObject player = BuildPlayerForScene(audio, chars, so, actions, out Camera mainCam);
            BuildUIAndDirector(tex, audio, so, extSo, momComp, player.GetComponent<HoldInteractionController>(), mainCam);
            ApplyClinicLighting(env);
            CH01V2ClinicAndMontageArtPass.ApplyClinic(env, mats, props);

            var ambGo = new GameObject("AMB_Clinic_Morning");
            var ambSrc = ambGo.AddComponent<AudioSource>();
            ambSrc.clip = audio.DistantTraffic;
            ambSrc.loop = true;
            ambSrc.playOnAwake = true;
            ambSrc.volume = 0.22f;
            var ch = BuildReflect.AddComp(ambGo, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(ch, "channel", 2);

            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
        }

        private static void BuildClinicGeometry(Transform env, MaterialFactory.MaterialLibrary mats, PrefabFactory_House.HousePrefabLibrary house)
        {
            // Estacionamiento y acera accesible (desnivel <= 0.15 m)
            CreateBox(env, "Parking_Asphalt", new Vector3(4f, -0.05f, 1.5f), new Vector3(24f, 0.10f, 13f), mats.ConcretePatio, true);
            CreateBox(env, "Sidewalk_Ramp", new Vector3(5.0f, 0.05f, 6.0f), new Vector3(14f, 0.10f, 4.0f), mats.ConcreteBlock, true);
            CreateBox(env, "Lobby_Floor", new Vector3(5.0f, 0.075f, 10.5f), new Vector3(10f, 0.15f, 5.2f), mats.TileFloor, true);
            CreateBox(env, "Lobby_Ceiling", new Vector3(5.0f, 2.95f, 10.5f), new Vector3(10f, 0.15f, 5.2f), mats.PlasterOchre, true);

            // Fachada Clínica con vano central 1.40 m x 2.20 m en X = 4.3..5.7, Z = 8.0
            CreateBox(env, "Clinic_WallFront_L", new Vector3(2.15f, 1.45f, 8.0f), new Vector3(4.3f, 2.90f, 0.25f), mats.PlasterOchre, true);
            CreateBox(env, "Clinic_WallFront_R", new Vector3(7.85f, 1.45f, 8.0f), new Vector3(4.3f, 2.90f, 0.25f), mats.PlasterOchre, true);
            CreateBox(env, "Clinic_WallFront_Top", new Vector3(5.0f, 2.55f, 8.0f), new Vector3(1.4f, 0.70f, 0.25f), mats.PlasterOchre, true);
            CreateBox(env, "Clinic_WallBack", new Vector3(5.0f, 1.45f, 13.0f), new Vector3(10f, 2.90f, 0.25f), mats.PlasterOchre, true);
            CreateBox(env, "Clinic_WallSide_L", new Vector3(0.0f, 1.45f, 10.5f), new Vector3(0.25f, 2.90f, 5.2f), mats.PlasterOchre, true);
            CreateBox(env, "Clinic_WallSide_R", new Vector3(10.0f, 1.45f, 10.5f), new Vector3(0.25f, 2.90f, 5.2f), mats.PlasterOchre, true);

            // Letrero sobrio
            CreateBox(env, "Clinic_SignBoard", new Vector3(5.0f, 2.65f, 7.84f), new Vector3(3.4f, 0.45f, 0.06f), mats.WoodDark, false);

            // Mostrador recepción y perímetro exterior
            CreateBox(env, "Reception_Desk", new Vector3(7.4f, 0.55f, 11.2f), new Vector3(2.2f, 1.10f, 0.75f), mats.WoodDark, true);
            CreateBox(env, "Perimeter_Fence_W", new Vector3(-7.5f, 0.8f, 3.0f), new Vector3(0.25f, 1.6f, 20f), mats.ConcreteBlock, true);
            CreateBox(env, "Perimeter_Fence_E", new Vector3(15.5f, 0.8f, 3.0f), new Vector3(0.25f, 1.6f, 20f), mats.ConcreteBlock, true);
            CreateBox(env, "Perimeter_Fence_S", new Vector3(4.0f, 0.8f, -5.0f), new Vector3(23f, 1.6f, 0.25f), mats.ConcreteBlock, true);

            if (house.DiningChair != null)
            {
                var c1 = Spawn(house.DiningChair, new Vector3(2.2f, 0.15f, 11.6f), Quaternion.Euler(0f, 90f, 0f), env);
                c1.name = "Waiting_Chair_1";
            }
        }

        public static GameObject BuildPlayerForScene(
            AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so,
            InputActionAsset actions,
            out Camera mainCam)
        {
            var spGo = new GameObject("SpawnPoint_Clinic");
            spGo.transform.position = new Vector3(-0.3f, 0.05f, 1.8f);
            spGo.transform.rotation = Quaternion.Euler(0f, 25f, 0f);
            spGo.AddComponent<SpawnPoint>();

            var p = new GameObject("Player_Gustavo") { tag = "Player" };
            p.transform.SetPositionAndRotation(spGo.transform.position, spGo.transform.rotation);

            var cc = p.AddComponent<CharacterController>();
            cc.height = 1.80f; cc.radius = 0.30f; cc.center = new Vector3(0f, 0.90f, 0f); cc.stepOffset = 0.30f;

            var camGo = new GameObject("PlayerCamera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(p.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            mainCam = camGo.GetComponent<Camera>();
            mainCam.nearClipPlane = 0.08f; mainCam.fieldOfView = 60f;
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            var fpArms = (GameObject)PrefabUtility.InstantiatePrefab(chars.FPArmsCamcorder);
            fpArms.transform.SetParent(camGo.transform, false);
            fpArms.transform.localPosition = new Vector3(0f, -0.02f, 0.14f);
            fpArms.SetActive(false);

            var srcSteps = p.AddComponent<AudioSource>();
            srcSteps.playOnAwake = false; srcSteps.spatialBlend = 0f;
            var chSfx = BuildReflect.AddComp(p, "MUUKIA.AudioChannel");
            BuildReflect.SetEnum(chSfx, "channel", 1);

            p.AddComponent<PlayerStamina>();
            p.AddComponent<PlayerHealth>();
            p.AddComponent<PlayerInventory>();
            var crouch = p.AddComponent<PlayerCrouch>();
            BuildReflect.SetObj(crouch, "playerCamera", camGo.transform);

            var move = p.AddComponent<PlayerMovement>();
            BuildReflect.SetFloat(move, "walkSpeed", 1.6f);
            BuildReflect.SetFloat(move, "runSpeed", 3.0f);
            BuildReflect.SetBool(move, "allowJump", false);

            var look = p.AddComponent<PlayerLook>();
            BuildReflect.SetObj(look, "playerCamera", camGo.transform);

            var inter = p.AddComponent<PlayerInteraction>();
            BuildReflect.SetObj(inter, "playerCamera", mainCam);
            BuildReflect.SetFloat(inter, "interactionDistance", 2.2f);
            p.AddComponent<HoldInteractionController>();

            var foot = p.AddComponent<FootstepAudioController>();
            BuildReflect.SetObj(foot, "stepAudioSource", srcSteps);
            BuildReflect.SetObj(foot, "tileStepClip", audio.StepsTile[0]);
            BuildReflect.SetObj(foot, "woodStepClip", audio.StepsWood[0]);
            BuildReflect.SetObj(foot, "dirtStepClip", audio.StepsDirt[0]);

            p.AddComponent<GustavoController>();

            var rig = p.AddComponent<VideoCameraRig>();
            BuildReflect.SetObj(rig, "targetCamera", mainCam);
            BuildReflect.SetObj(rig, "settings", so.VideoCameraDefault);
            BuildReflect.SetObj(rig, "inputActionsAsset", actions);
            BuildReflect.SetBool(rig, "allowFreeToggle", true);
            BuildReflect.SetBool(rig, "requireUnlockFlag", false);
            BuildReflect.SetObj(rig, "fpArmsRoot", fpArms);
            BuildReflect.SetObj(rig, "fpArmsAnimator", fpArms.GetComponent<Animator>());
            BuildReflect.SetObj(rig, "cameraAudioSource", srcSteps);
            BuildReflect.SetObj(rig, "equipCameraClip", audio.CamcorderPowerOn);

            var battery = p.AddComponent<BatterySystem>();
            battery.Configure(0.85f, 1, srcSteps, audio.CamcorderRecBeep, audio.CamcorderLowBattery);
            var recorder = p.AddComponent<EvidenceRecorder>();
            BuildReflect.SetObj(recorder, "aimCamera", mainCam);
            BuildReflect.SetObj(recorder, "cameraRig", rig);
            BuildReflect.SetObj(recorder, "audioSource", srcSteps);
            BuildReflect.SetObj(recorder, "captureBeepClip", audio.CamcorderRecBeep);
            var camCtrl = p.AddComponent<CamcorderController>();
            camCtrl.Configure(rig, battery, recorder, enableOnStart: true);

            var nv = p.AddComponent<NightVisionCameraController>();
            var irGo = new GameObject("Camcorder_IR_Spot");
            irGo.transform.SetParent(camGo.transform, false);
            var irLight = irGo.AddComponent<Light>();
            irLight.type = LightType.Spot; irLight.range = 16f; irLight.spotAngle = 62f; irLight.intensity = 4.2f; irLight.shadows = LightShadows.None; irLight.enabled = false;
            BuildReflect.SetObj(nv, "irSpotLight", irLight);
            BuildReflect.SetObj(nv, "cameraAudioSource", srcSteps);
            BuildReflect.SetObj(nv, "nightVisionOnClip", audio.NightVisionToggle);
            BuildReflect.SetObj(nv, "nightVisionOffClip", audio.NightVisionToggle);

            return p;
        }

        private static void BuildUIAndDirector(
            TextureFactory.TextureLibrary tex,
            AudioFactory.AudioLibrary audio,
            ScriptableObjectFactory.SoLibrary so,
            Chapter1SoFactory.ExtendedSoLibrary extSo,
            MotherNPC momComp,
            HoldInteractionController holdCtrl,
            Camera _)
        {
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();
            Canvas hudCanvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_HUD", 20);
            hudCanvas.gameObject.AddComponent<PlayerHUD>();

            var objGo = new GameObject("Panel_Objective", typeof(RectTransform), typeof(CanvasGroup));
            objGo.transform.SetParent(hudCanvas.transform, false);
            var ort = objGo.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0f, 1f); ort.anchorMax = new Vector2(0f, 1f);
            ort.pivot = new Vector2(0f, 1f); ort.anchoredPosition = new Vector2(36f, -32f); ort.sizeDelta = new Vector2(380f, 70f);
            var objHud = objGo.AddComponent<ObjectiveHUD>();
            var objHead = AddTmp(objGo.transform, "Header", bodyFont, "OBJETIVO", 12f, new Color(0.75f, 0.70f, 0.62f, 0.85f), new Vector2(0f, 18f), new Vector2(360f, 20f), TextAlignmentOptions.Left);
            var objDesc = AddTmp(objGo.transform, "Desc", bodyFont, "", 18f, new Color(0.92f, 0.89f, 0.84f), new Vector2(0f, -8f), new Vector2(360f, 34f), TextAlignmentOptions.Left);
            BuildReflect.SetObj(objHud, "canvasGroup", objGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(objHud, "headerText", objHead);
            BuildReflect.SetObj(objHud, "descriptionText", objDesc);

            // Hold prompt bar
            var holdGo = new GameObject("Panel_HoldPrompt", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            holdGo.transform.SetParent(hudCanvas.transform, false);
            holdGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -72f);
            holdGo.GetComponent<RectTransform>().sizeDelta = new Vector2(180f, 8f);
            holdGo.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.7f);
            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(holdGo.transform, false);
            var frt = fillGo.GetComponent<RectTransform>(); frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
            var fillImg = fillGo.GetComponent<Image>();
            fillImg.type = Image.Type.Filled; fillImg.fillMethod = Image.FillMethod.Horizontal; fillImg.color = new Color(0.95f, 0.74f, 0.36f, 0.95f);
            var holdUi = holdGo.AddComponent<HoldPromptUI>();
            holdUi.Configure(holdCtrl, holdGo.GetComponent<CanvasGroup>(), fillImg);

            // PhoneMessageUI
            var phoneGo = new GameObject("Panel_PhoneMessage", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            phoneGo.transform.SetParent(hudCanvas.transform, false);
            var phRt = phoneGo.GetComponent<RectTransform>();
            phRt.anchorMin = new Vector2(1f, 0f); phRt.anchorMax = new Vector2(1f, 0f);
            phRt.pivot = new Vector2(1f, 0f); phRt.anchoredPosition = new Vector2(-32f, 32f); phRt.sizeDelta = new Vector2(360f, 150f);
            phoneGo.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.06f, 0.92f);
            var phSender = AddTmp(phoneGo.transform, "Txt_Sender", bodyFont, "", 15f, new Color(0.95f, 0.74f, 0.36f), new Vector2(-55f, 52f), new Vector2(210f, 24f), TextAlignmentOptions.Left);
            var phTime = AddTmp(phoneGo.transform, "Txt_Time", bodyFont, "", 13f, new Color(0.7f, 0.7f, 0.7f), new Vector2(115f, 52f), new Vector2(90f, 22f), TextAlignmentOptions.Right);
            var phBody = AddTmp(phoneGo.transform, "Txt_Body", bodyFont, "", 16f, new Color(0.92f, 0.92f, 0.88f), new Vector2(0f, -14f), new Vector2(320f, 92f), TextAlignmentOptions.TopLeft);
            var phSrc = phoneGo.AddComponent<AudioSource>(); phSrc.playOnAwake = false;
            var phCh = BuildReflect.AddComp(phoneGo, "MUUKIA.AudioChannel"); BuildReflect.SetEnum(phCh, "channel", 4);
            var phoneUi = phoneGo.AddComponent<PhoneMessageUI>();
            phoneUi.Configure(phoneGo.GetComponent<CanvasGroup>(), phSender, phTime, phBody, phSrc, audio.CamcorderRecBeep);

            // Fade & Banner
            var fadeGo = new GameObject("Panel_FadeOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            fadeGo.transform.SetParent(hudCanvas.transform, false);
            var fadRt = fadeGo.GetComponent<RectTransform>(); fadRt.anchorMin = Vector2.zero; fadRt.anchorMax = Vector2.one; fadRt.sizeDelta = Vector2.zero;
            fadeGo.GetComponent<Image>().color = Color.black; fadeGo.GetComponent<Image>().raycastTarget = false;

            var banGo = new GameObject("Panel_LocationBanner", typeof(RectTransform), typeof(CanvasGroup));
            banGo.transform.SetParent(hudCanvas.transform, false);
            banGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 140f);
            banGo.GetComponent<RectTransform>().sizeDelta = new Vector2(720f, 64f);
            var banTmp = AddTmp(banGo.transform, "Txt_Banner", bodyFont, "", 24f, new Color(0.92f, 0.89f, 0.84f), Vector2.zero, new Vector2(700f, 48f), TextAlignmentOptions.Center);

            // DialogueManager & Pause
            var dlgGo = new GameObject("Panel_Subtitles", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            dlgGo.transform.SetParent(hudCanvas.transform, false);
            dlgGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -260f);
            dlgGo.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 84f);
            dlgGo.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.02f, 0.68f);
            var spkTmp = AddTmp(dlgGo.transform, "Txt_Speaker", bodyFont, "", 13f, new Color(0.70f, 0.67f, 0.62f), new Vector2(0f, 24f), new Vector2(720f, 22f), TextAlignmentOptions.Center);
            var txtTmp = AddTmp(dlgGo.transform, "Txt_Content", bodyFont, "", 20f, new Color(0.95f, 0.93f, 0.88f), new Vector2(0f, -10f), new Vector2(720f, 50f), TextAlignmentOptions.Center);
            var dmg = dlgGo.AddComponent<DialogueManager>();
            var dlgSrc = dlgGo.AddComponent<AudioSource>(); dlgSrc.playOnAwake = false;
            var chDlg = BuildReflect.AddComp(dlgGo, "MUUKIA.AudioChannel"); BuildReflect.SetEnum(chDlg, "channel", 3);
            BuildReflect.SetObj(dmg, "dialogueCanvasGroup", dlgGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dmg, "speakerTextTMP", spkTmp);
            BuildReflect.SetObj(dmg, "contentTextTMP", txtTmp);
            BuildReflect.SetObj(dmg, "dialogueAudioSource", dlgSrc);
            BuildReflect.SetObj(dmg, "defaultTypewriterBlip", audio.UiTypewriterBlip);

            BuildPauseOverlay(hudCanvas.transform, bodyFont, tex.RoundedFrameSprite, audio.UiSelect);

            var dirGo = new GameObject("[MUUKIA] CH01ClinicDirector");
            var sfxSrc = dirGo.AddComponent<AudioSource>(); sfxSrc.playOnAwake = false;
            var chSfx = BuildReflect.AddComp(dirGo, "MUUKIA.AudioChannel"); BuildReflect.SetEnum(chSfx, "channel", 1);
            var dir = dirGo.AddComponent<CH01ClinicDirector>();
            dir.Configure(
                so.TextTableMaster as TextTableSO,
                extSo.ObjClinicAccompany as ObjectiveDefinitionSO,
                extSo.ObjClinicCar as ObjectiveDefinitionSO,
                extSo.PhoneMsgRamirez as PhoneMessageSO,
                momComp,
                phoneUi,
                fadeGo.GetComponent<CanvasGroup>(),
                banGo.GetComponent<CanvasGroup>(),
                banTmp,
                sfxSrc,
                audio.CarEngineIdle);
        }

        private static void BuildPauseOverlay(Transform canvasRoot, TMP_FontAsset font, Sprite frame, AudioClip click)
        {
            var pauseRoot = new GameObject("Panel_Pause", typeof(RectTransform), typeof(Image));
            pauseRoot.transform.SetParent(canvasRoot, false);
            var prt = pauseRoot.GetComponent<RectTransform>(); prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.sizeDelta = Vector2.zero;
            pauseRoot.GetComponent<Image>().color = new Color(0.01f, 0.01f, 0.01f, 0.78f);

            var pauseBtns = new GameObject("PauseButtons", typeof(RectTransform));
            pauseBtns.transform.SetParent(pauseRoot.transform, false);
            pauseBtns.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, 240f);
            var bRes = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_Resume", "Reanudar", font, frame, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bRes.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 64f);
            var bOpt = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_PauseOptions", "Opciones", font, frame, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bOpt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 6f);
            var bMenu = UIBuilderUtil.CreateMenuButton(pauseBtns.transform, "Btn_MainMenu", "Menú principal", font, frame, 22f, new Vector2(280f, 42f), TextAlignmentOptions.Center);
            bMenu.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -52f);

            UIBuilderUtil.BuildOptionsPanel(pauseRoot.transform, font, frame, click, pauseBtns, out Component pauseOptCtrl);
            var pauseCtrl = canvasRoot.gameObject.AddComponent<PauseMenuController>();
            BuildReflect.SetObj(pauseCtrl, "pauseRootPanel", pauseRoot);
            BuildReflect.SetObj(pauseCtrl, "pauseButtonsContainer", pauseBtns);
            BuildReflect.SetObj(pauseCtrl, "optionsMenu", pauseOptCtrl);
            BuildReflect.SetObj(pauseCtrl, "resumeButton", bRes);
            BuildReflect.SetObj(pauseCtrl, "optionsButton", bOpt);
            BuildReflect.SetObj(pauseCtrl, "mainMenuButton", bMenu);
            pauseRoot.SetActive(false);
        }

        private static void ApplyClinicLighting(Transform env)
        {
            Material skyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_Sky_SonoraMorning.mat");
            if (skyMat != null) RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.11f, 0.10f, 0.085f);
            RenderSettings.ambientEquatorColor = new Color(0.06f, 0.055f, 0.048f);
            RenderSettings.ambientGroundColor = new Color(0.028f, 0.024f, 0.020f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.24f, 0.21f, 0.19f);
            RenderSettings.fogDensity = 0.011f;

            var sunGo = new GameObject("Sun_Sonora_Clinic");
            sunGo.transform.rotation = Quaternion.Euler(26f, 130f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.00f, 0.80f, 0.56f);
            sun.intensity = 2.6f;
            sun.shadows = LightShadows.Soft;
            RenderSettings.sun = sun;

            var lobbyLightGo = new GameObject("Light_ClinicLobby");
            lobbyLightGo.transform.SetParent(env, false);
            lobbyLightGo.transform.position = new Vector3(5.0f, 2.6f, 10.5f);
            var l = lobbyLightGo.AddComponent<Light>();
            l.type = LightType.Point; l.range = 10f; l.intensity = 1.6f; l.color = new Color(0.95f, 0.96f, 0.92f); l.shadows = LightShadows.None;
        }

        private static TMP_Text AddTmp(Transform p, string name, TMP_FontAsset font, string txt, float sz, Color col, Vector2 pos, Vector2 size, TextAlignmentOptions align)
        {
            var g = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            g.transform.SetParent(p, false);
            g.GetComponent<RectTransform>().anchoredPosition = pos;
            g.GetComponent<RectTransform>().sizeDelta = size;
            var t = g.GetComponent<TextMeshProUGUI>(); if (font != null) t.font = font;
            t.text = txt; t.fontSize = sz; t.color = col; t.alignment = align; t.raycastTarget = false;
            return t;
        }

        private static Transform MakeWp(string name, Transform p, Vector3 pos)
        {
            var g = new GameObject(name).transform; g.SetParent(p, false); g.position = pos; return g;
        }

        private static GameObject Spawn(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent, false);
            inst.transform.SetPositionAndRotation(pos, rot);
            return inst;
        }

        private static GameObject CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool withCollider)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            Collider c = go.GetComponent<Collider>();
            if (!withCollider && c != null) Object.DestroyImmediate(c);
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }
    }
}
#endif
