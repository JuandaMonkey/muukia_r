using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    /// <summary>
    /// Orquesta MONTAGE_01 (85 s objetivo, tolerancia hasta 120 s configurable en SO_Montage_ShotList).
    /// Reproducción lineal no bloqueante guiada por ShotListSO + PlayableDirector + CinematicCameraRig.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MontageDirector : MonoBehaviour
    {
        public const string FlagMontageSeen = "MontageSeen";
        public const string FlagVisitedSofiRoom = "VisitedSofiRoom";
        public const string FlagMirrorNeverFound = "MirrorNeverFound";
        private const string PrefMontageSeen = "MUUKIA_MontageSeen";

        public static MontageDirector Instance { get; private set; }

        [Header("Timeline y Datos")]
        [SerializeField] private PlayableDirector timelineDirector;
        [SerializeField] private MontageShotListSO shotList;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private float minTargetDuration = 80f;
        [SerializeField] private float maxToleratedDuration = 120f;

        [Header("Sistemas y Sets")]
        [SerializeField] private CinematicCameraRig cameraRig;
        [SerializeField] private MontageTransitionController transitions;
        [SerializeField] private MontageAudioDirector audioDirector;
        [SerializeField] private MontageProceduralAnim proceduralAnim;
        [SerializeField] private MontageWatchdog watchdog;
        [SerializeField] private Light directionalSun;
        [SerializeField] private GameObject[] setRoots = System.Array.Empty<GameObject>();

        private int activeShotIndex = -1;
        private float elapsedSeconds;
        private float skipHoldSeconds;
        private bool finished;
        private bool canSkip;
        private AsyncOperation preloadHomeOp;
        private GameObject fallbackTransitionHost;

        public float TimelineDuration
        {
            get
            {
                if (shotList != null && shotList.shots.Count > 0) return shotList.TotalDuration;
                return timelineDirector != null && timelineDirector.playableAsset != null
                    ? (float)timelineDirector.playableAsset.duration
                    : 85f;
            }
        }

        public float ElapsedTime => elapsedSeconds;
        public int CurrentShotIndex => activeShotIndex;
        public string CurrentShotId => (shotList != null && activeShotIndex >= 0 && activeShotIndex < shotList.shots.Count)
            ? shotList.shots[activeShotIndex].shotId
            : "None";
        public bool IsFinished => finished;
        public MontageShotListSO ShotList => shotList;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        public void Configure(
            PlayableDirector pd,
            MontageShotListSO shots,
            TextTableSO table,
            CinematicCameraRig rig,
            MontageTransitionController transCtrl,
            MontageAudioDirector audioCtrl,
            MontageProceduralAnim procAnim,
            MontageWatchdog wd,
            Light sun,
            GameObject[] sets)
        {
            timelineDirector = pd;
            shotList = shots;
            textTable = table;
            cameraRig = rig;
            transitions = transCtrl;
            audioDirector = audioCtrl;
            proceduralAnim = procAnim;
            watchdog = wd;
            directionalSun = sun;
            setRoots = sets ?? System.Array.Empty<GameObject>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (textTable != null) TextLookup.RegisterTable(textTable);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private IEnumerator Start()
        {
            // Asegurar estado limpio (incluso con Reload Domain desactivado o escena abierta directo)
            Time.timeScale = 1f;
            if (PauseMenuController.Instance == null && PauseMenuController.IsPaused)
            {
                Debug.LogWarning("[MUUKIA Montage] PauseMenuController.IsPaused estaba activo sin menú de pausa; restableciendo Time.timeScale = 1.");
            }
            EnsureDirectOpenFallbacks();

            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }

            canSkip = PlayerPrefs.GetInt(PrefMontageSeen, 0) != 0 || InventoryFlags.HasFlag(FlagMontageSeen);
            if (watchdog != null) watchdog.Configure(this, timelineDirector);

            if (timelineDirector != null && timelineDirector.playableAsset != null)
            {
                timelineDirector.timeUpdateMode = DirectorUpdateMode.GameTime;
                timelineDirector.extrapolationMode = DirectorWrapMode.Hold;
                timelineDirector.time = 0.0;
                timelineDirector.Play();
            }
            else
            {
                Debug.LogWarning("[MUUKIA Montage] PlayableDirector/asset ausente; avanzando con reloj maestro.");
            }

            float totalDuration = Mathf.Clamp(TimelineDuration, minTargetDuration * 0.5f, maxToleratedDuration);
            elapsedSeconds = 0f;
            EvaluateFrame(0f, previewMode: false);

            while (!finished && elapsedSeconds < totalDuration)
            {
                bool paused = PauseMenuController.IsPaused || Time.timeScale <= 0.001f;
                if (audioDirector != null) audioDirector.SetPaused(paused);

                if (!paused)
                {
                    if (timelineDirector != null && timelineDirector.playableAsset != null && timelineDirector.state != PlayState.Playing)
                    {
                        timelineDirector.Play();
                    }

                    // Reloj robusto: avanza con deltaTime si Timeline no progresa, o sigue al Timeline
                    float dt = Time.deltaTime;
                    float tlTime = timelineDirector != null ? (float)timelineDirector.time : 0f;
                    elapsedSeconds = Mathf.Max(elapsedSeconds + dt, tlTime);

                    if (timelineDirector != null && Mathf.Abs((float)timelineDirector.time - elapsedSeconds) > 0.15f)
                    {
                        timelineDirector.time = elapsedSeconds;
                        timelineDirector.Evaluate();
                    }

                    EvaluateFrame(elapsedSeconds, previewMode: false);
                    CheckPreloadAndSkip(dt, totalDuration);
                }

                yield return null;
            }

            if (!finished)
            {
                yield return FinishMontageRoutine();
            }
        }

        public void EvaluateAtTimeForCapture(float timeSec)
        {
            if (textTable != null) TextLookup.RegisterTable(textTable);
            if (timelineDirector != null && timelineDirector.playableAsset != null)
            {
                timelineDirector.time = timeSec;
                timelineDirector.Evaluate();
            }
            EvaluateFrame(timeSec, previewMode: true);
        }

        public void ForceAdvanceToNextShot()
        {
            if (shotList == null || shotList.shots.Count == 0 || finished)
            {
                CompleteMontageImmediately();
                return;
            }
            int nextIdx = Mathf.Clamp(activeShotIndex + 1, 0, shotList.shots.Count - 1);
            if (nextIdx == activeShotIndex)
            {
                CompleteMontageImmediately();
                return;
            }
            elapsedSeconds = shotList.GetShotStartTime(nextIdx) + 0.05f;
            if (timelineDirector != null && timelineDirector.playableAsset != null)
            {
                timelineDirector.time = elapsedSeconds;
                timelineDirector.Evaluate();
            }
            EvaluateFrame(elapsedSeconds, previewMode: false);
        }

        public void CompleteMontageImmediately()
        {
            if (finished) return;
            StopAllCoroutines();
            StartCoroutine(FinishMontageRoutine());
        }

        private void EvaluateFrame(float timeSec, bool previewMode)
        {
            if (shotList == null || shotList.shots.Count == 0) return;

            int idx = shotList.GetShotIndexAtTime(timeSec, out float localTime, out float normU);
            MontageShotData shot = shotList.shots[idx];
            if (idx != activeShotIndex)
            {
                activeShotIndex = idx;
                ActivateSetOnly(shot.setIndex);
                ApplyShotAtmosphere(shot);
            }

            Transform setRoot = (shot.setIndex >= 0 && shot.setIndex < setRoots.Length && setRoots[shot.setIndex] != null)
                ? setRoots[shot.setIndex].transform
                : null;

            if (cameraRig != null)
            {
                cameraRig.EvaluateShot(shot, setRoot, normU, timeSec, previewMode);
            }
            if (proceduralAnim != null)
            {
                proceduralAnim.EvaluateAt(timeSec, shot.shotId, localTime, shot.durationSeconds);
            }
            if (transitions != null)
            {
                transitions.EvaluateAtShotTime(shot, localTime, shot.durationSeconds, textTable, canSkip && !previewMode, skipHoldSeconds / 0.6f);
            }
            if (!previewMode && audioDirector != null)
            {
                audioDirector.UpdateForShot(shot, localTime, shot.durationSeconds);
            }
        }

        private void ActivateSetOnly(int setIndex)
        {
            for (int i = 0; i < setRoots.Length; i++)
            {
                if (setRoots[i] != null) setRoots[i].SetActive(i == setIndex);
            }
        }

        private void ApplyShotAtmosphere(MontageShotData shot)
        {
            if (directionalSun != null)
            {
                directionalSun.transform.rotation = Quaternion.Euler(shot.sunPitch, shot.sunYaw, 0f);
                directionalSun.color = shot.sunColor;
                directionalSun.intensity = shot.sunIntensity;
                directionalSun.shadows = shot.sunIntensity > 0.05f ? LightShadows.Soft : LightShadows.None;
            }
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = shot.fogColor;
            RenderSettings.fogDensity = shot.fogDensity;
        }

        private void CheckPreloadAndSkip(float dt, float totalDuration)
        {
            // Precarga asíncrona de CH01_01_Home durante P12 (sin bloquear)
            if (preloadHomeOp == null && elapsedSeconds >= totalDuration - 8.0f && Application.CanStreamedLevelBeLoaded(SceneTransitionManager.SCENE_CH01_HOME))
            {
                preloadHomeOp = SceneManager.LoadSceneAsync(SceneTransitionManager.SCENE_CH01_HOME);
                if (preloadHomeOp != null) preloadHomeOp.allowSceneActivation = false;
            }

            if (!canSkip) return;
            bool held = MUUKIAInput.IsInteractHeld()
                     || (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
                     || (Mouse.current != null && Mouse.current.leftButton.isPressed);
            if (held)
            {
                skipHoldSeconds += dt;
                if (skipHoldSeconds >= 0.6f)
                {
                    CompleteMontageImmediately();
                }
            }
            else
            {
                skipHoldSeconds = Mathf.Max(0f, skipHoldSeconds - dt * 2f);
            }
        }

        private IEnumerator FinishMontageRoutine()
        {
            finished = true;
            PlayerPrefs.SetInt(PrefMontageSeen, 1);
            PlayerPrefs.Save();
            InventoryFlags.SetFlag(FlagMontageSeen, true);
            InventoryFlags.SetFlag(FlagVisitedSofiRoom, true);
            InventoryFlags.SetFlag(FlagMirrorNeverFound, true);

            if (transitions != null)
            {
                float e = 0f;
                while (e < 0.75f)
                {
                    e += Time.unscaledDeltaTime;
                    transitions.SetFullBlack(e / 0.75f);
                    yield return null;
                }
                transitions.SetFullBlack(1f);
            }

            if (preloadHomeOp != null)
            {
                preloadHomeOp.allowSceneActivation = true;
                while (!preloadHomeOp.isDone) yield return null;
                yield break;
            }

            string target = SceneTransitionManager.SCENE_CH01_HOME;
            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(target, 0.35f);
            }
            else
            {
                SceneManager.LoadScene(target);
            }
        }

        private void EnsureDirectOpenFallbacks()
        {
            if (SceneTransitionManager.Instance == null)
            {
                Debug.LogWarning("[MUUKIA Montage] Escena abierta sin Bootstrap: creando respaldo temporal de SceneTransitionManager.");
                fallbackTransitionHost = new GameObject("SceneTransitionManager (MontageFallback)");
                DontDestroyOnLoad(fallbackTransitionHost);
                fallbackTransitionHost.AddComponent<SceneTransitionManager>();
            }
            NarrativeFlags.EnsureInstance();
            CheckpointSystem.EnsureInstance();
        }
    }
}
