using UnityEngine;
using UnityEngine.Events;

namespace MUUKIA
{
    /// <summary>
    /// Elemento interactuable genérico vinculado a ClueDefinitionSO (documentos, fotos, audios, cintas o notas).
    /// No almacena textos en código ni depende de escenas eliminadas.
    /// </summary>
    public class ClueInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [Header("Definición de Pista")]
        [SerializeField] private ClueDefinitionSO clueDefinition;
        [SerializeField] private DiaryEntrySO diaryEntryOnExamine;
        [SerializeField] private bool interactOnce = true;
        [SerializeField] private bool openInDocumentViewer = false;

        [Header("Condición Opcional de Objetivo")]
        [SerializeField] private ObjectiveDefinitionSO requiredActiveObjective;
        [SerializeField] private string requiredObjectiveId;

        [Header("Diálogo y Audio Opcional")]
        [SerializeField] private DialogueSequenceAsset dialogueSequence;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip interactClip;

        [Header("Puerta Opcional")]
        [SerializeField] private InteractiveDoor linkedDoor;
        [SerializeField] private bool toggleLinkedDoor = false;
        [SerializeField] private bool openDoorInsteadOfToggle = false;
        [SerializeField] private bool useOverrideDoorAngle = false;
        [SerializeField] private float overrideDoorAngle = 25f;

        [Header("Eventos")]
        public UnityEvent<ClueDefinitionSO> onClueExamined = new UnityEvent<ClueDefinitionSO>();

        private bool hasInteracted;
        private InteractableOutline outline;

        public ClueDefinitionSO ClueDefinition => clueDefinition;

        private void Awake()
        {
            outline = GetComponent<InteractableOutline>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
        }

        public string GetInteractionPrompt()
        {
            if (interactOnce && hasInteracted) return string.Empty;
            if (!IsObjectiveRequirementMet()) return string.Empty;
            return GetPromptText();
        }

        public string GetPromptText()
        {
            return clueDefinition != null ? clueDefinition.ResolvePrompt() : string.Empty;
        }

        public void Interact(GameObject interactor)
        {
            if (interactOnce && hasInteracted) return;
            if (!IsObjectiveRequirementMet()) return;

            hasInteracted = true;
            if (outline != null) outline.SetHighlighted(false);

            AudioClip clipToPlay = interactClip != null
                ? interactClip
                : (clueDefinition != null ? clueDefinition.AudioClip : null);

            if (audioSource != null && clipToPlay != null)
            {
                audioSource.PlayOneShot(clipToPlay);
            }

            if (clueDefinition != null)
            {
                ClueSystem.EnsureInstance().DiscoverClue(clueDefinition);

                if (openInDocumentViewer && DocumentViewerUI.Instance != null)
                {
                    DocumentViewerUI.Instance.OpenClue(clueDefinition);
                }
            }

            if (diaryEntryOnExamine != null)
            {
                DiarySystem.EnsureInstance().UnlockEntry(diaryEntryOnExamine);
            }

            if (toggleLinkedDoor && linkedDoor != null)
            {
                float? angle = useOverrideDoorAngle ? overrideDoorAngle : (float?)null;
                bool targetOpen = openDoorInsteadOfToggle || !linkedDoor.IsOpen;
                linkedDoor.SetDoorState(targetOpen, angle, playAudio: true);
            }

            if (dialogueSequence != null && DialogueManager.Instance != null)
            {
                DialogueManager.Instance.PlaySequenceAsset(dialogueSequence);
            }

            onClueExamined?.Invoke(clueDefinition);
        }

        private bool IsObjectiveRequirementMet()
        {
            string requiredId = requiredActiveObjective != null
                ? requiredActiveObjective.ObjectiveId
                : requiredObjectiveId;

            if (string.IsNullOrEmpty(requiredId)) return true;
            return ObjectiveSystem.Instance != null && ObjectiveSystem.Instance.IsObjectiveActive(requiredId);
        }
    }
}
