using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MUUKIA
{
    /// <summary>
    /// Administrador de transiciones entre escenas del flujo narrativo de MUUKIA.
    /// Ejecuta el fundido a negro (fade out), bloquea controles del jugador,
    /// carga la siguiente escena de forma asíncrona, posiciona al jugador en el SpawnPoint,
    /// y realiza el fundido de entrada (fade in).
    /// </summary>
    public class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }

        [Header("Referencias Visuales")]
        [SerializeField] private CanvasGroup screenFadeCanvasGroup;
        [SerializeField] private float defaultFadeDuration = 1.0f;
        [SerializeField] private FlowConfigSO flowConfig = null;

        [Header("Configuración de Flujo")]
        public const string SCENE_BOOTSTRAP = "Bootstrap";
        public const string SCENE_MAIN_MENU = "MainMenu";
        public const string SCENE_PR01_CASA = "PR01_Casa";
        public const string SCENE_PR02_AUTOBUS = "PR02_Autobus";
        public const string SCENE_PR03_RESTOS = "PR03_Restos";
        public const string SCENE_MONTAGE_01 = "MONTAGE_01";
        public const string SCENE_CH01_HOME = "CH01_01_Home";
        public const string SCENE_CH01_CLINIC = "CH01_02_Clinic";
        public const string SCENE_CH01_ROAD = "CH01_03_Road";
        public const string SCENE_CH01_OBREGON = "CH01_04_Obregon";
        public const string SCENE_CH01_CRASH = "CH01_05_Crash";
        public const string SCENE_CH01_PURSUIT = "CH01_06_Pursuit";
        public const string SCENE_CH01_CRYPTS = "CH01_07_Crypts";
        public const string SCENE_CH01_END = "CH01_End";

        public static readonly string[] CanonicalFlow =
        {
            SCENE_MAIN_MENU,
            SCENE_PR01_CASA,
            SCENE_PR02_AUTOBUS,
            SCENE_PR03_RESTOS,
            SCENE_MONTAGE_01,
            SCENE_CH01_HOME,
            SCENE_CH01_CLINIC,
            SCENE_CH01_ROAD,
            SCENE_CH01_OBREGON,
            SCENE_CH01_CRASH,
            SCENE_CH01_PURSUIT,
            SCENE_CH01_CRYPTS,
            SCENE_CH01_END
        };

        public bool IsTransitioning { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // Las escenas del capítulo colocan este componente en el objeto de directores.
                // Destruir el GameObject completo eliminaría también Chapter1GameDirector, DialogueManager, etc.
                if (IsDedicatedHost()) Destroy(gameObject);
                else Destroy(this);
                return;
            }

            if (!IsDedicatedHost())
            {
                // Mover el gestor persistente a un objeto propio para no arrastrar otros sistemas
                // de la escena a DontDestroyOnLoad.
                GameObject host = new GameObject("SceneTransitionManager (Persistent)");
                SceneTransitionManager persistent = host.AddComponent<SceneTransitionManager>();
                persistent.defaultFadeDuration = defaultFadeDuration;
                Destroy(this);
                return;
            }

            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            EnsureFadeOverlay();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>True si este GameObject solo contiene el gestor de transiciones (y su lienzo de fundido).</summary>
        private bool IsDedicatedHost()
        {
            Component[] components = GetComponents<Component>();
            foreach (Component c in components)
            {
                if (c is Transform || c == this) continue;
                return false;
            }
            return transform.parent == null;
        }

        private void EnsureFadeOverlay()
        {
            if (screenFadeCanvasGroup == null)
            {
                Canvas canvas = GetComponentInChildren<Canvas>();
                if (canvas == null)
                {
                    GameObject canvasGO = new GameObject("TransitionCanvas");
                    canvasGO.transform.SetParent(transform);
                    canvas = canvasGO.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvas.sortingOrder = 999;
                    canvasGO.AddComponent<CanvasScaler>();
                    canvasGO.AddComponent<GraphicRaycaster>();
                }

                GameObject fadeObj = new GameObject("ScreenFadeOverlay");
                fadeObj.transform.SetParent(canvas.transform, false);
                RectTransform rt = fadeObj.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                Image img = fadeObj.AddComponent<Image>();
                img.color = Color.black;
                img.raycastTarget = false;

                screenFadeCanvasGroup = fadeObj.AddComponent<CanvasGroup>();
                screenFadeCanvasGroup.alpha = 0f;
                screenFadeCanvasGroup.blocksRaycasts = false;
            }
        }

        /// <summary>
        /// Inicia la transición suave a la escena destino.
        /// </summary>
        public void TransitionToScene(string targetSceneName, float fadeDuration = -1f)
        {
            if (IsTransitioning) return;
            float dur = fadeDuration > 0f ? fadeDuration : defaultFadeDuration;
            StartCoroutine(TransitionRoutine(targetSceneName, dur));
        }

        private IEnumerator TransitionRoutine(string sceneName, float duration)
        {
            IsTransitioning = true;

            // 1. Desactivar controles del jugador durante la transición
            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(true);
            }

            // 2. Fundido a negro (Fade Out)
            yield return Fade(1f, duration);

            // 3. Cargar la nueva escena
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone)
            {
                yield return null;
            }

            yield return null;
            Time.timeScale = 1f;
            foreach (PlayerLook look in FindObjectsByType<PlayerLook>(FindObjectsInactive.Include))
            {
                look.ReleaseAllLookLocks();
                look.ClearSoftFocusTarget();
            }

            // 4. Ubicar al jugador en el SpawnPoint de la escena cargada
            SpawnPoint spawn = FindAnyObjectByType<SpawnPoint>();
            if (spawn != null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    spawn.Spawn(player.transform);
                }
            }

            // 5. Fundido de entrada (Fade In)
            yield return Fade(0f, duration);

            // 6. Reactivar controles si no es menú principal
            if (sceneName != SCENE_MAIN_MENU && GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(false);
            }

            IsTransitioning = false;
        }

        public IEnumerator Fade(float targetAlpha, float duration)
        {
            EnsureFadeOverlay();
            if (screenFadeCanvasGroup == null) yield break;

            screenFadeCanvasGroup.blocksRaycasts = (targetAlpha > 0.05f);
            float startAlpha = screenFadeCanvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                screenFadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            screenFadeCanvasGroup.alpha = targetAlpha;
            screenFadeCanvasGroup.blocksRaycasts = (targetAlpha > 0.05f);
        }

        /// <summary>
        /// Determina la escena siguiente en el flujo canónico del Capítulo 1.
        /// Respeta FlowConfigSO.MontageEnabled (por defecto false: PR03 -> CH01_01_Home directo).
        /// </summary>
        public string GetNextSceneName(string currentSceneName)
        {
            return GetNextSceneName(currentSceneName, null);
        }

        public string GetNextSceneName(string currentSceneName, FlowConfigSO overrideConfig)
        {
            FlowConfigSO cfg = overrideConfig != null ? overrideConfig : (flowConfig != null ? flowConfig : FlowConfigSO.LoadActive());
            bool useMontage = cfg != null && cfg.MontageEnabled;
            bool useRoad = cfg != null && cfg.RoadEnabled;

            switch (currentSceneName)
            {
                case SCENE_MAIN_MENU: return SCENE_PR01_CASA;
                case SCENE_PR01_CASA: return SCENE_PR02_AUTOBUS;
                case SCENE_PR02_AUTOBUS: return SCENE_PR03_RESTOS;
                case SCENE_PR03_RESTOS: return useMontage ? SCENE_MONTAGE_01 : SCENE_CH01_HOME;
                case SCENE_MONTAGE_01: return SCENE_CH01_HOME;
                case SCENE_CH01_HOME: return SCENE_CH01_CLINIC;
                case SCENE_CH01_CLINIC: return useRoad ? SCENE_CH01_ROAD : SCENE_CH01_OBREGON;
                case SCENE_CH01_ROAD: return SCENE_CH01_OBREGON;
                case SCENE_CH01_OBREGON: return SCENE_CH01_CRASH;
                case SCENE_CH01_CRASH: return SCENE_CH01_PURSUIT;
                case SCENE_CH01_PURSUIT: return SCENE_CH01_CRYPTS;
                case SCENE_CH01_CRYPTS: return SCENE_CH01_END;
                case SCENE_CH01_END: return SCENE_MAIN_MENU;
                default: return SCENE_MAIN_MENU;
            }
        }
    }
}
