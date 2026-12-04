using System.Collections;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>Caída legible y no letal de la estatua repuesta, activada al acercarse Gustavo.</summary>
    public sealed class StatueFallSequence : MonoBehaviour
    {
        [SerializeField] private StatuePresentStateSO presentState;
        [SerializeField] private Transform statuePivot;
        [SerializeField] private GameObject statueVisual;
        [SerializeField] private float fallDuration = 2.4f;
        [SerializeField] private float fallAngle = 78f;
        [SerializeField] private string objectiveId = "ch01_s5_crash";

        [Header("Secuencia en Sedán (CH01_05_Crash)")]
        [SerializeField] private bool autoPlayCarCrash;
        [SerializeField] private Transform carTransform;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private CanvasGroup blackoutGroup;
        [SerializeField] private AudioSource engineSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip engineClip;
        [SerializeField] private AudioClip crashImpactClip;
        [SerializeField] private float startZ = -18.0f;
        [SerializeField] private float crashZ = 15.8f;
        [SerializeField] private float impactTime = 5.20f;
        private bool started;

        public void Configure(StatuePresentStateSO state, Transform pivot, GameObject visual)
        {
            presentState = state;
            statuePivot = pivot;
            statueVisual = visual;
        }

        public void ConfigureCarCrash(
            Transform car, Transform player, PlayerMovement move, PlayerLook look, Camera cam,
            CanvasGroup blackout, AudioSource engine, AudioSource sfx, AudioClip engClip, AudioClip impactClip)
        {
            autoPlayCarCrash = true;
            carTransform = car;
            playerTransform = player;
            playerMovement = move;
            playerLook = look;
            playerCamera = cam;
            blackoutGroup = blackout;
            engineSource = engine;
            sfxSource = sfx;
            engineClip = engClip;
            crashImpactClip = impactClip;
        }

        private void Start()
        {
            if (presentState != null && presentState.Mode == StatuePresentMode.BrokenEmptyPedestal && statueVisual != null)
                statueVisual.SetActive(false);

            if (blackoutGroup != null) blackoutGroup.alpha = 0f;
            if (autoPlayCarCrash && !started)
            {
                started = true;
                StartCoroutine(CarCrashRoutine());
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || started) return;
            started = true;
            if (presentState == null || presentState.FallsDuringCrashScene)
                StartCoroutine(FallRoutine());
            else
                CompleteBeat();
        }

        private IEnumerator FallRoutine()
        {
            if (statuePivot == null) { CompleteBeat(); yield break; }
            Quaternion initial = statuePivot.localRotation;
            Quaternion fallen = initial * Quaternion.Euler(0f, 0f, fallAngle);
            float elapsed = 0f;
            while (elapsed < fallDuration)
            {
                elapsed += Time.deltaTime;
                float eased = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fallDuration));
                statuePivot.localRotation = Quaternion.Slerp(initial, fallen, eased);
                yield return null;
            }
            statuePivot.localRotation = fallen;
            CompleteBeat();
        }

        private IEnumerator CarCrashRoutine()
        {
            if (playerMovement != null) playerMovement.enabled = false;
            var cc = playerTransform != null ? playerTransform.GetComponent<CharacterController>() : null;
            if (cc != null) cc.enabled = false;

            if (engineSource != null && engineClip != null)
            {
                engineSource.clip = engineClip;
                engineSource.loop = true;
                engineSource.volume = 0.55f;
                engineSource.Play();
            }

            Quaternion statueInit = statuePivot != null ? statuePivot.localRotation : Quaternion.identity;
            Quaternion statueFallen = statueInit * Quaternion.Euler(0f, 0f, 88f);
            float statueStart = 3.70f;
            float elapsed = 0f;
            bool impacted = false;
            Vector3 camBasePos = playerCamera != null ? playerCamera.transform.localPosition : Vector3.zero;

            while (elapsed < impactTime + 0.45f)
            {
                elapsed += Time.deltaTime;
                float driveT = Mathf.Clamp01(elapsed / impactTime);
                if (carTransform != null)
                {
                    float z = Mathf.Lerp(startZ, crashZ, driveT);
                    float jitterY = impacted ? 0f : Mathf.Sin(elapsed * 28f) * 0.006f;
                    carTransform.position = new Vector3(0f, 0.02f + jitterY, z);
                }

                if (statuePivot != null && elapsed >= statueStart)
                {
                    float u = Mathf.Clamp01((elapsed - statueStart) / Mathf.Max(0.1f, impactTime - statueStart));
                    statuePivot.localRotation = Quaternion.Slerp(statueInit, statueFallen, u * u);
                }

                if (!impacted && elapsed >= impactTime)
                {
                    impacted = true;
                    if (engineSource != null) engineSource.Stop();
                    if (sfxSource != null && crashImpactClip != null) sfxSource.PlayOneShot(crashImpactClip, 1.0f);
                    if (playerLook != null) playerLook.enabled = false;
                    if (playerCamera != null)
                    {
                        playerCamera.transform.localPosition = camBasePos + new Vector3(0.08f, -0.22f, 0.05f);
                        playerCamera.transform.localEulerAngles += new Vector3(6f, 0f, 11f);
                    }
                    CompleteBeat();
                }

                if (impacted && blackoutGroup != null)
                {
                    float f = Mathf.Clamp01((elapsed - impactTime) / 0.32f);
                    blackoutGroup.alpha = f;
                }

                yield return null;
            }

            if (blackoutGroup != null) blackoutGroup.alpha = 1f;
            yield return new WaitForSeconds(1.1f);

            if (SceneTransitionManager.Instance != null)
                SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_CH01_PURSUIT, 0.25f);
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneTransitionManager.SCENE_CH01_PURSUIT);
        }

        private void CompleteBeat()
        {
            ObjectiveSystem.EnsureInstance().CompleteObjective(objectiveId, autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CRASH, "ch01_s5_statue_fell");
        }
    }
}
