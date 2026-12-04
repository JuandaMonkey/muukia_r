using UnityEngine;

namespace MUUKIA
{
    /// <summary>
    /// Puerta metálica entreabierta al final del laberinto subterráneo ("[E] Abrir puerta metálica").
    /// Desencadena la apertura física, el haz cálido hacia las criptas y la transición a CH01_07_Crypts.
    /// </summary>
    public sealed class PursuitExitDoorInteractable : MonoBehaviour, IInteractable, IInteractablePrompt
    {
        [SerializeField] private PursuitSequenceDirector director;
        [SerializeField] private TextTableSO textTable;
        [SerializeField] private string promptKey = "ui.prompt.pursuit_open_door";
        private bool opened;

        public void Configure(PursuitSequenceDirector owner, TextTableSO table)
        {
            director = owner;
            textTable = table;
        }

        public string GetInteractionPrompt()
        {
            if (opened || director == null || !director.IsDoorInteractable) return string.Empty;
            return TextLookup.Resolve(promptKey, textTable, "[E] Abrir puerta metálica");
        }

        public void Interact(GameObject interactor)
        {
            if (opened || director == null || !director.IsDoorInteractable) return;
            opened = true;
            director.TriggerOpenDoorAndTransition();
        }
    }
}
