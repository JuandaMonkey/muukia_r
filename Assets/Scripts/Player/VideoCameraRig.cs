using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// Sistema de cámara de video de Gustavo Martínez.
    /// Permite equipar la videocámara analógica, pausar/reanudar grabación, hacer zoom óptico,
    /// detectar presencias paranormales a través del visor y activar distorsiones VHS.
    /// </summary>
    public class VideoCameraRig : MonoBehaviour
    {
        public static VideoCameraRig Instance { get; private set; }

        [Header("Cámara y Óptica")]
        [SerializeField] private UnityEngine.Camera targetCamera;
        [SerializeField] private float normalFOV = 60f;
        [SerializeField] private float maxZoomFOV = 22f;
        [SerializeField] private float zoomSpeed = 40f;

        [Header("Controles")]
        [SerializeField] private KeyCode toggleKey = KeyCode.C;
        [SerializeField] private KeyCode toggleRecordingKey = KeyCode.R;
        [SerializeField] private bool allowFreeToggle = true;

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
        [SerializeField] [Range(0f, 1f)] private float minBatteryFloor = 0.05f;

        [Header("Detección Paranormal")]
        [SerializeField] private LayerMask supernaturalLayers = ~0;
        [SerializeField] private float maxDetectionDistance = 60f;

        public bool IsCameraEquipped { get; private set; }
        public bool IsRecording { get; private set; } = true;
        public bool IsAimingAtSupernatural { get; private set; }
        public bool AllowFreeToggle => allowFreeToggle;
        public float RecordingSeconds => recordingSeconds;
        public float BatteryPercentage => currentBattery;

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
        public event Action<bool> OnRecordingStateChanged;
        public event Action<string> OnSupernaturalDetected;

        private float currentFOV;
        private float targetFOV;
        private float recordingSeconds = 868f; // 00:14:28
        private float currentBattery = 0.85f;
        private float blinkTimer = 0f;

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

            currentFOV = normalFOV;
            targetFOV = normalFOV;
            currentBattery = Mathf.Clamp01(initialBattery);
            IsRecording = true;
        }

        private void Start()
        {
            EnsureRecordingHUD();
            SetCameraEquipped(IsCameraEquipped);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            if (DocumentViewerUI.Instance != null && DocumentViewerUI.Instance.IsReading) return;

            if (allowFreeToggle && (Input.GetKeyDown(toggleKey) || Input.GetMouseButtonDown(1)))
            {
                SetCameraEquipped(!IsCameraEquipped);
            }

            if (IsCameraEquipped)
            {
                if (Input.GetKeyDown(toggleRecordingKey))
                {
                    SetRecordingState(!IsRecording);
                }

                HandleZoom();
                UpdateBattery();
                UpdateHUD();
                CheckSupernaturalRaycast();
            }
            else
            {
                // Regresar suavemente al FOV normal
                if (targetCamera != null && Mathf.Abs(targetCamera.fieldOfView - normalFOV) > 0.05f)
                {
                    targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, normalFOV, Time.deltaTime * 8f);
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

            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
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
            IsCameraEquipped = equipped;
            targetFOV = equipped ? 45f : normalFOV;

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

            OnCameraToggled?.Invoke(equipped);
        }

        public void SetRecordingState(bool recording)
        {
            IsRecording = recording;
            OnRecordingStateChanged?.Invoke(IsRecording);
        }

        public void RechargeBattery(float amount = 1f)
        {
            currentBattery = Mathf.Clamp01(currentBattery + amount);
        }

        public void LockToggle(bool allow)
        {
            allowFreeToggle = allow;
        }

        private void HandleZoom()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                targetFOV -= scroll * zoomSpeed;
                targetFOV = Mathf.Clamp(targetFOV, maxZoomFOV, normalFOV);
            }

            // Soporte adicional por teclado (+ / -) para portátiles o trackpads
            if (Input.GetKey(KeyCode.Equals) || Input.GetKey(KeyCode.KeypadPlus))
            {
                targetFOV = Mathf.Clamp(targetFOV - zoomSpeed * 0.65f * Time.deltaTime, maxZoomFOV, normalFOV);
            }
            else if (Input.GetKey(KeyCode.Minus) || Input.GetKey(KeyCode.KeypadMinus))
            {
                targetFOV = Mathf.Clamp(targetFOV + zoomSpeed * 0.65f * Time.deltaTime, maxZoomFOV, normalFOV);
            }

            if (targetCamera != null)
            {
                targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, targetFOV, Time.deltaTime * 10f);
                currentFOV = targetCamera.fieldOfView;
            }
        }

        private void UpdateBattery()
        {
            if (!IsRecording) return;

            float drainPerSecond = batteryDrainPerMinute / 60f;
            currentBattery = Mathf.Max(minBatteryFloor, currentBattery - drainPerSecond * Time.deltaTime);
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
                float moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).magnitude;
                bool isRunning = Input.GetKey(KeyCode.LeftShift) && moveInput > 0.1f;
                float audioActivity = Mathf.Clamp01(moveInput * (isRunning ? 0.85f : 0.35f));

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
