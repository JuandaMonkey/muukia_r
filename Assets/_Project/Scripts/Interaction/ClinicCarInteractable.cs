using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Interacción sostenida (con soporte directo para pruebas) en el sedán de CH01_02_Clinic.
    /// </summary>
    public sealed class ClinicCarInteractable : MonoBehaviour, IHoldInteractable
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptReadyKey = "ui.prompt.start_car";
        [SerializeField] private string promptWaitKey = "ui.prompt.clinic_wait_mom";
        [SerializeField] private float holdDuration = 0.85f;

        private bool used;

        public float HoldDuration => holdDuration;

        public void Configure(TextTableSO table)
        {
            textTable = table;
        }

        public string GetInteractionPrompt()
        {
            if (used) return string.Empty;
            bool ready = CH01ClinicDirector.Instance != null && CH01ClinicDirector.Instance.CanBoardCar;
            return ready
                ? TextLookup.Resolve(promptReadyKey, textTable, "Mantener [E] Encender automóvil")
                : TextLookup.Resolve(promptWaitKey, textTable, "Acompaña a mamá a la entrada");
        }

        public bool CanStartHold(GameObject interactor)
        {
            return !used && CH01ClinicDirector.Instance != null && CH01ClinicDirector.Instance.CanBoardCar;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanStartHold(interactor)) return;
            OnHoldCompleted(interactor);
        }

        public void OnHoldCompleted(GameObject interactor)
        {
            if (!CanStartHold(interactor)) return;
            used = true;
            CH01ClinicDirector.Instance?.CompleteClinicAndDriveToRoad();
        }

        public void OnHoldCancelled()
        {
        }
    }
}
