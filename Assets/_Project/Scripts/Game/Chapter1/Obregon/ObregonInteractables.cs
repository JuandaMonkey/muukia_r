using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Interacción discreta con el vecino de Ciudad Obregón ("[E] Hablar con el vecino") en Estado 6.
    /// </summary>
    public sealed class ObregonNeighborInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private DialogueSequenceSO dialogueSequence;
        [SerializeField] private ObregonNameTableSO nameTable;
        [SerializeField] private string promptKey = "ui.prompt.obregon_talk_neighbor";

        private bool spoken;

        public void Configure(TextTableSO table, DialogueSequenceSO seq, ObregonNameTableSO names)
        {
            textTable = table;
            dialogueSequence = seq;
            nameTable = names;
        }

        public string GetInteractionPrompt()
        {
            if (spoken || ObregonSequenceDirector.Instance == null) return string.Empty;
            if (ObregonSequenceDirector.Instance.CurrentState != ObregonState.NeighborTalk) return string.Empty;
            return TextLookup.Resolve(promptKey, textTable, "[E] Hablar con el vecino");
        }

        public void Interact(GameObject interactor)
        {
            if (spoken || ObregonSequenceDirector.Instance == null) return;
            if (ObregonSequenceDirector.Instance.CurrentState != ObregonState.NeighborTalk) return;
            spoken = true;

            if (DialogueManager.Instance != null && dialogueSequence != null)
            {
                if (nameTable != null && dialogueSequence.steps != null)
                {
                    for (int i = 0; i < dialogueSequence.steps.Count; i++)
                    {
                        var st = dialogueSequence.steps[i];
                        st.fallbackText = nameTable.Format(st.fallbackText);
                        dialogueSequence.steps[i] = st;
                    }
                }
                DialogueManager.Instance.PlaySequence(dialogueSequence, () =>
                {
                    var look = GustavoController.Instance != null ? GustavoController.Instance.GetComponent<PlayerLook>() : null;
                    if (look != null) { look.ClearSoftFocusTarget(); look.ReleaseAllLookLocks(); }
                    ObregonSequenceDirector.Instance?.NotifyNeighborDialogueCompleted();
                });
            }
            else
            {
                ObregonSequenceDirector.Instance?.NotifyNeighborDialogueCompleted();
            }
        }
    }

    /// <summary>
    /// Puerta del conductor del sedán en CH01_04_Obregon ("[E] Entrar") durante Estado 7 (Leave).
    /// </summary>
    public sealed class ObregonCarDoorInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptKey = "ui.prompt.obregon_enter_car";

        private bool used;

        public void Configure(TextTableSO table) => textTable = table;

        public string GetInteractionPrompt()
        {
            if (used || ObregonSequenceDirector.Instance == null) return string.Empty;
            if (ObregonSequenceDirector.Instance.CurrentState != ObregonState.Leave) return string.Empty;
            return TextLookup.Resolve(promptKey, textTable, "[E] Entrar");
        }

        public void Interact(GameObject interactor)
        {
            if (used || ObregonSequenceDirector.Instance == null) return;
            if (ObregonSequenceDirector.Instance.CurrentState != ObregonState.Leave) return;
            used = true;
            ObregonSequenceDirector.Instance.NotifyBoardedCarForExit();
        }
    }
}
