using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Gestiona la detección por Raycast de objetos interactuables, el control del contorno (outline)
/// y la ejecución de interacciones contextuales.
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    [Header("Configuración de Raycast")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 2.2f;
    [SerializeField] private float interactionSphereRadius = 0.14f;
    [SerializeField] private LayerMask interactionLayers = ~0;

    private PlayerPickup playerPickup;
    private IInteractable currentInteractable;
    private GameObject currentInteractableGO;
    private InteractableOutline currentOutline;

    public IInteractable CurrentInteractable => currentInteractable;
    public bool IsTargetingInteractable => currentInteractable != null;

    public event Action<string> OnPromptChanged;
    public event Action OnPromptCleared;

    private void Awake()
    {
        playerPickup = GetComponent<PlayerPickup>();

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    private void Update()
    {
        CheckInteractionRaycast();
        HandleInput();
    }

    /// <summary>
    /// Ejecuta el Raycast central y gestiona el resaltado de contorno (outline) e indicadores de HUD.
    /// </summary>
    private void CheckInteractionRaycast()
    {
        if (playerPickup != null && playerPickup.HasObject)
        {
            ClearTargetOutline();
            OnPromptChanged?.Invoke(MUUKIA.TextLookup.Resolve("ui.prompt.drop", fallbackIfMissing: "Soltar"));
            return;
        }

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
            if (playerCamera == null) playerCamera = Camera.main;
            if (playerCamera == null) return;
        }

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionLayers, QueryTriggerInteraction.Ignore)
                   || Physics.SphereCast(ray, interactionSphereRadius, out hit, Mathf.Max(0.1f, interactionDistance - interactionSphereRadius), interactionLayers, QueryTriggerInteraction.Ignore);

        if (hasHit)
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable == null)
            {
                interactable = hit.collider.GetComponentInParent<IInteractable>();
            }

            if (interactable != null)
            {
                Component targetComp = interactable as Component;
                GameObject targetGO = targetComp != null ? targetComp.gameObject : null;

                if (targetGO != currentInteractableGO)
                {
                    ClearTargetOutline();

                    currentInteractable = interactable;
                    currentInteractableGO = targetGO;

                    if (targetGO != null)
                    {
                        currentOutline = targetGO.GetComponent<InteractableOutline>();
                        if (currentOutline == null)
                        {
                            currentOutline = targetGO.AddComponent<InteractableOutline>();
                        }
                        currentOutline.SetHighlighted(true);
                    }
                }

                string prompt = GetContextualPrompt(interactable);
                if (string.IsNullOrEmpty(prompt))
                {
                    ClearTargetOutline();
                    OnPromptCleared?.Invoke();
                    return;
                }
                OnPromptChanged?.Invoke(prompt);
                return;
            }
        }

        // Si no estamos mirando a nada interactuable
        if (currentInteractable != null)
        {
            ClearTargetOutline();
            OnPromptCleared?.Invoke();
        }
    }

    private void HandleInput()
    {
        if (MUUKIA.DialogueManager.Instance != null && MUUKIA.DialogueManager.Instance.IsDialogueActive)
            return;

        bool pressed = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                    || (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame);

        if (pressed)
        {
            if (playerPickup != null && playerPickup.HasObject)
            {
                playerPickup.DropObject();
                ClearTargetOutline();
                OnPromptCleared?.Invoke();
            }
            else if (currentInteractable != null)
            {
                if (currentInteractable is MUUKIA.IHoldInteractable holdTarget && holdTarget.CanStartHold(gameObject))
                    return;

                IInteractable target = currentInteractable;
                ClearTargetOutline();
                target.Interact(gameObject);
            }
        }
    }

    private string GetContextualPrompt(IInteractable interactable)
    {
        string raw = string.Empty;
        if (interactable is IInteractablePrompt customPrompt)
        {
            raw = customPrompt.GetInteractionPrompt();
        }
        else if (interactable is PickupObject pickupObj)
        {
            raw = $"{MUUKIA.TextLookup.Resolve("ui.prompt.pickup", fallbackIfMissing: "Recoger")} {pickupObj.ItemName}";
        }
        else if (interactable is InteractableObject io)
        {
            raw = io.PromptMessage;
        }
        else
        {
            raw = MUUKIA.TextLookup.Resolve("ui.prompt.interact", fallbackIfMissing: "Interactuar");
        }

        if (string.IsNullOrEmpty(raw)) return string.Empty;
        string clean = raw.TrimStart();
        if (clean.StartsWith("[E]", StringComparison.OrdinalIgnoreCase))
        {
            clean = clean.Substring(3).TrimStart();
        }
        return clean;
    }

    private void ClearTargetOutline()
    {
        if (currentOutline != null)
        {
            currentOutline.SetHighlighted(false);
            currentOutline = null;
        }
        currentInteractable = null;
        currentInteractableGO = null;
    }
}
