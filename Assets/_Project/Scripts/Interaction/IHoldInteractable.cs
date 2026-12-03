using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Contrato para interacciones que requieren mantener pulsada la tecla de acción.
    /// </summary>
    public interface IHoldInteractable : IInteractable, IInteractablePrompt
    {
        float HoldDuration { get; }
        bool CanStartHold(GameObject interactor);
        void OnHoldCompleted(GameObject interactor);
        void OnHoldCancelled();
    }
}
