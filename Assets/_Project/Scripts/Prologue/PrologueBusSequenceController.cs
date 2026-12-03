using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controla la secuencia semi-guiada de 23.5 s en PR02_Autobus:
    /// integración numérica de velocidad desde Z_inicial (+6.75 m) hasta el impacto (Z=297.50 m),
    /// caída de la estatua sobre Pivot_StatueFall, FOV/aberración, sacudida, silencio ahogado y fade.
    /// </summary>
    public sealed class PrologueBusSequenceController : MonoBehaviour
    {
        [Header("Referencias de Escena")]
        [SerializeField] private Transform busRoot;
        [SerializeField] private Transform statuePivot;
        [SerializeField] private PrologueEffectsController effects;
        [SerializeField] private TextTableSO textTable;

        [Header("Trayectoria Integrada (23.5 s)")]
        [SerializeField] private AnimationCurve speedCurve;
        [SerializeField] private float totalDuration = PrologueBusMotionMath.TotalSequenceDuration;
        [SerializeField] private float roadStretchStartTime = 10.0f;
        [SerializeField] private float statueTiltStartTime = 15.80f;
        [SerializeField] private float statueFallStartTime = PrologueBusMotionMath.StatueFallStartTime;
        [SerializeField] private float statueFallCompleteTime = 21.35f;
        [SerializeField] private float statueLeanAngleZ = 12f;
        [SerializeField] private float statueFallTargetAngleZ = 92f;
        [SerializeField] private float impactTime = PrologueBusMotionMath.ImpactTime;
        [SerializeField] private float fadeStartTime = 22.30f;
        [SerializeField] private float impactLateralTargetX = 1.20f;
        [SerializeField] private float impactYawTarget = -22.0f;

        [Header("Audio")]
        [SerializeField] private AudioSource engineSource;
        [SerializeField] private AudioSource windSource;
        [SerializeField] private AudioSource chatterSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip crashClip;

        private float elapsed;
        private float currentZ;
        private bool ambient1Shown;
        private bool ambient2Shown;
        private bool statueFallStarted;
        private bool impactTriggered;
        private bool fadeTriggered;
        private bool sequenceDone;

        public void Configure(
            Transform bus, Transform pivot, PrologueEffectsController fx, TextTableSO table,
            AudioSource engine, AudioSource wind, AudioSource chatter, AudioSource sfx, AudioClip crash)
        {
            busRoot = bus;
            statuePivot = pivot;
            effects = fx;
            textTable = table;
            engineSource = engine;
            windSource = wind;
            chatterSource = chatter;
            sfxSource = sfx;
            crashClip = crash;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (textTable != null) TextLookup.RegisterTable(textTable);
            if (speedCurve == null || speedCurve.length < 2)
            {
                speedCurve = PrologueBusMotionMath.CreateDefaultSpeedCurve();
            }

            currentZ = PrologueBusMotionMath.ComputeInitialBusZ(speedCurve);
            if (busRoot != null)
            {
                busRoot.position = new Vector3(PrologueBusMotionMath.BusLaneX, 0f, currentZ);
            }

            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }

            GameFlowManager.EnsureInstance().BeginSceneFlow(SceneTransitionManager.SCENE_PR02_AUTOBUS, PrologueState.Scene2_BusRide);
            if (effects != null)
            {
                effects.SetFadeAlpha(1f);
                effects.FadeOverlay(0f, 1.0f);
            }
        }

        private void Update()
        {
            if (sequenceDone || Time.timeScale == 0f) return;

            float dt = Time.deltaTime;
            elapsed += dt;

            float speed = Mathf.Max(0f, speedCurve.Evaluate(Mathf.Min(elapsed, totalDuration)));
            currentZ += speed * dt;

            if (!ambient1Shown && elapsed >= 2.2f)
            {
                ambient1Shown = true;
                DialogueManager.Instance?.ShowThoughtByKey("pr.s2.ambient_laugh", textTable, 2.8f);
            }
            if (!ambient2Shown && elapsed >= 7.5f)
            {
                ambient2Shown = true;
                DialogueManager.Instance?.ShowThoughtByKey("pr.s2.ambient_gasstation", textTable, 3.0f);
            }

            if (effects != null && elapsed >= roadStretchStartTime && !impactTriggered)
            {
                float stretchT = Mathf.Clamp01((elapsed - roadStretchStartTime) / Mathf.Max(0.1f, impactTime - roadStretchStartTime));
                effects.SetRoadStretchTension(stretchT);
            }

            if (elapsed >= statueTiltStartTime && elapsed < statueFallStartTime)
            {
                if (statuePivot != null)
                {
                    float leanT = Mathf.Clamp01((elapsed - statueTiltStartTime) / Mathf.Max(0.1f, statueFallStartTime - statueTiltStartTime));
                    float wobble = Mathf.Sin((elapsed - statueTiltStartTime) * 18f) * 1.1f * (1f - leanT);
                    float angleZ = statueLeanAngleZ * (leanT * leanT) + wobble;
                    statuePivot.localEulerAngles = new Vector3(0f, 0f, angleZ);
                }
            }
            else if (elapsed >= statueFallStartTime)
            {
                if (!statueFallStarted)
                {
                    statueFallStarted = true;
                    GameFlowManager.Instance?.TryAdvanceState(PrologueState.Scene2_BusRide, PrologueState.Scene2_StatueFallAndCrash);
                }
                if (statuePivot != null)
                {
                    float u = Mathf.Clamp01((elapsed - statueFallStartTime) / Mathf.Max(0.1f, statueFallCompleteTime - statueFallStartTime));
                    float angleZ = Mathf.Lerp(statueLeanAngleZ, statueFallTargetAngleZ, Mathf.Pow(u, 1.85f));
                    statuePivot.localEulerAngles = new Vector3(0f, 0f, angleZ);
                }
            }

            if (!impactTriggered && elapsed >= impactTime)
            {
                impactTriggered = true;
                TriggerCrashMoment();
            }

            if (busRoot != null)
            {
                float latX = PrologueBusMotionMath.BusLaneX;
                float yaw = 0f;
                if (impactTriggered)
                {
                    float crashT = Mathf.Clamp01((elapsed - impactTime) / Mathf.Max(0.1f, fadeStartTime - impactTime));
                    latX = Mathf.Lerp(PrologueBusMotionMath.BusLaneX, impactLateralTargetX, crashT);
                    yaw = Mathf.Lerp(0f, impactYawTarget, crashT);
                }
                busRoot.position = new Vector3(latX, 0f, currentZ);
                busRoot.eulerAngles = new Vector3(0f, yaw, 0f);
            }

            if (impactTriggered)
            {
                MuffleLoopSources(dt * 4.5f);
            }

            if (!fadeTriggered && elapsed >= fadeStartTime)
            {
                fadeTriggered = true;
                effects?.FadeOverlay(1f, Mathf.Max(0.4f, totalDuration - fadeStartTime));
            }

            if (elapsed >= totalDuration)
            {
                sequenceDone = true;
                TransitionToWreck();
            }
        }

        private void TriggerCrashMoment()
        {
            if (sfxSource != null && crashClip != null)
            {
                sfxSource.PlayOneShot(crashClip, 1.0f);
            }
            effects?.TriggerCrashImpact(1.5f);
        }

        private void MuffleLoopSources(float step)
        {
            if (engineSource != null) engineSource.volume = Mathf.MoveTowards(engineSource.volume, 0f, step);
            if (windSource != null) windSource.volume = Mathf.MoveTowards(windSource.volume, 0f, step);
            if (chatterSource != null) chatterSource.volume = Mathf.MoveTowards(chatterSource.volume, 0f, step);
        }

        private static void TransitionToWreck()
        {
            GameFlowManager.Instance?.SaveSceneCheckpoint();
            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_PR03_RESTOS, 0.25f);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneTransitionManager.SCENE_PR03_RESTOS);
            }
        }
    }
}
