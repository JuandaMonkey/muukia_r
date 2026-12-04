#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using MUUKIA;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Validador integral de proyecto MUUKIA:
    /// comprueba assets globales, Renderer Features, escenas no vacías en Build Settings,
    /// jugador, mamá, auto, objetivos, diálogos canon, fuentes TMP, AudioMixer (6 canales),
    /// materiales rosas/nulos y presupuesto de luces con sombra.
    /// </summary>
    public static class Validator
    {
        public const string ReportPath = "build_report.txt";

        public static bool Run(out string reportText, bool showDialog = false)
        {
            var errors = new List<string>();
            var warnings = new List<string>();

            ValidateGlobalAssets(errors);
            ValidateRendererAndBuildSettings(errors);

            string previousScenePath = SceneManager.GetActiveScene().path;
            try
            {
                ValidateBootstrap(errors);
                ValidateMainMenu(errors, warnings);
                ValidatePrologueBlockout(errors);
                ValidateMontage01(errors, warnings);
                ValidateCH01Home(errors, warnings);
                ValidateCH01Clinic(errors, warnings);
                ValidateCH01Obregon(errors, warnings);
                ValidateCH01Pursuit(errors, warnings);
                ValidateCH01Crypts(errors, warnings);
                ScriptCompletenessValidator.Run(failOnPending: false, out _);
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousScenePath) && File.Exists(previousScenePath))
                {
                    EditorSceneManager.OpenScene(previousScenePath, OpenSceneMode.Single);
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine("=== MUUKIA BUILD & VALIDATOR REPORT ===");
            sb.AppendLine("Timestamp: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Unity: " + Application.unityVersion);
            sb.AppendLine();

            if (errors.Count == 0)
            {
                sb.AppendLine("STATUS: PASS (0 errores)");
                foreach (string w in warnings) sb.AppendLine("  WARN: " + w);
                reportText = sb.ToString();
                File.WriteAllText(ReportPath, reportText, new UTF8Encoding(false));
                Debug.Log(reportText);
                if (showDialog) EditorUtility.DisplayDialog("MUUKIA Validar — OK", reportText, "Aceptar");
                return true;
            }
            else
            {
                sb.AppendLine($"STATUS: FAIL ({errors.Count} errores)");
                foreach (string e in errors) sb.AppendLine("  ERROR: " + e);
                foreach (string w in warnings) sb.AppendLine("  WARN: " + w);
                reportText = sb.ToString();
                File.WriteAllText(ReportPath, reportText, new UTF8Encoding(false));
                Debug.LogError(reportText);
                if (showDialog) EditorUtility.DisplayDialog("MUUKIA Validar — ERRORES", reportText, "Revisar Consola");
                return false;
            }
        }

        private static void ValidateGlobalAssets(List<string> errors)
        {
            AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/_Project/Resources/MUUKIA_AudioMixer.mixer");
            if (mixer == null)
            {
                errors.Add("Falta Assets/_Project/Resources/MUUKIA_AudioMixer.mixer.");
            }
            else
            {
                string[] groups = { "Master", "Music", "SFX", "Ambience", "Voice", "UI" };
                for (int i = 0; i < groups.Length; i++)
                {
                    AudioMixerGroup[] m = mixer.FindMatchingGroups(groups[i]);
                    if (m == null || m.Length == 0)
                    {
                        errors.Add($"MUUKIA_AudioMixer no contiene el grupo '{groups[i]}'.");
                    }
                }
            }

            RequireAsset<ScriptableObject>("Assets/_Project/ScriptableObjects/Localization/SO_TextTable_Master.asset", "SO_TextTable_Master", errors);
            RequireAsset<ScriptableObject>("Assets/_Project/ScriptableObjects/Dialogues/SO_Dialogue_CH01_S1.asset", "SO_Dialogue_CH01_S1", errors);
            RequireAsset<Font>("Assets/Fonts/RobotoMono-Regular.ttf", "Tipografía máquina de escribir", errors);
            RequireAsset<Font>("Assets/ThirdParty/Fonts/CrimsonText/CrimsonText-Regular.ttf", "Tipografía CrimsonText OFL", errors);
        }

        private static void ValidateRendererAndBuildSettings(List<string> errors)
        {
            UniversalRendererData renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererSetup.PCRendererPath);
            if (renderer == null)
            {
                errors.Add("Falta PC_Renderer.asset.");
            }
            else
            {
                bool hasDecal = false;
                bool hasNV = false;
                foreach (var f in renderer.rendererFeatures)
                {
                    if (f is DecalRendererFeature) hasDecal = true;
                    if (f is NightVisionRendererFeature nv && nv.NightVisionMaterial != null && nv.NightVisionShader != null) hasNV = true;
                }
                if (!hasDecal) errors.Add("PC_Renderer sin DecalRendererFeature (DBuffer).");
                if (!hasNV) errors.Add("PC_Renderer sin NightVisionRendererFeature con material y shader asignados.");
            }

            string[] expected =
            {
                "Assets/_Project/Scenes/Bootstrap/Bootstrap.unity",
                "Assets/_Project/Scenes/MainMenu/MainMenu.unity",
                PrologueScene1BlockoutBuilder.ScenePath,
                PrologueScene2BlockoutBuilder.ScenePath,
                PrologueScene3BlockoutBuilder.ScenePath,
                MontageSceneBuilder.ScenePath,
                CH01CasaSceneBuilder.ScenePath,
                CH01ClinicSceneBuilder.ScenePath,
                CH01OutdoorSceneBuilder.RoadPath,
                CH01OutdoorSceneBuilder.ObregonPath
            };
            bool montageOn = FlowConfigSO.IsMontageEnabledActive();
            bool roadOn = FlowConfigSO.IsRoadEnabledActive();
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            if (scenes == null || scenes.Length < expected.Length)
            {
                errors.Add("EditorBuildSettings debe incluir Bootstrap..CH01_04_Obregon.");
            }
            else
            {
                for (int i = 0; i < expected.Length; i++)
                {
                    bool mustEnable = !((expected[i] == MontageSceneBuilder.ScenePath && !montageOn)
                                     || (expected[i] == CH01OutdoorSceneBuilder.RoadPath && !roadOn));
                    if (scenes[i].path != expected[i] || (mustEnable && !scenes[i].enabled))
                        errors.Add($"BuildSettings[{i}] esperaba '{expected[i]}' {(mustEnable ? "activa" : "registrada")}.");
                }
            }
        }

        private static void ValidateBootstrap(List<string> errors)
        {
            const string p = "Assets/_Project/Scenes/Bootstrap/Bootstrap.unity";
            if (!OpenScene(p, "Bootstrap", errors)) return;
            CheckMissingScriptsAndPinkMaterials("Bootstrap", errors);
            RequireComp("Bootstrap", "MUUKIA.BootstrapSceneController", errors);
            RequireComp("Bootstrap", "MUUKIA.SceneTransitionManager", errors);
            RequireComp("Bootstrap", "MUUKIA.AudioSettingsService", errors);
        }

        private static void ValidateMainMenu(List<string> errors, List<string> warnings)
        {
            const string p = "Assets/_Project/Scenes/MainMenu/MainMenu.unity";
            if (!OpenScene(p, "MainMenu", errors)) return;
            CheckMissingScriptsAndPinkMaterials("MainMenu", errors);
            RequireComp("MainMenu", "MUUKIA.MainMenuController", errors);
            RequireComp("MainMenu", "MUUKIA.OptionsMenuController", errors);
            RequireComp("MainMenu", "MUUKIA.MainMenuCinematicCamera", errors);
            if (UnityEngine.Object.FindAnyObjectByType<InputSystemUIInputModule>(FindObjectsInactive.Include) == null)
                errors.Add("MainMenu sin InputSystemUIInputModule.");
            CheckFontsAndAudio("MainMenu", errors, warnings);
        }

        private static void ValidatePrologueBlockout(List<string> errors)
        {
            string[] paths =
            {
                PrologueScene1BlockoutBuilder.ScenePath,
                PrologueScene2BlockoutBuilder.ScenePath,
                PrologueScene3BlockoutBuilder.ScenePath
            };
            string[] labels = { "PR01_Casa", "PR02_Autobus", "PR03_Restos" };
            for (int i = 0; i < paths.Length; i++)
            {
                if (!OpenScene(paths[i], labels[i], errors)) continue;
                CheckMissingScriptsAndPinkMaterials(labels[i], errors);
            }
        }

        private static void ValidateMontage01(List<string> errors, List<string> warnings)
        {
            string p = MontageSceneBuilder.ScenePath;
            if (!OpenScene(p, "MONTAGE_01", errors)) return;
            CheckMissingScriptsAndPinkMaterials("MONTAGE_01", errors);
            RequireComp("MONTAGE_01", "MUUKIA.MontageDirector", errors);
            CheckFontsAndAudio("MONTAGE_01", errors, warnings);
        }

        private static void ValidateCH01Home(List<string> errors, List<string> warnings)
        {
            string p = CH01CasaSceneBuilder.ScenePath;
            if (!OpenScene(p, "CH01_01_Home", errors)) return;
            CheckMissingScriptsAndPinkMaterials("CH01_01_Home", errors);

            Component player = RequireComp("CH01_Casa", "PlayerMovement", errors);
            if (player != null)
            {
                CharacterController cc = player.GetComponent<CharacterController>();
                if (cc == null || Mathf.Abs(cc.height - 1.80f) > 0.03f || Mathf.Abs(cc.radius - 0.30f) > 0.03f)
                    errors.Add("CH01_Casa: CharacterController no cumple 1.80 m / r=0.30 m.");
            }
            RequireComp("CH01_Casa", "MUUKIA.VideoCameraRig", errors);
            RequireComp("CH01_Casa", "MUUKIA.NightVisionCameraController", errors);
            RequireComp("CH01_Casa", "MUUKIA.FootstepAudioController", errors);
            RequireComp("CH01_Casa", "PlayerHUD", errors);
            RequireComp("CH01_Casa", "MUUKIA.ObjectiveHUD", errors);
            RequireComp("CH01_Casa", "MUUKIA.DialogueManager", errors);
            RequireComp("CH01_Casa", "MUUKIA.PauseMenuController", errors);
            RequireComp("CH01_Casa", "MUUKIA.CH01CasaDirector", errors);
            RequireComp("CH01_Casa", "MUUKIA.ProgressUneaseMonitor", errors);
            RequireComp("CH01_Casa", "MUUKIA.UneaseManager", errors);

            Component mom = RequireComp("CH01_Casa", "MUUKIA.MotherNPC", errors);
            if (mom != null)
            {
                Animator anim = mom.GetComponentInChildren<Animator>();
                if (anim == null || anim.avatar == null || !anim.avatar.isHuman)
                    errors.Add("CH01_Casa: Mamá sin Avatar Humanoid válido.");
                if (BuildReflect.GetObj(mom, "houseDialogueSequence") == null)
                    errors.Add("CH01_Casa: MotherNPC sin DialogueSequenceSO asignado.");
            }

            if (BuildReflect.CountInScene("MUUKIA.PackableItemInteractable") < 5)
                errors.Add("CH01_Casa: deben existir los 5 objetos de equipaje interactuables.");
            if (BuildReflect.CountInScene("MUUKIA.MedicineTableInteractable") < 1)
                errors.Add("CH01_Casa: falta mesa de medicamentos interactuable.");
            if (BuildReflect.CountInScene("MUUKIA.CarExitInteractable") < 1)
                errors.Add("CH01_Casa: falta CarExitInteractable en el sedán.");
            if (BuildReflect.CountInScene("MUUKIA.InteractiveDoor") < 4)
                errors.Add("CH01_Casa: faltan puertas interactivas.");
            if (BuildReflect.CountInScene("MUUKIA.RoomVisitTrigger") < 8)
                errors.Add("CH01_Casa: faltan RoomVisitTrigger (mínimo 8 zonas).");

            Light[] lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude);
            int shadowCount = 0;
            for (int i = 0; i < lights.Length; i++)
                if (lights[i].enabled && lights[i].shadows != LightShadows.None) shadowCount++;
            if (shadowCount > 4)
                errors.Add($"CH01_Casa excede máximo de luces con sombra activas ({shadowCount} > 4).");

            CheckFontsAndAudio("CH01_01_Home", errors, warnings);
        }

        private static void ValidateCH01Clinic(List<string> errors, List<string> warnings)
        {
            string p = CH01ClinicSceneBuilder.ScenePath;
            if (!OpenScene(p, "CH01_02_Clinic", errors)) return;
            CheckMissingScriptsAndPinkMaterials("CH01_02_Clinic", errors);
            RequireComp("CH01_02_Clinic", "PlayerMovement", errors);
            RequireComp("CH01_02_Clinic", "MUUKIA.CH01ClinicDirector", errors);
            RequireComp("CH01_02_Clinic", "MUUKIA.PhoneMessageUI", errors);
            RequireComp("CH01_02_Clinic", "MUUKIA.CamcorderController", errors);
            RequireComp("CH01_02_Clinic", "MUUKIA.BatterySystem", errors);
            RequireComp("CH01_02_Clinic", "MUUKIA.ClinicCarInteractable", errors);
            CheckFontsAndAudio("CH01_02_Clinic", errors, warnings);
        }

        private static void ValidateCH01Obregon(List<string> errors, List<string> warnings)
        {
            string p = CH01OutdoorSceneBuilder.ObregonPath;
            if (!OpenScene(p, "CH01_04_Obregon", errors)) return;
            CheckMissingScriptsAndPinkMaterials("CH01_04_Obregon", errors);
            RequireComp("CH01_04_Obregon", "PlayerMovement", errors);
            RequireComp("CH01_04_Obregon", "MUUKIA.CamcorderController", errors);
            RequireComp("CH01_04_Obregon", "MUUKIA.EvidenceRecorder", errors);
            RequireComp("CH01_04_Obregon", "MUUKIA.EvidenceTarget", errors);
            RequireComp("CH01_04_Obregon", "MUUKIA.NeighborNPC", errors);
            CheckFontsAndAudio("CH01_04_Obregon", errors, warnings);
        }

        private static void ValidateCH01Pursuit(List<string> errors, List<string> warnings)
        {
            string p = PursuitSceneBuilder.ScenePath;
            if (!OpenScene(p, "CH01_06_Pursuit", errors)) return;
            CheckMissingScriptsAndPinkMaterials("CH01_06_Pursuit", errors);
            RequireComp("CH01_06_Pursuit", "PlayerMovement", errors);
            RequireComp("CH01_06_Pursuit", "MUUKIA.PursuitSequenceDirector", errors);
            RequireComp("CH01_06_Pursuit", "MUUKIA.PursuitExitDoorInteractable", errors);
            CheckFontsAndAudio("CH01_06_Pursuit", errors, warnings);
        }

        private static void ValidateCH01Crypts(List<string> errors, List<string> warnings)
        {
            string p = CryptsSceneBuilder.ScenePath;
            if (!OpenScene(p, "CH01_07_Crypts", errors)) return;
            CheckMissingScriptsAndPinkMaterials("CH01_07_Crypts", errors);
            RequireComp("CH01_07_Crypts", "PlayerMovement", errors);
            RequireComp("CH01_07_Crypts", "MUUKIA.CryptsExplorer", errors);
            RequireComp("CH01_07_Crypts", "MUUKIA.CryptsSequenceDirector", errors);
            RequireComp("CH01_07_Crypts", "MUUKIA.CryptsMaderosEvidenceInteractable", errors);
            CheckFontsAndAudio("CH01_07_Crypts", errors, warnings);
        }

        private static bool OpenScene(string path, string label, List<string> errors)
        {
            if (!File.Exists(path)) { errors.Add($"No existe escena '{label}' en '{path}'."); return false; }
            Scene s = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            if (!s.IsValid() || s.rootCount == 0) { errors.Add($"Escena '{label}' vacía (rootCount == 0)."); return false; }
            return true;
        }

        private static void CheckMissingScriptsAndPinkMaterials(string label, List<string> errors)
        {
            GameObject[] gos = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
            int missing = 0;
            for (int i = 0; i < gos.Length; i++) missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(gos[i]);
            if (missing > 0) errors.Add($"{label}: {missing} componente(s) Missing Script.");

            Renderer[] rends = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
            for (int i = 0; i < rends.Length; i++)
            {
                Material[] mats = rends[i].sharedMaterials;
                for (int m = 0; m < mats.Length; m++)
                {
                    if (mats[m] == null || mats[m].shader == null || mats[m].shader.name == "Hidden/InternalErrorShader")
                    {
                        errors.Add($"{label}: material nulo o rosa en '{rends[i].name}'.");
                        break;
                    }
                }
            }
        }

        private static Component RequireComp(string label, string typeName, List<string> errors)
        {
            Component c = BuildReflect.FindAnyInScene(typeName);
            if (c == null) errors.Add($"{label}: falta componente '{typeName}'.");
            return c;
        }

        private static void CheckFontsAndAudio(string label, List<string> errors, List<string> warnings)
        {
            TMP_Text[] tmps = UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include);
            for (int i = 0; i < tmps.Length; i++)
                if (tmps[i].font == null) errors.Add($"{label}: TMP_Text '{tmps[i].name}' sin fuente.");

            AudioSource[] srcs = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
            if (srcs.Length == 0) { errors.Add($"{label}: sin AudioSource."); return; }
            for (int i = 0; i < srcs.Length; i++)
            {
                if (srcs[i].outputAudioMixerGroup == null)
                    errors.Add($"{label}: AudioSource '{srcs[i].name}' sin AudioMixerGroup.");
                if (srcs[i].playOnAwake && srcs[i].clip == null)
                    warnings.Add($"{label}: '{srcs[i].name}' tiene playOnAwake sin clip.");
            }
        }

        private static void RequireAsset<T>(string path, string label, List<string> errors) where T : UnityEngine.Object
        {
            if (AssetDatabase.LoadAssetAtPath<T>(path) == null)
                errors.Add($"Falta asset ({label}) en '{path}'.");
        }
    }
}
#endif
