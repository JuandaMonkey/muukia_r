using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MUUKIA
{
    /// <summary>
    /// Punto de anclaje en escena para mutaciones graduales controladas por UneaseManager.
    /// Soporta fade progresivo en decals, poses, variantes Clean/Degraded y cancelación si el jugador mira.
    /// </summary>
    public class UneaseAnchor : MonoBehaviour
    {
        [Header("Identificación")]
        [SerializeField] private string anchorId = "Anchor_Prop_01";

        [Header("Referencias Opcionales")]
        [SerializeField] private Transform targetTransform;
        [Tooltip("Pose alterna para DisplacePose (ej. silla girada, cuadro chueco, objeto caído).")]
        [SerializeField] private Transform displacedPose;

        [SerializeField] private DecalProjector decalProjector;
        [SerializeField] private MonoBehaviour doorComponent;

        [Header("Variantes de Prefab / Malla")]
        [SerializeField] private GameObject cleanVariantRoot;
        [SerializeField] private GameObject degradedVariantRoot;

        [Header("Bounds para Chequeo de Visibilidad")]
        [SerializeField] private Renderer visibilityRenderer;
        [SerializeField] private Collider visibilityCollider;
        [SerializeField] private Vector3 fallbackBoundsSize = new Vector3(0.8f, 0.8f, 0.8f);

        private IUneaseDoor cachedDoor;
        private bool visibilityRefsResolved;

        private Vector3 originalLocalPos;
        private Quaternion originalLocalRot;
        private bool originalPoseCaptured;

        // Estado de transición gradual activa
        private bool isTransitioning;
        private UneaseActionType activeAction;
        private float transitionElapsed;
        private float transitionDuration;
        private float startFloatValue;
        private float targetFloatValue;
        private Vector3 startWorldPos;
        private Quaternion startWorldRot;
        private Vector3 endWorldPos;
        private Quaternion endWorldRot;
        private bool previousDoorOpenState;
        private bool previousCleanActive;
        private bool previousDegradedActive;
        private bool previousDecalEnabled;

        public string AnchorId => anchorId;
        public bool IsTransitioning => isTransitioning;
        public Transform VisibilityRootTransform => targetTransform != null ? targetTransform : transform;

        private void Awake()
        {
            EnsureVisibilityRefs();
            ResolveDoorReference();
            CaptureOriginalPose();
        }

        private void EnsureVisibilityRefs()
        {
            if (targetTransform == null) targetTransform = transform;
            if (visibilityRefsResolved) return;

            visibilityRefsResolved = true;
            if (decalProjector == null) decalProjector = GetComponent<DecalProjector>();
            if (visibilityRenderer == null) visibilityRenderer = GetComponentInChildren<Renderer>(true);
            if (visibilityCollider == null) visibilityCollider = GetComponentInChildren<Collider>(true);
        }

        private IUneaseDoor ResolveDoorReference()
        {
            if (cachedDoor != null) return cachedDoor;
            if (doorComponent is IUneaseDoor directDoor)
            {
                cachedDoor = directDoor;
                return cachedDoor;
            }
            cachedDoor = GetComponent<IUneaseDoor>();
            if (cachedDoor == null) cachedDoor = GetComponentInChildren<IUneaseDoor>(true);
            return cachedDoor;
        }

        private void OnEnable()
        {
            if (UneaseManager.Instance != null)
            {
                UneaseManager.Instance.RegisterAnchor(this);
            }
        }

        private void OnDisable()
        {
            if (UneaseManager.Instance != null)
            {
                UneaseManager.Instance.UnregisterAnchor(this);
            }
        }

        public void SetAnchorId(string newId)
        {
            anchorId = newId;
        }

        private void CaptureOriginalPose()
        {
            if (targetTransform == null) targetTransform = transform;
            if (originalPoseCaptured || targetTransform == null) return;
            originalLocalPos = targetTransform.localPosition;
            originalLocalRot = targetTransform.localRotation;
            originalPoseCaptured = true;
        }

        public void ConfigureDisplacedPoseForTest(Transform displaced)
        {
            displacedPose = displaced;
        }

        public Bounds GetVisibilityBounds()
        {
            EnsureVisibilityRefs();

            if (visibilityRenderer != null && visibilityRenderer.enabled && visibilityRenderer.gameObject.activeInHierarchy)
            {
                return visibilityRenderer.bounds;
            }
            if (visibilityCollider != null && visibilityCollider.enabled && visibilityCollider.gameObject.activeInHierarchy)
            {
                return visibilityCollider.bounds;
            }
            if (decalProjector != null)
            {
                return new Bounds(decalProjector.transform.position, decalProjector.size);
            }

            return new Bounds(transform.position, fallbackBoundsSize);
        }

        /// <summary>
        /// Inicia una transición gradual sin pop.
        /// </summary>
        public void BeginTransition(UneaseActionType actionType, float floatParam, float duration)
        {
            CaptureOriginalPose();

            activeAction = actionType;
            transitionElapsed = 0f;
            transitionDuration = Mathf.Max(0.05f, duration);
            isTransitioning = true;

            switch (actionType)
            {
                case UneaseActionType.DisplacePose:
                    if (targetTransform != null && displacedPose != null)
                    {
                        startWorldPos = targetTransform.position;
                        startWorldRot = targetTransform.rotation;
                        endWorldPos = displacedPose.position;
                        endWorldRot = displacedPose.rotation;
                    }
                    else
                    {
                        isTransitioning = false;
                    }
                    break;

                case UneaseActionType.RestorePose:
                    if (targetTransform != null)
                    {
                        startWorldPos = targetTransform.localPosition;
                        startWorldRot = targetTransform.localRotation;
                        endWorldPos = originalLocalPos;
                        endWorldRot = originalLocalRot;
                    }
                    else
                    {
                        isTransitioning = false;
                    }
                    break;

                case UneaseActionType.RevealDecal:
                    if (decalProjector != null)
                    {
                        previousDecalEnabled = decalProjector.enabled;
                        startFloatValue = decalProjector.enabled ? decalProjector.fadeFactor : 0f;
                        targetFloatValue = floatParam > 0.01f ? Mathf.Clamp01(floatParam) : 1.0f;
                        decalProjector.gameObject.SetActive(true);
                        decalProjector.enabled = true;
                        decalProjector.fadeFactor = startFloatValue;
                    }
                    else
                    {
                        isTransitioning = false;
                    }
                    break;

                case UneaseActionType.HideDecal:
                    if (decalProjector != null)
                    {
                        previousDecalEnabled = decalProjector.enabled;
                        startFloatValue = decalProjector.fadeFactor;
                        targetFloatValue = 0f;
                    }
                    else
                    {
                        isTransitioning = false;
                    }
                    break;

                case UneaseActionType.SwapToDegradedVariant:
                case UneaseActionType.SwapToCleanVariant:
                    // Ventana de fade/confirmación: solo concreta el swap al completar el tiempo fuera de vista
                    previousCleanActive = cleanVariantRoot != null && cleanVariantRoot.activeSelf;
                    previousDegradedActive = degradedVariantRoot != null && degradedVariantRoot.activeSelf;
                    break;

                case UneaseActionType.OpenDoorAjar:
                    if (ResolveDoorReference() != null)
                    {
                        previousDoorOpenState = cachedDoor.IsOpen;
                        float angle = Mathf.Abs(floatParam) > 0.5f ? floatParam : 22f;
                        cachedDoor.SetDoorState(true, angle, playAudio: true);
                    }
                    else
                    {
                        isTransitioning = false;
                    }
                    break;

                case UneaseActionType.CloseDoor:
                    if (ResolveDoorReference() != null)
                    {
                        previousDoorOpenState = cachedDoor.IsOpen;
                        cachedDoor.SetDoorState(false, playAudio: true);
                    }
                    else
                    {
                        isTransitioning = false;
                    }
                    break;

                case UneaseActionType.EnableObject:
                case UneaseActionType.DisableObject:
                    // Espera la ventana offscreen antes de cambiar visibilidad
                    break;
            }
        }

        /// <summary>
        /// Avanza el fade/interpolación; devuelve true cuando se completó.
        /// </summary>
        public bool TickTransition(float deltaTime)
        {
            if (!isTransitioning) return true;

            transitionElapsed += deltaTime;
            float t = Mathf.Clamp01(transitionElapsed / transitionDuration);
            float smoothT = t * t * (3f - 2f * t);

            switch (activeAction)
            {
                case UneaseActionType.DisplacePose:
                    if (targetTransform != null)
                    {
                        targetTransform.SetPositionAndRotation(
                            Vector3.Lerp(startWorldPos, endWorldPos, smoothT),
                            Quaternion.Slerp(startWorldRot, endWorldRot, smoothT));
                    }
                    break;

                case UneaseActionType.RestorePose:
                    if (targetTransform != null)
                    {
                        targetTransform.localPosition = Vector3.Lerp(startWorldPos, endWorldPos, smoothT);
                        targetTransform.localRotation = Quaternion.Slerp(startWorldRot, endWorldRot, smoothT);
                    }
                    break;

                case UneaseActionType.RevealDecal:
                case UneaseActionType.HideDecal:
                    if (decalProjector != null)
                    {
                        decalProjector.fadeFactor = Mathf.Lerp(startFloatValue, targetFloatValue, smoothT);
                        if (t >= 1f && activeAction == UneaseActionType.HideDecal)
                        {
                            decalProjector.enabled = false;
                        }
                    }
                    break;

                case UneaseActionType.SwapToDegradedVariant:
                    if (t >= 1f)
                    {
                        if (cleanVariantRoot != null) cleanVariantRoot.SetActive(false);
                        if (degradedVariantRoot != null) degradedVariantRoot.SetActive(true);
                    }
                    break;

                case UneaseActionType.SwapToCleanVariant:
                    if (t >= 1f)
                    {
                        if (degradedVariantRoot != null) degradedVariantRoot.SetActive(false);
                        if (cleanVariantRoot != null) cleanVariantRoot.SetActive(true);
                    }
                    break;

                case UneaseActionType.EnableObject:
                    if (t >= 1f) gameObject.SetActive(true);
                    break;

                case UneaseActionType.DisableObject:
                    if (t >= 1f) gameObject.SetActive(false);
                    break;
            }

            if (t >= 1f)
            {
                isTransitioning = false;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Cancela inmediatamente una transición cuando el jugador vuelve a mirar el objeto y revierte el estado parcial.
        /// </summary>
        public void CancelTransition()
        {
            if (!isTransitioning) return;
            isTransitioning = false;

            switch (activeAction)
            {
                case UneaseActionType.DisplacePose:
                    if (targetTransform != null)
                    {
                        targetTransform.SetPositionAndRotation(startWorldPos, startWorldRot);
                    }
                    break;

                case UneaseActionType.RestorePose:
                    if (targetTransform != null)
                    {
                        targetTransform.localPosition = startWorldPos;
                        targetTransform.localRotation = startWorldRot;
                    }
                    break;

                case UneaseActionType.RevealDecal:
                case UneaseActionType.HideDecal:
                    if (decalProjector != null)
                    {
                        decalProjector.fadeFactor = startFloatValue;
                        decalProjector.enabled = previousDecalEnabled;
                    }
                    break;

                case UneaseActionType.SwapToDegradedVariant:
                case UneaseActionType.SwapToCleanVariant:
                    if (cleanVariantRoot != null) cleanVariantRoot.SetActive(previousCleanActive);
                    if (degradedVariantRoot != null) degradedVariantRoot.SetActive(previousDegradedActive);
                    break;

                case UneaseActionType.OpenDoorAjar:
                case UneaseActionType.CloseDoor:
                    if (ResolveDoorReference() != null)
                    {
                        cachedDoor.SetDoorState(previousDoorOpenState, playAudio: false);
                    }
                    break;
            }
        }
    }
}
