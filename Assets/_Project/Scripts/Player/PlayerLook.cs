using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float sensitivity = 150f;

    [Header("Limites")]
    [SerializeField] private float minVerticalAngle = -80f;
    [SerializeField] private float maxVerticalAngle = 80f;

    [SerializeField] private bool clampHorizontal = false;
    [SerializeField] private float minHorizontalAngle = -88f;
    [SerializeField] private float maxHorizontalAngle = 98f;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private Transform softFocusTarget;
    private float softFocusStrength = 0f;

    public void SetSoftFocusTarget(Transform target, float strength = 2.4f)
    {
        softFocusTarget = target;
        softFocusStrength = Mathf.Max(0f, strength);
    }

    public void ClearSoftFocusTarget()
    {
        softFocusTarget = null;
        softFocusStrength = 0f;
    }

    void Awake()
    {
        if (playerCamera == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) playerCamera = cam.transform;
        }
    }

    void Start()
    {
        SetCursorState(true);
    }

    public void SetSeatedLookLimits(bool enableClamp, float minYaw = -88f, float maxYaw = 98f, float minPitch = -32f, float maxPitch = 40f)
    {
        clampHorizontal = enableClamp;
        minHorizontalAngle = minYaw;
        maxHorizontalAngle = maxYaw;
        minVerticalAngle = minPitch;
        maxVerticalAngle = maxPitch;
        yRotation = Mathf.Clamp(0f, minHorizontalAngle, maxHorizontalAngle);
        xRotation = Mathf.Clamp(xRotation, minVerticalAngle, maxVerticalAngle);
        transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        HandleCursor();

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float effectiveSens = sensitivity * MUUKIA.GameSettings.MouseSensitivity;
        Vector2 lookDelta = MUUKIA.MUUKIAInput.GetLookDelta();
        float mouseX = lookDelta.x * effectiveSens * Time.deltaTime;
        float mouseY = lookDelta.y * effectiveSens * Time.deltaTime * (MUUKIA.GameSettings.InvertY ? -1f : 1f);

        xRotation = Mathf.Clamp(xRotation - mouseY, minVerticalAngle, maxVerticalAngle);

        if (playerCamera == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) playerCamera = cam.transform;
            else return;
        }

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (clampHorizontal)
        {
            yRotation = Mathf.Clamp(yRotation + mouseX, minHorizontalAngle, maxHorizontalAngle);
            transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
        }
        else
        {
            transform.Rotate(Vector3.up * mouseX);
        }

        if (softFocusTarget != null && softFocusStrength > 0.01f && Mathf.Abs(mouseX) < 0.05f && Mathf.Abs(mouseY) < 0.05f)
        {
            ApplySoftTargetFocus();
        }
    }

    private void ApplySoftTargetFocus()
    {
        Vector3 dir = softFocusTarget.position - playerCamera.position;
        if (dir.sqrMagnitude < 0.01f) return;

        Vector3 flatDir = new Vector3(dir.x, 0f, dir.z);
        if (flatDir.sqrMagnitude > 0.001f && !clampHorizontal)
        {
            Quaternion targetYaw = Quaternion.LookRotation(flatDir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetYaw, softFocusStrength * Time.deltaTime);
        }

        float desiredPitch = -Mathf.Asin(Mathf.Clamp(dir.normalized.y, -0.95f, 0.95f)) * Mathf.Rad2Deg;
        desiredPitch = Mathf.Clamp(desiredPitch, minVerticalAngle, maxVerticalAngle);
        xRotation = Mathf.LerpAngle(xRotation, desiredPitch, softFocusStrength * Time.deltaTime);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    public void SetCursorState(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void HandleCursor()
    {
        if (Time.timeScale == 0f) return;

        if (MUUKIA.MUUKIAInput.WasPrimaryMousePressedThisFrame())
        {
            SetCursorState(true);
        }
    }
}
