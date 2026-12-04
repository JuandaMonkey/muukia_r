using UnityEngine;

namespace MUUKIA
{
    /// <summary>Puerta del conductor del sedán en CH01_02_Clinic ("[E] Entrar").</summary>
    public sealed class ClinicCarDoorInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptEnterKey = "ui.prompt.clinic_enter_car";
        private bool used;

        public void Configure(TextTableSO table) => textTable = table;

        public string GetInteractionPrompt()
        {
            if (used || ClinicSequenceDirector.Instance == null) return string.Empty;
            if (ClinicSequenceDirector.Instance.CurrentState != ClinicState.ReturnToCar) return string.Empty;
            return TextLookup.Resolve(promptEnterKey, textTable, "[E] Entrar");
        }

        public void Interact(GameObject interactor)
        {
            if (used || ClinicSequenceDirector.Instance == null) return;
            if (ClinicSequenceDirector.Instance.CurrentState != ClinicState.ReturnToCar) return;
            used = true;
            ClinicSequenceDirector.Instance.NotifyBoardedCar();
        }
    }
}
