#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MUUKIA
{
    /// <summary>
    /// Puntos de entrada batchmode unificados de MUUKIA.
    /// </summary>
    public static class Build
    {
        public static void BuildAllBatch()
        {
            bool ok = MUUKIA.BuildTools.BuildAll.BuildGameInternal(showDialog: false);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(ok ? 0 : 1);
            }
        }

        public static void BuildPlayableGameBatch()
        {
            bool ok = MUUKIA.BuildTools.BuildAll.BuildGameInternal(showDialog: false);
            if (!ok)
            {
                Debug.LogError("[MUUKIA Build] Abortando BuildPlayer porque la construcción o validación de escenas falló.");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }
            if (!MUUKIA.BuildTools.ScriptCompletenessValidator.Run(failOnPending: true, out _))
            {
                Debug.LogError("[MUUKIA Build] Abortando BuildPlayer por textos pendientes de guion ([PENDIENTE DE GUION]).");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }

            string outDir = "Build/MUUKIA_Playable";
            MUUKIA.BuildTools.BuildReflect.EnsureDir(outDir);
            string exePath = Path.Combine(outDir, "muukia.exe").Replace('\\', '/');

            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            var activeScenes = new List<string>();
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].enabled && !string.IsNullOrEmpty(scenes[i].path))
                {
                    activeScenes.Add(scenes[i].path);
                }
            }

            var options = new BuildPlayerOptions
            {
                scenes = activeScenes.ToArray(),
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log($"[MUUKIA Build] BuildPlayer result={summary.result}, errors={summary.totalErrors}, warnings={summary.totalWarnings}, size={summary.totalSize}, path={summary.outputPath}");

            bool playerOk = summary.result == BuildResult.Succeeded;
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(playerOk ? 0 : 1);
            }
        }
    }
}

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Menú unificado único: MUUKIA → Build → Construir Juego.
    /// Construye todas las escenas (Bootstrap -> MainMenu -> Prólogo PR01..PR03 -> CH01_Casa),
    /// configura BuildSettings y ejecuta ambas auditorías/validaciones.
    /// </summary>
    public static class BuildAll
    {
        private readonly struct SharedAssets
        {
            public readonly AudioFactory.AudioLibrary Audio;
            public readonly TextureFactory.TextureLibrary Textures;
            public readonly MaterialFactory.MaterialLibrary Materials;
            public readonly MeshFactory.MeshLibrary Meshes;
            public readonly ScriptableObjectFactory.SoLibrary So;
            public readonly CharacterFactory.CharacterLibrary Chars;
            public readonly PrefabFactory_House.HousePrefabLibrary House;
            public readonly PrefabFactory_Props.PropsPrefabLibrary Props;

            public SharedAssets(
                AudioFactory.AudioLibrary audio,
                TextureFactory.TextureLibrary textures,
                MaterialFactory.MaterialLibrary materials,
                MeshFactory.MeshLibrary meshes,
                ScriptableObjectFactory.SoLibrary so,
                CharacterFactory.CharacterLibrary chars,
                PrefabFactory_House.HousePrefabLibrary house,
                PrefabFactory_Props.PropsPrefabLibrary props)
            {
                Audio = audio; Textures = textures; Materials = materials; Meshes = meshes;
                So = so; Chars = chars; House = house; Props = props;
            }
        }

        [MenuItem("MUUKIA/Build/Construir Juego", priority = 10)]
        public static void BuildAllFromMenu()
        {
            BuildGameInternal(showDialog: !Application.isBatchMode);
        }

        public static bool BuildGameInternal(bool showDialog)
        {
            try
            {
                SceneMigrationUtil.EnsureCanonicalSceneLocations();
                SharedAssets assets = PrepareSharedAssets();
                var extSo = Chapter1SoFactory.BuildAll(assets.Audio, assets.So.TextTableMaster);
                var s3So = Chapter1S3SoFactory.BuildAll(assets.So.TextTableMaster as TextTableSO);
                BootstrapSceneBuilder.BuildBootstrapScene(assets.So);
                MainMenuSceneBuilder.BuildMainMenuScene(assets.Textures, assets.Materials, assets.Audio, assets.House, assets.Props, assets.So);
                PrologueArtStyleBuilder.SyncMainMenuVolumeOnProfile();
                PrologueBlockoutAuditor.BuildAllPrologueBlockoutScenes();
                MontageSceneBuilder.BuildMontageScene(assets.Textures, assets.Materials, assets.Audio, assets.House, assets.Props, assets.Chars, assets.So);
                CH01CasaSceneBuilder.BuildCH01CasaScene(assets.Textures, assets.Materials, assets.Audio, assets.House, assets.Props, assets.Chars, assets.So);
                CH01ClinicSceneBuilder.BuildClinicScene(assets.Textures, assets.Materials, assets.Audio, assets.House, assets.Props, assets.Chars, assets.So, extSo);
                InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/_Project/Settings/Input/InputSystem_Actions.inputactions");
                CH01OutdoorSceneBuilder.BuildRoad(assets.Materials, assets.Audio, assets.Chars, assets.So, actions, s3So);
                CH01OutdoorSceneBuilder.BuildObregon(assets.Materials, assets.Audio, assets.Chars, assets.Props, assets.So, actions, s3So);
                var s4So = Chapter1S4SoFactory.BuildAll(assets.So.TextTableMaster as TextTableSO);
                CH01S4SceneBuilder.BuildCrash(assets.Materials, assets.Chars, assets.Audio, assets.So, actions, s4So);
                CH01S4SceneBuilder.BuildPursuit(assets.Materials, assets.Audio, assets.Chars, assets.So, actions, s4So);
                CH01S4SceneBuilder.BuildCrypts(assets.Materials, assets.Audio, assets.Chars, assets.So, actions, s4So);
                CH01S4SceneBuilder.BuildEnd(assets.Materials, assets.Audio, assets.Chars, assets.So, actions, s4So);
                ConfigureBuildSettings();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                bool prologueOk = PrologueBlockoutAuditor.RunAudit(showDialog: false);
                EditorSceneManager.OpenScene(MainMenuSceneBuilder.ScenePath, OpenSceneMode.Single);
                bool validOk = Validator.Run(out _, showDialog: showDialog);
                return prologueOk && validOk;
            }
            catch (Exception ex)
            {
                Debug.LogError("[MUUKIA Build] Error en Construir Juego: " + ex);
                if (Application.isBatchMode) EditorApplication.Exit(1);
                throw;
            }
        }

        private static SharedAssets PrepareSharedAssets()
        {
            EnsureTmpEssentialResources();
            UIBuilderUtil.LoadTitleFont();
            UIBuilderUtil.LoadBodyFont();
            RendererSetup.Configure();

            var audio = AudioFactory.BuildAllAudio();
            var tex = TextureFactory.BuildAllTextures();
            var mats = MaterialFactory.BuildAllMaterials(tex);
            var meshes = MeshFactory.BuildAllMeshes();
            var so = ScriptableObjectFactory.BuildAllScriptableObjects(audio);
            var chars = CharacterFactory.BuildAllCharacters(mats, meshes);
            var house = PrefabFactory_House.BuildAllHousePrefabs(meshes, mats, audio);
            var props = PrefabFactory_Props.BuildAllPropsPrefabs(meshes, mats, audio);
            PrologueArtStyleBuilder.BuildSharedStyleAssets(tex, mats, meshes, props);

            return new SharedAssets(audio, tex, mats, meshes, so, chars, house, props);
        }

        public static void ConfigureBuildSettings()
        {
            bool roadOn = FlowConfigSO.IsRoadEnabledActive();
            bool montageOn = FlowConfigSO.IsMontageEnabledActive();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/_Project/Scenes/Bootstrap/Bootstrap.unity", true),
                new EditorBuildSettingsScene("Assets/_Project/Scenes/MainMenu/MainMenu.unity", true),
                new EditorBuildSettingsScene(PrologueScene1BlockoutBuilder.ScenePath, true),
                new EditorBuildSettingsScene(PrologueScene2BlockoutBuilder.ScenePath, true),
                new EditorBuildSettingsScene(PrologueScene3BlockoutBuilder.ScenePath, true),
                new EditorBuildSettingsScene(MontageSceneBuilder.ScenePath, montageOn),
                new EditorBuildSettingsScene(CH01CasaSceneBuilder.ScenePath, true),
                new EditorBuildSettingsScene(CH01ClinicSceneBuilder.ScenePath, true),
                new EditorBuildSettingsScene(CH01OutdoorSceneBuilder.RoadPath, roadOn),
                new EditorBuildSettingsScene(CH01OutdoorSceneBuilder.ObregonPath, true),
                new EditorBuildSettingsScene(CH01S4SceneBuilder.CrashPath, true),
                new EditorBuildSettingsScene(CH01S4SceneBuilder.PursuitPath, true),
                new EditorBuildSettingsScene(CH01S4SceneBuilder.CryptsPath, true),
                new EditorBuildSettingsScene(CH01S4SceneBuilder.EndPath, true)
            };
        }

        private static void EnsureTmpEssentialResources()
        {
            if (File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset"))
            {
                AssetDatabase.ImportAsset("Assets/TextMesh Pro/Resources/TMP Settings.asset", ImportAssetOptions.ForceSynchronousImport);
                return;
            }

            string[] candidates =
            {
                "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
                "Library/PackageCache/com.unity.ugui@0727b404f3a0/Package Resources/TMP Essential Resources.unitypackage"
            };
            for (int i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(candidates[i]))
                {
#pragma warning disable CS0618
                    AssetDatabase.ImportPackage(candidates[i], false);
#pragma warning restore CS0618
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    return;
                }
            }
        }
    }
}
#endif
