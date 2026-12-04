using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    public enum CryptsState
    {
        ExploringCrypts = 0,
        MaderosInspected = 1,
        HeardDistantTenabaris = 2,
        PitCamcorderEncounter = 3,
        SteppingBackAndSilence = 4,
        FoundYouDistortion = 5,
        CutToBlackEnd = 6
    }

    /// <summary>
    /// Director secuencial de CH01_07_Crypts: controla exploración antigua, inspección de documentos
    /// y fotografías de Miguel Maderos, tenábaris lejanos sin amigos, interferencia sobre la abertura
    /// del pozo, retroceso ante la voz de Sofi, silencio, "Ya te encontré.", distorsión y corte a negro -> CH01_End.
    /// </summary>
    public sealed class CryptsSequenceDirector : MonoBehaviour
    {
        [SerializeField] private CryptsNarrativeDataSO narrativeData;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private VideoCameraRig cameraRig;
        [SerializeField] private VHSCameraEffect vhsEffect;
        [SerializeField] private Transform pitLookTarget;
        [SerializeField] private Light[] torchLights = System.Array.Empty<Light>();
        [SerializeField] private AudioSource sourceDistantTenabaris;
        [SerializeField] private AudioSource sourcePitSofi;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private CanvasGroup cutToBlackGroup;

        public static CryptsSequenceDirector Instance { get; private set; }
        public CryptsState CurrentState { get; private set; } = CryptsState.ExploringCrypts;

        private float[] torchBaseIntensities = System.Array.Empty<float>();
        private bool climaxStarted;

        public void BindSceneReferences(CryptsSceneBindings b)
        {
            narrativeData = b.Data;
            playerTransform = b.PlayerTransform;
            playerMovement = b.PlayerMovement;
            playerLook = b.PlayerLook;
            characterController = b.CharacterController;
            playerCamera = b.PlayerCamera;
            cameraRig = b.CameraRig;
            vhsEffect = b.VhsEffect;
            pitLookTarget = b.PitLookTarget;
            torchLights = b.TorchLights ?? System.Array.Empty<Light>();
            sourceDistantTenabaris = b.SourceDistantTenabaris;
            sourcePitSofi = b.SourcePitSofi;
            ambienceSource = b.AmbienceSource;
            sfxSource = b.SfxSource;
            cutToBlackGroup = b.CutToBlackGroup;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            torchBaseIntensities = new float[torchLights.Length];
            for (int i = 0; i < torchLights.Length; i++)
                torchBaseIntensities[i] = torchLights[i] != null ? torchLights[i].intensity : 0f;

            if (cutToBlackGroup != null) cutToBlackGroup.alpha = 0f;
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CRYPTS, "ch01_s7_start");

            if (narrativeData != null && narrativeData.objExploreCrypts != null)
                ObjectiveSystem.EnsureInstance().ActivateObjective(narrativeData.objExploreCrypts);

            if (ambienceSource != null && narrativeData != null && narrativeData.deepCryptAmbience != null)
            {
                ambienceSource.clip = narrativeData.deepCryptAmbience;
                ambienceSource.loop = true;
                ambienceSource.volume = 0.55f;
                ambienceSource.Play();
            }

            StartCoroutine(WaterDripRoutine());
            StartCoroutine(PlayArrivalDoorBeat());
        }

        private IEnumerator PlayArrivalDoorBeat()
        {
            yield return new WaitForSeconds(0.55f);
            if (CurrentState == CryptsState.ExploringCrypts)
            {
                PlayCue("sofi_door", sfxSource);
                yield return new WaitForSeconds(3.0f);
                if (CurrentState == CryptsState.ExploringCrypts)
                    PlayCue("gus_door_thought", null);
            }
        }

        private void Update()
        {
            if (GameSettings.ReducedMotion || GameSettings.ReduceCameraEffects) return;
            for (int i = 0; i < torchLights.Length; i++)
            {
                Light l = torchLights[i];
                if (l == null || !l.enabled) continue;
                float flicker = 0.88f + 0.12f * Mathf.Sin(Time.time * 4.2f + i * 2.1f);
                l.intensity = torchBaseIntensities[i] * flicker;
            }
        }

        public void HandleMaderosDocumentsInspected()
        {
            if (CurrentState >= CryptsState.MaderosInspected) return;
            CurrentState = CryptsState.MaderosInspected;

            if (sfxSource != null && narrativeData != null && narrativeData.paperInspect != null)
                sfxSource.PlayOneShot(narrativeData.paperInspect, 0.7f);

            if (narrativeData != null && narrativeData.diaryMaderosOrigin != null)
                DiarySystem.EnsureInstance().UnlockEntry(narrativeData.diaryMaderosOrigin);

            PlayCue("gus_thought_maderos", null);

            var sys = ObjectiveSystem.EnsureInstance();
            sys.CompleteObjective("ch01_07_explore_crypts", autoActivateNext: false);
            if (narrativeData != null && narrativeData.objInvestigateAbyss != null)
                sys.ActivateObjective(narrativeData.objInvestigateAbyss);
        }

        public void HandleTriggerEntered(CryptsTriggerKind kind)
        {
            if (kind == CryptsTriggerKind.DistantTenabaris)
            {
                if (CurrentState < CryptsState.HeardDistantTenabaris)
                {
                    if (CurrentState == CryptsState.ExploringCrypts) HandleMaderosDocumentsInspected();
                    CurrentState = CryptsState.HeardDistantTenabaris;
                    if (sourceDistantTenabaris != null && narrativeData != null && narrativeData.distantTenabarisShk != null)
                    {
                        sourceDistantTenabaris.clip = narrativeData.distantTenabarisShk;
                        sourceDistantTenabaris.Play();
                    }
                }
            }
            else if (kind == CryptsTriggerKind.PitEdgeEncounter && !climaxStarted)
            {
                if (CurrentState == CryptsState.ExploringCrypts) HandleMaderosDocumentsInspected();
                climaxStarted = true;
                StartCoroutine(RunPitAbyssClimaxRoutine());
            }
        }

        private IEnumerator RunPitAbyssClimaxRoutine()
        {
            CurrentState = CryptsState.PitCamcorderEncounter;
            if (playerMovement != null) { playerMovement.ResetVelocity(); playerMovement.enabled = false; }

            // Apuntar videocámara hacia la abertura e interferencia inicial
            if (cameraRig != null)
            {
                cameraRig.SetCameraEquipped(true);
                cameraRig.TriggerGlitchSpike(0.55f, 1.3f);
            }
            if (playerLook != null && pitLookTarget != null && !GameSettings.ReduceCameraEffects)
                playerLook.SetSoftFocusTarget(pitLookTarget, 3.0f);

            if (sfxSource != null && narrativeData != null && narrativeData.cameraInterference != null)
                sfxSource.PlayOneShot(narrativeData.cameraInterference, 0.75f);

            PlayCue("gus_impossible", null);
            yield return new WaitForSeconds(2.3f);

            // Voz infantil desde el fondo del pozo
            PlayCue("sofi_gus", sourcePitSofi);
            yield return new WaitForSeconds(1.8f);

            // Gustavo retrocede suavemente
            CurrentState = CryptsState.SteppingBackAndSilence;
            float backElapsed = 0f;
            while (backElapsed < 0.85f)
            {
                float dt = Time.deltaTime;
                backElapsed += dt;
                if (characterController != null && characterController.enabled)
                    characterController.Move(Vector3.back * (1.55f * dt));
                yield return null;
            }

            PlayCue("gus_sofi_ask", null);
            yield return new WaitForSeconds(2.0f);

            // Silencio + cámara enfoca la oscuridad
            if (ambienceSource != null) ambienceSource.volume = 0.04f;
            float startFov = playerCamera != null ? playerCamera.fieldOfView : 60f;
            float targetFov = GameSettings.ReduceCameraEffects ? startFov : 40f;
            float focusSecs = narrativeData != null ? narrativeData.preSilencePauseSeconds : 2.3f;
            float ft = 0f;
            while (ft < focusSecs)
            {
                ft += Time.deltaTime;
                if (playerCamera != null)
                    playerCamera.fieldOfView = Mathf.Lerp(startFov, targetFov, Mathf.SmoothStep(0f, 1f, ft / focusSecs));
                yield return null;
            }

            // "Ya te encontré." -> distorsión violenta -> CORTE A NEGRO
            CurrentState = CryptsState.FoundYouDistortion;
            PlayCue("sofi_found", sourcePitSofi);
            yield return new WaitForSeconds(1.6f);

            if (cameraRig != null) cameraRig.TriggerGlitchSpike(1.0f, 1.15f);
            if (vhsEffect != null && !GameSettings.ReduceCameraEffects) vhsEffect.TriggerGlitchSpike(1.0f, 1.15f);
            if (sfxSource != null && narrativeData != null && narrativeData.violentStaticCut != null)
                sfxSource.PlayOneShot(narrativeData.violentStaticCut, 0.92f);

            yield return new WaitForSeconds(0.95f);

            // CORTE A NEGRO
            CurrentState = CryptsState.CutToBlackEnd;
            if (cutToBlackGroup != null) cutToBlackGroup.alpha = 1f;
            if (ambienceSource != null) ambienceSource.Stop();
            if (playerLook != null) { playerLook.ClearSoftFocusTarget(); playerLook.ReleaseAllLookLocks(); }

            ObjectiveSystem.EnsureInstance().CompleteObjective("ch01_07_investigate_abyss", autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CRYPTS, "ch01_s7_cut_to_black");

            yield return new WaitForSeconds(narrativeData != null ? narrativeData.blackoutHoldSeconds : 1.5f);

            if (SceneTransitionManager.Instance != null)
                SceneTransitionManager.Instance.TransitionToScene(SceneTransitionManager.SCENE_CH01_END);
            else
                SceneManager.LoadScene(SceneTransitionManager.SCENE_CH01_END);
        }

        private IEnumerator WaterDripRoutine()
        {
            while (CurrentState < CryptsState.SteppingBackAndSilence)
            {
                yield return new WaitForSeconds(Random.Range(4.8f, 8.8f));
                if (sfxSource != null && narrativeData != null && narrativeData.waterDrip != null && CurrentState < CryptsState.SteppingBackAndSilence)
                    sfxSource.PlayOneShot(narrativeData.waterDrip, 0.28f);
            }
        }

        private void PlayCue(string cueId, AudioSource spatialSrc)
        {
            CryptsDialogueCue cue = narrativeData != null ? narrativeData.FindCue(cueId) : null;
            if (cue == null) return;

            if (spatialSrc != null && cue.clip != null)
            {
                spatialSrc.clip = cue.clip;
                spatialSrc.Play();
            }

            if (DialogueManager.Instance != null)
            {
                var line = new DialogueLine
                {
                    speakerKey = cue.speakerKey,
                    speakerName = cue.fallbackSpeaker,
                    textKey = cue.textKey,
                    text = cue.fallbackText,
                    autoAdvance = true,
                    autoAdvanceDelay = cue.displaySeconds,
                    typewriterSpeed = 0.025f
                };
                DialogueManager.Instance.PlayDialogueSequence(new List<DialogueLine> { line }, null, narrativeData.textTable);
            }
        }
    }
}
