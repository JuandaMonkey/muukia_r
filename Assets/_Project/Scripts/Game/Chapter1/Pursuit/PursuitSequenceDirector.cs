using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    public enum PursuitState
    {
        EnterCorridor = 0,
        FriendsVoices = 1,
        PillarMazeAndVoices = 2,
        SofiCall = 3,
        VoicesMorph = 4,
        FinalDancerAndBlackout = 5,
        NearExitDoor = 6,
        TransitioningToCrypts = 7
    }

    /// <summary>
    /// Director jugable de CH01_06_Pursuit: orquesta el recorrido subterráneo tras la silueta del danzante,
    /// las voces posicionales de los amigos y de Sofi, el desplazamiento dinámico de pasillos, la transformación
    /// de las voces, el encuentro final con ojos rojos y tenábaris, el apagón eléctrico y la salida hacia CH01_07_Crypts.
    /// </summary>
    public sealed class PursuitSequenceDirector : MonoBehaviour
    {
        [Header("Datos narrativos")]
        [SerializeField] private PursuitVoiceCueSO narrativeData;

        [Header("Jugador y Linterna")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private Light flashlightSpot;
        [SerializeField] private Transform flashlightPivot;

        [Header("Entidad Danzante")]
        [SerializeField] private Transform entryDancerRoot;
        [SerializeField] private Transform finalDancerRoot;
        [SerializeField] private Light finalDancerRedLight;

        [Header("Pasillos Dinámicos")]
        [SerializeField] private Transform[] shiftWalls = System.Array.Empty<Transform>();
        [SerializeField] private Vector3[] shiftTargetOffsets = System.Array.Empty<Vector3>();

        [Header("Iluminación y Puerta Final")]
        [SerializeField] private Light[] corridorFluorescents = System.Array.Empty<Light>();
        [SerializeField] private Renderer[] fluorescentEmissives = System.Array.Empty<Renderer>();
        [SerializeField] private Material fluorescentOnMaterial;
        [SerializeField] private Material fluorescentOffMaterial;
        [SerializeField] private Transform exitDoorPivot;
        [SerializeField] private Light cryptThresholdAmberLight;

        [Header("Audio Posicional y SFX")]
        [SerializeField] private AudioSource voKike;
        [SerializeField] private AudioSource voCarlitos;
        [SerializeField] private AudioSource voAlexito;
        [SerializeField] private AudioSource voJuanda;
        [SerializeField] private AudioSource voSofiMain;
        [SerializeField] private AudioSource voSofiExit;
        [SerializeField] private AudioSource voDeadEndWarp;
        [SerializeField] private AudioSource dancerTenabarisSource;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource fluorescentBuzzSource;
        [SerializeField] private AudioSource sfxOneShotSource;
        [SerializeField] private VHSCameraEffect vhsEffect;

        public static PursuitSequenceDirector Instance { get; private set; }
        public PursuitState CurrentState { get; private set; } = PursuitState.EnterCorridor;
        public bool IsDoorInteractable => CurrentState == PursuitState.NearExitDoor && !blackoutRunning;

        private float[] lightBaseIntensities = System.Array.Empty<float>();
        private Vector3[] wallStartPositions = System.Array.Empty<Vector3>();
        private Vector3 flashlightBaseLocalPos;
        private float baseFlashlightIntensity = 3.4f;
        private bool entryDancerMoved;
        private bool lightsBlackedOut;
        private bool blackoutRunning;
        private bool transitionStarted;

        public void BindSceneReferences(PursuitSceneBindings b)
        {
            narrativeData = b.Data;
            playerTransform = b.PlayerTransform;
            playerMovement = b.PlayerMovement;
            flashlightSpot = b.FlashlightSpot;
            flashlightPivot = b.FlashlightPivot;
            entryDancerRoot = b.EntryDancerRoot;
            finalDancerRoot = b.FinalDancerRoot;
            finalDancerRedLight = b.FinalDancerRedLight;
            shiftWalls = b.ShiftWalls ?? System.Array.Empty<Transform>();
            shiftTargetOffsets = b.ShiftTargetOffsets ?? System.Array.Empty<Vector3>();
            corridorFluorescents = b.CorridorFluorescents ?? System.Array.Empty<Light>();
            fluorescentEmissives = b.FluorescentEmissives ?? System.Array.Empty<Renderer>();
            fluorescentOnMaterial = b.FluorescentOnMaterial;
            fluorescentOffMaterial = b.FluorescentOffMaterial;
            exitDoorPivot = b.ExitDoorPivot;
            cryptThresholdAmberLight = b.CryptThresholdAmberLight;
            ambienceSource = b.AmbienceSource;
            fluorescentBuzzSource = b.FluorescentBuzzSource;
            sfxOneShotSource = b.SfxOneShotSource;
            vhsEffect = b.VhsEffect;

            if (b.SpatialSources != null && b.SpatialSources.Length >= 8)
            {
                voKike = b.SpatialSources[0]; voCarlitos = b.SpatialSources[1];
                voAlexito = b.SpatialSources[2]; voJuanda = b.SpatialSources[3];
                voSofiMain = b.SpatialSources[4]; voSofiExit = b.SpatialSources[5];
                voDeadEndWarp = b.SpatialSources[6]; dancerTenabarisSource = b.SpatialSources[7];
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            CacheDefaults();
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_PURSUIT, "ch01_s6_start");

            if (narrativeData != null && narrativeData.objFollowDancer != null)
            {
                ObjectiveSystem.EnsureInstance().ActivateObjective(narrativeData.objFollowDancer);
            }

            StartAmbientLoops();
            StartCoroutine(WaterDripRoutine());
        }

        private void CacheDefaults()
        {
            lightBaseIntensities = new float[corridorFluorescents.Length];
            for (int i = 0; i < corridorFluorescents.Length; i++)
                lightBaseIntensities[i] = corridorFluorescents[i] != null ? corridorFluorescents[i].intensity : 0f;

            wallStartPositions = new Vector3[shiftWalls.Length];
            for (int i = 0; i < shiftWalls.Length; i++)
                wallStartPositions[i] = shiftWalls[i] != null ? shiftWalls[i].localPosition : Vector3.zero;

            if (flashlightPivot != null) flashlightBaseLocalPos = flashlightPivot.localPosition;
            if (flashlightSpot != null) baseFlashlightIntensity = flashlightSpot.intensity;
        }

        private void StartAmbientLoops()
        {
            if (ambienceSource != null && narrativeData != null && narrativeData.undergroundAmbience != null)
            {
                ambienceSource.clip = narrativeData.undergroundAmbience;
                ambienceSource.loop = true;
                ambienceSource.volume = 0.55f;
                ambienceSource.Play();
            }
            if (fluorescentBuzzSource != null && narrativeData != null && narrativeData.fluorescentBuzz != null)
            {
                fluorescentBuzzSource.clip = narrativeData.fluorescentBuzz;
                fluorescentBuzzSource.loop = true;
                fluorescentBuzzSource.volume = 0.24f;
                fluorescentBuzzSource.Play();
            }
        }

        private void Update()
        {
            UpdateEntryDancerGlide();
            UpdateSubtleFlashlightAndBallast();
        }

        private void UpdateEntryDancerGlide()
        {
            if (entryDancerMoved || entryDancerRoot == null || playerTransform == null) return;
            if (playerTransform.position.z >= 5.2f)
            {
                entryDancerMoved = true;
                StartCoroutine(GlideEntryDancerAway());
            }
        }

        private IEnumerator GlideEntryDancerAway()
        {
            Vector3 start = entryDancerRoot.localPosition;
            Vector3 target = new Vector3(4.5f, start.y, 21.5f);
            float t = 0f;
            while (t < 1.35f)
            {
                t += Time.deltaTime;
                if (entryDancerRoot != null)
                    entryDancerRoot.localPosition = Vector3.Lerp(start, target, t / 1.35f);
                yield return null;
            }
            if (entryDancerRoot != null) entryDancerRoot.gameObject.SetActive(false);
        }

        private void UpdateSubtleFlashlightAndBallast()
        {
            bool reduce = GameSettings.ReducedMotion || GameSettings.ReduceCameraEffects;
            if (flashlightPivot != null && !reduce)
            {
                float swayX = Mathf.Sin(Time.time * 1.4f) * 0.008f;
                float swayY = Mathf.Sin(Time.time * 2.6f) * 0.006f;
                flashlightPivot.localPosition = flashlightBaseLocalPos + new Vector3(swayX, swayY, 0f);
            }
            if (!lightsBlackedOut && !reduce)
            {
                // Parpadeo muy suave y lento de balastra (< 1.8 Hz, sin riesgo fotosensible)
                for (int i = 0; i < corridorFluorescents.Length; i++)
                {
                    Light l = corridorFluorescents[i];
                    if (l == null || !l.enabled) continue;
                    float wave = 0.92f + 0.08f * Mathf.Sin(Time.time * 3.1f + i * 1.7f);
                    l.intensity = lightBaseIntensities[i] * wave;
                }
            }
        }

        public void HandleZoneEntered(PursuitZoneTriggerKind kind)
        {
            switch (kind)
            {
                case PursuitZoneTriggerKind.FriendsVoices:
                    if (CurrentState < PursuitState.FriendsVoices) StartCoroutine(RunFriendsVoicesBeat());
                    break;
                case PursuitZoneTriggerKind.PillarHall:
                    if (CurrentState < PursuitState.PillarMazeAndVoices) StartCoroutine(RunPillarMazeBeat());
                    break;
                case PursuitZoneTriggerKind.SofiFirst:
                    if (CurrentState < PursuitState.SofiCall) StartCoroutine(RunSofiCallBeat());
                    break;
                case PursuitZoneTriggerKind.DeadEndEast:
                    PlayPositionalCue("juanda_1", voDeadEndWarp, distorted: true, showSubtitles: false);
                    break;
                case PursuitZoneTriggerKind.VoicesMorph:
                    if (CurrentState < PursuitState.VoicesMorph) StartCoroutine(RunVoicesMorphBeat());
                    break;
                case PursuitZoneTriggerKind.FinalDancer:
                    if (CurrentState < PursuitState.FinalDancerAndBlackout) StartCoroutine(RunFinalDancerBlackoutBeat());
                    break;
                case PursuitZoneTriggerKind.NearExitDoor:
                    if (CurrentState == PursuitState.FinalDancerAndBlackout || CurrentState == PursuitState.VoicesMorph)
                        StartCoroutine(RunNearExitDoorBeat());
                    break;
            }
        }

        private IEnumerator RunFriendsVoicesBeat()
        {
            CurrentState = PursuitState.FriendsVoices;
            PlayPositionalCue("kike_1", voKike, false, true);
            yield return new WaitForSeconds(2.5f);

            PlayPositionalCue("carlitos_1", voCarlitos, false, true);
            yield return new WaitForSeconds(2.1f);

            // Gustavo se detiene brevemente sin bloquear la cámara
            SetMovementLocked(true);
            PlayPositionalCue("gus_what", null, false, true);
            yield return new WaitForSeconds(narrativeData != null ? narrativeData.friendFreezeSeconds : 1.5f);
            SetMovementLocked(false);

            CompleteAndAdvanceObjective("ch01_06_follow_dancer", narrativeData != null ? narrativeData.objFollowVoices : null);
        }

        private IEnumerator RunPillarMazeBeat()
        {
            CurrentState = PursuitState.PillarMazeAndVoices;
            StartCoroutine(ShiftWallIndex(0, 1.5f)); // sella desvío oeste detrás del jugador

            PlayPositionalCue("alexito_1", voAlexito, false, true);
            StartCoroutine(ShiftWallIndex(1, 2.2f));
            yield return new WaitForSeconds(2.4f);

            PlayPositionalCue("juanda_1", voJuanda, false, true);
            StartCoroutine(ShiftWallIndex(2, 2.2f));
            yield return new WaitForSeconds(2.5f);

            PlayPositionalCue("gus_thought_them", null, false, true);
        }

        private IEnumerator RunSofiCallBeat()
        {
            CurrentState = PursuitState.SofiCall;
            PlayPositionalCue("sofi_gus", voSofiMain, false, true);

            // Gustavo se queda inmóvil al reconocer la voz de su hermana
            SetMovementLocked(true);
            yield return new WaitForSeconds(narrativeData != null ? narrativeData.sofiFreezeSeconds : 1.8f);
            SetMovementLocked(false);

            PlayPositionalCue("gus_sofi", null, false, true);
            yield return new WaitForSeconds(2.1f);
            PlayPositionalCue("sofi_where", voSofiMain, false, true);
        }

        private IEnumerator RunVoicesMorphBeat()
        {
            CurrentState = PursuitState.VoicesMorph;
            StartCoroutine(ShiftWallIndex(3, 1.8f)); // cierra retorno detrás al entrar al último tramo

            if (vhsEffect != null && !GameSettings.ReduceCameraEffects)
                vhsEffect.TriggerGlitchSpike(0.35f, 0.9f);

            PlayPositionalCue("sofi_promise", voSofiMain, distorted: true, showSubtitles: true);
            yield return new WaitForSeconds(2.9f);
            PlayPositionalCue("gus_looked", null, false, true);
        }

        private IEnumerator RunFinalDancerBlackoutBeat()
        {
            CurrentState = PursuitState.FinalDancerAndBlackout;
            blackoutRunning = true;

            if (finalDancerRoot != null) finalDancerRoot.gameObject.SetActive(true);
            if (dancerTenabarisSource != null && narrativeData != null && narrativeData.tenabarisShk != null)
            {
                dancerTenabarisSource.clip = narrativeData.tenabarisShk;
                dancerTenabarisSource.Play();
            }

            float stareSecs = narrativeData != null ? narrativeData.dancerRedEyesStareSeconds : 2.1f;
            yield return new WaitForSeconds(stareSecs);

            // APAGÓN TOTAL
            lightsBlackedOut = true;
            SetCeilingLightsState(false);
            if (fluorescentBuzzSource != null) fluorescentBuzzSource.Pause();
            if (sfxOneShotSource != null && narrativeData != null && narrativeData.powerOut != null)
                sfxOneShotSource.PlayOneShot(narrativeData.powerOut, 0.85f);
            if (flashlightSpot != null) flashlightSpot.intensity = 0.25f;

            // Ojos rojos permanecen visibles brevemente en la oscuridad antes de desvanecerse
            yield return new WaitForSeconds(0.75f);
            if (finalDancerRoot != null) finalDancerRoot.gameObject.SetActive(false);
            if (finalDancerRedLight != null) finalDancerRedLight.enabled = false;

            float darkRem = Mathf.Max(0.4f, (narrativeData != null ? narrativeData.lightsOutDurationSeconds : 2.2f) - 0.75f);
            yield return new WaitForSeconds(darkRem);

            // REENCENDIDO: el danzante desapareció y la puerta metálica está entreabierta al fondo
            SetCeilingLightsState(true);
            lightsBlackedOut = false;
            if (fluorescentBuzzSource != null) fluorescentBuzzSource.UnPause();
            if (sfxOneShotSource != null && narrativeData != null && narrativeData.powerRestore != null)
                sfxOneShotSource.PlayOneShot(narrativeData.powerRestore, 0.72f);
            if (flashlightSpot != null) flashlightSpot.intensity = baseFlashlightIntensity;

            if (exitDoorPivot != null) exitDoorPivot.localEulerAngles = new Vector3(0f, -26f, 0f);
            if (cryptThresholdAmberLight != null) cryptThresholdAmberLight.enabled = true;

            CompleteAndAdvanceObjective("ch01_06_follow_voices", narrativeData != null ? narrativeData.objReachExit : null);
            blackoutRunning = false;

            if (playerTransform != null && playerTransform.position.z >= 100.5f && CurrentState < PursuitState.NearExitDoor)
                StartCoroutine(RunNearExitDoorBeat());
        }

        private IEnumerator RunNearExitDoorBeat()
        {
            while (blackoutRunning) yield return null;
            if (CurrentState >= PursuitState.NearExitDoor) yield break;
            CurrentState = PursuitState.NearExitDoor;

            PlayPositionalCue("gus_thought_leave", null, false, true);
            yield return new WaitForSeconds(2.5f);
            PlayPositionalCue("sofi_here", voSofiExit, false, true);
        }

        public void TriggerOpenDoorAndTransition()
        {
            if (transitionStarted) return;
            transitionStarted = true;
            StartCoroutine(OpenDoorAndLoadCryptsRoutine());
        }

        private IEnumerator OpenDoorAndLoadCryptsRoutine()
        {
            CurrentState = PursuitState.TransitioningToCrypts;
            if (sfxOneShotSource != null && narrativeData != null && narrativeData.metalDoorOpen != null)
                sfxOneShotSource.PlayOneShot(narrativeData.metalDoorOpen, 0.85f);

            Quaternion fromRot = exitDoorPivot != null ? exitDoorPivot.localRotation : Quaternion.identity;
            Quaternion toRot = Quaternion.Euler(0f, -84f, 0f);
            float t = 0f;
            while (t < 1.15f)
            {
                t += Time.deltaTime;
                if (exitDoorPivot != null)
                    exitDoorPivot.localRotation = Quaternion.Slerp(fromRot, toRot, Mathf.SmoothStep(0f, 1f, t / 1.15f));
                yield return null;
            }

            ObjectiveSystem.EnsureInstance().CompleteObjective("ch01_06_reach_exit", autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_PURSUIT, "ch01_s6_escape");

            if (SceneTransitionManager.Instance != null)
                SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_CH01_CRYPTS);
            else
                SceneManager.LoadScene(SceneTransitionManager.SCENE_CH01_CRYPTS);
        }

        private IEnumerator ShiftWallIndex(int index, float duration)
        {
            if (index < 0 || index >= shiftWalls.Length || index >= shiftTargetOffsets.Length) yield break;
            Transform wall = shiftWalls[index];
            if (wall == null) yield break;
            if (sfxOneShotSource != null && narrativeData != null && narrativeData.wallShiftGrind != null)
                sfxOneShotSource.PlayOneShot(narrativeData.wallShiftGrind, 0.42f);

            Vector3 a = wallStartPositions[index];
            Vector3 b = a + shiftTargetOffsets[index];
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                wall.localPosition = Vector3.Lerp(a, b, Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }
            wall.localPosition = b;
        }

        private void SetCeilingLightsState(bool on)
        {
            for (int i = 0; i < corridorFluorescents.Length; i++)
                if (corridorFluorescents[i] != null) corridorFluorescents[i].enabled = on;

            Material mat = on ? fluorescentOnMaterial : fluorescentOffMaterial;
            if (mat != null)
            {
                for (int i = 0; i < fluorescentEmissives.Length; i++)
                    if (fluorescentEmissives[i] != null) fluorescentEmissives[i].sharedMaterial = mat;
            }
        }

        private IEnumerator WaterDripRoutine()
        {
            while (CurrentState < PursuitState.TransitioningToCrypts)
            {
                yield return new WaitForSeconds(Random.Range(4.5f, 8.5f));
                if (sfxOneShotSource != null && narrativeData != null && narrativeData.waterDrip != null && CurrentState < PursuitState.FinalDancerAndBlackout)
                    sfxOneShotSource.PlayOneShot(narrativeData.waterDrip, 0.30f);
            }
        }

        private void PlayPositionalCue(string cueId, AudioSource source, bool distorted, bool showSubtitles)
        {
            PursuitVoiceEntry entry = narrativeData != null ? narrativeData.FindCue(cueId) : null;
            if (entry == null) return;

            AudioClip clip = distorted && entry.distortedClip != null ? entry.distortedClip : entry.normalClip;
            if (source != null && clip != null)
            {
                source.clip = clip;
                source.Play();
            }

            if (showSubtitles && DialogueManager.Instance != null)
            {
                var line = new DialogueLine
                {
                    speakerKey = entry.speakerKey,
                    speakerName = entry.fallbackSpeaker,
                    textKey = entry.textKey,
                    text = entry.fallbackText,
                    autoAdvance = true,
                    autoAdvanceDelay = entry.displaySeconds,
                    typewriterSpeed = 0.025f
                };
                DialogueManager.Instance.PlayDialogueSequence(new List<DialogueLine> { line }, null, narrativeData.textTable);
            }
        }

        private void SetMovementLocked(bool locked)
        {
            if (playerMovement == null) return;
            if (locked) playerMovement.ResetVelocity();
            playerMovement.enabled = !locked;
        }

        private static void CompleteAndAdvanceObjective(string completedId, ObjectiveDefinitionSO nextObj)
        {
            var sys = ObjectiveSystem.EnsureInstance();
            sys.CompleteObjective(completedId, autoActivateNext: false);
            if (nextObj != null) sys.ActivateObjective(nextObj);
        }
    }
}
