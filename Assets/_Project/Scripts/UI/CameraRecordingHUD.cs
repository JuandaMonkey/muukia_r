using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUUKIA
{
    /// <summary>
    /// HUD procedimental y configurable de cámara de grabación analógica (VHS-C / MiniDV 2002) para MUUKIA.
    /// Construye automáticamente el visor completo si no se asignan elementos en el Inspector:
    /// esquinas de encuadre, retícula central de enfoque, punto parpadeante REC/STBY, batería segmentada,
    /// fecha y código de tiempo en vivo (HH:MM:SS:FF), medidor de audio VU, barra de zoom óptico,
    /// líneas de escaneo CRT y alerta de interferencia paranormal.
    /// </summary>
    public class CameraRecordingHUD : MonoBehaviour
    {
        public static CameraRecordingHUD Instance { get; private set; }

        [Header("Contenedor Principal del Visor")]
        [SerializeField] private CanvasGroup viewfinderCanvasGroup;
        [SerializeField] private RectTransform viewfinderRoot;

        [Header("Estado de Grabación (Superior Izquierda)")]
        [SerializeField] private Image recIndicatorDot;
        [SerializeField] private Text recStatusTextLegacy;
        [SerializeField] private TMP_Text recStatusTextTMP;
        [SerializeField] private Text tapeModeTextLegacy;

        [Header("Batería, Fecha y Timecode (Superior Derecha)")]
        [SerializeField] private Image[] batterySegmentImages;
        [SerializeField] private Text batteryPercentTextLegacy;
        [SerializeField] private Text dateStampTextLegacy;
        [SerializeField] private Text timecodeTextLegacy;
        [SerializeField] private TMP_Text timecodeTextTMP;
        [SerializeField] private string cameraDateStamp = "19 NOV 2002";

        [Header("Zoom Óptico (Inferior Derecha)")]
        [SerializeField] private Image zoomBarFillImage;
        [SerializeField] private Text zoomLevelTextLegacy;
        [SerializeField] private TMP_Text zoomLevelTextTMP;

        [Header("Telemetría y Medidor de Audio VU (Inferior Izquierda)")]
        [SerializeField] private Text telemetryTextLegacy;
        [SerializeField] private Image[] audioMeterBars;

        [Header("Retícula de Enfoque y Alerta Paranormal")]
        [SerializeField] private RectTransform centerFocusFrame;
        [SerializeField] private Image[] focusBracketImages;
        [SerializeField] private GameObject staticGlitchAlert;
        [SerializeField] private CanvasGroup glitchAlertGroup;
        [SerializeField] private RawImage scanlineOverlay;
        [SerializeField] private Image viewfinderVignette;

        [Header("Sugerencia cuando la Cámara está Guardada")]
        [SerializeField] private bool showInactiveHint = true;
        [SerializeField] private CanvasGroup inactiveHintGroup;
        [SerializeField] private Text inactiveHintTextLegacy;
        [SerializeField] private Text controlsHintTextLegacy;

        [Header("Transiciones y Estilo")]
        [SerializeField] private float hudFadeSpeed = 10f;
        [SerializeField] private Color hudPrimaryColor = new Color(0.94f, 0.96f, 0.92f, 0.90f);
        [SerializeField] private Color recActiveColor = new Color(0.95f, 0.16f, 0.14f, 1f);
        [SerializeField] private Color standbyColor = new Color(0.75f, 0.75f, 0.72f, 0.75f);
        [SerializeField] private Color alertColor = new Color(1f, 0.22f, 0.18f, 0.95f);

        private VideoCameraRig linkedRig;
        private bool isVisible = false;
        private float targetAlpha = 0f;
        private float blinkTimer = 0f;
        private float interferenceFlashTimer = 0f;
        private float currentAudioLevel = 0.15f;

        private static Sprite solidWhiteSprite;
        private static Sprite circleDotSprite;
        private static Sprite lensVignetteSprite;
        private static Texture2D scanlineTexture;

        public CanvasGroup ViewfinderCanvasGroup => viewfinderCanvasGroup;
        public Image RecIndicatorDot => recIndicatorDot;
        public Text TimecodeTextLegacy => timecodeTextLegacy;
        public Text ZoomLevelTextLegacy => zoomLevelTextLegacy;
        public GameObject StaticGlitchAlert => staticGlitchAlert;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this)
            {
                Destroy(this);
                return;
            }

            EnsureViewfinderUI();
            SetViewfinderVisible(false, true);
        }

        private void Start()
        {
            if (linkedRig == null)
            {
                linkedRig = FindAnyObjectByType<VideoCameraRig>();
            }
            GameSettings.Changed += RefreshLocalizedLabels;
            RefreshLocalizedLabels();
        }

        private void OnDestroy()
        {
            GameSettings.Changed -= RefreshLocalizedLabels;
            if (Instance == this) Instance = null;
        }

        private void RefreshLocalizedLabels()
        {
            if (controlsHintTextLegacy != null)
            {
                controlsHintTextLegacy.text = TextLookup.Resolve("ui.cam.controls", null, "[F] IR · [RUEDA] ZOOM · [R] REC · [C] SALIR");
            }
            if (inactiveHintTextLegacy != null)
            {
                inactiveHintTextLegacy.text = TextLookup.Resolve("ui.cam.toggle_hint", null, "[C] VIDEOCÁMARA");
            }
        }

        private void Update()
        {
            // Transición suave del visor completo
            if (viewfinderCanvasGroup != null)
            {
                viewfinderCanvasGroup.alpha = Mathf.MoveTowards(
                    viewfinderCanvasGroup.alpha,
                    targetAlpha,
                    hudFadeSpeed * Time.unscaledDeltaTime
                );
            }

            // Control de la sugerencia discreta cuando la cámara está guardada
            UpdateInactiveHint();

            // Efecto temporal de interferencia
            if (interferenceFlashTimer > 0f)
            {
                interferenceFlashTimer -= Time.unscaledDeltaTime;
            }

            if (linkedRig != null && linkedRig.IsCameraEquipped)
            {
                bool ir = linkedRig.IsNightVisionActive;
                if (tapeModeTextLegacy != null)
                {
                    tapeModeTextLegacy.text = ir ? "SP · IR ON" : "SP · 16:9";
                    tapeModeTextLegacy.color = ir ? new Color(0.45f, 1.0f, 0.55f, 0.95f) : hudPrimaryColor;
                }
                if (viewfinderVignette != null)
                {
                    viewfinderVignette.color = ir ? new Color(0.14f, 0.44f, 0.20f, 0.28f) : new Color(0f, 0f, 0f, 0.38f);
                }
            }

            // Desplazamiento sutil de las líneas CRT cuando el visor es visible
            if (scanlineOverlay != null && viewfinderCanvasGroup != null && viewfinderCanvasGroup.alpha > 0.01f)
            {
                Rect uv = scanlineOverlay.uvRect;
                uv.y = (uv.y + Time.unscaledDeltaTime * 0.12f) % 1f;
                scanlineOverlay.uvRect = uv;
            }
        }

        public void BindToRig(VideoCameraRig rig)
        {
            linkedRig = rig;
        }

        public void SetViewfinderVisible(bool visible, bool instant = false)
        {
            isVisible = visible;
            targetAlpha = visible ? 1f : 0f;

            if (viewfinderCanvasGroup != null)
            {
                viewfinderCanvasGroup.blocksRaycasts = false;
                viewfinderCanvasGroup.interactable = false;

                if (instant)
                {
                    viewfinderCanvasGroup.alpha = targetAlpha;
                }
            }

            if (!visible && staticGlitchAlert != null)
            {
                staticGlitchAlert.SetActive(false);
            }
        }

        public void TriggerInterferenceFlash(float duration = 0.7f)
        {
            interferenceFlashTimer = Mathf.Max(interferenceFlashTimer, duration);
        }

        /// <summary>
        /// Actualiza todos los indicadores del visor en tiempo real desde VideoCameraRig.
        /// </summary>
        public void UpdateTelemetry(
            float recordingSeconds,
            bool isRecording,
            float zoomRatio,
            float zoomNormalized,
            float batteryNormalized,
            bool isSupernaturalAlert,
            float audioActivity)
        {
            blinkTimer += Time.deltaTime;

            // 1. Punto REC y etiqueta REC / STBY
            if (recIndicatorDot != null)
            {
                if (isRecording)
                {
                    recIndicatorDot.color = recActiveColor;
                    recIndicatorDot.enabled = (blinkTimer % 1.0f) < 0.65f;
                }
                else
                {
                    recIndicatorDot.color = standbyColor;
                    recIndicatorDot.enabled = true;
                }
            }

            string recLabel = isRecording ? "REC" : "STBY";
            Color statusColor = isRecording ? hudPrimaryColor : standbyColor;
            if (recStatusTextLegacy != null)
            {
                recStatusTextLegacy.text = recLabel;
                recStatusTextLegacy.color = statusColor;
            }
            if (recStatusTextTMP != null)
            {
                recStatusTextTMP.text = recLabel;
                recStatusTextTMP.color = statusColor;
            }

            // 2. Código de tiempo HH:MM:SS:FF y fecha
            int hrs = (int)(recordingSeconds / 3600f);
            int mins = (int)((recordingSeconds % 3600f) / 60f);
            int secs = (int)(recordingSeconds % 60f);
            int frames = (int)((recordingSeconds - Mathf.Floor(recordingSeconds)) * 30f);

            string timecodeStr = string.Format("SP {0:00}:{1:00}:{2:00}:{3:00}", hrs, mins, secs, frames);
            if (timecodeTextLegacy != null) timecodeTextLegacy.text = timecodeStr;
            if (timecodeTextTMP != null) timecodeTextTMP.text = timecodeStr;

            if (dateStampTextLegacy != null)
            {
                dateStampTextLegacy.text = cameraDateStamp;
            }

            // 3. Batería segmentada (4 barras)
            float bat = Mathf.Clamp01(batteryNormalized);
            int batPercent = Mathf.RoundToInt(bat * 100f);
            bool lowBattery = bat <= 0.20f;
            bool mediumBattery = bat <= 0.40f && !lowBattery;
            bool blinkLow = !lowBattery || ((blinkTimer % 0.6f) < 0.35f);

            Color batteryColor = lowBattery
                ? alertColor
                : (mediumBattery ? new Color(0.95f, 0.72f, 0.22f, 0.95f) : hudPrimaryColor);

            if (batteryPercentTextLegacy != null)
            {
                batteryPercentTextLegacy.text = $"{batPercent}%";
                batteryPercentTextLegacy.color = blinkLow ? batteryColor : new Color(batteryColor.r, batteryColor.g, batteryColor.b, 0.25f);
            }

            if (batterySegmentImages != null && batterySegmentImages.Length > 0)
            {
                int total = batterySegmentImages.Length;
                for (int i = 0; i < total; i++)
                {
                    if (batterySegmentImages[i] == null) continue;
                    float threshold = (i + 0.15f) / total;
                    bool lit = bat >= threshold;
                    batterySegmentImages[i].enabled = lit && blinkLow;
                    batterySegmentImages[i].color = batteryColor;
                }
            }

            // 4. Zoom óptico (barra + multiplicador)
            string zoomStr = string.Format("{0:0.0}X ZOOM", zoomRatio);
            if (zoomLevelTextLegacy != null) zoomLevelTextLegacy.text = zoomStr;
            if (zoomLevelTextTMP != null) zoomLevelTextTMP.text = zoomStr;

            if (zoomBarFillImage != null)
            {
                zoomBarFillImage.fillAmount = Mathf.Clamp01(zoomNormalized);
            }

            // 5. Retícula central de enfoque (se ajusta sutilmente con el zoom y alerta)
            bool alertActive = isSupernaturalAlert || interferenceFlashTimer > 0f;

            if (centerFocusFrame != null)
            {
                float scaleFactor = Mathf.Lerp(1.0f, 0.76f, Mathf.Clamp01(zoomNormalized));
                if (alertActive)
                {
                    float jitter = (Mathf.PerlinNoise(Time.unscaledTime * 35f, 1.3f) - 0.5f) * 0.06f;
                    scaleFactor += jitter;
                }
                centerFocusFrame.localScale = Vector3.one * scaleFactor;
            }

            if (focusBracketImages != null)
            {
                Color bracketCol = alertActive
                    ? Color.Lerp(alertColor, hudPrimaryColor, (Mathf.Sin(Time.unscaledTime * 20f) + 1f) * 0.35f)
                    : new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.55f);

                for (int i = 0; i < focusBracketImages.Length; i++)
                {
                    if (focusBracketImages[i] != null)
                    {
                        focusBracketImages[i].color = bracketCol;
                    }
                }
            }

            // 6. Alerta de interferencia paranormal
            if (staticGlitchAlert != null)
            {
                staticGlitchAlert.SetActive(alertActive);
                if (alertActive && glitchAlertGroup != null)
                {
                    float flash = (Mathf.Sin(Time.unscaledTime * 18f) + 1f) * 0.5f;
                    glitchAlertGroup.alpha = Mathf.Lerp(0.45f, 1.0f, flash);
                }
            }

            // 7. Medidor de audio VU reactivo
            UpdateAudioMeter(audioActivity, alertActive);

            // 8. Telemetría óptica dinámica (exposición simulada al hacer zoom)
            if (telemetryTextLegacy != null)
            {
                float fStop = Mathf.Lerp(2.0f, 3.8f, Mathf.Clamp01(zoomNormalized));
                string recStateTag = alertActive ? "ERR" : "AWB";
                telemetryTextLegacy.text = string.Format("F{0:0.0}  1/60  {1}  MIC", fStop, recStateTag);
                telemetryTextLegacy.color = alertActive ? alertColor : new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.80f);
            }
        }

        private void UpdateAudioMeter(float activity, bool alertActive)
        {
            if (audioMeterBars == null || audioMeterBars.Length == 0) return;

            float baseNoise = Mathf.PerlinNoise(Time.unscaledTime * 9f, 4.2f) * 0.25f;
            float targetLevel = Mathf.Clamp01(0.12f + baseNoise + activity * 0.55f + (alertActive ? 0.55f : 0f));
            currentAudioLevel = Mathf.Lerp(currentAudioLevel, targetLevel, Time.unscaledDeltaTime * 14f);

            int total = audioMeterBars.Length;
            for (int i = 0; i < total; i++)
            {
                if (audioMeterBars[i] == null) continue;

                float barThreshold = (float)(i + 1) / total;
                bool active = currentAudioLevel >= (barThreshold - 0.08f);

                Color litColor;
                if (i >= total - 2) litColor = new Color(0.95f, 0.20f, 0.16f, 0.92f);      // Pico rojo
                else if (i >= total - 4) litColor = new Color(0.94f, 0.76f, 0.22f, 0.90f); // Medio ámbar
                else litColor = new Color(0.38f, 0.82f, 0.44f, 0.88f);                     // Base verde

                audioMeterBars[i].color = active
                    ? litColor
                    : new Color(0.22f, 0.24f, 0.22f, 0.30f);
            }
        }

        private void UpdateInactiveHint()
        {
            if (inactiveHintGroup == null) return;

            bool dialogueActive = DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive;
            bool docReading = DocumentViewerUI.Instance != null && DocumentViewerUI.Instance.IsReading;
            bool paused = Time.timeScale == 0f;
            if (linkedRig == null)
            {
                linkedRig = FindAnyObjectByType<VideoCameraRig>();
            }
            bool rigAllowsToggle = linkedRig != null && linkedRig.AllowFreeToggle;

            bool shouldShow = showInactiveHint && !isVisible && !dialogueActive && !docReading && !paused && rigAllowsToggle;
            float targetHintAlpha = shouldShow ? 0.72f : 0f;
            inactiveHintGroup.alpha = Mathf.MoveTowards(inactiveHintGroup.alpha, targetHintAlpha, 4f * Time.unscaledDeltaTime);
        }

        #region Construcción Procedimental del HUD de Videocámara

        public void EnsureViewfinderUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                canvas = GetComponent<Canvas>();
            }
            if (canvas == null) return;

            Font uiFont = GetUIFont();
            Sprite whiteSp = GetOrCreateWhiteSprite();

            // Si ya existe un contenedor raíz de visor, usarlo; si no, crearlo
            if (viewfinderRoot == null)
            {
                Transform existing = transform.Find("Camera_Viewfinder_HUD");
                if (existing != null)
                {
                    viewfinderRoot = existing as RectTransform;
                    viewfinderCanvasGroup = existing.GetComponent<CanvasGroup>();
                    if (viewfinderCanvasGroup == null) viewfinderCanvasGroup = existing.gameObject.AddComponent<CanvasGroup>();
                }
                else if (gameObject.name == "Camera_Viewfinder_HUD")
                {
                    viewfinderRoot = GetComponent<RectTransform>();
                    viewfinderCanvasGroup = GetComponent<CanvasGroup>();
                    if (viewfinderCanvasGroup == null) viewfinderCanvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
                else
                {
                    GameObject rootGO = CreateRectObject("Camera_Viewfinder_HUD", transform, Vector2.zero, Vector2.one);
                    viewfinderRoot = rootGO.GetComponent<RectTransform>();
                    viewfinderCanvasGroup = rootGO.AddComponent<CanvasGroup>();

                    // Colocar justo detrás de la barra de vida y prompts, pero sobre la viñeta de daño
                    Transform damageVig = transform.Find("DamageVignette");
                    int targetIndex = damageVig != null ? damageVig.GetSiblingIndex() + 1 : 0;
                    rootGO.transform.SetSiblingIndex(targetIndex);
                }
            }

            if (viewfinderCanvasGroup == null && viewfinderRoot != null)
            {
                viewfinderCanvasGroup = viewfinderRoot.GetComponent<CanvasGroup>();
                if (viewfinderCanvasGroup == null) viewfinderCanvasGroup = viewfinderRoot.gameObject.AddComponent<CanvasGroup>();
            }

            viewfinderCanvasGroup.blocksRaycasts = false;
            viewfinderCanvasGroup.interactable = false;

            // Si la escena ya tenía textos antiguos simples sin nuestros elementos detallados, limpiar o completar
            // 1. Capa de Scanlines CRT y viñeta óptica
            if (scanlineOverlay == null)
            {
                Transform existingScan = viewfinderRoot.Find("ScanlineOverlay");
                if (existingScan != null)
                {
                    scanlineOverlay = existingScan.GetComponent<RawImage>();
                }
                else
                {
                    GameObject scanGO = CreateRectObject("ScanlineOverlay", viewfinderRoot, Vector2.zero, Vector2.one);
                    scanGO.transform.SetAsFirstSibling();
                    scanlineOverlay = scanGO.AddComponent<RawImage>();
                    scanlineOverlay.uvRect = new Rect(0f, 0f, 1f, 90f);
                    scanlineOverlay.color = new Color(1f, 1f, 1f, 0.14f);
                    scanlineOverlay.raycastTarget = false;
                }
            }
            if (scanlineOverlay != null && scanlineOverlay.texture == null)
            {
                scanlineOverlay.texture = GetOrCreateScanlineTexture();
            }

            if (viewfinderVignette == null)
            {
                Transform existingVig = viewfinderRoot.Find("ViewfinderVignette");
                if (existingVig != null)
                {
                    viewfinderVignette = existingVig.GetComponent<Image>();
                }
                else
                {
                    GameObject vigGO = CreateRectObject("ViewfinderVignette", viewfinderRoot, Vector2.zero, Vector2.one);
                    vigGO.transform.SetAsFirstSibling();
                    viewfinderVignette = vigGO.AddComponent<Image>();
                    viewfinderVignette.color = new Color(0.02f, 0.03f, 0.02f, 0.62f);
                    viewfinderVignette.raycastTarget = false;
                }
            }
            if (viewfinderVignette != null && viewfinderVignette.sprite == null)
            {
                viewfinderVignette.sprite = GetOrCreateLensVignetteSprite();
            }

            // 2. Cuatro esquinas de encuadre (Viewfinder Brackets)
            if (viewfinderRoot.Find("CornerBrackets") == null)
            {
                GameObject bracketsRoot = CreateRectObject("CornerBrackets", viewfinderRoot, Vector2.zero, Vector2.one);
                CreateCornerBracket("Bracket_TL", bracketsRoot.transform, new Vector2(0.025f, 0.975f), new Vector2(0.025f, 0.975f), 1f, -1f, 0.045f, 0.0045f, whiteSp);
                CreateCornerBracket("Bracket_TR", bracketsRoot.transform, new Vector2(0.975f, 0.975f), new Vector2(0.975f, 0.975f), -1f, -1f, 0.045f, 0.0045f, whiteSp);
                CreateCornerBracket("Bracket_BL", bracketsRoot.transform, new Vector2(0.025f, 0.025f), new Vector2(0.025f, 0.025f), 1f, 1f, 0.045f, 0.0045f, whiteSp);
                CreateCornerBracket("Bracket_BR", bracketsRoot.transform, new Vector2(0.975f, 0.025f), new Vector2(0.975f, 0.025f), -1f, 1f, 0.045f, 0.0045f, whiteSp);
            }

            // 3. Retícula central de enfoque [ + ]
            if (centerFocusFrame == null)
            {
                Transform existingFocus = viewfinderRoot.Find("CenterFocusFrame");
                if (existingFocus != null)
                {
                    centerFocusFrame = existingFocus as RectTransform;
                    focusBracketImages = existingFocus.GetComponentsInChildren<Image>();
                }
                else
                {
                    GameObject focusGO = CreateRectObject("CenterFocusFrame", viewfinderRoot, new Vector2(0.42f, 0.40f), new Vector2(0.58f, 0.60f));
                    centerFocusFrame = focusGO.GetComponent<RectTransform>();

                    Image[] parts = new Image[8];
                    // Esquinas del cuadro de enfoque central
                    parts[0] = CreateBarImage("Focus_TL_H", focusGO.transform, new Vector2(0f, 0.96f), new Vector2(0.22f, 1f), hudPrimaryColor, whiteSp);
                    parts[1] = CreateBarImage("Focus_TL_V", focusGO.transform, new Vector2(0f, 0.78f), new Vector2(0.03f, 1f), hudPrimaryColor, whiteSp);

                    parts[2] = CreateBarImage("Focus_TR_H", focusGO.transform, new Vector2(0.78f, 0.96f), new Vector2(1f, 1f), hudPrimaryColor, whiteSp);
                    parts[3] = CreateBarImage("Focus_TR_V", focusGO.transform, new Vector2(0.97f, 0.78f), new Vector2(1f, 1f), hudPrimaryColor, whiteSp);

                    parts[4] = CreateBarImage("Focus_BL_H", focusGO.transform, new Vector2(0f, 0f), new Vector2(0.22f, 0.04f), hudPrimaryColor, whiteSp);
                    parts[5] = CreateBarImage("Focus_BL_V", focusGO.transform, new Vector2(0f, 0f), new Vector2(0.03f, 0.22f), hudPrimaryColor, whiteSp);

                    parts[6] = CreateBarImage("Focus_BR_H", focusGO.transform, new Vector2(0.78f, 0f), new Vector2(1f, 0.04f), hudPrimaryColor, whiteSp);
                    parts[7] = CreateBarImage("Focus_BR_V", focusGO.transform, new Vector2(0.97f, 0f), new Vector2(1f, 0.22f), hudPrimaryColor, whiteSp);

                    focusBracketImages = parts;
                }
            }

            // 4. Bloque Superior Izquierdo: ● REC + SP · VHS-C
            if (recIndicatorDot == null || recStatusTextLegacy == null)
            {
                GameObject recPanel = CreateRectObject("TopLeft_RecPanel", viewfinderRoot, new Vector2(0.048f, 0.855f), new Vector2(0.32f, 0.955f));

                if (recIndicatorDot == null)
                {
                    GameObject dotGO = CreateRectObject("RecDot", recPanel.transform, new Vector2(0f, 0.56f), new Vector2(0.095f, 0.92f));
                    AspectRatioFitter arf = dotGO.AddComponent<AspectRatioFitter>();
                    arf.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                    arf.aspectRatio = 1f;

                    recIndicatorDot = dotGO.AddComponent<Image>();
                    recIndicatorDot.sprite = GetOrCreateCircleSprite();
                    recIndicatorDot.color = recActiveColor;
                    recIndicatorDot.raycastTarget = false;
                    AddDropShadow(dotGO);
                }

                if (recStatusTextLegacy == null)
                {
                    recStatusTextLegacy = CreateBestFitText(
                        "RecStatusText",
                        recPanel.transform,
                        new Vector2(0.11f, 0.50f),
                        new Vector2(0.65f, 1.0f),
                        "REC",
                        uiFont,
                        TextAnchor.MiddleLeft,
                        hudPrimaryColor,
                        10,
                        28,
                        FontStyle.Bold
                    );
                }

                if (tapeModeTextLegacy == null)
                {
                    tapeModeTextLegacy = CreateBestFitText(
                        "TapeModeText",
                        recPanel.transform,
                        new Vector2(0f, 0.05f),
                        new Vector2(0.95f, 0.45f),
                        "VHS-C · HI-FI STEREO",
                        uiFont,
                        TextAnchor.MiddleLeft,
                        new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.72f),
                        8,
                        16,
                        FontStyle.Normal
                    );
                }
            }

            // 5. Bloque Superior Derecho: Batería segmentada + Fecha + Timecode
            if (timecodeTextLegacy == null || batterySegmentImages == null || batterySegmentImages.Length == 0)
            {
                GameObject topRightPanel = CreateRectObject("TopRight_InfoPanel", viewfinderRoot, new Vector2(0.62f, 0.825f), new Vector2(0.952f, 0.955f));

                // Contenedor de batería en la fila superior derecha
                if (batterySegmentImages == null || batterySegmentImages.Length == 0)
                {
                    GameObject batRow = CreateRectObject("BatteryRow", topRightPanel.transform, new Vector2(0.42f, 0.66f), new Vector2(1.0f, 1.0f));

                    batteryPercentTextLegacy = CreateBestFitText(
                        "BatteryPercent",
                        batRow.transform,
                        new Vector2(0f, 0f),
                        new Vector2(0.46f, 1f),
                        "85%",
                        uiFont,
                        TextAnchor.MiddleRight,
                        hudPrimaryColor,
                        9,
                        20,
                        FontStyle.Bold
                    );

                    // Marco de la batería
                    GameObject batBody = CreateRectObject("BatteryFrame", batRow.transform, new Vector2(0.50f, 0.14f), new Vector2(0.94f, 0.86f));
                    Image batBg = batBody.AddComponent<Image>();
                    batBg.sprite = whiteSp;
                    batBg.color = new Color(0.05f, 0.06f, 0.05f, 0.65f);
                    batBg.raycastTarget = false;

                    Outline batOutline = batBody.AddComponent<Outline>();
                    batOutline.effectColor = hudPrimaryColor;
                    batOutline.effectDistance = new Vector2(1.5f, -1.5f);

                    // Terminal positivo de la batería
                    CreateBarImage("BatteryNub", batRow.transform, new Vector2(0.945f, 0.34f), new Vector2(1.0f, 0.66f), hudPrimaryColor, whiteSp);

                    // 4 segmentos internos de carga
                    batterySegmentImages = new Image[4];
                    float pad = 0.07f;
                    float segW = (1f - pad * 5f) / 4f;
                    for (int i = 0; i < 4; i++)
                    {
                        float x0 = pad + i * (segW + pad);
                        float x1 = x0 + segW;
                        batterySegmentImages[i] = CreateBarImage(
                            $"BatSeg_{i}",
                            batBody.transform,
                            new Vector2(x0, 0.16f),
                            new Vector2(x1, 0.84f),
                            hudPrimaryColor,
                            whiteSp
                        );
                    }
                }

                // Fecha
                if (dateStampTextLegacy == null)
                {
                    dateStampTextLegacy = CreateBestFitText(
                        "DateStampText",
                        topRightPanel.transform,
                        new Vector2(0.10f, 0.34f),
                        new Vector2(1.0f, 0.64f),
                        cameraDateStamp,
                        uiFont,
                        TextAnchor.MiddleRight,
                        new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.85f),
                        9,
                        18,
                        FontStyle.Normal
                    );
                }

                // Timecode HH:MM:SS:FF
                if (timecodeTextLegacy == null)
                {
                    timecodeTextLegacy = CreateBestFitText(
                        "TimecodeText",
                        topRightPanel.transform,
                        new Vector2(0f, 0f),
                        new Vector2(1.0f, 0.34f),
                        "SP 00:14:28:00",
                        uiFont,
                        TextAnchor.MiddleRight,
                        hudPrimaryColor,
                        10,
                        22,
                        FontStyle.Bold
                    );
                }
            }

            // 6. Alerta Superior Central de Interferencia Paranormal
            if (staticGlitchAlert == null)
            {
                GameObject alertGO = CreateRectObject("StaticGlitchAlert", viewfinderRoot, new Vector2(0.29f, 0.875f), new Vector2(0.71f, 0.94f));
                Image alertBg = alertGO.AddComponent<Image>();
                alertBg.sprite = whiteSp;
                alertBg.color = new Color(0.32f, 0.04f, 0.04f, 0.78f);
                alertBg.raycastTarget = false;

                Outline alertOutline = alertGO.AddComponent<Outline>();
                alertOutline.effectColor = alertColor;
                alertOutline.effectDistance = new Vector2(1.2f, -1.2f);

                glitchAlertGroup = alertGO.AddComponent<CanvasGroup>();
                glitchAlertGroup.blocksRaycasts = false;
                glitchAlertGroup.interactable = false;

                CreateBestFitText(
                    "AlertLabel",
                    alertGO.transform,
                    new Vector2(0.04f, 0.08f),
                    new Vector2(0.96f, 0.92f),
                    "▲ INTERFERENCIA DETECTADA ▲",
                    uiFont,
                    TextAnchor.MiddleCenter,
                    new Color(1f, 0.88f, 0.85f, 1f),
                    9,
                    20,
                    FontStyle.Bold
                );

                staticGlitchAlert = alertGO;
                staticGlitchAlert.SetActive(false);
            }

            // 7. Bloque Inferior Izquierdo (sobre la barra de vida): Telemetría óptica + Medidor VU de Audio
            if (audioMeterBars == null || audioMeterBars.Length == 0)
            {
                GameObject bottomLeftPanel = CreateRectObject("BottomLeft_TelemetryPanel", viewfinderRoot, new Vector2(0.048f, 0.125f), new Vector2(0.34f, 0.205f));

                telemetryTextLegacy = CreateBestFitText(
                    "OpticalTelemetryText",
                    bottomLeftPanel.transform,
                    new Vector2(0f, 0.48f),
                    new Vector2(1f, 1f),
                    "F2.0  1/60  AWB  MIC",
                    uiFont,
                    TextAnchor.MiddleLeft,
                    new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.80f),
                    8,
                    16,
                    FontStyle.Normal
                );

                // Etiqueta "AUD" + 8 barras horizontales de medidor VU
                CreateBestFitText(
                    "AudioTag",
                    bottomLeftPanel.transform,
                    new Vector2(0f, 0.05f),
                    new Vector2(0.18f, 0.45f),
                    "AUD",
                    uiFont,
                    TextAnchor.MiddleLeft,
                    new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.72f),
                    8,
                    14,
                    FontStyle.Bold
                );

                GameObject vuContainer = CreateRectObject("AudioVUMeter", bottomLeftPanel.transform, new Vector2(0.20f, 0.12f), new Vector2(0.85f, 0.38f));
                int barCount = 10;
                audioMeterBars = new Image[barCount];
                float gap = 0.02f;
                float barW = (1f - gap * (barCount - 1)) / barCount;
                for (int i = 0; i < barCount; i++)
                {
                    float x0 = i * (barW + gap);
                    float x1 = x0 + barW;
                    audioMeterBars[i] = CreateBarImage(
                        $"VU_{i}",
                        vuContainer.transform,
                        new Vector2(x0, 0f),
                        new Vector2(x1, 1f),
                        new Color(0.22f, 0.24f, 0.22f, 0.30f),
                        whiteSp
                    );
                }
            }

            // 8. Bloque Inferior Derecho: Barra de Zoom Óptico (W [████░░] T) + Controles
            if (zoomBarFillImage == null || zoomLevelTextLegacy == null)
            {
                GameObject bottomRightPanel = CreateRectObject("BottomRight_ZoomPanel", viewfinderRoot, new Vector2(0.67f, 0.045f), new Vector2(0.952f, 0.155f));

                if (zoomLevelTextLegacy == null)
                {
                    zoomLevelTextLegacy = CreateBestFitText(
                        "ZoomReadoutText",
                        bottomRightPanel.transform,
                        new Vector2(0.10f, 0.60f),
                        new Vector2(1.0f, 1.0f),
                        "1.0X ZOOM",
                        uiFont,
                        TextAnchor.MiddleRight,
                        hudPrimaryColor,
                        10,
                        20,
                        FontStyle.Bold
                    );
                }

                if (zoomBarFillImage == null)
                {
                    GameObject zoomRow = CreateRectObject("ZoomBarRow", bottomRightPanel.transform, new Vector2(0.05f, 0.28f), new Vector2(1.0f, 0.56f));

                    CreateBestFitText("ZoomW", zoomRow.transform, new Vector2(0f, 0f), new Vector2(0.12f, 1f), "W", uiFont, TextAnchor.MiddleCenter, hudPrimaryColor, 8, 16, FontStyle.Bold);
                    CreateBestFitText("ZoomT", zoomRow.transform, new Vector2(0.88f, 0f), new Vector2(1f, 1f), "T", uiFont, TextAnchor.MiddleCenter, hudPrimaryColor, 8, 16, FontStyle.Bold);

                    GameObject trackGO = CreateRectObject("ZoomTrack", zoomRow.transform, new Vector2(0.14f, 0.26f), new Vector2(0.86f, 0.74f));
                    Image trackBg = trackGO.AddComponent<Image>();
                    trackBg.sprite = whiteSp;
                    trackBg.color = new Color(0.08f, 0.08f, 0.08f, 0.70f);
                    trackBg.raycastTarget = false;

                    Outline trackOutline = trackGO.AddComponent<Outline>();
                    trackOutline.effectColor = new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.65f);
                    trackOutline.effectDistance = new Vector2(1f, -1f);

                    GameObject fillGO = CreateRectObject("ZoomFill", trackGO.transform, Vector2.zero, Vector2.one);
                    zoomBarFillImage = fillGO.AddComponent<Image>();
                    zoomBarFillImage.sprite = whiteSp;
                    zoomBarFillImage.type = Image.Type.Filled;
                    zoomBarFillImage.fillMethod = Image.FillMethod.Horizontal;
                    zoomBarFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                    zoomBarFillImage.fillAmount = 0.35f;
                    zoomBarFillImage.color = hudPrimaryColor;
                    zoomBarFillImage.raycastTarget = false;
                }

                // Controles discretos del visor
                controlsHintTextLegacy = CreateBestFitText(
                    "CameraControlsHint",
                    bottomRightPanel.transform,
                    new Vector2(0f, 0f),
                    new Vector2(1f, 0.24f),
                    TextLookup.Resolve("ui.cam.controls", null, "[F] IR · [RUEDA] ZOOM · [R] REC · [C] SALIR"),
                    uiFont,
                    TextAnchor.MiddleRight,
                    new Color(hudPrimaryColor.r, hudPrimaryColor.g, hudPrimaryColor.b, 0.60f),
                    7,
                    13,
                    FontStyle.Normal
                );
            }

            // 9. Sugerencia discreta cuando la cámara está guardada (fuera de viewfinderRoot para que siga visible con cámara apagada)
            if (inactiveHintGroup == null)
            {
                Transform hintParent = viewfinderRoot.parent != null ? viewfinderRoot.parent : transform;
                Transform existingHint = hintParent.Find("CameraToggleHint");
                if (existingHint != null)
                {
                    inactiveHintGroup = existingHint.GetComponent<CanvasGroup>();
                    inactiveHintTextLegacy = existingHint.GetComponentInChildren<Text>();
                }
                else
                {
                    GameObject hintGO = CreateRectObject("CameraToggleHint", hintParent, new Vector2(0.72f, 0.045f), new Vector2(0.955f, 0.088f));
                    hintGO.transform.SetSiblingIndex(viewfinderRoot.GetSiblingIndex() + 1);
                    inactiveHintGroup = hintGO.AddComponent<CanvasGroup>();
                    inactiveHintGroup.blocksRaycasts = false;
                    inactiveHintGroup.interactable = false;
                    inactiveHintGroup.alpha = showInactiveHint ? 0.72f : 0f;

                    Image hintBg = hintGO.AddComponent<Image>();
                    hintBg.sprite = whiteSp;
                    hintBg.color = new Color(0.05f, 0.05f, 0.06f, 0.48f);
                    hintBg.raycastTarget = false;

                    inactiveHintTextLegacy = CreateBestFitText(
                        "HintText",
                        hintGO.transform,
                        new Vector2(0.06f, 0.10f),
                        new Vector2(0.94f, 0.90f),
                        TextLookup.Resolve("ui.cam.toggle_hint", null, "[C] VIDEOCÁMARA"),
                        uiFont,
                        TextAnchor.MiddleCenter,
                        new Color(0.92f, 0.92f, 0.88f, 0.92f),
                        8,
                        16,
                        FontStyle.Bold
                    );
                }
            }
        }

        private void CreateCornerBracket(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, float dirX, float dirY, float armLength, float thickness, Sprite whiteSp)
        {
            // Brazo horizontal
            Vector2 hMin = new Vector2(dirX > 0 ? anchorMin.x : anchorMin.x - armLength, dirY > 0 ? anchorMin.y : anchorMin.y - thickness);
            Vector2 hMax = new Vector2(dirX > 0 ? anchorMin.x + armLength : anchorMin.x, dirY > 0 ? anchorMin.y + thickness : anchorMin.y);
            Image hImg = CreateBarImage($"{name}_H", parent, hMin, hMax, hudPrimaryColor, whiteSp);
            AddDropShadow(hImg.gameObject);

            // Brazo vertical (proporción ajustada para aspecto 16:9 / 4:3)
            float vArm = armLength * 1.35f;
            float vThick = thickness * 0.70f;
            Vector2 vMin = new Vector2(dirX > 0 ? anchorMin.x : anchorMin.x - vThick, dirY > 0 ? anchorMin.y : anchorMin.y - vArm);
            Vector2 vMax = new Vector2(dirX > 0 ? anchorMin.x + vThick : anchorMin.x, dirY > 0 ? anchorMin.y + vArm : anchorMin.y);
            Image vImg = CreateBarImage($"{name}_V", parent, vMin, vMax, hudPrimaryColor, whiteSp);
            AddDropShadow(vImg.gameObject);
        }

        private static GameObject CreateRectObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private static Image CreateBarImage(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color, Sprite sprite)
        {
            GameObject go = CreateRectObject(name, parent, anchorMin, anchorMax);
            Image img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static Text CreateBestFitText(
            string name,
            Transform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            string initialText,
            Font font,
            TextAnchor alignment,
            Color color,
            int minSize,
            int maxSize,
            FontStyle style)
        {
            GameObject go = CreateRectObject(name, parent, anchorMin, anchorMax);
            Text txt = go.AddComponent<Text>();
            txt.font = font;
            txt.text = initialText;
            txt.alignment = alignment;
            txt.color = color;
            txt.fontStyle = style;
            txt.resizeTextForBestFit = true;
            txt.resizeTextMinSize = minSize;
            txt.resizeTextMaxSize = maxSize;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            AddDropShadow(go);
            return txt;
        }

        private static void AddDropShadow(GameObject go)
        {
            Shadow shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(1.2f, -1.2f);
        }

        private static Font GetUIFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private static Sprite GetOrCreateWhiteSprite()
        {
            if (solidWhiteSprite == null)
            {
                Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                Color[] pixels = new Color[16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
                tex.SetPixels(pixels);
                tex.Apply();
                solidWhiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
            }
            return solidWhiteSprite;
        }

        private static Sprite GetOrCreateCircleSprite()
        {
            if (circleDotSprite == null)
            {
                int size = 32;
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
                float radius = size * 0.45f;

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                        float alpha = 1f - Mathf.SmoothStep(radius - 1.5f, radius, d);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
                tex.Apply();
                circleDotSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            }
            return circleDotSprite;
        }

        private static Texture2D GetOrCreateScanlineTexture()
        {
            if (scanlineTexture == null)
            {
                scanlineTexture = new Texture2D(2, 4, TextureFormat.RGBA32, false);
                scanlineTexture.wrapMode = TextureWrapMode.Repeat;
                scanlineTexture.filterMode = FilterMode.Point;

                Color darkLine = new Color(0f, 0f, 0f, 0.65f);
                Color clearLine = new Color(0f, 0f, 0f, 0f);
                for (int x = 0; x < 2; x++)
                {
                    scanlineTexture.SetPixel(x, 0, darkLine);
                    scanlineTexture.SetPixel(x, 1, clearLine);
                    scanlineTexture.SetPixel(x, 2, clearLine);
                    scanlineTexture.SetPixel(x, 3, clearLine);
                }
                scanlineTexture.Apply();
            }
            return scanlineTexture;
        }

        private static Sprite GetOrCreateLensVignetteSprite()
        {
            if (lensVignetteSprite == null)
            {
                int size = 128;
                Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Clamp;
                Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
                float maxDist = size * 0.5f * 1.414f;

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), center) / maxDist;
                        float alpha = Mathf.SmoothStep(0.45f, 1.0f, dist);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
                tex.Apply();
                lensVignetteSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
            }
            return lensVignetteSprite;
        }

        #endregion
    }
}
