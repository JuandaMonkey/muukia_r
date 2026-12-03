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
    }

    /// <summary>
    /// Guardado por puntos de control en un archivo JSON dentro de Application.persistentDataPath.
    /// </summary>
    public static class SaveSystem
    {
        public const int CurrentVersion = 2;
        private const string FileName = "muukia_checkpoint.json";

        public static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        /// <summary>Escenas que actúan como punto de control, en orden narrativo.</summary>
        public static readonly string[] CheckpointScenes =
        {
            SceneTransitionManager.SCENE_PR01_CASA,
            SceneTransitionManager.SCENE_PR02_AUTOBUS,
            SceneTransitionManager.SCENE_PR03_RESTOS,
            SceneTransitionManager.SCENE_CH01_CASA,
            SceneTransitionManager.SCENE_CH01_CLINICA,
            SceneTransitionManager.SCENE_CH01_CARRETERA,
            SceneTransitionManager.SCENE_CH01_OBREGON,
            SceneTransitionManager.SCENE_CH01_CRIPTAS
        };

        public static bool IsCheckpointScene(string sceneName)
        {
            return Array.IndexOf(CheckpointScenes, sceneName) >= 0;
        }

        public static string GetSectionTitle(string sceneName)
        {
            switch (sceneName)
            {
                case SceneTransitionManager.SCENE_PR01_CASA: return TextLookup.Resolve("scene.pr01.casa", fallbackIfMissing: "Prólogo · Casa");
                case SceneTransitionManager.SCENE_PR02_AUTOBUS: return TextLookup.Resolve("scene.pr02.autobus", fallbackIfMissing: "Prólogo · Carretera");
                case SceneTransitionManager.SCENE_PR03_RESTOS: return TextLookup.Resolve("scene.pr03.restos", fallbackIfMissing: "Prólogo · Restos");
                case SceneTransitionManager.SCENE_CH01_CASA: return TextLookup.Resolve("scene.ch01.casa", fallbackIfMissing: "CH01 · Hermosillo");
                case SceneTransitionManager.SCENE_CH01_CLINICA: return TextLookup.Resolve("scene.ch01.clinica", fallbackIfMissing: "CH01 · Clínica");
                case SceneTransitionManager.SCENE_CH01_CARRETERA: return TextLookup.Resolve("scene.ch01.carretera", fallbackIfMissing: "CH01 · Carretera");
                case SceneTransitionManager.SCENE_CH01_OBREGON: return TextLookup.Resolve("scene.ch01.obregon", fallbackIfMissing: "CH01 · Ciudad Obregón");
                case SceneTransitionManager.SCENE_CH01_CRIPTAS: return TextLookup.Resolve("scene.ch01.criptas", fallbackIfMissing: "CH01 · Las criptas");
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
