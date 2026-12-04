using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Datos persistentes de un punto de control del Capítulo 1.
    /// Incluye escena, punto de reaparición, banderas narrativas, objetivos y pistas descubiertas.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public int version = SaveSystem.CurrentVersion;
        public string sceneName;
        public string spawnPointId;
        public string sectionTitle;
        public string savedAtUtc;
        public NarrativeFlagSnapshot narrativeFlags;
        public string activePrimaryObjectiveId;
        public string[] activeObjectiveIds;
        public string[] completedObjectiveIds;
        public string[] discoveredClueIds;
        public string[] recordedEvidenceIds;
        public string[] diaryEntryIds;
        public float batteryLevel = 0.85f;
        public int reserveBatteries = 1;
    }

    /// <summary>
    /// Guardado por puntos de control en un archivo JSON dentro de Application.persistentDataPath.
    /// </summary>
    public static class SaveSystem
    {
        public const int CurrentVersion = 3;
        private const string FileName = "muukia_checkpoint.json";

        public static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        /// <summary>Escenas que actúan como punto de control, en orden narrativo (Road condicionada a FlowConfig.RoadEnabled).</summary>
        public static readonly string[] CheckpointScenes =
        {
            SceneTransitionManager.SCENE_PR01_CASA,
            SceneTransitionManager.SCENE_PR02_AUTOBUS,
            SceneTransitionManager.SCENE_PR03_RESTOS,
            SceneTransitionManager.SCENE_MONTAGE_01,
            SceneTransitionManager.SCENE_CH01_HOME,
            SceneTransitionManager.SCENE_CH01_CLINIC,
            SceneTransitionManager.SCENE_CH01_OBREGON,
            SceneTransitionManager.SCENE_CH01_CRASH,
            SceneTransitionManager.SCENE_CH01_PURSUIT,
            SceneTransitionManager.SCENE_CH01_CRYPTS
        };

        public static bool IsCheckpointScene(string sceneName)
        {
            if (sceneName == SceneTransitionManager.SCENE_CH01_ROAD)
                return FlowConfigSO.IsRoadEnabledActive();
            return Array.IndexOf(CheckpointScenes, sceneName) >= 0;
        }

        public static string NormalizeLegacySceneName(string sceneName)
        {
            switch (sceneName)
            {
                case "CH01_Casa": return SceneTransitionManager.SCENE_CH01_HOME;
                case "CH01_Clinica": return SceneTransitionManager.SCENE_CH01_CLINIC;
                case "CH01_Carretera":
                case SceneTransitionManager.SCENE_CH01_ROAD:
                    return FlowConfigSO.IsRoadEnabledActive()
                        ? SceneTransitionManager.SCENE_CH01_ROAD
                        : SceneTransitionManager.SCENE_CH01_OBREGON;
                case "CH01_Criptas": return SceneTransitionManager.SCENE_CH01_CRYPTS;
                case SceneTransitionManager.SCENE_MONTAGE_01:
                    return FlowConfigSO.IsMontageEnabledActive()
                        ? SceneTransitionManager.SCENE_MONTAGE_01
                        : SceneTransitionManager.SCENE_CH01_HOME;
                default: return sceneName;
            }
        }

        public static string GetSectionTitle(string sceneName)
        {
            switch (NormalizeLegacySceneName(sceneName))
            {
                case SceneTransitionManager.SCENE_PR01_CASA: return TextLookup.Resolve("scene.pr01.casa", fallbackIfMissing: "Prólogo · Casa");
                case SceneTransitionManager.SCENE_PR02_AUTOBUS: return TextLookup.Resolve("scene.pr02.autobus", fallbackIfMissing: "Prólogo · Carretera");
                case SceneTransitionManager.SCENE_PR03_RESTOS: return TextLookup.Resolve("scene.pr03.restos", fallbackIfMissing: "Prólogo · Restos");
                case SceneTransitionManager.SCENE_MONTAGE_01: return TextLookup.Resolve("scene.montage.01", fallbackIfMissing: "Montaje · Años posteriores");
                case SceneTransitionManager.SCENE_CH01_HOME: return TextLookup.Resolve("scene.ch01.home", fallbackIfMissing: "CH01 · Hermosillo");
                case SceneTransitionManager.SCENE_CH01_CLINIC: return TextLookup.Resolve("scene.ch01.clinic", fallbackIfMissing: "CH01 · Clínica");
                case SceneTransitionManager.SCENE_CH01_ROAD: return TextLookup.Resolve("scene.ch01.road", fallbackIfMissing: "CH01 · Carretera");
                case SceneTransitionManager.SCENE_CH01_OBREGON: return TextLookup.Resolve("scene.ch01.obregon", fallbackIfMissing: "CH01 · Ciudad Obregón");
                case SceneTransitionManager.SCENE_CH01_CRASH: return TextLookup.Resolve("scene.ch01.crash", fallbackIfMissing: "CH01 · Accidente");
                case SceneTransitionManager.SCENE_CH01_PURSUIT: return TextLookup.Resolve("scene.ch01.pursuit", fallbackIfMissing: "CH01 · Persecución");
                case SceneTransitionManager.SCENE_CH01_CRYPTS: return TextLookup.Resolve("scene.ch01.crypts", fallbackIfMissing: "CH01 · Las criptas");
                case SceneTransitionManager.SCENE_CH01_END: return TextLookup.Resolve("scene.ch01.end", fallbackIfMissing: "CH01 · Cierre");
                default: return TextLookup.Resolve("scene.ch01.default", fallbackIfMissing: "CH01");
            }
        }

        /// <summary>True solo si existe un guardado válido cuya escena está incluida en la compilación.</summary>
        public static bool HasSave()
        {
            return TryLoad(out _);
        }

        public static bool TryLoad(out SaveData data)
        {
            data = null;
            try
            {
                if (!File.Exists(SavePath)) return false;
                SaveData parsed = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                if (parsed == null || string.IsNullOrEmpty(parsed.sceneName)) return false;
                string rawScene = parsed.sceneName;
                parsed.sceneName = NormalizeLegacySceneName(rawScene);
                if (rawScene == SceneTransitionManager.SCENE_MONTAGE_01 && parsed.sceneName == SceneTransitionManager.SCENE_CH01_HOME)
                {
                    if (string.IsNullOrEmpty(parsed.spawnPointId) || parsed.spawnPointId == "SpawnPoint_Montage")
                    {
                        parsed.spawnPointId = "SpawnPoint_Casa";
                    }
                    parsed.sectionTitle = GetSectionTitle(parsed.sceneName);
                }
                else if ((rawScene == SceneTransitionManager.SCENE_CH01_ROAD || rawScene == "CH01_Carretera") && parsed.sceneName == SceneTransitionManager.SCENE_CH01_OBREGON)
                {
                    parsed.spawnPointId = "SpawnPoint_Obregon";
                    parsed.sectionTitle = GetSectionTitle(parsed.sceneName);
                }
                if (!IsCheckpointScene(parsed.sceneName)) return false;
                if (!Application.CanStreamedLevelBeLoaded(parsed.sceneName)) return false;
                data = parsed;
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[MUUKIA Save] No se pudo leer el guardado: {e.Message}");
                return false;
            }
        }

        public static void SaveCheckpoint(string sceneName, string spawnPointId = "")
        {
            if (!IsCheckpointScene(sceneName)) return;

            SaveData data = CheckpointSystem.Instance != null
                ? CheckpointSystem.Instance.CaptureCurrentState(sceneName, spawnPointId)
                : new SaveData
                {
                    version = CurrentVersion,
                    sceneName = sceneName,
                    spawnPointId = spawnPointId ?? string.Empty,
                    sectionTitle = GetSectionTitle(sceneName),
                    savedAtUtc = DateTime.UtcNow.ToString("o")
                };

            WriteSaveData(data);
        }

        public static void WriteSaveData(SaveData data)
        {
            if (data == null || !IsCheckpointScene(data.sceneName)) return;

            try
            {
                string tmp = SavePath + ".tmp";
                File.WriteAllText(tmp, JsonUtility.ToJson(data, true));
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(tmp, SavePath);
                Debug.Log($"[MUUKIA Save] Punto de control guardado: {data.sectionTitle}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[MUUKIA Save] Error al guardar el punto de control: {e.Message}");
            }
        }

        public static void DeleteSave()
        {
            try
            {
                if (File.Exists(SavePath)) File.Delete(SavePath);
            }
            catch (Exception e)
            {
                Debug.LogError($"[MUUKIA Save] No se pudo borrar el guardado: {e.Message}");
            }

            PlayerPrefs.DeleteKey("MUUKIA_SavedStage");
            PlayerPrefs.DeleteKey("MUUKIA_SavedScene");
            PlayerPrefs.Save();
        }

        public static string ActiveSceneName => SceneManager.GetActiveScene().name;
    }
}
