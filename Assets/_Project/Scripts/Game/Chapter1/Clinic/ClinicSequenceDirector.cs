using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MUUKIA
{
    public enum ClinicState
    {
        Arrival = 0,
        WalkToEntrance = 1,
        MamaEntering = 2,
        WaitBeat = 3,
        PhoneBuzz = 4,
        ReadingMessage = 5,
        ReturnToCar = 6,
        InCar = 7,
        EngineStart = 8,
        CutToBlack = 9
    }

    /// <summary>
    /// Máquina de estados lineal de CH01_02_Clinic (Arrival -> CutToBlack).
    /// Mantiene cámara libre en objetivos, enfoque rompible al entrar Mamá y clamp ±70°/±35° dentro del sedán.
    /// </summary>
    public sealed class ClinicSequenceDirector : MonoBehaviour
    {
        public static ClinicSequenceDirector Instance { get; private set; }
        public event Action<ClinicState, ClinicState> OnStateChanged;

        [Header("Datos Narrativos")]
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private ObjectiveDefinitionSO objAccompanyMom;
        [SerializeField] private ObjectiveDefinitionSO objWaitMomEnter;
        [SerializeField] private ObjectiveDefinitionSO objCheckPhone;
        [SerializeField] private ObjectiveDefinitionSO objReturnToCar;
        [SerializeField] private ObjectiveDefinitionSO objStartCar;
        [SerializeField] private PhoneMessageSO ramirezMessage;

        [Header("Escena y Cámaras")]
        [SerializeField] private Camera arrivalCamera;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform arrivalCarTransform;
        [SerializeField] private Transform[] arrivalCarPathPoints;
        [SerializeField] private Vector3 finalCarPosition = new Vector3(0f, 0f, -12f);
        [SerializeField] private float finalCarYaw = 0f;
        [SerializeField] private Transform standingSpawnPoint;
        [SerializeField] private Transform carSeatCameraAnchor;
        [SerializeField] private Transform carCabinRoot;
        [SerializeField] private Renderer dashClusterRenderer;
        [SerializeField] private Transform ignitionKeyTransform;
        [SerializeField] private Transform fpPhoneRoot;

        [Header("Actores y Puerta")]
        [SerializeField] private ClinicCompanionFollower mamaFollower;
        [SerializeField] private Transform doorLeafLeft;
        [SerializeField] private Transform doorLeafRight;
        [SerializeField] private DoorLock clinicDoorLock;
        [SerializeField] private PhoneMessageUI phoneUI;

        [Header("Audio")]
        [SerializeField] private AudioSource ambienceMainSource;
        [SerializeField] private AudioSource trafficWindSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource carAudioSource;
        [SerializeField] private AudioSource underscoreSource;
        [SerializeField] private AudioClip glassDoorOpenClip;
        [SerializeField] private AudioClip glassDoorCloseClip;
        [SerializeField] private AudioClip phoneBuzzClip;
        [SerializeField] private AudioClip keyTurnClip;
        [SerializeField] private AudioClip engineStartClip;
        [SerializeField] private AudioClip engineIdleClip;
        [SerializeField] private AudioClip carDoorCloseClip;
        [SerializeField] private AudioClip postMessagePadClip;

        [Header("UI")]
        [SerializeField] private CanvasGroup fadeOverlay;
        [SerializeField] private CanvasGroup bannerGroup;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private CanvasGroup promptGroup;
        [SerializeField] private TMP_Text promptText;

        private ClinicState currentState = ClinicState.Arrival;
        private bool arrivalSkipRequested;
        private bool phoneInspectRequested;
        private bool boardedCarRequested;
        private bool ignitionRequested;
        private bool testEntranceBypassRequested;
        private float seatedHoldTimer;
        private Coroutine activeSequence;

        public ClinicState CurrentState => currentState;
        public bool IsEngineWaiting => currentState == ClinicState.EngineStart;
        public bool CanBoardCar => currentState == ClinicState.ReturnToCar || currentState == ClinicState.InCar || currentState == ClinicState.EngineStart;

        public void Configure(
            TextTableSO table, ObjectiveDefinitionSO oMom, ObjectiveDefinitionSO oWait,
            ObjectiveDefinitionSO oPhone, ObjectiveDefinitionSO oReturn, ObjectiveDefinitionSO oCar,
            PhoneMessageSO msg, Camera arrCam, Camera plyCam, Transform arrCar, Transform[] carPts,
            Transform standSp, Transform seatAnc, Transform cabinRoot, Renderer dashRend, Transform keyTr,
            Transform phoneRoot, ClinicCompanionFollower mom, Transform doorL, Transform doorR,
            DoorLock dLock, PhoneMessageUI uiPhone, AudioSource ambMain, AudioSource ambWind,
            AudioSource sfx, AudioSource carSrc, AudioSource musicSrc,
            AudioClip doorOpen, AudioClip doorClose, AudioClip buzz, AudioClip keyTurn,
            AudioClip engStart, AudioClip engIdle, AudioClip carDoor, AudioClip underscore,
            CanvasGroup fade, CanvasGroup banner, TMP_Text bannerTmp, CanvasGroup promptCg, TMP_Text promptTmp)
        {
            textTable = table; objAccompanyMom = oMom; objWaitMomEnter = oWait; objCheckPhone = oPhone;
            objReturnToCar = oReturn; objStartCar = oCar; ramirezMessage = msg;
            arrivalCamera = arrCam; playerCamera = plyCam; arrivalCarTransform = arrCar; arrivalCarPathPoints = carPts;
            standingSpawnPoint = standSp; carSeatCameraAnchor = seatAnc; carCabinRoot = cabinRoot;
            dashClusterRenderer = dashRend; ignitionKeyTransform = keyTr; fpPhoneRoot = phoneRoot;
            mamaFollower = mom; doorLeafLeft = doorL; doorLeafRight = doorR; clinicDoorLock = dLock;
            phoneUI = uiPhone; ambienceMainSource = ambMain; trafficWindSource = ambWind; sfxSource = sfx;
            carAudioSource = carSrc; underscoreSource = musicSrc;
            glassDoorOpenClip = doorOpen; glassDoorCloseClip = doorClose; phoneBuzzClip = buzz;
            keyTurnClip = keyTurn; engineStartClip = engStart; engineIdleClip = engIdle;
            carDoorCloseClip = carDoor; postMessagePadClip = underscore;
            fadeOverlay = fade; bannerGroup = banner; bannerText = bannerTmp; promptGroup = promptCg; promptText = promptTmp;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (textTable != null) TextLookup.RegisterTable(textTable);
        }

        private void OnDestroy()
        {
            Gamepad.current?.SetMotorSpeeds(0f, 0f);
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            if (AudioSettingsService.Instance != null)
            {
                AudioSettingsService.Instance.ApplyVolumes();
                AudioSettingsService.Instance.RouteSceneAudioSources();
            }
            if (fpPhoneRoot != null) fpPhoneRoot.gameObject.SetActive(false);
            if (promptGroup != null) promptGroup.alpha = 0f;
            activeSequence = StartCoroutine(RunFullClinicFlow());
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (currentState == ClinicState.Arrival && (MUUKIAInput.WasInteractPressedThisFrame() || (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)))
                arrivalSkipRequested = true;
            else if (currentState == ClinicState.PhoneBuzz && MUUKIAInput.WasInteractPressedThisFrame())
                phoneInspectRequested = true;
            else if (currentState == ClinicState.EngineStart && !ignitionRequested)
            {
                if (MUUKIAInput.IsInteractHeld())
                {
                    seatedHoldTimer += Time.deltaTime;
                    if (seatedHoldTimer >= 0.85f) ignitionRequested = true;
                }
                else
                {
                    seatedHoldTimer = 0f;
                }
            }
        }

        public void SkipArrivalImmediately() => arrivalSkipRequested = true;
        public void NotifyEntranceTriggered() => testEntranceBypassRequested = true;
        public void NotifyPhoneInspected() => phoneInspectRequested = true;
        public void NotifyBoardedCar() => boardedCarRequested = true;
        public void NotifyIgnitionCompleted() => ignitionRequested = true;

        private void SetState(ClinicState next)
        {
            ClinicState prev = currentState;
            currentState = next;
            OnStateChanged?.Invoke(prev, next);
        }

        private IEnumerator RunFullClinicFlow()
        {
            yield return RunArrivalState();
            yield return RunWalkToEntranceState();
            yield return RunMamaEnteringState();
            yield return RunWaitBeatState();
            yield return RunPhoneBuzzAndReadState();
            yield return RunReturnAndInCarState();
            yield return RunEngineStartAndCutState();
        }

        private IEnumerator RunArrivalState()
        {
            SetState(ClinicState.Arrival);
            GustavoController g = GustavoController.Instance;
            if (g != null) g.LockPlayerForCutscene(true, hideHUD: false);
            if (arrivalCamera != null) arrivalCamera.enabled = true;
            if (playerCamera != null) playerCamera.enabled = false;
            if (mamaFollower != null) mamaFollower.gameObject.SetActive(false);
            if (fadeOverlay != null) fadeOverlay.alpha = 1f;
            if (bannerGroup != null) bannerGroup.alpha = 0f;

            StartCoroutine(ClinicSceneHelpers.FadeCanvas(fadeOverlay, 0f, 1.1f));
            StartCoroutine(ClinicSceneHelpers.ShowBanner(bannerGroup, bannerText, TextLookup.Resolve("ch01.s2.location", textTable, "EXT. CLÍNICA PSIQUIÁTRICA — HERMOSILLO — MAÑANA"), 3.5f));

            float elapsed = 0f;
            const float arrDur = 5.5f;
            while (elapsed < arrDur && !arrivalSkipRequested)
            {
                elapsed += Time.deltaTime;
                UpdateArrivalCar(Mathf.Clamp01(elapsed / arrDur));
                yield return null;
            }
            UpdateArrivalCar(1f);

            if (arrivalCamera != null) arrivalCamera.enabled = false;
            if (playerCamera != null) playerCamera.enabled = true;
            if (mamaFollower != null) mamaFollower.gameObject.SetActive(true);
            if (g != null)
            {
                if (standingSpawnPoint != null) g.TeleportTo(standingSpawnPoint.position, standingSpawnPoint.rotation);
                g.LockPlayerForCutscene(false, hideHUD: false);
                var look = g.GetComponent<PlayerLook>();
                if (look != null) { look.ReleaseAllLookLocks(); look.SetSeatedLookLimits(false); }
            }
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CLINIC, "SpawnPoint_Clinic");
        }

        private IEnumerator RunWalkToEntranceState()
        {
            SetState(ClinicState.WalkToEntrance);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objAccompanyMom != null) obj.ActivateObjective(objAccompanyMom, setAsPrimary: true);

            Transform pTr = GustavoController.Instance != null ? GustavoController.Instance.transform : null;
            if (mamaFollower != null) mamaFollower.BeginWalk(pTr);

            while (!testEntranceBypassRequested)
            {
                bool momReady = mamaFollower == null || mamaFollower.HasReachedLanding;
                bool plyNear = pTr == null || mamaFollower == null || Vector3.Distance(pTr.position, mamaFollower.transform.position) <= 5.5f;
                if (momReady && plyNear) break;
                yield return null;
            }

            if (testEntranceBypassRequested && mamaFollower != null && !mamaFollower.HasReachedLanding)
                mamaFollower.ForceReachLandingForTest();
            if (objAccompanyMom != null) obj.CompleteObjective(objAccompanyMom, autoActivateNext: false);
        }

        private IEnumerator RunMamaEnteringState()
        {
            SetState(ClinicState.MamaEntering);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objWaitMomEnter != null) obj.ActivateObjective(objWaitMomEnter, setAsPrimary: true);

            var look = GustavoController.Instance != null ? GustavoController.Instance.GetComponent<PlayerLook>() : null;
            var focus = GustavoController.Instance != null ? GustavoController.Instance.GetComponent<SpeakerFocusController>() : null;
            if (focus != null && mamaFollower != null) focus.NudgeTowardTarget(mamaFollower.HeadFocusPoint, 2.2f);
            else if (look != null && mamaFollower != null) look.SetSoftFocusTarget(mamaFollower.HeadFocusPoint, 1.3f);

            bool momDone = false;
            Transform pTr = GustavoController.Instance != null ? GustavoController.Instance.transform : null;
            if (mamaFollower != null)
            {
                mamaFollower.StartEntranceSequence(pTr, () => StartCoroutine(ClinicSceneHelpers.SwingDoorsRoutine(doorLeafLeft, doorLeafRight, sfxSource, glassDoorOpenClip, true)), () => momDone = true);
                float guard = 10f;
                while (!momDone && guard > 0f) { guard -= Time.deltaTime; yield return null; }
            }
            yield return ClinicSceneHelpers.SwingDoorsRoutine(doorLeafLeft, doorLeafRight, sfxSource, glassDoorCloseClip, false);
            if (clinicDoorLock != null) clinicDoorLock.Lock();
            if (look != null) look.ClearSoftFocusTarget();
            NarrativeFlags.EnsureInstance().SetFlag("CH01_Clinic_MamaEntered", true);
            if (objWaitMomEnter != null) obj.CompleteObjective(objWaitMomEnter, autoActivateNext: false);
        }

        private IEnumerator RunWaitBeatState()
        {
            SetState(ClinicState.WaitBeat);
            float origAmb = ambienceMainSource != null ? ambienceMainSource.volume : 0.22f;
            float origWind = trafficWindSource != null ? trafficWindSource.volume : 0.14f;
            if (ambienceMainSource != null) ambienceMainSource.volume = origAmb * 0.35f;
            if (trafficWindSource != null) trafficWindSource.volume = Mathf.Min(0.32f, origWind * 1.45f);
            yield return new WaitForSeconds(3.0f);
            if (ambienceMainSource != null) ambienceMainSource.volume = origAmb;
            if (trafficWindSource != null) trafficWindSource.volume = origWind;
        }

        private IEnumerator RunPhoneBuzzAndReadState()
        {
            SetState(ClinicState.PhoneBuzz);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objCheckPhone != null) obj.ActivateObjective(objCheckPhone, setAsPrimary: true);

            float buzzTimer = 0f;
            int buzzCount = 0;
            while (!phoneInspectRequested)
            {
                if (buzzTimer <= 0f)
                {
                    TriggerPhoneBuzz(buzzCount >= 1);
                    buzzCount++;
                    buzzTimer = 8.0f;
                }
                buzzTimer -= Time.deltaTime;
                yield return null;
            }
            SetPrompt(false, string.Empty);

            SetState(ClinicState.ReadingMessage);
            yield return ClinicSceneHelpers.AnimatePhoneRig(fpPhoneRoot, playerCamera, true);
            bool msgDone = false;
            if (phoneUI != null && ramirezMessage != null)
            {
                phoneUI.ShowMessage(ramirezMessage, () => msgDone = true);
                while (!msgDone) yield return null;
            }
            yield return ClinicSceneHelpers.AnimatePhoneRig(fpPhoneRoot, playerCamera, false);

            NarrativeFlags.EnsureInstance().SetFlag("CH01_Clinic_MessageRead", true);
            NarrativeFlags.EnsureInstance().SetFlag("ch01_s2_ramirez_message_read", true);
            if (objCheckPhone != null) obj.CompleteObjective(objCheckPhone, autoActivateNext: false);
            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CLINIC, "SpawnPoint_Clinic");

            if (underscoreSource != null && postMessagePadClip != null && !underscoreSource.isPlaying)
            {
                underscoreSource.clip = postMessagePadClip;
                underscoreSource.loop = true;
                underscoreSource.volume = 0.08f;
                underscoreSource.Play();
            }
        }

        private IEnumerator RunReturnAndInCarState()
        {
            SetState(ClinicState.ReturnToCar);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objReturnToCar != null) obj.ActivateObjective(objReturnToCar, setAsPrimary: true);

            while (!boardedCarRequested) yield return null;
            if (objReturnToCar != null) obj.CompleteObjective(objReturnToCar, autoActivateNext: false);

            SetState(ClinicState.InCar);
            GustavoController g = GustavoController.Instance;
            if (g != null && carSeatCameraAnchor != null)
            {
                var move = g.GetComponent<PlayerMovement>();
                if (move != null) move.enabled = false;
                if (g.TryGetComponent<CharacterController>(out var cc)) cc.enabled = false;
                g.transform.SetPositionAndRotation(carSeatCameraAnchor.position - new Vector3(0f, 1.65f, 0f), carSeatCameraAnchor.rotation);
                var look = g.GetComponent<PlayerLook>();
                if (look != null) look.SetSeatedLookLimits(true, -70f, 70f, -35f, 35f);
            }
            if (sfxSource != null && carDoorCloseClip != null) sfxSource.PlayOneShot(carDoorCloseClip, 0.85f);
            yield return new WaitForSeconds(0.55f);
        }

        private IEnumerator RunEngineStartAndCutState()
        {
            SetState(ClinicState.EngineStart);
            ObjectiveSystem obj = ObjectiveSystem.EnsureInstance();
            if (objStartCar != null) obj.ActivateObjective(objStartCar, setAsPrimary: true);

            while (!ignitionRequested) yield return null;

            if (objStartCar != null) { obj.CompleteObjective(objStartCar, autoActivateNext: false); obj.HidePrimaryObjective(); }
            if (ignitionKeyTransform != null) ignitionKeyTransform.localEulerAngles += new Vector3(0f, 0f, -45f);
            if (sfxSource != null && keyTurnClip != null) sfxSource.PlayOneShot(keyTurnClip, 0.8f);
            if (carAudioSource != null && engineStartClip != null) carAudioSource.PlayOneShot(engineStartClip, 0.85f);
            if (dashClusterRenderer != null && dashClusterRenderer.material != null)
            {
                dashClusterRenderer.material.EnableKeyword("_EMISSION");
                dashClusterRenderer.material.SetColor("_EmissionColor", new Color(0.95f, 0.68f, 0.25f) * 1.8f);
            }
            yield return new WaitForSeconds(0.45f);
            if (carAudioSource != null && engineIdleClip != null)
            {
                carAudioSource.clip = engineIdleClip; carAudioSource.loop = true; carAudioSource.volume = 0.55f; carAudioSource.Play();
            }
            Coroutine vib = StartCoroutine(CabinVibrationRoutine());
            yield return new WaitForSeconds(2.0f);
            if (vib != null) StopCoroutine(vib);

            SetState(ClinicState.CutToBlack);
            NarrativeFlags.EnsureInstance().SetFlag("CH01_Clinic_EngineStarted", true);
            if (GustavoController.Instance != null) GustavoController.Instance.LockPlayerForCutscene(true, hideHUD: true);
            if (fadeOverlay != null) fadeOverlay.alpha = 1f;
            yield return new WaitForSeconds(0.45f);
            if (carAudioSource != null) carAudioSource.Stop();
            if (ambienceMainSource != null) ambienceMainSource.Stop();
            if (trafficWindSource != null) trafficWindSource.Stop();
            if (underscoreSource != null) underscoreSource.Stop();
            yield return new WaitForSeconds(0.50f);

            SaveSystem.SaveCheckpoint(SceneTransitionManager.SCENE_CH01_CLINIC, "SpawnPoint_Clinic");
            string nextScene = SceneTransitionManager.Instance != null
                ? SceneTransitionManager.Instance.GetNextSceneName(SceneTransitionManager.SCENE_CH01_CLINIC)
                : (FlowConfigSO.IsRoadEnabledActive() ? SceneTransitionManager.SCENE_CH01_ROAD : SceneTransitionManager.SCENE_CH01_OBREGON);
            if (Application.CanStreamedLevelBeLoaded(nextScene))
            {
                if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.TransitionToScene(nextScene, 0.4f);
                else SceneManager.LoadScene(nextScene);
            }
            else
            {
                Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                SceneManager.LoadScene(SceneTransitionManager.SCENE_MAIN_MENU);
            }
        }

        private void TriggerPhoneBuzz(bool showHint)
        {
            if (sfxSource != null && phoneBuzzClip != null) sfxSource.PlayOneShot(phoneBuzzClip, 0.78f);
            SetPrompt(true, TextLookup.Resolve(showHint ? "ui.prompt.check_phone_hint" : "ui.prompt.check_phone", textTable, "[E] Revisar teléfono"));
            StartCoroutine(PulseGamepadRoutine());
        }

        private static IEnumerator PulseGamepadRoutine()
        {
            Gamepad pad = Gamepad.current;
            if (pad == null) yield break;
            pad.SetMotorSpeeds(0.24f, 0.45f);
            yield return new WaitForSecondsRealtime(0.32f);
            pad.SetMotorSpeeds(0f, 0f);
        }

        private void SetPrompt(bool visible, string txt)
        {
            if (promptText != null && !string.IsNullOrEmpty(txt)) promptText.text = txt;
            if (promptGroup != null) promptGroup.alpha = visible ? 1f : 0f;
        }

        private void UpdateArrivalCar(float t)
        {
            if (arrivalCarTransform == null) return;
            if (arrivalCarPathPoints != null && arrivalCarPathPoints.Length >= 2)
            {
                float s = Mathf.SmoothStep(0f, 1f, t) * (arrivalCarPathPoints.Length - 1);
                int idx = Mathf.Min(arrivalCarPathPoints.Length - 2, Mathf.FloorToInt(s));
                float seg = s - idx;
                Vector3 pos = Vector3.Lerp(arrivalCarPathPoints[idx].position, arrivalCarPathPoints[idx + 1].position, seg);
                Quaternion rot = Quaternion.Slerp(arrivalCarPathPoints[idx].rotation, arrivalCarPathPoints[idx + 1].rotation, seg);
                arrivalCarTransform.SetPositionAndRotation(pos, rot);
            }
            else
            {
                arrivalCarTransform.SetPositionAndRotation(finalCarPosition, Quaternion.Euler(0f, finalCarYaw, 0f));
            }
        }

        private IEnumerator CabinVibrationRoutine()
        {
            if (carCabinRoot == null || GameSettings.ReducedMotion) yield break;
            Vector3 basePos = carCabinRoot.localPosition;
            while (currentState == ClinicState.EngineStart)
            {
                carCabinRoot.localPosition = basePos + new Vector3(0f, Mathf.Sin(Time.time * 42f) * 0.0022f, 0f);
                yield return null;
            }
            carCabinRoot.localPosition = basePos;
        }
    }
}
