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
    /// Builder maestro regenerable de CH01_07_Crypts (criptas antiguas, documentos de Miguel Maderos,
    /// pasillo con marcas extrañas, tenábaris lejanos y pozo con escalera descendente hacia CH01_End).
    /// </summary>
    public static class CryptsSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Chapter1/CH01_07_Crypts/CH01_07_Crypts.unity";

        [MenuItem("MUUKIA/Build/Construir CH01_07_Crypts", priority = 27)]
        public static void BuildCryptsStandaloneMenu()
        {
            BuildCryptsStandaloneInternal(interactive: !Application.isBatchMode);
        }

        public static void BuildCryptsStandaloneBatch()
        {
            bool ok = BuildCryptsStandaloneInternal(interactive: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        private static bool BuildCryptsStandaloneInternal(bool interactive)
        {
            var audio = AudioFactory.BuildAllAudio();
            var tex = TextureFactory.BuildAllTextures();
            var mats = MaterialFactory.BuildAllMaterials(tex);
            var meshes = MeshFactory.BuildAllMeshes();
            var so = ScriptableObjectFactory.BuildAllScriptableObjects(audio);
            var chars = CharacterFactory.BuildAllCharacters(mats, meshes);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
            var s4 = Chapter1S4SoFactory.BuildAll(so.TextTableMaster as TextTableSO);
            BuildCryptsScene(mats, audio, chars, so, actions, s4);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return Validator.Run(out _, showDialog: interactive);
        }

        public static void BuildCryptsScene(
            MaterialFactory.MaterialLibrary mats,
            AudioFactory.AudioLibrary audio,
            CharacterFactory.CharacterLibrary chars,
            ScriptableObjectFactory.SoLibrary so,
            InputActionAsset actions,
            Chapter1S4SoFactory.SoSet s4Data)
        {
            BuildReflect.EnsureDir("Assets/_Project/Scenes/Chapter1/CH01_07_Crypts");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            UIBuilderUtil.EnsureInputSystemEventSystem(actions);

            CryptsNarrativeDataSO data = CryptsDataAndAudioBuilder.BuildData(so.TextTableMaster as TextTableSO);
            CryptsMeshAndMaterialKit.CryptsMatSet cMats = CryptsMeshAndMaterialKit.BuildMaterials();

            var env = new GameObject("Crypts_Ancient_Root").transform;
            SceneMigrationUtil.CreateMetricReferenceGauges(env, new Vector3(-4.9f, 0.05f, 26.0f), mats.ConcreteBlock);

            CryptsEnvironmentBuilder.CryptsRefs envRefs = CryptsEnvironmentBuilder.BuildEnvironment(env, cMats, data, so, mats);
            ConfigureCryptsAtmosphere();

            GameObject player = CH01ClinicSceneBuilder.BuildPlayerForScene(audio, chars, so, actions, out Camera mainCam);
            var oldSp = GameObject.Find("SpawnPoint_Clinic");
            if (oldSp != null) Object.DestroyImmediate(oldSp);

            var spawn = new GameObject("SpawnPoint_Crypts");
            spawn.transform.SetParent(env, false);
            spawn.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, -2.0f), Quaternion.identity);
            player.transform.SetPositionAndRotation(spawn.transform.position, spawn.transform.rotation);

            FootstepAudioController foot = player.GetComponent<FootstepAudioController>();
            if (foot != null && data.concreteStep != null) BuildReflect.SetObj(foot, "concreteStepClip", data.concreteStep);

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

            BuildUIAndDirectors(audio, so, s4Data, data, envRefs, player, mainCam);
            BuildReflect.AssignSceneAudioMixerGroups();
            EditorSceneManager.SaveScene(scene, ScenePath);

            if (!CryptsReachabilityAuditor.RunAudit(out string auditMsg))
            {
                Debug.LogError("[CryptsSceneBuilder] Falló auditoría de alcanzabilidad:\n" + auditMsg);
            }
            AssetDatabase.Refresh();
        }

        private static void ConfigureCryptsAtmosphere()
        {
            CH01V2EnvHelper.ApplyMoodAtmosphere(
                LightingSetup.VolumeDir + "/VP_CH01_Crypts.asset", "Sun_Crypts_Off",
                -90f, 0f,
                new Color(0.018f, 0.016f, 0.014f), new Color(0.012f, 0.011f, 0.010f), new Color(0.006f, 0.006f, 0.005f),
                new Color(0.032f, 0.040f, 0.038f), 0.052f,
                Color.black, 0f, 0f, false,
                0.52f, 20f, -26f, new Color(0.96f, 0.90f, 0.82f), 0.62f, 0.38f, 0.28f, 0.05f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.032f, 0.040f, 0.038f);
            RenderSettings.fogDensity = 0.052f;
            RenderSettings.ambientIntensity = 0.05f;

            Light[] allLights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
            for (int i = 0; i < allLights.Length; i++)
                if (allLights[i].type == LightType.Directional) allLights[i].intensity = 0f;
        }

        private static void BuildUIAndDirectors(
            AudioFactory.AudioLibrary audio,
            ScriptableObjectFactory.SoLibrary so,
            Chapter1S4SoFactory.SoSet s4Data,
            CryptsNarrativeDataSO data,
            CryptsEnvironmentBuilder.CryptsRefs envRefs,
            GameObject player,
            Camera mainCam)
        {
            TextTableSO table = so.TextTableMaster as TextTableSO;
            CH01OutdoorSceneBuilder.BuildGameplayUI(table, data.objExploreCrypts);
            var existingCanvas = Object.FindAnyObjectByType<Canvas>();
            Transform hudParent = existingCanvas != null ? existingCanvas.transform : UIBuilderUtil.CreateOverlayCanvas("Canvas_HUD", 20).transform;
            TMP_FontAsset bodyFont = UIBuilderUtil.LoadBodyFont();
            Sprite frameSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Textures/UI/TEX_UI_RoundedFrame.png");
            CH01ClinicSceneBuilder.BuildPauseOverlay(hudParent, bodyFont, frameSprite, audio.UiSelect);

            // Overlay opaco de corte a negro al final de CH01_07 (sobre cualquier UI/visor)
            Canvas blackCanvas = UIBuilderUtil.CreateOverlayCanvas("Canvas_Crypts_CutToBlack", 80);
            var blackPanel = new GameObject("Panel_CutToBlack", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            blackPanel.transform.SetParent(blackCanvas.transform, false);
            RectTransform rt = blackPanel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = blackPanel.GetComponent<Image>(); img.color = Color.black; img.raycastTarget = false;
            var blackGroup = blackPanel.GetComponent<CanvasGroup>(); blackGroup.alpha = 0f;

            VHSCameraEffect vhs = Object.FindAnyObjectByType<VHSCameraEffect>();
            if (vhs == null)
            {
                var vhsGo = new GameObject("[Crypts] VHSCameraEffect");
                vhs = vhsGo.AddComponent<VHSCameraEffect>();
            }

            // Conservar CryptsExplorer para gestión de luz/batería compatible con auditoría previa
            var explorerGo = new GameObject("[CH01_07_Crypts] Explorer");
            var explorer = explorerGo.AddComponent<CryptsExplorer>();
            explorer.Configure(s4Data != null ? s4Data.CryptsLighting : null, envRefs.GuideLights);

            var dirGo = new GameObject("[CH01_07_Crypts] SequenceDirector");
            var director = dirGo.AddComponent<CryptsSequenceDirector>();

            AudioSource Make2D(string n) { var g = new GameObject(n); g.transform.SetParent(dirGo.transform, false); var s = g.AddComponent<AudioSource>(); s.playOnAwake = false; s.spatialBlend = 0f; return s; }
            AudioSource ambSrc = Make2D("AMB_Crypts_Deep");
            AudioSource sfxSrc = Make2D("SFX_Crypts_OneShots");

            director.BindSceneReferences(new CryptsSceneBindings
            {
                Data = data,
                PlayerTransform = player.transform,
                PlayerMovement = player.GetComponent<PlayerMovement>(),
                PlayerLook = player.GetComponent<PlayerLook>(),
                CharacterController = player.GetComponent<CharacterController>(),
                PlayerCamera = mainCam,
                CameraRig = player.GetComponentInChildren<VideoCameraRig>(),
                VhsEffect = vhs,
                PitLookTarget = envRefs.PitLookTarget,
                TorchLights = envRefs.TorchLights,
                SourceDistantTenabaris = envRefs.SourceDistantTenabaris,
                SourcePitSofi = envRefs.SourcePitSofi,
                AmbienceSource = ambSrc,
                SfxSource = sfxSrc,
                CutToBlackGroup = blackGroup
            });

            if (envRefs.MaderosEvidenceDesk != null)
                envRefs.MaderosEvidenceDesk.AddComponent<CryptsMaderosEvidenceInteractable>().Configure(director, table);
            if (envRefs.TriggerDistantTenabaris != null)
                envRefs.TriggerDistantTenabaris.AddComponent<CryptsTriggerZone>().Configure(CryptsTriggerKind.DistantTenabaris, director);
            if (envRefs.TriggerPitEdgeEncounter != null)
                envRefs.TriggerPitEdgeEncounter.AddComponent<CryptsTriggerZone>().Configure(CryptsTriggerKind.PitEdgeEncounter, director);
        }
    }
}
#endif
