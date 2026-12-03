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
        [SerializeField] private string promptNeedKeysKey = "ui.prompt.need_keys";
        [SerializeField] private bool requireKeysFlag = false;

        private bool triggered;

        public void Configure(TextTableSO table, bool requireKeys = false)
        {
            textTable = table;
            requireKeysFlag = requireKeys;
        }

        public string GetInteractionPrompt()
        {
            if (triggered) return string.Empty;

            bool ready = NarrativeFlags.Instance != null && NarrativeFlags.Instance.HasFlag("ch01_s1_ready_car");
            if (!ready) return TextLookup.Resolve(promptNotReadyKey, textTable);

            if (requireKeysFlag && (NarrativeFlags.Instance == null || !NarrativeFlags.Instance.HasFlag(KeysInteractable.FlagKeysTaken)))
                return TextLookup.Resolve(promptNeedKeysKey, textTable, "Tomar las llaves primero");

            return TextLookup.Resolve(promptBoardKey, textTable);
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

            if (requireKeysFlag && (NarrativeFlags.Instance == null || !NarrativeFlags.Instance.HasFlag(KeysInteractable.FlagKeysTaken)))
            {
                if (DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.ShowThoughtByKey("ch01.s1.thought.need_keys", textTable, 2.2f);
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
