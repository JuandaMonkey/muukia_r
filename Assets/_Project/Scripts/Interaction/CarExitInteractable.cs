using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Interacción del sedán en el patio/cochera para concluir la Escena 1 junto con mamá.
    /// </summary>
    public sealed class CarExitInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptBoardKey = "ui.prompt.enter_car";
        [SerializeField] private string promptNotReadyKey = "ui.prompt.car_not_ready";

        private bool triggered;

        public void Configure(TextTableSO table)
        {
            textTable = table;
        }

        public string GetInteractionPrompt()
        {
            if (triggered) return string.Empty;

            bool ready = NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag("ch01_s1_ready_car");
            return ready
                ? TextLookup.Resolve(promptBoardKey, textTable)
                : TextLookup.Resolve(promptNotReadyKey, textTable);
        }

        public void Interact(GameObject interactor)
        {
            if (triggered) return;

            bool ready = NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag("ch01_s1_ready_car");
            if (!ready)
            {
                if (DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.ShowThoughtByKey("ch01.s1.thought.car_not_ready", textTable, 2.2f);
                }
                return;
            }

            triggered = true;
            if (CH01CasaDirector.Instance != null)
            {
                CH01CasaDirector.Instance.CompleteSceneAndDriveOff();
            }
        }
    }
}
