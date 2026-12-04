using UnityEngine;

namespace MUUKIA
{
    /// <summary>Encendido del automóvil mediante pulsación sostenida ("[E] Encender automóvil") ya sentado dentro de la cabina.</summary>
    public sealed class ClinicIgnitionInteractable : MonoBehaviour, IHoldInteractable, IInteractablePrompt
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptStartKey = "ui.prompt.start_car";
        [SerializeField] private float holdDuration = 0.85f;
        private bool started;

        public float HoldDuration => holdDuration;

        public void Configure(TextTableSO table, float duration = 0.85f)
        {
            textTable = table;
            holdDuration = Mathf.Max(0.3f, duration);
        }

        public string GetInteractionPrompt()
        {
            if (started || ClinicSequenceDirector.Instance == null) return string.Empty;
            if (ClinicSequenceDirector.Instance.CurrentState != ClinicState.EngineStart) return string.Empty;
            return TextLookup.Resolve(promptStartKey, textTable, "Mantener [E] Encender automóvil");
        }

        public bool CanStartHold(GameObject interactor) =>
            !started && ClinicSequenceDirector.Instance != null && ClinicSequenceDirector.Instance.CurrentState == ClinicState.EngineStart;

        public void Interact(GameObject interactor) { if (CanStartHold(interactor)) OnHoldCompleted(interactor); }

        public void OnHoldCompleted(GameObject interactor)
        {
            if (!CanStartHold(interactor)) return;
            started = true;
            ClinicSequenceDirector.Instance.NotifyIgnitionCompleted();
        }

        public void OnHoldCancelled() { }
    }
}
