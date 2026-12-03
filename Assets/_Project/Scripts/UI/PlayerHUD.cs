using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM || true
using TMPro;
#endif
using MUUKIA;

/// <summary>
/// Controlador principal del HUD minimalista inspirado en Outlast 1 y estética survival horror retro de PS2.
/// Muestra con máxima claridad el consumo de estamina (doble barra con efecto fantasma de drenado),
/// respuesta dinámica a saltos/carreras, mira central discreta, indicaciones de interacción y viñeta de daño.
/// </summary>
public class PlayerHUD : MonoBehaviour
{
    [Header("Referencias a Sistemas del Jugador")]
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private PlayerPickup playerPickup;

    [Header("Mira Central (Crosshair)")]
    [SerializeField] private Image crosshairImage;
    [SerializeField] private Color crosshairNormalColor = new Color(0.85f, 0.85f, 0.85f, 0.35f);
    [SerializeField] private Color crosshairInteractColor = new Color(1f, 1f, 1f, 0.85f);

    [Header("Barra de Resistencia (Stamina)")]
    [SerializeField] private CanvasGroup staminaCanvasGroup;
    [SerializeField] private Image staminaFillImage;
    [SerializeField] private Image staminaGhostFillImage; // Barra de impacto/drenado
    [SerializeField] private float staminaFadeInSpeed = 10f;
    [SerializeField] private float staminaFadeOutSpeed = 2f;
    [SerializeField] private float staminaHideDelay = 1.2f;
    [SerializeField] private float ghostCatchupSpeed = 2.5f;

    [Header("Indicador de Interacción")]
    [SerializeField] private CanvasGroup promptCanvasGroup;
    [SerializeField] private Text promptTextLegacy;
    [SerializeField] private TMP_Text promptTextTMP;
    [SerializeField] private float promptFadeSpeed = 10f;

    [Header("Indicador de Salud (Vignette Outlast)")]
    [SerializeField] private CanvasGroup damageVignetteGroup;
    [SerializeField] private Image damageVignetteImage;
    [SerializeField] private Image healthFillImage = null;
    [SerializeField] private float maxVignetteAlpha = 0.75f;

    [Header("Barra de Salud (Deshabilitada en HUD diegético mínimo)")]
    [SerializeField] private bool showHealthBar = false;
    [SerializeField] private CanvasGroup healthCanvasGroup;
    [SerializeField] private Image healthGhostFillImage;
    [SerializeField] private Image healthFrameImage;
    [SerializeField] private Text healthLabelTextLegacy;
    [SerializeField] private TMP_Text healthLabelTextTMP;
    [SerializeField] private Text healthValueTextLegacy;
    [SerializeField] private TMP_Text healthValueTextTMP;
    [SerializeField] private float healthGhostCatchupSpeed = 1.6f;
    [SerializeField] private bool hideHealthWhenDialogueActive = true;
    [SerializeField] private Color healthFullColor = new Color(0.36f, 0.64f, 0.40f, 0.95f);
    [SerializeField] private Color healthWarningColor = new Color(0.86f, 0.62f, 0.22f, 0.95f);
    [SerializeField] private Color healthCriticalColor = new Color(0.84f, 0.16f, 0.14f, 0.95f);
    [SerializeField] private Color healthGhostColor = new Color(0.92f, 0.28f, 0.18f, 0.85f);

    [Header("Cámara de Grabación (Auto-Integración)")]
    [SerializeField] private bool autoEnsureRecordingCameraHUD = true;
    [SerializeField] private CameraRecordingHUD cameraRecordingHUD;

    [Header("Inventario y Notificaciones (Outlast Minimal)")]
    [SerializeField] private Text inventoryTextLegacy;
    [SerializeField] private TMP_Text inventoryTextTMP;
    [SerializeField] private Text notificationTextLegacy;
    [SerializeField] private TMP_Text notificationTextTMP;
    [SerializeField] private CanvasGroup notificationCanvasGroup;
    private float notificationTimer = 0f;

    private float staminaHideTimer;
    private float targetStaminaAlpha;
    private float targetPromptAlpha;
    private float displayedHealthFill = 1f;
    private float damageFlashTimer = 0f;
    private float healFlashTimer = 0f;

    private static Sprite solidWhiteSprite;
    private static Texture2D proceduralVignetteTexture;

    private void Awake()
    {
        FindPlayerReferences();
        EnsureUIElementsExist();
        EnsureRecordingCameraSystem();
        InitializeHUDState();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void Start()
    {
        UpdateHealthDisplay();
        if (playerHealth != null)
        {
            displayedHealthFill = playerHealth.HealthPercentage;
            if (healthGhostFillImage != null) healthGhostFillImage.fillAmount = displayedHealthFill;
        }
        UpdateStaminaDisplay(1f);
    }

    private void Update()
    {
        UpdateHealthBarAnimation();
        UpdateStaminaVisibility();
        UpdatePromptFade();
        UpdateDamageVignette();

        if (notificationTimer > 0f)
        {
            notificationTimer -= Time.deltaTime;
            if (notificationCanvasGroup != null) notificationCanvasGroup.alpha = Mathf.MoveTowards(notificationCanvasGroup.alpha, 1f, 5f * Time.deltaTime);
        }
        else
        {
            if (notificationCanvasGroup != null) notificationCanvasGroup.alpha = Mathf.MoveTowards(notificationCanvasGroup.alpha, 0f, 3f * Time.deltaTime);
        }
    }

    /// <summary>
    /// Vuelve a enlazar el HUD con el jugador (usado cuando el jugador se crea en tiempo de ejecución).
    /// </summary>
    public void RebindPlayer()
    {
        UnsubscribeEvents();

        playerStamina = null;
        playerHealth = null;
        playerInteraction = null;
        playerPickup = null;
        FindPlayerReferences();

        if (isActiveAndEnabled) SubscribeEvents();

        EnsureRecordingCameraSystem();
        UpdateHealthDisplay();
        if (playerHealth != null)
        {
            displayedHealthFill = playerHealth.HealthPercentage;
            if (healthGhostFillImage != null) healthGhostFillImage.fillAmount = displayedHealthFill;
        }
    }

    private void FindPlayerReferences()
    {
        if (playerStamina == null) playerStamina = FindAnyObjectByType<PlayerStamina>();
        if (playerHealth == null) playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerInteraction == null) playerInteraction = FindAnyObjectByType<PlayerInteraction>();
        if (playerPickup == null) playerPickup = FindAnyObjectByType<PlayerPickup>();
    }

    private static Sprite GetOrCreateWhiteSprite()
    {
        if (solidWhiteSprite == null)
        {
            Texture2D tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            Color[] colors = new Color[64];
            for (int i = 0; i < 64; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            solidWhiteSprite = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f));
        }
        return solidWhiteSprite;
    }

    /// <summary>
    /// Construye de forma limpia y procedimental los elementos visuales del HUD.
    /// Incluye doble barra de estamina (barra principal + barra fantasma de impacto).
    /// </summary>
    private void EnsureUIElementsExist()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;

        Sprite whiteSp = GetOrCreateWhiteSprite();

        // 1. Mira central
        if (crosshairImage == null)
        {
            Transform crosshairT = transform.Find("Crosshair");
            if (crosshairT != null)
            {
                crosshairImage = crosshairT.GetComponent<Image>();
            }
            else
            {
                GameObject crosshairGO = new GameObject("Crosshair", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                crosshairGO.transform.SetParent(transform, false);
                RectTransform rt = crosshairGO.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(3f, 3f);
                crosshairImage = crosshairGO.GetComponent<Image>();
            }
        }
        if (crosshairImage != null)
        {
            crosshairImage.sprite = whiteSp;
            crosshairImage.raycastTarget = false;
            crosshairImage.color = crosshairNormalColor;
        }

        // 2. Viñeta de daño / salud (Outlast style)
        if (damageVignetteGroup == null)
        {
            Transform vignetteT = transform.Find("DamageVignette");
            if (vignetteT != null)
            {
                damageVignetteGroup = vignetteT.GetComponent<CanvasGroup>();
                damageVignetteImage = vignetteT.GetComponent<Image>();
            }
            else
            {
                GameObject vignetteGO = new GameObject("DamageVignette", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
                vignetteGO.transform.SetParent(transform, false);
                vignetteGO.transform.SetAsFirstSibling();
                RectTransform rt = vignetteGO.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.sizeDelta = Vector2.zero;

                damageVignetteGroup = vignetteGO.GetComponent<CanvasGroup>();
                damageVignetteGroup.blocksRaycasts = false;
                damageVignetteGroup.interactable = false;
                damageVignetteGroup.alpha = 0f;

                damageVignetteImage = vignetteGO.GetComponent<Image>();
                damageVignetteImage.raycastTarget = false;
                damageVignetteImage.color = new Color(0.45f, 0.05f, 0.05f, 1f);
                damageVignetteImage.sprite = GetOrCreateVignetteSprite();
            }
        }

        // 3. Indicador de Interacción
        if (promptCanvasGroup == null)
        {
            Transform promptT = transform.Find("InteractionPrompt");
            if (promptT != null)
            {
                promptCanvasGroup = promptT.GetComponent<CanvasGroup>();
                if (promptCanvasGroup == null)
                {
                    promptCanvasGroup = promptT.gameObject.AddComponent<CanvasGroup>();
                    promptCanvasGroup.blocksRaycasts = false;
                    promptCanvasGroup.interactable = false;
                }
                Transform textT = promptT.Find("Text");
                if (textT != null)
                {
                    promptTextLegacy = textT.GetComponent<Text>();
                    promptTextTMP = textT.GetComponent<TMP_Text>();
                }
                else
                {
                    promptTextLegacy = promptT.GetComponentInChildren<Text>();
                    promptTextTMP = promptT.GetComponentInChildren<TMP_Text>();
                }
                if (promptTextLegacy != null) promptTextLegacy.fontSize = 20;
                if (promptTextTMP != null) promptTextTMP.fontSize = 20;
            }
            else
            {
                GameObject promptGO = new GameObject("InteractionPrompt",
                    typeof(RectTransform),
                    typeof(CanvasGroup),
                    typeof(HorizontalLayoutGroup),
                    typeof(ContentSizeFitter));
                promptGO.transform.SetParent(transform, false);
                RectTransform rt = promptGO.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, -50f);
                rt.sizeDelta = new Vector2(0f, 36f);

                HorizontalLayoutGroup hlg = promptGO.GetComponent<HorizontalLayoutGroup>();
                hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.spacing = 10f;
                hlg.padding = new RectOffset(0, 0, 0, 0);
                hlg.childControlWidth = true;
                hlg.childControlHeight = false;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;

                ContentSizeFitter csf = promptGO.GetComponent<ContentSizeFitter>();
                csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

                promptCanvasGroup = promptGO.GetComponent<CanvasGroup>();
                promptCanvasGroup.blocksRaycasts = false;
                promptCanvasGroup.interactable = false;
                promptCanvasGroup.alpha = 0f;

                Image badgeBg = new GameObject("KeyBadge",
                    typeof(RectTransform),
                    typeof(CanvasRenderer),
                    typeof(Image),
                    typeof(LayoutElement)).GetComponent<Image>();
                badgeBg.transform.SetParent(promptGO.transform, false);
                RectTransform badgeRt = badgeBg.rectTransform;
                badgeRt.sizeDelta = new Vector2(28f, 28f);
                badgeBg.sprite = whiteSp;
                badgeBg.color = new Color(0.88f, 0.84f, 0.76f, 0.22f);
                badgeBg.raycastTarget = false;

                LayoutElement badgeLayout = badgeBg.GetComponent<LayoutElement>();
                badgeLayout.minWidth = 28f;
                badgeLayout.preferredWidth = 28f;
                badgeLayout.minHeight = 28f;
                badgeLayout.preferredHeight = 28f;
                badgeLayout.flexibleWidth = 0f;

                Outline badgeOutline = badgeBg.gameObject.AddComponent<Outline>();
                badgeOutline.effectColor = new Color(0.92f, 0.88f, 0.80f, 0.80f);
                badgeOutline.effectDistance = new Vector2(1f, -1f);

                Text badgeKey = new GameObject("KeyChar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text)).GetComponent<Text>();
                badgeKey.transform.SetParent(badgeBg.transform, false);
                badgeKey.rectTransform.anchorMin = Vector2.zero;
                badgeKey.rectTransform.anchorMax = Vector2.one;
                badgeKey.rectTransform.sizeDelta = Vector2.zero;
                badgeKey.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
                badgeKey.fontSize = 15;
                badgeKey.fontStyle = FontStyle.Bold;
                badgeKey.alignment = TextAnchor.MiddleCenter;
                badgeKey.color = new Color(0.95f, 0.93f, 0.88f, 0.98f);
                badgeKey.text = "E";
                badgeKey.raycastTarget = false;

                GameObject textGO = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Shadow));
                textGO.transform.SetParent(promptGO.transform, false);
                RectTransform textRt = textGO.GetComponent<RectTransform>();
                textRt.sizeDelta = new Vector2(0f, 32f);

                promptTextLegacy = textGO.GetComponent<Text>();
                promptTextLegacy.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
                promptTextLegacy.fontSize = 20;
                promptTextLegacy.alignment = TextAnchor.MiddleLeft;
                promptTextLegacy.horizontalOverflow = HorizontalWrapMode.Overflow;
                promptTextLegacy.verticalOverflow = VerticalWrapMode.Overflow;
                promptTextLegacy.color = new Color(0.95f, 0.95f, 0.92f, 0.98f);
                promptTextLegacy.raycastTarget = false;
                promptTextLegacy.text = string.Empty;

                // Sombra suave para máxima legibilidad sobre cualquier fondo
                Shadow textShadow = textGO.GetComponent<Shadow>();
                textShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
                textShadow.effectDistance = new Vector2(1.5f, -1.5f);
            }
        }

        // 4. Barra de Resistencia con Capa de Impacto Fantasma
        if (staminaCanvasGroup == null)
        {
            Transform staminaT = transform.Find("StaminaBar");
            if (staminaT != null)
            {
                staminaCanvasGroup = staminaT.GetComponent<CanvasGroup>();
                Transform ghostT = staminaT.Find("GhostFill");
                staminaGhostFillImage = ghostT != null ? ghostT.GetComponent<Image>() : null;
                Transform fillT = staminaT.Find("Fill");
                staminaFillImage = fillT != null ? fillT.GetComponent<Image>() : null;
            }
            else
            {
                // Contenedor principal de la barra (fondo oscuro sutil)
                GameObject staminaGO = new GameObject("StaminaBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
                staminaGO.transform.SetParent(transform, false);
                RectTransform rt = staminaGO.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.38f, 0.052f);
                rt.anchorMax = new Vector2(0.62f, 0.068f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                staminaCanvasGroup = staminaGO.GetComponent<CanvasGroup>();
                staminaCanvasGroup.blocksRaycasts = false;
                staminaCanvasGroup.interactable = false;
                staminaCanvasGroup.alpha = 0f;

                Image bgImage = staminaGO.GetComponent<Image>();
                bgImage.sprite = whiteSp;
                bgImage.raycastTarget = false;
                bgImage.color = new Color(0.08f, 0.08f, 0.08f, 0.65f); // Borde/fondo carbón oscuro

                // Capa 1: Barra Fantasma (rojo/ámbar de drenaje)
                GameObject ghostGO = new GameObject("GhostFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ghostGO.transform.SetParent(staminaGO.transform, false);
                RectTransform ghostRt = ghostGO.GetComponent<RectTransform>();
                ghostRt.anchorMin = Vector2.zero;
                ghostRt.anchorMax = Vector2.one;
                ghostRt.sizeDelta = Vector2.zero;

                staminaGhostFillImage = ghostGO.GetComponent<Image>();
                staminaGhostFillImage.sprite = whiteSp;
                staminaGhostFillImage.type = Image.Type.Filled;
                staminaGhostFillImage.fillMethod = Image.FillMethod.Horizontal;
                staminaGhostFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                staminaGhostFillImage.fillAmount = 1f;
                staminaGhostFillImage.color = new Color(0.72f, 0.22f, 0.18f, 0.85f); // Tono ámbar/rojo de consumo
                staminaGhostFillImage.raycastTarget = false;

                // Capa 2: Barra Principal (blanco sucio / textura retro)
                GameObject fillGO = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                fillGO.transform.SetParent(staminaGO.transform, false);
                RectTransform fillRt = fillGO.GetComponent<RectTransform>();
                fillRt.anchorMin = Vector2.zero;
                fillRt.anchorMax = Vector2.one;
                fillRt.sizeDelta = Vector2.zero;

                staminaFillImage = fillGO.GetComponent<Image>();
                staminaFillImage.sprite = whiteSp;
                staminaFillImage.type = Image.Type.Filled;
                staminaFillImage.fillMethod = Image.FillMethod.Horizontal;
                staminaFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                staminaFillImage.fillAmount = 1f;
                staminaFillImage.color = new Color(0.88f, 0.86f, 0.82f, 0.95f); // Blanco sucio desgastado
                staminaFillImage.raycastTarget = false;
            }
        }

        // 5. Barra de Salud (oculta en estética found footage / HUD diegético mínimo)
        if (!showHealthBar)
        {
            Transform existingHealth = transform.Find("HealthBar");
            if (existingHealth != null) existingHealth.gameObject.SetActive(false);
            if (healthCanvasGroup != null) healthCanvasGroup.gameObject.SetActive(false);
            return;
        }

        if (healthFillImage == null || healthCanvasGroup == null)
        {
            Transform healthT = transform.Find("HealthBar");
            if (healthT != null)
            {
                healthCanvasGroup = healthT.GetComponent<CanvasGroup>();
                if (healthCanvasGroup == null) healthCanvasGroup = healthT.gameObject.AddComponent<CanvasGroup>();
                healthFrameImage = healthT.GetComponent<Image>();
                Transform trackT = healthT.Find("Track");
                if (trackT != null)
                {
                    Transform gT = trackT.Find("GhostFill");
                    Transform fT = trackT.Find("Fill");
                    healthGhostFillImage = gT != null ? gT.GetComponent<Image>() : null;
                    healthFillImage = fT != null ? fT.GetComponent<Image>() : null;
                }
                else
                {
                    Transform gT = healthT.Find("GhostFill");
                    Transform fT = healthT.Find("Fill");
                    healthGhostFillImage = gT != null ? gT.GetComponent<Image>() : null;
                    healthFillImage = fT != null ? fT.GetComponent<Image>() : null;
                }
                Transform lblT = healthT.Find("HealthLabel");
                Transform valT = healthT.Find("HealthValue");
                healthLabelTextLegacy = lblT != null ? lblT.GetComponent<Text>() : null;
                healthValueTextLegacy = valT != null ? valT.GetComponent<Text>() : null;
            }
            else
            {
                Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

                // Contenedor inferior izquierdo (no solapa el visor REC ni el medidor VU ni el zoom)
                GameObject healthGO = new GameObject("HealthBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
                healthGO.transform.SetParent(transform, false);
                RectTransform hRt = healthGO.GetComponent<RectTransform>();
                hRt.anchorMin = new Vector2(0.045f, 0.045f);
                hRt.anchorMax = new Vector2(0.275f, 0.105f);
                hRt.offsetMin = Vector2.zero;
                hRt.offsetMax = Vector2.zero;

                healthCanvasGroup = healthGO.GetComponent<CanvasGroup>();
                healthCanvasGroup.blocksRaycasts = false;
                healthCanvasGroup.interactable = false;
                healthCanvasGroup.alpha = 1f;

                healthFrameImage = healthGO.GetComponent<Image>();
                healthFrameImage.sprite = whiteSp;
                healthFrameImage.color = new Color(0.05f, 0.05f, 0.06f, 0.72f);
                healthFrameImage.raycastTarget = false;

                Outline frameOutline = healthGO.AddComponent<Outline>();
                frameOutline.effectColor = new Color(0.75f, 0.75f, 0.72f, 0.35f);
                frameOutline.effectDistance = new Vector2(1.2f, -1.2f);

                // Etiqueta izquierda: "+ SALUD"
                GameObject labelGO = new GameObject("HealthLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Shadow));
                labelGO.transform.SetParent(healthGO.transform, false);
                RectTransform labelRt = labelGO.GetComponent<RectTransform>();
                labelRt.anchorMin = new Vector2(0.04f, 0.50f);
                labelRt.anchorMax = new Vector2(0.58f, 0.96f);
                labelRt.offsetMin = Vector2.zero;
                labelRt.offsetMax = Vector2.zero;

                healthLabelTextLegacy = labelGO.GetComponent<Text>();
                healthLabelTextLegacy.font = uiFont;
                healthLabelTextLegacy.text = "+ SALUD";
                healthLabelTextLegacy.fontStyle = FontStyle.Bold;
                healthLabelTextLegacy.alignment = TextAnchor.MiddleLeft;
                healthLabelTextLegacy.color = new Color(0.92f, 0.91f, 0.87f, 0.94f);
                healthLabelTextLegacy.resizeTextForBestFit = true;
                healthLabelTextLegacy.resizeTextMinSize = 8;
                healthLabelTextLegacy.resizeTextMaxSize = 18;
                healthLabelTextLegacy.raycastTarget = false;
                Shadow lblShadow = labelGO.GetComponent<Shadow>();
                lblShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
                lblShadow.effectDistance = new Vector2(1f, -1f);

                // Valor numérico derecho: "100%"
                GameObject valGO = new GameObject("HealthValue", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Shadow));
                valGO.transform.SetParent(healthGO.transform, false);
                RectTransform valRt = valGO.GetComponent<RectTransform>();
                valRt.anchorMin = new Vector2(0.58f, 0.50f);
                valRt.anchorMax = new Vector2(0.96f, 0.96f);
                valRt.offsetMin = Vector2.zero;
                valRt.offsetMax = Vector2.zero;

                healthValueTextLegacy = valGO.GetComponent<Text>();
                healthValueTextLegacy.font = uiFont;
                healthValueTextLegacy.text = "100%";
                healthValueTextLegacy.fontStyle = FontStyle.Bold;
                healthValueTextLegacy.alignment = TextAnchor.MiddleRight;
                healthValueTextLegacy.color = new Color(0.92f, 0.91f, 0.87f, 0.95f);
                healthValueTextLegacy.resizeTextForBestFit = true;
                healthValueTextLegacy.resizeTextMinSize = 8;
                healthValueTextLegacy.resizeTextMaxSize = 18;
                healthValueTextLegacy.raycastTarget = false;
                Shadow valShadow = valGO.GetComponent<Shadow>();
                valShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
                valShadow.effectDistance = new Vector2(1f, -1f);

                // Pista de la barra
                GameObject trackGO = new GameObject("Track", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                trackGO.transform.SetParent(healthGO.transform, false);
                RectTransform trackRt = trackGO.GetComponent<RectTransform>();
                trackRt.anchorMin = new Vector2(0.04f, 0.14f);
                trackRt.anchorMax = new Vector2(0.96f, 0.44f);
                trackRt.offsetMin = Vector2.zero;
                trackRt.offsetMax = Vector2.zero;

                Image trackBg = trackGO.GetComponent<Image>();
                trackBg.sprite = whiteSp;
                trackBg.color = new Color(0.10f, 0.09f, 0.09f, 0.90f);
                trackBg.raycastTarget = false;

                // Capa 1: Barra fantasma de daño recibido
                GameObject ghostGO = new GameObject("GhostFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                ghostGO.transform.SetParent(trackGO.transform, false);
                RectTransform ghostRt = ghostGO.GetComponent<RectTransform>();
                ghostRt.anchorMin = Vector2.zero;
                ghostRt.anchorMax = Vector2.one;
                ghostRt.offsetMin = Vector2.zero;
                ghostRt.offsetMax = Vector2.zero;

                healthGhostFillImage = ghostGO.GetComponent<Image>();
                healthGhostFillImage.sprite = whiteSp;
                healthGhostFillImage.type = Image.Type.Filled;
                healthGhostFillImage.fillMethod = Image.FillMethod.Horizontal;
                healthGhostFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                healthGhostFillImage.fillAmount = 1f;
                healthGhostFillImage.color = healthGhostColor;
                healthGhostFillImage.raycastTarget = false;

                // Capa 2: Barra principal de salud
                GameObject fillGO = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                fillGO.transform.SetParent(trackGO.transform, false);
                RectTransform fillRt = fillGO.GetComponent<RectTransform>();
                fillRt.anchorMin = Vector2.zero;
                fillRt.anchorMax = Vector2.one;
                fillRt.offsetMin = Vector2.zero;
                fillRt.offsetMax = Vector2.zero;

                healthFillImage = fillGO.GetComponent<Image>();
                healthFillImage.sprite = whiteSp;
                healthFillImage.type = Image.Type.Filled;
                healthFillImage.fillMethod = Image.FillMethod.Horizontal;
                healthFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
                healthFillImage.fillAmount = 1f;
                healthFillImage.color = healthFullColor;
                healthFillImage.raycastTarget = false;

                // Marcas sutiles de cuartos (25%, 50%, 75%) estilo equipo médico/táctico retro
                for (int i = 1; i <= 3; i++)
                {
                    float x = i * 0.25f;
                    GameObject tickGO = new GameObject($"Tick_{i}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    tickGO.transform.SetParent(trackGO.transform, false);
                    RectTransform tickRt = tickGO.GetComponent<RectTransform>();
                    tickRt.anchorMin = new Vector2(x - 0.004f, 0f);
                    tickRt.anchorMax = new Vector2(x + 0.004f, 1f);
                    tickRt.offsetMin = Vector2.zero;
                    tickRt.offsetMax = Vector2.zero;

                    Image tickImg = tickGO.GetComponent<Image>();
                    tickImg.sprite = whiteSp;
                    tickImg.color = new Color(0.03f, 0.03f, 0.04f, 0.55f);
                    tickImg.raycastTarget = false;
                }
            }
        }
    }

    /// <summary>
    /// Garantiza que el HUD de cámara de grabación y el componente VideoCameraRig estén listos
    /// incluso en escenas de prueba como map_001 donde aún no se hayan cableado manualmente.
    /// </summary>
    private void EnsureRecordingCameraSystem()
    {
        if (!autoEnsureRecordingCameraHUD) return;

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;

        if (cameraRecordingHUD == null)
        {
            cameraRecordingHUD = canvas.GetComponentInChildren<CameraRecordingHUD>(true);
            if (cameraRecordingHUD == null)
            {
                cameraRecordingHUD = canvas.gameObject.AddComponent<CameraRecordingHUD>();
            }
        }

        if (cameraRecordingHUD != null)
        {
            cameraRecordingHUD.EnsureViewfinderUI();
        }

        VideoCameraRig rig = VideoCameraRig.Instance != null
            ? VideoCameraRig.Instance
            : FindAnyObjectByType<VideoCameraRig>();

        if (rig == null)
        {
            GameObject playerObj = playerHealth != null
                ? playerHealth.gameObject
                : GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
            {
                rig = playerObj.AddComponent<VideoCameraRig>();
            }
        }

        if (rig != null)
        {
            rig.EnsureRecordingHUD();
        }
    }

    private Sprite GetOrCreateVignetteSprite()
    {
        if (proceduralVignetteTexture == null)
        {
            int size = 128;
            proceduralVignetteTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            proceduralVignetteTexture.name = "ProceduralDamageVignette";
            proceduralVignetteTexture.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
            float maxRadius = size * 0.5f * 1.414f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    float normalizedDist = dist / maxRadius;
                    float alpha = Mathf.SmoothStep(0.2f, 0.95f, normalizedDist);
                    proceduralVignetteTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            proceduralVignetteTexture.Apply();
        }

        return Sprite.Create(proceduralVignetteTexture, new Rect(0, 0, proceduralVignetteTexture.width, proceduralVignetteTexture.height), new Vector2(0.5f, 0.5f));
    }

    private void InitializeHUDState()
    {
        if (healthCanvasGroup != null) healthCanvasGroup.alpha = 1f;
        if (staminaCanvasGroup != null) staminaCanvasGroup.alpha = 0f;
        if (promptCanvasGroup != null) promptCanvasGroup.alpha = 0f;
        if (damageVignetteGroup != null) damageVignetteGroup.alpha = 0f;
        if (crosshairImage != null) crosshairImage.color = crosshairNormalColor;
    }

    private void SubscribeEvents()
    {
        if (playerInteraction != null)
        {
            playerInteraction.OnPromptChanged += ShowInteractionPrompt;
            playerInteraction.OnPromptCleared += HideInteractionPrompt;
        }

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.AddListener(UpdateHealthDisplay);
            playerHealth.OnDamageTaken += OnPlayerDamagedHandler;
            playerHealth.OnHealed += OnPlayerHealedHandler;
        }

        if (playerStamina != null)
        {
            playerStamina.OnStaminaChanged += OnStaminaChangedHandler;
        }

        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.OnInventoryUpdated += UpdateInventoryDisplay;
            PlayerInventory.Instance.OnNotification += ShowDirectNotification;
            UpdateInventoryDisplay(PlayerInventory.Instance.Bandages, PlayerInventory.Instance.EnergyDrinks);
        }
    }

    private void UnsubscribeEvents()
    {
        if (playerInteraction != null)
        {
            playerInteraction.OnPromptChanged -= ShowInteractionPrompt;
            playerInteraction.OnPromptCleared -= HideInteractionPrompt;
        }

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.RemoveListener(UpdateHealthDisplay);
            playerHealth.OnDamageTaken -= OnPlayerDamagedHandler;
            playerHealth.OnHealed -= OnPlayerHealedHandler;
        }

        if (playerStamina != null)
        {
            playerStamina.OnStaminaChanged -= OnStaminaChangedHandler;
        }

        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.OnInventoryUpdated -= UpdateInventoryDisplay;
            PlayerInventory.Instance.OnNotification -= ShowDirectNotification;
        }
    }

    public void ShowDirectNotification(string message)
    {
        ShowDirectNotification(message, 3.0f);
    }

    public void ShowDirectNotification(string message, float duration)
    {
        if (notificationTextLegacy != null) notificationTextLegacy.text = message;
        if (notificationTextTMP != null) notificationTextTMP.text = message;
        notificationTimer = Mathf.Max(0.5f, duration);
    }

    public void UpdateInventoryDisplay(int bandages, int energyDrinks)
    {
        string text = $"[1] VENDAS: {bandages}/{MUUKIA.PlayerInventory.MAX_BANDAGES}   [2] BEBIDAS: {energyDrinks}/{MUUKIA.PlayerInventory.MAX_ENERGY_DRINKS}";
        if (inventoryTextLegacy != null) inventoryTextLegacy.text = text;
        if (inventoryTextTMP != null) inventoryTextTMP.text = text;
    }

    #region Stamina Logic

    private void OnStaminaChangedHandler(float current, float max)
    {
        float targetPercentage = Mathf.Clamp01(current / max);

        // Al gastar estamina (saltos o carrera), hacer la barra inmediatamente visible
        if (targetPercentage < 0.999f)
        {
            targetStaminaAlpha = 1f;
            staminaHideTimer = staminaHideDelay;
        }
    }

    private void UpdateStaminaVisibility()
    {
        if (playerStamina == null || staminaCanvasGroup == null) return;

        float percentage = playerStamina.StaminaPercentage;

        // 1. La barra principal desciende de forma instantánea y precisa
        if (staminaFillImage != null)
        {
            staminaFillImage.fillAmount = percentage;

            // Parpadeo sutil de advertencia en color ámbar/rojo si la estamina es crítica (< 20%)
            if (percentage < 0.20f)
            {
                float warningFlash = (Mathf.Sin(Time.time * 12f) + 1f) * 0.5f;
                staminaFillImage.color = Color.Lerp(new Color(0.88f, 0.86f, 0.82f, 0.95f), new Color(0.85f, 0.35f, 0.25f, 0.95f), warningFlash);
            }
            else
            {
                staminaFillImage.color = new Color(0.88f, 0.86f, 0.82f, 0.95f);
            }
        }

        // 2. La barra fantasma desciende con un retardo fluido para mostrar claramente cuánto se gastó
        if (staminaGhostFillImage != null)
        {
            if (staminaGhostFillImage.fillAmount > percentage)
            {
                staminaGhostFillImage.fillAmount = Mathf.MoveTowards(
                    staminaGhostFillImage.fillAmount,
                    percentage,
                    ghostCatchupSpeed * Time.deltaTime
                );
            }
            else
            {
                staminaGhostFillImage.fillAmount = percentage;
            }
        }

        // 3. Control de visibilidad
        if (percentage < 0.99f)
        {
            targetStaminaAlpha = 1f;
            staminaHideTimer = staminaHideDelay;
        }
        else
        {
            if (staminaHideTimer > 0f)
            {
                staminaHideTimer -= Time.deltaTime;
            }
            else
            {
                targetStaminaAlpha = 0f;
            }
        }

        float speed = targetStaminaAlpha > staminaCanvasGroup.alpha ? staminaFadeInSpeed : staminaFadeOutSpeed;
        staminaCanvasGroup.alpha = Mathf.MoveTowards(staminaCanvasGroup.alpha, targetStaminaAlpha, speed * Time.deltaTime);
    }

    private void UpdateStaminaDisplay(float amount)
    {
        if (staminaFillImage != null) staminaFillImage.fillAmount = amount;
        if (staminaGhostFillImage != null) staminaGhostFillImage.fillAmount = amount;
    }

    #endregion

    #region Interaction Prompt Logic

    public void ShowInteractionPrompt(string message)
    {
        string cleanMessage = StripRedundantKeyPrefix(message);

        if (promptTextLegacy != null)
        {
            promptTextLegacy.fontSize = 20;
            promptTextLegacy.text = cleanMessage;
        }

        if (promptTextTMP != null)
        {
            promptTextTMP.fontSize = 20;
            promptTextTMP.text = cleanMessage;
        }

        if (promptCanvasGroup != null)
        {
            RectTransform promptRect = promptCanvasGroup.transform as RectTransform;
            if (promptRect != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(promptRect);
            }
        }

        targetPromptAlpha = 1f;

        if (crosshairImage != null)
        {
            crosshairImage.color = crosshairInteractColor;
        }
    }

    private static string StripRedundantKeyPrefix(string message)
    {
        if (string.IsNullOrEmpty(message)) return string.Empty;
        string clean = message.TrimStart();
        if (clean.StartsWith("[E]", System.StringComparison.OrdinalIgnoreCase))
        {
            clean = clean.Substring(3).TrimStart();
        }
        return clean;
    }

    public void HideInteractionPrompt()
    {
        targetPromptAlpha = 0f;

        if (crosshairImage != null)
        {
            crosshairImage.color = crosshairNormalColor;
        }
    }

    private void UpdatePromptFade()
    {
        if (promptCanvasGroup == null) return;

        promptCanvasGroup.alpha = Mathf.MoveTowards(
            promptCanvasGroup.alpha,
            targetPromptAlpha,
            promptFadeSpeed * Time.deltaTime
        );
    }

    #endregion

    #region Health / Damage Vignette Logic

    private void OnPlayerDamagedHandler(float amount)
    {
        damageFlashTimer = 0.35f;
        UpdateHealthDisplay();
    }

    private void OnPlayerHealedHandler(float amount)
    {
        healFlashTimer = 0.45f;
        UpdateHealthDisplay();
    }

    public void ShowLocationBanner(string text, float duration = 4.0f)
    {
        ShowDirectNotification(text, duration);
    }

    public void UpdateHealthDisplay()
    {
        if (!showHealthBar || playerHealth == null) return;

        float healthPercentage = playerHealth.HealthPercentage;
        displayedHealthFill = healthPercentage;

        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = healthPercentage;
            healthFillImage.color = EvaluateHealthColor(healthPercentage);
        }

        // Si se curó por encima de la barra fantasma, igualar de inmediato
        if (healthGhostFillImage != null && healthGhostFillImage.fillAmount < healthPercentage)
        {
            healthGhostFillImage.fillAmount = healthPercentage;
        }

        int pct = Mathf.RoundToInt(healthPercentage * 100f);
        string healthText = $"{pct}%";
        if (healthValueTextLegacy != null) healthValueTextLegacy.text = healthText;
        if (healthValueTextTMP != null) healthValueTextTMP.text = healthText;

        string statusLabel = healthPercentage <= 0.30f ? "+ CRÍTICO" : "+ SALUD";
        if (healthLabelTextLegacy != null) healthLabelTextLegacy.text = statusLabel;
        if (healthLabelTextTMP != null) healthLabelTextTMP.text = statusLabel;
    }

    private void UpdateHealthBarAnimation()
    {
        if (!showHealthBar || playerHealth == null) return;

        float targetHealth = playerHealth.HealthPercentage;

        // Mantener sincronizada la barra si se modificó la vida desde el Inspector en runtime
        if (Mathf.Abs(targetHealth - displayedHealthFill) > 0.001f)
        {
            UpdateHealthDisplay();
        }

        // 1. Drenaje suave de la barra fantasma tras recibir daño
        if (healthGhostFillImage != null)
        {
            if (healthGhostFillImage.fillAmount > targetHealth)
            {
                healthGhostFillImage.fillAmount = Mathf.MoveTowards(
                    healthGhostFillImage.fillAmount,
                    targetHealth,
                    healthGhostCatchupSpeed * Time.deltaTime
                );
            }
            else
            {
                healthGhostFillImage.fillAmount = targetHealth;
            }
        }

        // 2. Pulso de latido crítico cuando la salud es baja (<= 30%)
        if (healthFillImage != null)
        {
            Color baseCol = EvaluateHealthColor(targetHealth);
            if (targetHealth <= 0.30f && targetHealth > 0f)
            {
                float pulse = (Mathf.Sin(Time.time * 7.5f) + 1f) * 0.5f;
                healthFillImage.color = Color.Lerp(baseCol * 0.72f, new Color(1f, 0.28f, 0.24f, 0.98f), pulse);
            }
            else
            {
                healthFillImage.color = baseCol;
            }
        }

        // 3. Destello breve del marco al recibir daño o curarse
        if (healthFrameImage != null)
        {
            Color defaultFrame = new Color(0.05f, 0.05f, 0.06f, 0.72f);
            if (damageFlashTimer > 0f)
            {
                damageFlashTimer -= Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(damageFlashTimer / 0.35f);
                healthFrameImage.color = Color.Lerp(defaultFrame, new Color(0.45f, 0.07f, 0.06f, 0.88f), t);
            }
            else if (healFlashTimer > 0f)
            {
                healFlashTimer -= Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(healFlashTimer / 0.45f);
                healthFrameImage.color = Color.Lerp(defaultFrame, new Color(0.10f, 0.34f, 0.16f, 0.85f), t);
            }
            else
            {
                healthFrameImage.color = defaultFrame;
            }
        }

        // 4. Ocultar suavemente durante diálogos para no solaparse con la caja de subtítulos inferior
        if (healthCanvasGroup != null)
        {
            bool dialogueActive = hideHealthWhenDialogueActive &&
                                  DialogueManager.Instance != null &&
                                  DialogueManager.Instance.IsDialogueActive;
            float targetAlpha = dialogueActive ? 0f : 1f;
            healthCanvasGroup.alpha = Mathf.MoveTowards(healthCanvasGroup.alpha, targetAlpha, 6f * Time.unscaledDeltaTime);
        }
    }

    private Color EvaluateHealthColor(float percentage)
    {
        if (percentage <= 0.30f) return healthCriticalColor;
        if (percentage <= 0.60f) return Color.Lerp(healthCriticalColor, healthWarningColor, (percentage - 0.30f) / 0.30f);
        return Color.Lerp(healthWarningColor, healthFullColor, (percentage - 0.60f) / 0.40f);
    }

    private void UpdateDamageVignette()
    {
        if (damageVignetteGroup == null || playerHealth == null) return;

        float healthFactor = playerHealth.HealthPercentage;
        float damageFactor = 1f - healthFactor;

        float targetAlpha = 0f;

        if (damageFactor > 0.05f)
        {
            targetAlpha = Mathf.Pow(damageFactor, 1.4f) * maxVignetteAlpha;

            if (healthFactor <= 0.25f)
            {
                float pulse = (Mathf.Sin(Time.time * 6f) + 1f) * 0.5f;
                targetAlpha += pulse * 0.15f;
            }
        }

        damageVignetteGroup.alpha = Mathf.Lerp(damageVignetteGroup.alpha, targetAlpha, 5f * Time.deltaTime);
    }

    #endregion
}
