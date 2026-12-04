using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Sesión de juego persistente: inicia PARTIDA NUEVA / CONTINUAR desde el menú,
    /// guarda un punto de control al entrar en cada sección jugable del Capítulo 1
    /// y prepara al jugador (cursor bloqueado, controles activos) al comenzar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameSession : MonoBehaviour
    {
        public const string FirstChapterScene = SceneTransitionManager.SCENE_PR01_CASA;

        public static GameSession Instance { get; private set; }

        /// <summary>True mientras se está cargando una partida desde el menú.</summary>
        public bool IsLoadingGame { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            GameObject go = new GameObject("[MUUKIA] GameSession");
            DontDestroyOnLoad(go);
            go.AddComponent<GameSession>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }

        /// <summary>Borra el progreso anterior y carga el inicio del Capítulo 1 (CH01_HermosilloCasa).</summary>
        public void StartNewGame()
        {
            if (IsLoadingGame) return;
            CheckpointSystem.EnsureInstance().ResetAllProgress();
            LoadGameplayScene(FirstChapterScene);
        }

        /// <summary>Carga la sección del último punto de control. Devuelve false si no hay guardado.</summary>
        public bool ContinueGame()
        {
            if (IsLoadingGame) return false;
            if (!SaveSystem.TryLoad(out SaveData data)) return false;
            CheckpointSystem.EnsureInstance().QueueRestore(data);
            LoadGameplayScene(data.sceneName);
            return true;
        }

        private void LoadGameplayScene(string sceneName)
        {
            IsLoadingGame = true;
            Time.timeScale = 1f;

            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(sceneName, 0.6f);
            }
            else
            {
                SceneManager.LoadSceneAsync(sceneName);
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Additive) return;

            if (scene.name == SceneTransitionManager.SCENE_MAIN_MENU)
            {
                IsLoadingGame = false;
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                return;
            }

            if (SaveSystem.IsCheckpointScene(scene.name))
            {
                StopAllCoroutines();
                StartCoroutine(PrepareGameplayRoutine(scene.name));
            }
            else if (scene.name == SceneTransitionManager.SCENE_CH01_ROAD && !FlowConfigSO.IsRoadEnabledActive())
            {
                LoadGameplayScene(SceneTransitionManager.SCENE_CH01_OBREGON);
            }
        }

        private IEnumerator PrepareGameplayRoutine(string sceneName)
        {
            // Esperar a que SceneTransitionManager termine de ubicar al jugador en el SpawnPoint.
            yield return null;
            float timeout = 10f;
            while (SceneTransitionManager.Instance != null && SceneTransitionManager.Instance.IsTransitioning && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }

            IsLoadingGame = false;

            if (SceneManager.GetActiveScene().name != sceneName) yield break;

            // El jugador comienza a jugar: cursor oculto y bloqueado, sensibilidad y volúmenes guardados.
            if (!PauseMenuController.IsPaused)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }

            if (CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.ApplyPendingRestoreIfMatches(sceneName);
            }

            SaveSystem.SaveCheckpoint(sceneName);
        }
    }
}
