using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float sensitivity = 150f;

    [Header("Limites")]
    [SerializeField] private float minVerticalAngle = -80f;
    [SerializeField] private float maxVerticalAngle = 80f;

    private float xRotation = 0f;
    private float yRotation = 0f;
    private bool clampHorizontal = false;
    private float minHorizontalAngle = -88f;
    private float maxHorizontalAngle = 98f;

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

        float mouseX = Input.GetAxis("Mouse X") * effectiveSens * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * effectiveSens * Time.deltaTime;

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
    }

    public void SetCursorState(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void HandleCursor()
    {
        if (Time.timeScale == 0f) return;

        if (Input.GetMouseButtonDown(0))
        {
            SetCursorState(true);
        }
    }
}
