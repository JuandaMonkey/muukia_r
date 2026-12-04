using UnityEngine;

namespace MUUKIA
{
    /// <summary>Puerta de vidrio cerrada de la clínica tras el ingreso de Mamá ("Acceso con cita", sin diálogo ni bloqueo).</summary>
    public sealed class ClinicLockedDoorInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string plaqueKey = "ch01.s2.door_plaque";

        public void Configure(TextTableSO table) => textTable = table;

        public string GetInteractionPrompt()
        {
            if (ClinicSequenceDirector.Instance == null) return string.Empty;
            ClinicState s = ClinicSequenceDirector.Instance.CurrentState;
            if (s < ClinicState.WaitBeat || s >= ClinicState.InCar) return string.Empty;
            return TextLookup.Resolve(plaqueKey, textTable, "Acceso con cita");
        }

        public void Interact(GameObject interactor) { }
    }
}
