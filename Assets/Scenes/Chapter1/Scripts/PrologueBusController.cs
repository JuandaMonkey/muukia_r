using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MUUKIA.Chapter1
{
    /// <summary>
    /// Controlador de la Sección 2 — Autobús y Carretera.
    /// Mantiene a Gustavo sentado junto a Sofi con libertad total para mirar alrededor,
    /// desplaza de forma continua el paisaje rural de Sonora (carretera, cactus, cerros, gasolinera),
    /// reproduce la interacción con los amigos y ejecuta la secuencia controlada del accidente
    /// con la caída de la estatua del danzante yaqui.
    /// </summary>
    public class PrologueBusController : MonoBehaviour
    {
        [Header("Jugador y Cámara Sentada")]
        [SerializeField] private Transform seatedAnchor;
        [SerializeField] private Transform busInteriorRoot;
        [SerializeField] private float roadSpeed = 24f;

        [Header("Paisaje Móvil (Treadmill)")]
        [SerializeField] private Transform[] scrollingRoadSegments;
        [SerializeField] private float segmentLength = 40f;
        [SerializeField] private Transform gasStationRoadsideGroup;
        [SerializeField] private Transform approachDanzantePivot;
        [SerializeField] private Transform crashDanzantePivot;

        [Header("Personajes en el Autobús")]
        [SerializeField] private PS2CharacterAnimator sofiAnimator;
        [SerializeField] private PS2CharacterAnimator[] friendsAnimators;

        [Header("Iluminación y Atmósfera")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Color warmAfternoonFog = new Color(0.55f, 0.44f, 0.32f, 1f);
        [SerializeField] private Color ominousShiftFog = new Color(0.24f, 0.25f, 0.28f, 1f);

        [Header("Audio")]
        [SerializeField] private AudioSource engineAudioSource;
        [SerializeField] private AudioSource kidsAudioSource;
        [SerializeField] private AudioSource crashSfxSource;
        [SerializeField] private AudioClip busEngineClip;
        [SerializeField] private AudioClip kidsChatterClip;
        [SerializeField] private AudioClip brakeScreechClip;
        [SerializeField] private AudioClip glassCrashClip;
        [SerializeField] private AudioClip tenabarisOmenClip;

        [Header("Transición")]
        [SerializeField] private CanvasGroup blackCutOverlay;
        [SerializeField] private string nextWreckSceneName = "CH01_Prologo_Accidente";

        private Transform playerTransform;
        private Camera playerCamera;
        private Vector3 busOriginLocalPos;
        private bool isRollingRoad = true;
        private float currentSpeed;
        private float suspensionTime = 0f;
        private float crashRollAngle = 0f;
        private float crashPitchAngle = 0f;
        private float cameraShakeIntensity = 0f;

        private void Start()
        {
            currentSpeed = roadSpeed;
            if (busInteriorRoot != null) busOriginLocalPos = busInteriorRoot.localPosition;
            if (blackCutOverlay != null) blackCutOverlay.alpha = 0f;

            if (gasStationRoadsideGroup != null) gasStationRoadsideGroup.gameObject.SetActive(false);
            if (crashDanzantePivot != null) crashDanzantePivot.gameObject.SetActive(false);

            SetupFog(warmAfternoonFog, 0.008f);
            PrepareSeatedPlayer();
            StartAudioLoops();
            StartCoroutine(BusJourneySequence());
        }

        private void SetupFog(Color color, float density)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = color;
            RenderSettings.fogDensity = density;
        }

        private PlayerMovement cachedMove;
        private PlayerCrouch cachedCrouch;
        private PlayerInteraction cachedInteraction;
        private CharacterController cachedCC;
        private bool seatLockActive = true;

        private void PrepareSeatedPlayer()
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p == null) return;

            playerTransform = p.transform;
            playerCamera = p.GetComponentInChildren<Camera>();

            // Deshabilitar movimiento de caminata porque va sentado, pero mantener PlayerLook con límites de cuello
            cachedMove = p.GetComponent<PlayerMovement>();
            if (cachedMove != null) cachedMove.enabled = false;

            cachedCrouch = p.GetComponent<PlayerCrouch>();
            if (cachedCrouch != null) cachedCrouch.enabled = false;

            cachedInteraction = p.GetComponent<PlayerInteraction>();
            if (cachedInteraction != null) cachedInteraction.enabled = false;

            cachedCC = p.GetComponent<CharacterController>();
            if (cachedCC != null) cachedCC.enabled = false;

            if (seatedAnchor != null)
            {
                playerTransform.SetParent(seatedAnchor, false);
                playerTransform.localPosition = Vector3.zero;
                playerTransform.localRotation = Quaternion.identity;
            }

            if (playerCamera != null)
            {
                // Altura sentada infantil realista sobre el asiento del camión (enmarca ventanilla y pasillo)
                playerCamera.transform.localPosition = new Vector3(0f, 0.78f, 0f);
            }

            PlayerLook look = p.GetComponent<PlayerLook>();
            if (look != null)
            {
                // Giro natural sentado: mirar por la ventanilla izquierda (-88°), a Sofi/amigos (+98°), sin giros 360°
                look.SetSeatedLookLimits(true, -88f, 98f, -32f, 40f);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void StartAudioLoops()
        {
            if (engineAudioSource != null && busEngineClip != null)
            {
                engineAudioSource.clip = busEngineClip;
                engineAudioSource.loop = true;
                engineAudioSource.volume = 0.45f;
                engineAudioSource.pitch = 1.0f;
                engineAudioSource.Play();
            }

            if (kidsAudioSource != null && kidsChatterClip != null)
            {
                kidsAudioSource.clip = kidsChatterClip;
                kidsAudioSource.loop = true;
                kidsAudioSource.volume = 0.25f;
                kidsAudioSource.Play();
            }
        }

        private void Update()
        {
            if (isRollingRoad)
            {
                ScrollRoadAndEnvironment();
            }

            UpdateBusSuspensionAndCrashShake();
        }

        private void LateUpdate()
        {
            // Asegurar que Gustavo permanezca anclado en su asiento durante todo el trayecto y el choque
            if (!seatLockActive || playerTransform == null || seatedAnchor == null) return;

            if (cachedMove != null && cachedMove.enabled) cachedMove.enabled = false;
            if (cachedCrouch != null && cachedCrouch.enabled) cachedCrouch.enabled = false;
            if (cachedInteraction != null && cachedInteraction.enabled) cachedInteraction.enabled = false;
            if (cachedCC != null && cachedCC.enabled) cachedCC.enabled = false;

            if (playerTransform.parent != seatedAnchor)
                playerTransform.SetParent(seatedAnchor, false);
            playerTransform.localPosition = Vector3.zero;

            if (playerCamera != null)
                playerCamera.transform.localPosition = new Vector3(0f, 0.78f, 0f);
        }

        private void ScrollRoadAndEnvironment()
        {
            if (scrollingRoadSegments == null || scrollingRoadSegments.Length == 0) return;

            float delta = currentSpeed * Time.deltaTime;
            float totalLoopLen = segmentLength * scrollingRoadSegments.Length;

            foreach (Transform seg in scrollingRoadSegments)
            {
                if (seg == null) continue;
                Vector3 pos = seg.localPosition;
                pos.z -= delta;
                if (pos.z < -segmentLength * 1.5f)
                {
                    pos.z += totalLoopLen;
                }
                seg.localPosition = pos;
            }
        }

        private void UpdateBusSuspensionAndCrashShake()
        {
            if (busInteriorRoot == null) return;

            suspensionTime += Time.deltaTime * (currentSpeed * 0.45f);
            float bounceY = Mathf.Sin(suspensionTime * 1.7f) * 0.018f + Mathf.Sin(suspensionTime * 3.9f) * 0.008f;
            float swayZ = Mathf.Sin(suspensionTime * 0.85f) * 0.65f;

            busInteriorRoot.localPosition = busOriginLocalPos + new Vector3(
                Random.Range(-cameraShakeIntensity, cameraShakeIntensity) * 0.08f,
                bounceY + Random.Range(-cameraShakeIntensity, cameraShakeIntensity) * 0.06f,
                0f);

            busInteriorRoot.localRotation = Quaternion.Euler(
                crashPitchAngle + Random.Range(-cameraShakeIntensity, cameraShakeIntensity) * 2.5f,
                0f,
                swayZ + crashRollAngle + Random.Range(-cameraShakeIntensity, cameraShakeIntensity) * 3.5f);
        }

        private IEnumerator BusJourneySequence()
        {
            yield return new WaitForSeconds(0.8f);

            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.Bus_WatchRide,
                "Observa el recorrido por la carretera");

            // Fase 1: Charla alegre entre los amigos y Sofi
            List<DialogueLine> busChat = new List<DialogueLine>
            {
                new DialogueLine { speakerName = "KIKE", text = "¡Ey, Gus! ¿Ya viste los sahuaros enormes de aquel lado?", autoAdvance = true, autoAdvanceDelay = 3.2f, typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "CARLITOS", text = "¡Dicen que más adelante hay una gasolinera bien vieja donde venden sodas heladas!", autoAdvance = true, autoAdvanceDelay = 3.5f, typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "ALEXITO", text = "¡Yo me voy a sentar hasta adelante en el regreso!", autoAdvance = true, autoAdvanceDelay = 2.8f, typewriterSpeed = 0.025f },
                new DialogueLine { speakerName = "JUANDA", text = "Oigan… ¿sí se fijaron qué tan vacío está este tramo de carretera?", autoAdvance = true, autoAdvanceDelay = 3.4f, typewriterSpeed = 0.026f },
                new DialogueLine { speakerName = "SOFI", text = "Mira Gus, qué bonito se ve el cielo…", autoAdvance = true, autoAdvanceDelay = 3.0f, typewriterSpeed = 0.026f }
            };

            bool chatDone = false;
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlayDialogueSequence(busChat, () => chatDone = true);
                while (!chatDone) yield return null;
            }
            else
            {
                yield return new WaitForSeconds(12f);
            }

            // Fase 2: Primera vista lejana de la gasolinera y la estatua del danzante yaqui
            if (gasStationRoadsideGroup != null)
            {
                gasStationRoadsideGroup.gameObject.SetActive(true);
                gasStationRoadsideGroup.localPosition = new Vector3(11.5f, 0f, 130f);

                DialogueManager.Instance?.PlaySingleLine(new DialogueLine
                {
                    speakerName = "KIKE",
                    text = "¡Miren allá! La gasolinera… ¡y esa estatua gigante junto a la carretera!",
                    autoAdvance = true,
                    autoAdvanceDelay = 3.5f,
                    typewriterSpeed = 0.024f
                });

                float passTimer = 0f;
                while (passTimer < 6.2f)
                {
                    passTimer += Time.deltaTime;
                    gasStationRoadsideGroup.localPosition += Vector3.back * (currentSpeed * Time.deltaTime);
                    yield return null;
                }
                gasStationRoadsideGroup.gameObject.SetActive(false);
            }

            // Fase 3: La carretera comienza a sentirse extrañamente larga y el ambiente cambia
            PrologueObjectiveManager.Instance?.SetObjective(
                PrologueObjectiveId.Bus_WitnessAccident,
                "Algo extraño ocurre en el camino...");

            if (kidsAudioSource != null)
            {
                StartCoroutine(FadeAudioVolume(kidsAudioSource, 0f, 2.5f));
            }
            if (engineAudioSource != null)
            {
                engineAudioSource.pitch = 0.88f;
            }

            // Cambio sutil a tonos más fríos e inquietantes
            StartCoroutine(TransitionAtmosphereRoutine(4.5f));

            if (DialogueManager.Instance != null)
            {
                bool eerieDone = false;
                DialogueManager.Instance.PlayDialogueSequence(new List<DialogueLine>
                {
                    new DialogueLine { speakerName = "SOFI", text = "Gus… ¿por qué tardamos tanto? Ya habíamos pasado por aquí…", autoAdvance = true, autoAdvanceDelay = 3.4f, typewriterSpeed = 0.03f },
                    new DialogueLine { speakerName = "CHOFER", text = "¿Qué diablos… qué hace esa cosa tan cerca del camino?", autoAdvance = true, autoAdvanceDelay = 2.8f, typewriterSpeed = 0.025f }
                }, () => eerieDone = true);
                while (!eerieDone) yield return null;
            }
            else
            {
                yield return new WaitForSeconds(5f);
            }

            // Fase 4: Reaparición de la estatua del Danzante Yaqui inclinándose y cayendo sobre la carretera
            if (crashDanzantePivot != null)
            {
                crashDanzantePivot.gameObject.SetActive(true);
                crashDanzantePivot.localPosition = new Vector3(4.2f, 0f, 95f);
                crashDanzantePivot.localRotation = Quaternion.Euler(0f, -90f, 0f);
            }

            if (crashSfxSource != null && tenabarisOmenClip != null)
            {
                crashSfxSource.PlayOneShot(tenabarisOmenClip, 0.9f);
            }

            if (VHSCameraEffect.Instance != null)
            {
                VHSCameraEffect.Instance.TriggerGlitchSpike(0.55f, 2.5f);
            }

            if (engineAudioSource != null)
            {
                engineAudioSource.pitch = 1.28f;
                engineAudioSource.volume = 0.72f;
            }

            // El autobús avanza hacia la estatua mientras ésta se inclina hacia la pista
            float approachTime = 2.8f;
            float tApproach = 0f;
            bool brakePlayed = false;

            while (tApproach < approachTime)
            {
                tApproach += Time.deltaTime;
                float norm = Mathf.Clamp01(tApproach / approachTime);

                if (crashDanzantePivot != null)
                {
                    crashDanzantePivot.localPosition += Vector3.back * (currentSpeed * Time.deltaTime);
                    // Inclinación progresiva hacia el carril del autobús
                    float tilt = Mathf.SmoothStep(0f, 58f, Mathf.Clamp01((norm - 0.2f) / 0.8f));
                    crashDanzantePivot.localRotation = Quaternion.Euler(0f, -90f, tilt);
                }

                if (!brakePlayed && norm > 0.55f)
                {
                    brakePlayed = true;
                    if (sofiAnimator != null) sofiAnimator.SetState(PS2CharacterAnimator.AnimationState.Trembling);
                    if (friendsAnimators != null)
                    {
                        foreach (var fa in friendsAnimators)
                            if (fa != null) fa.SetState(PS2CharacterAnimator.AnimationState.Trembling);
                    }
                    if (crashSfxSource != null && brakeScreechClip != null)
                    {
                        crashSfxSource.PlayOneShot(brakeScreechClip, 0.95f);
                    }
                    DialogueManager.Instance?.PlaySingleLine(new DialogueLine
                    {
                        speakerName = "SOFI",
                        text = "¡GUSTAVO!",
                        autoAdvance = true,
                        autoAdvanceDelay = 1.2f,
                        typewriterSpeed = 0.015f
                    });
                }

                cameraShakeIntensity = norm * 0.45f;
                yield return null;
            }

            // Secuencia controlada del choque (sin físicas impredecibles)
            isRollingRoad = false;
            currentSpeed = 0f;
            if (engineAudioSource != null) engineAudioSource.Stop();

            if (crashSfxSource != null && glassCrashClip != null)
            {
                crashSfxSource.PlayOneShot(glassCrashClip, 1.0f);
            }
            if (VHSCameraEffect.Instance != null)
            {
                VHSCameraEffect.Instance.TriggerGlitchSpike(1.0f, 1.4f);
            }

            float crashDuration = 1.6f;
            float cTimer = 0f;
            while (cTimer < crashDuration)
            {
                cTimer += Time.deltaTime;
                float k = Mathf.Clamp01(cTimer / crashDuration);
                cameraShakeIntensity = Mathf.Lerp(1.2f, 0.2f, k);
                crashRollAngle = Mathf.Lerp(0f, 18f, Mathf.Sin(k * Mathf.PI * 0.5f));
                crashPitchAngle = Mathf.Lerp(0f, 7f, k);

                if (blackCutOverlay != null && k > 0.55f)
                {
                    blackCutOverlay.alpha = Mathf.Clamp01((k - 0.55f) / 0.35f);
                }
                yield return null;
            }

            if (blackCutOverlay != null) blackCutOverlay.alpha = 1f;
            PrologueObjectiveManager.Instance?.HideObjective();

            yield return new WaitForSeconds(1.2f);

            // Desvincular al jugador antes de cargar la siguiente escena
            seatLockActive = false;
            if (playerTransform != null) playerTransform.SetParent(null);
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextWreckSceneName);
        }

        private IEnumerator TransitionAtmosphereRoutine(float duration)
        {
            Color startFog = RenderSettings.fogColor;
            float startDens = RenderSettings.fogDensity;
            float startLight = sunLight != null ? sunLight.intensity : 1f;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                RenderSettings.fogColor = Color.Lerp(startFog, ominousShiftFog, t);
                RenderSettings.fogDensity = Mathf.Lerp(startDens, 0.018f, t);
                if (sunLight != null)
                {
                    sunLight.intensity = Mathf.Lerp(startLight, 0.45f, t);
                    sunLight.color = Color.Lerp(new Color(1f, 0.88f, 0.70f), new Color(0.62f, 0.68f, 0.78f), t);
                }
                yield return null;
            }
        }

        private IEnumerator FadeAudioVolume(AudioSource src, float target, float duration)
        {
            float start = src.volume;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                src.volume = Mathf.Lerp(start, target, elapsed / duration);
                yield return null;
            }
            src.volume = target;
            if (target <= 0.01f) src.Stop();
        }
    }
}
