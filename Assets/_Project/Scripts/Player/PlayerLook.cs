using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private readonly HashSet<string> lockSources = new HashSet<string>(StringComparer.Ordinal);
    private float xRotation = 0f;
    private float yRotation = 0f;
    private Transform softFocusTarget;
    private float softFocusStrength = 0f;

    public bool IsLookLocked => lockSources.Count > 0;
    public Transform PlayerCameraTransform => playerCamera;

    public void AcquireLookLock(string source)
    {
        if (!string.IsNullOrEmpty(source)) lockSources.Add(source);
    }

    public void ReleaseLookLock(string source)
    {
        if (!string.IsNullOrEmpty(source)) lockSources.Remove(source);
    }

    public void ReleaseAllLookLocks()
    {
        lockSources.Clear();
    }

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
        lockSources.Clear();
        softFocusTarget = null;
        softFocusStrength = 0f;

        if (playerCamera == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) playerCamera = cam.transform;
        }

        if (GetComponent<MUUKIA.SpeakerFocusController>() == null)
        {
            gameObject.AddComponent<MUUKIA.SpeakerFocusController>();
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        lockSources.Clear();
        ClearSoftFocusTarget();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        lockSources.Clear();
        ClearSoftFocusTarget();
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
        if (Time.timeScale == 0f || IsLookLocked) return;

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

        if (lookDelta.sqrMagnitude > 0.02f)
        {
            ClearSoftFocusTarget();
        }
        else if (softFocusTarget != null && softFocusStrength > 0.01f)
        {
            StepTowardWorldTarget(softFocusTarget.position, softFocusStrength * 45f * Time.deltaTime);
        }
    }

    /// <summary>
    /// Gira suavemente hacia una posición de mundo respetando los límites sentados y de inclinación vertical.
    /// </summary>
    public void StepTowardWorldTarget(Vector3 worldTarget, float maxStepDegrees)
    {
        if (playerCamera == null || IsLookLocked || maxStepDegrees <= 0.001f) return;

        Vector3 dir = worldTarget - playerCamera.position;
        if (dir.sqrMagnitude < 0.01f) return;

        Vector3 flatDir = new Vector3(dir.x, 0f, dir.z);
        if (flatDir.sqrMagnitude > 0.001f)
        {
            if (clampHorizontal)
            {
                Vector3 parentLocalDir = transform.parent != null
                    ? transform.parent.InverseTransformDirection(flatDir.normalized)
                    : flatDir.normalized;
                float targetLocalYaw = Mathf.Atan2(parentLocalDir.x, parentLocalDir.z) * Mathf.Rad2Deg;
                targetLocalYaw = Mathf.Clamp(targetLocalYaw, minHorizontalAngle, maxHorizontalAngle);
                yRotation = Mathf.MoveTowardsAngle(yRotation, targetLocalYaw, maxStepDegrees);
                yRotation = Mathf.Clamp(yRotation, minHorizontalAngle, maxHorizontalAngle);
                transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
            }
            else
            {
                Quaternion targetYaw = Quaternion.LookRotation(flatDir.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetYaw, maxStepDegrees);
            }
        }

        float desiredPitch = -Mathf.Asin(Mathf.Clamp(dir.normalized.y, -0.95f, 0.95f)) * Mathf.Rad2Deg;
        desiredPitch = Mathf.Clamp(desiredPitch, minVerticalAngle, maxVerticalAngle);
        xRotation = Mathf.MoveTowardsAngle(xRotation, desiredPitch, maxStepDegrees * 0.85f);
        xRotation = Mathf.Clamp(xRotation, minVerticalAngle, maxVerticalAngle);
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
