using System.Collections;
using UnityEngine;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Controlador de las Secciones 4 y 5 — Búsqueda de Sofi y los Amigos, y Aparición del Danzante Yaqui.
    /// Gestiona las pistas ambientales en la carretera, el silencio progresivo al acercarse a la gasolinera,
    /// el audio espacial de los tenábaris, el encendido sutil de los ojos rojos de la estatua
    /// y la secuencia final de terror hasta que Gustavo cae inconsciente.
    /// </summary>
    public class PrologueExplorationAndDanzanteController : MonoBehaviour
    {
        [Header("Triggers de Zona")]
        [SerializeField] private TriggerZoneEvent gasStationApproachTrigger;
        [SerializeField] private TriggerZoneEvent danzanteObservationTrigger;
        [SerializeField] private TriggerZoneEvent danzanteFinalCollapseTrigger;

        [Header("Elementos de la Gasolinera y Danzante")]
        [SerializeField] private PrologueInteractableClue pocketMirrorRoadClue;
        [SerializeField] private Transform danzanteStatueRoot;
        [SerializeField] private Renderer danzanteEyesRenderer;
        [SerializeField] private Light danzanteEyesPointLight;
        [SerializeField] private Light gasStationCanopyFlickerLight;

        [Header("Audio Ambiental y Tenábaris")]
        [SerializeField] private AudioSource exteriorWindAudioSource;
        [SerializeField] private AudioSource tenabarisSpatialSource;
        [SerializeField] private AudioSource tensionSfxSource;
        [SerializeField] private AudioClip desertWindClip;
        [SerializeField] private AudioClip tenabarisOmenClip;
        [SerializeField] private AudioClip heartbeatDreadClip;
        [SerializeField] private AudioClip finalBreathClip;

        [Header("Cierre y Overlay")]
        [SerializeField] private CanvasGroup blackCutOverlay;
        [SerializeField] private PrologueEndingController endingController;

        private bool searchStarted = false;
        private bool gasStationReached = false;
        private bool observationTriggered = false;
        private bool finaleTriggered = false;
        private bool eyesGlowActive = false;
        private Material eyesMaterialInstance;
        private Camera playerCamera;

        private void Awake()
        {
            if (danzanteEyesPointLight != null)
            {
                danzanteEyesPointLight.intensity = 0f;
                danzanteEyesPointLight.enabled = false;
            }

            if (danzanteEyesRenderer != null)
            {
                eyesMaterialInstance = danzanteEyesRenderer.material;
                eyesMaterialInstance.SetColor("_BaseColor", new Color(0.05f, 0.02f, 0.02f, 1f));
                eyesMaterialInstance.EnableKeyword("_EMISSION");
                eyesMaterialInstance.SetColor("_EmissionColor", Color.black);
            }
        }

        private void Start()
        {
            if (gasStationApproachTrigger != null)
            {
                gasStationApproachTrigger.OnTriggered.RemoveListener(HandleGasStationApproach);
                gasStationApproachTrigger.OnTriggered.AddListener(HandleGasStationApproach);
            }

            if (danzanteObservationTrigger != null)
            {
                danzanteObservationTrigger.OnTriggered.RemoveListener(HandleDanzanteObservation);
                danzanteObservationTrigger.OnTriggered.AddListener(HandleDanzanteObservation);
            }

            if (danzanteFinalCollapseTrigger != null)
            {
                danzanteFinalCollapseTrigger.OnTriggered.RemoveListener(HandleDanzanteFinalCollapse);
                danzanteFinalCollapseTrigger.OnTriggered.AddListener(HandleDanzanteFinalCollapse);
            }

            if (pocketMirrorRoadClue != null)
            {
                pocketMirrorRoadClue.onClueExamined.RemoveListener(HandleRoadMirrorPickedUp);
                pocketMirrorRoadClue.onClueExamined.AddListener(HandleRoadMirrorPickedUp);
            }
        }

        private void HandleRoadMirrorPickedUp()
        {
            if (pocketMirrorRoadClue == null) return;
            PrologueFirstPersonHand hand = FindAnyObjectByType<PrologueFirstPersonHand>();
            if (hand != null)
            {
                StartCoroutine(hand.PlayPickupAndStowRoutine(pocketMirrorRoadClue.transform, true, 0.18f));
            }
            else
            {
                pocketMirrorRoadClue.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            // Parpadeo sutil de tubo fluorescente de la gasolinera como faro visual natural
            if (gasStationCanopyFlickerLight != null && !finaleTriggered)
            {
                float noise = Mathf.PerlinNoise(Time.time * 7.5f, 1.3f);
                gasStationCanopyFlickerLight.intensity = noise < 0.22f ? 0.35f : 2.1f;
            }

            // Cuando los ojos están encendidos, la figura parece observar directamente a Gustavo
            if (eyesGlowActive && danzanteStatueRoot != null && !finaleTriggered)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null)
                {
                    Vector3 dir = p.transform.position - danzanteStatueRoot.position;
                    dir.y = 0f;
                    if (dir.sqrMagnitude > 0.1f)
                    {
                        Quaternion targetRot = Quaternion.LookRotation(dir);
                        danzanteStatueRoot.rotation = Quaternion.Slerp(danzanteStatueRoot.rotation, targetRot, Time.deltaTime * 0.7f);
                    }
                }
            }
        }

        public void BeginExteriorSearch()
        {
            if (searchStarted) return;
            searchStarted = true;

            if (exteriorWindAudioSource != null && desertWindClip != null)
            {
                exteriorWindAudioSource.clip = desertWindClip;
                exteriorWindAudioSource.loop = true;
                exteriorWindAudioSource.volume = 0.25f;
                exteriorWindAudioSource.Play();
            }

            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.Road_SearchForSofiAndFriends,
                "Busca a Sofi y a tus amigos por la carretera");
        }

        private void HandleGasStationApproach()
        {
            if (gasStationReached) return;
            gasStationReached = true;

            if (!searchStarted) BeginExteriorSearch();

            // El sonido ambiental cambia: el viento se vuelve más perceptible y nacen los tenábaris lejanos
            if (exteriorWindAudioSource != null)
            {
                StartCoroutine(RampAudioVolume(exteriorWindAudioSource, 0.55f, 2.5f));
            }

            if (tenabarisSpatialSource != null && tenabarisOmenClip != null)
            {
                tenabarisSpatialSource.clip = tenabarisOmenClip;
                tenabarisSpatialSource.loop = true;
                tenabarisSpatialSource.volume = 0f;
                tenabarisSpatialSource.Play();
                StartCoroutine(RampAudioVolume(tenabarisSpatialSource, 0.42f, 3.0f));
            }

            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.GasStation_FollowTenabaris,
                "Sigue el sonido de los tenábaris hacia la gasolinera");

            DialogueManager.Instance?.PlaySingleLine(new DialogueLine
            {
                speakerName = "GUSTAVO",
                text = "Ese sonido… ¿otra vez esa estatua junto a la gasolinera?",
                autoAdvance = true,
                autoAdvanceDelay = 3.8f,
                typewriterSpeed = 0.028f
            });
        }

        private void HandleDanzanteObservation()
        {
            if (observationTriggered || finaleTriggered) return;
            observationTriggered = true;
            StartCoroutine(DanzanteObservationRoutine());
        }

        private IEnumerator DanzanteObservationRoutine()
        {
            // Silencio ambiental opresivo antes de la revelación
            if (exteriorWindAudioSource != null)
            {
                StartCoroutine(RampAudioVolume(exteriorWindAudioSource, 0.12f, 1.4f));
            }

            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.Danzante_ApproachStatue,
                "Acércate a la estatua del danzante");

            // Pausa de tensión
            yield return new WaitForSeconds(1.2f);

            // Encendido sutil y perturbador de los ojos rojos (no caricaturesco)
            eyesGlowActive = true;
            if (danzanteEyesPointLight != null)
            {
                danzanteEyesPointLight.enabled = true;
                danzanteEyesPointLight.color = new Color(0.85f, 0.06f, 0.04f);
            }

            if (tenabarisSpatialSource != null)
            {
                StartCoroutine(RampAudioVolume(tenabarisSpatialSource, 0.78f, 2.0f));
            }

            float elapsed = 0f;
            float glowTime = 2.0f;
            while (elapsed < glowTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / glowTime);
                if (eyesMaterialInstance != null)
                {
                    eyesMaterialInstance.SetColor("_EmissionColor", new Color(0.75f, 0.04f, 0.02f) * Mathf.Lerp(0f, 1.35f, t));
                }
                if (danzanteEyesPointLight != null)
                {
                    danzanteEyesPointLight.intensity = Mathf.Lerp(0f, 0.9f, t);
                }
                yield return null;
            }

            if (VHSCameraEffect.Instance != null)
            {
                VHSCameraEffect.Instance.TriggerGlitchSpike(0.38f, 0.9f);
            }
        }

        private void HandleDanzanteFinalCollapse()
        {
            if (finaleTriggered) return;
            finaleTriggered = true;
            StartCoroutine(FinalTerrorCollapseRoutine());
        }

        private IEnumerator FinalTerrorCollapseRoutine()
        {
            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.Completed,
                "...");
            PrologueObjectiveManager.Instance?.HideObjective();

            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            PlayerMovement move = playerObj != null ? playerObj.GetComponent<PlayerMovement>() : null;
            PlayerLook look = playerObj != null ? playerObj.GetComponent<PlayerLook>() : null;
            PlayerInteraction inter = playerObj != null ? playerObj.GetComponent<PlayerInteraction>() : null;
            playerCamera = playerObj != null ? playerObj.GetComponentInChildren<Camera>() : null;

            if (inter != null) inter.enabled = false;
            if (tenabarisSpatialSource != null) StartCoroutine(RampAudioVolume(tenabarisSpatialSource, 1.0f, 1.8f));

            if (tensionSfxSource != null && heartbeatDreadClip != null)
            {
                tensionSfxSource.clip = heartbeatDreadClip;
                tensionSfxSource.loop = true;
                tensionSfxSource.volume = 0.75f;
                tensionSfxSource.Play();
            }

            if (VHSCameraEffect.Instance != null)
            {
                VHSCameraEffect.Instance.TriggerGlitchSpike(0.95f, 3.8f);
            }

            // Fase 1: Pérdida progresiva de estabilidad mientras observa al danzante
            float baseFov = playerCamera != null ? playerCamera.fieldOfView : 60f;
            Vector3 camBasePos = playerCamera != null ? playerCamera.transform.localPosition : new Vector3(0f, 1.62f, 0f);

            float phase1Duration = 2.6f;
            float elapsed = 0f;
            while (elapsed < phase1Duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / phase1Duration);

                if (playerCamera != null)
                {
                    float swayX = Mathf.Sin(elapsed * 9.5f) * t * 0.04f;
                    float swayY = Mathf.Cos(elapsed * 12f) * t * 0.03f;
                    float roll = Mathf.Sin(elapsed * 5f) * t * 7.5f;
                    playerCamera.transform.localPosition = camBasePos + new Vector3(swayX, swayY, 0f);

                    Vector3 curEuler = playerCamera.transform.localEulerAngles;
                    playerCamera.transform.localRotation = Quaternion.Euler(curEuler.x, curEuler.y, roll);
                    playerCamera.fieldOfView = baseFov + Mathf.Sin(elapsed * 3.5f) * t * 6f;
                }

                if (blackCutOverlay != null)
                {
                    blackCutOverlay.alpha = Mathf.Lerp(0f, 0.35f, t);
                }

                yield return null;
            }

            // Fase 2: Gustavo pierde el equilibrio y cae inconsciente (corte a negro)
            if (move != null) move.enabled = false;
            if (look != null) look.enabled = false;

            float collapseDuration = 1.6f;
            elapsed = 0f;
            Quaternion startCamRot = playerCamera != null ? playerCamera.transform.localRotation : Quaternion.identity;
            Quaternion fallCamRot = Quaternion.Euler(34f, 0f, 26f);

            while (elapsed < collapseDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / collapseDuration);
                float smooth = Mathf.SmoothStep(0f, 1f, t);

                if (playerCamera != null)
                {
                    playerCamera.transform.localPosition = Vector3.Lerp(camBasePos, new Vector3(0f, 0.25f, 0f), smooth);
                    playerCamera.transform.localRotation = Quaternion.Slerp(startCamRot, fallCamRot, smooth);
                }

                if (blackCutOverlay != null)
                {
                    blackCutOverlay.alpha = Mathf.Lerp(0.35f, 1.0f, smooth);
                }

                yield return null;
            }

            if (blackCutOverlay != null) blackCutOverlay.alpha = 1f;
            if (tenabarisSpatialSource != null) tenabarisSpatialSource.Stop();
            if (tensionSfxSource != null) tensionSfxSource.Stop();
            if (exteriorWindAudioSource != null) exteriorWindAudioSource.Stop();

            if (tensionSfxSource != null && finalBreathClip != null)
            {
                tensionSfxSource.PlayOneShot(finalBreathClip, 0.7f);
            }

            yield return new WaitForSeconds(1.8f);

            if (endingController != null)
            {
                endingController.ShowPrologueCompletion();
            }
        }

        private IEnumerator RampAudioVolume(AudioSource src, float target, float duration)
        {
            if (src == null) yield break;
            float start = src.volume;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                src.volume = Mathf.Lerp(start, target, elapsed / duration);
                yield return null;
            }
            src.volume = target;
        }
    }
}
