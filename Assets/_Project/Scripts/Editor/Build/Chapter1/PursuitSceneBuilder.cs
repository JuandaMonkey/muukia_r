#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Builder maestro regenerable de CH01_06_Pursuit (laberinto subterráneo con voces posicionales,
    /// muros cambiantes, encuentro final con el danzante y transición por puerta metálica a CH01_07_Crypts).
    /// </summary>
    public static class PursuitSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Chapter1/CH01_06_Pursuit/CH01_06_Pursuit.unity";

        [MenuItem("MUUKIA/Build/Construir CH01_06_Pursuit", priority = 25)]
        public static void BuildPursuitStandaloneMenu()
        {
            BuildPursuitStandaloneInternal(interactive: !Application.isBatchMode);
        }

        public static void BuildPursuitStandaloneBatch()
        {
            bool ok = BuildPursuitStandaloneInternal(interactive: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        private static bool BuildPursuitStandaloneInternal(bool interactive)
        {
            var audio = AudioFactory.BuildAllAudio();
            var tex = TextureFactory.BuildAllTextures();
            var mats = MaterialFactory.BuildAllMaterials(tex);
            var meshes = MeshFactory.BuildAllMeshes();
            var so = ScriptableObjectFactory.BuildAllScriptableObjects(audio);
            var chars = CharacterFactory.BuildAllCharacters(mats, meshes);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            BuildPursuitScene(mats, audio, chars, so, actions);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return Validator.Run(out _, showDialog: interactive);
        }

        public static void BuildPursuitScene(
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so,
            InputActionAsset actions)
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/Chapter1/CH01_06_Pursuit");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            PursuitVoiceCueSO data = PursuitDataAndAudioBuilder.BuildData(so.TextTableMaster as TextTableSO);
            PursuitMeshAndMaterialKit.PursuitMatSet pMats = PursuitMeshAndMaterialKit.BuildMaterials();

            var env = new GameObject("Pursuit_Subterranean_Root").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(env, new Vector3(-8.4f, 0.05f, 20.5f), mats.ConcreteBlock);

            PursuitLabyrinthBuilder.LabyrinthRefs lab = PursuitLabyrinthBuilder.BuildLabyrinth(env, pMats, data);
            ConfigureSubterraneanAtmosphere();

            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out Camera mainCam);
            var oldSp = GameObject.Find("SpawnPoint_Clinic");
            if (oldSp != null) Object.DestroyImmediate(oldSp);

            var spawn = new GameObject("SpawnPoint_Pursuit");
            spawn.transform.SetParent(env, false);
            spawn.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, 0f), Quaternion.identity);
            player.transform.SetPositionAndRotation(spawn.transform.position, spawn.transform.rotation);

            FootstepAudioController foot = player.GetComponent<FootstepAudioController>();
            if (foot != null && data.concreteStep != null) BuildReflect.SetObj(foot, "concreteStepClip", data.concreteStep);

            // Sin linterna en CH01_06_Pursuit: se usa visión nocturna IR de la videocámara estilo Outlast 2
            var nvCtrl = player.GetComponent<NightVisionCameraController>();
            if (nvCtrl != null)
            {
                BuildReflect.SetFloat(nvCtrl, "irBaseIntensity", 8.5f);
                var irSpot = player.GetComponentInChildren<Light>(true);
                if (irSpot != null && irSpot.name == "Camcorder_IR_Spot")
                {
                    irSpot.range = 28f;
                    irSpot.spotAngle = 72f;
                    irSpot.intensity = 8.5f;
                }
            }
            BuildUIAndDirector(audio, so, data, pMats, lab, player, null, null);

            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);

            if (!PursuitReachabilityAuditor.RunAudit(out string auditMsg))
            {
                Debug.LogError("[PursuitSceneBuilder] Falló auditoría de alcanzabilidad:\n" + auditMsg);
            }
            AssetDatabase.Refresh();
        }

        private static void ConfigureSubterraneanAtmosphere()
        {
            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Pursuit.asset", "Subterranean_Pursuit_NoSun",
                -90f, 0f,
                new Color(0.008f, 0.010f, 0.012f), new Color(0.006f, 0.008f, 0.010f), new Color(0.004f, 0.005f, 0.006f),
                new Color(0.006f, 0.008f, 0.010f), 0.055f,
                new Color(0.75f, 0.85f, 0.92f), 0f, 0f, false,
                0.38f, 12f, -24f, new Color(0.92f, 0.94f, 0.98f), 0.42f, 0.34f, 0.24f, 0.05f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.006f, 0.008f, 0.010f);
            RenderSettings.fogDensity = 0.055f;
            RenderSettings.ambientIntensity = 0.04f;

            // Apagar cualquier luz direccional residual en ambiente cerrado subterráneo
            Light[] allLights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
            for (int i = 0; i < allLights.Length; i++)
                if (allLights[i].type == LightType.Directional) allLights[i].intensity = 0f;
        }

        private static void BuildHandheldFlashlight(Camera cam, PursuitMeshAndMaterialKit.PursuitMatSet mats,
            PursuitVoiceCueSO data, out Transform pivot, out Light spot)
        {
            pivot = new GameObject("Pursuit_FlashlightPivot").transform;
            pivot.SetParent(cam.transform, false);
            pivot.localPosition = new Vector3(0.26f, -0.22f, 0.44f);
            pivot.localEulerAngles = new Vector3(-3f, -5f, 0f);

            // Cuerpo de linterna estilizado y puño/guante (sin colliders para no interferir con el jugador)
            PursuitMeshAndMaterialKit.SpawnBox(pivot, "Flashlight_Handle", "MESH_P_FlBody",
                new Vector3(0f, -0.02f, -0.04f), new Vector3(90f, 0f, 0f), new Vector3(0.052f, 0.16f, 0.052f), 0.012f, 1f, mats.FlashlightBody, false, false);
            PursuitMeshAndMaterialKit.SpawnBox(pivot, "Flashlight_Head", "MESH_P_FlHead",
                new Vector3(0f, 0.00f, 0.05f), new Vector3(90f, 0f, 0f), new Vector3(0.072f, 0.055f, 0.072f), 0.014f, 1f, mats.FlashlightBody, false, false);
            PursuitMeshAndMaterialKit.SpawnBox(pivot, "Flashlight_HandCuff", "MESH_P_FlHand",
                new Vector3(0.03f, -0.055f, -0.08f), new Vector3(72f, -10f, 8f), new Vector3(0.078f, 0.14f, 0.068f), 0.015f, 1f, mats.HandWrap, false, false);

            var lightGo = new GameObject("Flashlight_SpotLight");
            lightGo.transform.SetParent(pivot, false);
            lightGo.transform.localPosition = new Vector3(0f, 0.01f, 0.10f);
            lightGo.transform.localEulerAngles = new Vector3(1.5f, 1.5f, 0f);
            spot = lightGo.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = new Color(1.0f, 0.84f, 0.62f);
            spot.spotAngle = 56f;
            spot.innerSpotAngle = 28f;
            spot.range = data != null ? data.flashlightRange : 24f;
            spot.intensity = data != null ? data.flashlightIntensity : 8.2f;
            spot.shadows = LightShadows.Soft;
        }

        private static void BuildUIAndDirector(
            AudioFactory.AudioLibrary audio,
            ScriptableObjectFactory.SoLibrary so,
            PursuitVoiceCueSO data,
            PursuitMeshAndMaterialKit.PursuitMatSet pMats,
            PursuitLabyrinthBuilder.LabyrinthRefs lab,
            GameObject player,
            Transform flashPivot,
            Light flashSpot)
        {
            TextTableSO table = so.TextTableMaster as TextTableSO;
            CH01OutdoorSceneBuilder.BuildGameplayUI(table, data.objFollowDancer);
            var existingCanvas = Object.FindAnyObjectByType<Canvas>();
            Transform hudParent = existingCanvas != null ? existingCanvas.transform : UIBuilderUtil.CreateOverlayCanvas("Canvas_HUD", 20).transform;
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();
            Sprite frameSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Textures/UI/TEX_UI_RoundedFrame.png");
            CH01ClinicSceneBuilder.BuildPauseOverlay(hudParent, bodyFont, frameSprite, audio.UiSelect);

            // Asegurar VHSCameraEffect y DialogueManager si BuildGameplayUI omitiera alguno
            VHSCameraEffect vhs = Object.FindAnyObjectByType<VHSCameraEffect>();
            if (vhs == null)
            {
                var vhsGo = new GameObject("[Pursuit] VHSCameraEffect");
                vhs = vhsGo.AddComponent<VHSCameraEffect>();
            }

            if (Object.FindAnyObjectByType<DialogueManager>() == null)
                BuildSubtitlesUI(table);

            var dirGo = new GameObject("[CH01_06_Pursuit] SequenceDirector");
            var director = dirGo.AddComponent<PursuitSequenceDirector>();

            AudioSource Make2D(string n) { var g = new GameObject(n); g.transform.SetParent(dirGo.transform, false); var s = g.AddComponent<AudioSource>(); s.playOnAwake = false; s.spatialBlend = 0f; return s; }
            AudioSource ambSrc = Make2D("AMB_Pursuit_Subterranean");
            AudioSource buzzSrc = Make2D("AMB_Pursuit_FluorescentBuzz");
            AudioSource sfxSrc = Make2D("SFX_Pursuit_OneShots");

            director.BindSceneReferences(new PursuitSceneBindings
            {
                Data = data,
                PlayerTransform = player.transform,
                PlayerMovement = player.GetComponent<PlayerMovement>(),
                FlashlightSpot = flashSpot,
                FlashlightPivot = flashPivot,
                EntryDancerRoot = lab.EntryDancerRoot,
                FinalDancerRoot = lab.FinalDancerRoot,
                FinalDancerRedLight = lab.FinalDancerRedLight,
                ShiftWalls = lab.ShiftWalls,
                ShiftTargetOffsets = lab.ShiftTargetOffsets,
                CorridorFluorescents = lab.CorridorFluorescents,
                FluorescentEmissives = lab.FluorescentEmissives,
                FluorescentOnMaterial = pMats.FluorescentEmissive,
                FluorescentOffMaterial = pMats.CeilingSlab,
                ExitDoorPivot = lab.ExitDoorPivot,
                CryptThresholdAmberLight = lab.CryptThresholdAmberLight,
                SpatialSources = new[] { lab.VoiceSourceKike, lab.VoiceSourceCarlitos, lab.VoiceSourceAlexito, lab.VoiceSourceJuanda, lab.VoiceSourceSofiMain, lab.VoiceSourceSofiExit, lab.VoiceSourceDeadEndWarp, lab.DancerTenabarisSource },
                AmbienceSource = ambSrc,
                FluorescentBuzzSource = buzzSrc,
                SfxOneShotSource = sfxSrc,
                VhsEffect = vhs
            });

            BindTrigger(lab.TriggerFriendsVoice, PursuitZoneTriggerKind.FriendsVoices, director);
            BindTrigger(lab.TriggerPillarHall, PursuitZoneTriggerKind.PillarHall, director);
            BindTrigger(lab.TriggerSofiFirst, PursuitZoneTriggerKind.SofiFirst, director);
            BindTrigger(lab.TriggerDeadEndEast, PursuitZoneTriggerKind.DeadEndEast, director);
            BindTrigger(lab.TriggerVoicesMorph, PursuitZoneTriggerKind.VoicesMorph, director);
            BindTrigger(lab.TriggerFinalDancer, PursuitZoneTriggerKind.FinalDancer, director);
            BindTrigger(lab.TriggerNearExitDoor, PursuitZoneTriggerKind.NearExitDoor, director);

            if (lab.ExitDoorInteractTarget != null)
                lab.ExitDoorInteractTarget.AddComponent<PursuitExitDoorInteractable>().Configure(director, table);
        }

        private static void BindTrigger(GameObject go, PursuitZoneTriggerKind kind, PursuitSequenceDirector dir)
        {
            if (go != null) go.AddComponent<PursuitTriggerZone>().Configure(kind, dir);
        }

        private static void BuildSubtitlesUI(TextTableSO table)
        {
            Canvas canvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_Pursuit_Subtitles", 24);
            var panel = new GameObject("Panel_Subtitles", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panel.transform.SetParent(canvas.transform, false);
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.14f, 0.05f); rt.anchorMax = new Vector2(0.86f, 0.21f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(0.03f, 0.03f, 0.04f, 0.72f);

            TMP_FontAsset font = UIBuilderUtil.LoadBodyFont();
            TMP_Text spk = MakeSubTmp(panel.transform, "Txt_Speaker", font, 16f, new Vector2(0.04f, 0.62f), new Vector2(0.96f, 0.94f), new Color(0.88f, 0.78f, 0.56f));
            TMP_Text body = MakeSubTmp(panel.transform, "Txt_Line", font, 21f, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.64f), new Color(0.94f, 0.92f, 0.88f));

            var dm = panel.AddComponent<DialogueManager>();
            BuildReflect.SetObj(dm, "dialogueCanvasGroup", panel.GetComponent<CanvasGroup>());
            BuildReflect.SetObj(dm, "speakerTextTMP", spk);
            BuildReflect.SetObj(dm, "contentTextTMP", body);
        }

        private static TMP_Text MakeSubTmp(Transform p, string n, TMP_FontAsset font, float sz, Vector2 aMin, Vector2 aMax, Color col)
        {
            var go = new GameObject(n, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(p, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = aMin; r.anchorMax = aMax; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            TMP_Text t = go.GetComponent<TMP_Text>();
            t.font = font; t.fontSize = sz; t.color = col; t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false;
            return t;
        }
    }
}
#endif
