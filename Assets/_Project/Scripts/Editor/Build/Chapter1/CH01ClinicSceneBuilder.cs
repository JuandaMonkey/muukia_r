#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Builder maestro de CH01_02_Clinic (Assets/_Project/Scenes/Chapter1/CH01_02_Clinic/CH01_02_Clinic.unity).
    ///
    /// COORDENADAS FINALES (+Z norte, +X este, 1 u = 1 m):
    /// - Origen (0, 0, 0): centro del estacionamiento (terreno 64 × 50 m: X=-32..+32, Z=-22..+30).
    /// - Calle sur con tráfico en bucle: Z = -26.0. Barda sur y caseta vigilancia: Z = -21.5, abertura acceso X = -10.5..-4.5.
    /// - Sedán de Gustavo: (0.0, 0.02, -12.0), mirando al norte (+Z), 30.0 m al sur de la entrada.
    /// - Clínica 2 niveles (26 × 12 m): centro en (0.0, 0.60, 24.0), altura total 8.0 m (parapeto Y=8.60).
    /// - Entrada doble de vidrio (1.80 × 2.20 m): (0.0, 0.60, 18.0); descanso (4.8 × 2.3 m, Y=0.60) en Z = 16.95.
    /// - Escalones alternativos (3×0.16 m): X=0, Z=14.35..15.65; rampa accesible (<=8%): X=-9.7..-2.0, Z=15.0, Y=0.08..0.60.
    /// - Banqueta podotáctil: Z = 8.0..14.4 (Y=0.08); paso peatonal cebrado: X=0, Z = 4.0..7.2.
    /// </summary>
    public static class CH01ClinicSceneBuilder
    {
        public const string SceneDir = "Assets/_Project/Scenes/Chapter1/CH01_02_Clinic";
        public const string ScenePath = SceneDir + "/CH01_02_Clinic.unity";

        [MenuItem("MUUKIA/Build/Construir CH01_02_Clinic", priority = 22)]
        public static void BuildClinicStandaloneMenu()
        {
            BuildClinicStandaloneInternal(interactive: !Application.isBatchMode);
        }

        public static void BuildClinicStandaloneBatch()
        {
            bool ok = BuildClinicStandaloneInternal(interactive: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        private static bool BuildClinicStandaloneInternal(bool interactive)
        {
            var audio = AudioFactory.BuildAllAudio();
            var tex = TextureFactory.BuildAllTextures();
            var mats = MaterialFactory.BuildAllMaterials(tex);
            var meshes = MeshFactory.BuildAllMeshes();
            var so = ScriptableObjectFactory.BuildAllScriptableObjects(audio);
            var chars = CharacterFactory.BuildAllCharacters(mats, meshes);
            var extSo = Chapter1SoFactory.BuildAll(audio, so.TextTableMaster);
            BuildClinicScene(tex, mats, audio, null, null, chars, so, extSo);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            bool valid = Validator.Run(out _, showDialog: interactive);
            return valid;
        }

        public static void BuildClinicScene(
            TextureFactory.TextureLibrary tex,
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            PrefabFactory_House.HousePrefabLibrary _,
            PrefabFactory_Props.PropsPrefabLibrary __,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so,
            Chapter1SoFactory.ExtendedSoLibrary extSo)
        {
            BuildReflect.EnsureDir(SceneDir);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            ClinicDataAndAudioBuilder.ClinicAudioBundle clinicAudio = ClinicDataAndAudioBuilder.BuildAllAudio();
            ClinicMeshAndMaterialKit.ClinicMaterialSet cMats = ClinicMeshAndMaterialKit.BuildMaterials();

            var env = new GameObject("Clinic_Exterior_And_Lobby").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(env, new Vector3(-25.0f, 0f, -18.0f), mats.ConcreteBlock);

            var trafficCars = ClinicEnvironmentBuilder.BuildEnvironment(env, cMats, mats.MesquiteBark, mats.DesertRidge, out Transform[] heatQuads);
            ClinicBuildingBuilder.ClinicBuildingRefs bldg = ClinicBuildingBuilder.BuildClinicAndRamp(env, cMats, mats.WoodDark, so.TextTableMaster as TextTableSO);
            ClinicVehicleBuilder.SedanRigRefs sedan = ClinicVehicleBuilder.SpawnGustavoSedan(env, new Vector3(0f, 0.02f, -12.0f), 0f, cMats, so.TextTableMaster as TextTableSO);

            var trigGo = new GameObject("Trigger_ClinicEntrance");
            trigGo.transform.SetParent(env, false);
            trigGo.transform.position = bldg.EntranceWaitAnchor.position + new Vector3(0f, 1.0f, 0f);
            var trigCol = trigGo.AddComponent<BoxCollider>();
            trigCol.isTrigger = true;
            trigCol.size = new Vector3(4.0f, 2.2f, 2.4f);
            trigGo.AddComponent<ClinicEntranceTrigger>();

            GameObject player = BuildPlayerForScene(audio, chars, so, actions, out Camera mainCam);
            var spOld = GameObject.Find("SpawnPoint_Clinic");
            if (spOld != null) Object.DestroyImmediate(spOld);

            var actors = ClinicCharactersAndLifeBuilder.BuildCharactersAndLighting(
                env, player, mainCam, chars, bldg, cMats, trafficCars, heatQuads, clinicAudio);

            player.transform.SetPositionAndRotation(actors.StandingSpawnPoint.position, actors.StandingSpawnPoint.rotation);

            FootstepAudioController foot = player.GetComponent<FootstepAudioController>();
            if (foot != null)
            {
                BuildReflect.SetObj(foot, "asphaltStepClip", clinicAudio.StepAsphalt);
                BuildReflect.SetObj(foot, "concreteStepClip", clinicAudio.StepConcrete);
                BuildReflect.SetObj(foot, "gravelStepClip", clinicAudio.StepGravel);
            }

            BuildUIAndDirectors(tex, audio, clinicAudio, so, extSo, bldg, sedan, actors, player, mainCam);
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);

            if (!ClinicReachabilityAuditor.RunAudit(out string auditMsg))
            {
                Debug.LogError("[CH01ClinicSceneBuilder] Falló auditoría de alcanzabilidad:\n" + auditMsg);
            }
            AssetDatabase.Refresh();
        }

        public static GameObject BuildPlayerForScene(
            AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so,
            InputActionAsset actions,
            out Camera mainCam)
        {
            var spGo = new GameObject("SpawnPoint_Clinic");
            spGo.transform.position = new Vector3(-1.45f, 0.05f, -12.0f);
            spGo.transform.rotation = Quaternion.Euler(0f, 18f, 0f);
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

        private static void BuildUIAndDirectors(
            TextureFactory.TextureLibrary tex,
            AudioFactory.AudioLibrary audio,
            ClinicDataAndAudioBuilder.ClinicAudioBundle clinicAudio,
            ScriptableObjectFactory.SoLibrary so,
            Chapter1SoFactory.ExtendedSoLibrary extSo,
            ClinicBuildingBuilder.ClinicBuildingRefs bldg,
            ClinicVehicleBuilder.SedanRigRefs sedan,
            ClinicCharactersAndLifeBuilder.ActorsAndEnvRefs actors,
            GameObject player,
            Camera mainCam)
        {
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();
            TMP_FontAsset serifFont = UIBuilderUtil.LoadTitleFont();
            Canvas hudCanvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_HUD", 20);
            hudCanvas.gameObject.AddComponent<PlayerHUD>();

            var objGo = new GameObject("Panel_Objective", typeof(RectTransform), typeof(CanvasGroup));
            objGo.transform.SetParent(hudCanvas.transform, false);
            var ort = objGo.GetComponent<RectTransform>();
            ort.anchorMin = new Vector2(0f, 1f); ort.anchorMax = new Vector2(0f, 1f);
            ort.pivot = new Vector2(0f, 1f); ort.anchoredPosition = new Vector2(36f, -32f); ort.sizeDelta = new Vector2(420f, 70f);
            var objHud = objGo.AddComponent<ObjectiveHUD>();
            var objHead = AddTmp(objGo.transform, "Header", bodyFont, "OBJETIVO", 12f, new Color(0.75f, 0.70f, 0.62f, 0.85f), new Vector2(0f, 18f), new Vector2(400f, 20f), TextAlignmentOptions.Left);
            var objDesc = AddTmp(objGo.transform, "Desc", bodyFont, "", 18f, new Color(0.92f, 0.89f, 0.84f), new Vector2(0f, -8f), new Vector2(400f, 34f), TextAlignmentOptions.Left);
            BuildReflect.SetObj(objHud, "canvasGroup", objGo.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(objHud, "headerText", objHead);
            BuildReflect.SetObj(objHud, "descriptionText", objDesc);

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
            holdUi.Configure(player.GetComponent<HoldInteractionController>(), holdGo.GetComponent<CanvasGroup>(), fillImg);

            var promptGo = new GameObject("Panel_ClinicPrompt", typeof(RectTransform), typeof(CanvasGroup));
            promptGo.transform.SetParent(hudCanvas.transform, false);
            promptGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -110f);
            promptGo.GetComponent<RectTransform>().sizeDelta = new Vector2(480f, 36f);
            var promptTmp = AddTmp(promptGo.transform, "Txt_Prompt", bodyFont, "", 18f, new Color(0.95f, 0.92f, 0.85f), Vector2.zero, new Vector2(460f, 32f), TextAlignmentOptions.Center);

            var phoneGo = new GameObject("Panel_PhoneMessage", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            phoneGo.transform.SetParent(hudCanvas.transform, false);
            var phRt = phoneGo.GetComponent<RectTransform>();
            phRt.anchorMin = new Vector2(1f, 0f); phRt.anchorMax = new Vector2(1f, 0f);
            phRt.pivot = new Vector2(1f, 0f); phRt.anchoredPosition = new Vector2(-32f, 32f); phRt.sizeDelta = new Vector2(380f, 160f);
            phoneGo.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.94f);
            var phSender = AddTmp(phoneGo.transform, "Txt_Sender", bodyFont, "", 15f, new Color(0.95f, 0.74f, 0.36f), new Vector2(-60f, 56f), new Vector2(220f, 24f), TextAlignmentOptions.Left);
            var phTime = AddTmp(phoneGo.transform, "Txt_Time", bodyFont, "", 13f, new Color(0.7f, 0.7f, 0.7f), new Vector2(120f, 56f), new Vector2(90f, 22f), TextAlignmentOptions.Right);
            var phBody = AddTmp(phoneGo.transform, "Txt_Body", bodyFont, "", 16f, new Color(0.92f, 0.92f, 0.88f), new Vector2(0f, -12f), new Vector2(340f, 96f), TextAlignmentOptions.TopLeft);
            var phSrc = phoneGo.AddComponent<AudioSource>(); phSrc.playOnAwake = false;
            var phCh = BuildReflect.AddComp(phoneGo, "MUUKIA.AudioChannel"); BuildReflect.SetEnum(phCh, "channel", 4);
            var phoneUi = phoneGo.AddComponent<PhoneMessageUI>();
            phoneUi.Configure(phoneGo.GetComponent<CanvasGroup>(), phSender, phTime, phBody, phSrc, clinicAudio.PhoneBuzzCloth);

            var fadeGo = new GameObject("Panel_FadeOverlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            fadeGo.transform.SetParent(hudCanvas.transform, false);
            var fadRt = fadeGo.GetComponent<RectTransform>(); fadRt.anchorMin = Vector2.zero; fadRt.anchorMax = Vector2.one; fadRt.sizeDelta = Vector2.zero;
            fadeGo.GetComponent<Image>().color = Color.black; fadeGo.GetComponent<Image>().raycastTarget = false;

            var banGo = new GameObject("Panel_LocationBanner", typeof(RectTransform), typeof(CanvasGroup));
            banGo.transform.SetParent(hudCanvas.transform, false);
            banGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 150f);
            banGo.GetComponent<RectTransform>().sizeDelta = new Vector2(780f, 64f);
            var banTmp = AddTmp(banGo.transform, "Txt_Banner", serifFont, "", 24f, new Color(0.92f, 0.89f, 0.84f), Vector2.zero, new Vector2(760f, 48f), TextAlignmentOptions.Center);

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
            BuildReflect.SetObj(dmg, "speakerTextTMP", spkTmp); BuildReflect.SetObj(dmg, "contentTextTMP", txtTmp);
            BuildReflect.SetObj(dmg, "dialogueAudioSource", dlgSrc); BuildReflect.SetObj(dmg, "defaultTypewriterBlip", audio.UiTypewriterBlip);

            BuildPauseOverlay(hudCanvas.transform, bodyFont, tex.RoundedFrameSprite, audio.UiSelect);

            // Director de secuencia completo + CH01ClinicDirector sincronizado para Validator y pruebas legacy
            var dirGo = new GameObject("[MUUKIA] ClinicSequenceDirector");
            var sfxSrc = dirGo.AddComponent<AudioSource>(); sfxSrc.playOnAwake = false;
            BuildReflect.SetEnum(BuildReflect.AddComp(dirGo, "MUUKIA.AudioChannel"), "channel", 1);

            var carAudioGo = new GameObject("AUD_SedanEngine", typeof(AudioSource));
            carAudioGo.transform.SetParent(sedan.Root.transform, false);
            var carSrc = carAudioGo.GetComponent<AudioSource>(); carSrc.playOnAwake = false; carSrc.spatialBlend = 0.25f;
            BuildReflect.SetEnum(BuildReflect.AddComp(carAudioGo, "MUUKIA.AudioChannel"), "channel", 1);

            var musicGo = new GameObject("MUS_Clinic_Underscore", typeof(AudioSource));
            musicGo.transform.SetParent(dirGo.transform, false);
            var musSrc = musicGo.GetComponent<AudioSource>(); musSrc.playOnAwake = false;
            BuildReflect.SetEnum(BuildReflect.AddComp(musicGo, "MUUKIA.AudioChannel"), "channel", 0);

            var seq = dirGo.AddComponent<ClinicSequenceDirector>();
            seq.Configure(
                so.TextTableMaster as TextTableSO,
                extSo.ObjClinicAccompany as ObjectiveDefinitionSO,
                extSo.ObjClinicWaitEnter as ObjectiveDefinitionSO,
                extSo.ObjClinicCheckPhone as ObjectiveDefinitionSO,
                extSo.ObjClinicReturnCar as ObjectiveDefinitionSO,
                extSo.ObjClinicCar as ObjectiveDefinitionSO,
                extSo.PhoneMsgRamirez as PhoneMessageSO,
                actors.ArrivalCamera, mainCam, sedan.Root.transform, actors.ArrivalPathPoints,
                actors.StandingSpawnPoint, sedan.SeatCameraAnchor, sedan.CabinRoot, sedan.DashClusterRenderer,
                sedan.IgnitionKeyTransform, actors.FPPhoneRoot, actors.MamaFollower,
                bldg.DoorLeafLeft, bldg.DoorLeafRight, bldg.EntranceDoorLock, phoneUi,
                actors.AmbienceMain, actors.TrafficWind, sfxSrc, carSrc, musSrc,
                clinicAudio.GlassDoorOpen, clinicAudio.GlassDoorClose, clinicAudio.PhoneBuzzCloth,
                clinicAudio.KeyTurn, clinicAudio.EngineCrank, clinicAudio.EngineIdle,
                audio.CarDoorSlam, clinicAudio.PostMessagePad,
                fadeGo.GetComponent<CanvasGroup>(), banGo.GetComponent<CanvasGroup>(), banTmp,
                promptGo.GetComponent<CanvasGroup>(), promptTmp);

            var compatDir = dirGo.AddComponent<CH01ClinicDirector>();
            compatDir.Configure(
                so.TextTableMaster as TextTableSO,
                extSo.ObjClinicAccompany as ObjectiveDefinitionSO,
                extSo.ObjClinicCar as ObjectiveDefinitionSO,
                extSo.PhoneMsgRamirez as PhoneMessageSO,
                actors.MamaFollower.GetComponent<MotherNPC>(),
                phoneUi, fadeGo.GetComponent<CanvasGroup>(), banGo.GetComponent<CanvasGroup>(), banTmp,
                sfxSrc, clinicAudio.EngineIdle);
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
    }
}
#endif
