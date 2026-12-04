using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Mesa de documentos y fotografías deterioradas de Miguel Maderos en las criptas.
    /// Desbloquea la entrada en el diario y dispara el pensamiento de Gustavo.
    /// </summary>
    public sealed class CryptsMaderosEvidenceInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private CryptsSequenceDirector director;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptKey = "ui.prompt.crypts_inspect_docs";
        private bool inspected;

        public bool IsInspected => inspected;

        public void Configure(CryptsSequenceDirector owner, TextTableSO table)
        {
            director = owner;
            textTable = table;
        }

        public string GetInteractionPrompt()
        {
            if (inspected || director == null || director.CurrentState != CryptsState.ExploringCrypts)
                return string.Empty;
            return TextLookup.Resolve(promptKey, textTable, "[E] Examinar documentos de Miguel Maderos");
        }

        public void Interact(GameObject interactor)
        {
            if (inspected || director == null || director.CurrentState != CryptsState.ExploringCrypts)
                return;
            inspected = true;
            director.HandleMaderosDocumentsInspected();
        }
    }
}
