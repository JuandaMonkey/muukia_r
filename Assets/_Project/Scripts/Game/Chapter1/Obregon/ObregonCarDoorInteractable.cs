using UnityEngine;

namespace MUUKIA
{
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
