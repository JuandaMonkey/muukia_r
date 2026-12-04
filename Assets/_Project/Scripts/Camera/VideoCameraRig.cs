using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Sistema de cámara de video de Gustavo Martínez.
    /// Permite equipar la videocámara analógica, pausar/reanudar grabación, hacer zoom óptico,
    /// detectar presencias paranormales a través del visor y activar distorsiones VHS.
    /// </summary>
    public class VideoCameraRig : MonoBehaviour, IVideoCameraStateProvider
    {
        public static VideoCameraRig Instance { get; private set; }

        [Header("Cámara y Óptica")]
        [SerializeField] private UnityEngine.Camera targetCamera;
        [SerializeField] private VideoCameraSettingsSO settings;
        [SerializeField] private float normalFOV = 60f;
        [SerializeField] private float maxZoomFOV = 22f;
        [SerializeField] private float zoomSpeed = 40f;
        [SerializeField] private float transitionDuration = 0.45f;

        [Header("Controles")]
        [Tooltip("Asset InputSystem_Actions.inputactions o referencia directa a Player/NightVision.")]
        [SerializeField] private InputActionAsset inputActionsAsset;
        [SerializeField] private InputActionReference nightVisionActionReference;
        [SerializeField] private bool allowFreeToggle = true;
        [SerializeField] private bool requireUnlockFlag = false;
        [SerializeField] private string requiredUnlockFlagKey = "camera_packed";

        [Header("HUD del Visor")]
        [SerializeField] private CameraRecordingHUD recordingHUD;
        [SerializeField] private bool autoBuildRecordingHUD = true;
        [SerializeField] private CanvasGroup cameraHUDGroup;
        [SerializeField] private Text timecodeTextLegacy;
        [SerializeField] private TMP_Text timecodeTextTMP;
        [SerializeField] private Image recIndicatorDot;
        [SerializeField] private Text zoomLevelTextLegacy;
        [SerializeField] private TMP_Text zoomLevelTextTMP;
        [SerializeField] private GameObject staticGlitchAlert;

        [Header("Batería de Videocámara")]
        [SerializeField] [Range(0f, 1f)] private float initialBattery = 0.85f;
        [SerializeField] private float batteryDrainPerMinute = 0.015f;
        [SerializeField] private float nightVisionExtraDrainPerMinute = 0.09f;
        [SerializeField] [Range(0f, 1f)] private float minBatteryFloor = 0.05f;

        [Header("Brazos FP y Estética Metraje Encontrado")]
        [SerializeField] private GameObject fpArmsRoot;
        [SerializeField] private Animator fpArmsAnimator;
        [SerializeField] private GameObject lensDirtOverlay;
        [SerializeField] private float handheldSwayAmplitude = 0.005f;
        [SerializeField] private float handheldSwayFrequency = 1.85f;
        [SerializeField] private float focusBreathingAmplitude = 0.45f;
        [SerializeField] private AudioSource cameraAudioSource;
        [SerializeField] private AudioClip equipCameraClip;

        [Header("Detección Paranormal")]
        [SerializeField] private LayerMask supernaturalLayers = ~0;
        [SerializeField] private float maxDetectionDistance = 60f;

        private static readonly int HashEquipCamera = Animator.StringToHash("EquipCamera");

        public bool IsCameraEquipped { get; private set; }
        public bool IsNightVisionActive { get; private set; }
        public bool IsRecording { get; private set; } = true;
        public bool IsAimingAtSupernatural { get; private set; }
        public bool AllowFreeToggle => allowFreeToggle;
        public float RecordingSeconds => recordingSeconds;
        public float BatteryPercentage => currentBattery;
        public float BatteryNormalized => currentBattery;

        public float CurrentZoomRatio
        {
            get
            {
                float fov = targetCamera != null ? targetCamera.fieldOfView : currentFOV;
                return normalFOV / Mathf.Max(fov, 1f);
            }
        }

        public float ZoomNormalized
        {
            get
            {
                float fov = targetCamera != null ? targetCamera.fieldOfView : currentFOV;
                return Mathf.Clamp01(Mathf.InverseLerp(normalFOV, maxZoomFOV, fov));
            }
        }

        public event Action<bool> OnCameraToggled;
        public event Action<bool> OnNightVisionToggled;
        public event Action<float> OnBatteryChanged;
        public event Action<bool> OnRecordingStateChanged;
        public event Action<string> OnSupernaturalDetected;

        private float currentFOV;
        private float targetFOV;
        private float recordingSeconds = 868f; // 00:14:28
        private float currentBattery = 0.85f;
        private float lastNotifiedBattery = -1f;
        private float blinkTimer = 0f;
        private Vector3 baseFPArmsLocalPos;
        private bool fpArmsBaseCached;
        private InputAction resolvedNightVisionAction;
        private bool ownsNightVisionActionInstance;

        private void OnEnable()
        {
            VideoCameraEventsBridge.RegisterProvider(this);
            BindNightVisionInput();
        }

        private void OnDisable()
        {
            UnbindNightVisionInput();
            VideoCameraEventsBridge.UnregisterProvider(this);
        }

        private void BindNightVisionInput()
        {
            if (nightVisionActionReference != null && nightVisionActionReference.action != null)
            {
                resolvedNightVisionAction = nightVisionActionReference.action;
                ownsNightVisionActionInstance = false;
            }
            else if (inputActionsAsset != null)
            {
                resolvedNightVisionAction = inputActionsAsset.FindAction("Player/NightVision", throwIfNotFound: false);
                ownsNightVisionActionInstance = false;
            }

            if (resolvedNightVisionAction == null)
            {
                resolvedNightVisionAction = new InputAction("NightVision", InputActionType.Button, "<Keyboard>/f");
                resolvedNightVisionAction.AddBinding("<Gamepad>/rightShoulder");
                ownsNightVisionActionInstance = true;
            }

            resolvedNightVisionAction.performed += OnNightVisionInputPerformed;
            resolvedNightVisionAction.Enable();
        }

        private void UnbindNightVisionInput()
        {
            if (resolvedNightVisionAction == null) return;
            resolvedNightVisionAction.performed -= OnNightVisionInputPerformed;

            if (ownsNightVisionActionInstance)
            {
                resolvedNightVisionAction.Disable();
                resolvedNightVisionAction.Dispose();
            }
            resolvedNightVisionAction = null;
            ownsNightVisionActionInstance = false;
        }

        private void OnNightVisionInputPerformed(InputAction.CallbackContext ctx)
        {
            if (Time.timeScale == 0f) return;
            if (DocumentViewerUI.Instance != null && DocumentViewerUI.Instance.IsReading) return;
            if (!IsCameraEquipped) return;

            SetNightVision(!IsNightVisionActive);
        }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this)
            {
                Destroy(this);
                return;
            }

            if (targetCamera == null)
            {
                targetCamera = GetComponentInChildren<UnityEngine.Camera>();
                if (targetCamera == null) targetCamera = UnityEngine.Camera.main;
            }

            if (settings != null)
            {
                normalFOV = settings.defaultFov;
                maxZoomFOV = settings.maxZoomFov;
                zoomSpeed = settings.zoomSpeed;
                transitionDuration = settings.transitionDuration;
                initialBattery = settings.initialBattery;
                batteryDrainPerMinute = settings.batteryDrainPerMinute;
                nightVisionExtraDrainPerMinute = settings.nightVisionExtraDrainPerMinute;
                minBatteryFloor = settings.minBatteryFloor;
                handheldSwayAmplitude = settings.handheldSwayAmplitude;
                handheldSwayFrequency = settings.handheldSwayFrequency;
                focusBreathingAmplitude = settings.focusBreathingAmplitude;
            }
            else
            {
                normalFOV = GameSettings.Fov;
            }

            currentFOV = normalFOV;
            targetFOV = normalFOV;
            currentBattery = Mathf.Clamp01(initialBattery);
            IsRecording = true;

            if (fpArmsRoot != null)
            {
                baseFPArmsLocalPos = fpArmsRoot.transform.localPosition;
                fpArmsBaseCached = true;
                fpArmsRoot.SetActive(false);
            }
            if (lensDirtOverlay != null)
            {
                lensDirtOverlay.SetActive(false);
            }
        }

        private void Start()
        {
            if (requireUnlockFlag && !string.IsNullOrEmpty(requiredUnlockFlagKey))
            {
                bool unlocked = NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag(requiredUnlockFlagKey);
                allowFreeToggle = unlocked;
                if (!unlocked)
                {
                    IsCameraEquipped = false;
                }
            }

            EnsureRecordingHUD();
            if (recordingHUD != null) recordingHUD.BindToRig(this);
            ApplyCameraEquippedState(IsCameraEquipped, playAudio: false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (DocumentViewerUI.Instance != null && DocumentViewerUI.Instance.IsReading) return;

            bool toggleCameraPressed = MUUKIAInput.WasCameraPressedThisFrame();

            if (allowFreeToggle && toggleCameraPressed)
            {
                SetCameraEquipped(!IsCameraEquipped);
            }

            if (IsCameraEquipped)
            {
                if (MUUKIAInput.WasRecordPressedThisFrame())
                {
                    SetRecordingState(!IsRecording);
                }

                HandleZoom();
                UpdateHandheldShakeAndBreathing();
                UpdateBattery();
                UpdateHUD();
                CheckSupernaturalRaycast();
            }
            else
            {
                normalFOV = GameSettings.Fov;
                if (targetCamera != null && Mathf.Abs(targetCamera.fieldOfView - normalFOV) > 0.05f)
                {
                    float stepRate = 1f / Mathf.Max(0.15f, transitionDuration);
                    targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, normalFOV, Time.deltaTime * stepRate * 3f);
                    currentFOV = targetCamera.fieldOfView;
                }
            }
        }

        public void EnsureRecordingHUD()
        {
            if (recordingHUD == null)
            {
                recordingHUD = CameraRecordingHUD.Instance != null
                    ? CameraRecordingHUD.Instance
                    : FindAnyObjectByType<CameraRecordingHUD>();
            }

            if (recordingHUD == null && autoBuildRecordingHUD)
            {
                Canvas targetCanvas = FindHUDCanvas();
                if (targetCanvas == null)
                {
                    GameObject canvasGO = new GameObject("CameraHUD_Canvas");
                    targetCanvas = canvasGO.AddComponent<Canvas>();
                    targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    targetCanvas.sortingOrder = 50;
                    CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1280f, 720f);
                    scaler.matchWidthOrHeight = 0.5f;
                    canvasGO.AddComponent<GraphicRaycaster>();
                }

                recordingHUD = targetCanvas.GetComponentInChildren<CameraRecordingHUD>(true);
                if (recordingHUD == null)
                {
                    recordingHUD = targetCanvas.gameObject.AddComponent<CameraRecordingHUD>();
                }
            }

            if (recordingHUD != null)
            {
                recordingHUD.EnsureViewfinderUI();
                recordingHUD.BindToRig(this);

                if (cameraHUDGroup == null) cameraHUDGroup = recordingHUD.ViewfinderCanvasGroup;
                if (recIndicatorDot == null) recIndicatorDot = recordingHUD.RecIndicatorDot;
                if (timecodeTextLegacy == null) timecodeTextLegacy = recordingHUD.TimecodeTextLegacy;
                if (zoomLevelTextLegacy == null) zoomLevelTextLegacy = recordingHUD.ZoomLevelTextLegacy;
                if (staticGlitchAlert == null) staticGlitchAlert = recordingHUD.StaticGlitchAlert;
            }
        }

        private Canvas FindHUDCanvas()
        {
            PlayerHUD playerHud = FindAnyObjectByType<PlayerHUD>();
            if (playerHud != null)
            {
                Canvas hudCanvas = playerHud.GetComponentInParent<Canvas>();
                if (hudCanvas != null) return hudCanvas;
            }

            Canvas[] canvases = FindObjectsByType<Canvas>();
            foreach (Canvas c in canvases)
            {
                if (c != null && c.isActiveAndEnabled && c.renderMode == RenderMode.ScreenSpaceOverlay && c.name != "TransitionCanvas")
                {
                    return c;
                }
            }

            return null;
        }

        public void SetCameraEquipped(bool equipped)
        {
            ApplyCameraEquippedState(equipped, playAudio: true);
        }

        private Coroutine fpTransitionRoutine;

        private void ApplyCameraEquippedState(bool equipped, bool playAudio)
        {
            IsCameraEquipped = equipped;
            float eqFov = settings != null ? settings.equippedFov : 54f;
            targetFOV = equipped ? eqFov : normalFOV;

            if (fpArmsRoot != null)
            {
                if (!fpArmsBaseCached)
                {
                    baseFPArmsLocalPos = fpArmsRoot.transform.localPosition;
                    fpArmsBaseCached = true;
                }
                if (fpTransitionRoutine != null) StopCoroutine(fpTransitionRoutine);
                if (equipped || fpArmsRoot.activeSelf)
                {
                    fpTransitionRoutine = StartCoroutine(AnimateFPArmsTransitionRoutine(equipped));
                }
            }

            SyncFPArmsAnimator(equipped);

            if (lensDirtOverlay != null)
            {
                lensDirtOverlay.SetActive(equipped);
            }

            if (playAudio && cameraAudioSource != null && equipCameraClip != null)
            {
                cameraAudioSource.PlayOneShot(equipCameraClip, 0.55f);
            }

            if (equipped && recordingHUD == null)
            {
                EnsureRecordingHUD();
            }

            if (recordingHUD != null)
            {
                recordingHUD.SetViewfinderVisible(equipped);
            }
            else if (cameraHUDGroup != null)
            {
                cameraHUDGroup.alpha = equipped ? 1f : 0f;
                cameraHUDGroup.blocksRaycasts = false;
                cameraHUDGroup.interactable = false;
            }

            if (VHSCameraEffect.Instance != null)
            {
                VHSCameraEffect.Instance.SetCameraMode(equipped);
            }

            if (equipped)
            {
                UpdateHUD();
            }
            else if (IsNightVisionActive)
            {
                SetNightVision(false);
            }

            OnCameraToggled?.Invoke(equipped);
            NotifyBatteryIfNeeded(force: true);
        }

        public void SetNightVision(bool active)
        {
            if (active && !IsCameraEquipped && allowFreeToggle)
            {
                SetCameraEquipped(true);
            }
            bool nextState = active && IsCameraEquipped && currentBattery > minBatteryFloor + 0.001f;
            if (IsNightVisionActive == nextState) return;

            IsNightVisionActive = nextState;
            OnNightVisionToggled?.Invoke(IsNightVisionActive);
        }

        public void TriggerGlitchSpike(float intensity, float duration)
        {
            if (VHSCameraEffect.Instance != null)
            {
                VHSCameraEffect.Instance.TriggerGlitchSpike(intensity, duration);
            }
        }

        public void SetRecordingState(bool recording)
        {
            IsRecording = recording;
            OnRecordingStateChanged?.Invoke(IsRecording);
        }

        public void RechargeBattery(float amount = 1f)
        {
            currentBattery = Mathf.Clamp01(currentBattery + amount);
            NotifyBatteryIfNeeded(force: true);
        }

        public void LockToggle(bool allow)
        {
            allowFreeToggle = allow;
        }

        private void HandleZoom()
        {
            float scroll = MUUKIAInput.GetZoomDelta();
            if (Mathf.Abs(scroll) > 0.001f)
            {
                targetFOV -= scroll * zoomSpeed;
                targetFOV = Mathf.Clamp(targetFOV, maxZoomFOV, normalFOV);
            }

            if (targetCamera != null)
            {
                float breath = Mathf.Sin(Time.time * 1.15f) * focusBreathingAmplitude * (0.35f + ZoomNormalized * 0.65f);
                targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, targetFOV + breath, Time.deltaTime * 10f);
                currentFOV = targetCamera.fieldOfView;
            }
        }

        private bool SyncFPArmsAnimator(bool equipped)
        {
            if (fpArmsAnimator == null || fpArmsAnimator.runtimeAnimatorController == null) return false;
            if (!fpArmsAnimator.isActiveAndEnabled || !fpArmsAnimator.isInitialized) return false;
            fpArmsAnimator.SetBool(HashEquipCamera, equipped);
            return true;
        }

        private System.Collections.IEnumerator AnimateFPArmsTransitionRoutine(bool equip)
        {
            float dur = Mathf.Max(0.10f, transitionDuration);
            Vector3 stowed = baseFPArmsLocalPos + new Vector3(0f, -0.22f, -0.10f);
            Vector3 raised = baseFPArmsLocalPos;
            Vector3 from = equip ? stowed : raised;
            Vector3 to = equip ? raised : stowed;

            if (equip) fpArmsRoot.SetActive(true);
            bool animSynced = SyncFPArmsAnimator(equip);
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                if (!animSynced) animSynced = SyncFPArmsAnimator(equip);
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / dur));
                fpArmsRoot.transform.localPosition = Vector3.Lerp(from, to, k);
                yield return null;
            }
            fpArmsRoot.transform.localPosition = to;
            if (!equip) fpArmsRoot.SetActive(false);
            fpTransitionRoutine = null;
        }

        private void UpdateHandheldShakeAndBreathing()
        {
            if (fpArmsRoot == null || !fpArmsBaseCached) return;

            float t = Time.time * handheldSwayFrequency;
            float dx = (Mathf.PerlinNoise(t, 0.3f) - 0.5f) * 2f * handheldSwayAmplitude;
            float dy = (Mathf.PerlinNoise(0.7f, t * 1.1f) - 0.5f) * 2f * handheldSwayAmplitude;
            fpArmsRoot.transform.localPosition = baseFPArmsLocalPos + new Vector3(dx, dy, 0f);
        }

        private void UpdateBattery()
        {
            if (!IsRecording && !IsNightVisionActive) return;

            float rate = (IsRecording ? batteryDrainPerMinute : 0f) + (IsNightVisionActive ? nightVisionExtraDrainPerMinute : 0f);
            float drainPerSecond = rate / 60f;
            currentBattery = Mathf.Max(minBatteryFloor, currentBattery - drainPerSecond * Time.deltaTime);

            if (IsNightVisionActive && currentBattery <= minBatteryFloor + 0.001f)
            {
                SetNightVision(false);
            }

            NotifyBatteryIfNeeded(force: false);
        }

        private void NotifyBatteryIfNeeded(bool force)
        {
            if (force || Mathf.Abs(currentBattery - lastNotifiedBattery) >= 0.005f)
            {
                lastNotifiedBattery = currentBattery;
                OnBatteryChanged?.Invoke(currentBattery);
            }
        }

        private void UpdateHUD()
        {
            if (IsRecording)
            {
                recordingSeconds += Time.deltaTime;
            }

            float zoomRatio = CurrentZoomRatio;
            float zoomNorm = ZoomNormalized;

            if (recordingHUD != null)
            {
                Vector2 move = MUUKIAInput.GetMoveVector();
                bool isRunning = MUUKIAInput.IsSprintPressed();
                float moveInput = Mathf.Clamp01(move.magnitude);
                float audioActivity = Mathf.Clamp01(moveInput * (isRunning && moveInput > 0.1f ? 0.85f : 0.35f));

                recordingHUD.UpdateTelemetry(
                    recordingSeconds,
                    IsRecording,
                    zoomRatio,
                    zoomNorm,
                    currentBattery,
                    IsAimingAtSupernatural,
                    audioActivity
                );
                return;
            }

            // Fallback directo si el visor se configuró manualmente sin CameraRecordingHUD
            int hrs = (int)(recordingSeconds / 3600);
            int mins = (int)((recordingSeconds % 3600) / 60);
            int secs = (int)(recordingSeconds % 60);
            string timeStr = string.Format("SP {0:00}:{1:00}:{2:00}", hrs, mins, secs);

            if (timecodeTextTMP != null) timecodeTextTMP.text = timeStr;
            if (timecodeTextLegacy != null) timecodeTextLegacy.text = timeStr;

            string zoomStr = string.Format("{0:0.0}X", zoomRatio);
            if (zoomLevelTextTMP != null) zoomLevelTextTMP.text = zoomStr;
            if (zoomLevelTextLegacy != null) zoomLevelTextLegacy.text = zoomStr;

            blinkTimer += Time.deltaTime;
            if (recIndicatorDot != null)
            {
                recIndicatorDot.enabled = !IsRecording || (blinkTimer % 1.0f) < 0.65f;
            }
        }

        private void CheckSupernaturalRaycast()
        {
            if (targetCamera == null) return;

            Ray ray = targetCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit hit;

            bool detected = false;
            if (Physics.Raycast(ray, out hit, maxDetectionDistance, supernaturalLayers, QueryTriggerInteraction.Collide))
            {
                SupernaturalTarget target = hit.collider.GetComponent<SupernaturalTarget>();
                if (target == null) target = hit.collider.GetComponentInParent<SupernaturalTarget>();

                if (target != null && target.IsActiveTarget)
                {
                    detected = true;
                    if (!IsAimingAtSupernatural)
                    {
                        IsAimingAtSupernatural = true;
                        if (VHSCameraEffect.Instance != null)
                        {
                            VHSCameraEffect.Instance.TriggerGlitchSpike(0.75f, 0.8f);
                        }
                        if (recordingHUD != null)
                        {
                            recordingHUD.TriggerInterferenceFlash(0.9f);
                        }
                        if (staticGlitchAlert != null) staticGlitchAlert.SetActive(true);
                        OnSupernaturalDetected?.Invoke(target.TargetId);
                        target.NotifyObserved();
                    }
                }
            }

            if (!detected && IsAimingAtSupernatural)
            {
                IsAimingAtSupernatural = false;
                if (staticGlitchAlert != null) staticGlitchAlert.SetActive(false);
            }
        }
    }
}
