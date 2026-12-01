using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Datos de un punto de control. El sistema guarda el inicio de cada sección del Capítulo 1;
    /// la lógica de cada escena (Chapter1GameDirector) reinicia su secuencia desde ese punto.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public int version = SaveSystem.CurrentVersion;
        public string sceneName;
        public string sectionTitle;
        public string savedAtUtc;
    }

    /// <summary>
    /// Guardado por puntos de control en un archivo JSON dentro de Application.persistentDataPath.
    /// No guarda inventario ni progreso interno de cada escena, porque el juego todavía no tiene
    /// esos sistemas; CONTINUAR reanuda al inicio de la última sección alcanzada.
    /// </summary>
    public static class SaveSystem
    {
        public const int CurrentVersion = 1;
        private const string FileName = "muukia_checkpoint.json";

        public static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        /// <summary>Escenas que actúan como punto de control, en orden narrativo.</summary>
        public static readonly string[] CheckpointScenes =
        {
            SceneTransitionManager.SCENE_PROLOGUE_CASA,
            SceneTransitionManager.SCENE_PROLOGUE_AUTOBUS,
            SceneTransitionManager.SCENE_PROLOGUE_ACCIDENTE,
            SceneTransitionManager.SCENE_CH01_CASA,
            SceneTransitionManager.SCENE_CH01_CLINICA,
            SceneTransitionManager.SCENE_CH01_OBREGON,
            SceneTransitionManager.SCENE_CH01_CARRETERA,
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
                case SceneTransitionManager.SCENE_PROLOGUE_CASA: return "Prólogo · Casa de Gustavo";
                case SceneTransitionManager.SCENE_PROLOGUE_AUTOBUS: return "Prólogo · El autobús";
                case SceneTransitionManager.SCENE_PROLOGUE_ACCIDENTE: return "Prólogo · El accidente";
                case SceneTransitionManager.SCENE_CH01_CASA: return "Capítulo 1 · La casa de Hermosillo";
                case SceneTransitionManager.SCENE_CH01_CLINICA: return "Capítulo 1 · La clínica";
                case SceneTransitionManager.SCENE_CH01_OBREGON: return "Capítulo 1 · Ciudad Obregón";
                case SceneTransitionManager.SCENE_CH01_CARRETERA: return "Capítulo 1 · La carretera";
                case SceneTransitionManager.SCENE_CH01_CRIPTAS: return "Capítulo 1 · Las criptas";
                default: return "Capítulo 1";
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

        public static void SaveCheckpoint(string sceneName)
        {
            if (!IsCheckpointScene(sceneName)) return;

            SaveData data = new SaveData
            {
                sceneName = sceneName,
                sectionTitle = GetSectionTitle(sceneName),
                savedAtUtc = DateTime.UtcNow.ToString("o")
            };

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

            // Claves del sistema anterior que nunca llegaron a escribirse correctamente.
            PlayerPrefs.DeleteKey("MUUKIA_SavedStage");
            PlayerPrefs.DeleteKey("MUUKIA_SavedScene");
            PlayerPrefs.Save();
        }

        public static string ActiveSceneName => SceneManager.GetActiveScene().name;
    }
}
