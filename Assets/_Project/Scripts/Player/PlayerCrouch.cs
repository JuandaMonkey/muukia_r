
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerCrouch : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private Transform playerCamera;

    [Header("Alturas")]
    [SerializeField] private float standingHeight = 1.80f;
    [SerializeField] private float crouchingHeight = 1.10f;
    [SerializeField] private float standingCameraHeight = 1.65f;
    [SerializeField] private float crouchingCameraHeight = 0.95f;

    [Header("Gateo (Prologo)")]
    [SerializeField] private bool allowCrawl = false;
    [SerializeField] private float crawlingHeight = 0.64f;
    [SerializeField] private float crawlingCameraHeight = 0.54f;
    [SerializeField] private float crouchSpeedMultiplier = 0.50f;
    [SerializeField] private float crawlSpeedMultiplier = 0.38f;
    [SerializeField] private LayerMask obstructionMask = ~0;
    [SerializeField] private float tunnelProbeDistance = 0.65f;

    [Header("Velocidad de transicion")]
    [SerializeField] private float transitionSpeed = 8f;

    private CharacterController controller;
    private float currentDipOffset;
    private int crawlZoneOverlapCount;

    public bool IsCrouching { get; private set; }
    public bool IsCrawling { get; private set; }
    public float ExternalCameraDipOffset { get; set; }
    public float StandingHeight => standingHeight;
    public float CrawlingHeight => crawlingHeight;
    public float CurrentSpeedMultiplier => IsCrawling ? crawlSpeedMultiplier : (IsCrouching ? crouchSpeedMultiplier : 1f);

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (controller != null && controller.height > 0.5f)
        {
            standingHeight = controller.height;
        }

        if (playerCamera == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) playerCamera = cam.transform;
        }

        if (playerCamera != null)
        {
            standingCameraHeight = playerCamera.localPosition.y;
        }

        crouchingHeight = Mathf.Min(crouchingHeight, standingHeight - 0.1f);
        crouchingCameraHeight = Mathf.Min(crouchingCameraHeight, standingCameraHeight - 0.1f);
        crawlingHeight = Mathf.Clamp(crawlingHeight, 0.48f, crouchingHeight - 0.1f);
        crawlingCameraHeight = Mathf.Min(crawlingCameraHeight, crouchingCameraHeight - 0.1f);

        controller.height = standingHeight;
        controller.center = new Vector3(0f, standingHeight * 0.5f, 0f);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (allowCrawl && MUUKIA.MUUKIAInput.WasCrawlPressedThisFrame())
        {
            if (IsCrawling)
            {
                if (crawlZoneOverlapCount == 0 && HasHeadroom(crouchingHeight))
                {
                    IsCrawling = false;
                    IsCrouching = true;
                }
            }
            else
            {
                IsCrouching = true;
                IsCrawling = true;
            }
        }
        else if (MUUKIA.MUUKIAInput.WasCrouchPressedThisFrame())
        {
            if (IsCrawling)
            {
                if (HasHeadroom(standingHeight))
                {
                    IsCrawling = false;
                    IsCrouching = false;
                }
                else if (HasHeadroom(crouchingHeight))
                {
                    IsCrawling = false;
                    IsCrouching = true;
                }
            }
            else if (IsCrouching)
            {
                TryStandUp();
            }
            else
            {
                IsCrouching = true;
            }
        }

        if (allowCrawl && IsCrouching && !IsCrawling && ShouldAutoEnterCrawl())
        {
            IsCrawling = true;
        }

        UpdateCrouch();
    }

    public void SetCrawlZoneActive(bool active)
    {
        crawlZoneOverlapCount = Mathf.Max(0, crawlZoneOverlapCount + (active ? 1 : -1));
        if (active && allowCrawl && IsCrouching)
        {
            IsCrawling = true;
        }
    }

    public void SetPostureImmediate(bool crouching, bool crawling)
    {
        IsCrawling = allowCrawl && crawling;
        IsCrouching = crouching || IsCrawling;
        crawlZoneOverlapCount = 0;

        float h = IsCrawling ? crawlingHeight : (IsCrouching ? crouchingHeight : standingHeight);
        float camH = IsCrawling ? crawlingCameraHeight : (IsCrouching ? crouchingCameraHeight : standingCameraHeight);

        if (controller != null)
        {
            controller.height = h;
            controller.center = new Vector3(0f, h * 0.5f, 0f);
        }
        if (playerCamera != null)
        {
            Vector3 lp = playerCamera.localPosition;
            lp.y = camH;
            playerCamera.localPosition = lp;
        }
    }

    private bool ShouldAutoEnterCrawl()
    {
        if (crawlZoneOverlapCount > 0) return true;
        Vector2 move = MUUKIA.MUUKIAInput.GetMoveVector();
        if (move.sqrMagnitude < 0.04f || controller == null) return false;

        Vector3 moveDir = (transform.right * move.x + transform.forward * move.y).normalized;
        float probeR = Mathf.Max(0.10f, controller.radius * 0.7f);
        bool blockedAtCrouchHead = Physics.SphereCast(
            transform.position + Vector3.up * (crawlingHeight + 0.14f),
            probeR, moveDir, out _, tunnelProbeDistance, obstructionMask, QueryTriggerInteraction.Ignore);
        if (!blockedAtCrouchHead) return false;

        bool clearLow = !Physics.SphereCast(
            transform.position + Vector3.up * (probeR + 0.10f),
            probeR, moveDir, out _, tunnelProbeDistance, obstructionMask, QueryTriggerInteraction.Ignore);
        return clearLow;
    }

    private bool HasHeadroom(float targetHeight)
    {
        if (controller == null) return true;
        float skin = controller.skinWidth;
        float radius = controller.radius;
        float requiredH = targetHeight + 2f * skin;
        Vector3 origin = transform.position + Vector3.up * (radius + skin + 0.01f);
        float distance = Mathf.Max(0.01f, requiredH - 2f * (radius + skin) - 0.01f);

        return !Physics.SphereCast(
            origin,
            radius,
            Vector3.up,
            out _,
            distance,
            obstructionMask,
            QueryTriggerInteraction.Ignore);
    }

    private void TryStandUp()
    {
        if (HasHeadroom(standingHeight))
        {
            IsCrouching = false;
            IsCrawling = false;
        }
    }

    private void UpdateCrouch()
    {
        float targetHeight = IsCrawling
            ? crawlingHeight
            : (IsCrouching ? crouchingHeight : standingHeight);

        currentDipOffset = Mathf.Lerp(currentDipOffset, ExternalCameraDipOffset, transitionSpeed * Time.deltaTime);
        float baseCamY = IsCrawling
            ? crawlingCameraHeight
            : (IsCrouching ? crouchingCameraHeight : standingCameraHeight);
        float targetCameraHeight = baseCamY - currentDipOffset;

        controller.height = Mathf.MoveTowards(
            controller.height,
            targetHeight,
            4.5f * Time.deltaTime
        );

        controller.center = new Vector3(
            0f,
            controller.height / 2f,
            0f
        );

        Vector3 cameraPosition = playerCamera.localPosition;

        cameraPosition.y = Mathf.Lerp(
            cameraPosition.y,
            targetCameraHeight,
            transitionSpeed * Time.deltaTime
        );

        playerCamera.localPosition = cameraPosition;
    }
}
