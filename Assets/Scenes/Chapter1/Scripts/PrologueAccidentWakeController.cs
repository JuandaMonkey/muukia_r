using System.Collections;
using UnityEngine;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Controlador de la Sección 3 — Despertar entre los restos.
    /// Ejecuta la recuperación progresiva tras el choque:
    /// fade-in desorientado, pitido en los oídos, audio amortiguado mediante filtro paso-bajo,
    /// llamada desesperada a Sofi y escape físico por la salida trasera rota del autobús.
    /// </summary>
    public class PrologueAccidentWakeController : MonoBehaviour
    {
        [Header("Puntos y Salida del Autobús")]
        [SerializeField] private SpawnPoint wreckInsideSpawn;
        [SerializeField] private SpawnPoint exteriorRoadSpawn;
        [SerializeField] private PrologueInteractableClue brokenExitInteractable;
        [SerializeField] private Transform jammedDoorTransform;

        [Header("UI de Despertar")]
        [SerializeField] private CanvasGroup wakeBlackOverlay;

        [Header("Audio de Desorientación")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip earRingingClip;
        [SerializeField] private AudioClip heavyBreathClip;
        [SerializeField] private AudioClip metalCreakClip;

        [Header("Conexión con Exploración Exterior")]
        [SerializeField] private PrologueExplorationAndDanzanteController explorationController;

        private PlayerMovement playerMovement;
        private PlayerLook playerLook;
        private PlayerInteraction playerInteraction;
        private Camera playerCamera;
        private AudioLowPassFilter muffleFilter;
        private bool hasExitedBus = false;

        private void Start()
        {
            StartCoroutine(WakeUpSequenceRoutine());
        }

        private IEnumerator WakeUpSequenceRoutine()
        {
            if (wakeBlackOverlay != null) wakeBlackOverlay.alpha = 1f;

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerMovement = playerObj.GetComponent<PlayerMovement>();
                playerLook = playerObj.GetComponent<PlayerLook>();
                playerInteraction = playerObj.GetComponent<PlayerInteraction>();
                playerCamera = playerObj.GetComponentInChildren<Camera>();

                if (wreckInsideSpawn != null)
                {
                    wreckInsideSpawn.Spawn(playerObj.transform);
                }
            }

            if (brokenExitInteractable != null)
            {
                brokenExitInteractable.onClueExamined.RemoveListener(HandleBusExitInteracted);
                brokenExitInteractable.onClueExamined.AddListener(HandleBusExitInteracted);
            }

            // Bloqueo inicial durante los primeros segundos de despertar
            if (playerMovement != null) playerMovement.enabled = false;
            if (playerInteraction != null) playerInteraction.enabled = false;
            if (playerLook != null) playerLook.SetCursorState(true);

            // Filtro de audio amortiguado al inicio
            if (playerCamera != null)
            {
                muffleFilter = playerCamera.GetComponent<AudioLowPassFilter>();
                if (muffleFilter == null) muffleFilter = playerCamera.gameObject.AddComponent<AudioLowPassFilter>();
                muffleFilter.cutoffFrequency = 380f;
            }

            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.Wreck_Recover,
                "Recupérate del impacto");

            if (sfxSource != null)
            {
                if (earRingingClip != null) sfxSource.PlayOneShot(earRingingClip, 0.55f);
                if (heavyBreathClip != null) sfxSource.PlayOneShot(heavyBreathClip, 0.65f);
            }

            // Recuperación gradual de visión, inclinación de cámara y claridad de audio
            float wakeDuration = 4.2f;
            float elapsed = 0f;
            while (elapsed < wakeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / wakeDuration);
                float smooth = Mathf.SmoothStep(0f, 1f, t);

                if (wakeBlackOverlay != null)
                {
                    // Parpadeo sutil al abrir los ojos
                    float blink = t < 0.45f ? Mathf.Lerp(1f, 0.25f, t / 0.45f) :
                                  (t < 0.58f ? Mathf.Lerp(0.25f, 0.65f, (t - 0.45f) / 0.13f) :
                                               Mathf.Lerp(0.65f, 0f, (t - 0.58f) / 0.42f));
                    wakeBlackOverlay.alpha = blink;
                }

                if (playerCamera != null)
                {
                    float swayRoll = Mathf.Lerp(16f, 0f, smooth) + Mathf.Sin(elapsed * 2.2f) * (1f - smooth) * 3.5f;
                    Vector3 e = playerCamera.transform.localEulerAngles;
                    playerCamera.transform.localRotation = Quaternion.Euler(e.x, e.y, swayRoll);
                }

                if (muffleFilter != null)
                {
                    muffleFilter.cutoffFrequency = Mathf.Lerp(380f, 22000f, smooth * smooth);
                }

                yield return null;
            }

            if (wakeBlackOverlay != null) wakeBlackOverlay.alpha = 0f;
            if (muffleFilter != null) Destroy(muffleFilter);
            if (playerCamera != null)
            {
                Vector3 e = playerCamera.transform.localEulerAngles;
                playerCamera.transform.localRotation = Quaternion.Euler(e.x, e.y, 0f);
            }

            // Restaurar control real del jugador
            if (playerMovement != null) playerMovement.enabled = true;
            if (playerInteraction != null) playerInteraction.enabled = true;

            bool calledOut = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlaySingleLine(
                    new DialogueLine { speakerName = "GUSTAVO", text = "¡Sofi…! ¿Dónde están todos?", typewriterSpeed = 0.032f },
                    () => calledOut = true);
                while (!calledOut) yield return null;
            }

            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.Wreck_FindExit,
                "Encuentra una salida del autobús accidentado");
        }

        private void HandleBusExitInteracted()
        {
            if (hasExitedBus) return;
            hasExitedBus = true;
            StartCoroutine(ExitWreckRoutine());
        }

        private IEnumerator ExitWreckRoutine()
        {
            if (playerMovement != null) playerMovement.enabled = false;
            if (playerInteraction != null) playerInteraction.enabled = false;

            PrologueFirstPersonHand playerHand = FindAnyObjectByType<PrologueFirstPersonHand>();
            if (playerHand != null)
            {
                StartCoroutine(playerHand.PlayPushDoorRoutine(0.70f));
            }

            if (sfxSource != null && metalCreakClip != null)
            {
                sfxSource.PlayOneShot(metalCreakClip, 0.85f);
            }

            // Animar apertura natural desde la bisagra exterior (hacia afuera +92°, con resistencia inicial al forzar)
            if (jammedDoorTransform != null)
            {
                Quaternion startRot = jammedDoorTransform.localRotation;
                Quaternion endRot = startRot * Quaternion.Euler(0f, 92f, 0f);
                float t = 0f;
                while (t < 0.75f)
                {
                    t += Time.deltaTime;
                    float norm = Mathf.Clamp01(t / 0.75f);
                    // Ligero tirón de resistencia al inicio (0..0.28) antes de ceder limpiamente
                    float curve = norm < 0.28f
                        ? (norm / 0.28f) * 0.10f
                        : 0.10f + Mathf.SmoothStep(0f, 0.90f, (norm - 0.28f) / 0.72f);
                    jammedDoorTransform.localRotation = Quaternion.Slerp(startRot, endRot, curve);
                    yield return null;
                }
                jammedDoorTransform.localRotation = endRot;
            }

            // Fundido breve para evitar corte brusco al bajar del camión
            if (wakeBlackOverlay != null)
            {
                float f = 0f;
                while (f < 0.35f)
                {
                    f += Time.deltaTime;
                    wakeBlackOverlay.alpha = Mathf.Clamp01(f / 0.35f);
                    yield return null;
                }
            }

            if (playerMovement != null && exteriorRoadSpawn != null)
            {
                exteriorRoadSpawn.Spawn(playerMovement.transform);
            }

            yield return new WaitForSeconds(0.2f);

            if (wakeBlackOverlay != null)
            {
                float f = 0f;
                while (f < 0.45f)
                {
                    f += Time.deltaTime;
                    wakeBlackOverlay.alpha = 1f - Mathf.Clamp01(f / 0.45f);
                    yield return null;
                }
                wakeBlackOverlay.alpha = 0f;
            }

            if (playerMovement != null) playerMovement.enabled = true;
            if (playerInteraction != null) playerInteraction.enabled = true;

            if (explorationController != null)
            {
                explorationController.BeginExteriorSearch();
            }
        }
    }
}
