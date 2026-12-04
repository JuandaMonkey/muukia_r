using System;
using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Controlador del Vecino placeholder en CH01_04_Obregon.
    /// Reproduce una secuencia DialogueSequenceSO configurable (marcada [PENDIENTE DE GUION] hasta entrega de guion).
    /// </summary>
    public class NeighborNPC : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [Header("Referencias")]
        [SerializeField] private Animator characterAnimator;
        [SerializeField] private DialogueSequenceSO dialogueSequence;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptKey = "ui.prompt.talk_neighbor";
        [SerializeField] private string fallbackPrompt = "[E] Hablar con el vecino";

        public bool HasCompletedDialogue { get; private set; }

        public event Action OnConversationFinished;

        public void Configure(DialogueSequenceSO sequence, TextTableSO table)
        {
            dialogueSequence = sequence;
            textTable = table;
        }

        public string GetInteractionPrompt()
        {
            var obregon = GetComponent<ObregonNeighborInteractable>();
            if (obregon != null) return obregon.GetInteractionPrompt();
            if (HasCompletedDialogue) return string.Empty;
            return TextLookup.Resolve(promptKey, textTable, fallbackPrompt);
        }

        public void Interact(GameObject interactor)
        {
            var obregon = GetComponent<ObregonNeighborInteractable>();
            if (obregon != null)
            {
                obregon.Interact(interactor);
                return;
            }
            if (!HasCompletedDialogue)
            {
                TriggerNeighborDialogue();
            }
        }

        public void TriggerNeighborDialogue(Action onComplete = null)
        {
            if (DialogueManager.Instance == null)
            {
                onComplete?.Invoke();
                return;
            }

            HasCompletedDialogue = true;
            if (dialogueSequence != null)
            {
                DialogueManager.Instance.PlaySequence(dialogueSequence, () =>
                {
                    OnConversationFinished?.Invoke();
                    onComplete?.Invoke();
                });
            }
            else
            {
                OnConversationFinished?.Invoke();
                onComplete?.Invoke();
            }
        }
    }
}
