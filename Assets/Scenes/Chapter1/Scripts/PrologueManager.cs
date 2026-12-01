using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Administrador general de tolerancia a fallos, límites de seguridad,
    /// punto de reaparición y transiciones del Prólogo «El Accidente».
    /// </summary>
    public class PrologueManager : MonoBehaviour
    {
        public static PrologueManager Instance { get; private set; }

        [Header("Seguridad del Jugador")]
        [SerializeField] private SpawnPoint defaultSpawnPoint;
        [SerializeField] private float minSafeY = -5f;
        [SerializeField] private bool enforceCursorLockOnPlay = true;

        [Header("Audio Ambiental Base")]
        [SerializeField] private AudioSource ambientAudioSource;
        [SerializeField] private AudioClip ambientClip;
        [SerializeField] [Range(0f, 1f)] private float ambientVolume = 0.45f;

        private Transform playerTransform;
        private bool isTransitioningScene = false;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;

            if (enforceCursorLockOnPlay && !PauseMenuController.IsPaused)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            EnsureAudioRouting();

            if (ambientAudioSource != null && ambientClip != null && !ambientAudioSource.isPlaying)
            {
                ambientAudioSource.clip = ambientClip;
                ambientAudioSource.loop = true;
                ambientAudioSource.volume = ambientVolume;
                ambientAudioSource.Play();
            }

            bool isBusRideScene = FindAnyObjectByType<PrologueBusController>() != null;
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
                if (!isBusRideScene && defaultSpawnPoint != null)
                {
                    defaultSpawnPoint.Spawn(playerTransform);
                }
            }
        }

        private void Update()
        {
            // Red de seguridad: evitar que el jugador caiga fuera de los límites del mapa
            if (playerTransform == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) playerTransform = p.transform;
            }

            if (playerTransform != null && playerTransform.position.y < minSafeY && defaultSpawnPoint != null && !isTransitioningScene)
            {
                Debug.LogWarning("[MUUKIA Prologue] El jugador cayó debajo del límite seguro; restaurando en SpawnPoint.");
                defaultSpawnPoint.Spawn(playerTransform);
            }
        }

        private void EnsureAudioRouting()
        {
            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.RouteSceneAudioSources();
                AudioSettingsService.Instance.ApplyVolumes();
            }
        }

        public void TransitionToScene(string sceneName, float fadeDuration = 1.0f)
        {
            if (isTransitioningScene) return;
            isTransitioningScene = true;

            if (GustavoController.Instance != null)
            {
                GustavoController.Instance.LockPlayerForCutscene(true, true);
            }

            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(sceneName, fadeDuration);
            }
            else
            {
                StartCoroutine(FallbackLoadRoutine(sceneName, fadeDuration));
            }
        }

        private IEnumerator FallbackLoadRoutine(string sceneName, float delay)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadSceneAsync(sceneName);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
